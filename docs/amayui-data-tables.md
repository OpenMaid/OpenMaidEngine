# 天結いキャッスルマイスター data tables (`*INIT`)

Canonical home for how 天結いキャッスルマイスター (amayui, SYS4450, AGE 4.60B) stores its static game data: which `*INIT` scripts
exist, how they are layered, where each table lives in the global bank, and what is known of its fields. Names for the
fields that are understood live in [the amayui globals registry](../vm-map/globals-amayui.toml) (generated → [its global
reference](global-reference-amayui.md)). It is a マイスター game, as 姫狩りダンジョンマイスター and Kamidori are, and most of its tables
have Kamidori's names (EBINIT, ITINIT, SKINIT, ILINIT, ALINIT, STINIT2, STINIT, MPINIT, CDINIT and others); its boot has
the shape of 珊海王の円環's, hook chains of 32 slots, here with five appends. The other games' tables are in
[Kamidori's](kamidori-data-tables.md), [珊海王の円環's](sankai-data-tables.md), [神のラプソディ's](rhapsody-data-tables.md), [La
DEA's](ladea-data-tables.md), [魔導巧殻's](koukaku-data-tables.md), [Arterial's](arterial-data-tables.md),
[Verita's](verita-data-tables.md) and [戦女神ZERO's](bg0-data-tables.md), and Himegari's in [its
registry](../vm-map/globals.toml). A reading here rests on amayui's own data or consumers, never on a likeness alone.

The player's character is フィア, “縁結びの女神” by her profile (CIINIT), and the castle is グアラクーナ城砦, one of the world map's
areas (AMINIT2). The game's modes are SYSTEM4's: a scene (1), the world map ALLMAP (2), the castle REIGN (3), a stage of
a labyrinth FIELD (4), NOVEL (6), STUDIO (7) and DEAL (8) (`SYSTEM4@0x312`..`0x795`). In the castle the player places
facilities on its board (CTINIT, PLINIT); recipes make items (ALINIT), and equipment has levels of growth (IMINIT); a
labyrinth is played stage by stage on a floor of cells (STINIT2, STINIT, MPINIT); the world map's areas are labyrinths,
towns and the castle (AMINIT2, AMINIT); the shops are SHINIT's, which SHOP runs.

## How the data gets into memory

Like the other games, amayui has no data files. Every table is a script of constant writes into the flat global bank:
`mov` for integers, `set-string` for text, `copy-inline-int-array` for a few bulk arrays. Runtime code reads the bank
with `lookup-array` (`base + id`) and `lookup-array-2d` (`base + row * stride + column`).

**One array per field.** A table is a set of parallel arrays. A record's field is the cell
`base + cells_per_id * id + column`: one cell per id for a scalar, several for a short list. Each array is allocated
for the table's *capacity* whether or not an id is used, and the arrays of a table lie back to back. Ids are sparse
and mostly start at 1.

**Boot order.** `INIT2.BIN` writes its constants (`INIT2@0x0`..`0x127`), then calls 40 initializers in this order
(`INIT2@0x12c`..`0x1a1`): SCINIT, CTINIT, PLINIT, AMINIT2, WDINIT, LKINIT, DPINIT, ALINIT, IMINIT, RCINIT, SHINIT2,
EBINIT, CNINIT, ITINIT, SKINIT, ILINIT, AFINIT, OFINIT, DGINIT, LAINIT, OBINIT, RTINIT, STINIT2, HAINIT, DIINIT,
CDINIT2, MIINIT, CVINIT, OPINIT1, OPINIT2, GSINIT, EUINIT, CGINIT, SPINIT, MUINIT, FAINIT, VIINIT, CIINIT, BIINIT,
BTANINIT2. Op `0x143` then runs each mounted append catalog's AUTORUN, in selector order (`INIT2@0x24e`): `$1$AUTORUN`
to `$5$AUTORUN`, which call their own `$n$<TABLE>.BIN` for 39 of the 40 tables, in the same order, with no test before
any call; no append has a BIINIT. The install has five appends, so a table's runtime image is the **base, then `$1$` to
`$5$`**, later writes winning. Of the 195 fragments, 92 write nothing at boot ("The appends' drivers" below).

**On demand.** Nineteen scripts are not run by INIT2's calls, so they are not in the boot image: nine tables, SCJUMP,
BTANINIT, AMINIT, CCINIT, CDINIT, MPINIT, STINIT, SHINIT and DRINIT, and ten chain scripts, SETL2DMOC, READY, SUNSET,
CLOSE, START, STAGEREADY, STAGECLOSE, STAGEROUND, STAGERAID and SETSTAGEFLAG. INIT2 puts each in slot 0 of a hook chain,
and each append its fragment in its own slot ("Hook chains" below); the screen that uses the table walks the chain.

## Which files are authored data

`games/amayui/` holds the archives `DATA1`–`8.ALF` and the five appends `APPEND01.ALF` to `APPEND05.ALF`, each with its
`.AAI` index (selectors 1 to 5; 678, 261, 1,689, 425 and 918 entries), the engine (`AGE.EXE`, `AGERC.DLL`), the
launchers `Autorun.exe` and `start.exe`, seven uninstallers, and 113 loose game files in its root: `SYS4INI.BIN`, 104
scripts (15 of them append records: `$1$EBINIT`, `$1$FAINIT`, `$1$IMINIT`, `$1$ITINIT`, `$1$OFINIT`, `$1$PLINIT`,
`$1$SC2820`, `$1$SC6830`, `$1$SCINIT`, `$1$SCJUMP`, `$1$SKINIT`, `$1$STINIT2`, `$2$ITINIT`, `$3$ITINIT` and `$3$SC3340`)
and eight pictures. Native AGE reads a loose file before the archive, and the data tooling reads the install the same
way (`tools/paths.py`'s `scripts()`), so every count below includes them. Twenty tables have a loose copy, ALINIT,
AMINIT2, BIINIT, CCINIT, CDINIT, CTINIT, EBINIT, IMINIT, ITINIT, MUINIT, OFINIT, PLINIT, RTINIT, SCINIT, SCJUMP, SKINIT,
STINIT, STINIT2, VIINIT and WDINIT, and twelve fragments; INIT2 and the AUTORUNs have none. The script catalog is
`S4IC450`, with 941 scripts (565 base, 376 append: 80 `$1$`, 66 `$2$`, 90 `$3$`, 67 `$4$` and 73 `$5$`). Where the loose
files come from is not established here.

## Tooling

All commands run from `age-reimpl/` with `py -3.11 -X utf8` and `--game amayui`
([the tools reference](tools-reference.md)):

1. `parse_sys4ini.py` → the asset index and call-script names.
2. `extract_phase2.py` → `build/games/amayui/disasm/*.asm` and the text corpora.
3. `init_image.py` → `build/games/amayui/init-image.json`, the **executed** boot image: the port's VM runs the boot
   order above and records what each of the 235 scripts wrote (40 tables and 39 fragments of each append).
4. `init_layout.py` → each table's layout, inferred from the write order and the image, with 天結いキャッスルマイスター's
   leaders (`AMAYUI` in the tool). `init_layout.py <TABLE>` prints a table's arrays column by column, `--markdown` the
   layout tables below, and `--write` saves them as `build/games/amayui/data/<TABLE>.layout.json`.
5. `global_map.py` → `build/games/amayui/global-var-map.{json,md}`, the access shape of every global, and
   `story_flags.py` → `build/games/amayui/story-flags-candidates.json`, the globals the scripts branch on.

`scjump_decode.py` is written for Himegari's SCJUMP and its cells; run on this game it printed nothing in three minutes
and was stopped, so SCJUMP's rules are read from the listings ("Scenes, extras and progression" below).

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

**The saved prefix.** A save keeps the integer globals below `0xf7ff0` (1,015,792) and the string globals below
`0xd5d` (3,421), and the first float global alone, the profile's `persistence.bankDimensions`
([the format notes](sys4-format-notes.md)); the banks hold 7,375,580 integers, 30 floats and 130,205 strings. Every
boot table's arrays lie above it (the lowest cell a boot table writes is SCINIT's `G[0xf8fa9]`, the lowest string
MUINIT's `GS[0x3629]`), so a save carries none of them, and INIT2 writes them on every boot and every load ("The boot
order" below): a change to a table reaches a saved game too. A table's section says where the game copies a field into
a cell below the prefix, which a save then keeps.

## Table inventory

"boot" means INIT2 runs the table and then `$1$AUTORUN` to `$5$AUTORUN` run its layers ("Boot" below; 92 of the 195
layers write nothing). "On demand" tables sit in slot 0 of a hook chain and their layers in slots 1 to 5; the scripts
that walk the chain are named. Some rows are not tables but chain scripts that the tables' screens walk, listed with
the tables they serve.

| table | holds | runs |
|---|---|---|
| SCINIT | scenes, ids 0..6876 (884: 741 base, 31 `$1$`, 6 `$2$`, 70 `$3$`, 14 `$4$`, 22 `$5$`): the script, the SCJUMP context that offers it, the over-the-screen flag, the castle map's character and icon | boot |
| SCJUMP | the scene dispatch: rules by context, 1 to 15, that choose one scene (1 to 11, 14), one per facility or character slot (12, 13) or queue every scene (15) when their tests hold (958 base rules, 34 `$1$`, 6 `$2$`, 110 `$3$`, 15 `$4$`, 28 `$5$`) | on demand: `scjump_chain_script_ids` (ALLMAP, REIGN, FIELD, SELSTAGE and STUDIO, after SETADVFLAG) |
| READY | chain script: keeps event flags 8007 to 8009 from the progress counter `G[0x8ca64]`; `$5$READY` sets flag 7146; `$1$` to `$4$READY` only exit | on demand: `ready_chain_script_ids` (SETADVFLAG, before every SCJUMP walk) |
| EUINIT | the extras room's guides, ids 1..3 (base, `$1$`, `$3$`): character, chance, picture, five voices | boot |
| CGINIT | CG gallery entries, ids 1..1270 (1138 base, 11 `$1$`, 43 `$3$`, 23 `$4$`, 55 `$5$`): CG, thumbnail and save picture, tab, page, place, CGVIEWER's offsets, an alternative unlock | boot |
| SPINIT | scene replays, 8 × page + slot (29: 23 base on pages 0 to 2 and 30, 2 `$3$`, 1 `$4$`, 3 `$5$` on pages 22 to 24): a replay script or a movie and its kind | boot |
| MUINIT | music room tracks, ids 1..36, base only: the unlocking resource, the BGM, the title | boot |
| OPINIT1 | options screen items, 100 × page + item (63 on pages 1 to 4, 6 to 13 and 31, base only): tab, order, name, two help lines; at 200 × page + item the control, the slider's picture row, range and step | boot |
| OPINIT2 | options screen pages 1 to 4 and 6 to 13: the order CONFIG1 sorts them in | boot |
| GSINIT | new-game options 1, 11, 12, 21 to 23, base only: kind, help script (GSMES), name | boot |
| VIINIT | glossary entries, ids 1..31 without 20, base only: title with its category, picture, ten lines and their scene-seen conditions | boot |
| CIINIT | character profiles, ids 1..35 (31 base, 2 `$1$`, 1 `$3$`, 1 `$5$`): name, two labels, picture, up to six lines and their conditions, the character that opens it | boot |
| BIINIT | information topics, ids 1..127 (116; no append has a layer): order, name with its category, picture, up to ten lines | boot |
| FAINIT | objectives, ids 1..242 (137: 102 base, 10 `$1$`, 12 `$3$`, 6 `$4$`, 7 `$5$`): name, order, the played flags that open it, complete it (bit 2) and set bit 1; SETFATE works the saved states out from them | boot |
| EBINIT | units 1..998 (395): name, title, sort key, bestiary listing, race, sex, element, resistances, equipment, skills, party cost, levels, stats with growth and caps, rewards and drops, pictures, Live2D model and motion, voices, routines | boot |
| CNINIT | speakers 1..985 (85), keyed by unit id: full name, six name forms, voice character, history pictures | boot |
| CVINIT | voice settings 0..29 (30), the 設定 voice page's rows: name colour, order, labels, sample voice, pictures, speaker; the setting of each voice character | boot |
| DGINIT | the 女神's degrees 1..16: name, points needed, story flag, class change column, cost limit | boot |
| CCINIT | class change rules (99 + 10 + 4 + 3), adding to CALCCC's block for one character | on demand: `ccinit_chain_script_ids`, walked by CALCCC (which ADDEXP, CHECKDEGREE and UNITECH run) |
| SETL2DMOC | loads a Live2D model (one of 335) and its textures into a slot | on demand: `setl2dmoc_chain_script_ids`, walked by BTL, INFOEN and TITLE |
| AFINIT | races 1..15 and their percent per condition group, affinity levels 0..11 (name, damage percent), item categories 0..26 (name, icon, equipment slots), skill categories 1..13 (name, icon); its layers write nothing | boot |
| ITINIT | items, ids 1..3185 (923: 732 base, 30 `$1$`, 24 `$2$`, 112 `$3$`, 14 `$4$`, 11 `$5$`): name, texts, category, rank, ranges, element, affinity changes, wearers, conditions given and worn, granted skill, stat row, recovery, battle animation, prices, refining stones, defence unit | boot |
| SKINIT | skills, ids 1..803 (450: 388 base, 13 `$1$`, 2 `$2$`, 22 `$3$`, 14 `$4$`, 11 `$5$`): name, texts, category, ranges, area fields, conditions, stat row, recovery, cost, bundled skills, battle animation | boot |
| ILINIT | conditions, ids 1..29 (27, base only), five levels each: level names, race group, ward skill, icon, turns, stat changes, per-turn recovery | boot |
| OFINIT | equipment links (装備リンク), ids 1..97 (93: 83 base, 1 `$1$`, 3 `$2$`, 5 `$3$`, 1 `$5$`): the slots and items wanted, stat row, affinities, conditions, skill given | boot |
| LKINIT | 結陣 formations, ids 1..6 (base only): name, what it raises, stat row, up to four shape patterns | boot |
| BTANINIT2 | battle animations, ids 1..744 (138: 129 base, 5 `$1$`, 4 `$4$`): six parts' effects and times, the length | boot |
| BTANINIT | a battle animation's six parts: for each part's effect (1..730; 8 more in `$1$`, 723..730 in `$4$`) the part's parameters | on demand: slot 0 of the BTANINIT chain `G[0x7089b6]`, walked by BTL |
| RTINIT | unit routines, ids 1..999 (324: 261 base, 8 `$1$`, 42 `$3$`, 2 `$4$`, 11 `$5$`), 50 steps each: the move steps (provider RTN_M, chance, parameters) and the battle steps (provider RTN_B, chance, skill) | boot |
| CTINIT | the castle's board, four 34 × 34 grids (cell kind, region, fixed facility, unit spot), and its regions, ids 1..27 (26: 20 base, `$1$` 23, `$3$` 19..22, `$5$` 27): the item or facility that opens one, its place, picture and order | boot |
| PLINIT | facilities, ids 1..143 (113: 83 base, 11 `$1$`, 1 `$2$`, 11 `$3$`, 7 `$5$`): name and lines, function, footprint, 結陣 bit, picture and animation, the bonuses a placed copy gives, production, the goddess rank of each copy | boot |
| DPINIT | the facility kinds' names, ids 1..7 (7 from `$3$`), keyed by PLINIT's kind | boot |
| WDINIT | the world map's ornaments, ids 1..61 (41: 37 base, one each from `$2$`..`$5$`): picture, size, animation, move, flags that show or hide it | boot |
| ALINIT | recipes, ids 1..986 (458: 346 base, 17 `$1$`, 4 `$2$`, 75 `$3$`, 4 `$4$`, 12 `$5$`), making an item (356) or a facility (102): ingredients, gates, the first make's 女神力; mutation arrays never written | boot |
| IMINIT | equipment growth, by item id 1001..2930 (315: 234 base, 16 `$1$`, 1 `$2$`, 58 `$3$`, 6 `$5$`): the levels, thirteen values a level, a skill a level | boot |
| RCINIT | the training ground's pupils, by character id (50..53, 55, 56): picture and voices | boot |
| SHINIT2 | bit 4 of the item source bits for SHINIT's 81 items | boot |
| SHINIT | the shops, 1 and 2 (`shop_in_play`): background, keeper and voices, and 81 offers gated by goddess rank and flags | on demand: `shinit_chain_script_ids` (SHOP) |
| DRINIT | drills, by character (50..53, 55, 56): 54 each in the base, `$3$` 26 more for 50..53 and 6 for 55 and 56: the units they take, the stats, resistances or skill they give | on demand: `drinit_chain_script_ids` (SETDRILL, which REACH and CALCREVISE run) |
| SUNSET | no table: a comment; its fragments are bare exits | chain: `sunset_chain_script_ids` (ADDPROG, as days pass) |
| CLOSE | no table: clears flag 7007 and, once flag 281 is set, sets flags 8263..8266; its fragments are bare exits | chain: `close_chain_script_ids` (ALLMAP, on entering the world map) |
| START | no table: a bare exit, as are its fragments | chain: `start_chain_script_ids` (REIGN, on entering the castle) |
| STINIT2 | the stage catalog: stages' names, labyrinths and floors, select pictures, progress costs, prerequisites and flags; the labyrinths' names; units' appearances by stage | boot |
| LAINIT | terrain kinds: name, tile graphic, layer, movement cost, skills to enter, battle picture; the default tile pictures | boot |
| OBINIT | map object kinds: name and texts, picture, mode, uses, who may use them, effects, bonuses, barriers | boot |
| HAINIT | hall art: a picture hung on a floor's cell or room | boot |
| STINIT | the stage in play: background and tile pictures, BGM, turn limit, victory and defeat conditions and texts, alliances, object slots, enemy slots, deployment points, a second point group | on demand: `stinit_chain_script_ids`, SETSTAGE (FIELD at every floor entry, INIT2) |
| MPINIT | the floor in play's map: width, height and the terrain grid in doubled coordinates | on demand: `mpinit_chain_script_ids`, SETFIELD (FIELD at every floor entry) |
| STAGEREADY | a floor's events on entry (terrain, objects, BGM) | chain `stageready_chain_script_ids`, walked by FIELD |
| STAGECLOSE | a floor's events at its end (unit counts, story flags) | chain `stageclose_chain_script_ids`, walked by FIELD |
| STAGEROUND | a floor's events each round (enemies, terrain, BGM) | chain `stageround_chain_script_ids`, walked by FIELD |
| STAGERAID | a floor's raid events (enemies, terrain) | chain `stageraid_chain_script_ids`, walked by FIELD |
| SETSTAGEFLAG | story flags a floor's conditions set | chain `setstageflag_chain_script_ids`, walked by FIELD |
| AMINIT2 | world areas: the name, picture, kind (labyrinth, town, the castle, 水闘獣の針団) and the map position | boot (INIT2), then `$1$`, `$3$` and `$5$` (`$2$`, `$4$` empty) |
| AMINIT | the world areas' state, sort keys and destinations (a labyrinth or a shop) | on demand: `aminit_chain_script_ids` `G[0x7089f6]`, walked by ALLMAP; slots 1 to 5 from the appends (`$2$`, `$4$` empty) |
| DIINIT | dig tables: the drops of the 採取 and 発掘 points, ten slots of a threshold and an item; the items' source bits 0 and 1 | boot (INIT2), then every append |
| CDINIT2 | field cards: the type, the item, money, recovery, damage, conditions, the movie, the name and the result line | boot (INIT2), then `$2$` to `$5$` (`$1$` empty) |
| CDINIT | a card object's card list: the slots' cards and weights, by the object's payload | on demand: `cdinit_chain_script_ids` `G[0x708a16]`, walked by FIELD; slots 1 to 5 from the appends |
| MIINIT | missions, ten slots a stage: the name, the rewards (女神力, お金, an item) and what achieves it | boot (INIT2), then every append |

## Boot

### The boot order

SYSTEM4 runs these steps on each root run:

1. It stops voices 0 to 2 (`SYSTEM4@0x4`..`0xa`), sets the menu delay and the skip and present modes, releases the 3D
   effects and turns off lights 0 to 4 (`@0x10`..`0x29`), and sets up the eight text layouts, their wait indicators,
   bounds and object ranges (`@0x2f`..`0x17a`).
2. It loads `options_stored` `G[0x5]` from the shared profile (`SYSTEM4@0x181`). If the cell is set, it runs
   LOADCONFIG (`@0x18b`) and LOADCHARM (`@0x18e`); if not, it runs INITCONFIG (`@0x194`) and INITCHARM (`@0x197`), then
   sets `G[0x5]` to 1 and stores it (`@0x19a`..`0x19f`). Then it runs CHECKCONFIG (`@0x1a2`), which falls back to
   ＭＳ 明朝 or ＭＳ ゴシック when a saved font is not installed and sets the text colours (INITCONFIG below).
3. It copies the inline array 0, 4, 5, 7 into `sound_channels` `G[0xf800f]` (`SYSTEM4@0x1a5`), sets twelve input
   actions and their keys (`@0x1aa`..`0x1df`), copies 0, 3, 2, 1, 4, 5, 6, 7 into `joystick_buttons` `G[0xa9c1]`
   (`@0x1e4`) and maps the eight buttons from it (`@0x1e9`..`0x20c`), maps the mouse's third button, sets the system
   key mask, and turns off touch registration and maps a touch gesture (ops `0x308` and `0x30a`, `@0x219`, `@0x21c`).
4. It sets the display background, the tiled surfaces' edge, preloads five script slots and sets three pictures as
   textures 0xf to 0x11 (`SYSTEM4@0x221`..`0x263`).
5. It runs INIT2 (`SYSTEM4@0x26a`, below), then sets up the message font (`@0x26d`..`0x2ac`): size 30, the text and
   effect colours `G[0xf807b]`, `G[0xf807c]`, the font `message_font_name` `GS[0xbbb]` in bold, op `0x2fe` with
   `ruby_font_name` `GS[0xbbc]`, ruby size 10, line spacing 16, the render mode and offset CHECKCONFIG chose
   (`G[0xf8079]`, `G[0xf807a]`), and the glyph paddings. It does so only while `font_setup_state` `G[0x3f36]` is not
   2, and sets it to 2 after (`@0x27b`, `@0x2ac`).
6. It reaches op `0xae continue-save-load-stack-restore` (`SYSTEM4@0x2b1`). On a numbered load, the engine zeroes every
   bank, copies the saved prefix back, and runs each restored frame from its entry up to `0xae` ([the engine
   notes](engine-re.md), "A load zeroes each bank in full"). So steps 1 to 5 run on every boot and on every load: on a
   load, the options come back from the shared profile after the save's restore, and INIT2 runs with the saved cells
   already in place.
7. On the first root run only, it runs LOGO (`SYSTEM4@0x2bc`). Then, on every root run, it runs INIT (`@0x2bf`, below)
   and TITLE (`@0x2c2`).
8. It loops on `system_mode` `G[0x0]` (`SYSTEM4@0x2c5`..`0x79e`): 1 a scene (`@0x312`, "Scenes, extras and
   progression" below), 2 ALLMAP (`@0x72b`), 3 REIGN (`@0x73f`), 4 FIELD (`@0x753`), 6 NOVEL (`@0x767`), 7 STUDIO
   (`@0x77b`) and 8 DEAL (`@0x78f`); any other value shows 不正な実行モード with the mode and asks to exit
   (`@0x795`..`0x79d`). The loop has no mode 5: BTL sets 5 for the fight it runs and 4 again as it ends
   (`BTL@0x438`, `@0x686d`).

### INITCONFIG (the options)

INITCONFIG only runs its six parts, INITCONFIG0 to INITCONFIG5 (`INITCONFIG@0x0`..`0xf`). Each part sets its cells and
stores each in the shared profile; LOADCONFIG loads the same cells back, the five fonts and the three 1000-cell arrays
included (`LOADCONFIG@0x0`..`0x8f`). The options screen, CONFIG1, lists the items OPINIT1 describes ("Scenes, extras
and progression" below): it reads an item's cell by its page and item (`CONFIG1@0x1900`..`0x1ccd`) and writes and
stores it (`@0x1cce`..): the item's name says what the cell does. CONFIG1's reset button resets the tab in view
(`G[0x12721e]`): tab 0 INITCONFIG0, tab 1 INITCONFIG1, tab 2 INITCONFIG2 and INITREGMES, tab 3 INITCONFIG3 and
INITREGSOUND, tab 5 INITCONFIG5 and INITREGINPUT, each followed by CHECKCONFIG (`CONFIG1@0xe03`..`0xe77`), and its full
reset runs INITCONFIG and all three INITREG scripts (`@0xf12`..`0xf1e`); CONFIG2's resets run INITCONFIG4 alone or the
same full reset (`CONFIG2@0xcc9`, `@0xd67`). The boot runs no INITREG script: the engine keeps the message speed, the
volumes and the input settings itself. Every cell below lies below the saved prefix, so a save keeps them too, but a
load reloads them from the shared profile (step 6 above).

| cell | default | option item (OPINIT1 page, item) | holds |
|---|---|---|---|
| `G[0xa9ce]` `autosave_off` | 0 | 1, 2 オートセーブの実行 (ON while 0) | ALLMAP and REIGN autosave only while it is 0 (`ALLMAP@0x4d3`, `REIGN@0x761`) (INITCONFIG0). |
| `G[0xa9cd]` `choice_cursor_follow` | 1 | 1, 3 選択肢カーソル自動追尾 (bit 0) | While bit 0 is set a choice menu puts the cursor on its first row (`BUNKI@0x27d`). ALLMAP and SELSTAGE test bit 1 (`ALLMAP@0xc03`, `SELSTAGE@0x99`), which no item sets; not decoded. |
| `G[0xa9d5]` `save_comment_kept` | 0 | 1, 4 上書きセーブ時のコメント削除 (ON while 0) | SAVE tests it for 1 and 0 (`SAVE@0xf9d`, `@0x1250`) when a slot is overwritten. |
| `G[0xa9d0]` `live2d_off` | 0 | 1, 5 Ｌｉｖｅ２Ｄ (ON while 0) | BTL walks the SETL2DMOC chain only while it is 0 (`BTL@0x1ecc`..`0x1f33`), as INFOEN and TITLE test it before theirs; the item's help line is ＯＦＦで静止画を表示 (INITCONFIG0). |
| `G[0xb1b6]` `map_switches_off` | 0 | 2, 1 to 6 拠点制圧時の待機・帰還表示, ターン自動送り, 行動キャラ選択自動送り, 視点切り替えスクロール, ナビゲーション画像, 占有勢力色表示 (ON while bit item − 1 is clear) | DRAWMAP and FIELD test bit 5 (`DRAWMAP@0xa`, `FIELD@0x1e20`); FIELD flips bit 5 and stores the cell when the Space option, `G[0xa9d2]` bit 2, is on (`FIELD@0x1ddb`..`0x1e3b`). |
| `G[0xa9e4]` `hp_gauge_ticks_off` | 0 | 2, 7 戦闘ＨＰゲージの目盛り表示 (ON while bit 0 is clear) | `BTL@0x2e04`. |
| `G[0xa9d6]` `effects_off_bits` | 0 | 3, 1 システムエフェクト (bit 16); 3, 2 to 5 戦闘アニメ, 迷宮マップアニメ, 城砦マップアニメ, 全体マップアニメ (bits 0 to 3); ON while the bit is clear | 51 reads in 21 scripts: REIGN tests bit 2 (`REIGN@0x1214`), ALLMAP bits 3 and 16 (`ALLMAP@0x1600`, `@0x17e0`) (INITCONFIG1). |
| `G[0x139b]` | 0 | none | INITCONFIG1 sets and stores it, LOADCONFIG loads it, and no script writes another value; BUNKI and 21 scenes test it for 0 (`BUNKI@0x232`, `SC0000@0xb876`). Not decoded. |
| `G[0xa9cb]` `confirm_save_load` | 3 | 4, 1 and 2 確認メッセージ表示 【データセーブ】, 【データロード】 (bits 0, 1) | SAVE asks before a save on bit 0 and before a load on bit 1 (`SAVE@0xedf`, `@0xde6`) (INITCONFIG0). |
| `G[0xa9cc]` `confirm_commands` | 31 | 4, 3 to 5 【タイトルへ戻る】, 【ゲームを終了】, 【その他】 (bits 0 to 2) | `CONFIG1@0x1a72`..`0x1aa2`; 691 reads in 340 scripts (INITCONFIG0). |
| `G[0xa9e2]` `speaker_full_name_option` | 0 | 6, 2 フルネーム表記 (bit 0) | `CONFIG@0x745`, `SC0000@0x1cb1a` (INITCONFIG2). |
| `G[0xa9de]` `text_edge_on` | 1 | 6, 5 ＡＤＶ文字効果／縁表示 | Set: render mode 3, offset 1; clear: mode 1, offset 0 and the effect colour = the text colour (`CHECKCONFIG@0xf5`..`0x113`) (INITCONFIG2). |
| `G[0xa9dd]` `speaker_colour_bits` | 2 | 6, 6 and 7 キャラクター別縁色変更, キャラクター別文字色変更 (bits 0, 1) | Bit 0 puts the speaker's colour `voice_name_colors[G[0x14acda]]` into the effect colour, bit 1 into the text colour (`CHECKCONFIG@0x9e`..`0xf0`) (INITCONFIG2). |
| `GS[0xbbd]` `parameter_font_name` | 游ゴシック | 8, 1 パラメータ文字 | `CONFIG1@0x2609`, `@0x2683` (INITCONFIG0). |
| `GS[0xbbe]` `number_font_name` | ＭＳ ゴシック | 8, 2 パラメータ数字 | `CONFIG1@0x261f`, `@0x269c` (INITCONFIG0). |
| `GS[0xbbf]` `description_font_name` | メイリオ | 8, 3 説明文 | `CONFIG1@0x2635` (INITCONFIG0). |
| `GS[0xbbc]` `ruby_font_name` | ＭＳ ゴシック | 8, 4 ＡＤＶルビ | Op `0x2fe`'s font, before the ruby size (`SYSTEM4@0x28f`) (INITCONFIG0). |
| `GS[0xbbb]` `message_font_name` | メイリオ | 8, 5 ＡＤＶメッセージ | The message font (`SYSTEM4@0x289`) (INITCONFIG0). |
| `G[0xa9df]` `message_window_alpha` | 0xc0 | 9, 1 透明度 【通常】 | `CONFIG1@0x23b8`; read in 349 scripts (INITCONFIG2). |
| `G[0xa9e0]` `message_window_alpha_cg` | 0xa0 | 9, 2 透明度 【ＣＧ表示時】 | `CONFIG1@0x23ce` (INITCONFIG2). |
| `G[0xa9db]` `message_window_colour` | 0 | 9, 3 to 5 色変更 Ｒ, Ｇ, Ｂ | `0xRRGGBB`, split and joined by CONFIG1 (`CONFIG1@0x23e4`..`0x242c`, `@0x2555`..`0x25ae`); 1054 reads (INITCONFIG2). |
| `G[0xa9e1]` `novel_background_alpha` | 0x80 | 9, 6 透明度 【ノベルモード時】 | `CONFIG1@0x2449` (INITCONFIG2). |
| `G[0xa9dc]` `voice_continues_past_page` | 1 | 11, 1 文章切替時の音声継続 | `CONFIG1@0x1beb`; 674 reads in 340 scripts (INITCONFIG3). |
| `G[0xa9d4]` `male_voice_off` | 0 | 11, 2, which OPINIT1 does not list (ON while 0) | CONFIG1 reads and writes it as 1 − the cell (`CONFIG1@0x1c01`, `@0x21a4`). A scene mutes a voice line while bit 0 is set, `G[0x4fda]` is 1 and the speaker's EBINIT value `G[0x52a49c + unit]`, copied into `G[0x14acdb]`, is 1 (`SC0000@0x2131`..`0x2169`); 14,099 reads in 205 scripts (INITCONFIG3). |
| `G[0xa9da]` `background_sound_off` | 0 | 12, 1 効果音 (ON while 0) | While it is set INITREGSOUND releases channel 9 instead of looping the page's sound `G[0x4fd8]` (`INITREGSOUND@0x34`) (INITCONFIG3). |
| `G[0xa9d9]` `background_voice_off` | 0 | 12, 2 音声 (ON while 0) | INITREGSOUND plays the background voice only while it is 0 (`INITREGSOUND@0x58`); the scenes test it (`SC0000@0x1ae5`) (INITCONFIG3). |
| `G[0xa9e3]` `drag_to_move` | 0 | 13, 3 ドラッグ＆ドロップでキャラ移動 (bit 0) | `FIELD@0x374d`, `@0x3c8c`, `@0x54cf` (INITCONFIG5). |
| `G[0xa9d2]` `field_keys_off` | 0 | 13, 4 to 7 Ｃｔｒｌでキャラ移動アニメスキップ, Ｓｈｉｆｔで行動前に戻る, Ｓｐａｃｅで占有勢力色表示切り替え, Ｔａｂでターン送り (ON while bit item − 4 is clear) | FIELD tests bits 0 to 3 (`FIELD@0x1ddb`..`0x1ea9`), SELACT and SELBOMB bit 1 (`SELACT@0x50a`) (INITCONFIG5). |
| `G[0x3b4e]` … +999 `voice_mute_switches` | 0 | none on CONFIG1 | 1000 cells, cleared and stored (`INITCONFIG4@0x0`..`0x30`); 14,135 reads in 216 scripts, the scenes' voice lines. |
| `G[0xa9e5]` … +999 `voice_volumes` | 10000 | 31, 4 ボイス音量 | One volume per voice setting (`INITCONFIG4@0x5`); CONFIGCV changes them. |
| `G[0xadcd]` … +999 `voice_name_colors` | CVINIT's | 31, 1 to 3 色変更 Ｒ, Ｇ, Ｂ | One colour per voice setting: CVINIT's `G[0x14a8f1 + i]`, or −1 where that is 0, each stored (`INITCONFIG4@0x3d`..`0x76`); INIT2 fills a −1 again once CVINIT has a colour (below). |
| `G[0x3f36]` `font_setup_state` | 0 | none | INITCONFIG2 and CHECKCONFIG set 0 (`INITCONFIG2@0x38`, `CHECKCONFIG@0x8a`), SYSTEM4 2 after the font setup, which it skips at 2 (step 5 above); 2102 reads in 391 scripts. |

The other CONFIG1 items are the engine's own settings: ウィンドウ表示 (`get-windowed`, `request-screen-mode`,
`CONFIG1@0x1921`, `@0x1cea`), page 6 items 3 and 4 (op `0x2cc`, bits 0 and 1), page 7 item 1 (`get-auto-message-option`
bit 0), page 10 items 2 to 4 (`get-audio-route-enabled` 1 to 3), page 13 items 1 and 2 (op `0x306`, bits 0 and 1), and
the sliders of pages 6, 7 and 10. INITREGMES sets the glyph delay 25, the auto times 1500 and 2500, the pitches 150 and
150, option 0 and the wheel's advance 3; INITREGSOUND the volumes 10000, 6500, 5000 and 10000 and routes 1 to 3 on;
INITREGINPUT only `set-effect-skip-on-click` 1 (op `0x307`).

INITCHARM copies 1, 11, 12, 2, 3, 4, 5, 6, 7 into `G[0x13b0]` … +8 and stores them; LOADCHARM loads them. 6723 reads
in 338 scripts. Not decoded.

### INIT and INITGAME (the new game's cells)

INIT runs at every root run, before TITLE (`INIT@0x0`..`0x37`). Its cells lie below the saved prefix, so a save
keeps them; a new game's GAMESTART and the screens that own them change them afterwards.

| cell | value | read by |
|---|---|---|
| `G[0xb1bc]` `world_area_in_play` | 1 | The world area in play, an AMINIT2 id ("The field: digging, cards, missions and the world map"); 98 reads in ALLMAP, REIGN, SELSTAGE and SCJUMP, whose rules test it for areas 0x20 to 0x22 (`SCJUMP@0x1229`). |
| `G[0xb235]` | 4 | 14 reads in FIELD. Not decoded. |
| `G[0x56941]` | 3 | 23 reads in FIELD and DRAWMINIMAP. Not decoded. |
| `G[0x9346c]`, `G[0x93467]` | 4, 4 | REIGN and DRAWPLANT; FELLOW and SETTOOLLIST. Not decoded. |
| `G[0xa2052]`, `G[0xa2053]` `castle_view_top` | 0, 660 | PLANTMENU and REIGN: the second is taken to be the castle view's top edge ("The castle, alchemy and the shops"); the first is not decoded. |
| `G[0x3f3e]` … +8 | 1 × 9 | No script reads them by these addresses. |
| `money` `G[0x8ca65]`, `current_degree` `G[0xa40e1]` | 3000, 1 | The money, and the 女神's degree, a DGINIT id ("Items, skills and the battle", "People: units, speakers, voices, class changes and degrees"). When a scene writes a numbered save, it copies them into the shared profile's entry for the slot `G[0xf8019]`, `G[0x7d6 + slot]` and `G[0x6 + slot]`, beside the thumbnail, `G[0x8ca64]` and `installed_appends_mask` (`SC0000@0x1b68b`..`0x1b742`). |
| `GS[0xbb8]` `chapter_title`, `GS[0xbb9]` `chapter_subtitle` | 第○章 and a debug line | The chapter's title and subtitle, which the scenes set (`SC0000@0x1277`, `@0x127c`) and copy into the same entry, `GS[0x3e8 + slot]` and `GS[0x7d0 + slot]` (`SC0000@0x1b6ab`..`0x1b6d4`); INIT's are placeholders. |

TITLE and GAMESTART run INITGAME (`TITLE@0x6dc`, `GAMESTART@0x14b8`). When `system_mode` is 1 (a scene), it clears
`G[0x70801f]`, sets `G[0x708020]` to 1 and `G[0x708021]` to 2 and runs SHOWPOP (`INITGAME@0x0`..`0x1f`), which is not
decoded further. Then it puts unit 1 in `join_unit_ids` `G[0x546ddf]` with `join_count` `G[0x546dff]` 1, clears
`G[0x546de7]`, and runs UNITECH, which adds the listed units to the party (`@0x22`..`0x31`; "People: units, speakers,
voices, class changes and degrees").

### INIT2 (the boot driver)

INIT2 writes its constants, calls the 40 base tables (`INIT2@0x12c`..`0x1a1`), fills slot 0 of the hook chains
(`INIT2@0x1a4`..`0x1fe`, below) and of the script and picture lists (`@0x203`..`0x249`), and then runs op
`0x143 run-mounted-append-autoruns` (`INIT2@0x24e`). The inline arrays' values come from `INIT2.BIN` itself, where
`copy-inline-int-array` reads a block with a count before it at the code offset.

| offset | write | what it is |
|---|---|---|
| `INIT2@0x0`..`0x37` | `scene_graphic_element_numbers` `G[0xf8023]` … `G[0xf802e]` = 101000, 101020, 101100, 101120, 101140, 101160, 101180, 101200, 101220, 101240, 101260, 103000 | The graphic element numbers of a scene's layers, as 珊海王の円環's `scene_graphic_element_numbers`; 8537 reads, SYSTEM4 erases from the first (`SYSTEM4@0x381`..`0x388`). |
| `INIT2@0x3c`..`0x7d` | `GF[0x11]` … `GF[0x1c]`; `quad_alphas` `G[0xf8c48]` … +3 = 255, `quad_colours` `G[0xf8c4c]` … +3 = `0xffffff` | A quad's vertices, as 珊海王の円環's: 1688 reads each. A save keeps no float but the first. |
| `INIT2@0x82`..`0xff` | `rarity_labels` `GS[0x1f5a6]` … = Ｃ, ＵＣ, Ｒ, ＳＲ, ＵＲ, ？ (`0x1f5ad`), 男, 女, 無; `element_names` `GS[0x1f542]` … = 無属, 物理, 地脈, 冷却, 火炎, 電撃, 神聖, 暗黒; `item_book_tab_names` `GS[0x1f5b1]` … = 重要, 素材, 消費, 武器, 盾, 防具, 靴, 装飾, 施設 | The rarities, the sexes, the elements and the item book's tabs ("Items, skills and the battle" below). |
| `INIT2@0x104`, `0x109` | `G[0x510008]` … = 0, 0, −1, 0, 1; `G[0x51000d]` … = 0, 1, 0, −1, 0 | A step's x and y by direction 0 to 4: ATSEEK, BOMBSEEK, CALCSCOPE, FIELD and others index them by a direction (`ATSEEK@0xb4`, `FIELD@0x2210`). |
| `INIT2@0x10e` | `G[0x510012]` … = 1, 0, 0 | BTL, CALCSCOPE, FIELD and USEITEM. Not decoded. |
| `INIT2@0x113`..`0x11d` | `G[0x510015]` `[2][13]` = 100 × 10, 999, 100, 100, then 200 × 10, 999, 200, 200; `G[0x51002f]` … +12 = −99, −99, 0 × 6, 1, 0, 1, 0, 0 | Each copy writes 14 values and the next starts at the 14th: two rows of 13 bounds and a row of 13 minimums by stat. ADDEXP, CALCCC, SETEN, UNITECH and USEITEM read row 0, CALCREVISE row 1 and the minimums (`ADDEXP@0x367`, `CALCREVISE@0xcb8`..`0xcf2`). Not decoded further. |
| `INIT2@0x122` | `item_category_tabs` `G[0x6ff5ac]` + 1 … + 27 = 0, 2, 2, 1, 1, 1, 1, 7, 5, 5, 5, 6, 6, 4, 4, 3 × 12 | The item book's tab of each item category 1 to 27 ("Items, skills and the battle"). |
| `INIT2@0x127` | `G[0x5108a4]` … +4 = `0x5a5a5a`, `0x0068ff`, `0xaa0000`, `0x24aa00`, `0xaa9100` | Five colours BTL draws by an index (`BTL@0x2707`, `@0x2c26`). |
| `INIT2@0x1a4`..`0x1fe` | the 19 chains' slot 0 | "Hook chains" below. |
| `INIT2@0x203`, `0x208` | `facility_kind_scripts` `G[0x702ae7]` + 3 = SHOP, + 6 = REACH | The script a facility of a kind runs: DEAL and REIGN index the list from `G[0x702ae7]` by PLINIT's kind `G[0x7042e1 + facility]` and run the script it holds (`DEAL@0xa2`..`0xc5`, `REIGN@0x109a`); kinds 3 and 6 here, kind 7 `$3$AGENCY` from `$3$AUTORUN` ("The castle, alchemy and the shops" below). |
| `INIT2@0x20d`..`0x230` | `cg_tab_sheets` `G[0x10e384]` … +7 = SO041A … SO041H | The CG gallery's tab pictures, which CGMODE reads by tab (`CGMODE@0xb34`, `@0x1088`); the appends add index 20 (`$1$`), 22, 23 and 24 (`$3$` to `$5$`). |
| `INIT2@0x235`..`0x244` | `replay_page_sheets` `G[0x1224f1]` … +2 = SO042A … SO042C, `G[0x12250f]` = SO042Z | The replay room's page pictures (`HMODE@0xa01`, `@0x14e1`); the appends add index 22 to 24. |
| `INIT2@0x249` | `G[0x122724]` = SO043A | The music room's page picture (MMODE). |
| `INIT2@0x24f`..`0x2b3` | for ids 0 to 999: if `voice_name_colors[id]` < 0 and CVINIT's `G[0x14a8f1 + id]` > 0, copy it and store it | A colour the shared profile left unset (INITCONFIG4's −1) takes CVINIT's once a table gives it one, the appends' settings included. |
| `INIT2@0x2b6`..`0x2dc` | if `G[0xb226]`: SETSTAGE, SETMAPTEX, SETHALLTEX, SETOBJ, DRAWMAP, RESETMAPAN; else if `G[0x9346a]`: SETREIGNTEX, RESETREIGNAN | On a load inside a stage INIT2 rebuilds the stage from the saved state ("Stages and their maps" below), and on a load in the castle its map's textures. On a cold boot both cells are 0. |
| `INIT2@0x2df`..`0x2ed` | if `system_mode` is 1: SETWEATHER | A load inside a scene sets the weather again. |
| `INIT2@0x2f0` | `G[0xf7ff1]` = 1 | Set at the end of every boot and load, one cell above the prefix. No script reads it. |

### The appends' drivers

Op `0x143` runs the AUTORUN of each mounted append, in selector order. amayui's install has five, so it runs
`$1$AUTORUN` to `$5$AUTORUN`. Each:

1. Calls its 39 fragments in INIT2's order (`@0x0`..`0x72`), with no test before any of them.
2. Puts its own scripts and pictures in its slot of the hook chains and lists (`@0x75`..`0xcf` for the 19 chains, then
   `$1$AUTORUN@0xd4`, `@0xd9`, `$3$AUTORUN@0xd4`..`0xde`, `$4$AUTORUN@0xd4`, `@0xd9`, `$5$AUTORUN@0xd4`, `@0xd9`,
   below).
3. Sets its bit of `installed_appends_mask` `G[0x7087f5]` (`bit-set (global-int 0x7087f5) 0x1`, `$1$AUTORUN@0xde`;
   `0x2`, `$2$AUTORUN@0xd4`; `0x3`, `$3$AUTORUN@0xef`; `0x4`, `$4$AUTORUN@0xde`; `0x5`, `$5$AUTORUN@0xde`). 684 reads:
   the scenes, TITLE, SAVE and GAMESTART, which compares it with the mask GAMECLEAR stores in the shared profile
   (`GAMESTART@0x6`..`0x69`, `GAMECLEAR@0xf7c`). The cell lies above the prefix, so the drivers set it again on every
   boot and load.

`$3$AUTORUN` also runs `reset-sound-list` and `add-to-sound-list` once each (ops `0x1d7` and `0x1d8`, `$3$AUTORUN@0xe3`,
`@0xe8`; [the engine notes](engine-re.md), "珊海王の円環 against 天結いキャッスルマイスター, triaged").

These fragments write nothing, each a bare `exit`:

- `$1$` (17): WDINIT, LKINIT, DPINIT, RCINIT, SHINIT2, ILINIT, AFINIT, DGINIT, LAINIT, OBINIT, CDINIT2, OPINIT1,
  OPINIT2, GSINIT, SPINIT, MUINIT, VIINIT.
- `$2$` (24): CTINIT, AMINIT2, LKINIT, DPINIT, RCINIT, SHINIT2, ILINIT, AFINIT, DGINIT, LAINIT, OBINIT, RTINIT, CVINIT,
  OPINIT1, OPINIT2, GSINIT, EUINIT, CGINIT, SPINIT, MUINIT, FAINIT, VIINIT, CIINIT, BTANINIT2.
- `$3$` (13): LKINIT, RCINIT, SHINIT2, ILINIT, AFINIT, DGINIT, LAINIT, OPINIT1, OPINIT2, GSINIT, MUINIT, VIINIT,
  BTANINIT2.
- `$4$` (22): CTINIT, PLINIT, AMINIT2, LKINIT, DPINIT, IMINIT, RCINIT, SHINIT2, ILINIT, AFINIT, OFINIT, DGINIT, LAINIT,
  OBINIT, CVINIT, OPINIT1, OPINIT2, GSINIT, EUINIT, MUINIT, VIINIT, CIINIT.
- `$5$` (16): LKINIT, DPINIT, RCINIT, SHINIT2, ILINIT, AFINIT, DGINIT, LAINIT, OBINIT, OPINIT1, OPINIT2, GSINIT, EUINIT,
  MUINIT, VIINIT, BTANINIT2.

None writes below the saved prefix. Checked against the executed image, a fragment changes cells an earlier layer
wrote in two ways only. `$1$CTINIT`, `$3$CTINIT` and `$5$CTINIT` change 61 cells of the castle's map that the base
wrote ("The castle, alchemy and the shops" below). And the fragments of EBINIT and DIINIT set bits in 16 cells of
`item_source_bits` `G[0x50effa + item]` that SHINIT2, DIINIT and ALINIT set bits in, in the base: `$1$EBINIT` five of
DIINIT's, `$2$EBINIT` three of ALINIT's, `$3$EBINIT` one of DIINIT's and one of SHINIT2's, `$4$EBINIT` one of
SHINIT2's, and `$5$DIINIT` four of SHINIT2's and the one `$4$EBINIT` set. A `bit-set` adds its source's bit to the
item's cell, so no layer undoes another's ("The castle, alchemy and the shops" below).

### Hook chains

INIT2 and the appends fill arrays of 32 slots, one slot per layer: slot 0 is the base game's entry and slot n append
n's. A walker loops an index from 0 to 31 and runs every nonzero slot (`call-script (local-ptr …)`), so the order is
**base, `$1$` … `$5$`** (`SETADVFLAG@0x0`..`0x35` is the plain form). The fragments' names are the call-script names
of the ids the drivers write (`$1$SCJUMP` is `0x100019b`, and so on in the drivers' order). Every driver fills all 19
chains; a fragment that is a bare `exit` is an empty stub. The chains lie back to back, 0x20 apart, from
`G[0x708876]` to `G[0x708ad5]`; two groups of them are walked as the rows of one block, `[2][32]` from `G[0x708876]`
and `[5][32]` from `G[0x7088b6]`, by a row the walker names.

| chain | slot 0 (`INIT2`) | slots 1 to 5 | walked by |
|---|---|---|---|
| `close_chain_script_ids` `G[0x708876]` | CLOSE (`@0x1e0`) | `$n$`CLOSE (`@0xb1`) | row 0 of the `[2][32]` block: `ALLMAP@0x36` |
| `start_chain_script_ids` `G[0x708896]` | START (`@0x1e5`) | `$n$`START (`@0xb6`) | row 1: `REIGN@0x5c` |
| `stageready_chain_script_ids` `G[0x7088b6]` | STAGEREADY (`@0x1ea`) | `$n$`STAGEREADY (`@0xbb`) | row 0 of the `[5][32]` block: FIELD's walk `FIELD@0x3e24`, the row set first (`FIELD@0xdf9`) |
| `stageclose_chain_script_ids` `G[0x7088d6]` | STAGECLOSE (`@0x1ef`) | `$n$`STAGECLOSE (`@0xc0`) | row 1: the same walk (`FIELD@0x10ab7`) |
| `stageround_chain_script_ids` `G[0x7088f6]` | STAGEROUND (`@0x1f4`) | `$n$`STAGEROUND (`@0xc5`) | row 2: the same walk (`FIELD@0xb76e`) |
| `stageraid_chain_script_ids` `G[0x708916]` | STAGERAID (`@0x1f9`) | `$n$`STAGERAID (`@0xca`) | row 3: the same walk (`FIELD@0xccc2`) |
| `setstageflag_chain_script_ids` `G[0x708936]` | SETSTAGEFLAG (`@0x1fe`) | `$n$`SETSTAGEFLAG (`@0xcf`) | row 4: `FIELD@0xcd6d` |
| `sunset_chain_script_ids` `G[0x708956]` | SUNSET (`@0x1db`) | `$n$`SUNSET (`@0xac`) | `ADDPROG@0x136` |
| `ready_chain_script_ids` `G[0x708976]` | READY (`@0x1d6`) | `$n$`READY (`@0xa7`) | `SETADVFLAG@0x1d` |
| `scjump_chain_script_ids` `G[0x708996]` | SCJUMP (`@0x1a4`) | `$n$`SCJUMP (`@0x75`) | ALLMAP (`@0xc5`, `@0x2ad`, `@0x352`), FIELD (`@0x2fe`, `@0x738a`, `@0xcd10`, `@0x10d05`), REIGN (`@0xc5`, `@0x1f7c`, `@0x1fdd`, `@0x228d`), SELSTAGE (`@0xcc4`) and STUDIO |
| `btaninit_chain_script_ids` `G[0x7089b6]` | BTANINIT (`@0x1a9`) | `$n$`BTANINIT (`@0x7a`) | `BTL@0x456b`, `@0x4641` |
| `ccinit_chain_script_ids` `G[0x7089d6]` | CCINIT (`@0x1b3`) | `$n$`CCINIT (`@0x84`) | `CALCCC@0x40` |
| `aminit_chain_script_ids` `G[0x7089f6]` | AMINIT (`@0x1ae`) | `$n$`AMINIT (`@0x7f`) | `ALLMAP@0x140` |
| `cdinit_chain_script_ids` `G[0x708a16]` | CDINIT (`@0x1b8`) | `$n$`CDINIT (`@0x89`) | `FIELD@0x9ea3` |
| `mpinit_chain_script_ids` `G[0x708a36]` | MPINIT (`@0x1bd`) | `$n$`MPINIT (`@0x8e`) | `SETFIELD@0x33` |
| `stinit_chain_script_ids` `G[0x708a56]` | STINIT (`@0x1c2`) | `$n$`STINIT (`@0x93`) | `SETSTAGE@0x169` |
| `shinit_chain_script_ids` `G[0x708a76]` | SHINIT (`@0x1c7`) | `$n$`SHINIT (`@0x98`) | `SHOP@0xbcd` |
| `drinit_chain_script_ids` `G[0x708a96]` | DRINIT (`@0x1cc`) | `$n$`DRINIT (`@0x9d`) | `SETDRILL@0x5d` |
| `setl2dmoc_chain_script_ids` `G[0x708ab6]` | SETL2DMOC (`@0x1d1`) | `$n$`SETL2DMOC (`@0xa2`) | `BTL@0x1f25`, `@0x36df`, `INFOEN@0x1f80`, `TITLE@0x82e` |

Of the 95 fragments in slots 1 to 5, 37 are bare `exit`s: every layer of CLOSE, START, SUNSET and SHINIT, `$1$`,
`$2$`, `$4$` and `$5$` of DRINIT, `$1$` to `$4$` of READY, `$2$` and `$4$` of AMINIT, CCINIT and STAGEROUND, `$2$` of
SETSTAGEFLAG and STAGEREADY, and `$1$` of STAGERAID.

The picture lists the drivers fill:

| list | slot 0 | slots 1 to 5 | read by |
|---|---|---|---|
| `G[0x708816]` `int[32]` | none | `$1$SO017.AGF` (`$1$AUTORUN@0xd4`) | `BTL@0x1dc8`: each set slot loaded as a picture. Not decoded further |
| `cg_tab_sheets` `G[0x10e384]` | SO041A … SO041H | `$1$SO041A` at index 20, `$3$`, `$4$` and `$5$SO041A` at 22 to 24 | CGMODE, by tab |
| `replay_page_sheets` `G[0x1224f1]` | SO042A … SO042C, SO042Z at index 30 | `$3$`, `$4$` and `$5$SO042A` at index 22 to 24 | HMODE, by page |
| `facility_kind_scripts` `G[0x702ae7]` | SHOP (kind 3), REACH (kind 6) | `$3$AGENCY` (kind 7) | DEAL and REIGN, by a facility's kind |

## Scenes, extras and progression

This part covers how a scene is chosen and played, the flags that record it, and the tables of the extras room, the
options screen, the new-game screen and the information books: SCINIT, SCJUMP and its five layers, the READY chain,
EUINIT, CGINIT, SPINIT, MUINIT, OPINIT1, OPINIT2, GSINIT, VIINIT, CIINIT, BIINIT and FAINIT. The hook chains
`scjump_chain_script_ids` `G[0x708996]` and `ready_chain_script_ids` `G[0x708976]` are described under "Boot", and so
are the option value cells CONFIG1 changes. Every table here lies above the saved prefix, so none of them is saved; what
the game keeps of them is listed at the end ("What is saved").

### The mode loop and the scene pass (SYSTEM4)

After TITLE, SYSTEM4 loops over `system_mode` `G[0x0]` (`SYSTEM4@0x2c5`..`0x79e`). Before each mode it takes the next
queued scene: while `scene_queue_index` `G[0x76f1]` is below `scene_queue_count` `G[0x76f0]`, it sets `system_mode` to 1
and `current_scene_id` `G[0x3f3c]` to `scene_queue[index]`, `G[0x4fe0 + index]` (`@0x2cc`..`0x2f2`). At the end of the
queue it clears both and takes `system_next_mode` `G[0x1]` if that is above 0 (`@0x2f5`..`0x30d`). Mode 1 is the scene
pass; 2 runs ALLMAP, 3 REIGN, 4 FIELD, 6 NOVEL, 7 STUDIO and 8 DEAL (`@0x71d`..`0x792`). Any other value ends the game
(`throw-exit-request`, `@0x79d`); only BTL sets 5, for the fight it runs. The world map's tables are under "The field:
digging, cards, missions and the world map", a stage's under "Stages and their maps" and the castle's under "The castle,
alchemy and the shops"; this part keeps to what those modes do with SCJUMP.

A scene pass (`SYSTEM4@0x312`..`0x71a`):

1. Unless `scene_run_mode` `G[0x708ad6]` is set, `current_scene_script_id` `G[0x1394]` =
   `scene_script_ids[current_scene_id]` (`@0x320`..`0x335`), SC0000 (0x73) where that is 0 (`@0x33a`..`0x348`).
2. With `scene_over_screen` `G[0x4fd9]` set it erases only the elements 0x18a88..0x30d40, the mode's screen staying
   under the scene (`@0x37a`..`0x388`); in a run mode it then lays the picture `G[0x708ada]` or a grey screen over it
   (`@0x38d`..`0x3c4`). Otherwise it clears the retained objects and lays a full-screen polygon (`@0x3d8`..`0x43f`). It
   runs SETCHARM (`@0x459`), clears the ADV cells, sets the font and calls the script (`@0x546`).
3. Back from it, it releases the sound channels (`@0x559`..`0x565`) and the retained pictures (`@0x5ce`..`0x65b`).
   Unless `G[0x708024]`, `scene_run_mode`, `debug_reign_active` `G[0x708ad8]`, `debug_battle_active` `G[0x708ad7]` or
   `extras_room_active` `G[0xf8009]` is set, it sets `scene_seen_flags[current_scene_id]` for a number 0 to 9999 and
   stores it in the shared profile (`@0x67a`..`0x6ef`).
4. It runs SETFATE, which works out the objectives (FAINIT below) (`@0x6f3`).
5. While the queue is in use it moves the index on (`@0x6f6`..`0x6fd`); otherwise `system_mode` takes `system_next_mode`
   if that is above 0 (`@0x707`..`0x715`).

`scene_over_screen` is the walker's: ALLMAP (`@0x18ae`), REIGN (`@0x3d19`) and FIELD (`@0x10d33`) copy the chosen
scene's `scene_over_screen_flags` cell into it after a walk, and set `system_next_mode` to their own mode, 2, 3 and 4
(`ALLMAP@0x18a9`, `REIGN@0x3d14`, `FIELD@0x10d2e`). DEAL, FIELD and REIGN clear it (`DEAL@0xe`, `FIELD@0x346`,
`REIGN@0x18`). `current_scene_script_id` is also written by TITLE (`@0x74e`, `@0x76c`), and NOVEL uses it. The run
switches:

| cell | name | set by | what it changes |
|---|---|---|---|
| `G[0x708ad6]` | `scene_run_mode` | 1 `TITLE@0x717`, the title's debug start of scene 0 (`scene_over_screen` from `G[0xf8c52]`, the script from the shared profile, `@0x721`..`0x732`); −1 `TITLE@0x742`, `@0x760` for DEBUGADV and DEBUGADV2 (0x4f97, 0x4f98); −1 `HMODE@0xbb8` for a replay's setup, 0 at `HMODE@0xdb8` before its call | the pass keeps `current_scene_script_id` and marks nothing seen |
| `G[0x708ad7]` | `debug_battle_active` | 1 `TITLE@0x7a9` and 2 `TITLE@0x7c1` around DEBUGBTL and BTL, 0 after (`@0x7b4`, `@0x7cf`) | nothing marked seen |
| `G[0x708ad8]` | `debug_reign_active` | `DEBUGREIGN@0x1ce` | ALLMAP and REIGN skip the SCJUMP walk (`ALLMAP@0x9a`, `REIGN@0x9a`); the books show every entry (`INFO@0x65c`, `INFOFA@0x88b`); nothing marked seen |
| `G[0x708024]` | | 1 `GAMESTART@0x874` while it applies a carry-over (0 at `@0xe23`), `FELLOW@0x4772` (0 at `@0x4824`), `DEBUGFIELD@0x0`, `DEBUGREIGN@0x0` | nothing marked seen; its other readers (ADDITEM, ADDSKILL, ALCHEMY, BTL …) are not traced |
| `G[0xf8009]` | `extras_room_active` | 1 `ROOM@0x0` | nothing marked seen |

### SCINIT (scenes)

Leader `G[0xf8fa9]`, capacity 10000. 884 scene ids are set, 0 to 6876: 741 by the base table (0 to 6814), 31 by
`$1$SCINIT` (330 to 6837), 6 by `$2$SCINIT` (1830 to 3330), 70 by `$3$SCINIT` (840 to 6853), 14 by `$4$SCINIT` (1860 to
6876) and 22 by `$5$SCINIT` (370 to 6323). By thousands: 137 in 0xxx, 82 in 1xxx, 137 in 2xxx, 95 in 3xxx, 159 in 4xxx,
88 in 5xxx, 186 in 6xxx. No layer writes an id an earlier layer wrote; within a layer some ids are written twice (the
base table writes 778 records for its 741 ids, `$1$` 32, `$3$` 76, `$4$` 15), and the last write stands. One scene
script holds several numbers: the tables name 175 scripts, the appends' among them (`$1$SC0330` …).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0xf8fa9]` | 1 |  | 884 | 115..83886741, 175 distinct | `scene_script_ids`: the script that plays the scene, a packed script id (115 is `SC0000.BIN`; an append's scenes carry its selector in the top byte). The pass copies it into `current_scene_script_id` (`SYSTEM4@0x32e`), its only reader |
| `G[0xfb6b9]` | 1 |  | 884 | 1..15, 15 distinct | `scene_offer_contexts`: the SCJUMP context whose rules offer the scene. No script reads it. For 1122 of the 1151 pairs of a rule and its scene it names the rule's context; 11 pairs of context 7 rules name 9, the other 18 differ one or a few each |
| `G[0x1004d9]` | 1 |  | 373 | 1 | `scene_over_screen_flags`: 1 on a scene played over the walker's screen (307 base, 14 `$1$`, 32 `$3$`, 9 `$4$`, 11 `$5$`, scenes 2500 to 6876). ALLMAP, REIGN and FIELD copy it into `scene_over_screen` (above); `REIGN@0xee` also tests it on entry |
| `G[0x102be9]` | 2 | 0..1 | 174 | 1..99, 19 distinct | `scene_marks`: column 0 a character, 1 to 99, whose face REIGN draws on the castle map for the scene in its local 0x304, through `G[0xd9d6e + 1000 + c]` and the picture `G[0x14a509 + c]` (`REIGN@0x2e6c`..`0x2f11`); column 1 (173 scenes) an icon 1 to 5, cut from texture 0x49 in 51-pixel cells (`REIGN@0x2f18`..`0x2f74`). Scenes 1486 to 6141 |

The arrays lie 10000 apart. The third, `G[0xfddc9]`, is neither written nor read. There is no title array: the titles
are only the scene scripts' comments.

The scene scripts branch on `current_scene_id` (`SC0000@0x11e2`..`0x1260`). Each branch sets the scene's played flag,
then has a comment `▼Gnnnn　　<title>` (`SC0000@0x126e` sets `G[0x13d7]` before ▼G0000 プロローグ, `@0x129f` `G[0x13d8]` before
▼G0001 序章：遺跡に入る). The scripts hold 1780 such comments, numbers 0 to 8161; 1762 of them follow a write of their own flag.
46 SCINIT scenes are offered by no rule of any layer (773, 2124, 2125, 2592, 2681, 3348, 4078, 4102 …); every scene a
rule offers is in SCINIT.

### SCJUMP (the scene dispatch)

`SCJUMP` and its layers are in `scjump_chain_script_ids` (see "Boot"). A walker sets `scjump_context_id` `G[0x3f3d]`,
copies `system_mode` into `system_base_mode` `G[0x2]` when that is not 1, runs SETADVFLAG and, unless
`debug_reign_active`, walks the chain with the index `scjump_chain_index` `G[0xf807f]` (`ALLMAP@0x7f`..`0xdd`).
SETADVFLAG walks `ready_chain_script_ids`, then sets `scjump_priority` `G[0xf8080]` to `0x7fffffff` and
`scene_queue_count` to 0. For context 12 it fills `scjump_facility_scenes` `G[0xa1ea]` with −1 and
`scjump_facility_priorities` `G[0xf8469]` with `0x7fffffff`, 1000 each; for context 13 `scjump_character_scenes`
`G[0xa5d2]` and `scjump_character_priorities` `G[0xf8851]` the same way (`SETADVFLAG@0x0`..`0x8b`). ALLMAP, REIGN,
FIELD, SELSTAGE and STUDIO call it (`ALLMAP@0x1964`, `REIGN@0x3dd5`, `FIELD@0x10f73`, `SELSTAGE@0x2af4`,
`STUDIO@0x1be`).

| context | set by |
|---|---|
| 1 | `ALLMAP@0x7f`, the world map |
| 2 | `FIELD@0xb779` |
| 3 | `FIELD@0x8660` |
| 4 | `FIELD@0x8694`, `@0x91fd` |
| 5 | `FIELD@0x9195`, after CHECKMISSION |
| 6 | `FIELD@0x733a`, `@0xacb3` |
| 7 | `FIELD@0x844d`, `@0xacf8`, after BTL |
| 8 | `FIELD@0x841c`, `@0xace3`, after BTL |
| 9 | `FIELD@0x6818`, `@0x6915`, `@0x6a01`, `@0x71f1` (after ADDEXP), `@0x858e` |
| 10 | `FIELD@0x10cbf`, after STAGECLEAR and DIG |
| 11 | `ALLMAP@0x267`, `@0x30c`; `FIELD@0x2b8`; `SELSTAGE@0xc7e`, `@0xd23`, `@0x11e7`, `@0x12aa` |
| 12 | `REIGN@0x1f36`, the castle's facilities |
| 13 | `REIGN@0x1f97`, the castle's characters |
| 14 | `REIGN@0x7f`, on entering the castle |
| 15 | `REIGN@0x2247`; `STUDIO@0xd7` |

SCJUMP dispatches on the context (`SCJUMP@0x0`..`0xd2`) to a block of rules; every block ends at `label_1a1d0`. Each
layer has the same dispatch. A rule takes one of three forms:

```
contexts 1 to 11 and 14 (SCJUMP@0xd5..0xfb):
    if (tests && scjump_priority > P) { system_mode = 1; current_scene_id = SCENE; scjump_priority = P }
contexts 12 and 13 (SCJUMP@0x2510..0x254d), slot k:
    if (tests && priorities[k] > P) { priorities[k] = P; scenes[k] = SCENE }
context 15 (SCJUMP@0x6470..0x64cc):
    if (tests && scjump_priority >= 0) {
        if (scjump_priority > 0) { scjump_priority = 0; scene_queue_count = 0 }
        if (scene_queue_count < 10000) scene_queue[scene_queue_count++] = SCENE
    }
```

So in contexts 1 to 11 and 14 one scene is chosen: the lowest P that holds, the first rule at equal P, and SYSTEM4 plays
it next. Context 12 keeps one scene per facility slot, context 13 one per character slot; REIGN offers them. When the
player picks a facility whose slot holds a scene (the castle grid `G[0xa2054]` names the facility), REIGN sets
`current_scene_id` to it, `system_base_mode` to 3, `G[0x3]` to `system_mode` and `system_mode` to 1
(`REIGN@0xfde`..`0x1011`); it walks its character list `G[0x934c5]` with `scjump_character_scenes` the same way
(`REIGN@0x4fb`..`0x56b`, `@0x1561`..`0x1585`). Context 15 queues every scene whose rule holds, in rule order.

| layer | rules | by context (rules / scenes) |
|---|---|---|
| SCJUMP | 958 | 1: 71 / 70; 2: 93 / 86; 3: 20 / 17; 4: 11 / 11; 5: 9 / 5; 6: 89 / 41; 7: 112 / 49; 8: 112 / 16; 9: 124 / 100; 10: 2 / 2; 11: 56 / 56; 12: 70 / 68; 13: 79 / 76; 14: 39 / 37; 15: 71 / 71 |
| `$1$SCJUMP` | 34 | 1: 3; 2: 5; 5: 1; 7: 6 / 3; 9: 7; 11: 3; 12: 3; 13: 1; 14: 2; 15: 3 |
| `$2$SCJUMP` | 6 | 12: 3; 13: 2; 15: 1 |
| `$3$SCJUMP` | 110 | 2: 14; 6: 2 / 1; 7: 16 / 8; 8: 38 / 5; 9: 3; 11: 3; 12: 9; 13: 7; 14: 2; 15: 16 |
| `$4$SCJUMP` | 15 | 2: 2; 7: 2 / 1; 8: 2 / 1; 9: 4 / 2; 12: 1; 15: 4 |
| `$5$SCJUMP` | 28 | 1: 3; 2: 5; 7: 4 / 2; 8: 8 / 4; 11: 3; 13: 4; 14: 1 |

The priorities: contexts 2 to 10 and 15 use 0 (context 7 also 10 in eight rules); contexts 1, 11, 12, 13 and 14 mostly
10 (context 1 also 1 and 9, 12 also 11, 13 also 0, 14 also 9). Context 12's base rules fill ten facility slots (1, 2, 4,
7, 9, 10, 12, 13, 32, 34; slot 4 by 21 rules), the layers add slots 124, 126, 127 and 136; context 13's fill character
slots 1 to 10 and 99, the layers add 21, 23 and 25. The base rules make 3594 tests besides the priority, 1781 of them on
played flags.

### SETADVFLAG and the READY chain

Before every walk SETADVFLAG runs each script of `ready_chain_script_ids` (`SETADVFLAG@0x0`..`0x35`). Its slots hold
READY and the layers' READY (see "Boot"). They keep three event flags inside `scene_played_flags`:

- READY: once flag 505 (`G[0x15d0]`) is 1, each time `G[0x8ca64]` (which ADDPROG adds to, `ADDPROG@0x5`) differs from
  flag 8007 (`G[0x331e]`), it copies it there, clears flag 8009 (`G[0x3320]`) and adds 1 to flag 8008 (`G[0x331f]`); at
  2 it sets flag 8009, at 3 or more it sets flag 8009 and clears flag 8008 (`READY@0x0`..`0x56`).
- `$5$READY`: when flag 8001 (`G[0x3318]`) is 1 and flag 7146 (`G[0x2fc1]`) is 0 and the movie ED2.MPG (0x4e2e) is
  unlocked in the catalog, it sets flag 7146 (`$5$READY@0x0`..`0x28`).
- `$1$READY` to `$4$READY` only exit.

### The played and seen flags

`scene_played_flags` `G[0x13d7]` [10000] holds the played scenes and the game's other event flags by number: a scene's
branch sets its cell (above). SCJUMP's tests, SETFATE's conditions (a condition v is flag v − 1, FAINIT below) and READY
read it. Flag n is `G[0x13d7 + n]`. It is saved.

`scene_seen_flags` `G[0xa44ca]` [10000] holds the scenes seen, by scene number, in the shared profile. The pass sets and
stores it (above), and so do NOVEL (`@0x407`) and HMODE (`@0xfda`). INFO loads all 10000 from the shared profile
(`INFO@0x538`..`0x55f`), and the glossary's and profiles' conditions read it (`INFOVO@0xb1a`, `INFOCH@0xca7`,
`INFO@0x633`, `@0x735`): condition v is scene v − 1. 186 reads in eight scripts (DEBUGADV, DEBUGADV2, HMODE, INFO,
INFOCH, INFOVO, NOVEL, SYSTEM4). It is saved.

### EUINIT (the extras room's guides)

Leader `G[0x122795]`, capacity 10. Three guides: 1 by the base table, 2 by `$1$EUINIT`, 3 by `$3$EUINIT`; `$2$`, `$4$`
and `$5$EUINIT` are empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x122795]` | 1 |  | 3 | 2..25, 3 distinct 2×1, 20×1, 25×1 | `room_guide_character_ids`: the guide's character (20, 2, 25), whose voice setting ROOM reads (`G[0x52a49c + c]`, `G[0x14acdc + c]`, `ROOM@0x6a3`..`0x732`) |
| `G[0x12279f]` | 1 |  | 3 | 30..50, 2 distinct 30×1, 50×2 | `room_guide_weights`: the guide's chance (50, 50, 30) |
| `G[0x1227a9]` | 1 |  | 3 | 19661..50331993, 3 distinct | `room_guide_pictures`: the guide's picture (CS020BAF.AGF, `$1$CS002CAS`, `$3$CS025AAD`), centred on x 280 and standing on the screen's bottom edge (`ROOM@0x789`..`0x7a5`, `@0x8b4`..`0x8de`) |
| `G[0x1227b3]` | 5 | 0..4 | 3 | 19662..50333107, 15 distinct | `room_guide_voices`: five voices a guide (EUA0088.OGG to EUA0092.OGG; `$1$FIA…E`, `$3$YUE…`); ROOM plays the one its local 0x112 names unless the voice setting's cell `G[0x3b4e + …]` mutes it (`ROOM@0x691`..`0x764`) |

ROOM first picks a guide: when `game_cleared_bits` `G[0xa9bc]` is set (GAMECLEAR sets its bit 0 and keeps it in the
shared profile, `GAMECLEAR@0xdf6`..`0xdfe`), a weighted draw among the guides with a character (`ROOM@0xa`..`0xc3`,
`random-modulo` at `@0x7b`); otherwise guide 1. Then it runs SETMEMOIR (`@0xfe`). The voice settings the guide's voice
is checked against are under "People: units, speakers, voices, class changes and degrees".

### CGINIT (the CG gallery)

Leader `G[0x107a0c]` (three cells an id), capacity 3000. 1270 entries, ids 1 to 1270: 1138 by the base table, 11 by
`$1$CGINIT` (1139 to 1149), 43 by `$3$CGINIT` (1150 to 1192), 23 by `$4$CGINIT` (1193 to 1215), 55 by `$5$CGINIT` (1216
to 1270); `$2$CGINIT` is empty. The base table's entries fill tabs 1 to 8 (131, 127, 193, 154, 172, 146, 130 and 85
entries), each append one tab of its own: 21, 23, 24 and 25.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x107a0c]` | 3 | 0..2 | 1270 | 61..83886919, 2596 distinct | `cg_gallery_pictures`: 0 the CG (EV….AGF), 1 its thumbnail (EVT….AGF), 2 (430 entries, 60 distinct) the save picture (EVM….AGF). CGVIEWER draws 0 and 1 (`CGVIEWER@0x10c4`..`0x1440`); SETMEMOIR unlocks by 0; while the CG on show, `G[0xa9ba]`, is an entry's column 0, SAVE and 339 scene scripts draw its column 2 in place of the screen (scaled to 1280 × 720 when it is another size) and make the slot's 320 × 180 thumbnail from it (`SAVE@0x106a`..`0x1165`, `SN0000@0x2f3d`..`0x3025`) |
| `G[0x109d34]` | 1 |  | 1270 | 1..25, 12 distinct | `cg_gallery_tabs`: the tab, 1 to 25 |
| `G[0x10a8ec]` | 1 |  | 1270 | 1..20, 20 distinct | `cg_gallery_pages`: the page in the tab, 1 to 20 |
| `G[0x10b4a4]` | 1 |  | 1270 | 1..31, 31 distinct | `cg_gallery_slots`: the place on the page, 1 to 31; 0 leaves the entry out (`SETMEMOIR@0x50`) |
| `G[0x10cc14]` | 1 |  | 1 | 300 | `cg_view_offset_y`: CGVIEWER places the picture at minus it (`CGVIEWER@0x19a0`..`0x1a05`); only entry 1079 has one |
| `G[0x10d7cc]` | 1 |  | 6 | 11887..17011, 3 distinct | `cg_gallery_alt_unlocks`: a second picture that unlocks the entry when its CG is not (CIC…B.AGF, CS….AGF; base entries 561 to 900) (`SETMEMOIR@0xc6`..`0xe9`) |

The arrays lie 3000 cells an array apart (9000 for the first). `cg_view_offset_x` `G[0x10c05c]`, between the slots and
`cg_view_offset_y`, is read by CGVIEWER the same way (`CGVIEWER@0x198d`) and never written.

SETMEMOIR (run by ROOM) files the entries (`SETMEMOIR@0x0`..`0x173`): it zeroes `cg_gallery_grid` `G[0x10e3af]`
[40][2000] and the counts, then for each id with a slot puts the id at [tab − 1][100 × (page − 1) + slot − 1] when that
cell is still 0, or −1 when neither its CG nor its alternative is unlocked; `cg_page_seen_counts` `G[0x121c2f]` and
`cg_page_entry_counts` `G[0x121f4f]` [40][20] count the unlocked and all entries of each page, `cg_seen_count`
`G[0x10e3ad]`, `cg_entry_count` `G[0x10e3ae]` and `cg_seen_percent` `G[0x10e3ac]` the whole gallery; CGMODE draws the
three (`CGMODE@0xeb1`..`0xee0`). The tabs' pictures are `cg_tab_sheets` `G[0x10e384]`, which INIT2 and the appends'
drivers write (under "Boot") and CGMODE draws (`@0xb34`, `@0x1088`).

### SPINIT (the scene replays)

Leader `G[0x122271]`, capacity 320 (40 pages of 8; id = 8 × page + slot). 29 entries: 23 by the base table (pages 0 and
1 full, page 2 slots 0 to 3, page 30 slots 0 to 2), 2 by `$3$SPINIT` (page 22), 1 by `$4$SPINIT` (page 23) and 3 by
`$5$SPINIT` (page 24); `$1$` and `$2$SPINIT` are empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x122271]` | 1 |  | 29 | 1494..83886681, 29 distinct | `replay_entries`: a replay script (SP….BIN, 26) or a movie (OP.MPG, ED.MPG and a third ED movie on page 30) |
| `G[0x1223b1]` | 1 |  | 29 | 1..2, 2 distinct 1×3, 2×26 | `replay_kinds`: 1 a movie, which HMODE plays with `play-modal-movie-to-surface` (`HMODE@0x907`, `@0x1000`..`0x104e`); 2 a script, which HMODE runs as a scene: `system_mode` 1, `scene_run_mode` −1, then 0 and the call (`HMODE@0xb39`..`0xbb8`, `@0xdb8`..`0xdc8`) |

SETMEMOIR sets `replay_seen_flags` `G[0x12251c]` [40][8] for each entry unlocked in the catalog and counts them into
`replay_seen_count` `G[0x12251a]`, `replay_entry_count` `G[0x12251b]` and `replay_seen_percent` `G[0x122519]`
(`SETMEMOIR@0x17a`..`0x22a`); HMODE reads the flags (`@0x8e5`, `@0x156f`) and draws the counts (`@0x12be`..`0x12ed`).
The pages' pictures are `replay_page_sheets` `G[0x1224f1]`, which INIT2 and the appends' drivers write (under "Boot")
and HMODE draws (`@0xa01`, `@0x14e1`).

### MUINIT (the music room)

Leader `G[0x12265c]`, capacity 100. 36 tracks, ids 1 to 36, all by the base table; the five layers are empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x12265c]` | 1 |  | 36 | 2..10737, 36 distinct | `music_unlock_resources`: the catalog resource that unlocks the track (BGM….OGG for 33; the scripts OP.BIN, ED.BIN and a second ED script for 3) (`SETMEMOIR@0x262`..`0x277`) |
| `G[0x1226c0]` | 1 |  | 36 | 2..52, 36 distinct | `music_bgm_numbers`: the BGM MMODE plays (`MMODE@0x636`, `@0x63d`) |
| `GS[0x3628]` | 1 |  | 36 | 『infinite knots Ga… / 『現に輝いて』 / 『大地を駆ける城砦』 | `music_titles`: the track's title. No script reads it; MMODE draws pictures only |

SETMEMOIR fills `music_unlocked_tracks` `G[0x122731]` [100], the track at each position when it is unlocked, and counts
`music_unlocked_count` `G[0x12272f]`, `music_track_count` `G[0x122730]` and `music_unlocked_percent` `G[0x12272e]`
(`SETMEMOIR@0x231`..`0x2ae`). MMODE's page picture is `music_page_sheet` `G[0x122724]` (under "Boot"; `MMODE@0x800`).

### OPINIT1 and OPINIT2 (the options screen)

OPINIT1: leader `G[0x127220]`, capacity 4000, 100 items a page; an item is 100 × page + item. 63 items on 13 pages: 1 (5
items), 2 (7), 3 (5), 4 (5), 6 (7), 7 (5), 8 (5), 9 (6), 10 (4), 11 (1), 12 (2), 13 (7) and 31 (4). Only the base table
writes; the layers of both tables are empty. The controls and their ranges are indexed 200 × page + item, so the
inference puts those arrays off the grid; the table below gives them by hand.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x127220]` | 1 (100 a page) | 63 | 1..6 | `option_item_tabs`: the tab the item shows on; CONFIG1 lists the items whose tab is `config_open_tab` `G[0x12721e]` + 1 (`CONFIG1@0x12ce`..`0x12e7`). Tab 5 is page 31's, which CONFIGCV shows |
| `G[0x1281c0]` | 1 (100 a page) | 63 | 1..70, 13 distinct | `option_item_sort_codes`: the item's order in its page; CONFIG1 sorts by page order × 0x10000 + this (`CONFIG1@0x1303`..`0x133e`) |
| `GS[0x4a14]` | 1 (100 a page) | 63 | ウィンドウ表示 / オートセーブの実行 … | `option_item_names` (`CONFIG1@0x2e37`, `CONFIGCV@0xd3f`) |
| `GS[0x59b4]` | 2 (200 a page) | 63 | ゲーム画面の表示方式を変更 / ＯＦＦでフルスクリーン表示 … | `option_item_descriptions`: two help lines at 200 × page + 2 × item + k, the second written for 46 items (`CONFIG1@0x343d`, `@0x345f`) |
| `G[0x129160]` | 1 (200 a page) | 59 | 1..5 | `option_item_controls`: 5 a two-state switch (39 items), 1 a slider (11), 2 the master volume (1), 3 a volume slider (3), 4 a font choice (page 8's five); CONFIG1 branches on it, 1 to 6 (`CONFIG1@0x147a`..`0x17f7`). Page 31's four have none |
| `G[0x12b0a0]` | 1 (200 a page) | 19 | 1..4 | `option_item_gauge_styles`: the slider's picture row (`CONFIG1@0x2980`, `CONFIGCV@0xc86`) |
| `G[0x12cfe0]` | 1 (200 a page) | 0 |  | `option_item_minimums`: read by CONFIG1 (`@0xfbd`), never written |
| `G[0x12ef20]` | 1 (200 a page) | 19 | 100..10000 | `option_item_maximums`: 100, 255, 1000 or 10000 (`CONFIG1@0x1035`) |
| `G[0x130e60]` | 1 (200 a page) | 19 | 1..100 | `option_item_steps`: 1, 10 or 100 (`CONFIG1@0xfde`) |

OPINIT2: leader `G[0x132da0]`, capacity 40. Twelve pages, 1 to 4 and 6 to 13, each with an order, 10 to 120
(`option_page_orders`; `CONFIG1@0x1303`); page 31 has none. The tab names are CONFIG1's: its reset prompts name システム設定,
ゲーム設定, ＡＤＶ設定, サウンド設定 and 操作設定 (`CONFIG1@0xd26`..`0xd9a`).

### GSINIT (the new-game options)

Leader `GS[0x78f4]`, capacity 30. Six options, all by the base table; the layers are empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x132dca]` | 1 |  | 6 | 1..3 | `new_game_option_kinds`: 1 the difficulty (option 1), 2 a carry-over (11, 12), 3 a switch (21 to 23); GAMESTART sorts by it (`GAMESTART@0x694`) and INFOFA shows the setting by it (`INFOFA@0xe0b`..`0xe9d`) |
| `G[0x132de8]` | 1 |  | 6 | 19667 | `new_game_option_help_scripts`: GSMES (0x4cd3) for all six; GAMESTART calls it when the cursor moves (`GAMESTART@0x13cd`..`0x140f`) |
| `GS[0x78f4]` | 1 |  | 6 | 難易度 / ユニット・城砦 / アイテム・所持金 … | `new_game_option_names`: 1 難易度, 11 ユニット・城砦, 12 アイテム・所持金, 21 クローンモード, 22 周回イベント, 23 敵ＬＶ上限解除 (`GAMESTART@0x10ec`) |

GSMES picks its two lines by `new_game_cursor_option` `G[0x132dc8]` and `new_game_cursor_value` `G[0x132dc9]`, which
GAMESTART sets (`GAMESTART@0x1319`..`0x131e`). The settings go to three saved cells, which INFOFA shows during play:
`new_game_difficulty` `G[0xa9bb]` (0 ヘタレ, 1 通常, 2 強敵, `INFOFA@0xe20`..`0xe4c`; `GAMESTART@0x837` sets 1,
`$1$SC1820@0x8994`..`0x89e2` 0, 1 or 2), `new_game_carry_over_bits` `G[0xa9bf]` (a bit per carry-over option, 引継 or 初期,
`GAMESTART@0x604`..`0x636`, `INFOFA@0xe69`) and `new_game_switch_bits` `G[0xa9c0]` (a bit per switch, ＯＮ or ＯＦＦ,
`GAMESTART@0x659`..`0x68b`, `INFOFA@0xe87`). GAMESTART clears the carry-over bits while `carry_over_data_stored`
`G[0xa9be]` is 0 and the switches while `game_cleared_bits` is 0 (`@0x847`..`0x868`). GAMECLEAR sets bit 0 of
`carry_over_data_stored` once it has stored the carry-over data, the 30 cells from `G[0x934a6]`, in the shared profile
(`GAMECLEAR@0x1388`..`0x13b7`). INFOFA's ゲーム設定 page also shows `game_clear_count` `G[0xa9bd]`, クリア回数
(`INFOFA@0xd77`..`0xd80`), which GAMECLEAR adds 1 to and keeps in the shared profile (`GAMECLEAR@0xe01`, `@0xf7f`). What
a carry-over keeps is GAMESTART's code (`@0x86d`..`0x883`, `@0xcb1`), over the units, the castle and the items described
under "People: units, speakers, voices, class changes and degrees", "The castle, alchemy and the shops" and "Items,
skills and the battle".

### VIINIT (the glossary)

Leader `G[0x132e07]`, capacity 1000. 30 entries, ids 1 to 31 without 20, all by the base table; the layers are empty.
INFO opens INFOVO as tab 0 of its book (`INFO@0x48c`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x132e07]` | 1 |  | 30 | 1..350, 30 distinct | `glossary_sort_keys`: INFOVO's order (`sort-indices-by-key-sum`, `INFOVO@0x7c7`) |
| `G[0x1331ef]` | 60 | 0..56 | 30 | 1..6721, 23 distinct | `glossary_line_conditions`: six conditions a line, ten lines (6 × line + k); the base writes at most three a line. A line shows when its first is 0 or a scene it names is seen (v is scene v − 1) (`INFOVO@0xa8e`..`0xb30`); the entry opens by its first line's (`INFO@0x5c3`..`0x652`) |
| `G[0x141c4f]` | 1 |  | 30 | 20342..20360, 19 distinct | `glossary_pictures`: VI….AGF, VI000.AGF where 0 (`INFOVO@0xb5c`..`0xb85`) |
| `GS[0x7912]` | 1 |  | 30 | グアラクーナ城砦　…【地名】 / 鍛梁師（たんりょうし）　…【組織】 … | `glossary_titles`: the title padded to a category tag (【地名】, 【組織】, 【武器】 …) (`INFOVO@0x7f9`, `@0xa20`) |
| `GS[0x7cfa]` | 10 | 0..9 | 30 | | `glossary_lines`: ten lines (`INFOVO@0xb45`) |

INFO rebuilds `glossary_unlocked_flags` `G[0x708025]` [1000] each time it opens (`INFO@0x58c`..`0x684`).

### CIINIT (the character profiles)

Leader `GS[0xa40a]`, capacity 1000. 35 profiles: 1 to 31 by the base table, 32 and 33 by `$1$CIINIT`, 34 by `$3$CIINIT`,
35 by `$5$CIINIT`; `$2$` and `$4$CIINIT` are empty. INFOCH is tab 1 of INFO's book (`INFO@0x4a0`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x142420]` | 7 | 0..5 | 32 | 1..565, 32 distinct | `profile_line_characters`: the profile's character, written at every line; only column 0 is read: the profile opens only once `G[0xa40e2 + c]`, from the shared profile, is set (`INFO@0x75e`..`0x79f`) |
| `G[0x143f78]` | 21 | 0..15 | 5 | 106..2801, 3 distinct | `profile_line_conditions`: three conditions a line, seven lines (3 × line + k); five profiles, between 24 and 31, have any. A line shows when its first is 0 or a scene it names is seen (`INFOCH@0xc1b`..`0xcbd`); the profile opens by its first line's (`INFO@0x6c5`..`0x754`) |
| `G[0x149180]` | 1 |  | 35 | 89..83886707, 35 distinct | `profile_pictures`: the character's picture (CS….AGF, four VIC….AGF), drawn when the profile is open (`INFOCH@0xa1d`..`0xa47`) |
| `GS[0xa40a]` | 1 |  | 35 | “神を覚醒させた鍛梁師”アヴァロ / “縁結びの女神”フィア … | `profile_names`; INFOCH shows ？？？？？？？？？ for a closed profile (`INFOCH@0xaf4`..`0xb03`) |
| `GS[0xa7f2]` | 7 | 0..5 | 35 | | `profile_lines`: up to six lines (`INFOCH@0xcc4`) |
| `GS[0xc34a]` | 2 | 0..1 | 35 | ハーフエルフ, 城砦の主 / 光の現神, 自身 … | `profile_labels`: two labels INFOCH draws on the profile's top line, a race and a standing (`INFOCH@0xbbd`..`0xbdc`) |

`profile_sort_keys` `G[0x142038]` [1000], the array before the line characters, is what INFOCH sorts by
(`INFOCH@0x876`); no table writes it. INFO rebuilds `profile_unlocked_flags` `G[0x70840d]` [1000]
(`INFO@0x68e`..`0x7c7`). The character cells `G[0xa40e2 + c]` that open a profile are People's, under "People: units,
speakers, voices, class changes and degrees".

### BIINIT (the information topics)

Leader `G[0x149569]`, capacity 1000. 116 topics, ids 1 to 127 (7, 24, 25, 72, 110 and 121 to 126 unused), all by the
base table; BIINIT has no layers, since no append's driver runs one. INFOBA is tab 7 of INFO's book (`INFO@0x518`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x149569]` | 1 |  | 116 | 10..1460, 116 distinct | `battle_info_sort_keys`: INFOBA's order (`INFOBA@0x7c7`) |
| `G[0x149951]` | 1 |  | 116 | 14791..14906, 116 distinct | `battle_info_pictures`: BI….AGF (`INFOBA@0xa91`..`0xaad`) |
| `GS[0xcb1a]` | 1 |  | 116 | 【基本】　女神力（めがりょく） / 【基本】　女神ランク / 【基本】　通貨（ギフル） … | `battle_info_names`, with a category in 【】; INFOBA lists every topic with one (`INFOBA@0x7f9`..`0x824`) |
| `GS[0xcf02]` | 10 | 0..9 | 116 | | `battle_info_lines`: up to ten lines (`INFOBA@0xa7a`) |

### FAINIT and SETFATE (the objectives)

Leader `G[0x1227e6]`, capacity 1000. 137 objectives, ids 1 to 242: 102 by the base table (1 to 161), 10 by `$1$FAINIT`
(171 to 180), 12 by `$3$FAINIT` (191 to 208), 6 by `$4$FAINIT` (211 to 216), 7 by `$5$FAINIT` (221 to 242); `$2$FAINIT`
is empty. MENU opens INFOFA (`MENU@0x2aa`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x1227e6]` | 1 |  | 137 | 10..950, 104 distinct | `objective_sort_keys`: INFOFA lists from the highest key down (`INFOFA@0x82f`..`0x8b3`) |
| `G[0x122bce]` | 3 | 0..1 | 137 | 2..8002, 112 distinct | `objective_required_flags`: up to three conditions v, each flag v − 1 (`G[0x13d7 + v − 1]`), all 1 for bit 0 (`SETFATE@0xbe`..`0xf7`); five objectives name two |
| `G[0x12433e]` | 3 | 0 | 137 | 3..7512, 134 distinct | `objective_bit2_required_flags`: the flags bit 2 requires (`SETFATE@0x25b`..`0x299`) |
| `G[0x125aae]` | 3 | 0 | 65 | 161..7016, 8 distinct | `objective_bit1_required_flags`: the flags bit 1 requires (`SETFATE@0x184`..`0x1c2`); flag 2214 for 47 objectives, 7015 for 7, 1594 for 4 |
| `GS[0x368c]` | 1 |  | 137 | 遺跡の調査を始めよう / キスニルと共に魔物を追い払おう / 城砦内の土地を活性化させてみよう … | `objective_names`: SETFATE works only on objectives with one (`SETFATE@0x1d`); INFOFA draws it (`INFOFA@0x1092`) |

Three arrays between them are never written: `objective_forbidding_flags` `G[0x123786]` (any played keeps bit 0 clear,
`SETFATE@0x118`..`0x151`), `objective_bit2_forbidding_flags` `G[0x124ef6]` (`@0x2ba`..`0x2f1`) and
`objective_bit1_forbidding_flags` `G[0x126666]` (`@0x1e3`..`0x21a`), each [1000][3].

SETFATE (`SETFATE@0x0`..`0x310`), run by every scene pass (`SYSTEM4@0x6f3`) and by GAMESTART (`@0x14bb`), recomputes the
saved `objective_states` `G[0xdef7c]` [1000]: while bits 1 and 2 are clear, bit 0 = the required flags hold and no
forbidding flag does; while only bit 0 is set, it sets bit 1 when the bit-1 flags hold, or else bit 2 when the bit-2
flags hold. An objective's bit-2 flag is the scene that completes it: objective 1 遺跡の調査を始めよう opens on flag 1 (序章：遺跡に入る)
and takes bit 2 on flag 2 (遺跡地下の調査区域／調査終了). INFOFA lists the objectives with bit 0 (`INFOFA@0x876`..`0x899`), marks one
that is not in `objective_read_flags` `G[0xe68b2]` [1000] and has neither bit 1 nor 2 (`@0x10a2`..`0x10e1`), stamps one
picture on bit 1 and another on bit 2 (`@0x10f2`..`0x115a`), and sets the read flag of each it listed on leaving
(`@0x13df`..`0x140f`). FIELD copies `objective_states` into `G[0xda53e]` with other state (`FIELD@0xd962`) and back when
`G[0xdc096]` is set (`FIELD@0xddf6`); see "Stages and their maps".

### What is saved

None of these tables is saved: their integer arrays start at `G[0xf8fa9]`, above the saved prefix, and their strings at
`GS[0x3628]` and above. What the game keeps of them:

- The scene state: `system_mode`, `system_next_mode`, `system_base_mode`, `current_scene_id`, `scjump_context_id`,
  `current_scene_script_id` (a copy of a `scene_script_ids` cell), `scene_queue` with its count and index and
  `scene_over_screen` (a copy of a `scene_over_screen_flags` cell) are saved.
- `scjump_facility_scenes` and `scjump_character_scenes` (scene ids SCJUMP put there) are saved; their priorities, the
  single-scene priority `scjump_priority` and the chain index are not.
- `scene_played_flags` is saved; `scene_seen_flags` is saved and kept in the shared profile.
- `objective_states` and `objective_read_flags` are saved; SETFATE works the states out again from FAINIT and the played
  flags at every pass.
- `new_game_difficulty`, `new_game_carry_over_bits` and `new_game_switch_bits` are saved, and so are
  `game_cleared_bits`, `game_clear_count` and `carry_over_data_stored`, which the shared profile also keeps; GSINIT's
  arrays and the cursor cells are not.
- The run switches (`scene_run_mode`, `debug_battle_active`, `debug_reign_active`, `extras_room_active`), INFO's
  unlocked flags and everything SETMEMOIR builds (the galleries' grids, flags and counts) are not saved. The galleries
  read the catalog's unlocked resources, which the engine keeps outside the save.
- No field of EUINIT, CGINIT, SPINIT, MUINIT, OPINIT1, OPINIT2, VIINIT, CIINIT or BIINIT is copied into saved state.

## People: units, speakers, voices, class changes and degrees

Four boot tables and two scripts run on demand, read for 天結いキャッスルマイスター (amayui, AGE 4.60B) from its listings and
executed boot image. INIT2 runs EBINIT `INIT2@0x14d`, CNINIT `@0x150`, DGINIT `@0x162` and CVINIT `@0x17d`. CCINIT (the
class change rules) and SETL2DMOC (the Live2D model loader) are slot 0 of `ccinit_chain_script_ids` (`INIT2@0x1b3`) and
`setl2dmoc_chain_script_ids` (`INIT2@0x1d1`), and their layers slots 1 to 5 ("Hook chains" in "Boot"); they are code,
run each time, and the boot image has no cell of theirs.

The image is the base script, then `$1$` … `$5$`, later writes winning. Checked against it, no layer writes a cell a
layer before it wrote; every layer only adds records:

- `$1$` adds units 21 リリィ and 22 ヴァレフォル among 15 (ids 21 to 915), speakers 21, 22 and 129 まおーさま, voice settings 26 and
  27, ten class change rules (characters 21 and 22) and 9 Live2D models.
- `$2$` adds unit 97 (a second フィア, standing for character 2) and units 761 to 777, 18 in all, speaker 97 and 18 models.
- `$3$` adds units 25 ユエラ, 95 ミクシュアナ and 96 ユエラ among 49 (ids 25 to 965), speakers 25, 95, 96 and 131, voice setting 28,
  four rules (character 25) and 43 models.
- `$4$` adds units 971 to 980, speaker 94 ＢｕｇＢｕｇ and 10 models.
- `$5$` adds unit 26 フィア＝イブラム among 19 (ids 26 to 998), speakers 26, 93 and 985, voice setting 29, three rules
  (character 26) and 17 models.
- DGINIT's five layers write nothing, and `$2$CVINIT`, `$4$CVINIT`, `$2$CCINIT` and `$4$CCINIT` are a bare `exit`.

| table | records | ids | capacity | leader | `$1$` | `$2$` | `$3$` | `$4$` | `$5$` |
|---|---|---|---|---|---|---|---|---|---|
| EBINIT (units) | 395 (284 + 15 + 18 + 49 + 10 + 19) | 1..998 | 1000 | `G[0x5298e4]` | 15 | 18 | 49 | 10 | 19 |
| CNINIT (speakers' names and voices) | 85 (73 + 3 + 1 + 4 + 1 + 3) | 1..985 | 1000 | `G[0x14acdc]` | 21, 22, 129 | 97 | 25, 95, 96, 131 | 94 | 26, 93, 985 |
| CVINIT (voice settings) | 30 (26 + 2 + 1 + 1) | 0..29 | 1000 | `G[0x14a8f1]` | 26, 27 | none | 28 | none | 29 |
| DGINIT (the 女神's degrees) | 16 | 1..16 | 100 | `G[0x6dae46]` | none | none | none | none | none |
| CCINIT (class change rules, on demand) | 116 rules (99 + 10 + 4 + 3) | characters 1..26 | one block | `class_change_title_level` | 10 | none | 4 | none | 3 |
| SETL2DMOC (Live2D models, on demand) | 335 models, 437 textures | model files | none | `live2d_model_file_arg` | 9 | 18 | 43 | 10 | 17 |

Every array of these tables lies above the saved prefix (integers below `0xf7ff0`, strings below `0xd5d`), so none of it
is saved; INIT2 rebuilds them at every boot and every load ("What is saved" below says what the game copies out of them
into saved state).

### Where the arrays lie

EBINIT's arrays lie on a grid of 1,000 ids, every base 92 mod 1000, from the voices `G[0x519ee4]` to `unit_ranks`
`G[0x5461ec]`; the class change block (`class_change_title_level` `G[0x5465d4]` …) and the join lists follow on the same
grid. Unwritten gaps in it: `G[0x5294fc]`, `G[0x52ac6c]` (written for two ids only), `G[0x5311fc]`, `G[0x5315e4]`,
`G[0x53c994]`, `G[0x53f48c]` `[1000][5]` and `G[0x540814]` `[1000][10]` (both read by COMMITBTL, "EBINIT" below), and
`G[0x544e64]` (two ids). EBINIT's names are `GS[0x17ab6]` and `GS[0x17e9e]`.

CNINIT and CVINIT interleave on a second grid (969 mod 1000, then 996 mod 1000): `speaker_history_pictures`
`G[0x149d39]` `[1000][2]` (CNINIT), `unit_ct_pictures` `G[0x14a509]` (written by EBINIT), `voice_setting_name_colors`
`G[0x14a8f1]` (CVINIT), then the ADV page's three cells `current_voice_muted` … `current_speaker_sex`
`G[0x14acd9]`..`G[0x14acdb]`, then `speaker_voice_characters` `G[0x14acdc]` (CNINIT) and CVINIT's `G[0x14b0c4]`,
`G[0x14b4ac]`, `G[0x14b894]`, `G[0x14bc7c]` and `G[0x14c064]` `[1000][2]`, 1,000 apart. Their strings run `GS[0xf612]`,
`GS[0xf9fa]` `[1000][6]` (CNINIT), `GS[0x1116a]` `[1000][3]` and `GS[0x11d22]` (CVINIT). DGINIT's four arrays are 100
apart from `G[0x6dae46]`, its names `GS[0x1e52a]`.

### EBINIT (units)

Units are 1-based, by the unit id `current_unit_id` names: unit 1 writes `G[0x5298e5]`. The sort key leads, since every
record writes it. The story units write their CT picture `unit_ct_pictures` `G[0x14a509 + id]` before it, off EBINIT's
grid (†, on CNINIT's: "Where the arrays lie"); the picture belongs to the record after it, and it gives init_layout's 6
writes before a layer's first record. `$4$EBINIT` writes it for 94, a speaker with no unit (ＢｕｇＢｕｇ). The table ends
(`EBINIT@0x18015` on) by setting bits of an item array, `bit-set G[0x50f0c3] 0x2` and so on, which init_layout reports
as two pieces off the grid (`G[0x50eedf]`, `G[0x50f385]` †) and 23 cells outside; INFOIT reads them as `G[0x50effa +
item]` (`INFOIT@0x153d`), and they are the items' ("Items, skills and the battle"). The leader declares the four row
arrays (`arrays=` in `leaders.py`), which the inference splits otherwise.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x14a509]` † | 1 |  | 32 | 16476..83886932, 30 distinct | `unit_ct_pictures`: CT###A.AGF; DRAWCHP@0x1063, REIGN@0x2eb7, SELACT@0xdbb, SELBOMB@0xc3a |
| `G[0x50eedf]` † | 1 |  | 175 | 4..28, 7 distinct | item bits (see above) |
| `G[0x50f385]` † | 2 | 0..1 | 58 | 4..20, 3 distinct 4×38, 12×34, 20×4 | item bits (see above) |
| `G[0x519afc]` | 1 |  | 127 | 14654..67109281, 43 distinct | `unit_sounds`: SEM###.WAV |
| `G[0x519ee4]` | 40 | 0..33 | 182 | 1282..83886739, 1678 distinct | `unit_voices` |
| `G[0x523b24]` | 17 | 0..16 | 374 | 14655..83886995, 1901 distinct | `unit_pictures` |
| `G[0x527d8c]` | 3 | 0..2 | 344 | 14652..83886924, 329 distinct | `unit_live2d_models`: BM###A.MOC |
| `G[0x528944]` | 3 | 0..2 | 344 | 14653..83886934, 329 distinct | `unit_live2d_motions`: BM###A.MTN |
| `G[0x5298e4]` | 1 |  | 395 | 10..9980, 393 distinct | `unit_sort_keys` |
| `G[0x529ccc]` | 1 |  | 361 | 1..1, 1 distinct 1×361 | `unit_bestiary_listed` |
| `G[0x52a0b4]` | 1 |  | 392 | 1..15, 15 distinct | `unit_races` |
| `G[0x52a49c]` | 1 |  | 392 | 1..3, 3 distinct 1×104, 2×123, 3×165 | `unit_sexes` |
| `G[0x52a884]` | 1 |  | 116 | -1..3, 4 distinct -1×4, 1×85, 2×25, 3×2 | `unit_boss_classes` (low) |
| `G[0x52b054]` | 1 |  | 372 | 1..7, 7 distinct | `unit_elements` (med) |
| `G[0x52b43c]` | 8 | 1..7 | 311 | -5..6, 11 distinct | `unit_resistances` |
| `G[0x52d37c]` | 1 |  | 349 | 3001..3185, 150 distinct | `unit_default_attack_items` |
| `G[0x52d764]` | 1 |  | 4 | 1..1, 1 distinct 1×4 | `unit_exclusive_slot_masks` |
| `G[0x52db4c]` | 1 |  | 23 | 86784..134217472, 13 distinct | `unit_equippable_masks` |
| `G[0x52df34]` | 5 | 0..4 | 49 | 1021..3091, 98 distinct | `unit_initial_equipment` |
| `G[0x52f2bc]` | 8 | 0..7 | 361 | 2..801, 321 distinct | `unit_skills` |
| `G[0x5319cc]` | 1 |  | 24 | 4..50, 16 distinct | `unit_party_costs` |
| `G[0x531db4]` | 1 |  | 368 | 1..80, 61 distinct | `unit_start_levels` |
| `G[0x53219c]` | 1 |  | 368 | 99..99, 1 distinct 99×368 | `unit_level_caps` |
| `G[0x532584]` | 1 |  | 321 | 1..1, 1 distinct 1×321 | `unit_auto_level_divisors` |
| `G[0x53296c]` | 1 |  | 321 | 8..85, 58 distinct | `unit_exp_level_limits` (low) |
| `G[0x532d54]` | 13 | 0..12 | 368 | -50..900, 197 distinct | `unit_base_stats` |
| `G[0x53601c]` | 13 | 2..12 | 346 | 1..2500, 128 distinct | `unit_stat_growth` |
| `G[0x5392e4]` | 13 | 0..8 | 23 | 4..100, 29 distinct | `unit_stat_caps` |
| `G[0x53c5ac]` | 1 |  | 317 | 10..100, 8 distinct | `unit_exp_rewards` |
| `G[0x53cd7c]` | 5 | 0..4 | 299 | 201..2909, 270 distinct | `unit_drop_items` |
| `G[0x53e104]` | 5 | 0..4 | 301 | 1..500, 18 distinct | `unit_drop_chances` |
| `G[0x542f24]` | 5 | 0 | 5 | 5713..5985, 5 distinct 5713×1, 5772×1, 5780×1, 5802×1, 5985×1 | `unit_drop_excluding_flags` |
| `G[0x5442ac]` | 1 |  | 85 | 1..1, 1 distinct 1×85 | `unit_wide_picture_flags` (low) |
| `G[0x544694]` | 1 |  | 8 | 1..2, 2 distinct 1×6, 2×2 | `unit_dependent_kinds` (low) |
| `G[0x544a7c]` | 1 |  | 8 | 2..10, 3 distinct 2×4, 7×2, 10×2 | `unit_dependent_owners` (low) |
| `G[0x54524c]` | 1 |  | 8 | 7..7, 1 distinct 7×8 | `unit_field_object_types` (low) |
| `G[0x545634]` | 1 |  | 63 | 1..3, 3 distinct 1×16, 2×27, 3×20 | `unit_cut_in_columns` (low) |
| `G[0x545a1c]` | 1 |  | 344 | 1..85, 18 distinct | `unit_move_routines` |
| `G[0x545e04]` | 1 |  | 344 | 1..12, 10 distinct | `unit_battle_routines` |
| `G[0x5461ec]` | 1 |  | 372 | 0..4, 5 distinct 0×69, 1×73, 2×92, 3×89, 4×49 | `unit_ranks` |
| `GS[0x17ab6]` | 1 |  | 373 | アヴァロ / フィア / イオル | `unit_names` |
| `GS[0x17e9e]` | 1 |  | 373 | ハーフエルフ鍛梁師 / 怪しい自称女神 / 獣人の暗殺者 | `unit_titles` |

Two arrays on the grid are not in the inference's list, because only two records write each: `unit_character_ids`
`G[0x52ac6c]` (unit 98 アヴァロ → 1 at `EBINIT`, unit 97 フィア → 2 at `$2$EBINIT`) and `unit_sortie_links` `G[0x544e64]`
(units 11 思春期カトリト and 12 成竜型カトリト → 10).

What the fields are, by their readers:

- **The ids.** The units with a party cost or stat caps are the ones who join: 1 アヴァロ … 10 カトリト, its two grown forms 11
  and 12, 20 エウシュリーちゃん, 21 リリィ, 22 ヴァレフォル, 23 べリアル, 24 フォルネウス, 25 ユエラ, 26 フィア＝イブラム, the four 結騎 50 to 53 and the two 傀
  55 and 56; the rest are enemies and story variants. A unit's character is `unit_character_ids[unit]` when that is set,
  else the unit itself: UNITECH@0x2a..0x47 and CHECKDEGREE@0x5..0x22 put it in `current_character_id`, which every
  per-character array is indexed by ("The characters' state" below). A speaker id is a unit id: SC0000@0x20a7 reads the
  speaker's sex from `unit_sexes` (CNINIT below).
- **Sort key, bestiary, race, sex.** `unit_sort_keys` (10 a step) orders lists (SETUNITLIST@0x9a, REACH@0x1d57,
  DRAWTOOLTIP@0xbe). `unit_bestiary_listed` is 1 for the 361 units the bestiary lists (INFO@0x7f5, then
  `unit_seen_flags` from the shared profile @0x803; INFOEN@0x8cc, SELSTAGE@0xdc7). `unit_races` 1..15 is a race id
  (CALCDMG@0x87f, CALCILL@0x5f, ADDILLSUB@0x7; the race table is in "Items, skills and the battle"). `unit_sexes`: 1 男,
  2 女, 3 無, the labels `GS[0x1f5ad + sex]` (`INIT2@0xa0`..`0xaa`) INFOEN draws (INFOEN@0x153d); 355 scripts read it,
  every scene for its speaker (SC0000@0x20a7).
- **`unit_boss_classes`** (low): 1 for the named story enemies (140 女騎士キスニル, 150 ギルシュ第三王子, 153 ファーブル将帥 …), 2 for 25
  units, 3 for two and −1 for four (168 魔シキ封錬ノ礎 among them). CALCDMG@0x95b adds a bonus from `G[0x6d2cda]` when it is
  nonzero; CALCILL@0x2e, CHECKFIT@0x4e, DRAWCHSTATE@0xf5 and FIELD@0xac11 test it. Kamidori's EBINIT has its boss class
  in the same place.
- **`unit_elements`** (med): 1..7, the elements the resistance columns 1..7 name; DRAWSTATUS@0x600 draws icon `value −
  1`. CALCREVISE@0xed, CHECKFIT@0x145 and DRAWSTALL@0x3a7 read it.
- **`unit_resistances` `[1000][8]`**: columns 1..7, −5..6; the column labels are `GS[0x1f542 + column]`
  (`INIT2@0xaf`..`0xd2`: 0 無属, 1 物理, 2 地脈, 3 冷却, 4 火炎, 5 電撃, 6 神聖, 7 暗黒; REACH@0x266d, INFOIT@0xfaa). UNITECH@0x14b
  copies them to `character_resistances`; SETEN@0x541 and INFOEN@0x17e9 read them.
- **Equipment.** `unit_default_attack_items` (3001..3185) is the item an empty weapon slot holds: EQUIP@0x4a writes it
  into slot column 0 of `G[0x6205c]`; FIELD@0x483, CALCSCOPE@0x52e, DRAWSTATUS@0x9e and FELLOW@0x40dd read it.
  `unit_equippable_masks` is a mask of item categories by character (SETARMSTATE@0x4f, STATUS@0x318,
  DRAWTOOLTIP@0x149), and `unit_exclusive_slot_masks` one of equipment slots, 1 (the weapon slot) for units 20, 22, 23
  and 24 only: what they do is under ITINIT, "Who may equip an item".
  `unit_initial_equipment` `[1000][5]` holds item ids, read by SETEN@0x583, UNITECH@0x436 and INFOEN@0x15b3.
- **`unit_skills` `[1000][8]`**: skill ids (the skill table is in "Items, skills and the battle"). UNITECH@0x172 copies
  them to `character_skills` and sets the learned flags; SETEN@0x5a4 (+7 sites), INFOEN@0x1578 and FIELD@0xc719 read
  them.
- **Cost and levels.** `unit_party_costs` (the 24 units who join, 4..50): UNITECH@0xd2 copies it to
  `character_party_costs` on the first join, SETEN@0x32 to the slot's `G[0x6f0c2]`; INFOEN@0x16a9 and ADDEN@0xde read
  it. `unit_start_levels` (1..80): UNITECH@0xe5 sets the character's level from it on the first join; SETEN@0x157..0x1a3
  raises a slot's level to it. `unit_level_caps` (99 everywhere): SETEN@0x186, ADDEXP@0x73. `unit_auto_level_divisors`
  (1): SETEN@0x1c5..0x202 raises an enemy's level by (`G[0x56942]` − start level) / divisor when `G[0x56942]` is higher;
  a stage enemy's own divisor `G[0x14dd9a]` wins (SETEN@0x1a8; "Stages and their maps"). `unit_exp_level_limits`
  (8..85): the highest level of the unit that a fight counts toward experience (COMMITBTL@0x1a9..0x1e7, "Experience"
  below).
- **Stats `[1000][13]`.** The columns are named by REACH's labels (`REACH@0x0`..`0x3c`, read by column at REACH@0x261a):
  0 命中, 1 回避, 2 物攻, 3 物防, 4 魔攻, 5 魔防, 6 敏捷, 7 運, 8 移動, 9 ＣＰ, 10 ＨＰ, 11 ＳＰ, 12 ＦＳ. INFOEN draws them in the order 10, 11,
  12, 8, 0, 2, 4, 6, 1, 3, 5, 7 (INFOEN@0x1661..0x177d). `unit_base_stats` are copied to the slot (SETEN@0x122 into
  `slot_stats`) and on the first join to `character_stats` (UNITECH@0xfd). `unit_stat_growth` (columns 2..12) is the
  growth per level SETEN@0x321, ADDEXP@0x267 and UNITECH@0x264 apply (アヴァロ's ＨＰ 130); hundredths as in Kamidori (med).
  `unit_stat_caps` (the 23 units who join, columns 0..8) are copied to `character_stat_caps` (UNITECH@0x124); CALCCC
  clamps a cap above the global row `G[0x510015]` and takes that row where a cap is 0 (CALCCC@0x1b4..0x218).
- **Rewards.** `unit_exp_rewards` (10..100): the experience a fight against the unit gives at an equal level, which the
  level gap scales ("Experience" below); INFOEN@0x164d draws it. `unit_drop_items` `[1000][5]` are item ids;
  `unit_drop_chances` `[1000][5]` their chances (COMMITBTL@0x613, UNITECH@0x4c2). A drop counts only when `G[0x53f48c]`
  `[1000][5]` (never written, so 0) is at most `G[0x928a7 + …]` (COMMITBTL@0x457), when both story flags of
  `G[0x540814]` `[1000][10]` (two a drop, flag + 1, never written) are set in `G[0x13d7]` (COMMITBTL@0x4ae..0x4f5) and
  when the story flag of `unit_drop_excluding_flags` (flag + 1; five units write column 0) is not
  (COMMITBTL@0x4fd..0x536). INFOEN@0xd6b and INFOIT@0x1607 list the drops.
- **Pictures `[1000][17]`.** By the files each column names in the boot image: 0..2 CS###AZA..AZC, 3 never written, 4..6
  CA###AA..AC, 7 and 8 CP###AA and AB, 9..12 CIC###A..D, 13..15 CB###AA (the same file three times), 16 CE###A. Columns
  5, 7, 8 and 13 to 16 are written for nearly every unit (344 to 374), 9 and 10 for 63, and 0 to 2, 4, 6, 11 and 12 for
  29. The readers by column: 0 SETEN (SETEN@0x11b copies the 17 into the slot's `slot_pictures`), 4 DRAWTOOLTIP, 5
  DRAWSTATUS, 7 CHECKFIT, DRAWCHP, DRAWSTALL, FELLOW, INFOEN, ORGANIZE, SETREIGNTEX, SHOWPOP and `$3$AGENCY`, 8 SHOWPOP,
  11 and 12 BTL, 13 INFOEN (INFOEN@0xaa5, the still drawn when there is no Live2D model), 16 SHOWGROW.
  `unit_ct_pictures` (CT###A, 32 ids) is apart from them.
- **Live2D `[1000][3]`.** `unit_live2d_models` names a `.MOC`, `unit_live2d_motions` its `.MTN`; the boot image writes
  the same file to all three columns, and only column 0 is read. BTL (`BTL@0x1ed3` and seven more sites) and INFOEN
  (`INFOEN@0xae0`) load a unit's model only while `live2d_off` is 0 and column 0 is set: they write the file to
  `live2d_model_file_arg` and the slot (0 to 2 in battle) to `live2d_slot_arg`, walk `setl2dmoc_chain_script_ids`
  (BTL@0x1f17..0x1f3a), set the fade (`0x352`) and load the motion from `unit_live2d_motions` column 0 into that slot,
  looping (BTL@0x1f47..0x1f52). BTL does so only in its full mode, its local `0xfc9` 1 (BTL@0x1e7e): one of the two
  combatants (`G[0x61c72]`, `G[0x61c73]`) of side 1 (`G[0x6f158]`) and `effects_off_bits` bit 0, 戦闘アニメ, clear
  (BTL@0xa06..0xa4e); else the mode is 2. Else BTL and INFOEN draw a still: INFOEN column 13 of `unit_pictures`
  (INFOEN@0xb0d..0xb31). `unit_wide_picture_flags` (low, 85 units) moves that still: INFOEN@0xb3f puts it at x 720 when
  it is 1; BTL@0x218a reads it at eight sites.
- **Voices `[1000][40]`.** 182 units are voiced, columns 0 to 33 written (unit 1: AVA0001.OGG at column 0 … AVA0029.OGG
  at 33, some files twice). The readers pick a column by what happens: FIELD 0, 2 and 10 to 12
  (`FIELD@0x6ee5`..`0x6f11`, `@0x7ed4`..`0x7f00`, `@0x94af`, `@0x9579`, `@0xcbd8`), BTL 13 to 28 (`BTL@0x3e30` fixed 27,
  `@0x58e4` 23, `@0x5f77`..`0x5f95` 24 to 26, `@0x50d3`/`0x50db` 22 or 17, and others), SHOWGROW 29 or 30
  (`SHOWGROW@0x8d6`, `@0x8de`), REIGN 33 (`REIGN@0x15ce`) and computed ones (`REIGN@0x605`, `@0x715`), REWARD a computed
  one (`REWARD@0x391`). What each column says is not decoded beyond that.
- **`unit_sounds`** (SEM###.WAV, 127 units): FIELD@0x8d29 takes it into locals `0x819d` and `0x819e` (med).
- **Routines.** `unit_move_routines` and `unit_battle_routines` are copied three times into the slot's
  `slot_move_routines` and `slot_battle_routines` `[50][3]` (SETEN@0x4e..0x73), which a stage enemy's own routines
  (`G[0x14ddb8]`, `G[0x14de12]`, "Stages and their maps") replace (SETEN@0x9e..0xf3); MVRTN and BTRTN read the slot's
  (med).
- **`unit_ranks`** (0..4): DRAWSTATUS@0x685 draws as many icons as the rank, INFOEN@0x14a1 and DRAWSTALL@0x527 likewise;
  CHECKFIT@0xb6 and `$3$AGENCY@0xc8a` read it (med). INIT2's labels Ｃ, ＵＣ, Ｒ, ＳＲ, ＵＲ (`GS[0x1f5a6]`..) have no indexed
  reader, so they are not tied to it.
- **The forms and dependants** (low). `unit_dependent_kinds` and `unit_dependent_owners`: 11 and 12 (カトリト's forms) are
  kind 2 of owner 10; 50 to 53 (the 結騎) kind 1 of owner 2 フィア; 55 and 56 (the 傀) kind 1 of owner 7 ロズリーヌ. ADDEXP gives a
  kind-2 unit's experience to its owner, and a level the owner gains to its kind-2 units (ADDEXP@0x2e..0x67,
  @0x4c1..0x537); COMMITGROW@0x0 takes another path for them; FELLOW, FIELD, REACH and DRAWSTATUS read them too.
  `unit_sortie_links`: STAGEREADY@0xa1f marks a unit in `G[0xea732]` when it is unit 8 or its link is 8.
- **`unit_field_object_types`** (low): 7 for the eight 捕食箱 units (725..728, `$2$` 769..772), read by DRAWOBJ@0x1e0,
  SETMAPTEX@0x1cf, FIELD@0xc50, SELSTAGE@0xddc and STATUS@0x256; an object type of "Stages and their maps".
- **`unit_cut_in_columns`** (low): BTL@0x5513 picks with it (1 to 3) a cell of a local table by `G[0x6f2466]` and
  creates a texture from it.
- **Names.** `unit_names` (373) is the unit's name, `unit_titles` the class title it starts with: SETEN@0x1f copies it
  to the slot's `slot_titles`, UNITECH@0x30c..0x31a to `character_titles`.

### CNINIT (speakers' names and voices)

Speakers are by speaker id, which is a unit id (82 of the 85 are EBINIT units; 93 ガイドブック, 94 ＢｕｇＢｕｇ and 99 are not). The
leader is `speaker_voice_characters`, the first write of a record; `$1$`'s speaker 129 まおーさま writes only names, so
init_layout counts 84 records.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x149d39]` | 2 | 0..1 | 62 | 16324..83886658, 94 distinct | `speaker_history_pictures` |
| `G[0x14acdc]` | 1 |  | 84 | 1..985, 75 distinct | `speaker_voice_characters` |
| `GS[0xf612]` | 1 |  | 85 | アヴァロ・ルクレール / フィア / イオル | `speaker_full_names` |
| `GS[0xf9fa]` | 6 | 0..5 | 85 | アヴァロ / フィア / イオル | `speaker_name_forms` |

- `speaker_voice_characters` is the voice character a speaker speaks as, the index of `voice_settings_by_character`
  (CVINIT): the speaker itself, except 11 and 12 → 10, 98 → 1, 312 → 306, 368 → 2 and 499 → 492 in the base, `$2$`'s 97
  → 2 and `$3$`'s 95 → 9 and 96 → 25. Every scene reads it for its speaker (348 scripts; SC0000@0x20b3, @0x1c509).
- `speaker_full_names` is drawn on the name plate in name form 0 while bit 0 of `speaker_full_name_option` is set
  (SC0000@0x1cb1a..0x1cb44); 206 scripts carry that routine.
- `speaker_name_forms` `[1000][6]`: form 0 the short name, 1 to 4 a description before the name is known (魔石の中にいた女の子,
  外套を纏った暗殺者, 狂った男 …) and 5 ？？？？ for 34 speakers. The plate draws form `speaker_name_form` when it is 0 to 5 and ？？？？
  otherwise (SC0000@0x1cb4c..0x1cb7b).
- `speaker_history_pictures` `[1000][2]`: two pictures (0x3fc4, 0x3fc5 for アヴァロ); HISTORY draws column 0 for a line
  whose name form was below 4 and column 1 for forms 4 and 5 (HISTORY@0x143c..0x149c, the form from the line's history
  metadata 3). `$5$CNINIT` writes speaker 985's.

### CVINIT (voice settings)

Voice settings are the rows of the 設定 voice page, ids 0 to 29: 0 ナレーション, 1 一般男性, 2 一般女性, 3 一般その他, 4 アヴァロ … 25 エウシュリーちゃん
in the base, 26 リリィ and 27 ヴァレフォル (`$1$`), 28 ユエラ (`$3$`) and 29 イブラム (`$5$`). The leader is the colour, written first.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x14a8f1]` | 1 |  | 30 | 51623..16777215, 27 distinct | `voice_setting_name_colors` |
| `G[0x14b0c1]` † | 1 |  | 26 | 4..29, 26 distinct | `voice_settings_by_character`, at `G[0x14b0c4]` |
| `G[0x14b4ac]` | 1 |  | 26 | 1..565, 26 distinct | `voice_setting_speakers` |
| `G[0x14b894]` | 1 |  | 30 | 10..1000, 30 distinct | `voice_setting_sort_keys` |
| `G[0x14bc7c]` | 1 |  | 30 | 661..83886322, 30 distinct | `voice_setting_sample_voices` |
| `G[0x14c064]` | 2 | 0..1 | 30 | 16429..83886710, 54 distinct | `voice_setting_pictures` |
| `GS[0x1116a]` | 3 | 0..2 | 30 | ナレーション / 一般男性 / 一般女性 | `voice_setting_labels` |
| `GS[0x11d22]` | 1 |  | 3 | 男性のモブキャラ（兵士や雄型モンスタ / 女性のモブキャラ（村娘や雌型モンスタ / 性別を持たないモブキャラ（魔物や機械 | `voice_setting_descriptions` |

† `voice_settings_by_character` is keyed by voice character, not by setting: setting r writes `G[0x14b0c4 +
voice_setting_speakers[r]] = r` (setting 4 アヴァロ writes `G[0x14b0c5]` = 4, `CVINIT@0xb4`..`0xb9`). The voice characters
mostly run three behind the settings, so init_layout reports the array at `G[0x14b0c1]`; SC0000@0x20ba reads it at
`G[0x14b0c4]`.

- **The line's voice.** For speaker `speaker_id`, `current_voice_setting` is
  `voice_settings_by_character[speaker_voice_characters[speaker]]`; where that is 0 it is the generic setting by
  `unit_sexes`: 1 → 1, 2 → 2, else 3, and with no speaker 0 (SC0000@0x2075..0x210a, the same at @0x1c4e2..). The voice
  then plays unless `voice_mute_switches[setting]` is 1, or `male_voice_off` bit 0 is set for a male speaker while
  `G[0x4fda]` is 1 (SC0000@0x2131..0x2169, `current_voice_muted`), at `voice_volumes[setting]` (SC0000@0x21a9).
- `voice_setting_name_colors`: CVINIT's default name colour. INITCONFIG4@0x3d..0x68 copies it, or −1 where it is 0, into
  `voice_name_colors` and stores that in the shared profile; INIT2@0x24f..0x2b0 fills a −1 again where CVINIT now has a
  colour (an append's new setting) and stores it; CONFIGCV@0x5bf resets a setting's colour to it.
- `voice_setting_speakers`: the speaker whose named flag shows the setting's name. CONFIG2@0x1099..0x10cd loads
  `speaker_named_flags[speaker]` from the shared profile and shows label column 0 once the speaker has been named, else
  column 1 (CONFIG2@0x15f6), and picture column 0 or 1 the same way (CONFIG2@0x13d6). Settings 0..3 have none and always
  show column 0.
- `voice_setting_labels` `[1000][3]`: 0 the name, 1 a description of the character (女神を目覚めさせた鍛梁師, 遺跡に封印された天縁神 …), 2 the
  cast credit, or ？？？？ for settings 0..3; CONFIG2@0x199a draws column 2 with `voice_setting_descriptions`
  (CONFIG2@0x19ae), which only settings 1..3 have.
- `voice_setting_sort_keys` orders the page (CONFIG2@0x1042, `sort-indices-by-key-sum` over 1,000).
  `voice_setting_sample_voices` is the voice CONFIG2@0xfe4 and CONFIGCV@0x608 play at the setting's volume (setting 4:
  AVA0026.OGG, unit 1's voice column 9).

### The ADV page's speaker cells

A scene sets `speaker_id` (`G[0x3f37]`, −1 for none) and `speaker_name_form` (`G[0x3f3a]`) before a line and calls its
speaker routine (SC0000@0x2017..0x2023, label `0x1c467`). That routine logs both in the text history (metadata 2 and 3),
sets `speaker_named_flags[speaker]` (`G[0xa40e2]`, kept in the shared profile) when the form is 0 and `G[0x708024]`,
`G[0x708ad6]`, `G[0x708ad7]` and `G[0x708ad8]` are 0 (SC0000@0x1c471..0x1c4df), and works out the voice setting as
above. The name plate routine (label `0x1cb14`) puts the name in `speaker_name_plate` (`GS[0xd5d]`) and its half length
in `G[0x3f39]`, and shows it (`show-text 0x2`, SC0000@0x1cb80..0x1cb88); the colour is
`voice_name_colors[current_voice_setting]` by `speaker_colour_bits` (SC0000@0x1ca8a..0x1cadc). The voice line logs
metadata 4, 7 (the voice) and 10 (SC0000@0x2114..0x212c). `speaker_id`, `speaker_name_form` and `speaker_named_flags`
are saved; `current_voice_setting`, `current_speaker_sex`, `current_voice_muted` and the plate are not.

### DGINIT (the 女神's degrees)

The degrees, ids 1 to 16, 怪しい自称女神 to 天縁を極めし神, are フィア's titles as a goddess. The leader is `degree_cost_limits`; DGINIT
writes each degree's threshold ahead of its leader (`DGINIT@0x14` for degree 2 before `@0x19`), so init_layout reports
that array at `G[0x6daf73]` (†); CALCDR reads it at `G[0x6daf72]`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x6dae46]` | 1 |  | 16 | 10..160, 16 distinct | `degree_cost_limits` (low) |
| `G[0x6daeaa]` | 1 |  | 15 | 1..15, 15 distinct | `degree_class_change_columns` |
| `G[0x6daf0e]` | 1 |  | 16 | 7502..7517, 16 distinct | `degree_story_flags` |
| `G[0x6daf73]` † | 1 |  | 15 | 100..99000, 15 distinct | `degree_thresholds`, at `G[0x6daf72]` |
| `GS[0x1e52a]` | 1 |  | 16 | 怪しい自称女神 / 精霊力を得た娘 / 城砦と同期した娘 | `degree_names` |

- **CALCDR** works the degree out of `degree_points` (`G[0xa40e0]`, which ADDDP also writes): `current_degree`
  (`G[0xa40e1]`) becomes the highest degree whose threshold (100 for degree 2 … 99,000 for 16; degree 1 has none) the
  points reach, each such degree sets story flag `degree_story_flags[d] − 1` in `G[0x13d7]`, and the points are held at
  the highest threshold (CALCDR@0x0..0xb7). When `G[0xb226]` is set it adds the change of `degree_cost_limits` to
  `G[0x56d6b]` (CALCDR@0xbc..0xd8).
- **CHECKDEGREE** gives フィア (unit 2, her character) bit 1 of her class change state in column
  `degree_class_change_columns[d]` for each degree up to the current one whose bit 0 is clear, and runs CALCCC when it
  set one (CHECKDEGREE@0x27..0x9d); CCINIT's event rules for character 2 then give the title. Fourteen of her fifteen
  event titles are DGINIT's names 2 to 16; CCINIT has 慈愛を想う女神 where DGINIT has 使徒と同期した女神.
- `degree_cost_limits` (low): ORGANIZE@0x197 adds `G[0x93475] / 10` to the current degree's, and CALCOCC@0x59a writes it
  with more into `G[0x56d6b]`.
- `degree_names` has no indexed reader in any listing; ALCHEMY, ALLMAP, DRAWCHP, FELLOW, INFOFA and REIGN read
  `degree_thresholds` by `current_degree`.

### CCINIT (class change rules) and CALCCC

CCINIT is code, as in Kamidori: CALCCC, which ADDEXP, CHECKDEGREE and UNITECH run, for `current_character_id`, zeroes
the class change block, runs every slot of `ccinit_chain_script_ids` (CALCCC@0x0..0x58) and applies the block when a
rule fired (`class_change_title_level` nonzero, CALCCC@0x5b). The block lies on EBINIT's grid after `unit_ranks`:

| cell | type | what a rule does to it | what CALCCC does with it |
|---|---|---|---|
| `class_change_title_level` `G[0x5465d4]` | int | sets the rule's level (−1 for an event rule) when it beats the level so far | runs the rest only when it is nonzero |
| `class_change_title_out` `GS[0x18e3e]` | string | sets the title with the level | writes it to `character_titles` (CALCCC@0x3ae..0x3b5) |
| `class_change_party_cost_delta` `G[0x5465d5]` | int | adds | adds to `character_party_costs` (CALCCC@0x12f..0x13d) |
| `class_change_resistance_deltas` `G[0x5465d6]` | int[8] | adds | adds to `character_resistances` (CALCCC@0x249..0x28a) |
| `class_change_stat_deltas` `G[0x5465de]` | int[13] | adds | adds to `character_stats`, then holds each stat at its cap (CALCCC@0x14c..0x246) |
| `class_change_stat_cap_deltas` `G[0x5465eb]` | int[13] | adds | adds to `character_stat_caps`, held at the global row `G[0x510015]` |
| `class_change_skill_slot_replacements` `G[0x5465f8]` | int[8] | sets a skill id | writes each nonzero one to `character_skills` (CALCCC@0x28d..0x2d6) |
| `class_change_skill_learn_flags` `G[0x546600]` | int[1000] | sets 1 | sets `character_learned_skill_flags`; when a roster entry is a unit of the character and `G[0x708024]` and `G[0x708ad8]` are 0, also `skill_known_flags` and its linked skills' from `G[0x6c84e2]` `[1000][5]`, kept in the shared profile (CALCCC@0x2d9..0x3a5) |

Before applying, CALCCC keeps the old title (`GS[0x18e3f]`), level, party cost, stats and skill flags
(`class_change_previous_level` `G[0x5469e8]`, `class_change_previous_party_cost` `G[0x5469e9]`,
`class_change_previous_stats` `G[0x5469ea]` `[13]`, `class_change_previous_skill_flags` `G[0x5469f7]` `[1000]`,
CALCCC@0x62..0xad), which SHOWGROW and ADDEXP compare (SHOWGROW@0x852..0x860).

A rule names a character and a column of `character_class_change_state` `[100][20]` and fires once, when bit 0 of that
cell is clear: a level rule when `character_levels` reaches its level (アヴァロ column 1 at 15 鉱床達人 … column 7 at 99
鍛梁を極めし神傑, CCINIT@0x0..0x110), an event rule when bit 1 is set (フィア's fifteen, CCINIT@0x6ed..0x78a for 精霊力を得た娘). It sets
bit 0, takes the title when its level beats the level so far, and adds its deltas. The base has 99 rules: characters 1,
3 to 6 and 10 to 12 seven each, 2 fifteen (all events), 7 to 9 six each, 20 four, 23 and 24 three each; `$1$` ten (21
and 22 five each), `$3$` four (25), `$5$` three (26).

Every rule is either a level rule or an event rule, and no two share a character and column (columns 1 to 15,
2026-11-29). So a run of CALCCC for a character and column, with that column's state 2 (bit 1 set, bit 0 clear), the
character's other columns 1 (taken) and its level 99, fires exactly that column's rule. An event rule whose bit 1 is
clear jumps to CCINIT's end (`CCINIT@0x734` to `label_5b7a`), so the rules after it in that layer do not run; in such
a run no column is in that state. A rule's skill slot replacements are also its learn flags: in all 116 rules the
skills it teaches are the skills it slots. A character's id is its unit's. The registry names the output block as the
one-record table `class_change`, and the patch point `amayui.class_change.rules_run` (CALCCC@`0x5b`, after the walk
of `ccinit_chain_script_ids`) is where it is read; the game data export publishes it so, as a unit's title changes.

### SETL2DMOC (the Live2D models)

SETL2DMOC is a chain of comparisons: for `live2d_model_file_arg` equal to a model file, it loads that `.MOC` into slot
`live2d_slot_arg` (`0x341`) and its one to three `.PNG` textures (`0x345`, numbers 0 to 2), then exits
(`SETL2DMOC@0x0`..`0x21` for BM750A.MOC with BM750A01.PNG and its second). The base names 238 models with 322 textures,
`$1$` 9 with 12, `$2$` 18 with 24, `$3$` 43 with 44, `$4$` 10 with 10 and `$5$` 17 with 25: 335 models, the install's
335 `.MOC` files. Of these, 329 are the files `unit_live2d_models` names (every one it names has a branch); the other
six are TITLE.MOC, which TITLE asks for, and BM143A, BM165A, BM327A, BM704A and BM707A, which no table names. A chain
fragment's branches cover only its own append's models, so a file no layer names loads nothing. The walkers are BTL
(`@0x1f25`, `@0x36df`), INFOEN (`@0x1f80`) and TITLE (`@0x82e`). The Live2D ops themselves are in [the engine
notes](engine-re.md), "4.60B's Live2D".

### The characters' state

The tables feed saved per-character and per-slot state, indexed by `current_character_id` `G[0x546e02]` (characters
below 100), `current_battle_slot` `G[0x519af9]` (0 to 49) and `current_unit_id` `G[0x519afb]`:

- **On the first join** (UNITECH, when `character_levels` is 0, UNITECH@0xb6..0x192): `character_party_costs` from
  `unit_party_costs`, `character_levels` from `unit_start_levels`, `character_exp` `G[0x725b0]` to 0, `character_stats`
  `G[0x72934]` `[100][13]`, `character_stat_caps` `G[0x72e48]` `[100][13]`, `character_resistances` `G[0x72614]`
  `[100][8]` and `character_skills` `G[0x738d4]` `[100][8]` from the unit's arrays, then `character_learned_skill_flags`
  `G[0x73bf4]` `[100][1000]` from the skills, and `character_titles` `GS[0xbf8]` from `unit_titles`
  (UNITECH@0x30c..0x31a). The units UNITECH adds are its list `join_unit_ids` `G[0x546ddf]` `[8]`, `join_count`
  `G[0x546dff]` of them (UNITECH@0x10..0x25).
- **A class change** adds to them (CALCCC above); `character_class_change_state` `G[0x8c294]` `[100][20]` keeps which
  rules fired (FIELD@0xd946 and @0xddd3 copy it to and from `G[0xd959e]`).
- **A battle slot** (SETEN, for `current_battle_slot`): `slot_unit_ids` `G[0x61fc6]` `[50]` gives the unit,
  `slot_stage_enemies` `G[0x61ff8]` `[50]` the stage enemy record (into `G[0x519afa]`, 0 for a unit the stage did not
  place) whose routines and level win; then `slot_titles` `GS[0xbc6]`, `slot_party_costs` `G[0x6f0c2]`,
  `slot_move_routines` `G[0x70382]` and `slot_battle_routines` `G[0x70418]` `[50][3]`, `slot_pictures` `G[0x61c74]`
  `[50][17]`, `slot_stats` `G[0x624da]` `[50][13]` and `slot_levels` `G[0x62156]` (SETEN@0x0..0x21e).
- **The roster** (low): CALCCC@0xd6..0x127 walks entries 1 to 99 of `roster_unit_ids` `G[0x71d7c]` whose `roster_flags`
  `G[0x72164]` bit 0 is set, to see whether one is a unit of the character.

### What is saved

- **No table here is saved.** Every array of EBINIT, CNINIT, CVINIT and DGINIT, the class change block and its snapshot,
  and the Live2D arguments lie above the prefix; INIT2 rebuilds the four tables after the restore on a load, so a
  patched table reaches old saves where the game reads it directly: names, pictures, voices, Live2D files, drops,
  rewards, the voice page, degrees.
- **Copied into saved state, so a patch reaches only what is copied later:** a character's party cost, starting level,
  base stats, stat caps, resistances, skills and title are copied on the first join (UNITECH) and changed by class
  changes; a battle slot's unit, title, cost, routines, pictures, stats and level are copied when SETEN builds it.
  CCINIT's rules are code, rerun each time, but a fired rule is remembered in `character_class_change_state` and does
  not fire again.
- **Saved:** `speaker_id`, `speaker_name_form`, `degree_points`, `current_degree` and the per-character and per-slot
  arrays above, `character_titles` and `slot_titles` among the strings.
- **Kept in the shared profile:** `speaker_named_flags` (SC0000@0x1c4df, loaded by CONFIG2@0x10b5), `unit_seen_flags`
  (`G[0xa6bda]`, loaded by INFO@0x80a), `skill_known_flags` (`G[0xa6fc2]`, CALCCC@0x34a), and the voice options
  `voice_mute_switches`, `voice_volumes` and `voice_name_colors` ("INITCONFIG (the options)" in "Boot").

## Items, skills and the battle

Eight boot tables describe what a unit carries and how a battle runs, and one script fills a battle animation's parts
on demand. INIT2 calls them in this order: LKINIT `INIT2@0x13b`, ITINIT `@0x153`, SKINIT `@0x156`, ILINIT `@0x159`,
AFINIT `@0x15c`, OFINIT `@0x15f`, RTINIT `@0x16b` and BTANINIT2 `@0x1a1`; IMINIT `@0x144` (an item's growth levels)
belongs to "The castle, alchemy and the shops". INIT2 then puts BTANINIT in the first slot of the BTANINIT chain,
`btaninit_chain_script_ids` `G[0x7089b6]` (`INIT2@0x1a9`), and BTL calls the chain's 32 slots for each animation
(`BTL@0x455d`..`0x4580`; see "Boot", hook chains). Each append has a fragment of every table; what each adds is under
its table. Of the 40 fragments these write nothing: the five of ILINIT, LKINIT and AFINIT, `$4$OFINIT`, `$2$RTINIT`,
and `$2$`, `$3$` and `$5$` of BTANINIT2. `$2$BTANINIT`, `$3$BTANINIT` and `$5$BTANINIT` only return.

All of these tables lie above the saved prefix (integers from `G[0xf7ff0]`, strings from `GS[0xd5d]`), so a save keeps
none of their cells and INIT2 rebuilds them at every boot and every load. What a save keeps is what the consumers copy
below the prefix; it is listed at the end ("What is saved").

Four column orders recur. A stat row has 13 columns in the order REACH draws its labels (`REACH@0x0`..`0x3c`): 0 命中,
1 回避, 2 物攻, 3 物防, 4 魔攻, 5 魔防, 6 敏捷, 7 運, 8 移動, 9 ＣＰ, 10 ＨＰ, 11 ＳＰ, 12 ＦＳ. The registry names them
for every stat row in OME's words, as the other games' registries do: `accuracy`, `evasion`, `physical_attack`,
`physical_defense`, `magic_attack`, `magic_defense`, `agility`, `luck`, `movement`, `cp`, `max_hp`, `max_sp`,
`max_fs`; what ＣＰ stands for is not known. An element row has 8
columns, the element ids 0 to 7 of INIT2's `element_names` `GS[0x1f542]`: 無属 物理 地脈 冷却 火炎 電撃 神聖 暗黒
(`INFOIT@0xfaa`; REACH draws them after "耐性＋", `REACH@0x266d`). A condition row has 30 columns, the condition ids of
ILINIT. A recovery row has 3 columns: ＨＰ, ＳＰ, ＦＳ.

### AFINIT (races, affinity scale, item and skill categories)

No leader: AFINIT writes six short lists and one grid, each by its own id, cell by cell. INIT2's constants that the
same readers use are listed after it.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x1f52e]` | 1 |  | 1..15 | 人間 / … / 神格 | The race's name (INFOEN `@0x1526`, `$3$AGENCY@0x176c`). |
| `GS[0x1f54a]` | 1 |  | 0..11 | 激弱 / 強弱 / 弱点 / 軽弱 / 微弱 / －－ / 微減 / 軽減 / 強減 / 激減 / 無効 / 吸収 | The name of an affinity level, drawn beside an element (DRAWSTATUS `@0x12d0`, INFOEN `@0x1800`). |
| `G[0x6f22ef]` | 1 |  | 0..11 | 150 140 130 120 110 100 90 75 50 25 0 −100 | The damage percent of that level (CALCBTPARAM `@0x8df`, SELACT `@0x18e0`, the RTN_M providers). |
| `G[0x6f22fb]` | 10 | 1..7 | 1..15 | 0, 10, 25, 100 | The race's percent for a condition group, `10 × race + group` (the group is ILINIT's `G[0x6da5f4 + condition]`). ADDILLSUB gives no condition whose entry is 0 (`ADDILLSUB@0x13`..`0x2c`; CALCILL `@0x90`). Races 1 to 9 have 25 (6 to 8: 10) on groups 2, 3, 4 and 6 and 100 on 5 and 7; races 14 and 15 only group 7. |
| `GS[0x1f556]` | 1 |  | 0..26 | 基本 重要 消費 成長 売専 錬石 素材 防衛 装飾 軽装 中装 重装 軽靴 重靴 小盾 大盾 拳 鉄鎚 軽弓 斬包 書物 刀剣 重弓 人形 双盾 槍 投擲 | The item category's name (INFOIT `@0xf77`). |
| `G[0x6f23c3]` | 1 |  | 0..26 | 21, 31..37, 41..48, 51..61 | A frame per item category, drawn as its icon (med). |
| `G[0x6f23eb]` | 1 |  | 8..26 | 16 .. 65536 | The equipment slots a category takes: bit `4 × slot` for slots 0 weapon, 1 shield, 2 body, 3 boots, 4 accessory (DRAWTOOLTIP `@0x39` checks bit `4 × k`; CHANGEARM `@0x49`, FELLOW `@0x287d`, SETARMSTATE `@0xbf`). Weapons have 33 or 65 (bit 0 and bit 5 or 6), 重装 16640 (bits 8 and 14); what bits 5, 6 and 14 mean is not read. |
| `G[0x6f2413]` | 1 |  | 2..3 | 14761, 14762 | Written for 消費 and 成長 only; not read. |
| `GS[0x1f57e]` | 1 |  | 1..13 | 移動 行動 特殊 戦闘 必殺 魔法 回復 支援 範必 範魔 範回 範支 常時 | The skill category's name (INFOSK `@0xea2`). |
| `G[0x6f243b]` | 1 |  | 1..13 | 71..83 | A frame per skill category, its icon (DRAWSTATUS `@0xa76`, FELLOW `@0x3fef`, SELACT `@0x128c`, SELBOMB `@0xf00`). |

INIT2 writes four more lists that the item screens read (INIT2's own strings, after AFINIT's):

- `element_names` `GS[0x1f542 + element]`, 0 to 7, above.
- `item_book_tab_names` `GS[0x1f5b1 + tab]`, 0 to 8: 重要 素材 消費 武器 盾 防具 靴 装飾 施設. No script reads them by
  this base; the tab of an item is read through the next list.
- `item_category_tabs` `G[0x6ff5ac + category]`: the book tab of each item category, an inline copy of 27 values into
  categories 1 to 27 (`INIT2@0x122`): 重要 → 0, 消費 and 成長 → 2, 売専, 錬石, 素材 and 防衛 → 1, 装飾 → 7, the armours → 5, the boots →
  6, the shields → 4, the weapons → 3 (and 27, past the last category, → 3); 基本 keeps 0. INFOIT (`@0x8e9`, `@0xf8e`),
  ALCHEMY (`@0x1b56`), DRAWTOOLTIP (`@0x7fe`), SETTOOLLIST (`@0x105`), SHOP and FELLOW (`@0xb84`) read it.
- `rarity_labels` `GS[0x1f5a6]`..`GS[0x1f5aa]`: Ｃ ＵＣ Ｒ ＳＲ ＵＲ. No reader was found (low). `GS[0x1f5ab]` is ？ and
  `GS[0x1f5ad]`..`GS[0x1f5b0]` the sex labels INFOEN draws (`INFOEN@0x153d`); see "People: units, speakers, voices,
  class changes and degrees".

### ITINIT (items)

Leader `GS[0x18e40]`, the name, capacity 4000. 923 items, ids 1 to 3185: 732 in the base layer, 30 from `$1$ITINIT`
(1031..1035, 1041, 2031..2035, 2151..2153, 2451..2453, 2852, 2907..2909, 3097, 3105, 3110..3116), 24 from `$2$`
(1011, 1213, 2119, 2120, 2417, 2616, 2910, 3129..3145), 112 from `$3$` (35..40, 752..775, 1114, 1115, … 2921..2930,
3151, 3152, 3154..3174), 14 from `$4$` (41..44, 776..778, 3175..3180, 3185) and 11 from `$5$` (45, 1036..1039, 2166,
2464, 3181..3184). No fragment writes an item an earlier layer wrote. Every array lies on the grid `base + k × id`;
the stat row `G[0x5ac705]` has 13 cells an id, a stride init_layout does not try, so the leader names it.

An item's category (`G[0x55a685]`) groups the ids: 0 基本 3001..3185 (the bare-hand and monster weapons: 素手 3001),
1 重要 1..58 (keys and plans), 2 消費 201..231, 3 成長 281..289, 4 売専 301..335, 5 錬石 391..396, 6 素材 401..778,
7 防衛 801..836, 8 装飾 2801..3091, 9 軽装 2101.., 10 中装 2201.., 11 重装 2301.., 12 軽靴 2401.., 13 重靴 2501..,
14 小盾 2601.., 15 大盾 2701.., and the weapons 16 拳 1001.., 17 鉄鎚 1101.., 18 軽弓 1201.., 19 斬包 1301..,
20 書物 1401.., 21 刀剣 1502.., 22 重弓 1602.., 23 人形 1702.., 24 双盾 1802.., 25 槍 1905.., 26 投擲 2001.. (a
block of a hundred ids each; some members of a category sit in another's block, as 3087 虚無の傀衣).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x558745]` | 1 |  | 923 | 10..51160 | The list order: INFOIT sorts the 4000 ids by it (`INFOIT@0x898`). |
| `G[0x5596e5]` | 1 |  | 923 | 0..4 | The rank: DRAWTOOLTIP draws it as up to five stars (`DRAWTOOLTIP@0x89c`); DIG compares it with the dig level (`DIG@0x105`, against `G[0x93477 + x] / 100 / 10`). |
| `G[0x55a685]` | 1 |  | 923 | 0..26 | The category, above: its name is `GS[0x1f556 + category]` (`INFOIT@0xf77`), its tab `item_category_tabs`, its slots AFINIT's `G[0x6f23eb]`. ADDITEM gives nothing of category 0. |
| `G[0x55b625]` | 1 |  | 739 | 1 | 1 when the item has a book entry (INFOIT `@0x8ca`, INFO `@0x85c`). |
| `G[0x55c5c5]` | 1 |  | 41 | 1 | 1 on 41 重要 items, 5..45: a new game started from a cleared one does not carry them over (GAMESTART loads the stock and the two flags below from the shared profile only for an item with a category above 0 and this 0, `GAMESTART@0xcdf`..`0xd1a`). |
| `G[0x55d565]` | 1 |  | 96 | 1..3 | The weapon's least range (CALCSCOPE `@0x4c` into `G[0x5abe0]`; INFOIT `@0x11a7`). |
| `G[0x55e505]` | 1 |  | 96 | 2..9 | The weapon's greatest range (CALCSCOPE `@0x58` into `G[0x5abe1]`). |
| `G[0x55f4a5]` | 1 |  | 246 | 1..7 | The attack's element, 物理 to 暗黒 (INFOIT `@0xfaa` draws `element_names`). |
| `G[0x5613e5]` | 8 | 1..7 | 49 | −2..3 | An affinity change per element, in affinity levels (CALCARM `@0x0`, INFOIT `@0x148d`, CALCREVISE `@0x50b`). |
| `G[0x5690e5]` | 5 | 0..2 | 74 | 1..26 | The characters who may equip it, up to five: SETARMSTATE compares each with the unit's character `G[0x546e02]` and sets bit 0 of `G[0x5cbb05 + item]` (`SETARMSTATE@0x1a3`). |
| `G[0x56eea5]` | 1 |  | 12 | 4 | A mask over the unit's sex `G[0x52a49c + unit]`, set on 12 revealing outfits: 4, female only (SETARMSTATE `@0x20d`); 誘惑の水着鎧's line says 女性専用. |
| `G[0x56fe45]` | 1 |  | 10 | 1 | 1 on ten cursed items: FELLOW refuses to take one off, "は外すことが出来ない" (`FELLOW@0x10fd`). |
| `G[0x570de5]` | 30 | 1..25 | 152 | −5..5 | The level of each condition an attack with it gives (USEITEM `@0x55c`, CALCDMG `@0x1438`); INFOIT names it `GS[0x1e494 + 5 × condition + level − 1]` (`INFOIT@0x1045`). 26 items have −5 and 8 have −1; what a negative level does is not read. |
| `G[0x58e2a5]` | 30 | 9..17 | 63 | 1..5 | The level of each condition the wearer has while it is equipped (EQUIP `@0xf9`, CALCREVISE `@0x3d2`). |
| `G[0x5ab765]` | 1 |  | 244 | 11..746 | The skill it gives (INFOIT `@0xfc1` draws `GS[0x1d4f4 + skill]`; CALCARM `@0x3a` puts it in `G[0x519af8]`). |
| `G[0x5ac705]` | 13 | 0..12 | 487 | −50..200 | The stat row (CALCARM `@0x17` copies it into `G[0x519ae9]`..; INFOIT draws every column but ＣＰ). |
| `G[0x5b9225]` | 1 |  | 94 | −10..50 | One more bonus, into `G[0x519af6]` (CALCARM `@0x2e`), to which IMINIT's growth rows add; likely the critical rate (med). |
| `G[0x5ba1c5]` | 3 | 0..2 | 18 | −4..999 | The recovery row a use gives (USEITEM `@0x332`, adding to the unit's `G[0x629ee + 3 × unit + k]`; INFOIT `@0x1280`). |
| `G[0x5be045]` | 1 |  | 341 | 1..326 | The weapon's battle animation, a BTANINIT2 id: CALCDMG puts the weapon's into `battle_animation_in_play` (`CALCDMG@0xe6`). |
| `G[0x5befe5]` | 3 | 0..1 | 637 | 2..64000 | The price (column 0, read by SHOP) and what it sells for (column 1, a fifth or a tenth of it): ADDITEM, ADDSTOCK, USEITEM, CHANGEARM and ALCHEMY pay column 1 (`ADDITEM@0x86`). |
| `G[0x5c2e65]` | 6 | 0..5 | 365 | 1..20 | The 錬石 its 錬成 takes, one column per stone: ALCHEMY maps column k to item 391 + k by its inline list (`ALCHEMY@0x58`, 391..396, 地脈の錬石 to 暗黒の錬石) and takes the count from the stock (`ALCHEMY@0x149b`..`0x14eb`); INFOIT draws them (`@0x14e5`). |
| `G[0x5c8c25]` | 1 |  | 20 | 801..836 | For a 防衛 item, the EBINIT unit it sets on the map (FIELD `@0x33b5` into `G[0x519afb]`; DRAWCHP `@0x959`). |
| `GS[0x18e40]` | 1 |  | 923 | 青銅の導鍵 / 白銀の導鍵 / 黄金の導鍵 | The name. |
| `GS[0x19de0]` | 1 |  | 203 | 通路を塞ぐ扉　HP0で破壊される … | A short line (DRAWTOOLTIP `@0xafe`, FIELD `@0x10394`). |
| `GS[0x1ad80]` | 2 | 0..1 | 741 | 【重要：青銅の導鍵（せいどうのどうけ … | The book's title line and description. |

Three arrays in the run are read but never written: `G[0x56df05]` (a mask SETARMSTATE tests against bit `G[0x52a0b4 +
unit]`, `@0x1d0`), `G[0x5bd0a5]` (a spread USEITEM adds to the recovery, `@0x364`..`0x39a`) and `G[0x5c1ec5]` (no
reader).

CALCARM turns an item into a unit's bonus: from the item `G[0x519adf]` and its growth level `G[0x519ae0]` it fills the
stat row, the bonus, the granted skill and the affinity changes into `G[0x519ae9]`..`G[0x519af8]` (`CALCARM@0x0`..),
adding IMINIT's growth rows for that level.

Who may equip an item: SETARMSTATE works it out for one party member, roster entry `G[0x546e00]`, into bit 0 of each
item's `G[0x5cbb05 + item]` (zeroed first, `SETARMSTATE@0x0`). It takes the entry's unit into `current_unit_id` and its
character, the unit's canonical character or else the unit, into `current_character_id` (`@0x21`..`0x4a`). For each
item:

- The character's `unit_equippable_masks` must have the bit of the item's category, or the item is passed over
  (`@0x78`..`0x8d`).
- The item's slot is the first slot k whose bit 4k its category's `item_category_slot_masks` has (`@0x94`..`0xe5`).
  When the unit's `unit_exclusive_slot_masks` has bit k, the item is allowed only when its `item_wearers` lists the
  character, so one that lists no one is refused (`@0xe8`..`0x156`): units 20, 22, 23 and 24 take in their weapon slot
  only weapons that name them. Otherwise an item with no wearers is allowed, and one with wearers only to the
  characters it lists (`@0x15c`..`0x1cd`). 74 items list wearers, characters 1 to 26, three at most.
- A nonzero `item_race_masks` `G[0x56df05 + item]` refuses the item to a unit whose race's bit is clear (`@0x1d0`); no
  ITINIT layer writes it. A nonzero `item_outfit_masks` refuses it to a unit whose sex's bit is clear (`@0x20d`).
- Bit 2 copies bit 0 (`@0x24a`); bit 1 marks the entry's five equipped items, `G[0x71de0]` `[100][5]` (`@0x26e`..).

A character id is the unit with the same id (characters 1 to 26 are units 1 to 26), which is how the game data export
publishes the wearers: an item page names its characters, and a unit's page lists the items only it may equip.

Giving an item: ADDITEM takes the item `G[0x546e03]` and a count `G[0x546e04]`. It gives nothing of category 0. The
stock is `item_stock` `G[0x8cebb + item]`, at most 99, at most 1 for category 1; what is beyond it is sold at column 1
into the money `G[0x8ca65]`, held between −9999999 and 9999999 (`ADDITEM@0x86`, `@0x294`). It sets `G[0x8edfb + item]`
to 1, and `item_known_flags` `G[0x8de5b + item]` to 1, which it stores in the shared profile unless `G[0x708024]` or
`G[0x708ad8]` is set. When the item gives a skill, ADDITEM marks it and the skills it bundles (SKINIT's `G[0x6c84e2]`)
as learned in `skill_known_flags` (`ADDITEM@0x17c`..`0x195`, see SKINIT). For a 重要 item it sets cell 9000 + item of
`G[0x13d7]` to whether the item is held (`ADDITEM@0x1cb`..`0x1f5`). When `G[0x5cd87]` is 1 and the count above 0 it runs
CHECKMISSION for the missions (`ADDITEM@0x1fc`..`0x218`; see "The field: digging, cards, missions and the world map").

### SKINIT (skills)

Leader `GS[0x1d4f4]`, the name, capacity 1000. 450 skills, ids 1 to 803: 388 in the base layer, 13 from `$1$SKINIT` (99,
219, 335..337, 392, 393, 535, 544, 545, 559, 671, 672), 2 from `$2$` (503, 708), 22 from `$3$` (349, 350, 352, 354..357,
396..400, 609..616, 777, 778), 14 from `$4$` (431..436, 621..623, 703..705, 744, 745) and 11 from `$5$` (437..442, 624,
709, 710, 717, 747). No fragment writes a skill an earlier layer wrote. The stat row `G[0x6d2cda]` (13 cells an id, a
stride init_layout does not try) and three arrays with few records (`G[0x6c6d72]`, `G[0x6c7542]`, `G[0x6d6f42]`) are
named by the leader. The 71 skills of categories 9 to 12 (範必 範魔 範回 範支), ids 701 to 792, are named …Ｍ and carry the area
fields (`G[0x6ca422]`..`G[0x6cabf2]`, `G[0x6d9a3a]`, `G[0x6d9e22]`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x6c65a2]` | 1 |  | 450 | 10..9999 | The list order: INFOSK, BTL, CALCDMG, SETTOOLLIST and SHOWGROW sort the 1000 ids by it (`INFOSK@0x8a9`, `BTL@0x360`). |
| `G[0x6c698a]` | 1 |  | 87 | 56..261 | For a ranked skill, the id of its rank Ⅰ (対空迎撃Ⅰ..Ⅲ: 111): BTL and CALCREVISE test the family (`BTL@0xae1` against 171 威圧, `CALCREVISE@0x8cf`). |
| `G[0x6c6d72]` | 1 |  | 2 | 501 | 501 on 結騎捕獲 and 結騎捕獲・改: SCJUMP tests the unit's skill family for 501 (`SCJUMP@0xec81`). |
| `G[0x6c715a]` | 1 |  | 450 | 1..13 | The category, `GS[0x1f57e + category]` (`INFOSK@0xea2`; FIELD, CALCBTPARAM, SELACT, CALCSCOPE and 15 more branch on it). |
| `G[0x6c7542]` | 1 |  | 4 | 2..3 | On the four transfer skills (強制転送 2, 転送, 強制帰還, 転送救助 3): which cells FIELD lets it target (`FIELD@0x4b6a`..`0x4ba6`; 1 any, 2 an empty one); low. |
| `G[0x6c792a]` | 1 |  | 447 | 1 | 1 when the skill has a book entry (INFOSK `@0x8db`, INFO `@0x998`). |
| `G[0x6c7d12]` | 1 |  | 4 | 1 | 1 on 吸収された力, 未修練, 気弱な姫 and 元に戻る: ADDSKILL also writes such a skill into column 3 of `G[0x71fd4 + 4 × k]` for each entry k (of 100) whose `G[0x71d7c + k]` is the unit (`ADDSKILL@0x51`..`0xdb`); FELLOW and SETTOOLLIST test it. |
| `G[0x6c80fa]` | 1 |  | 373 | 1..50 | The cost of setting the skill: FELLOW adds it to `G[0x6ff602]` and refuses, with a sound, past `G[0x624e3]` (`FELLOW@0x135e`); INFOSK draws it (`@0x1063`). |
| `G[0x6c84e2]` | 5 | 0..3 | 12 | 11..266 | The skills learning it also teaches (ADDSKILL `@0x132`, ADDITEM `@0x17c`; FIELD, ALCHEMY, BTL, CALCCC, CALCREVISE, UNITECH). |
| `G[0x6c986a]` | 1 |  | 285 | 1..6 | The least range (INFOSK draws `least-greatest`, `@0xfad`..`0xfed`; CALCSCOPE, SELACT, CALCBTPARAM). |
| `G[0x6c9c52]` | 1 |  | 285 | 1..10 | The greatest range (CALCSCOPE `@0x193`). |
| `G[0x6ca03a]` | 1 |  | 33 | 2^17..2^26 | A single bit, read by CALCSCOPE for the scope (`@0x514`, `@0x558`); its meaning is not read. |
| `G[0x6ca422]` | 1 |  | 71 | 1..3 | For a 範 skill, whom it strikes: 3 on the seven 範回 and 範支 ones, 1 on 46 and 2 on 18 of the others (SETBOMBTARGET `@0x61`, BOMBSEEK, SELBOMB, FIELD); med. |
| `G[0x6ca80a]` | 1 |  | 71 | 1..5 | For a 範 skill, its area shape: BOMBSEEK (`@0x50`) and INFOSK (`@0x130f`, a local list of names) read it. |
| `G[0x6cabf2]` | 1 |  | 60 | 2..5 | For a 範 skill, the area's size (INFOSK draws it, `@0x100f`; FIELD `@0x6b37`, SELBOMB). |
| `G[0x6cafda]` | 1 |  | 5 | 2..5 | Read with it by FIELD (`@0x6b45`), BTL (`@0x5a6`) and CALCSCOPE; undecoded. |
| `G[0x6cb3c2]` | 1 |  | 189 | 1..8 | A group of attacks (1 for 47, 5 the 炎槍 ones, 6 the 電磁 ones, 8 the 闇 ones) read by the RTN_M05x providers, BTRTN, CALCBTPARAM, SELBOMB and SETMVWORK; undecoded. |
| `G[0x6cb7aa]` | 30 | 1..24 | 131 | 1..5 | The level of each condition it gives (INFOSK `@0xf0a` names them; FIELD `@0x705a`, CALCDMG). |
| `G[0x6d2cda]` | 13 | 0..12 | 306 | −30..100 | The stat row while it acts (防御: 回避 10, 物防 3, 魔防 3); INFOSK draws twelve columns (`@0x1077`..`0x1302`), CALCDMG, CALCBTPARAM, CALCREVISE, CALCSUPPORT add them. |
| `G[0x6d5fa2]` | 1 |  | 62 | −10..50 | One more bonus beside the stat row (INFOSK `@0x119d`, CALCDMG `@0xa02`, CALCREVISE, CALCSUPPORT); likely the critical rate, as ITINIT's (med). |
| `G[0x6d638a]` | 3 | 0..2 | 278 | −50..200 | The recovery row of a use: ＨＰ healed (7 skills), the ＳＰ it costs as a negative (278), ＦＳ (4) (INFOSK `@0x111f`..`0x1190`, FIELD `@0x3586`). |
| `G[0x6d6f42]` | 1 |  | 15 | 5 | `skill_exp_rewards`: the experience a use in a stage gives its user (FIELD `@0x71e2`, `@0x8373`; "Experience" below). The fifteen are skills of 回復, 支援, 範回 and 範支, not only those whose line ends "T5". |
| `G[0x6d732a]` | 1 |  | 58 | 5..100 | A percent, drawn as 100 when 0 (INFOSK `@0x1031`..`0x1056`; CALCDMG `@0x764`, BTL `@0xb14`); likely the chance it works (med). |
| `G[0x6d7712]` | 1 |  | 251 | 1..744 | The battle animation, a BTANINIT2 id (BTL `@0x13a0`, CALCDMG `@0xc0` into `battle_animation_in_play`). |
| `G[0x6d7afa]` | 4 | 0 | 5 | −1, 2 | Column 0 on the cover skills 援護防御Ⅰ..Ⅲ and お助けメイド (−1) and 女神援護 (2) (BTL `@0x214`, CALCDMG `@0x3ac`); undecoded. |
| `G[0x6d8a9a]` | 2 | 0..1 | 18 | 1..56 | Two numbers on 18 skills (BTL `@0x72a`, CALCSCOPE `@0x1c3`, FIELD, SELACT); undecoded. |
| `G[0x6d926a]` | 1 |  | 3 | 1 | 1 on 捕獲攻撃, 結騎捕獲・改 and イルザの束縛弾, the capturing attacks (BTRTN `@0xfe`, FIELD `@0xb381`); med. |
| `G[0x6d9652]` | 1 |  | 16 | 15122..19973 | Passed to WARPU for the move skills' effect (FIELD `@0x34d8`); undecoded. |
| `G[0x6d9a3a]` | 1 |  | 74 | 19974..67109285 | A picture FIELD sets as a texture for a 範 skill (`FIELD@0x78fd`..`0x7920`). |
| `G[0x6d9e22]` | 1 |  | 74 | 2668..20011 | Read by FIELD beside it (`@0x7e00`); undecoded. |
| `G[0x6da20a]` | 1 |  | 15 | 1 | 1 on 15 範 skills (FIELD `@0x7a0e`); undecoded. |
| `GS[0x1d4f4]` | 1 |  | 450 | 防御 / 鉄壁 / 不動 | The name (16 readers). |
| `GS[0x1d8dc]` | 1 |  | 449 | 回避+10 物防&魔防+3　攻撃不可 … | A short line (REACH `@0x290d`, FELLOW `@0x459e`, STATUS). |
| `GS[0x1dcc4]` | 2 | 0..1 | 449 | 【行動：防御】 … | The book's title line and description (INFOSK `@0xeb2`, FELLOW `@0x4910`). |

Learning a skill: ADDSKILL takes the unit `G[0x519afb]` (its base unit `G[0x52ac6c + unit]` when that is set) and the
skill `G[0x6c61b9]`. It sets the unit's `G[0x73bf4 + 1000 × unit + skill]` to 1 (`ADDSKILL@0x28`..`0x4c`), and,
outside the cases `G[0x708024]` or `G[0x708ad8]`, marks the skill and those it bundles learned in `skill_known_flags`
`G[0xa6fc2 + skill]`, kept in the shared profile (`ADDSKILL@0xe3`..`0x14f`). INFOSK reads `skill_known_flags` and the
shared profile's `G[0xe87f2 + skill]` (`INFOSK@0x8e9`, `@0xe4d`).

### ILINIT (conditions)

Leader `GS[0x1e494]`, the level names, five an id, capacity 30. 27 conditions, all in the base layer: 1 即死, 2 ＨＰ吸, 3
ＳＰ吸, 4 ＦＳ吸, 6 魅了, 7 混乱, 8 麻痺, 9 猛毒, 10 水流, 11 強酸, 12 炎症, 13 恐怖, 14 再生, 15 技再, 16 疲再, 17 高揚, 18 命中, 19 回避, 20 物攻, 21 物防,
22 魔攻, 23 魔防, 24 速度, 25 痛打, 26 歩低, 27 帰還不可, 29 チャージ; each has a name per level Ⅰ to Ⅴ (即死 and 帰還不可 one). A condition's
two first cells come before its first name (`ILINIT@0x0`, `@0x5`): they belong to it. The per-level stat row
`G[0x6da720]` (45 cells an id, a stride init_layout does not try) is named by the leader. The fragments write nothing.
`condition_in_work` `G[0x6da5f2]` is the condition ADDILLSUB, CALCILL, EQUIP and CALCDMG work on, and `G[0x6da5f3]` its
level.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x6da5f4]` | 1 |  | 27 | 2..7 | The group whose race percent applies, AFINIT's `G[0x6f22fb + 10 × race + group]` (`ADDILLSUB@0x13`, `CALCILL@0x89`): 2 即死 and 恐怖, 3 魅了 and 混乱, 4 麻痺 and 猛毒, 5 the three 吸, 6 水流, 強酸 and 炎症, 7 the rest. |
| `G[0x6da612]` | 1 |  | 12 | 22..85 | The skill that keeps it off: ADDILLSUB gives no level to a unit with it (`ADDILLSUB@0x33`..`0x5a`): 79 即死無効, 80 吸収無効, 81 魅了無効, 82 混乱無効, 83 麻痺無効, 76 毒無効, 22 潜水 (水流), 84 強酸無効, 23 耐熱 (炎症), 85 恐怖無効. |
| `G[0x6da630]` | 1 |  | 16 | 1 | 1 on the three 吸, 14..24, 25 and 29: CALCILL gives a condition without it to no unit whose `G[0x52a884 + …]` is set (`CALCILL@0x19`..`0x43`). |
| `G[0x6da64e]` | 1 |  | 8 | 1 | 1 on 6 to 13: RECOVER resets these to `G[0x6fda6 + 30 × unit + condition]` (`RECOVER@0x71`..`0x95`); EQUIP reads it (`@0x196`); med. |
| `G[0x6da66c]` | 1 |  | 23 | 2..19 | A frame, the condition's icon (DRAWILLTIP `@0x225`, DRAWCHSTATE `@0x164`). |
| `G[0x6da68a]` | 5 | 0..4 | 26 | −1..10 | A number per level ADDILLSUB uses when it gives the condition (`@0x179`, `@0x192`): 5 on most, −1 on nine; likely the turns it lasts, −1 for good (med). |
| `G[0x6da720]` | 45 | 0..44 | 11 | −50..20 | The stat change per level, `45 × condition + 9 × (level − 1) + stat`, stats 0..8 of the stat row: CALCREVISE adds it to the unit's `G[0x624da + 13 × unit + stat]` (`CALCREVISE@0xb3c`..`0xb7d`). |
| `G[0x6dac66]` | 1 |  | 2 | 10 | On 高揚 and 痛打: CALCREVISE adds `value × level / 5` to the unit's `G[0x62a84 + unit]` (`@0xb8e`..`0xbb1`). |
| `G[0x6dac84]` | 15 | 0..14 | 11 | −5..10 | The recovery row per turn and level, `15 × condition + 3 × (level − 1) + k`: ＨＰ吸 2..10 of ＨＰ, 猛毒 −1..−5, 再生 2..10 (CALCDMG `@0x1560`, FIELD `@0xbc1d`). |
| `GS[0x1e494]` | 5 | 0..4 | 27 | 即死 / ＨＰ吸Ⅰ / ＳＰ吸Ⅰ | The name of each level (INFOIT `@0x1045`, INFOSK `@0xf5f`, DRAWILLTIP). |

A unit's levels are `G[0x6f1ee + 30 × unit + condition]` (ADDILLSUB `@0x61`, RECOVER), in the saved range.

### OFINIT (装備リンク: equipment links)

Leader `GS[0x1e58e]`, the name, capacity 1000. 93 links, ids 1 to 97: 83 in the base layer (1..21, 23..84), 85 from
`$1$OFINIT`, 86..88 from `$2$`, 91..95 from `$3$` and 97 from `$5$`; `$4$OFINIT` writes nothing. A link is a set of
equipment that gives a bonus when worn together. The stat row `G[0x6eec3f]` (13 cells an id, a stride init_layout does
not try) and `G[0x6f1f07]` (one record) are named by the leader.

CALCOUTFIT finds a unit's link (`CALCOUTFIT@0x8b`..`0x1c6`): it takes the five slots, the unit's
`G[0x6205c + 5 × unit + slot]` unless `G[0x519acc + slot]` overrides one, walks the links from the highest list order
down and keeps in `outfit_link_in_work` `G[0x6dafd6]` the first whose name is set and whose every slot passes. For a
slot, when `G[0x6dc747]` names an item the worn one must be it; otherwise a negative `G[0x6db3bf]` wants the slot empty,
a positive one is a mask the worn item's category must be a bit of, and 0 takes anything. CALCREVISE keeps the unit's
link in `G[0x71d18 + unit]` and adds its bonuses (`CALCREVISE@0x644`..`0x755`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x6dafd7]` | 1 |  | 93 | 10..880 | The list order; the highest that fits wins (CALCOUTFIT `@0x8b`). |
| `G[0x6db3bf]` | 5 | 0..4 | 18 | −1, 2^16..2^26 | Per slot, −1 for an empty slot or a mask of item categories (機軸鎚使い: 2^17, 鉄鎚) (`CALCOUTFIT@0x144`..`0x1a8`; INFOOF `@0xd72`). |
| `G[0x6dc747]` | 5 | 0..4 | 82 | 1011..3001 | Per slot, the item that must be worn (`CALCOUTFIT@0x10e`; INFOOF `@0xd34`). |
| `G[0x6ddeb7]` | 8 | 1..7 | 5 | −1, 1 | The element row of affinity changes: CALCREVISE adds it to the unit's `G[0x621ba + 8 × unit + element]` (`@0x6b3`; DRAWOUTFITTIP `@0x254`). |
| `G[0x6dfdf7]` | 30 | 1..6 | 13 | 1..2 | The level of each condition its attacks give, with a line in `GS[0x1e976]` (CALCDMG `@0x144a`; INFOOF `@0xe9a`). |
| `G[0x6e7327]` | 30 | 14..15 | 13 | 1..3 | The level of each condition its wearer has (EQUIP `@0x124`, CALCREVISE `@0x644`). |
| `G[0x6ee857]` | 1 |  | 25 | 2..503 | The skill it gives: CALCREVISE writes it into the unit's `G[0x62ab6 + 14 × unit + 9]` (`@0x742`); DRAWOUTFITTIP draws its name (`@0x84`). |
| `G[0x6eec3f]` | 13 | 0..12 | 84 | −2..50 | The stat row (INFOOF `@0xfe0`..; CALCREVISE). |
| `G[0x6f1f07]` | 1 |  | 1 | 5 | 5 on 暗殺者: CALCREVISE adds it to the unit's `G[0x62a84 + unit]` (`@0x729`), where ILINIT's 痛打 adds too (med: the critical rate). |
| `GS[0x1e58e]` | 1 |  | 93 | すっぴん / ノーガード / 機軸鎚使い | The name (CALCOUTFIT `@0xbf`, INFOOF, DRAWOUTFITTIP). |
| `GS[0x1e976]` | 1 |  | 26 | 攻撃時『即死』効果 … | A line for the conditions its attacks give (DRAWOUTFITTIP). |
| `GS[0x1ed5e]` | 2 | 0..1 | 93 | 【装備リンク：すっぴん】 … | The book's title line and description (INFOOF). |

### LKINIT (結陣: formations)

Leader `GS[0x1fc5e]`, the name, capacity 30. Six formations, 1 双結陣, 2 列結陣, 3 箱結陣, 4 突結陣, 5 鈎結陣, 6 雷結陣,
all in the base layer; the fragments write nothing. A formation is a shape COUNTLINK finds on the grid
`G[0xa2054 + 38 × row + column]` (`COUNTLINK@0x261`..`0x28a`), and what it raises is its stat row.
The arrays lie back to back: `G[0x707dde]` (13 × 30), `G[0x707f64]` (30), `G[0x707f82]` (4 × 30); the leader names
all three. `formation_link_in_work` `G[0x707ddd]` is the formation DRAWLINKTIP draws (also SELFORT, SELPLANT).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x707dde]` | 13 | 0..12 | 6 | 5..30 | The stat row: 双 命中 20, 列 回避 20, 箱 ＨＰ 30 and ＳＰ, ＦＳ 10, 突 物攻 and 魔攻 10, 鈎 物防 and 魔防 10, 雷 敏捷 10 and 運 5 (DRAWLINKTIP `@0xb1`..). |
| `G[0x707f64]` | 1 |  | 1 | 5 | 5 on 雷結陣: COUNTLINK adds it times the count of that formation `G[0x93488 + formation]` into `G[0x93486]` (`COUNTLINK@0x501`..`0x516`); low. |
| `G[0x707f82]` | 4 | 0..3 | 6 | 23..1856 | Up to four bit patterns of the shape (likely its turns): COUNTLINK matches each against the grid's cells, `pattern & cells = pattern` (`COUNTLINK@0x2c1`, `@0x3be`..`0x3f4`). |
| `GS[0x1fc5e]` | 1 |  | 6 | 双結陣 / 列結陣 / 箱結陣 | The name (DRAWLINKTIP `@0x74`). |
| `GS[0x1fc7c]` | 1 |  | 6 | 命中上昇 / 回避上昇 / 最大ＨＰ等上昇 | What it raises. |

COUNTLINK clears the saved counts `G[0x93488 + formation]` (`COUNTLINK@0xc`), walks formations 1 to 29
(`COUNTLINK@0x2a4`..`0x2ba`) and counts what it finds there (`@0x487`..`0x4a5`).

### BTANINIT2 and BTANINIT (battle animations)

BTANINIT2: leader `G[0x6f3420]`, six cells an id, capacity 1000; no strings. 138 animations, ids 1 to 744: 129 in the
base layer (1..15, 25..37, 51..64, 101..121, 200..216, 301..328, 401, 501..520), 16, 217, 701, 721 and 722 from
`$1$BTANINIT2`, 741..744 from `$4$`. The three arrays lie back to back. An item's (`G[0x5be045]`) or a skill's
(`G[0x6d7712]`) animation goes into `battle_animation_in_play` `G[0x6f341e]` (`CALCDMG@0xc0`..`0xed`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x6f3420]` | 6 | 0..5 | 138 | 1..730 | The effect of each of its six parts, a BTANINIT case (0 none). |
| `G[0x6f4b90]` | 6 | 2..5 | 125 | 200..1300 | A time per part, in milliseconds (BTL `@0x45ed`, `@0x4706`, …); likely when it starts (med). |
| `G[0x6f6300]` | 1 |  | 125 | 600..1500 | The animation's length: BTL ends it once its clock passes this and 500 more (`BTL@0x4a10`..`0x4a4e`; `@0x3f1f`); med. |

BTANINIT is not a table: it runs on demand, from the BTANINIT chain, for the animation in play. For each part 0 to 5 it
reads the effect `G[0x6f3420 + 6 × animation + part]` and, on a case per effect, writes that part's
parameters into the part cells `G[0x6f66e8 + part]`, `G[0x6f66ee + part]`, … `G[0x6f6748 + 3 × part]`
(`BTANINIT@0x7b`..; effect 1 at `@0x9a`..`0x118` writes 0x3a3b into the first). The base script has the cases 1 to 720
(231 of them); `$1$BTANINIT` adds 129, 130, 337, 338, 433, 434, 721 and 722, `$4$BTANINIT` 723 to 730; `$2$`, `$3$` and
`$5$` have none.

### RTINIT (unit routines)

Leader `G[0x1d0eba]`, fifty cells an id, capacity 1000, with the battle half's first array `G[0x2f5e3a]` as a second
leader (a routine may have battle steps only); no strings. 324 routines, ids 1 to 999: 261 in the base layer, 8 from
`$1$RTINIT` (501..508), 42 from `$3$` (509..513, 515..536, 545..553, 555..560), 2 from `$4$` (543, 544) and 11 from
`$5$` (514, 537..542, 554, 561..563); `$2$RTINIT` writes nothing. The leader names every
array, since most have a record or none.

A routine is a list of up to 50 steps (the column). The arrays fall in two halves of 24 slots of 50000 cells: the move
half from `G[0x1d0eba]`, which MVRTN walks, and the battle half from `G[0x2f5e3a]`, which BTRTN walks. Each half has
eight arrays of one cell a step, two of three and two of five. The unit's routine is `G[0x70382 + 3 × unit + phase]`
(`MVRTN@0xcd`); the routine and step in work are `routine_in_work` `G[0x1d0eb8]` and `routine_step_in_work`
`G[0x1d0eb9]`.

MVRTN (`MVRTN@0x10e`..`0x186`): for each step, the provider `p` = `G[0x1d0eba + 50 × routine + step]` (0 ends the
list), a roll below the chance `G[0x1dd20a + …]` out of 100, then the step's tests (`MVRTN@0x1c5`), then it calls
RTN_M`p` (its local list of script ids, `MVRTN@0x8c`..: the provider numbers are the scripts' numbers, RTN_M001 to
RTN_M072). BTRTN does the same with the provider `G[0x2f5e3a + …]` and RTN_B`p`, and the chance `G[0x30218a + …]`
against the unit's next pre-rolled number `G[0x5697a + 20 × unit + step]` (`BTRTN@0x191`..`0x1f2`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x1d0eba]` | 50 | 0..8 | 308 | 1..72 | The move step's provider, RTN_M001..RTN_M072 (`MVRTN@0x12b`). |
| `G[0x1dd20a]` | 50 | 0..8 | 308 | 10..100 | Its chance in percent (`MVRTN@0x15c`). |
| `G[0x1e955a]` | 50 | 0..7 | 265 | −1..567 | The step's first parameter, read by 29 providers (RTN_M001.., RTN_B004, RTN_B006). |
| `G[0x1f58aa]` | 50 | 0..7 | 157 | −1..558 | Its second parameter (18 providers; RTN_M007 `@0xc2`). |
| `G[0x201bfa]` | 50 | 0..7 | 92 | 1..95 | Its third parameter (RTN_M011 `@0x326`, 8 providers). |
| `G[0x20df4a]` | 50 | 0 | 4 | 2 | A fourth, on four routines (2 readers). |
| `G[0x2265ea]` | 50 | 0..1 | 6 | 1..5 | Read by MVRTN (`@0x2b6`) and 8 providers; undecoded. |
| `G[0x23293a]` | 150 | 0..21 | 28 | 4076..8268 | Three cells a step, tested by MVRTN (`@0x1f5`); undecoded. |
| `G[0x25732a]` | 150 | 0 | 1 | 6606 | Three cells a step, tested by MVRTN (`@0x26b`); undecoded. |
| `G[0x27bd1a]` | 250 | 11..16 | 1 | 1 | Five cells a step (one reader). |
| `G[0x2f5e3a]` | 50 | 0..2 | 15 | 1..5 | The battle step's provider, RTN_B001..RTN_B005 (`BTRTN@0x191`). |
| `G[0x30218a]` | 50 | 0..2 | 15 | 50..100 | Its chance in percent (`BTRTN@0x1c8`). |
| `G[0x30e4da]` | 50 | 0 | 6 | 319, 788..792 | Its skill: 788 回復陣Ｍ to 792 英雄陣Ｍ (one reader). |
| `G[0x3578ba]` | 150 | 0 | 1 | 6606 | Three cells a battle step, tested by BTRTN (`@0x273`); undecoded. |

Read and never written: the move half's `G[0x2b8daa]` (five a step) and the battle half's `G[0x34b56a]`, `G[0x37c2aa]`,
`G[0x3a0c9a]`, `G[0x3ddd2a]` (BTRTN `@0x2e9`..`0x3d4`). The move half's seventh array (`G[0x21a29a]`) and the battle
half's fourth to seventh (`G[0x31a82a]`..`G[0x33f21a]`) are neither written nor read.

### Experience (COMMITBTL, FIELD and ADDEXP)

ADDEXP adds `experience_award_amount` `G[0x708023]` to a character. Its four callers set the amount just before calling
it, all in a stage:

- **A fight.** BTL sets `system_mode` to 5 for the fight it runs (`BTL@0x438`) and calls COMMITBTL as it ends
  (`BTL@0x662d`). COMMITBTL first sets `battle_outcome_bits` `G[0x928a6]`: 1 when the ＨＰ (`slot_current_points`
  `G[0x629ee]`) of `battle_target_slot` `G[0x61c73]` is 0, else 2 when that of `battle_actor_slot` `G[0x61c72]` is,
  else 4 (`COMMITBTL@0x0`..`0x4c`). It gives nothing when neither slot is on side 1 (`slot_sides` `G[0x6f158]`), when
  the other slot's side is not hostile to side 1 (`stage_side_alliances`, `@0x51`..`0xfa`), or when the side-1 slot is
  the one that went down (`@0x12f`..`0x167`). Otherwise the side-1 slot gets the experience, whether it attacked or
  defended. The level gap is the other slot's `slot_levels`, lowered to its unit's `unit_exp_level_limits`, less the
  side-1 slot's (`@0x1a9`..`0x1fa`), and it picks a percentage (`@0x1ff`..`0x2e9`):

  | Level gap | 3 or more | 2 | 1 | 0 | −1 | −2 | −3 or less |
  |---|---|---|---|---|---|---|---|
  | The other slot went down | 250 | 200 | 150 | 100 | 75 | 40 | 20 |
  | Neither went down | 40 | 30 | 20 | 10 | 10 | 10 | 10 |

  `battle_exp_award` `G[0x6f341a]` is the other unit's `unit_exp_rewards` × the percentage / 100, rounded down and at
  least 1 (`@0x2ee`..`0x311`). In mode 5, COMMITBTL sets `current_battle_slot` to the side-1 slot and calls ADDEXP with
  it (`@0x316`..`0x32e`). Played in the port on 2026-11-29, with a mod reading the cells at the base mod's event:
  アヴァロ, at level 1, got 20 from a 牙コウモリ of level 3 (reward 10) that attacked him and fell to his counter, and
  3 from a 雷蝶 of level 3 when both lived.
- **An area attack**, a skill of `skill_categories` 9 or 10 (範必, 範魔) used in the stage itself (mode 4). FIELD runs
  COMMITBTL once for each target, setting `battle_target_slot` from `G[0x5bccb]` (`G[0x5bcfd]` targets). In mode 4,
  COMMITBTL does not call ADDEXP. FIELD adds up `(battle_exp_award − 1) / 2 + 1`, half of each target's rounded up,
  for every target that gave any. When the user is on side 1, the user gets the sum (`FIELD@0x8259`..`0x8307`). An
  enemy's area attack gives its targets nothing.
- **Another skill used in the stage**: its `skill_exp_rewards` `G[0x6d6f42]`, when that is above 0 and the user is on
  side 1 (`FIELD@0x71a5`..`0x71ee` for one target, `@0x8336`..`0x837f` for an area). Fifteen skills have it, 5 each:
  401..404 and 411..413 (支援), 451..454 (回復), 731 and 732 (範回), and 802 and 803 (範支, the transformations).

ADDEXP (`ADDEXP@0x0`..`0x564`) then works on the slot `current_battle_slot`:

1. It takes the slot's unit (`slot_unit_ids`) and that unit's `unit_character_ids`, or the unit itself. For a unit of
   `unit_dependent_kinds` 2 with a `unit_dependent_owners`, it takes the owner (`@0x0`..`0x67`).
2. It goes on only when that character's `character_levels` is below its `unit_level_caps` (99 for every unit) and the
   amount is above 0 (`@0x6c`..`0x8f`).
3. For a slot with skill 50, 努力家 ("獲得経験値1.5倍"), it makes the amount × 150 / 100 (`slot_skill_flags`
   `G[0x62d72]`, `@0xc9`..`0xe2`). The base mod's event `amayui.experience.award` comes next, at `@0xe9`.
4. It counts `character_exp` up one point each 33 ms (`@0x172`..`0x1f6` and `label_488`). At 100, the character gains
   a level, its experience goes back to 0, and the level's stat growth follows (`@0x20e`..`0x3a3`, then SHOWGROW).
   The count stops when the amount runs out, or at the cap, where the rest is lost. Its window draws the gauge and
   `character_exp` as it counts (`@0x3f2`..`0x487`), so a number caught on screen is a point of the count, not the
   amount.
5. It sets the amount to 0 (`@0x4b5`). When a level was gained, each kind-2 dependant of the character takes its new
   level; CALCCC runs for them and for the character (SHOWCC when the character's class changed), and then COMMITGROW
   (`@0x4ba`..`0x561`).

### What is saved

None of these tables: every array lies above the saved prefix, and INIT2 rebuilds them at every boot and every load. A
change to a record reaches old saves. What a save keeps of them is what the scripts copy below the prefix:

- The items held: `item_stock` `G[0x8cebb + item]`, `G[0x8edfb + item]` and `G[0x90d3b + item]` (GAMESTART reloads
  these three from the shared profile for a new game from a cleared one, `GAMESTART@0xcdf`..`0xd1a`), and the money
  `G[0x8ca65]`. `item_known_flags` `G[0x8de5b + item]` is kept in the shared profile too (ADDITEM), and INFOIT loads the
  book's `G[0xe7852 + item]` from it (`INFOIT@0x8d8`).
- The skills: a unit's `G[0x73bf4 + 1000 × unit + skill]` (ADDSKILL); `skill_known_flags` `G[0xa6fc2 + skill]` is kept
  in the shared profile, and INFOSK loads `G[0xe87f2 + skill]` from it.
- A unit's condition levels `G[0x6f1ee + 30 × unit + condition]`, its equipment link `G[0x71d18 + unit]` and the cells
  CALCREVISE fills from an item, a condition or a link (its stats `G[0x624da + 13 × unit + stat]`, affinities
  `G[0x621ba + 8 × unit + element]`, `G[0x62a84 + unit]` and the given skill `G[0x62ab6 + 14 × unit + 9]`). These are
  derived again from the tables each time CALCREVISE runs.
- The formation counts `G[0x93488 + formation]` and their sum `G[0x93486]` (COUNTLINK), and each unit's routines
  `G[0x70382 + 3 × unit + phase]`.

What these copies mean beyond the tables, and who else writes them, is under "People: units, speakers, voices, class
changes and degrees" and "The castle, alchemy and the shops".

## The castle, alchemy and the shops

The castle is REIGN (system mode 3): a 34 × 34 board of cells cut into regions that open as the story goes, where the
player places the facilities they own. A facility's kind takes the player to the workshop (STUDIO, mode 7, whose
ALCHEMY makes items and facilities from recipes), to the stage select, to a shop or to the training ground (REACH).
Eight boot tables describe this. INIT2 calls them in this order: CTINIT `INIT2@0x12f`, PLINIT `@0x132`, WDINIT
`@0x138`, DPINIT `@0x13e`, ALINIT `@0x141`, IMINIT `@0x144`, RCINIT `@0x147` and SHINIT2 `@0x14a` (AMINIT2 `@0x135`
and LKINIT `@0x13b` sit between them and are not described here). The five autoruns then call their fragments
(`$1$AUTORUN@0x3`.. and alike). WDINIT is the world map's ornaments, which belong to ALLMAP rather than to the castle;
it is here because nothing else holds it. Two tables run on demand from hook chains: SHINIT (`shinit_chain_script_ids`
`G[0x708a76]`), which SHOP walks, and DRINIT (`drinit_chain_script_ids` `G[0x708a96]`), which SETDRILL walks. Three
more chains carry no table: SUNSET, CLOSE and START.

Of the 50 fragments of these ten tables, these write nothing: every SHINIT, SHINIT2 and RCINIT fragment, `$1$`, `$2$`,
`$4$` and `$5$DPINIT`, `$1$WDINIT`, `$4$IMINIT`, `$4$PLINIT`, `$2$CTINIT`, `$4$CTINIT` and `$1$`, `$2$`, `$4$` and
`$5$DRINIT`. No fragment rewrites a record of the base or of another fragment: each adds new ids, except the CTINIT
fragments, which also rewrite cells of the base's grids (CTINIT below).

Every array of these tables lies above the saved prefix (integers from `G[0xf7ff0]`, strings from `GS[0xd5d]`), so a
save keeps none of them, and INIT2 rebuilds them at every boot and every load: a change to them reaches old saves.
What a save keeps is what the screens write below the prefix; it is listed at the end ("What is saved"). Several of
those cells are also kept in the shared profile, which a new game loads back (GAMESTART@0xa63..0xb3f).

Items are ITINIT's ("Items, skills and the battle"): their names are `GS[0x18e40 + item]`, the stock is
`G[0x8cebb + item]` and their arrays sit on a 4000-id grid, which IMINIT's arrays share. The goddess rank `G[0xa40e1]`
and 女神力 `G[0xa40e0]` gate recipes, shop offers, facility copies and castle regions; ADDDP adds `G[0xf8c43]` to
女神力, floored at 0, and CALCDR sets the rank from DGINIT's thresholds ("People: units, speakers, voices, class
changes and degrees"). The stage groups that a facility opens belong to "Stages and their maps"; digging, which sets
two of the item source bits below, to "The field: digging, cards, missions and the world map". A story flag n is
`G[0x13d7 + n - 1]`.

### How a facility is used

REIGN dispatches on the clicked facility f's kind `G[0x7042e1 + f]` (`REIGN@0x102e`..`0x10d8`):

- kind 1: system mode 7, STUDIO, which runs ALCHEMY (`REIGN@0x1056`, `STUDIO@0xd4`);
- kind 2: CHECKSTAGE, then SELSTAGE with the stage group `G[0xb228]` = `G[0x70440d + f]` (`REIGN@0x107b`..`0x108a`);
- any other: when the kind's script `facility_kind_scripts` `G[0x702ae7 + kind]` is set, REIGN keeps f in
  `G[0xdeb8f]`, sets the shop `shop_in_play` `G[0x6c60e9]` = `G[0x70440d + f]` and system mode 8, where DEAL runs that
  script, or SHOP when there is none (`DEAL@0xa2`..`0xcb`). INIT2 sets kind 3 to SHOP (`INIT2@0x203`) and kind 6 to
  REACH (`@0x208`), and `$3$AUTORUN@0xd4` kind 7 to `$3$AGENCY`. Kinds 4 and 5 have no script, so their facilities do
  nothing when clicked.

DPINIT names the kinds (DPINIT below). SELSTAGE also sets `shop_in_play`, from `G[0x14ca8f + G[0xb1bc]]`
(`SELSTAGE@0x13d6`).

### CTINIT (the castle's board and its regions)

Leader `G[0x703e10]`, the region's picture, capacity 30. CTINIT writes two things: the board, four 34 × 34 grids keyed
by cell (row y, column x, `34 × y + x`), which it copies a row at a time (`copy-inline-int-array`, CTINIT@0x37f..), and
26 regions, ids 1..27 (base 1..16, 18, 24..26; `$1$` 23; `$3$` 19..22; `$5$` 27). A region record writes either its
item or its facility first, so no array leads every record: the leader is the picture, and the four writes before a
layer's first record (base, `$1$`, `$3$`, `$5$`) are those. The tool lists the grids' cells as pieces off the region
grid (`G[0x702af3]` † to `G[0x7039fd]` †, strides 5 to 30) and 2238 cells outside every array: they are not region
arrays. The grids:

| grid | values | holds |
|---|---|---|
| `G[0x702b4b]` | 0..3 | The cell's kind: 0 no cell; any other a castle cell, which REIGN numbers as a slot (`REIGN@0x1c5d`..`0x1cfd`, "BlockTotal="); 2 a cell a facility may stand on once its region is open (`REIGN@0x1e63`..`0x1eb3`); 3 a cell where a unit stands (`REIGN@0x20c2`..`0x20cd`); REIGN tests no other value, so 1 takes nothing. |
| `G[0x702fcf]` | 0..27 | The region the cell belongs to (`REIGN@0x371`, `@0x1e7c`, `@0x20e2`). |
| `G[0x703453]` | 0..16 | A fixed facility standing on the cell (1..4, 7, 9..13, 15, 16, the 固定配置 ones): SETGARDEN puts it into the layout's slot of that cell (`SETGARDEN@0x3a`..`0xb6`). |
| `G[0x7038d7]` | 0..50 | A unit's spot: on a kind 3 cell of an open region, REIGN keeps the cell's slot in `G[0x93529 + value]` (`REIGN@0x20b0`..`0x2117`). SETREIGNTEX draws the units listed in `G[0x934c5]` with their picture `G[0x523b24 + 17 × unit + 7]` (`SETREIGNTEX@0xda`..`0x153`); that the value is a unit id is inferred from these two reads. |

The region arrays lie 30 apart from `G[0x703d5c]`, right after the last grid:

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x703d5c]` | 1 |  | 26 | 40..300, 26 distinct | The drawing order: REIGN sorts the 30 ids by it (`REIGN@0x286`). |
| `G[0x703d7a]` | 1 |  | 0 |  | The least goddess rank to open the region (`REIGN@0x1da4`..`0x1db9`). Never written, so 0. |
| `G[0x703d98]` | 1 |  | 12 | 45..58, 9 distinct | An item the player must hold to open it: `G[0x8cebb + item]` > 0 (`REIGN@0x1dba`..`0x1de4`). |
| `G[0x703db6]` | 1 |  | 14 | 1..16, 11 distinct | A facility the player must own: `G[0xa3140 + f]` > 0 (`REIGN@0x1de5`..`0x1e0f`). |
| `G[0x703dd4]` | 1 |  | 26 | 49..1100, 26 distinct | The region's x on the castle picture (`REIGN@0x26f1`). |
| `G[0x703df2]` | 1 |  | 26 | 36..1109, 26 distinct | Its y: when a region opens, REIGN lowers the view's top `G[0xa2053]` to y − 100 if it is above (`REIGN@0x1d73`..`0x1d96`), and draws at it (`@0x26ff`). |
| `G[0x703e10]` | 1 |  | 26 | 16409..83886972, 26 distinct | The picture: SETREIGNTEX loads it as texture 0x52 + region for each open region (`SETREIGNTEX@0x47`..`0x86`); a region without one never opens (`REIGN@0x1d33`). |

How the regions open (`REIGN@0x1d05`..`0x1e17`): region 1 is open from the start; every other region with a picture
opens when all its tests hold, and REIGN then marks it new for the opening effect (`@0x286`..`0x319`). The open state
is `G[0x934a6 + region]`, saved.

The fragments add regions and rewrite base cells of the grids, (x, y) below. `$1$CTINIT` adds region 23, which needs
facility 15 (私たちの土地): it turns five kind 1 cells from (9, 17) to (10, 19) into kind 2 cells of region 23, (10,
17) and (8, 19) into kind 3, and stands facility 15 at (9, 17). `$3$CTINIT` adds regions 19..22: it turns 21 kind 1
cells into kind 2 cells of the new regions, (27, 19) and (16, 26) into kind 3 with unit spot 25 at (16, 26), and stands
facility 16 (ホカモンセンター) at (14, 3). `$5$CTINIT` adds region 27 and turns (24, 27) into kind 3 with unit spot
26.

### PLINIT (facilities)

Leader `GS[0x1f5ba]`, the name, capacity 300 (`G[0x703f5d]` − `G[0x703e31]`). 113 facilities, ids 1..143: base 83
(1..13, 31..36, 50..96, 100..103, 105, 107..110, 114, 117..123), `$1$` 11 (14, 15, 99, 104, 106, 111..113, 115, 116,
124), `$2$` 126, `$3$` 11 (16, 127..136) and `$5$` 7 (137..143); `$4$PLINIT` is empty. A facility is gained through
ADDPLANT (`G[0x703e2e]` the facility, `G[0x703e30]` the count), which scenes call (`$1$SC1820@0x869f` …) and ALCHEMY
for a facility recipe; DPINIT continues PLINIT's arrays (DPINIT below). The arrays lie back to back from `G[0x703e31]`
to `G[0x707d78]`; `G[0x703e2e]` and `G[0x703e30]` before them are ADDPLANT's arguments.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x703e31]` | 1 |  | 113 | 10..2270, 113 distinct | The order: ALCHEMY sorts its list by it, or'ed with 0x100000 (`ALCHEMY@0x191c`); INFOPL (`@0x7c7`), SELPLANT and SELFORT too. |
| `G[0x703f5d]` | 1 |  | 113 | 1 | 1 when the facility has a book entry: INFO loads its seen flag `G[0xa3910 + f]` from the shared profile (`INFO@0x931`..`0x946`) and INFOPL lists only these (`@0x7f9`). |
| `G[0x704089]` | 1 |  | 59 | 1×13, 2×21, 3×18, 4×7 | A grade of 1 to 4: INFOPL draws four marks, filled up to it (`INFOPL@0x1062`..`0x108c`), and DRAWPLANTTIP reads it (`@0x203`). What it grades is not established. |
| `G[0x7041b5]` | 1 |  | 7 | 1 | Ground, drawn under the buildings: 花畑 96 and the fields 107..110, 120 and 121. DRAWPLANT gives them object 0x5dc + slot instead of the one ordered by depth (`DRAWPLANT@0xfd`..`0x152`); REIGN tests it with bit 0 of `G[0x9346c]` (`@0x1384`, `@0x19a5`). |
| `G[0x7042e1]` | 1 |  | 113 | 1×1, 2×1, 3×1, 4×108, 6×1, 7×1 | The kind ("How a facility is used"): 1 アヴァロの工房, 2 城砦内部入口, 3 ディートヘルムの店, 6 訓練場, 7 ホカモンセンター (`$3$`), 4 every other. ADDPLANT ignores a facility without one (`ADDPLANT@0x1`..`0xf`); GAMESTART loads back the counts of those with one (`GAMESTART@0xade`..`0xb04`). |
| `G[0x70440d]` | 1 |  | 2 | 2 (id 3), 1 (id 11) | The kind's argument: the stage group of 城砦内部入口 and the shop of ディートヘルムの店 (`REIGN@0x107e`, `@0x10b4`). |
| `G[0x704539]` | 1 |  | 113 | 1×103, 2×10 | The footprint's width in cells: INFOPL shows width × depth (`INFOPL@0xcee`..`0xd12`); SETGARDEN fills the cells it covers (`SETGARDEN@0x1a1`..`0x216`); DRAWPLANT places the picture by it. |
| `G[0x704665]` | 1 |  | 113 | 1×103, 2×10 | The footprint's depth. |
| `G[0x704791]` | 1 |  | 12 | 1 | 固定配置, fixed: CTINIT's grid places it and it is never moved (`SETGARDEN@0x5c`..`0x86`); one copy at most (`ADDPLANT@0x4f`..`0x5d`, `ALCHEMY@0xc17`). Ids 1..4, 7, 9..13, 15, 16. |
| `G[0x7049e9]` | 1 |  | 60 | 2×9, 4×12, 8×16, 16×7, 32×7, 64×9 | The 結陣 the facility belongs to, bit k for LKINIT's link k: 2 双, 4 列, 8 箱, 16 突, 32 鈎, 64 雷, as the 【施設】 line says. COUNTLINK copies it into the cells the facility stands on and matches LKINIT's 3 × 3 patterns over them (`COUNTLINK@0x22c`..`0x29c`, `@0x2a4`..`0x51d`). |
| `G[0x704b15]` | 1 |  | 113 | 19867..83886802, 113 distinct | The picture: SETREIGNTEX loads it as texture 300 + f for each placed facility (`SETREIGNTEX@0x90`..`0xd0`); ALCHEMY, INFOPL, SHOWPOP and DEBUGREIGN draw it. |
| `G[0x704d6d]` | 1 |  | 113 | 16×1, 128×103, 208×7, 256×2 | The drawn width (`DRAWPLANT@0x24b`..`0x28a`, SHOWPOP@0x354). |
| `G[0x704e99]` | 1 |  | 113 | 16..272, 8 distinct | The drawn height. |
| `G[0x704fc5]` | 1 |  | 113 | 1..12, 7 distinct | The picture's frame columns (the last argument of `animate-gfx-srcrect-loop`, `DRAWPLANT@0x242`; ALCHEMY divides the width by it, `@0x3dac`). |
| `G[0x7050f1]` | 1 |  | 113 | 1×107, 2×1, 3×2, 5×1, 6×2 | The frame rows: ALCHEMY and INFOPL divide the height by it (`ALCHEMY@0x3dcd`, `INFOPL@0xfe9`). |
| `G[0x70521d]` | 1 |  | 113 | 1..20, 8 distinct | The frame count; DRAWPLANT animates the facility only when it is set (`DRAWPLANT@0x1e6`..`0x242`). |
| `G[0x705349]` | 1 |  | 113 | 80..2000, 15 distinct | The loop's length: DRAWPLANT gives each frame this ÷ the frame count. |
| `G[0x7056cd]` | 1 |  | 23 | 50..3000, 9 distinct | Income, ten times the gifl a placed copy brings a day (宿屋 1000, 【配置】収入100ギフル): COUNTLINK sums value × placed copies into `G[0x93476]` (`COUNTLINK@0x97`..`0xa5`), and ADDPROG adds `G[0x93476]` ÷ 10 a day to the money. |
| `G[0x7057f9]` | 1 |  | 27 | 10×12, 20×13, 40×1, 100×1 | 指揮力, ten times (+1 is 10): summed into `G[0x93475]` (`COUNTLINK@0xc1`..`0xcf`). |
| `G[0x705925]` | 2 | 0..1 | 9 | 10 | 採取LV and 発掘LV, ten times: summed into `G[0x93477 + k]` (`COUNTLINK@0x154`..`0x198`). |
| `G[0x705b7d]` | 1 |  | 3 | 200×2, 400×1 | 捕獲上限, ten times (檻 +20, 訓練用詰所 +40, and 訓練場): summed into `G[0xdeb90]` (`COUNTLINK@0xd6`..`0xe4`). |
| `G[0x705dd5]` | 1 |  | 10 | 10..50 | 防衛LV, ten times: into `G[0xdeb92]` (`COUNTLINK@0x100`). |
| `G[0x705f01]` | 1 |  | 2 | 10 | スキル発動率 in tenths of a percent: into `G[0xdeb93]` (`COUNTLINK@0x115`), which CALCREVISE adds ÷ 10 to a unit's `G[0x71ce6 + unit]` (`CALCREVISE@0x1c0`..`0x1d5`). |
| `G[0x70602d]` | 1 |  | 4 | 20..50 | スキルの物攻, ten times: into `G[0xf7fed]` (`COUNTLINK@0x12a`). |
| `G[0x706159]` | 1 |  | 4 | 20..50 | スキルの魔攻, ten times: into `G[0xf7fee]` (`COUNTLINK@0x13f`). |
| `G[0x706285]` | 8 | 1..7 | 29 | 1×12, 2×8, 3×24, 5×1, 10×2 | Resistances in tenths, by element 1..7 (物理, 地脈, 冷却, 火炎, 電撃, 神聖, 暗黒, as the 【配置】 lines name them): into `G[0x9346d + k]` (`COUNTLINK@0x1e2`..`0x226`; INFOPL shows them, `@0xd78`..`0xe85`). |
| `G[0x706be5]` | 3 | 0..2 | 13 | 3×2, 5×8, 10×5 | HP, SP and FS recovery in percent: into `G[0xeafe2 + k]` (`COUNTLINK@0x19b`..`0x1df`). |
| `G[0x706f69]` | 1 |  | 113 | 0×95, 2×5, 3×11, 5×1, 10×1 | The production period in days (養蚕水車 5, 【特殊】5日で『茶の魔術糸』を収穫). |
| `G[0x707095]` | 1 |  | 113 | 0..605, 19 distinct | The item produced (ADDPROG, below). |
| `G[0x7072ed]` | 9 | 0..5 | 113 | 1..16, 13 distinct | The goddess rank each copy needs, copy k in column k, 0 for no more: ADDPLANT keeps the owned count within the number of leading columns at or below the rank (`ADDPLANT@0x65`..`0xdd`), ALCHEMY does the same for a facility it makes (`@0xc2d`..`0xc89`), INFOPL shows the nine (`@0xea1`..`0xeec`). A fixed facility is capped at one instead. |
| `GS[0x1f5ba]` | 1 |  | 113 | アヴァロの工房 / アヴァロの自室 / 城砦内部入口 | The name (`DRAWPLANTTIP@0x8f`, INFOPL, SELPLANT, ALCHEMY, SHOWPOP@0xb2). |
| `GS[0x1f6e6]` | 2 | 0..1 | 113 | 【配置】不可（固定配置） / 【特殊】製作、分解、強化が可能 | Two lines, what placing it gives and what it does (`DRAWPLANTTIP@0x18a`, `@0x19e`; INFOPL@0xc96). |
| `GS[0x1f93e]` | 2 | 0..1 | 113 | 【施設：アヴァロの工房】　固定配置 | The heading line and its placement note (固定配置, 結陣なし or 『…結陣』対応; ALCHEMY@0x3e44, SELPLANT@0x18af, INFOPL@0xc6e). |

Three arrays are read and never written: the upkeep `G[0x7055a1]` (COUNTLINK subtracts value × copies from the income,
`@0xac`; INFOPL shows income − upkeep, `@0xd26`), `G[0x705ca9]` (summed into `G[0xdeb91]`, `COUNTLINK@0xeb`), and
`G[0x7071c1]`, a story flag that SETGARDEN and GAMESTART would set to whether the facility is placed
(`SETGARDEN@0x2b6`..`0x2e7`, `GAMESTART@0xb07`..). The appends' facilities use the same arrays.

How the castle works:

- **The board.** On entering, REIGN numbers every castle cell as a slot: the slot's cell is (x + 2, y + 2) on a 38 × 38
  board, kept in `G[0x70154b + slot]` and `G[0x7017a3 + slot]`, with the count in `G[0x70154a]` and each cell's slot in
  `G[0x7019fb + 38 × y + x]` (`REIGN@0x1c5d`..`0x1cfd`). It then sets bit 0 of `G[0x702543 + cell]` on the kind 2
  cells of open regions (`@0x1e1d`..`0x1eb8`) and bit 1 on the cells of the units' spots (`@0x1ebe`..`0x1f35`).
- **The layout.** The facilities' places are a layout, `G[0x935f2 + 600 × layout + slot]` = the facility, with the
  layout in play in `G[0x9358d]` and its bits in `G[0x9358e + layout]`. SETGARDEN puts CTINIT's fixed facilities into
  it (all of them while bit 0 is clear, then only the fixed ones; `SETGARDEN@0x0`..`0xc8`), then rebuilds the placed
  counts `G[0xa3528 + f]` and the cell grids `G[0xa2054 + 38 × y + x]` (the facility) and `G[0xa2b9c + …]` (its slot)
  over each facility's footprint (`@0xcd`..`0x248`). A non-fixed facility in the layout sets bit 1. Owning is
  `G[0xa3140 + f]`, which ADDPLANT raises; placing is SELPLANT's.
- **The bonuses.** COUNTLINK, which REIGN runs on entering (`REIGN@0x26f`), clears and sums every placed facility's
  bonuses (the table's ten-times columns) into the cells named above, then the 結陣: for each LKINIT link 1..29, every
  3 × 3 window whose cells' bits match one of the link's four patterns `G[0x707f82 + 4 × link + k]` marks its cells in
  `G[0x701f9f]` and counts one in `G[0x93488 + link]`; each count adds the link's thirteen stat bonuses
  `G[0x707dde + 13 × link + k]` into `G[0x93479 + k]` and `G[0x707f64 + link]` into `G[0x93486]` (`COUNTLINK@0x2a4`..
  `0x51d`). CALCREVISE adds `G[0x93486]` ÷ 10 to a unit's `G[0x62a84 + unit]` (`CALCREVISE@0x1a4`..`0x1b9`). It does
  nothing while the money `G[0x8ca65]` is below 0 (`COUNTLINK@0x52`).
- **Production.** ADDPROG, which FIELD and SELSTAGE run when days pass (`FIELD@0x10eda`, `SELSTAGE@0x1254`), takes the
  days n in `G[0xf8c43]`: for each facility 1..299 with a placed copy and a period, it adds n to the progress
  `G[0xf7943 + f]`, gives (progress ÷ period) × placed copies of the product through ADDITEM and keeps the remainder
  (`ADDPROG@0x65`..`0x116`); then it adds `G[0x93476]` ÷ 10 × n to the money, kept within ±9999999 (`@0x153`..`0x189`),
  and walks the SUNSET chain (`@0x119`..`0x151`).

### DPINIT (the facility kinds' names)

Leader `GS[0x1fb96]`, capacity 100, keyed by the kind of `G[0x7042e1]`. Its arrays continue PLINIT's (each starts
where a PLINIT array ends). Base 1..6, `$3$DPINIT` 7.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x707d79]` | 1 |  | 6 | 91, 92, 93 (ids 3 and 6), 94, 95 | Not read by any script by this base. |
| `GS[0x1fb96]` | 1 |  | 7 | 工房 / 迷宮 / 商店 / 建物 / 飾り / 訓練; `$3$` 斡旋 | The kind's name: 1 工房, 2 迷宮, 3 商店, 4 建物, 5 飾り, 6 訓練, 7 斡旋. |
| `GS[0x1fbfa]` | 1 |  | 6 | アヴァロの工房へ入る / ステージ選択へ / お店に入る / 配置効果あり / 配置のみ / 訓練所に入る | What clicking it does. |

No script reads these arrays by their bases; the reader, if any, was not found. No facility is of kind 5 (飾り).

### WDINIT (the world map's ornaments)

Leader `G[0x14cc1f]`, the picture, capacity 100 (SETORN sorts 100 ids, `SETORN@0xa`). 41 ornaments, ids 1..61: base
37 (1..8, 10..13, 21..34, 51..61), `$2$` 14, `$3$` 16, `$4$` 18 and `$5$` 19; `$1$WDINIT` is empty. SETORN, which
ALLMAP, SHOWALLMAP and MOVERUIN run (`ALLMAP@0xdca`, `SHOWALLMAP@0x160`, `MOVERUIN@0x104`), lists the ornaments shown
in `G[0x14c89a]` (count `G[0x14c8fe]`) and loads each picture as texture 400 + list index; DRAWORN, which SYSTEM4
preloads into script slot 0x1c (`SYSTEM4@0x22c`), draws and animates them.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x14cc1f]` | 1 |  | 41 | 20361..83886926, 18 distinct | The picture (`SETORN@0x3c`..`0x69`); an id without one is skipped. |
| `G[0x14cc83]` | 1 |  | 41 | 12..1152, 14 distinct | The width drawn (`DRAWORN@0x7e`..`0x9a`). |
| `G[0x14cce7]` | 1 |  | 41 | 48..640, 14 distinct | The height drawn. |
| `G[0x14cd4b]` | 1 |  | 41 | 1×5, 4×16, 5×5, 8×1, 20×14 | The frame columns (the last argument of both animations, `DRAWORN@0x1d5`, `@0x24e`). |
| `G[0x14cdaf]` | 1 |  | 41 | 1×24, 4×1, 5×12, 8×4 | Not read by any script; perhaps the frame rows. |
| `G[0x14ce13]` | 1 |  | 41 | 1×5, 4×5, 20×26, 40×5 | The frame count; 0 is a still picture (`DRAWORN@0xf7`). |
| `G[0x14ce77]` | 1 |  | 41 | 100×5, 800×5, 1600×25, 2000×6 | The animation's length; a frame lasts this ÷ the frame count. |
| `G[0x14cedb]` | 1 |  | 41 | 25..100, 6 distinct | The scale in percent, applied when set (`DRAWORN@0xbb`..`0xee`). |
| `G[0x14cf3f]` | 1 |  | 41 | 3..50, 13 distinct | The order SETORN lists them in (`SETORN@0xa`). |
| `G[0x14cfa3]` | 1 |  | 33 | 1 | Which layer: object 100 + index when set, else 1900 + index (`DRAWORN@0x3e`..`0x56`). |
| `G[0x14d007]` | 1 |  | 27 | 1 | The draw mode given to `gfx-draw-color` (`DRAWORN@0xab`). |
| `G[0x14d06b]` | 1 |  | 41 | -2000..1480, 33 distinct | The x. |
| `G[0x14d0cf]` | 1 |  | 40 | -1..2160, 36 distinct | The y. |
| `G[0x14d133]` | 1 |  | 8 | -200..3280 | The x it moves to (`set-anim-transform-abs`, `DRAWORN@0x1de`..`0x20f`). |
| `G[0x14d197]` | 1 |  | 6 | -200..1760 | The y it moves to. |
| `G[0x14d1fb]` | 1 |  | 8 | 20000..180000, 7 distinct | The move's length; 0 for an ornament that does not move. With the option bit 8 of `G[0xa9d6]` set, an ornament that moves is hidden (`DRAWORN@0x105`..`0x121`). |
| `G[0x14d25f]` | 2 | 0..1 | 8 | 2000..9000, 7 distinct | The pause before each run, a random time from column 0 to column 1 (`DRAWORN@0x135`..`0x19d`); `G[0x14c8ff + index]` counts it down by 16 a frame (`@0x2ce`..`0x2ee`). |
| `G[0x14d327]` | 5 | 0 | 2 | 103 | Story flags that must all be set for the ornament to show (`SETORN@0xa9`..`0xe2`). |
| `G[0x14d51b]` | 5 | 0 | 3 | 103×1, 281×2 | Story flags any of which hides it (`SETORN@0x103`..`0x13c`). |

### ALINIT (recipes)

Leader `G[0x6ba756]`, the kind, capacity 1000. 458 recipes, ids 1..986. Kind 1 makes an item, kind 2 a facility:
base 346 (ids 1..913; 269 items, 77 facilities), `$1$` 17 (164..734; 8 and 9), `$2$` 4 (185, 695, 838, 914; 3 and 1),
`$3$` 75 (41..975; 66 and 9), `$4$` 4 (47..50; items) and `$5$` 12 (201..986; 6 and 6). Every array sits on the 1000
grid from `G[0x6ba756]`, 39 arrays in all, up to `G[0x6c3fae]`; seven of the fourteen read are never written. The †
row is not a recipe array: each fragment ends with a run of `bit-set` of bit 3 into the item source bits
`G[0x50effa + item]` for each item a recipe makes (ALINIT@0x48b7..; 356 writes, one for each item recipe), which the
tool reads at another base and stride.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x50e858]` † | 5 | 0..4 | 116 | 8×356 | Not ALINIT's: bit 3 of the item source bits (above). |
| `G[0x6ba756]` | 1 |  | 458 | 1×356, 2×102 | The kind: 1 item, 2 facility. |
| `G[0x6bab3e]` | 1 |  | 458 | 1..2926, 438 distinct | What it makes: an item, named `GS[0x18e40 + id]`, or a facility, named `GS[0x1f5ba + id]` (`ALCHEMY@0x101d`..`0x1056`, `SHOWPOP@0xb2`..`0xeb`). CHECKRECIPE skips a recipe without one. |
| `G[0x6baf26]` | 1 |  | 458 | 10..57830 | Not read by any script. |
| `G[0x6bb30e]` | 1 |  | 17 | 1 | Listed first: ALCHEMY adds 0x200000 to the sort key while it is 0 (`ALCHEMY@0x1947`..`0x196a`), and draws it with a mark (`@0x2fac`..`0x2fcf`). The sort key is the facility's order `G[0x703e31]` or'ed with 0x100000, or the item's `G[0x558745]`. |
| `G[0x6bb6f6]` | 1 |  | 65 | 1 | Not carried over: GAMESTART loads the unlocked flag and the made count back from the shared profile only for recipes where it is 0 (`GAMESTART@0xa80`..`0xabb`); while the made count is 0, ALCHEMY counts the player's holding instead, `G[0xa3140 + f]` or `G[0x8cebb + item]` (`ALCHEMY@0x1a3a`..`0x1aab`). |
| `G[0x6bbade]` | 1 |  | 458 | 10×68, 20×242, 30×99, 50×49 | The 女神力 the first make gives, through `G[0xf8c43]` and ADDDP (`ALCHEMY@0xbb8`..`0xbdb`, `@0xf14`..`0xf20`); shown until made (`@0x2ef0`..`0x2f45`). |
| `G[0x6bca7e]` | 1 |  | 20 | 4×5, 8×5, 12×10 | The least goddess rank (`CHECKRECIPE@0xd9`..`0xe7`). |
| `G[0x6bce66]` | 3 | 0 | 65 | 401..2836 | Items the player must hold, `G[0x8cebb + item]` > 0 (`CHECKRECIPE@0x10c`..`0x13c`). |
| `G[0x6be5d6]` | 5 | 0..3 | 458 | 13..9058 | Story flags that must all be set (`CHECKRECIPE@0x1bc`..`0x1f5`). |
| `G[0x6bf95e]` | 5 | 0..1 | 48 | 3001..9059 | Story flags any of which bars it (`CHECKRECIPE@0x216`..`0x24f`). |
| `G[0x6c0ce6]` | 4 | 0..2 | 458 | 28..2836 | The ingredients, items. |
| `G[0x6c1c86]` | 4 | 0..2 | 458 | 1..30 | How many of each. |

Read and never written: `G[0x6bbec6]` a counter's id, `G[0x6bc2ae]` its least value and `G[0x6bc696]` a chance
(`CHECKRECIPE@0x5c`..`0xd8`); `G[0x6bda1e]` [3] facilities the player must own, `G[0xa3140 + f]` > 0
(`CHECKRECIPE@0x164`..`0x194`); and the mutation, 「…の制作で突然変異発生！」 (`ALCHEMY@0x105b`): the chance
`G[0x6c2c26]`, the kind `G[0x6c300e]` (2 a facility, `@0xbea`), what it makes `G[0x6c33f6]`, two flags that must be
set `G[0x6c37de]` [2] (`@0x2304`..`0x233d`) and a flag that bars it `G[0x6c3fae]` (`@0x2341`..). As the game ships, no
recipe mutates.

How recipes work:

- **Unlocking.** CHECKRECIPE (run by ALCHEMY, `ALCHEMY@0x18d4`) copies the unlocked flags `G[0x91cdb]` to the snapshot
  `G[0x6b9f86]`, then tests each locked recipe with an output: the rank, the held items, the facilities and the flags
  above. A recipe that passes is unlocked (`G[0x91cdb + r]` = 1, `CHECKRECIPE@0x253`), its ingredients are marked
  seen in `G[0x8de5b + item]` when `G[0x708024]` and `G[0x708ad8]` are 0 (`@0x253`..`0x2c2`), and the notice
  `G[0x6b9f85]` is set (`@0x2c8`; ALCHEMY clears it, `@0x3f83`). At the end it copies the made counts `G[0x920c3]` to
  `G[0x6ba36e]`. Twenty-two scenes also mark ingredients seen (`SC0160@0xea79` …).
- **Making.** ALCHEMY takes the ingredients, raises the made count `G[0x920c3 + r]` (`ALCHEMY@0xda2`..`0xdb7`) and the
  total `G[0x924ab]` (`@0xdc5`), gives the item through ADDITEM or the facility through ADDPLANT, and gives the first
  make's 女神力. On leaving it copies the unlocked flags to `G[0xea7fa]` for the "new" marks (`@0x400c`) and counts
  the recipes unlocked and made into `G[0xf7fe9]` (`@0x4013`..`0x405f`).

### IMINIT (equipment growth)

No name array: IMINIT keys its arrays by item id on ITINIT's 4000 grid, and a record writes 1 into the growth levels
first. Leader `G[0x5ccaa5]`, stride 11, capacity 4000, with the other three written arrays declared. 315 items, ids
1001..2930: base 234 (1001..2827), `$1$` 16 (1031..2453), `$2$` 1 (2616), `$3$` 58 (1114..2930) and `$5$` 6
(1036..2464); `$4$IMINIT` is empty. A record writes `mov G[0x5ccaa5 + 11 × item + L] 1` for each level L, then the
level's thirteen values through `lookup-array-2d (local-ptr) (global-int 0x625885) item 0x82 (13 × L + k)`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x5ccaa5]` | 11 | 0..8 | 315 | 1 | 1 for each growth level the item has. ALCHEMY strengthens only an item with column 0 (`ALCHEMY@0x1fb3`) and only to a level whose column is set (`@0x223c`); DRAWTOOLTIP draws a mark for each set column (`DRAWTOOLTIP@0x9d4`..`0xa0e`). |
| `G[0x625885]` | 130 | 0..116 | 312 | 1×1107, 2×252, 3×20, 4×2, 5×297, 10×15 | Thirteen values per level, levels 1..10: CALCARM adds the columns of the levels reached to ITINIT's `G[0x5ac705 + 13 × item + k]` (`CALCARM@0xdc`..`0xf5`). |
| `G[0x6a47c5]` | 10 | 0..8 | 17 | 1×10, 3×1, 5×21 | One value per level for 17 base items (1005, 1009, 1010, 1203, …, 1604): CALCARM adds it to `G[0x5b9225 + item]`, giving `G[0x519af6]` (`CALCARM@0xff`..`0x111`); CALCREVISE@0x4c2 and DRAWTOOLTIP@0x319 read it. What the value is, is not established. |
| `G[0x6ae405]` | 10 | 0..8 | 97 | 16..727, 58 distinct | A skill the item has from level L on: when set it replaces the item's `G[0x5ab765 + item]` as `G[0x519af8]` (`CALCARM@0x116`..`0x133`), named `GS[0x1d4f4 + skill]` (DRAWTOOLTIP@0x3d8). ALCHEMY marks a skill so gained seen in `G[0xa6fc2]` (shared profile; `ALCHEMY@0x40aa`..`0x416b`). Base 61 items, `$1$` 6, `$2$` 1, `$3$` 26, `$5$` 3. |

Read and never written: `G[0x5d7685]` [80], eight values a level added to ITINIT's `G[0x5613e5 + 8 × item]`
(`CALCARM@0x8e`); `G[0x6b8045 + item]`, the item a strengthened item would turn into (`ALCHEMY@0xe64`..`0xeaa`, with
SHOWPOP 3 and ADDITEM), and `G[0x6b8fe5 + item]`, a flag set then (`@0xec2`..`0xeec`). The growth level reached is
`G[0x90d3b + item]`, saved: ALCHEMY adds the strengthen count to it (`ALCHEMY@0xe28`..`0xe3d`).

### SHINIT (shops, on demand) and SHINIT2 (the shop mark)

SHINIT sits in slot 0 of `shinit_chain_script_ids` and its five fragments, bare exits, in slots 1 to 5 (INIT2@0x1c7,
`$n$AUTORUN@0x98`); SHOP walks the chain each visit (`SHOP@0xbb0`..`0xbe8`). The selector is `shop_in_play`
`G[0x6c60e9]`. SHINIT clears its cells first (`SHINIT@0x0`..`0x14`); shop 1's branch runs `@0x19`..`0x59a`, shop 2's
`@0x59a`..`0xb18`.

| cells | shop 1 | shop 2 | holds |
|---|---|---|---|
| `G[0x6c61b4]` | 0x4e00 (BG006AA.AGF) | 0x24d (BG022AA.AGF) | The background (`SHOP@0x135d`, `@0x138d`). |
| `G[0x6c61b3]` | 0x24e (CS006BAA.AGF) | | The keeper's figure (`SHOP@0x1372`, `@0x140d`..`0x1430`). |
| `G[0x6c61b2]` | 1 | 2 | The keeper (`SHOP@0x121b`, through `G[0xf8c44]`, `G[0x52a49c]` and `G[0x14acdc]`). |
| `G[0x6c61b5]` [4] | 0x4e01..0x4e04 (DIE0460..0463.OGG) | | The keeper's voices (`SHOP@0x120d`, `@0x12ca`..`0x12d1`). |
| `G[0x6c60ea + slot]` [200] | 81 slots | the same 81 | The offer: an item, slots 1..81, items 204..2819, 81 distinct; the same list in both shops. |

Offers are gated as they are written: 48 tests of the goddess rank (≥ 5, 6, 9 or 12) and 78 of story flags (cells
`G[0x143c]`, `G[0x1459]`, `G[0x1477]`, `G[0x1495]`, `G[0x14ef]`, `G[0x1fe9]` and `G[0x3317]`). In buy mode SHOP marks
the offered items; in sell mode it copies the stock `G[0x8cebb]` instead; it sorts by `G[0x558745]` and prices by
ITINIT's `G[0x5befe5 + 3 × item + mode]` (`SHOP@0xbe9`..`0xc4e`). A purchase leaves no record of its own.

SHINIT2 (boot) is 81 `bit-set`s of bit 4 into the item source bits, one for each item SHINIT offers; its fragments
write nothing.

The item source bits `G[0x50effa + item]` [4000] are written by five tables: bits 0 and 1 by DIINIT, bit 2 by EBINIT
(4, 12, 20 and 28 are combinations), bit 3 by ALINIT, bit 4 by SHINIT2, each with its fragments. INFOIT draws one mark
for each set bit 0..4 (`INFOIT@0x153d`..`0x156e`) and, for bit 2, lists the units sorted by `G[0x5298e4]`
(`@0x1582`..`0x1590`). The array lies above the prefix: not saved.

### RCINIT (the training ground's pupils)

Leader `G[0x6c533d]`, the picture, capacity 100, keyed by character id. Six records: 50..53, 55 and 56 (pictures
CR050..CR056.AGF); its fragments write nothing.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x6c533d]` | 1 |  | 6 | 19950..19967, 6 distinct | The picture (`REACH@0x1920`). A unit whose character has one gets that character's drills: CALCREVISE tests it before loading them (`CALCREVISE@0x1dc`..`0x1ea`). |
| `G[0x6c53a1]` | 5 | 0..4 | 6 | 19951..19966, 12 distinct | Voices (RUR0072, FIA3194..3197, YOU0047, RAN0160, KAR0061, ROS0728..0731; `REACH@0x13f1`, `@0x14b2`, `@0x2027`, `@0x21a8`). |

### DRINIT (drills, on demand)

DRINIT sits in slot 0 of `drinit_chain_script_ids` (INIT2@0x1cc) and its fragments in slots 1 to 5. SETDRILL clears
the integer arrays (100 cells each; 800 for the resistances, 1300 for the stats) and walks the chain
(`SETDRILL@0x0`..`0x78`); REACH runs it for the character on the screen (`REACH@0x19ad`) and CALCREVISE for each unit's
(`CALCREVISE@0x1fd`). The selector is the character `character_in_play` `G[0xf8c44]` (SHOP also puts its keeper
there, `SHOP@0x121b`): one branch for each of 50, 51, 52, 53, 55 and 56 writes every cell it uses and leaves (`jmp` to
the exit). Capacity 100, keyed by drill id; the strings are not cleared. The tool cannot lay out an on-demand table;
this one is from the listing:

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x1d490]` | 1 |  | 1..54; `$3$` 55..80 | ★１以上の冷却属性　×５ / ★２以上の女性　×３ / ★２以上の鬼　×２ | The materials, in words (`REACH@0x24f9`; 「？」 while not open). |
| `G[0x6c5595]` | 1 |  | 1..80 | 5..800 | The order: REACH sorts the 100 ids by it (`REACH@0x19b6`). |
| `G[0x6c55f9]` | 1 |  | 49 + 26 | 1..80 | The drill that must be done first: the drill is open only once that drill's state has bits 0 and 1 (`REACH@0x1a8e`..`0x1ac8`). |
| `G[0x6c565d]` | 1 |  | 1..80 | 1..10 | How many units it takes, the ×n; a drill exists where it is set (`REACH@0x19e8`, `@0xcbe`..`0xcc5`). |
| `G[0x6c56c1]` | 1 |  | 36 + 17 | 2..13 | The material units' race, compared with the unit's `G[0x52a0b4 + unit]` (鬼 is 4; `CHECKFIT@0xcc`..`0xfd`). |
| `G[0x6c5725]` | 1 |  | 11 + 1 | 1 male, 2 female | Their sex, compared with `G[0x52a49c + unit]` (`CHECKFIT@0xfe`..`0x12f`). |
| `G[0x6c5789]` | 1 |  | 18 + 8 | 1..7 | Their element, compared with `G[0x52b054 + unit]` (冷却 is 3; `CHECKFIT@0x130`..`0x161`). |
| `G[0x6c57ed]` | 1 |  | 47 + 21 | 1..4 | Their least rank: the unit's `G[0x5461ec + unit]` must be at least this (`CHECKFIT@0xaf`..`0xcb`); the text's ★n以上 is the value + 1. |
| `G[0x6c5851]` | 8 | 1..7 | 7 | 1 | The resistances the drill adds, by element (`REACH@0x265b`, the element's name `GS[0x1f542 + k]` + 耐性＋). |
| `G[0x6c5b71]` | 13 | 0..12 | 36 + 18 | 1..40 | The stats it adds, REACH's thirteen (ＨＰ ＳＰ ＦＳ 命中 回避 物攻 物防 魔攻 魔防 敏捷 運 移動 ＣＰ; `REACH@0x2608`). |
| `G[0x6c6085]` | 1 |  | 14 + 9 | 17..732 | A skill it teaches, named `GS[0x1d4f4 + skill]` (`REACH@0x25c9`..`0x25ea`): REACH gives it through ADDSKILL with the character in `G[0x519afb]` (`REACH@0xdbf`..`0xe05`). |

The id counts are per character: the base writes 54 drills (324 records), `$3$DRINIT` 26 more (55..80) for 50..53 and
6 (55..60) for 55 and 56 (116 records); "+" separates the base's ids from `$3$`'s.

How drills work: CHECKFIT finds the units that fit the drill in `G[0x6c477f]` among those of the stock
`G[0x8caca + unit]` (units 1..999 with `G[0x523b24 + 17 × unit + 7]` set and `G[0x52a884 + unit]` ≤ 0), counting
them in `G[0x6c477e]` (`CHECKFIT@0x0`..`0xa2`). When the player has picked enough, DECIDEDRILL asks, the picked units
leave the stock (`REACH@0xd4a`..`0xd8f`), the drill's state `G[0xdc47f + 100 × character + drill]` gets bit 1
(`@0xd92`; bit 0 is set on every drill REACH lists, `@0x1b95`), and its skill is taught. CALCREVISE adds every done
drill's resistances and stats to the unit's `G[0x621ba + 8 × unit + k]` and `G[0x624da + 13 × unit + k]` each time it
works out a unit (`CALCREVISE@0x200`..`0x2cd`), so a drill's bonus is the table's, read again at every count: a change
to DRINIT reaches the drills already done.

### SUNSET, CLOSE and START (chains without a table)

- **SUNSET** (`sunset_chain_script_ids` `G[0x708956]`, INIT2@0x1db): ADDPROG walks its 32 slots after a day passes
  (`ADDPROG@0x119`..`0x151`). SUNSET itself is a comment, 「▼SUNSET通過」, and its five fragments are bare exits.
- **CLOSE** (`close_chain_script_ids` `G[0x708876]`, INIT2@0x1e0): ALLMAP walks it on entering the world map
  (`ALLMAP@0x28`..`0x53`, as row 0 of `lookup-array-2d (global-int 0x708876) 0x0 0x20`). CLOSE clears story flag 7007
  (`G[0x2f35]`, which SC5830 and SC6660 set and SCJUMP tests, `SCJUMP@0x156ef`); then, once flag 281 (`G[0x14ef]`) is
  1, it sets flags 8263 to 8266 (`G[0x341d]`..`G[0x3420]`) for each of `G[0xba5c]`, `G[0xbaa9]`, `G[0xbaaa]` and
  `G[0xbad4]` that is 0 (`CLOSE@0x4`..`0x5e`). The fragments are bare exits.
- **START** (`start_chain_script_ids` `G[0x708896]`, INIT2@0x1e5): REIGN walks it on entering the castle
  (`REIGN@0x4e`..`0x79`, as row 1 of the same `lookup-array-2d (global-int 0x708876) 0x1 0x20`, which is
  `G[0x708896]`). START and its fragments are bare exits.

### Against Kamidori and Himegari

The names are Kamidori's and the shapes are close ([Kamidori's data tables](kamidori-data-tables.md), "Alchemy, economy
and town"), but the sizes and the details differ:

- **ALINIT.** Kamidori's has 2000 slots, with mutation, learn steps and hint text, five required and five forbidden
  flags, and two flags required for a mutation and one blocking it; amayui's has 1000 slots, the same five and five
  and the same two and one for the mutation, but writes no mutation cell, and adds the facility recipes (kind 2), the
  goddess rank gate and the first make's 女神力. Himegari's has 1000 slots, a point cost and 2 + 2 flags.
- **IMINIT.** Kamidori's covers 65 items with the experience needed and stat increments; amayui's covers 315 equipment
  items with up to nine growth levels, thirteen values a level and a skill a level.
- **SHINIT.** Kamidori's is also a hook chain, with slots gated by flags and prices `item × 3 + {buy, sell, settle}`;
  amayui's has two shops, the same 81 items gated by rank and flags, and prices from ITINIT's three columns an item.
- **The castle.** Kamidori's town is rooms and their levels (BUINIT) and town sites (SIINIT); amayui's castle board,
  facilities, 結陣 and drills (CTINIT, PLINIT, DPINIT, COUNTLINK's links, RCINIT and DRINIT) have no counterpart there
  or in Himegari.

### What is saved

- **Not saved:** every array of CTINIT, PLINIT, DPINIT, WDINIT, ALINIT, IMINIT, RCINIT, SHINIT2, SHINIT and DRINIT, the
  item source bits, `shop_in_play` and `character_in_play`, the recipe snapshots and notice
  (`G[0x6b9f85]`..`G[0x6ba36e]`), REACH's and CHECKFIT's cells in work (`G[0x6c4396]`..`G[0x6c4f54]`), the board REIGN
  builds (`G[0x70154a]`..`G[0x702ae6]`), `facility_kind_scripts` `G[0x702ae7]` and the ornament list
  (`G[0x14c89a]`..): all above the prefix.
- **Saved, fed by these tables** (below the prefix):

| cells | holds | written by | read by |
|---|---|---|---|
| `G[0x91cdb + recipe]` | the recipe is unlocked | CHECKRECIPE@0x253 | ALCHEMY, CHECKRECIPE |
| `G[0x920c3 + recipe]` | how many times it was made | ALCHEMY@0xda2..0xdb7 | ALCHEMY, CHECKRECIPE |
| `G[0x924ab]` | recipes made in all | ALCHEMY@0xdc5 | |
| `G[0xea7fa + recipe]` | the unlocked flags when the workshop was last left | ALCHEMY@0x400c | ALCHEMY (the new marks) |
| `G[0xf7fe9]` | recipes unlocked and made | ALCHEMY@0x4013..0x405f | |
| `G[0x8de5b + item]` | the ingredient seen; also in the shared profile | CHECKRECIPE@0x253..0x2c2, 22 scenes | ALCHEMY |
| `G[0x90d3b + item]` | the item's growth level | ALCHEMY@0xe28..0xe3d | CALCARM, DRAWTOOLTIP |
| `G[0xa3140 + f]` | facilities owned | ADDPLANT, ALCHEMY | REIGN, SELPLANT, ALCHEMY, CHECKRECIPE |
| `G[0xa3528 + f]` | facilities placed | SETGARDEN (rebuilt on entering) | COUNTLINK, ADDPROG, SETREIGNTEX |
| `G[0xa3910 + f]` | the facility seen; also in the shared profile | ADDPLANT@0xfe, SETGARDEN@0x2a0 | INFO, INFOPL |
| `G[0xf7943 + f]` | days of production towards the next yield | ADDPROG@0x65..0x116 | ADDPROG |
| `G[0x934a6 + region]` | the region is open | REIGN@0x1d05..0x1e17 | REIGN, SETREIGNTEX |
| `G[0x935f2 + 600 × layout + slot]`, `G[0x9358d]`, `G[0x9358e + layout]` | the layouts, the one in play, its bits | SETGARDEN, SELPLANT | SETGARDEN |
| `G[0xa2054 + 38 × y + x]`, `G[0xa2b9c + …]` | the facility on each cell, its slot | SETGARDEN (rebuilt) | REIGN, COUNTLINK, DRAWPLANT |
| `G[0x9346d]`..`G[0x934a5]`, `G[0xdeb90]`..`G[0xdeb93]`, `G[0xeafe2]` [3], `G[0xf7fed]`, `G[0xf7fee]` | the castle's bonuses and the 結陣 counts | COUNTLINK (rebuilt on entering) | ADDPROG, CALCREVISE, INFOPL |
| `G[0xdc47f + 100 × character + drill]` | a drill's state: bit 0 open, bit 1 done | REACH@0xd92, @0x1b95 | REACH, CALCREVISE |
| `G[0x93529 + unit]`, `G[0x934c4]`, `G[0x934c5]` | the units standing in the castle and their slots | REIGN | REIGN, SETREIGNTEX |

- **Kept in the shared profile** across playthroughs: the ingredient, facility and skill seen flags, the unlocked
  flags and made counts of the recipes without `G[0x6bb6f6]`, and the owned and placed counts of the facilities of a
  kind above 0, all of which GAMESTART loads back (`GAMESTART@0xa63`..`0xb04`).

## Stages and their maps

A stage is one floor of a labyrinth: the castle sends a party to it from the stage select (SELSTAGE), and FIELD plays
it. Six tables describe it. Four are built at boot, in INIT2's order among the others ("Boot"): STINIT2, the stage
catalog; LAINIT, the terrain kinds; OBINIT, the kinds of map object; and HAINIT, the pictures hung in a floor's halls.
Two are built on demand from the hook chains ("Hook chains"): STINIT, the stage in play's settings, units and objects,
and MPINIT, its floor's map. The appends add stages and floors and change nothing of the base's: no `$n$` record of
STINIT2, MPINIT or HAINIT has a base id, and `$1$STINIT` alone rewrites ten base stages.

The stage in play is `current_stage_id` `G[0xb222]`; its labyrinth and floor, `current_labyrinth_id` `G[0xb228]` and
`current_floor_number` `G[0xb229]`, select MPINIT's and HAINIT's records and the stage chains' branches. Entering a
floor, FIELD runs:

- SETFIELD (FIELD@0x57e): clears the map template `G[0x5bd04]` (65 × 65) and the floor's size, then walks
  `mpinit_chain_script_ids` slot by slot (SETFIELD@0x0..0x48).
- SETSTAGE (FIELD@0x581): clears STINIT's arrays (SETSTAGE@0x0..0x147), reads two of STINIT2's flags (SETSTAGE@0x184,
  `@0x1ad`), then walks `stinit_chain_script_ids` (SETSTAGE@0x169). INIT2@0x2bd runs it too.
- On a fresh entry (`G[0xb22a]` 0), FIELD@0x6c8 copies the template into the live map `G[0x56d7e]`, which every map
  reader uses (ATSEEK, BTL, MVSEEK, SETROOM and others).
- SETROOM (FIELD@0xe01, `@0x136f`, `@0xd442`) finds the floor's rooms and places HAINIT's pictures; SETMAPTEX
  (FIELD@0xe496, INIT2@0x2c0) and SETHALLTEX (FIELD@0xd445, `@0xe499`) load the pictures.

Five chains run a floor's scripted events, each walked by FIELD ("Hook chains"): STAGEREADY on entry, STAGEROUND each
round, STAGERAID, SETSTAGEFLAG, and STAGECLOSE at the end ("The stage chains" below).

A story flag n is `G[0x13d7 + n − 1]` (CHECKSTAGE@0x9e, SETOBJ@0x11d, FIELD@0xcf8c): every "flag" below is such an n.
The difficulty is `G[0xa9bb]`, 0 to 2; a "difficulty mask" has bit `G[0xa9bb]` set for each difficulty the entry is in
(`check-bit`, SETOBJ@0xb3, FIELD@0x5b2e).

### STINIT2 (the stage catalog)

A stage's record: its name, its labyrinth and floor, the conditions that open it, and what SELSTAGE shows. 145 records,
ids 1 to 921 of 1,000: 102 in the base, 10 from `$1$`, 6 from `$2$`, 19 from `$3$`, 2 from `$4$` and 6 from `$5$` (`$1$`
20, 31, 321..326, 341, 342; `$2$` 182, 365..368, 802; `$3$` 21..23, 561..564, 581..587, 621..623, 919, 920; `$4$` 85,
86; `$5$` 601..604, 611, 921). A record writes its labyrinth first. The labyrinths' names come first, a list of their
own.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x1216e]` | 1 |  | 34 | 遺跡発掘現場 / グアラクーナ城砦 / センシィの湿地森 | `labyrinth_names`, by labyrinth id: 1..16, 19..28, 80 and 86 in the base, 17 and 18 from `$1$`, 29, 30 and 32 from `$3$`, 31 from `$5$`. The tool, keyed by stage, reports them as three string arrays (`GS[0x1216a]` stride 7, `GS[0x12173]` stride 2, `GS[0x12176]`) |
| `GS[0x121e2]` | 1 |  | 145 | 遺跡地下の調査区域 / 調査区域の奥 / 堆積した砦路樹 | the stage's name |
| `G[0x14e0f8]` | 1 |  | 121 | 20260..83886696, 121 distinct | the picture SELSTAGE shows for it |
| `G[0x14e4e0]` | 1 |  | 145 | -1..86, 35 distinct | its labyrinth |
| `G[0x14e8c8]` | 1 |  | 145 | 1..31, 20 distinct | its floor |
| `G[0x14ecb0]` | 1 |  | 124 | 1..1, 1 distinct 1×124 | the progress it costs |
| `G[0x14f098]` | 10 | 0..9 | 0 | — | the units the party must take: columns 0 to 4 before a clear, 5 to 9 after |
| `G[0x1517a8]` | 1 |  | 6 | 2..17, 2 distinct 2×1, 17×5 | the labyrinth of the stage that must be cleared first |
| `G[0x151b90]` | 1 |  | 6 | 1..5, 5 distinct 1×2, 2×1, 3×1, 4×1, 5×1 | that stage's floor |
| `G[0x151f78]` | 7 | 0..1 | 101 | 13..10000, 71 distinct | flags that must all be set |
| `G[0x153ad0]` | 7 | 0..6 | 95 | 11..8266, 20 distinct | flags none of which may be set |
| `G[0x155628]` | 1 |  | 130 | 1..80, 54 distinct | a two-digit number SELSTAGE draws |
| `G[0x155df8]` | 1 |  | 43 | 1..1, 1 distinct 1×43 | the stage counts as cleared |
| `G[0x1561e0]` | 1 |  | 15 | 1..1, 1 distinct 1×15 | the stage is an event: launching it plays a scene |
| `G[0x1565c8]` | 1 |  | 11 | 1..1, 1 distinct 1×11 | the stage uses STINIT's second point group |
| `G[0x1569b0]` | 1 |  | 126 | 10..230, 15 distinct | its sort key on the stage select |
| `G[0x41adba]` † | 1,000 | stage | 126 | 1 (860 cells) | by unit, the stages it appears on: `G[0x41adba][unit][stage]` |

† Off the grid: `G[0x41adba]` is `[1000][1000]`, a unit's row with a column per stage, so a stage's cells lie 1,000
apart in 324 rows (units 5 to 998). The tool, keyed by stage, reports 330 of its 860 cells as 18 pieces from
`G[0x42f824]` to `G[0x5087ba]`, with strides of 1 to 150, and the other 530 as cells outside the records; the 34 writes
it finds before a layer's first record are the labyrinths' names. Every layer writes it for its own stages (base 607
cells, `$1$` 30, `$2$` 53, `$3$` 108, `$4$` 19, `$5$` 43). `G[0x155a10]` [1000], between the number and the cleared
flag, is never written or read.

- The name: AIM@0x4ff, INFOEN@0xeba and SELSTAGE@0x1925 draw it. The labyrinth's name: SELSTAGE@0x14fc, by `G[0xb228]`.
  Labyrinth −1 has no name; it holds stages 901 to 921, floors 1 to 21 (19 of them).
- The labyrinth and floor: SELSTAGE reads them (SELSTAGE@0x6e8, `@0xb82`, `@0x11cf`), and FIELD@0x0..0x1a sets
  `G[0xb228]` and `G[0xb229]` from them for a nonzero `G[0xb222]`. Stage ids run in blocks by labyrinth (1 and 2 for
  labyrinth 1, 11 to 31 for 2, 41 to 51 for 3 …, 801 and 802 for 80, 861 to 863 for 86).
- The picture: SELSTAGE@0x1935..0x1958 loads it (`set-texture`). 24 stages have none (61, 121, 861..863, 901..921). An
  id above 0xffffff is an append's picture, its layer in the high byte ([the asset resolution
  notes](asset-resolution-re.md)).
- The progress cost: SELSTAGE@0x1248..0x1254 and FIELD@0x10ece pass it to ADDPROG in `G[0xf8c43]`; SELSTAGE@0x1a81 draws
  it. Every stage costs 1 but 1, 2 and 901 to 921, which cost nothing.
- The required units: SELSTAGE@0xbff picks the half by (cleared or `G[0x155df8]`) × 5, and SELSTAGE@0x10c3..0x11b4
  refuses to launch without them (必須ユニットが同行していません). No stage writes a unit there.
- The prerequisite: CHECKSTAGE@0x127..0x196 finds the stage with that labyrinth and floor; the stage opens when that
  one's `stage_cleared_flags` `G[0xba08]` is set. Five `$1$` stages need labyrinth 17's floors, one base stage labyrinth
  2's.
- The flags: CHECKSTAGE@0x90..0x123 closes the stage while a required flag is unset or a forbidden one set. 88 records
  forbid flag 2215 in column 6.
- The two-digit number: SELSTAGE@0x1be5 draws it with `draw-decimal-glyphs` (2 digits); likely the recommended level, as
  Kamidori's, but the label is a picture and not read.
- Cleared: FIELD@0x61b, SETSTAGE@0x1ad, SELSTAGE@0xbc6, DRAWCHP@0xb08 and FIELD (`@0x509c`, `@0xb7a2`, `@0xfe31`) or it
  with `G[0xba08][stage]`: the stage uses STINIT's cleared row (its conditions, turn limit and required units) from the
  start. 43 stages (12 to 19, 42, 43, 81 …, 801, 802).
- The event: SELSTAGE@0x11c1 walks `scjump_chain_script_ids` for it in place of ORGANIZE, and ALLMAP@0x202 matches an
  AMINIT2 area of kind 1 (`G[0x14ca2b]` = 1) whose labyrinth `G[0x14ca8f + area]` is the stage's ("The field: digging,
  cards, missions and the world map"). 15 stages, each its labyrinth's last (31, 51, 61 …, 611), but labyrinth 5 has two
  (91, 92).
- The second point group: FIELD@0x648 copies it into `G[0xb22b]`, which turns on STINIT's second group of points
  (FIELD@0x3268) and FIELD's label_de0a (FIELD@0x66b); SETSTAGE@0x184 sets `G[0x510911]` to 0x28 for it, else 0x31. 11
  stages (861..863, 903, 908..912, 917, 921).
- The sort key: SELSTAGE@0x6b6 orders the list by it. 19 stages have 0, 14 have 10, the rest 110 to 230.
- The appearances: INFOEN@0xe84 lists, for a unit on its information page, the stages it appears on (up to 35, then
  （以下略）), each by name once visited (`stage_visited_flags` `G[0xe9b7a]`, INFOEN@0xeac).

### STINIT (the stage in play)

STINIT is a branch per stage, each `eq (local-int 0x0) (global-int 0xb222) N` then fixed writes, so a stage is a branch,
not a record. 145 stages: 102 in the base (1 to 918), and in the appends' fragments 20 in `$1$` (ten new: 20, 31,
321..326, 341, 342; ten rewriting base stages: 11, 41, 81, 101, 363, 364, 381, 382, 801, 908), 6 in `$2$`, 19 in `$3$`,
2 in `$4$` and 6 in `$5$`, the same new stages as STINIT2's. Each append's fragment also repeats the base's guards with
empty bodies (`$1$` 92, the others 102). SETSTAGE clears every array below before the walk, so a stage the appends
rewrite keeps the base's cells only where `$1$` does not write over them: the chain runs base first.

The header, single cells and short rows (`G[0x14d710]`..`G[0x14d73b]`, `G[0x14e0f6]`, `G[0x14e0f7]`), and the condition
texts:

| cell | cells | stages | values | holds |
|---|---|---|---|---|
| `G[0x14d710]` | 1 | 130 | 115 distinct (20015 most) | the floor's background picture |
| `G[0x14d711]` | 1 | 130 | 0 (63), 0x241405 … | a colour SETMAPTEX gives `set-polygon-color` |
| `G[0x14d712]` | 1 | 145 | 22, 0, 20, 17 … (18 distinct) | the BGM |
| `G[0x14d713]` | 1 | 145 | 0 (137), −20 (7), −40 (1) | a vertical offset of the drawn map, in pixels |
| `G[0x14d714]` | 1 | 130 | 128 (126), 64 (4) | the alpha DRAWMAP colours a cell with |
| `G[0x14d715]` | 1 | 130 | 0x808080 | that colour |
| `G[0x14d716]` | 2 | 7, 103 | 1 | by cleared, whether the turn limit wins (1) or loses (0) |
| `G[0x14d718]` | 2 | 87, 103 | 10..99 (40 and 50 most) | by cleared, the turn limit |
| `G[0x14d71a]` | 1 | 145 | 0 | not read |
| `G[0x14d71b]` | 3 | 0, 1, 0 | 2 | the object slots one of which must be held to win |
| `G[0x14d71e]` | 1 | 46 | −2 (40), −1 (6) | the enemies to defeat to win |
| `G[0x14d71f]` | 1 | 41 | flags (41 distinct) | a flag that must be set to win |
| `G[0x14d720]` | 1 | 124 | 2 (113), 3 (11) | how losing bases loses |
| `G[0x14d721]` | 1 | 5 | flags | a flag that loses the stage |
| `G[0x14d722]` | 5 | 0, 23, 2, 23, 2 | 1 | by side 1 to 4, its alliance |
| `G[0x14d727]` | 1 | 145 | 0 | the first visit's party rule, always 0 |
| `G[0x14d728]` | 20 | 145 (column 1), 15..42 | −1, pictures | by tile graphic 1 to 19, the floor's picture for it |
| `G[0x14e0f6]` | 1 | 48 | 0 | copied to `G[0xf8c44]` (AIM@0x36) |
| `G[0x14e0f7]` | 1 | 46 | 46 distinct (20118, 20148 twice) | a voice the objective screen plays |
| `GS[0x121d2]` | 2 × 6 | 0..103 a cell | 全ての『壊れた石碑』を修理する, ３０ターン経過 … | by cleared, three victory and three defeat texts |
| `GS[0x121de]` | 4 | 0 | — | never written nonzero, not read |

- The pictures: SETMAPTEX@0x7 loads the background on texture 0x48, which DRAWMAP@0x4d7 draws under each cell coloured
  by `G[0x14d714]` and `G[0x14d715]` (DRAWMAP@0x4ef). SETMAPTEX@0xa4..0x129 loads tile graphic k (1 to 19, LAINIT's
  `G[0x510cfb]`) on texture 0x52 + k: the stage's `G[0x14d728][k]` when positive, else, when negative, LAINIT's default
  `G[0x510edb][k]`. Column 1 is written by every stage, 125 distinct; the others by 15 to 42 stages, mostly −1. Some ids
  carry an append's layer in the high byte.
- The BGM: FIELD@0x5e8 copies it into `G[0x5bd01]` and `G[0x5bd02]` on a fresh entry; on a resumed one FIELD@0x65e takes
  it back from them. FIELD@0x1365 plays it (`play-bgm`); FIELD@0x84da and `@0xad85` set it to `G[0x5bd03]`, FIELD@0xd3cf
  back to `G[0x5bd01]`. STAGEREADY (12 writes), `$5$STAGEREADY` (2), STAGEROUND (3) and four scenes (`$1$SC6030@0x3358`,
  `$1$SC6830@0x2456`, SC4130@0x7b4c, SC4310@0x3701) read or write it.
- The offset: DRAWMAP@0x220, `@0x24e`, `@0x16b9` and FIELD@0xf7f0 subtract it from a drawn y.
- The condition texts: on a fresh entry FIELD@0x5f7..0x640 copies row (cleared or `G[0x155df8]`) of `GS[0x121d2][2][6]`
  into `GS[0xbc0]`..`GS[0xbc5]`, which AIM@0x52c.. draws: columns 0 to 2 the victory conditions, 3 to 5 the defeat
  conditions. $1$SC6830@0x2465 writes them itself. A cleared row often reads ５０ターン経過 as its victory: a cleared stage is
  won by lasting.
- The turn limit: when the turn `G[0xb236]` reaches `G[0x14d718][cleared]`, FIELD@0xb7b0..0xb7e0 ends the battle, won
  (`stage_result` `G[0x51004c]` 1) when `G[0x14d716][cleared]` is set, else lost (2). DRAWCHP@0xbc7 and
  FIELD@0xfe3f read it too.
- The victory (FIELD@0xcfb0..0xd2e0): when all three of `G[0x14d71b]`, `G[0x14d71e]` and `G[0x14d71f]` are 0 there is
  none; otherwise every one set must hold. `G[0x14d71b]`: −1, every base (OBINIT kind 1) held by side 1; else one of the
  three object slots `G[0x14d71b]`..`G[0x14d71d]` a base held by side 1 (FIELD@0xd05e..0xd0dc). Only one stage writes
  it, `G[0x14d71c]` = 2 with `G[0x14d71b]` 0, which FIELD@0xcfdb skips. `G[0x14d71e]`: −1, no hostile side has a unit
  left (`G[0x56d74][side]`, FIELD@0xd107..0xd16a); −2, no living unit of a hostile side whose unit record has
  `G[0x52a884]` > 0; a positive id, no living hostile unit of that unit id (`G[0x61fc6]`, FIELD@0xd226..0xd2b8).
  `G[0x14d71f]`: flag n set (FIELD@0xd2bc).
- The defeat: `G[0x14d720]` 1, there are bases and side 1 holds none; 2, side 1 holds no base weight (`G[0x14d7d2]`); 3,
  side 1 holds less than all of it (FIELD@0xce58..0xcf7d, 拠点陥落). `G[0x14d721]`: flag n set (FIELD@0xcf7e, 敗北条件達成).
  FIELD's own 全滅 test, just before (FIELD@0xce49), loses whatever the stage writes.
- The alliance: a side k other than 1 is hostile to side 1 when `G[0x14d722][k]` is 0 or differs from side 1's
  `G[0x14d723]` (FIELD@0xd132..0xd163, CALCBTPARAM@0x3b, CALCREVISE@0xbdc, CALCSUPPORT@0x120, COMMITBTL@0xd0, SETEN@
  0x40e). 23 stages ally side 3 with side 1 (both 1); 2 ally sides 2 and 4 with each other, side 1's 0.
- The first visit's party rule: FIELD@0x10d6 and ORGANIZE@0xc1e test it with the stage's cleared state; no stage sets
  it.
- The voice: AIM@0x13 tests it and AIM@0xe5 plays it (`play-voice`).

The object slots, 50 a stage (slot 1 to 49 written; SETOBJ@0x14..0xa6 walks 1 to 49):

| array | cells per slot | stages | cells | values | holds |
|---|---|---|---|---|---|
| `G[0x14d73c]` | 1 | 135 | 3,532 | 1..28 | its x |
| `G[0x14d76e]` | 1 | 135 | 3,532 | 1..29 | its y |
| `G[0x14d7a0]` | 1 | 135 | 3,532 | 48 distinct (28, 8, 5, 31 most) | its kind (OBINIT id) |
| `G[0x14d7d2]` | 1 | 125 | 137 | 1 | its weight as a base |
| `G[0x14d804]` | 1 | 130 | 2,557 | 271 distinct (2, 1, 10, 20, 40 most) | its first parameter |
| `G[0x14d836]` | 1 | 115 | 1,125 | 25 distinct (1, 5, 6 most) | its second parameter |
| `G[0x14d868]` | 1 | 95 | 403 | 1..8 | the turns between its spawns |
| `G[0x14d89a]` | 1 | 95 | 403 | 22 distinct (10, 8, 12 most) | how many times it spawns |
| `G[0x14d8cc]` | 1 | 135 | 3,532 | 7 (3,224), 1, 3, 4, 2 | its difficulty mask |
| `G[0x14d8fe]` | 7 | 57 | 145 (column 0) | flags | flags that must all be set |
| `G[0x14da5c]` | 5 | 52 | 141 (columns 0, 1) | flags | flags none of which may be set |
| `G[0x14db56]` | 5 | 2 | 4 (column 1) | flags | by side, a flag its use sets |

- Placing: SETOBJ@0xd copies the kinds into the live `G[0x50ffd1]` [50]; SETOBJ label_ac (`@0xac`..`0x25d`) marks a slot
  present (`G[0x50ff9f]` bit 0) when it is in the difficulty and its flags allow it, then sets bit 1 unless it is used
  up and bit 2 by its kind's mode (SETOBJ@0x197..0x222). A kind 41 to 44 (萎れた芽, 壊れた石碑 …) that has been used once shows
  as kind + 4 (精域の芽, 祭祀の石碑 …; SETOBJ@0x46..0x90). SELSTAGE@0x9a1..0xf0a reads the same cells for its preview.
- The position: DRAWOBJ@0x43, FIELD and others draw and test it; an enemy born from the object takes it (FIELD@0xc05).
- The weight: the base defeat counts it (FIELD@0xceb2, `@0xcee0`).
- The parameters: their meaning follows the kind. A kind whose OBINIT mode is 1 starts owned by side `G[0x14d804]`
  (FIELD@0x853..0x87a, into `stage_object_owner_sides` `G[0x4a5f0]`); a 転移門 (kind 6) sends a unit to (`G[0x14d804]`,
  `G[0x14d836]`) (FIELD@0x968a..0x96a4) when no unit stands there (CHECKOBJ@0x1de..0x224). Many FIELD readers
  (`@0x9850`..`@0xa6..`), CHECKOBJ@0x28c.. and the routines RTN_M004 … RTN_M030 read them for other kinds; those are not
  decoded.
- The spawns: FIELD@0xc266..0xc2eb counts down to an object's next spawn by `(G[0xb236] − G[0x585ff][slot]) mod
  interval` while it has spawned fewer than `G[0x14d89a]` times (`G[0x56944][slot]`).
- The side flags: FIELD@0x90bc..0x90f5 sets flag `G[0x14db56][slot][side]` when a unit of that side (`G[0x6f158]`) uses
  the object. Two stages write column 1, side 1's.

The enemy slots, 30 a stage (1 to 29 written; FIELD@0xb00..0xdf4 walks them):

| array | cells per slot | stages | cells | values | holds |
|---|---|---|---|---|---|
| `G[0x14dc50]` | 1 | 131 | 1,715 | 1..27 | its x |
| `G[0x14dc6e]` | 1 | 131 | 1,715 | 1..25 | its y |
| `G[0x14dc8c]` | 1 | 98 | 507 | 38 distinct | the object slot it comes from |
| `G[0x14dcaa]` | 1 | 121 | 1,708 | 2 (1,648), 3, 4 | its side |
| `G[0x14dcc8]` | 1 | 131 | 1,716 | 7 | its difficulty mask |
| `G[0x14dce6]` | 1 | 83 | 417 | 2 (313), 4, 1 | the runs it is left out of |
| `G[0x14dd04]` | 1 | 15 | 44 | 1 | read by SELSTAGE@0x2335 only |
| `G[0x14dd22]` | 1 | 98 | 508 | 1 (502), 2 (6) | it spawns from its object later |
| `G[0x14dd40]` | 1 | 131 | 1,791 | 324 distinct | its unit (EBINIT id) |
| `G[0x14dd5e]` | 1 | 131 | 1,791 | 68 distinct (55, 80, 60 most) | its lowest level |
| `G[0x14dd7c]` | 1 | 131 | 1,791 | 64 distinct (85, 65, 70 most) | its highest level |
| `G[0x14dd9a]` | 1 | 131 | 1,792 | 1 | its level-scaling divisor |
| `G[0x14ddb8]` | 3 | 124 | 1,201 a column | 243 distinct, the same in all three | by difficulty, its movement routine |
| `G[0x14de12]` | 3 | 10 | 22 a column | 4, 1, 203, 201 | by difficulty, its battle routine |
| `G[0x14de6c]` | 7 | 19 | 89 (column 0) | flags | flags that must all be set |
| `G[0x14df3e]` | 5 | 19 | 63 (columns 0..2) | flags | flags none of which may be set |

- Which appear: FIELD label_5b0c (`@0x5b0c`..`0x5c5e`) skips a slot with no unit, outside the difficulty mask, in a run
  its `G[0x14dce6]` leaves out, or whose flags fail. `G[0x14dce6]` bit 0 leaves it out of a run before the first clear,
  bit 1 of one after (`check-bit` with `G[0xba08][stage]`), and bit 2 for good once it is defeated
  (`stage_enemy_defeated` `G[0xdf364][stage][slot]` > 0, FIELD@0x5b61..0x5b96): 313 slots appear only before the first
  clear.
- Placing: when `G[0x14dd22]` is set, FIELD@0xb32..0xbbb puts the slot in its object's spawn list, for an object of kind
  1 to 4 that its side holds (`G[0x4a5f0]`), a 魔物の渦 (5) or an 出撃の旗 (26); else FIELD@0xbc5..0xc4d makes field unit 10 +
  slot of unit `G[0x14dd40]` and side `G[0x14dcaa]`, at its object's position when `G[0x14dc8c]` is set, else at
  (`G[0x14dc50]`, `G[0x14dc6e]`), and runs SETEN. `G[0x14dd22]` 2 is not told apart from 1.
- The level (SETEN@0x149..0x2d9): `G[0x14dd9a]` (else the unit's own divisor `G[0x532584]`) divides how far the party's
  base level `G[0x56942]` (基準レベル, FIELD@0xae3) is above the unit's own; the level is raised to `G[0x14dd5e]` and held at
  `G[0x14dd7c]` (else the unit's cap `G[0x53219c]`, no higher than the unit's cap; 99 with `G[0xa9c0]` bit 2).
- The routines: SETEN@0x9e..0xf3 copies the three columns into the unit's `G[0x70382]` and `G[0x70418]`; MVRTN@0xcd and
  BTRTN@0x23 take column `G[0xa9bb]`.

The deployment points, 10 a stage (1 to 9; FIELD@0xedb..0xffe and ORGANIZE@0xb41..0xc48):

| array | cells per slot | stages | cells | values | holds |
|---|---|---|---|---|---|
| `G[0x14dfd4]` | 1 | 129 | 1,030 | 1..20 | its x |
| `G[0x14dfde]` | 1 | 129 | 1,030 | 1..29 | its y |
| `G[0x14dfe8]` | 1 | 81 | 254 | 18 distinct (1, 2 most) | the unit placed there |
| `G[0x14dff2]` | 1 | 79 | 248 | 1 | only before the first clear |
| `G[0x14dffc]` | 5 | 14 | 73 (column 0) | flags | flags that must all be set |
| `G[0x14e02e]` | 5 | 4 | 6 (column 0) | flags | flags none of which may be set |

- FIELD@0x59fd..0x5b06 keeps a point that lies on the floor (`G[0x5cd85]`, `G[0x5cd86]`) and whose flags allow it. The
  unit: FIELD@0xedb..0xffe puts the party member whose base unit (`G[0x71d7c]`, `G[0x52ac6c]`, `G[0x546e02]`) is
  `G[0x14dfe8]` on the point, when `G[0x14dff2]` is 0 or the stage is not cleared; ORGANIZE does the same for the sortie
  list.

The second point group, 10 a stage (1 to 9), written by 12 stages (861..863, 903, 907..912, 917, 921):

| array | cells per slot | stages | cells | values | holds |
|---|---|---|---|---|---|
| `G[0x14e060]` | 1 | 12 | 71 | 2..16 | its x |
| `G[0x14e06a]` | 1 | 12 | 71 | 1..19 | its y |
| `G[0x14e074]` | 1 | 0 | 0 | — | read at FIELD@0x1182, never written |
| `G[0x14e07e]` | 1 | 12 | 71 | 7 (67), 1 (4) | its difficulty mask |
| `G[0x14e088]` | 1 | 0 | 0 | — | a point is skipped while it exceeds `G[0xa40e1]` (FIELD@0x5cd6) |
| `G[0x14e092]` | 5 | 0 | 0 | — | flags that must all be set |
| `G[0x14e0c4]` | 5 | 0 | 0 | — | flags none of which may be set |

FIELD@0x5c5f..0x5da0 checks a point as it does a deployment point; FIELD@0x3268..0x32fd, only when `G[0xb22b]`
(STINIT2's `G[0x1565c8]`) is set, finds the point under a cell with `G[0x5863b][point]` & 3 = 1, and FIELD@0x4810,
`@0x5ebf` and `@0xe834` read the points too. Stage 907 writes points but not the flag, so it never uses them. What a
point does is not decoded.

### MPINIT (a floor's map)

MPINIT is a branch per floor, each testing `G[0xb228]` and `G[0xb229]`; labyrinth −1 is built in a local (`sub
(local-int …) 0x0 0x1`). 130 floors: 89 in the base (labyrinths −1, 1, 2, 3, 5, 6, 8..16, 19..28, 80, 86), 9 from `$1$`
(2, 17, 18), 6 from `$2$` (10, 19, 80), 19 from `$3$` (−1, 2, 29, 30, 32), 2 from `$4$` (5) and 5 from `$5$` (−1, 31).
No append writes a base floor, and no fragment has an empty branch. A branch writes the floor's width `G[0x5cd85]` (5 to
28) and height `G[0x5cd86]` (6 to 29), then the template's rows, each a `copy-inline-int-array` into
`G[0x5bd04][row][column]`, 65 to a row.

The coordinates are doubled: cell (x, y), 1-based, is `[2y][2x]`, and the odd rows and columns between cells hold the
connections, so a floor of w × h fills rows 1 to 2h and columns 1 to 2w. A value is a LAINIT terrain id, 0 for nothing.
SETROOM@0x70..0xa2 counts a cell where `G[0x56d7e][2y][2x]` > 0; DRAWMAP, DRAWMINIMAP, MVSEEK, BTL, ATSEEK and BOMBSEEK
read the live copy the same way. Of the 115,148 cells written, 63,911 are 0; the commonest terrains are 2 (24,246), 13
(11,747) and 1 (4,134).

### LAINIT (terrain)

35 terrain kinds, ids 1 to 39 of 40, all in the base; no append's `$n$LAINIT` writes anything. A record writes its name
first; LAINIT ends with the default tile pictures, which are one list of their own.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x173ea]` | 1 |  | 35 | 平地 / 平地 / 隠し平地 | the name |
| `G[0x510cfb]` | 1 |  | 35 | 1..19, 14 distinct | its tile graphic |
| `G[0x510d23]` | 1 |  | 33 | 1..1, 1 distinct 1×33 | read by SETROOM@0x3e5, DRAWMAP and DRAWMINIMAP |
| `G[0x510d4b]` | 1 |  | 7 | 1..1, 1 distinct 1×7 | DRAWMAP compares it across a cell's sides |
| `G[0x510d73]` | 1 |  | 35 | 1..3, 3 distinct 1×17, 2×14, 3×4 | its layer: 0 none, 3 hidden |
| `G[0x510d9b]` | 1 |  | 22 | 2..7, 6 distinct 2×4, 3×6, 4×3, 5×2, 6×5, 7×2 | read by CALCSUPPORT, DRAWMINIMAP and STATUS |
| `G[0x510dc3]` | 1 |  | 35 | 1..4, 4 distinct 1×22, 2×9, 3×2, 4×2 | the movement cost |
| `G[0x510deb]` | 3 | 0..2 | 22 | 11..40, 8 distinct | skills, one of which a unit needs to enter |
| `G[0x510e63]` | 1 |  | 25 | 19777..19784, 4 distinct 19777×11, 19778×2, 19780×9, 19784×3 | read by FIELD@0x8db9 |
| `G[0x510e8b]` | 1 |  | 22 | 19779..19786, 6 distinct 19779×6, 19781×2, 19782×3, 19783×4, 19785×5, 19786×2 | the battle picture |
| `G[0x510eb3]` | 1 |  | 11 | 1..1, 1 distinct 1×11 | the battle picture's draw mode |
| `G[0x510edb]` † | 20 | 1..19 | — | 19787..19800, 14 cells | by tile graphic, the default picture |

† `G[0x510edb]` [20] is written cell by cell after the records (LAINIT@0x596..0x5d7), keyed by tile graphic, not by
terrain; the tool reports it as cells outside the records.

- The names repeat: the terrains come in pairs and threes of one name (平地 1, 2, 12, 13, 15, 30; 進行不可 4, 5, 29 …), told
  apart by the layer and the tile graphic. STATUS@0xe6f draws the name.
- The tile graphic: DRAWMAP (`@0x703`..`0x98c`) picks a cell's graphic by its terrain's and its neighbours'; SETMAPTEX
  loads graphic k from the stage's `G[0x14d728][k]` or this default ("STINIT" above).
- The layer: MVSEEK@0x55e refuses a cell of layer 0, and a hidden one (3: 隠し平地, 隠し神殿) until it is found (a bit per cell
  in `G[0x25c00][stage]`, MVSEEK@0x589..0x5d7), except to a side-1 unit with skill 11. FIELD, BTL, CALCOCC, CALCSCOPE,
  CALCSUPPORT, DRAWMAP, RESETLAND and SETLAND read it; what 1 and 2 tell apart is not decoded.
- The movement cost: MVSEEK@0x4da subtracts it from the unit's remaining movement, tripled for a side-1 unit when
  `G[0x61ba8]` is 0 and `G[0x56d70]` > `G[0x56d6b]` (MVSEEK@0x4e6..0x517). FELLOW and STATUS read it.
- The skills: MVSEEK@0x5db..0x641 lets a unit onto the cell only when it has one of them (`G[0x62d72][unit][skill]`): 16
  for 吹き抜け, 崖 and 空中, 22 for 水中, 23 for 溶岩流 and 業炎, 24 for 電撃流, 21 for 沼地, 11 for the hidden kinds, 40 for 進行不可; 水上
  takes 22, 16 or 26. OBINIT's texts name these skills (『飛行』 16, 『潜水』 22, 『耐熱』 23, 『耐電』 24, 『土流』 21). FELLOW, FIELD and
  STATUS read them too.
- The battle picture: BTL@0x1faa..0x1fcd loads it on texture 0xc4 + k for a unit standing on the terrain, and
  BTL@0x2446..0x2469 sets its draw mode to `G[0x510eb3]`.

### OBINIT (map object kinds)

52 kinds, ids 1 to 96 of 100: 51 in the base and 68 (ユエラEV) from `$3$OBINIT`; `$1$`, `$2$`, `$4$` and `$5$OBINIT` write
nothing. A record writes its name first; the two description lines follow the rest.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x17412]` | 1 |  | 52 | 拠点 / 出撃門 / 魔物の渦 | the name |
| `GS[0x17476]` | 2 | 0..1 | 52 | ユニットの出撃可能な重要拠点 / 制圧でユニットの出撃が可能 / 一定の間隔で出現する | the two description lines |
| `G[0x510ef0]` | 1 |  | 52 | 19801..19866, 44 distinct | the picture |
| `G[0x510f54]` | 1 |  | 52 | 60..100, 9 distinct | the picture's width |
| `G[0x510fb8]` | 1 |  | 52 | 60..100, 8 distinct | its height |
| `G[0x51101c]` | 1 |  | 52 | 1..30, 5 distinct 1×12, 7×13, 16×23, 20×3, 30×1 | its frame count |
| `G[0x511080]` | 1 |  | 45 | 1..3, 3 distinct 1×24, 2×19, 3×2 | its mode |
| `G[0x5110e4]` | 1 |  | 2 | 1 | its draw mode (回復の羽, 回復の羽／赤) |
| `G[0x511148]` | 1 |  | 52 | 1..2, 2 distinct 1×47, 2×5 | read by FIELD@0x9251 (2: 転移門 and the doors) |
| `G[0x5111ac]` | 1 |  | 13 | 1..1, 1 distinct 1×13 | how many uses it has |
| `G[0x511210]` | 1 |  | 4 | 1..1, 1 distinct 1×4 | its uses come back each visit |
| `G[0x511274]` | 1 |  | 4 | 8051..9004, 4 distinct 8051×1, 9002×1, 9003×1, 9004×1 | a flag it needs |
| `G[0x5112d8]` | 1 |  | 14 | 1..1, 1 distinct 1×14 | only side 1 uses it |
| `G[0x51133c]` | 3 | 0..2 | 9 | 1..8143, 8 distinct | the only units that use it |
| `G[0x511468]` | 1 |  | 10 | 16..52, 4 distinct 16×1, 46×3, 51×1, 52×5 | the skill a unit needs to use it |
| `G[0x5114cc]` | 3 | 0..1 | 7 | 16..76 | skills that spare a unit its effect |
| `G[0x5115f8]` | 7 | 0, 1, 3, 5 | 6 | 5..10, 1..2 | the bonus it gives a unit on it |
| `G[0x5118b4]` | 3 | 0..2 | 14 | −999..3 | HP, SP and FS each turn |
| `G[0x5119e0]` | 1 |  | 5 | 2..5, 4 distinct 2×1, 3×1, 4×1, 5×2 | the points it adds to its holder |
| `G[0x511aa8]` | 1 |  | 3 | 1..1, 1 distinct 1×3 | it bars the way |
| `G[0x511b0c]` | 2 | 0..1 | 15 | 19802..19849 | two pictures, by state |
| `G[0x511bd4]` | 1 |  | 25 | 15122..19857, 16 distinct | read where it is used (FIELD@0x98ee..0xa59a) |

The tool finds `G[0x5110e4]` only as the two cells outside (`G[0x5110f3]`, `G[0x5110f4]`): two records are too few for
an array.

- The kinds: 拠点 (1), 出撃門 (2), 魔物の渦 (5), 転移門 (6), 宝箱 (7), 財宝 (8), イベント (9), the doors 10 to 14, the healing feathers 15
  and 16, the floor hazards 17 to 25 and 35 to 37, 出撃の旗 (26), 女神カード取得 (28), 撤退地点 (29), the barriers 30, 34 and 96,
  採取ポイント (31), 発掘ポイント (32), エウカード取得 (33), the four objects a skill restores 41 to 44 and their restored forms 45 to 48,
  and the event points 60 to 68, one per character (アヴァロEV … ユエラEV).
- The picture: SETMAPTEX@0x281..0x2ba loads it; DRAWOBJ draws `G[0x51101c]` frames of `G[0x510f54]` × `G[0x510fb8]`
  (DRAWOBJ@0x7b..0x2bf), with draw mode `G[0x5110e4]` once found (DRAWOBJ@0x305).
- The mode: 1 for the bases, gates, doors, hazards and 出撃の旗; 2 for 魔物の渦, the chests, events, cards and the objects to
  restore; 3 for 採取 and 発掘; 0 for the rest. A mode-1 object is held by a side (FIELD@0x853); SETOBJ@0x1d6..0x216 sets a
  present object's bit 2 by it.
- The uses: CHECKOBJ@0x11..0x38 refuses an object used `G[0x5111ac]` times (`stage_object_use_counts`
  `G[0x3e2a0][stage][slot]`); FIELD@0x5af..0x5cf, as the floor starts, clears that count for a kind with `G[0x511210]`
  (魔物の渦, 出撃の旗, 採取ポイント, 発掘ポイント).
- Who uses it (CHECKOBJ@0x3f..0x19b; all but the flag only while `G[0xb224]` bit 0x400 is clear): flag `G[0x511274]`
  must be set (the doors 12 to 14 need flags 9002 to 9004, the key items their texts name); a `G[0x5112d8]` kind only
  for side 1; a `G[0x51133c]` kind only for those unit ids (`G[0x61fc6]`, the event points); a `G[0x511468]` kind only
  for a unit with that skill (52 for the chest and doors, 『開錠』 by their texts; 46 for the restorable objects, 『鍛梁師』; 51
  for 発掘ポイント); and a unit with one of `G[0x5114cc]`'s skills is spared (the hazards: 16 『飛行』, 23 『耐熱』, 24 『耐電』, 22 『潜水』,
  21 『土流』, 76 『毒無効』).
- The bonus: CALCBTPARAM@0x7f0..0x877 and STATUS@0xc3c..0xdc8 read columns 0, 1, 3 and 5 (拠点 10, 10, 2, 2; the gates and
  restored objects 5, 5, 1, 1).
- Each turn: STATUS@0xcba..0xd20 and FIELD@0x9d81, `@0xbb52` read the three columns, matching the texts (針 HP−8, 泥沼
  FS−2, 技力拡散結界 SP−10, 凍土 −999); the bases, gates and restored objects restore 1 to 3.
- The points: CALCOCC@0x5f5..0x628 adds them to the holder's `G[0x56d6a][side]` (出撃門 5, 精域の芽 2, the restored stone 3,
  statue 4, shrine 5).
- The barrier: MVSEEK@0x1a6..0x1e5, FIELD@0x4688 and FELLOW@0x24e6 bar the cell, then read the kind's `G[0x511468]`:
  飛行結界 has 16, and its text bars flying units only (飛行ユニット進入不可).
- The two pictures: FIELD@0xcb41..0xcb5f picks column 1 or 0 by the object's state.

### HAINIT (hall art)

The pictures a floor hangs in its halls: a record names a floor, a cell, and a picture. 256 records, ids 1 to 269 of
1,000: 157 in the base (1 to 181), 2 from `$1$` (162, 163), 10 from `$2$` (99 to 144), 59 from `$3$` (185 to 243), 9
from `$4$` (182 to 184, 252 to 257) and 19 from `$5$` (244 to 250, 258 to 269). No layer writes a base id. A record
writes its labyrinth first and its picture after its cell.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x512021]` | 1 |  | 256 | -1..31, 27 distinct | its labyrinth |
| `G[0x512409]` | 1 |  | 256 | 1..21, 16 distinct | its floor |
| `G[0x5127f1]` | 1 |  | 256 | 1..31, 24 distinct | its cell's x |
| `G[0x512bd9]` | 1 |  | 256 | 1..23, 22 distinct | its cell's y |
| `G[0x511c39]` | 1 |  | 256 | 19668..83886740, 146 distinct | the picture |
| `G[0x512fc1]` | 1 |  | 52 | 1..1, 1 distinct 1×52 | drawn centred on its cell |
| `G[0x5133a9]` | 1 |  | 52 | 1..1, 1 distinct 1×52 | it belongs to its cell, not the cell's room |
| `G[0x513791]` | 2 | 0 | 14 | 3008..8325, 8 distinct | flags that must all be set |
| `G[0x513f61]` | 2 | 0 | 19 | 373..8325, 12 distinct | flags none of which may be set |

- SETROOM@0x0..0x129 numbers the floor's rooms (`G[0x58645]` of them), each a connected run of cells, into the room map
  `G[0x581ff][y][x]`. SETROOM@0x12c..0x295 then takes every record of the floor in play whose flags allow it: with
  `G[0x5133a9]` it sets `G[0xeabe2][y][x]` to the record, else the room's `G[0x5945a][room]`.
- SETHALLTEX loads the pictures, at most ten a floor, on textures 0x98 to 0xa1 (SETHALLTEX@0xb4..0x15a), and DRAWMAP
  draws them; a `G[0x512fc1]` record centred on its cell (DRAWMAP@0x153b..0x15e5). The 52 records with one flag have the
  other.
- An append's records use its pictures: `$4$`'s are 0x400010b and the like, `$5$`'s 0x5000094 ….

### The stage chains

STAGEREADY, STAGECLOSE, STAGEROUND, STAGERAID and SETSTAGEFLAG are scripts of a floor's events. Each fragment branches
on (`G[0xb228]`, `G[0xb229]`), as MPINIT does, and the branches test the stage's cleared state `G[0xba08][G[0xb222]]`
(all but STAGECLOSE), the turn `G[0xb236]`, unit counts and flags. None reads STINIT's or STINIT2's arrays but the BGM:

| chain | base floors | `$1$` | `$2$` | `$3$` | `$4$` | `$5$` | what the branches do with the stage |
|---|---|---|---|---|---|---|---|
| STAGEREADY | 57 | 2 | stub | 13 | 1 | 5 | change terrain (SETLAND 11, DELLAND 21) and objects (SETOCC 36); set the BGM `G[0x14d712]` (12, `$5$` 2) |
| STAGECLOSE | 52 | 9 | 6 | 17 | 2 | 4 | count units (COUNTUNIT) and set flags |
| STAGEROUND | 24 | 1 | stub | 1 | stub | 2 | add enemies (ADDEN 45), redraw the map (RENDERMAP 20), restore terrain (RESETLAND); set the BGM (3) |
| STAGERAID | 23 | stub | 1 | 1 | 1 | 1 | add and remove enemies (ADDEN, DELENMASS, DELEN), restore terrain, show (LOOK, MES) |
| SETSTAGEFLAG | 19 | 3 | stub | 4 | 1 | 1 | set story flags when a floor's condition holds (the turn, `G[0x56d74]` counts, COUNTUNIT) |

A stub is a bare `exit`. The branches are per floor, not per stage; a floor of labyrinth −1 is built in a local, as in
MPINIT (STAGEREADY 12 such branches). What each floor's events do is the scenario's, not decoded here.

### What is saved

None of the six tables is saved, but MPINIT's template. STINIT2 (`G[0x14e0f8]`..`G[0x1569b0]`, `GS[0x1216e]`..,
`GS[0x121e2]`..; to `G[0x156d97]`), STINIT (`G[0x14d710]`..`G[0x14e0f7]`, `GS[0x121d2]`..`GS[0x121e1]`), LAINIT
(`G[0x510cfb]`.. `G[0x510eee]`, `GS[0x173ea]`..), OBINIT (`G[0x510ef0]`..`G[0x511c37]`, `GS[0x17412]`..) and HAINIT
(`G[0x511c39]`.. `G[0x514730]`) lie above the prefix (integers from `0xf7ff0`, strings from `0xd5d`); so does STINIT2's
`G[0x41adba]`. STINIT and MPINIT are rebuilt at every floor entry, the others at every boot. MPINIT's template
`G[0x5bd04]` and the size `G[0x5cd85]`, `G[0x5cd86]` lie below it and are saved, but SETFIELD rebuilds them on entry.
Their consumers keep these below the prefix:

| cell | written by | what |
|---|---|---|
| `G[0xb222]`, `G[0xb228]`, `G[0xb229]` | SELSTAGE, scenes (stage); FIELD@0x0..0x1a from STINIT2 (labyrinth, floor) | the stage in play, its labyrinth and floor |
| `G[0xb22a]` | FIELD (`@0x23c`, `@0x1586` …), ALLMAP, DEAL | 0 on a fresh entry to the floor |
| `G[0xb22b]` | FIELD@0x64f | STINIT2's `G[0x1565c8]` for the stage |
| `G[0xb236]` | FIELD (`@0x35f`, `@0x1323`, `@0x663f`, `@0xda50`) | the turn |
| `G[0xb238]` [1000] | CHECKSTAGE@0x4a, `@0x56` | by stage, whether it is open (bits 0 and 1) |
| `G[0xba08]` [1000] | STAGECLEAR@0xb54 | by stage, cleared |
| `G[0xe9b7a]` [1000] | FIELD@0x269, SELSTAGE@0x779 | by stage, visited |
| `G[0x56d7e]` [65][65] | FIELD@0x6c8, then the stage chains, SETLAND, DELLAND, RESETLAND | the live map |
| `G[0x4a5f0]` [1000][50] | FIELD@0x87a, and at a capture (`@0x941e` …) | by stage and object slot, the side that holds it |
| `G[0x3e2a0]` [1000][50] | FIELD, `$3$STAGECLOSE` | by stage and object slot, its uses |
| `G[0x25c00]` [1000][100] | FIELD@0x7ae, `@0x7e6`, `@0xca6b`, CALCOCC@0x2a1 | by stage, the hidden cells found |
| `G[0xdf364]` [1000][30] | FIELD@0xaeef | by stage and enemy slot, defeated |
| `G[0x581ff]` [32][32], `G[0x5945a]`, `G[0xeabe2]` [32][32] | SETROOM | the rooms and the hall art placed |
| `G[0x5bd01]`, `G[0x5bd02]` | FIELD@0x5e8 | the stage's BGM, for a resumed floor |
| `GS[0xbc0]`..`GS[0xbc5]` | FIELD@0x63b | the victory and defeat texts in force |

So a mod's change to STINIT2, LAINIT, OBINIT, HAINIT and STINIT's settings, enemy routines, levels and conditions takes
effect on a loaded game; but on a floor saved in progress the live map, the objects' owners and uses, the defeated
enemies and the condition texts are the save's, and STINIT's placements and MPINIT's map count only from the next fresh
entry (`G[0xb22a]` 0). The live objects `G[0x50ff9f]`, `G[0x50ffd1]` and the field units lie above the prefix.

## The field: digging, cards, missions and the world map

INIT2 builds four of these tables at boot, in this order: AMINIT2 (`INIT2@0x135`), DIINIT (`@0x174`), CDINIT2
(`@0x177`) and MIINIT (`@0x17a`); each append's AUTORUN then runs its layers of the four (`$n$AUTORUN@0x9`, `@0x48`,
`@0x4b`, `@0x4e`, "Boot" above). Two more are on demand. AMINIT, the world areas' state, runs from
`aminit_chain_script_ids` `G[0x7089f6]`, which ALLMAP walks; CDINIT, the card list of a card object, runs from
`cdinit_chain_script_ids` `G[0x708a16]`, which FIELD walks. INIT2 puts the base script in slot 0 of each chain
(`INIT2@0x1ae`, `@0x1b8`), and each append its own layer in slot n (`$n$AUTORUN@0x7f`, `@0x89`).

The world map is ALLMAP, mode 2 of SYSTEM4 (`G[0x0]`, "Boot"). It lists the areas AMINIT2 describes and AMINIT
opens; an area leads to the castle (REIGN, mode 3), to a labyrinth's stages (SELSTAGE, "Stages and their maps") or to
a menu of the studio and the shops ("The castle, alchemy and the shops"). On a stage's field (FIELD, mode 4), a
gathering point (object kinds 31 採取ポイント and 32 発掘ポイント) adds rolls to a dig table that DIG rolls after the
field, a card object (kinds 28 女神カード取得 and 33 エウカード取得) draws a card from a card list, and each stage has
up to six missions, the goals CHECKMISSION marks achieved and STAGECLEAR pays.

All six tables lie above the saved prefix (`G[0xf7ff0]`, `GS[0xd5d]` for strings): none is saved. Most of the cells
they feed lie below it and are saved ("What is saved" below).

Some conventions run through these scripts:

- **A story flag** is `G[0x13d7 + flag − 1] == 1` (DIG@0x12d..0x146, CHECKMISSION@0x1d4..0x1ed, FIELD@0xa788..).
- **The stage in play** is `G[0xb222]`, a stage id (the stages in "Stages and their maps"); a mission's id is
  10 × stage + slot, and its readers index `lookup-array-2d (array) G[0xb222] 0xa slot`. The labyrinth in play is
  `G[0xb228]`, the stage's turn `G[0xb236]`, the object in play on the field `G[0x56d63]`.
- **The object's payload.** A field object's first payload `G[0x14d804][object]` names the dig table or the card list
  it uses (FIELD@0xa534, FIELD@0x9e69..0x9e70); the object's second, `G[0x14d836][object]`, is the gathering
  point's number of rolls (FIELD@0xa4c9).

### AMINIT2 (world areas)

Leader `GS[0x1210a]` (the name), capacity 100; 45 records, ids 1..71: 39 in the base (1..10, 21..23 and 31..56), 2 from
`$1$` (61, 62), 3 from `$3$` (66..68) and 1 from `$5$` (71); `$2$AMINIT2` and `$4$AMINIT2` write nothing (a bare exit).
The first write of a record is its name. The grid is seven arrays of 100 back to back, `G[0x14c963]` to `G[0x14cc1e]`,
after DRAWORN's and SETORN's `G[0x14c8ff]` [100]: AMINIT2 writes four of them, AMINIT the other three (below). Ten
areas, 1 to 10, are all named グアラクーナ城砦, as is area 56; 21 to 23 are all 水闘獣の針団.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x1210a]` | 1 |  | 45 | グアラクーナ城砦 / クミル村 / 遺跡発掘現場 | the name; SELSTAGE shows the name of the area in play (SELSTAGE@0x150b, @0x1dee) |
| `G[0x14c963]` | 1 |  | 45 | 14763..83886596, 34 distinct | the area's picture; an append's carries its layer in the top byte (`$1$` 0x1000172, `$5$` 0x5000004) (ALLMAP@0x1205, MOVERUIN@0x20d, SHOWALLMAP@0xee, @0x103) |
| `G[0x14ca2b]` | 1 |  | 45 | 1..4, 4 distinct 1×28, 2×4, 3×10, 4×3 | the kind: 1 a labyrinth, 2 a town, 3 the castle, 4 水闘獣の針団 (below; ALLMAP@0x187, @0xb67, @0xbb3, SELSTAGE@0x78e, @0x1354) |
| `G[0x14caf3]` | 1 |  | 45 | 150..1140, 36 distinct | the map x (ALLMAP@0x3d3, @0xd5e, @0x102a; MOVERUIN@0x150 …; SHOWALLMAP) |
| `G[0x14cb57]` | 1 |  | 45 | 150..2040, 39 distinct | the map y (ALLMAP@0x3e1, @0xd71, @0x1038; MOVERUIN@0x134 …; SHOWALLMAP) |

The kinds: kind 1 holds 22 areas of the base (31, 33..35, 37..43, 45..50 and 52..56) and the appends' six; kind 2
the four towns 32 クミル村, 36 リックベルの街, 44 王立森林の村 and 51 ファラ＝レアロス; kind 3 areas 1 to 10, kind 4
areas 21 to 23. What choosing an area does (ALLMAP@0xb67..0xbdc):

- **Kind 3, the castle**: ALLMAP keeps the mode in `G[0x2]` and sets mode 3, REIGN (ALLMAP@0xb67..0xbaf). Which of
  the ten is open moves with the story (AMINIT below); `G[0xb221]` keeps the castle's area (ALLMAP@0xc77..0xc93,
  @0xda7), and REIGN sets the area in play from it (REIGN@0x22).
- **Any other kind**: ALLMAP scrolls the map to the area (`label_1012`), sets the labyrinth in play `G[0xb228]` to
  the area's destination for kind 1 and to 0 otherwise (ALLMAP@0xbb3..0xbd7), and runs SELSTAGE (ALLMAP@0xbdc).
- **Kind 4**: SELSTAGE offers three choices: the first sets mode 7, STUDIO; the second sets `G[0xdeb8f]` to 0x21
  and mode 8, DEAL; the third copies the area's destination into the shop in play `G[0x6c60e9]` and sets mode 8
  (SELSTAGE@0x1354..0x13ee).

### AMINIT (the areas' state, on demand)

Before walking the chain, ALLMAP clears all but bit 0 of every area's state `G[0xb1bd][area]` (ALLMAP@0xee..0x120);
it then calls each chain slot's script (ALLMAP@0x123..0x158), and AMINIT clears them once more (AMINIT@0x0..0x32).
AMINIT then writes, area by area, the sort key, the destination, and state 3 (bits 0 and 1) where the area's story
flags hold. The base writes 39 sort keys, 26 destinations and 37 states; the appends' layers write only destinations and
states (`$1$` areas 61 and 62, `$3$` 66 to 68, `$5$` 71); `$2$AMINIT` and `$4$AMINIT` write nothing (a bare exit).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x14c9c7]` | 1 |  | 39 | 10 × id | the sort key: every base area, none of the appends' (ALLMAP@0xcab sorts the 100 by it) |
| `G[0x14ca8f]` | 1 |  | 32 | 2..80 | the destination: a labyrinth (a stage table's labyrinth id, "Stages and their maps") for a kind 1 area, the shop 2 for 21..23 (ALLMAP@0x217, @0xbc8, SELSTAGE@0x13cf) |
| `G[0x14cbbb]` | 1 |  | 1 | 1 | area 1 only (AMINIT@0x35); nothing reads it |

The destinations: 31→80, 33→3, 34→5, 35→6, 37→8, 38→9, 39→19, 40→11, 41→10, 42→12, 43→13, 45→14, 46→15, 47→16,
48→20, 49→21, 50→22, 51→23, 52→24, 53→25, 54→26, 55→27, 56→28; `$1$` 61→17, 62→18; `$3$` 66→29, 67→30, 68→32;
`$5$` 71→31; and 21..23→2. Area 51 is a town, and no reader takes a town's destination.

The state tests: castle area k is open while the story flag of its chapter is set and the next one is not (area 1
while flag 2503 is unset, area 2 from 2503 until 41, area 3 from 41 until 564, …: AMINIT@0x3a..0x1a3), so one is
open at a time. Most other tests also need story flag 2215 (`G[0x1c7d]`) unset: 18 of AMINIT's other 27, the three
of `$3$AMINIT` and both of `$1$AMINIT`.

On the map, ALLMAP lists the areas in the order of their sort keys: an area with a kind and bit 0 of its state, but a
castle or 水闘獣の針団 area (kind 3 or 4) only while it also has bit 1 (ALLMAP@0xca6..0xd4b). `G[0x14c834]` [100] holds the
list, `G[0x14c898]` its count and `G[0x14c899]` the selected entry (ALLMAP@0xb27, @0xb2e). On arrival, ALLMAP looks at
the areas with bit 1 and no bit 2: for a labyrinth, the first open stage whose labyrinth is the area's destination and
whose saved state has bit 1 becomes the labyrinth and the stage slot in play (`G[0xb228]`, `G[0xb229]`), and SCJUMP
looks for a scene in context 11 (`G[0x3f3d]` = 11); for a town, SCJUMP looks with both cells 0. Bit 2 is set when a
scene is queued (ALLMAP@0x15b..0x38f; SCJUMP in "Scenes, extras and progression"). `G[0xb1b9]` and `G[0xb1ba]` are the
map's scroll, clamped by ALLMAP@0xdce..0xe32; `label_1012` scrolls to the area's x − 0x280 and y − 0x168.

### DIINIT (dig tables: the drops of the gathering points)

Leader `G[0x5173bc]` (the first slot's threshold), capacity 2000 in rows of 10: id = 10 × table + slot, slots 0 to
9 (DIG reads `lookup-array-2d (array) table 0xa slot`). A table is (object kind − 31) × 100 + the object's first
payload (FIELD@0xa526..0xa542): 採取ポイント (kind 31) tables are 1 to 85, 発掘ポイント (kind 32) tables 101 to 185.
781 records in 170 tables, the same payloads for both kinds in each layer: the base 106 tables (payloads 1..53), `$1$`
18 (54..62), `$2$` 6 (63, 66, 67), `$3$` 28 (68..81), `$4$` 4 (64, 65) and `$5$` 8 (82..85). No table uses more than
six slots (0 to 5); the last slot of each has threshold 100. The grid is five arrays of 2000, `G[0x5173bc]` to
`G[0x519acb]`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x50eb9a]` † | 1 |  | 111 | 1..30, 14 distinct | not a dig array: the bits each layer sets in `item_source_bits` `G[0x50effa][item]` (below) |
| `G[0x5173bc]` | 1 |  | 781 | 5..100, 18 distinct | the slot's threshold: the slot drops when DIG's roll is below it (DIG@0x1ad..0x1c7) |
| `G[0x517b8c]` | 1 |  | 781 | 401..778, 111 distinct | the item the slot drops ("Items, skills and the battle"; DIG@0x6c..0xa6) |
| `G[0x51835c]` | 1 |  | 0 |  | neither written nor read |
| `G[0x518b2c]` | 1 |  | 3 | 1596..6752, 3 distinct 1596×1, 6751×1, 6752×1 | a story flag the slot needs (DIG@0x11b..0x154) |
| `G[0x5192fc]` | 1 |  | 0 |  | a story flag that bars the slot: never written (DIG@0x155..0x18e; SELSTAGE@0xabb) |

† The layout puts each layer's `bit-set` writes off the grid: they set bit 0 (an item 採取 can drop) or bit 1 (an
item 発掘 can drop) of `item_source_bits` `G[0x50effa + item]`, one cell for each item the layer's tables drop
(DIINIT@0x1289 …: 92 in the base, 61, 22, 41, 19 and 31 in the appends). Other tables set the other bits (ALINIT bit
2, EBINIT bit 3, SHINIT2 and `$5$STINIT2` bit 4); INFOIT draws an icon for each of bits 0 to 4
(INFOIT@0x153d..0x157f) and lists the alchemy results of bit 2 (INFOIT@0x1582).

How a gathering point drops (FIELD, then DIG):

- **On the field.** Using a gathering point adds the object's second payload and `G[0xa3528][118 − kind]` to the
  table's pending rolls `G[0x5b7e6][table]` (FIELD@0xa4c2..0xa555), and FIELD shows the count found.
- **After the field, DIG** walks the 200 tables. For each pending roll it tries the slots in order: a slot with an item
  passes when the item's level `G[0x5596e5][item]` is not above `G[0x93477][kind − 31]` ÷ 10, its required flag is
  set and its barring flag unset, and the next of twenty rolls `G[0x5697a]` (taken in turn) is below its threshold.
  The first slot that passes adds 1 to `G[0x6ff603][item]`, and no later slot is tried. DIG adds the table's rolls to
  `G[0x701543]`, runs REWARD with `G[0x701544]` = 1 if any were made, and clears the 200 counts
  (DIG@0x0..0xea, `label_eb`). SELSTAGE previews a stage's drops from the same arrays (SELSTAGE@0x9a1..0xb52).

### CDINIT2 (field cards)

Leader `G[0x514732]` (the type), capacity 200; 130 records, ids 1..156: 89 in the base (1..120), 4 from `$2$`
(82..85), 29 from `$3$` (86..148), 3 from `$4$` (149..151) and 5 from `$5$` (152..156); `$1$CDINIT2` writes nothing
(a bare exit). The first write of a record is its type. The arrays run from `G[0x514732]` to `G[0x517229]`; the
card list follows at `G[0x51722a]`. The card in play is `G[0x514731]`, which FIELD's draw sets (FIELD@0x9efa,
@0x9fda).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x514732]` | 1 |  | 130 | 2..6, 5 distinct 2×116, 3×3, 4×3, 5×7, 6×1 | the type: 2 an item (素材のカード, アイテムのカード …), 3 money, 4 recovery (癒しのカード), 5 a trap (罠のカード), 6 転送のカード; only 6 is tested (FIELD@0xa28a) |
| `G[0x5147fa]` | 3 |  | 0 |  | story flags the card needs: never written (FIELD@0xa788..0xa79a, `label_a766`) |
| `G[0x514a52]` | 3 |  | 0 |  | story flags that bar the card: never written (FIELD@0xa7e2..0xa7f4) |
| `G[0x514caa]` | 1 |  | 116 | 201..2926, 106 distinct | the item given: ADDITEM, after SHOWPOP in mode 1 (FIELD@0xa185..0xa1d9) |
| `G[0x514d72]` | 1 |  | 116 | 1..30, 3 distinct 1×102, 3×9, 30×5 | how many of it (FIELD@0xa1b2, @0xa1cd) |
| `G[0x514e3a]` | 1 |  | 0 |  | neither written nor read |
| `G[0x514f02]` | 1 |  | 3 | 100..5000, 3 distinct 100×1, 1000×1, 5000×1 | the least money given |
| `G[0x514fca]` | 1 |  | 3 | 500..10000, 3 distinct 500×1, 3000×1, 10000×1 | the most: money = least + a draw below (most − least), into `G[0xf8c39]` (FIELD@0xa1dc..0xa238) |
| `G[0x515092]` | 3 | 0..2 | 3 | 2..30, 3 distinct 2×3, 10×3, 30×3 | the least recovery of each of three values of the unit (below) |
| `G[0x5152ea]` | 3 | 0..2 | 3 | 5..50, 3 distinct 5×3, 20×3, 50×3 | the most recovery (FIELD@0xa009..0xa0a1) |
| `G[0x515542]` | 3 | 0..2 | 4 | 2..10, 4 distinct 2×3, 4×3, 5×1, 10×1 | the least damage to each of the three values |
| `G[0x51579a]` | 3 | 0..2 | 4 | 5..10, 2 distinct 5×4, 10×4 | the most damage (FIELD@0xa0a8..0xa140) |
| `G[0x5159f2]` | 30 | 8..10 | 3 | 1..1, 1 distinct 1×3 | conditions given, by column: ADDILL with the column and the cell (FIELD@0xa23b..0xa287); cards 16, 17 and 18 give conditions 8, 9 and 10 ("Items, skills and the battle") |
| `G[0x517162]` | 1 |  | 130 | 15122..15131, 10 distinct | the movie the draw plays (FIELD@0xa14d..0xa182) |
| `GS[0x1753e]` | 1 |  | 130 | 癒しのカード・小 / 癒しのカード・中 / 癒しのカード・大 | the name (FIELD@0xa45c) |
| `GS[0x17606]` | 1 |  | 130 | ステータスが回復した / ステータスが回復した / ステータスが回復した | the result line shown after it (FIELD@0xa476) |

An effect runs wherever its arrays are set, whatever the type. The three values of the unit are the cells FIELD keeps
at its local `0x80e9` (FIELD@0x9fe7); which of the unit's values they are is not decoded. For value k with a least
recovery, FIELD adds the least, and then, when the most is above the least, the least plus a draw below
(most − least) once more (FIELD@0xa01b..0xa0a1, as written); damage subtracts the same way (FIELD@0xa0ba..0xa140).
Type 6, 転送のカード (card 21), runs FIELD@0xa29f's branch, which sets `G[0x510005]` to 1, copies the unit's
`G[0x6f18a]` and `G[0x6f1bc]` into `G[0x510003]` and `G[0x510004]` and calls preloaded script slot 0x1f.

### CDINIT (a card object's card list, on demand)

A card object (kind 28 or 33) sets the list's selector `G[0x51722a]` to its first payload (FIELD@0x9e61..0x9e70),
clears the list (FIELD@0x9e7c) and calls each chain slot's script (FIELD@0x9e86..0x9ebb). CDINIT is a run of
branches, one per selector: each writes its slots, from slot 1 up. Its arrays are two, keyed by slot:

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x51722b]` | 3 | 0..2 | slots 1..23 | weights | the slot's base weight, its growth interval and its growth weight (FIELD@0x9f09..0x9f3d) |
| `G[0x517357]` | 1 |  | slots 1..23 | 1..156 | the card, a CDINIT2 id |

The selectors: the base writes 31 lists (1 to 23, 31 to 37 and 39), `$1$` 24 to 30, `$2$` 38, `$3$` 40 to 42 and 44 to
46, `$4$` 47 and `$5$` 43; no list is written twice, and a list has 1 to 23 slots. List 1, for one, is card 1
(癒しのカード・小) with base weight 100, interval 5 and growth 1 (CDINIT@0x0..0x22).

The draw (FIELD@0x9ec8..0x9fe4): a slot's weight is its base weight, plus the growth weight × (the stage's turn
`G[0xb236]` ÷ the interval) when the interval is not 0. A slot is kept when its weight is above 0 and its card's story
flags pass (`label_a766`), and FIELD draws one kept slot by weight; its card becomes the card in play.

### MIINIT (missions)

Leader `GS[0x125ca]` (the name), capacity 10000 in rows of 10: id = 10 × stage + slot. 340 records, ids 11..8025, on
103 stages: the base 228 (68 stages: 1, 2, 11..19, 41..43, …, 801), `$1$` 22 (9 stages: 20, 321..326, 341, 342), `$2$`
14 (6: 182, 365..368, 802), `$3$` 53 (14: 21..23, 561..564, 581..587), `$4$` 8 (85, 86) and `$5$` 15 (601..604); no
stage takes missions from two layers. Slots run 1 to 6 (103, 88, 80, 50, 16 and 3 missions); slot 0 is never written.
The arrays lie back to back from `G[0x156d98]`, after the stage arrays end at `G[0x156d97]`, to `G[0x1d0eb7]`;
BTRTN's `G[0x1d0eb8]` follows.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x125ca]` | 1 |  | 340 | 初回クリア / 占有１００％ / 全ての敵を撃破 | the name; a slot without one is no mission (CHECKMISSION@0x1d, AIM, SELSTAGE, STAGECLEAR@0x5cc, FIELD@0x10bd7) |
| `G[0x156d98]` | 1 |  | 340 | 1..5, 5 distinct 1×62, 2×253, 3×23, 4×1, 5×1 | a kind, never read: 1 on the 62 named 初回クリア, 3 on 23 (全ての敵を撃破 ×12, １５ターン以内に全ての敵を撃破 ×3, 『水棲獣ケウラ』を撃破 …), 2 on most others |
| `G[0x1594a8]` | 1 |  | 340 | 10..60, 6 distinct 10×103, 20×88, 30×80, 40×50, 50×16, 60×3 | the sort key, 10 × slot in every record (STAGECLEAR@0x58a, AIM@0x307: `sort-indices-by-key-sum`) |
| `G[0x15bbb8]` | 1 |  | 36 | 20..240, 12 distinct | the 女神力 reward: summed, then ADDDP (STAGECLEAR@0x33b..0x364, @0xb0c) |
| `G[0x15e2c8]` | 1 |  | 92 | 200..30000, 35 distinct | the お金 reward: summed into `G[0xf8c39]` (STAGECLEAR@0x367..0x390, @0xb04) |
| `G[0x1609d8]` | 1 |  | 212 | 202..2926, 87 distinct | the item reward: ADDITEM (STAGECLEAR@0x9f8..0xa60) |
| `G[0x1630e8]` | 1 |  | 212 | 1..10, 8 distinct | how many of it |
| `G[0x1657f8]`, `G[0x167f08]` | 1 |  | 0 |  | a plant reward and its count, for ADDPLANT: never written (STAGECLEAR@0xa66..0xace) |
| `G[0x16a618]` | 1 |  | 0 |  | a story flag the reward sets: never written (STAGECLEAR@0xad1..0xafc) |
| `G[0x16cd28]` | 1 |  | 65 | 1..1, 1 distinct 1×65 | the stage's clears needed, `G[0x25048][stage]` (CHECKMISSION@0x24a..0x26a): every 初回クリア |
| `G[0x16f438]` | 1 |  | 89 | 25..100, 4 distinct 25×1, 50×1, 75×1, 100×86 | the occupation needed, `G[0xc1d8][stage]` (CHECKMISSION@0x26b..0x28b): 占有１００％ … |
| `G[0x171b48]` | 1 |  | 6 | 15..25, 3 distinct 15×2, 20×2, 25×2 | the enemies to defeat on the stage, `G[0x25818][stage]` (CHECKMISSION@0x28c..0x2ac): 敵を通算１５体撃破 … |
| `G[0x174258]` | 1 |  | 0 |  | an item whose gains count as progress (ADDITEM@0x238..0x287): never written |
| `G[0x176968]` | 1 |  | 0 |  | the progress needed for it (CHECKMISSION@0x2ad..0x2d1): never written |
| `G[0x179078]` | 1 |  | 37 | 18..44, 9 distinct | an object kind whose use counts as progress (FIELD@0x9137..0x9186): 41 萎れた芽 ×11, 42 壊れた石碑 ×9, 43 壊れた像 ×11 … |
| `G[0x17b788]` | 1 |  | 37 | 1..11, 10 distinct | the progress needed for it (CHECKMISSION@0x2d2..0x2f6) |
| `G[0x17de98]` | 1 |  | 1 | 1..1, 1 distinct 1×1 | 1: achieved when every other mission of the stage is; mission 1015 (stage 101's ミッションコンプリート) only (CHECKMISSION@0x59..0x92, FIELD@0x10b96..0x10cb3) |
| `G[0x1805a8]` | 2 | 0 | 142 | 8105..8319, 142 distinct | story flags the mission needs to be achieved (CHECKMISSION@0x2f7..0x35b): 全ての敵を撃破, 全ての『女神カード』を回収 … |
| `G[0x1853c8]` | 2 |  | 0 |  | story flags that bar it: never written (CHECKMISSION@0x35c..0x395) |
| `G[0x18a1e8]`, `G[0x1a2888]` | 10 |  | 0 |  | units the mission needs to open (bits 0 and 1 of `G[0x724e8][unit]`) and a minimum of each one's `G[0x7254c][unit]`: never written (CHECKMISSION@0x109..0x193) |
| `G[0x1baf28]` | 1 |  | 0 |  | an item to own, `G[0x8cebb][item]` > 0, to open: never written (CHECKMISSION@0x99..0xd0) |
| `G[0x1bd638]` | 1 |  | 0 |  | a plant to own, `G[0xa3140][plant]` > 0, to open: never written (CHECKMISSION@0xd1..0x108) |
| `G[0x1bfd48]` | 1 |  | 0 |  | neither written nor read |
| `G[0x1c2458]`, `G[0x1c9988]` | 3 |  | 0 |  | story flags it needs, and ones that bar it, to open: never written (CHECKMISSION@0x197..0x236) |

A mission's state is `mission_states` `G[0x5cd88][mission]`: bit 0 open, bit 1 achieved, bit 16 paid; its progress
`G[0x5f498][mission]`. CHECKMISSION runs over the ten slots of the stage in play (CHECKMISSION@0x0..0x98): a mission
not yet open is opened (bit 0) when its opening conditions all pass, and none are written, so every mission opens;
an open mission not yet achieved, other than a 1015-like one, is achieved (bit 1) when every completion condition
passes: the clears, the occupation, the defeats, the two progress counts and the flags, each 0 when unused
(`label_24a`). FIELD, ADDITEM, AIM and SELSTAGE call it (FIELD@0x9117, @0x10bab, ADDITEM@0x218). The progress grows
by 1 for each object of the counted kind used (FIELD@0x9137..0x9186) and by the count of the counted item gained
(ADDITEM@0x238..0x287). The stage's counters: `G[0x25048][stage]` gains 1 when the field ends with `stage_result`
1 (FIELD@0x10ae5..0x10b01), `G[0xc1d8][stage]` takes the field's occupation `G[0x56d7a]` unless it is already 100
(FIELD@0x10ac4..0x10ae0), and `G[0x25818][stage]` gains 1 for each unit defeated whose `G[0x6f158][unit]` is 1,
the enemies by the missions' names (FIELD@0xaea1..0xaec4). When every
named mission of the stage but a 1015-like one is achieved, FIELD sets `G[0xbdf0][stage]` and then achieves the
1015-like one (FIELD@0x10b96..0x10cb3).

STAGECLEAR pays each achieved, unpaid mission in the order of its sort key: it sums the 女神力 and お金 rewards, sets
bit 16, gives the item (ADDITEM, after SHOWPOP in mode 1) and the plant (ADDPLANT), and sets the story flag; then it
puts the money in `G[0xf8c39]` and the 女神力 in `G[0xf8c43]` and runs ADDDP (STAGECLEAR@0x2f2..0x41a,
@0x9a7..0xb11).

### What is saved

None of the six tables is saved: their arrays and strings lie above the saved prefix, and they are rebuilt at boot
(AMINIT2, DIINIT, CDINIT2, MIINIT) or on each use (AMINIT, CDINIT). The cells copied from them are not saved either:
the map's list `G[0x14c834]`, `G[0x14c898]` and `G[0x14c899]`, the card in play `G[0x514731]`, the list's selector
`G[0x51722a]` and `item_source_bits` `G[0x50effa]` lie above it.

Saved, all below `G[0xf7ff0]` (none in the shared profile):

- **The world map**: the area states `G[0xb1bd]` [100] (bit 0 once open, bit 1 open now, bit 2 its arrival scene
  played), the area in play `G[0xb1bc]` (SCJUMP tests it), the castle's area `G[0xb221]` and the scroll `G[0xb1b9]`,
  `G[0xb1ba]`. A load keeps the states; ALLMAP's next walk of the chain clears all but bit 0 and opens them anew.
- **Digging**: the pending rolls `G[0x5b7e6]` [200], which DIG clears after each field.
- **Missions**: `mission_states` `G[0x5cd88]` [10000] and the progress `G[0x5f498]` [10000], by mission id; the
  stage's counters `G[0x25048]`, `G[0xc1d8]` and `G[0x25818]` and its all-achieved flag `G[0xbdf0]`, by stage.

## What is not decoded

**Scenes, extras and progression**

- **Objective bit 1.** SETFATE sets bit 1 of `objective_states` from `objective_bit1_required_flags` before it tries bit
  2, so an objective takes bit 1 or bit 2, not both (`SETFATE@0x184`..`0x1c2`, `@0x25b`..`0x299`); INFOFA stamps the two
  with pictures of their own (`INFOFA@0x10f2`..`0x115a`). 65 objectives have a bit-1 flag, eight flags in all, flag 2214
  for 47 of them, 7015 for 7 and 1594 for 4. Whether bit 1 means failed or closed is not decoded: what scene 2214 is,
  and the two stamps' pictures, would tell.
- **`G[0x708024]`.** Set by GAMESTART while it applies a carry-over (`GAMESTART@0x874`, 0 at `@0xe23`), by FELLOW
  (`@0x4772`, 0 at `@0x4824`), DEBUGFIELD and DEBUGREIGN (`@0x0`); while set the scene pass marks nothing seen. Its many
  other readers (ADDITEM, ADDPLANT, ADDSKILL, ALCHEMY, BTL, CALCCC …) are not traced, so it stays unnamed; it looks like
  a "do not record" switch, unconfirmed.
- **`G[0x3]`.** REIGN sets it to `system_mode` before it plays a facility's scene (`REIGN@0xfde`..`0x1011`), beside
  `system_base_mode`; its readers are not traced. `system_base_mode`'s readers are not traced either (its confidence is
  medium).
- **`G[0xe9792 + id]`.** INFOBA loads one cell a topic from the shared profile (`INFOBA@0x80e`); no other script names
  the cell. What writes it is not found (perhaps a store through a computed pointer).
- **`G[0xa40e2 + c]`.** A profile opens only once this character cell, loaded from the shared profile, is set
  (`INFO@0x75e`..`0x79f`). It is the characters' (People's) to name.
- **`G[0x8ca64]`.** READY copies it into flag 8007 and counts its changes in flag 8008 (`READY@0x0`..`0x56`); ADDPROG
  adds to it (`ADDPROG@0x5`), and ALLMAP, GAMECLEAR, DEBUGADV and six replay scripts touch it. Not named here: it is
  whoever owns ADDPROG's.
- **`scene_marks` and REIGN's local 0x304.** REIGN draws column 0's character face through `G[0xd9d6e + 1000 + c]` and
  `G[0x14a509 + c]`, and column 1's icon from texture 0x49, for the scene in its local 0x304 (`REIGN@0x2e6c`..`0x2f74`).
  Where REIGN fills the local from (a facility's or character's SCJUMP slot, presumably) is not traced; the two face
  cells are People's or the castle's.
- **`scene_offer_contexts`.** No script reads it. For 1122 of the 1151 pairs of a rule and its scene it names the rule's
  context; the other 29 (11 of them context-7 rules naming 9) are not explained.
- **`G[0xfddc9]`**, SCINIT's third array, is neither written nor read. **`music_titles`** `GS[0x3628]` is written but
  read by no script: MMODE draws pictures only.
- **46 SCINIT scenes** are offered by no rule of any layer (773, 2124, 2125, 2592, 2681, 3348, 4078, 4102 …); whether
  another script sets `current_scene_id` to them (as STAGERAID does, `@0x336`) is not checked.
- **Option control 6.** CONFIG1 branches on `option_item_controls` 1 to 6 (`CONFIG1@0x147a`..`0x17f7`), but no item has
  6, so what kind 6 draws is not decoded. Page 31's items (CONFIGCV's) have no control.
- **`config_open_tab`** `G[0x12721e]` sits just before OPINIT1's leader and is named from its readers (medium).
- **`scene_run_mode`'s overlay.** In a run mode the over-screen pass lays the picture `G[0x708ada]` or a grey screen
  over the walker's screen (`SYSTEM4@0x38d`..`0x3c4`); what sets `G[0x708ada]` is not traced. TITLE's debug start takes
  `scene_over_screen` from `G[0xf8c52]` (`TITLE@0x721`), also unnamed.
- **`carry_over_data_stored`** `G[0xa9be]`: GAMESTART also sets it to 0 under a condition on its locals
  (`GAMESTART@0x0`..`0x5c`), not decoded; and what `game_cleared_bits` bits other than 0 mean, if any are used, is not
  checked.
- **`scjump_character_scenes`** (medium): the slots are matched against REIGN's character list `G[0x934c5]`
  (`REIGN@0x4fb`..`0x56b`); that a slot is a unit id is likely but not checked against People's tables, so
  `room_guide.character` and `character_profile.line_characters` carry no `[table.refs]` to `unit` yet.

**People**

- **EBINIT's voice columns.** 34 of `unit_voices`' 40 columns are written; the readers' column choices are listed (FIELD
  0, 2, 10..12; BTL 13..28; SHOWGROW 29, 30; REIGN 33 and computed; REWARD computed), but what each column is said for
  (an attack, a hit, a level-up …) is not read.
- **`unit_boss_classes`' values.** 1 is the named story enemies; what 2 (25 units), 3 (two) and −1 (four) mean, and
  the bonus table `G[0x6d2cda]` CALCDMG@0x969 adds from, are not decoded (low).
- **The low-confidence EBINIT fields.** `unit_wide_picture_flags` (BTL's eight reads), `unit_dependent_kinds` and
  `unit_dependent_owners` (the other path COMMITGROW@0x39 takes), `unit_sortie_links` (STAGEREADY@0xa1f tests for 8
  while EBINIT writes 10; its other 71 sites are not read), `unit_field_object_types` (what object type 7 is, "Stages
  and their maps"), `unit_cut_in_columns` (BTL's local table at `local 0xff7`) and `unit_sounds` (what FIELD does with
  locals `0x819d`, `0x819e`).
- **Stat growth's unit.** `unit_stat_growth` as hundredths a level is Kamidori's reading; ADDEXP@0x267 and SETEN@0x321
  are not read through.
- **`unit_ranks` and INIT2's Ｃ … ＵＲ.** INIT2 writes Ｃ, ＵＣ, Ｒ, ＳＲ, ＵＲ at `GS[0x1f5a6]` … (`INIT2@0x82`..), five labels
  for five ranks, but no listing reads `GS[0x1f5a6]` by index, so the labels are not tied to `unit_ranks`.
- **Unread grid cells.** `G[0x5294fc]`, `G[0x5311fc]`, `G[0x5315e4]` and `G[0x53c994]` (EBINIT's grid, 1,000 each) are
  neither written nor read by lookup. `G[0x53f48c]` `[1000][5]` and `G[0x540814]` `[1000][10]` are read (COMMITBTL) but
  never written. The single cells `G[0x519acc]`, `G[0x519ad1]`, `G[0x519ae1]` and `G[0x519ae9]` below the voices
  (CALCOUTFIT, CALCREVISE, FELLOW, CALCARM, DRAWTOOLTIP) are not EBINIT's and are not named here.
- **The unit remap `G[0xd9d6e]`.** BTL@0x1eab (`G[0xd9d6e + 1000 + unit]`), DRAWCHP@0x1057 and SELACT@0xdaf take a unit
  through it before reading its pictures or Live2D model; who writes it is not read.
- **Five Live2D models with no unit.** SETL2DMOC has branches for BM143A, BM165A, BM327A, BM704A and BM707A, which no
  `unit_live2d_models` cell names; whether a script writes them at run time is not read.
- **`unit_ct_pictures`.** What the CT pictures are on screen (DRAWCHP, REIGN, SELACT, SELBOMB) is not read; the array
  lies on CNINIT's grid and `$4$EBINIT` writes it for speaker 94, so its key may be the speaker id.
- **The degrees' cost limit.** `degree_cost_limits` and `G[0x56d6b]`, which CALCDR and CALCOCC write from it, are not
  read through (low); `G[0xb226]`, which gates CALCDR's update, is not named.
- **`degree_names`.** No listing reads `GS[0x1e52a]` by index; CCINIT's fifteen event titles for フィア take fourteen of
  its names, with 慈愛を想う女神 where DGINIT has 使徒と同期した女神.
- **The gates of the shared-profile flags.** `speaker_named_flags` is set only while `G[0x708024]`, `G[0x708ad6]`,
  `G[0x708ad7]` and `G[0x708ad8]` are 0, and `skill_known_flags` while `G[0x708024]` and `G[0x708ad8]` are; those cells,
  and `G[0x4fda]` in the male-voice test, are not named. Where `unit_seen_flags` is set is not read.
- **CCINIT's event jump.** The event rules test bit 1 with `jcc (local-int 0x1) label_5b7a 0xffffffff` (CCINIT@0x734),
  the target and the fall-through swapped against the usual form; the reading (the rule needs bit 1) follows
  Kamidori's same rule, not a read of the handler.
- **The history pictures' column.** HISTORY's choice (column 1 for name forms 4 and 5) assumes `find-text-history-value`
  returns metadata 3 in `local 0x98` (HISTORY@0x143c); the op's outputs are not checked against the engine (med).
- **The roster and the join lists.** `roster_unit_ids`, `roster_flags` (low) and the join lists' `G[0x546de7]` and
  `G[0x546def]` (UNITECH@0x4c..0x5f) are not decoded beyond CALCCC's and UNITECH's use.
- **`G[0x56942]`**, the level the auto-level step compares a unit's start level with (SETEN@0x1d8), is not named.

**Items, skills and the battle**

- ITINIT `G[0x56df05]`, `G[0x5bd0a5]`, `G[0x5c1ec5]`: read, never written (SETARMSTATE@0x1d0 tests `G[0x56df05 + item]`
  against bit `G[0x52a0b4 + unit]`; USEITEM@0x364..0x39a adds a random spread of `G[0x5bd0a5]` to the recovery; no
  reader of `G[0x5c1ec5]`). Left unnamed.
- ITINIT `G[0x5b9225]`, SKINIT `G[0x6d5fa2]`, OFINIT `G[0x6f1f07]`, ILINIT `G[0x6dac66]`: all add to one bonus beside
  the stat row (`G[0x519af6]` from CALCARM@0x2e; the unit's `G[0x62a84 + unit]` from CALCREVISE@0x729, @0xb8e). Named as
  an extra bonus, "likely the critical rate" (med): what `G[0x62a84]` does in CALCDMG is not read.
- ITINIT `G[0x56eea5]` (4 on 12 revealing outfits) against the unit's `G[0x52a49c + unit]` (SETARMSTATE@0x20d): the
  mask's meaning (female-only by one item's line) is not confirmed.
- ITINIT `G[0x5befe5]` column 2: never written; column 0 is read by SHOP through a local column (SHOP@0x755, @0x1083),
  so "price" is by its values (ten or five times column 1).
- ITINIT `G[0x570de5]`: 26 items have level −5 and 8 have −1; what a negative level does in USEITEM@0x55c and
  CALCDMG@0x1438 is not read.
- ADDITEM's `G[0x8edfb + item]` (set to 1; FIELD, ALCHEMY, REWARD, GAMECLEAR, GAMESTART) and `G[0x90d3b + item]`
  (ALCHEMY 8 reads, DRAWTOOLTIP, CALCREVISE; GAMESTART reloads it) and the book's `G[0xe7852 + item]` (INFOIT@0x8d8
  loads it from the shared profile; nothing found storing it): unnamed. `G[0x90d3b]` is likely the item's growth level
  (CALCARM's `G[0x519ae0]`), for "The castle, alchemy and the shops".
- AFINIT `G[0x6f2413]` (14761, 14762 on 消費 and 成長): no reader. AFINIT `G[0x6f23eb]`: bits 5, 6 (weapons) and 14 (重装)
  besides each slot's bit `4 × slot`; what they block is not read. `G[0x6f23c3]` as icon frames is by value (med).
- INIT2's `rarity_labels` `GS[0x1f5a6]`..`GS[0x1f5aa]` and `item_book_tab_names` `GS[0x1f5b1]`: no reader by these bases
  was found (low/med); a reader may index them through a local base.
- SKINIT undecoded fields (unnamed): `G[0x6cafda]` (2..5 on 5 skills; BTL@0x5a6, FIELD@0x6b45, CALCSCOPE), `G[0x6cb3c2]`
  (1..8 on 189 attacks, grouped by look: 炎槍, 電磁, 闇; RTN_M051..M057, BTRTN, CALCBTPARAM, SELBOMB, SETMVWORK),
  `G[0x6ca03a]` (one bit 2^17..2^26 on 33 skills; CALCSCOPE@0x514), `G[0x6d7afa]` column 0 (−1 on the 援護防御 skills and
  お助けメイド, 2 on 女神援護; BTL@0x214, CALCDMG@0x3ac), `G[0x6d8a9a]` (two numbers 1..56 on 18 skills; BTL@0x72a,
  CALCSCOPE@0x1c3), `G[0x6d9652]` (passed to WARPU, FIELD@0x34d8), `G[0x6d9e22]` (FIELD@0x7e00), `G[0x6da20a]` (1 on 15
  area skills, FIELD@0x7a0e).
- SKINIT named with low or med confidence: `skill_transfer_targets` (FIELD@0x4b6a's cases 1 and 2 only), `skill_chances`
  (a percent drawn as 100 when 0), `skill_costs` (checked against `G[0x624e3]`, whose meaning is B's),
  `skill_area_targets` (1 and 2 not told apart), `skill_capture_families` (SCJUMP's test only).
- SKINIT `G[0x6c7d12]`: ADDSKILL writes such a skill into column 3 of `G[0x71fd4 + 4 × k]` for the unit's entries; what
  those entries are (100 of them, `G[0x71d7c + k]` the unit, bits 0 and 1 of `G[0x72164 + k]`) is not read here.
- ILINIT `G[0x6da68a]` (5 a level on most, −1 on nine): read as the turns by ADDILLSUB@0x179 only (med). `G[0x6da630]`:
  what `G[0x52a884 + G[0x61fc6 + unit]]` marks (likely bosses) is B's. `G[0x6da64e]`: what `G[0x6fda6]` RECOVER copies
  back is not read.
- LKINIT `G[0x707f64]` (5 on 雷結陣 only) and the sum `G[0x93486]` COUNTLINK builds from it: who reads the sum is not
  traced. The grid `G[0xa2054 + 38 × row + column]` COUNTLINK matches is "The castle, alchemy and the shops"' to name.
- BTANINIT2 `G[0x6f4b90]` part times and `G[0x6f6300]` length: read as times by BTL's clock comparisons (med).
  BTANINIT's part cells `G[0x6f66e8]`..`G[0x6f6748]` (what each holds: picture, frame, size, offsets) are not decoded;
  231 cases.
- RTINIT: the step tests MVRTN@0x1c5 and BTRTN@0x243 read (`G[0x2265ea]`, `G[0x23293a]`, `G[0x25732a]`, `G[0x27bd1a]`,
  `G[0x2b8daa]`; `G[0x34b56a]`, `G[0x3578ba]`, `G[0x37c2aa]`, `G[0x3a0c9a]`, `G[0x3ddd2a]`) are not decoded, nor what
  each provider RTN_M001..RTN_M072 and RTN_B001..RTN_B006 does with the three parameters. Who writes the unit's routine
  `G[0x70382 + 3 × unit + phase]` (EBINIT or the stage data) is B's or E1's.

**The castle, alchemy and the shops**

- **DPINIT's arrays have no reader.** None of `G[0x707d79]`, `GS[0x1fb96]` or `GS[0x1fbfa]` is read by its base in any
  script: no listing names any of the three bases (DPINIT writes base + id, so not even DPINIT does). The names match
  PLINIT's kinds (1 工房 for アヴァロの工房's kind 1, 3 商店 for the shop's 3), so the keying by kind is inferred.
  `G[0x707d79]` holds 91, 92, 93, 94, 95, 93 on kinds 1..6; what the numbers are is unknown (a reader through a
  pointer, or text ids, are guesses).
- **PLINIT `G[0x704089]`, the grade.** 1..4 on 59 facilities; INFOPL draws four marks filled up to it
  (`INFOPL@0x1062`..`0x108c`) and DRAWPLANTTIP reads it (`@0x203`). The label drawn beside the marks was not traced.
- **PLINIT `G[0x705ca9]` and COUNTLINK's `G[0xdeb91]`.** Never written; COUNTLINK sums it like the other bonuses
  (`COUNTLINK@0xeb`..`0xf9`). Besides COUNTLINK only GAMECLEAR stores `G[0xdeb91]` in the shared profile
  (`GAMECLEAR@0x12ce`) and GAMESTART loads it back (`GAMESTART@0xbcd`), beside `G[0xdeb90]` and `G[0xdeb92]`.
- **PLINIT `G[0x7071c1]`, a story flag per facility.** Never written; SETGARDEN would set flag `G[0x13d7 + value - 1]`
  to whether the facility is placed (`SETGARDEN@0x2b6`..`0x2e7`) and GAMESTART reads it (`@0xb07`..). That it is a flag
  number is read from the indexing, untested by any data.
- **ALINIT `G[0x6baf26]`.** 10..57830 on every recipe; no script reads it. A price or a sort key would fit the values;
  nothing shows which.
- **ALINIT's counter gate.** `G[0x6bbec6]` (a counter's id), `G[0x6bc2ae]` (its least value) and `G[0x6bc696]` (a
  chance) are never written; which counter the id selects in `CHECKRECIPE@0x5c`..`0xd8` was not decoded.
- **IMINIT `G[0x6a47c5]`.** A value a level on 17 base items; CALCARM adds it to `G[0x5b9225 + item]` into
  `G[0x519af6]` (`CALCARM@0xff`..`0x111`), and CALCREVISE@0x4c2 and DRAWTOOLTIP@0x319 read it. What ITINIT's
  `G[0x5b9225]` is belongs to "Items, skills and the battle".
- **IMINIT's unwritten arrays.** `G[0x5d7685]` [80], `G[0x6b8045]` and `G[0x6b8fe5]` are never written; the
  strengthen-into branch of ALCHEMY (`@0xe64`..`0xeec`) has no data as the game ships.
- **WDINIT `G[0x14cdaf]`.** 1, 4, 5 or 8 on every ornament; no script reads it. "Frame rows" is a guess from its place
  after the frame columns.
- **CTINIT's kind 1.** REIGN numbers every non-zero cell as a slot and tests only 2 and 3 (`REIGN@0x1c5d`..`0x1cfd`,
  `@0x1e63`, `@0x20c2`); what a kind 1 cell is beyond "a castle cell where nothing stands" is not established.
- **CTINIT `G[0x7038d7]` as unit ids.** The values (up to 50; 25 and 26 from the appends) index `G[0x93529]`, the slot
  REIGN keeps per spot (`REIGN@0x2100`..`0x2117`), and REIGN reads `G[0x93529 + unit]` for each unit of `G[0x934c5]`
  (`@0x1ee7`..`0x1f1d`). That the value is a unit id rests on those two reads only.
- **`G[0xa2053]`, the view's top.** REIGN lowers it to a new region's y − 100 (`REIGN@0x1d81`..`0x1d96`); INIT sets
  it to 0x294 (`INIT@0x19`) and PLANTMENU subtracts it from a y (`PLANTMENU@0x331`), which fits a scroll offset.
- **`G[0x9346c]` bit 0.** REIGN tests it with the ground flag (`REIGN@0x1384`, `@0x19a5`); not decoded.
- **CLOSE's tests.** It sets flags 8263..8266 (`G[0x341d]`..`G[0x3420]`) for each of `G[0xba5c]`, `G[0xbaa9]`,
  `G[0xbaaa]` and `G[0xbad4]` that is 0, once flag 281 is set (`CLOSE@0x4`..`0x5e`). What the four cells are, and what
  reads flags 8263..8266, was not looked for.

**Paths not followed**

- **GAMESTART's carry-over.** GAMESTART loads recipe, facility and seen cells from the shared profile
  (`GAMESTART@0xa63`..`0xb3f`); the condition it does so under (a new game, a cleared game) was not checked.
- **The layouts.** `G[0x935f2]` is taken as 100 layouts of 600 slots: 100 from the spacing of `G[0x9358e]` (100 cells
  before `G[0x935f2]`) and 600 from the stride SETGARDEN uses; 100 × 600 ends at `G[0xa2051]`, just before
  `G[0xa2053]`. How many layouts the game offers, and SELPLANT's placing and switching, were not decoded.
- **SHOP's keeper.** SHOP puts `G[0x6c61b2]` in `G[0xf8c44]` and reads `G[0x52a49c]` and `G[0x14acdc]` by it
  (`SHOP@0x121b`..`0x125c`); CHECKFIT reads the same `G[0x52a49c]` by unit as the sex. That characters and units share
  ids there is implied, not checked; the two arrays are group B's.
- **DECIDEDRILL** is only known to be the confirmation REACH asks before a drill; its listing was not decoded.
- **`$3$AGENCY`**, kind 7's script (ホカモンセンター), was not read.
- **SELSTAGE's `G[0x14ca8f + G[0xb1bc]]`**, which sets `shop_in_play` (`SELSTAGE@0x13d6`), belongs to "Stages and
  their maps".

**Stages and their maps**

- STINIT2's `G[0x155628]` (`stage_select_numbers`, 1..80, 130 stages): SELSTAGE@0x1be5 draws it in two digits beside a
  label that is a picture (texture `local 0x7e0a`, SELSTAGE@0x1bbf), so whether it is the recommended level, as
  Kamidori's, is not read. Done means the label read from the sheet, or a reader that compares it with a level.
- STINIT2's `G[0x1565c8]` and STINIT's second point group (`G[0x14e060]`..`G[0x14e0f5]`): the points are found under
  a cell only when the flag is set (FIELD@0x3268..0x32fd, `G[0x5863b][point]` & 3 = 1) and read at FIELD@0x4810,
  `@0x5c64`..`0x5da0`, `@0x5ebf`, `@0xe834`; SETSTAGE@0x184 also sets `G[0x510911]` to 0x28 for the flag (else 0x31),
  and FIELD@0x66b calls label_de0a. What a point does, `G[0x14e074]` (read at FIELD@0x1182, never written),
  `G[0x14e088]` (a point skipped while it exceeds `G[0xa40e1]`, FIELD@0x5cd6) and `G[0x510911]` are not decoded.
- STINIT's object parameters `G[0x14d804]` and `G[0x14d836]` for kinds other than mode-1 owners and 転移門 (271 and
  25 distinct values): FIELD@0x9850..0xa6xx, CHECKOBJ@0x28c..0x3d5 (kinds 7 and 8, `G[0x71836]`) and RTN_M004 …
  RTN_M030 read them. In particular whether a 採取 / 発掘 point's parameter names a DIINIT dig table, as Kamidori's
  (`dig_table` ref on `stage_object.type_id`), was not checked; no ref is declared.
- STINIT's enemy `G[0x14dd04]` (1 in 44 slots of 15 stages): only SELSTAGE@0x2335 reads it. `G[0x14dd22]` 2 against 1
  (6 slots): FIELD@0xb24 treats both alike; Kamidori draws a spawn by this weight, amayui's spawn draw was not traced.
- STINIT's `G[0x14d71a]` (0 in every stage) has no reader, `G[0x14d727]` (0 in every stage) is tested by FIELD@0x10d6
  and ORGANIZE@0xc1e only, and `G[0x14e0f6]` (0 in 48 stages) goes to `G[0xf8c44]` (AIM@0x36), not read further here.
  `G[0x14d71c]` = 2 in one stage, with `G[0x14d71b]` 0, is skipped by FIELD@0xcfdb.
- STINIT's victory `−2`: the unit field `G[0x52a884]` (> 0 for the units to defeat) is likely EBINIT's boss flag, as
  Kamidori's; the People group should confirm.
- LAINIT: `G[0x510d23]` (33 kinds; SETROOM@0x3e5, DRAWMAP@0x4ac, DRAWMINIMAP@0x996), `G[0x510d4b]` (7 kinds; DRAWMAP
  compares a cell's with its neighbours'), `G[0x510d9b]` (2..7; CALCSUPPORT@0x2f.., DRAWMINIMAP@0x234.., STATUS@0xf70)
  and `G[0x510e63]` (19777..19784; FIELD@0x8db9, `@0x8df1`) are not decoded; nor what terrain layers 1 and 2 tell
  apart (MVSEEK, BTL@0x15f, FIELD@0x795..).
- OBINIT: `G[0x511148]` (1 or 2; 2 for 転移門 and the doors; FIELD@0x9251 returns when it has bit 1 and `G[0xb224]`
  bit 2), `G[0x511bd4]` (15122..19857; FIELD@0x98ee..0xa59a), the columns of `G[0x5115f8]` (CALCBTPARAM@0x7f0..0x877)
  and whether `G[0x511b0c]` are pictures (FIELD@0xcb41 picks one into `local 0x819b`) are not decoded.
- LAINIT's skill 40 (進行不可) and 11 (hidden terrain), and OBINIT's 46, 51 and 52: the skill ids are as the texts name
  them where they do (『開錠』, 『鍛梁師』); the Items, skills and the battle group's SKINIT names should confirm.
- `G[0x25c00]` [1000][100] (`stage_hidden_cells_found`): which coordinate is the row and which the bit
  (MVSEEK@0x589, DRAWOBJ@0x2ec) is not settled.
- The stage chains: only their dispatch (by labyrinth and floor) and the calls and stage cells they touch are
  described; what each floor's events do is the scenario's and is not decoded.
- `G[0xb238]` (`stage_availability_bits`): CHECKSTAGE@0x4a, `@0x56` set bits 0 and 1; which condition gives which bit
  is from the earlier read of CHECKSTAGE, not re-traced for this write-up.

**The field, digging, cards, missions and the world map**

- **World areas.** `G[0x14cbbb]` (the grid's seventh array): AMINIT@0x35 writes 1 for area 1, and no script reads it.
  The picture ids' top byte carries the append layer (`$1$` 0x1000172 …); the archive and file names they resolve
  to (MI….AGF) were not checked against the asset index.
- **The map's other arrays.** `G[0x14c89a]`, `G[0x14c8fe]` and `G[0x14c8ff]` [100], between ALLMAP's list and the
  area grid, are DRAWORN's and SETORN's (also FELLOW@0x4a18, MOVERUIN@0x5f3, SHOWALLMAP@0x537); not decoded.
- **Kind 4's menu.** SELSTAGE's second choice sets `G[0xdeb8f]` = 0x21 before mode 8, DEAL; the third uses the area's
  destination as the shop (SELSTAGE@0x1397..0x13ee). What 0x21 selects is for the shops' part.
- **Arrival.** ALLMAP@0x15b..0x38f (the stage it picks from `G[0x1561e0]`, `G[0x14e4e0]`, `G[0xb238]`, and the
  SCJUMP context 11) was read once; the stage arrays are the stages' part, and the rules SCJUMP runs are not traced.
- **Digging.** `G[0x51835c]` [200][10] is neither written nor read. Not decoded: the bonus `G[0xa3528][118 − kind]`
  added to a point's rolls (FIELD@0xa4d0), the level `G[0x93477][kind − 31]` the item level is checked against
  (DIG@0xf0..0x10c; COUNTLINK writes it), what fills the twenty rolls `G[0x5697a]`, and how REWARD uses
  `G[0x6ff603]`, `G[0x701543]` and `G[0x701544]`.
- **Cards.** Which three of the unit's values FIELD keeps at its local `0x80e9` (FIELD@0x9fe7) is not decoded, so the
  recovery and damage columns are unnamed. As written, a recovery or damage with a most above the least applies the
  least twice plus the draw (FIELD@0xa01b..0xa0a1); not checked in a run. Type 6's branch (FIELD@0xa29f..) sets
  `G[0x510005]`, `G[0x510003]`, `G[0x510004]` and calls preloaded slot 0x1f; what it does to the unit (転送のカード,
  転移したようだ) is not traced. The movie's playback (FIELD's `label_f849`, `label_f77a`) was not followed, so
  `card_movie_ids` is med.
- **Card lists.** The 47 lists' slots (cards and weights) are not tabulated in the doc, only their selectors and
  sizes; the draw's exact walk (FIELD@0x9ec8..0x9fe4) was read once.
- **Missions.** `mission_kinds` `G[0x156d98]` is never read; its values follow the missions' names only loosely (1 on
  初回クリア, 3 mostly on battle goals). `G[0x1bfd48]` [10000] is neither written nor read. The opening conditions are
  never written; `mission_open_required_units` and `mission_open_unit_minimums` test `G[0x724e8][id]` bits 0 and 1
  and `G[0x7254c][id]` (UNITECH, CCINIT, ADDEXP use them): which unit table and which value is the people's part, so
  both are low. `G[0x56d7a]` (the field's occupation) and `G[0x6f158][unit]` (the side counted by
  `stage_defeat_counts`) are not decoded; what a clear is, `stage_result` 1, is the registry's. AIM's and
  SELSTAGE's mission displays were not read beyond their reads of the arrays.
- **Stage-indexed arrays.** `stage_clear_counts` `G[0x25048]`, `stage_defeat_counts` `G[0x25818]`, `stage_occupation`
  `G[0xc1d8]` and `stage_missions_achieved` `G[0xbdf0]` are typed int[1000] from the mission ids (10 a stage in
  10000); `G[0x25430]`, between the first two, is not looked at. SETLAND's and RESETLAND's use of `G[0xbdf0]` is not
  traced.
- **Cross-part references not declared.** A field object's first payload names a dig table ((kind − 31) × 100 +
  payload, kinds 31 and 32) or a card list (kinds 28 and 33): a reference from the stages' object table, if it keeps
  the payload as a field. `world_area_destinations` names a labyrinth (the stages' labyrinth ids, `GS[0x1216e]`);
  `mission_reward_plant_ids` and `mission_open_required_plants` name ADDPLANT's plants; `card_condition_levels`'
  columns are condition ids. No [[table.refs]] are given for them.
