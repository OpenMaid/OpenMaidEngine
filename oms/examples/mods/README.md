# Example mods (mod loader gates 2, 4, 5 and 6)

Three Himegari mods that patch `SC0000.BIN` (mod loader spec §13, gate 2; `Ome.Engine.Tests/ModLinkerTests.cs`):

- `example.sc0000-page3` inserts a line before the third page (site 0x877, as the gate 7 fragment does);
- `example.sc0000-page4` inserts a line before the fourth page (site 0x8ac);
- `example.sc0000-merge` replaces the third and fourth pages (0x874 through 0x8de) with one line, so it overlaps
  both: linking it with either of the others is a hard conflict.

The first two compose.

- `example.prologue` (gate 4) ships an append catalog: record 0 (`AUTO`) registers record 1 (`SCENE`) as New Game's
  scene (SCJUMP decision 0, which falls back to SC0000 in the base game), and `SCENE` is a full ADV scene built on the
  skeleton of the shipped append scene `$1$SC1260`, so the ADV menu, saving and loading work inside it. When it ends
  it clears the row and the opening follows. A scene called with `run` from another scene cannot open the ADV menu:
  native AGE and the port both stop with "Depth が不正です" (`docs/engine-re.md`). `tools/drive/scenarios/himegari-mod-*.steps` drive it.

- `example.depth-error` raises AGE's interpreter error on purpose. SC0000 `run`s its DETOUR script, which waits
  for text while SC0000's ADV bindings are armed, so a right click there is "Depth が不正です".
  `tools/drive/scenarios/himegari-script-error*.steps` answer the box on both targets.

Gate 5 exported `example.prologue`, `example.sc0000-page3` and `example.sc0000-page4` with `Ome.Cli omp export` and
ran the same scenarios on native AGE.

- `example.kamidori-prologue-line` (gate 6) targets Kamidori with the translation overlay: it inserts a line before
  the first page of the translated `patch/SC0000.bin` (site 0xd0a, fingerprinted on the translated bytes).
  `NaturalBootIntegrationTests.KamidoriTranslatedPrologueFragmentIsTheFirstAdvPage` boots a new game into it.

- `example.arterial-prologue-line` is Arterial's first mod (`docs/modding/games/arterial.md`): a line before the
  first page of its opening scene (site 0xf1c, the instruction that sets `G[0x3141]`), through `arterial.adv`.
  `NaturalBootIntegrationTests.ArterialPrologueFragmentIsTheFirstAdvPage` boots a new game into it, and the
  exported `SC0000.BIN` shows the line on native AGE.
- `example.arterial-character-name` is Arterial's base mod example (M3): a data file of `arterial.tables` that
  renames 龍司's third name, the one his name plate shows in the opening, at `arterial.data.layered`.
  `tools/drive/scenarios/port/arterial-character-name.steps` plays a new game to his first line, SC0000's 24th
  page, and checks the cell at the title. It targets `extended`, so it runs in the port only.
- `example.arterial-debug-menu` opens the developers' debug menu, which Arterial's title builds but never shows,
  from the title's Quit (`docs/modding/games/arterial.md`, "The debug menu"). It targets `native`; the exported
  `TITLE.BIN` opens the same menu on native AGE.
- `example.arterial-event-log` logs every event `arterial-base` raises, with its fields, and keeps the list for the
  driver's `lua` step; `example.arterial-area-point` is a data file whose area part moves area 1's 出現地点.
  `tools/drive/scenarios/port/arterial-debug-events.steps` runs the three: a debug battle won to its RESULT (the
  battle and experience events), then the whole map (the area events, and the moved point).
- `example.arterial-polygon-blends` patches `DEBUG.BIN`, which the debug menu's システム runs, before its polygon
  test waits: one polygon takes a second texture, one the replace blend and one the subtractive blend, which no
  script of the game uses. It targets `native`. `tools/drive/scenarios/port/arterial-debug-reference-diff.steps`
  starts with it and the debug menu, and compares the GPU renderer with the reference there.
- `example.arterial-new-scene` adds three scripts in its own append catalog. AUTO, its record 0, runs at boot: it
  renames 龍司's name plate, gives scene 9990 the mod's SCENE, and puts OFFER in SCJUMP's chain. OFFER offers the scene
  on area 1's map, and SCENE is a shipped append scene's skeleton with three pages of the mod's. It targets `native`;
  `tools/drive/scenarios/arterial-new-scene.steps` plays it with `example.arterial-debug-menu`, on both targets.
- `example.arterial-object-blends` patches `SC0000.BIN` before the first page's text. Six panels draw the choice
  window's frame sheet in object colour modes 0 to 3: on the screen, and into render targets made with kinds 1 and 2.
  The game itself draws modes 2 and 3 only in motion. It targets `native`; `tools/drive/scenarios/arterial-object-blends.steps`
  takes the frame on both targets.

- `example.verita-prologue-line` is Verita's first mod (`docs/modding/games/verita.md`): a line before the first
  page of its opening scene (site 0xa14, the instruction that resets the text layout), through `verita.adv`.
  `NaturalBootIntegrationTests.VeritaPrologueFragmentIsTheFirstAdvPage` boots a new game into it, and the exported
  `SC0000.BIN` shows the line on native AGE.
- `example.verita-speaker-name` is Verita's base mod example (M3): a data file of `verita.tables` that renames the
  name plate セリカ (speaker 1) shows, at `verita.data.layered`. `tools/drive/scenarios/port/verita-speaker-name.steps`
  checks the cell at the title and plays a new game to her first line. It targets `extended`, so it runs in the port
  only.
- `example.verita-debug-menu` opens the developers' debug menu, which Verita's title builds but never shows, from the
  title's Quit (`docs/modding/games/verita.md`, "The debug menu"). It targets `native`; the exported `TITLE.BIN`
  opens the same menu on native AGE.
- `example.verita-event-log` logs every event `verita-base` raises, with its fields, gives one item at
  `verita.data.ready` through the base mod's `give_item`, and keeps the list for the driver's `lua` step;
  `example.verita-map-block` is a data file whose dungeon part gives map 11's block 31 its second music as its first.
  `tools/drive/scenarios/port/verita-debug-events.steps` runs the three: 迷宮マップ１ (the map event, and the changed
  block), then ＡＤＶデバッグ（ＰＧ用） (the experience award).

- `example.bg0-prologue-line` is 戦女神ZERO's first mod (`docs/modding/games/bg0.md`): a line before the first page
  of its opening scene (site 0xdf3, the instruction that resets the text layout), through `bg0.adv`.
  `NaturalBootIntegrationTests.Bg0PrologueFragmentIsTheFirstAdvPage` boots a new game into it, and
  `tools/drive/scenarios/bg0-prologue-line.steps` plays it on both targets, native AGE on the exported `SC0000.BIN`.
- `example.bg0-speaker-name` is 戦女神ZERO's base mod example (M3): a data file of `bg0.tables` that renames the
  name plate セリカ (speaker 1) shows, at `bg0.data.layered`. `tools/drive/scenarios/port/bg0-speaker-name.steps`
  checks the cell at the title and plays a new game to his first line. It targets `extended`, so it runs in the port
  only.
- `example.bg0-debug-menu` opens the developers' debug menu, which 戦女神ZERO's title builds but never shows, from
  the title's Quit (`docs/modding/games/bg0.md`, "The debug menu"). It targets `native`; the exported `TITLE.BIN`
  opens the same menu on native AGE, and its 迷宮マップ（ＰＧ１用） the same field map.
- `example.bg0-event-log` logs every event `bg0-base` raises, with its fields, gives one item at `bg0.data.ready`
  through the base mod's `give_item`, and keeps the list for the driver's `lua` step; `example.bg0-map-block` is a
  data file whose dungeon part gives map 1's block 50, where the party starts, music 14, most of the map's blocks'.
  `tools/drive/scenarios/port/bg0-debug-events.steps` runs the three: 迷宮マップ（ＰＧ１用） (the experience award,
  the map event and the changed block). `tools/drive/scenarios/port/bg0-battle-award.steps` runs the debug menu and
  the event log: 戦闘, won on AUTO, and the award RESULT gives each character in the party.

- `example.soukai-prologue-line` is 蒼海の皇女たち's first mod (`docs/modding/games/soukai.md`): a page before the first
  one of its story (SC0100, site 0xd4d, the instruction that resets the text layout), through `soukai.adv`.
  `NaturalBootIntegrationTests.SoukaiPrologueFragmentIsTheFirstAdvPage` boots a new game into it, and
  `tools/drive/scenarios/soukai-prologue-line.steps` plays it on both targets, native AGE on the exported `SC0100.BIN`.
- `example.soukai-new-scene` adds two scripts in its own append catalog, the first of an install that has none. AUTO, its
  startup script, gives scene 900 its script and place and names a speaker; the game runs no startup scripts, so a fragment at
  INIT2's end runs it. SCENE is two pages, and a fragment at SCJUMP's end has a new game show it before the story. It targets
  `native`. `NaturalBootIntegrationTests.SoukaiNewSceneModPlaysItsSceneBeforeTheStorysFirst` boots into it, and
  `tools/drive/scenarios/soukai-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.soukai-speaker-names` is 蒼海の皇女たち's data file example (M3): a speaker and a scene's place renamed.
  `example.soukai-event-log` logs every event `soukai-base` raises, with its fields, raises an affection at
  `soukai.game.started` through the base mod's helper, and keeps the list for the driver's `lua` step.
  `example.soukai-debug-menu` opens the developers' debug menu from the title's Quit (`docs/modding/games/soukai.md`, "The
  debug menu"). It targets `native`: `tools/drive/scenarios/soukai-debug-menu.steps` plays it on both targets, up to battle
  110's first command. `tools/drive/scenarios/port/soukai-base-events.steps` runs the three through every event of
  `soukai-base`.

- `example.soukaiv-prologue-line` is 蒼海のヴァルキュリア's first mod (`docs/modding/games/soukaiv.md`): a page before the
  first one of its story (SC0000, site 0xec2, the instruction that resets the text layout), through `soukaiv.adv`.
  `NaturalBootIntegrationTests.SoukaivPrologueFragmentIsTheFirstAdvPage` boots a new game into it, and
  `tools/drive/scenarios/soukaiv-prologue-line.steps` plays it on both targets, native AGE on the exported `SC0000.BIN`.
- `example.soukaiv-new-scene` adds two scripts in its own append catalog, as `example.soukai-new-scene` does: AUTO gives scene
  700 its script and place and names a speaker, and SCENE is two pages that a new game shows before the story. It targets
  `native`. `NaturalBootIntegrationTests.SoukaivNewSceneModPlaysItsSceneBeforeTheStorysFirst` boots into it, and
  `tools/drive/scenarios/soukaiv-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.soukaiv-names` is 蒼海のヴァルキュリア's data file example (M3): a speaker and a scene's place renamed.
  `example.soukaiv-event-log` logs every event `soukaiv-base` raises, with its fields, leans ルツィア to the mission at
  `soukaiv.game.started` through the base mod's helper, and keeps the list for the driver's `lua` step.
  `tools/drive/scenarios/port/soukaiv-base-events.steps` runs the two through every event of `soukaiv-base`.

- `example.hyakusen-prologue-line` is 百千の定にかわたれし剋's first mod (`docs/modding/games/hyakusen.md`): a line before the first
  page of scene 1 (SC0000, site 0xc27, the instruction that tests the game mode), through `hyakusen.adv`, with letters that CP932
  lacks, since the game's text is UTF-16. `NaturalBootIntegrationTests.HyakusenPrologueFragmentIsTheFirstAdvPage` plays a new game to
  it, and `tools/drive/scenarios/hyakusen-prologue-line.steps` plays it on both targets, native AGE on the exported `SC0000.BIN`.
- `example.hyakusen-new-scene` adds two scripts in its own append catalog: AUTO gives scene 7990 its script and names a speaker, and
  SCENE is two pages that a new game shows before the story, by a fragment at GAMESTART's exit. It targets `native`.
  `NaturalBootIntegrationTests.HyakusenNewSceneModPlaysItsSceneBeforeTheStorysFirst` boots into it, and
  `tools/drive/scenarios/hyakusen-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.hyakusen-shop-edits` is 百千の定にかわたれし剋's data file example (M3): an item renamed, a shop moved in its town, a price in it
  lowered and a chest filled. `example.hyakusen-event-log` logs every event `hyakusen-base` raises, with its fields, gives three of item
  104 as a play starts, and keeps the list for the driver's `lua` step. `example.hyakusen-debug-menu` opens the developers' menu at the
  title's Quit. `ModLuaLinkTests` runs the first two headless, and `tools/drive/scenarios/port/hyakusen-base-events.steps`,
  `hyakusen-base-events-play.steps` and `hyakusen-base-events-battle.steps` run them through every event of `hyakusen-base`, the last two
  from that menu.

- `example.koukaku-prologue-line` is 魔導巧殻's first mod (`docs/modding/games/koukaku.md`): a line before the first
  page of its opening scene (site 0xecd, the instruction that turns the tick presentation off), through `koukaku.adv`.
  `NaturalBootIntegrationTests.KoukakuPrologueFragmentIsTheFirstAdvPage` boots a new game into it, and
  `tools/drive/scenarios/koukaku-prologue-line.steps` plays it on both targets, native AGE on the exported
  `SC0000.BIN`.
- `example.koukaku-speaker-name` is 魔導巧殻's base mod example (M3): a data file of `koukaku.tables` that renames
  ヴァイスハイト's name form 1, the name plate 戦場を眺める若き将軍, at `koukaku.data.layered`.
  `tools/drive/scenarios/port/koukaku-speaker-name.steps` checks the cell at the title and plays a new game to his
  first line under that form. It targets `extended`, so it runs in the port only.
- `example.koukaku-debug-menu` opens the developers' debug menu, which 魔導巧殻's title builds but never shows, from
  the title's Quit (`docs/modding/games/koukaku.md`, "The debug menu"). It targets `native`; the exported `TITLE.BIN`
  opens the same menu on native AGE.
- `example.koukaku-event-log` logs every event `koukaku-base` raises, with its fields, gives one item at
  `koukaku.data.ready` through the base mod's `give_item`, and keeps the list for the driver's `lua` step;
  `example.koukaku-battlefield-land` is a data file whose battlefield part makes map 98's cell at row 1, column 1
  沼地. `tools/drive/scenarios/port/koukaku-debug-events.steps` runs the three: 全体マップ (the 100 regions' maps
  loaded at the game's start, the last map 98 with the changed cell, and the end of the first week).
  `tools/drive/scenarios/port/koukaku-battle-award.steps` runs the debug menu and the event log: 戦闘, lost at once on
  a map MPINIT does not have, and the award RESULT gives each commander.
- `example.koukaku-model-effects` makes the debug menu's システム test (`DEBUG.BIN`) load FIELD's effect models,
  `EF001.X` to `EF010.X`, into its grid of 25 3D models in place of `EF999.X`, and adds a polygon at z 0 drawn before the
  models and one drawn after them (`docs/engine-re.md`, "The models"). It targets `native`.
  `tools/drive/scenarios/koukaku-models-effects.steps` compares it with native AGE under `model-time`, and
  `tools/drive/scenarios/port/koukaku-debug-reference-diff.steps` compares the port's two renderers on it.
- `example.koukaku-model-overlap` makes the same test load `EF001.X`, FIELD's corps effect, into all 25 models and lay
  them 25 units apart instead of 200, so each is drawn against the depth the ones before it wrote, as a corps's ten
  effects are in FIELD. It targets `native`. `tools/drive/scenarios/koukaku-models-overlap.steps` compares it with
  native AGE under `model-time`.

- `example.ladea-prologue-line` is 天秤のLa DEA。's first mod (`docs/modding/games/ladea.md`): a line before the first
  page of its opening scene (site 0xed5, the instruction that turns the tick presentation off), through `ladea.adv`.
  `tools/drive/scenarios/ladea-prologue-line.steps` plays it on both targets, native AGE on the exported `SC0000.BIN`.
- `example.ladea-speaker-name` is 天秤のLa DEA。's base mod example (M3): a data file of `ladea.tables` that renames
  シュリ's name form 1, the name plate 荷物を背負った少女, at `ladea.data.layered`.
  `tools/drive/scenarios/port/ladea-speaker-name.steps` checks the cell at the title and plays a new game to her
  first line under that form. It targets `extended`, so it runs in the port only.
- `example.ladea-debug-menu` opens the developers' debug menu, which 天秤のLa DEA。's title builds but never shows, from
  the title's Quit (`docs/modding/games/ladea.md`, "The debug menu"). It targets `native`; the exported `TITLE.BIN`
  opens the same menu on native AGE.
- `example.ladea-event-log` logs every event `ladea-base` raises, with its fields, gives one 治癒の水・小 at
  `ladea.data.ready` through the base mod's `give_item`, and keeps the list for the driver's `lua` step;
  `example.ladea-floor-chest` is a data file whose floor part makes floor 65's chest in slot 8 give nine 治癒の水・小.
  `tools/drive/scenarios/port/ladea-debug-field.steps` runs the three: 迷宮マップ２ (an experience award for each
  party character, then floor 65 with the changed chest, and the same after a save and its load).
  `tools/drive/scenarios/port/ladea-debug-town.steps` runs the debug menu and the event log: 街, and the town event
  for each of the 20 places. `tools/drive/scenarios/port/ladea-battle-award.steps` runs the same two: 索敵 on floor
  65 starts a battle, AUTO戦闘 wins it, and RESULT raises an award for each party character below the cap.

- `example.rhapsody-prologue-line` is 神のラプソディ's first mod (`docs/modding/games/rhapsody.md`): a line before the
  first page of its opening scene (site 0xe16, the instruction that turns the tick presentation off), through
  `rhapsody.adv`. `tools/drive/scenarios/rhapsody-prologue-line.steps` plays it on both targets, native AGE on the
  exported `SC0000.BIN`.
- `example.rhapsody-debug-menu` opens the developers' debug menu, which 神のラプソディ's title builds but never shows,
  from the title's Quit (`docs/modding/games/rhapsody.md`, "The debug menu"). It targets `native`; the exported
  `TITLE.BIN` opens the same menu on native AGE.
- `example.rhapsody-speaker-name` is 神のラプソディ's base mod example (M3): a data file of `rhapsody.tables` that
  renames ラヴィリエ's name form 1, the name plate 赤い髪の女性, at `rhapsody.data.layered`.
  `tools/drive/scenarios/port/rhapsody-speaker-name.steps` checks the cell at the title and plays a new game to her
  first line under that form. It targets `extended`, so it runs in the port only.
- `example.rhapsody-event-log` logs every event `rhapsody-base` raises, with its fields, gives one 薙ぎ払い at
  `rhapsody.data.ready` through the base mod's `give_skill`, and keeps the list for the driver's `lua` step;
  `example.rhapsody-battlefield-land` is a data file whose stage part makes a cell of stage 41's map 湿地.
  `tools/drive/scenarios/port/rhapsody-debug-stage.steps` runs the three: 全体マップ, stage 41's briefing and battle
  (the stage event at each, with the changed cell), and 戦場から撤退, which ends the stage.

- `example.sankai-tutorial-line` is 珊海王の円環's first mod (`docs/modding/games/sankai.md`): a line before the first
  page of its tutorial, SC0700 (site 0x150e, the instruction that tests the game mode), through `sankai.adv`.
  `tools/drive/scenarios/sankai-tutorial-line.steps` plays it on both targets, native AGE on the exported
  `SC0700.BIN`.
- `example.sankai-debug-menu` opens the developers' debug menu, which 珊海王の円環's title builds but never shows, from
  the title's Quit (`docs/modding/games/sankai.md`, "The debug menu"). It targets `native`; the exported `TITLE.BIN`
  opens the same menu on native AGE.
- `example.sankai-sea-edits` is 珊海王の円環's base mod example (M3): a data file of `sankai.tables` with a world's part,
  which renames zone 75 of world 1 (水の谷３) at `sankai.world.loaded`, and a battle field's part, which gives field 79
  BGM 20 at `sankai.field.loaded`. `example.sankai-event-log` logs every event `sankai-base` raises, with its fields,
  gives one 水神の鉾 to the first side's force at `sankai.battle.close` through the base mod's `give_item`, and keeps
  the list for the driver's `lua` step. Both target `extended`, so they run in the port only.
  `tools/drive/scenarios/port/sankai-debug-battle.steps` runs the three: 戦闘１, a battle on field 79 won to its
  RESULT, then 全体マップ, a save on world 1's sea map and its load, which rebuilds the world with the changed zone.

- `example.amayui-prologue-line` is 天結いキャッスルマイスター's first mod (`docs/modding/games/amayui.md`): a line
  before the first page of its prologue, SC0000 (site 0x1a81, the instruction that tests the game mode), through
  `amayui.adv`. `NaturalBootIntegrationTests` plays a new game to it, past SN0000's narration;
  `tools/drive/scenarios/amayui-prologue-line.steps` plays it on both targets, native AGE on the exported
  `SC0000.BIN`.
- `example.amayui-shop-edits` is 天結いキャッスルマイスター's base mod example (M3): a data file of `amayui.tables` with
  a boot part, which renames item 205 (治癒の水・大) at `amayui.data.layered`, and a shop's part, which has shop 1
  offer it from the start at `amayui.shop.loaded`. `example.amayui-event-log` logs every event `amayui-base` raises,
  with its fields, gives one of item 205 at `amayui.data.ready` through the base mod's `give_item`, and keeps the list
  for the driver's `lua` step. Both target `extended`, so they run in the port only. `ModLuaLinkTests` runs the two
  headless on INIT2 and SHOP; `tools/drive/scenarios/port/amayui-base-events.steps` checks the boot's part of them at
  the title.

- `example.amayui-debug-menu` opens the developers' debug menu, which 天結いキャッスルマイスター's title builds but never
  shows, from the title's Quit (deleting the QUIT call at `TITLE@0x548`). It targets `native`; the exported `TITLE.BIN`
  opens the same menu on native AGE. `tools/drive/scenarios/amayui-debug-battle.steps` runs its 戦闘 on both targets,
  a battle that draws two units' Live2D models (the live2d design's §10).

- `example.fuukan-prologue-line` is 封緘のグラセスタ's first mod (`docs/modding/games/fuukan.md`): a line before the
  first page of its prologue, SC0000 (site 0x1730, the instruction that tests the game mode), through `fuukan.adv`.
  `NaturalBootIntegrationTests` plays a new game to it, past SN0000's narration;
  `tools/drive/scenarios/fuukan-prologue-line.steps` plays it on both targets, native AGE on the exported
  `SC0000.BIN`.
- `example.fuukan-shop-edits` is 封緘のグラセスタ's base mod example (M3): a data file of `fuukan.tables` with a boot
  part, which renames item 81 (攻撃陣の秘伝書) at `fuukan.data.layered`, and a shop's part, which has the studio's
  shop 1 hold three of its ware 2 (ブラウザガ改) at `fuukan.shop.loaded`. `example.fuukan-event-log` logs every event
  `fuukan-base` raises, with its fields, gives ジェダル 100 experience at `fuukan.data.ready` through the base mod's
  `give_experience` once he has joined, and keeps the list for the driver's `lua` step. Both target `extended`, so
  they run in the port only. `ModLuaLinkTests` runs the two headless on INIT2 and SETSALE;
  `tools/drive/scenarios/port/fuukan-base-events.steps` checks the boot's part and the events at the title and after
  a load, with the gift.

- `example.tenmei-prologue-line` is 天冥のコンキスタ's first mod (`docs/modding/games/tenmei.md`): a line before the
  first page of SC2000, the scene that opens the first stage (site 0xf34, the instruction that tests the game mode),
  through `tenmei.adv`. `NaturalBootIntegrationTests` plays a new game to it, past SN0000's narration;
  `tools/drive/scenarios/tenmei-prologue-line.steps` plays it in the port. It targets `native`, and its exported
  `SC2000.BIN` has not been run on native AGE yet.
- `example.tenmei-map-edits` is 天冥のコンキスタ's base mod example (M3): a data file of `tenmei.tables` with a boot
  part, which renames item 101 (治癒の水・小) at `tenmei.data.layered`, a map's part, which gives map 1's setup
  slot 11, the first stage's first プテテット, a level bonus of 3 at `tenmei.map.loaded`, and a class look part, which
  draws class 11, クラウス's, with ヘルミィナ's sprite sheets at `tenmei.class_look.loaded`. `example.tenmei-event-log`
  logs every event `tenmei-base` raises, with its fields, gives the party one 治癒の水・小 at each `tenmei.data.ready`
  through the base mod's `give_item`, and keeps the list for the driver's `lua` step. Both target `extended`, so they
  run in the port only. `ModLuaLinkTests` runs the two headless on INIT2, SETMAPDATA and SETCP;
  `tools/drive/scenarios/port/tenmei-base-events.steps` checks the boot's part, the gift and the events at the title,
  then the map part and the map and class look events in the first stage.
- `example.labyrinth-prologue-line` is 天結いラビリンスマイスター's first mod (`docs/modding/games/labyrinth.md`): a line
  before the first page of scene 1, 序章, in SC0000 (site 0xfb2, the instruction that tests the game mode), through
  `labyrinth.adv`. `NaturalBootIntegrationTests` plays a new game to it, past SN0000's narration;
  `tools/drive/scenarios/labyrinth-prologue-line.steps` plays it on both targets: in the port, and on native AGE
  from its exported `SC0000.BIN` in a scratch copy.
- `example.labyrinth-shop-edits` is 天結いラビリンスマイスター's base mod example (M3): a data file of
  `labyrinth.tables` with a boot part, which renames item 201 (水色の木の実) at `labyrinth.data.layered`, a town's part,
  which moves the 雑貨屋 (site 4 of area 2) to x 400 at `labyrinth.town.loaded`, and a shop's part, which has the
  general store's offer 2 sell item 201 for 100 from the start at `labyrinth.shop.loaded`.
  `example.labyrinth-event-log` logs every event `labyrinth-base` raises, with its fields, gives one 水色の木の実 at
  each `labyrinth.data.ready` through the base mod's `give_item`, and keeps the list for the driver's `lua` step. Both
  target `extended`, so they run in the port only. `ModLuaLinkTests` runs the two headless on INIT2, TOWN and MART;
  `tools/drive/scenarios/port/labyrinth-base-events.steps` checks the boot's part, the gift and the events at the
  title.

- `example.double-exp-lua` (Lua scripting gate 4) is the Lua version of the Himegari guide's experience patch: a
  handler on `himegari.experience.after_calculation` doubles `L[0x1]`. `ModLuaLinkTests` links it and runs
  `ADDEXP.BIN` with it and with the guide's OMS patch, and both leave the same state. It targets `extended`, so it
  runs in the port only.
- `example.double-exp-event` (Lua scripting §9.4, gate 5) is the same mod as a subscriber of `himegari-base`'s
  `himegari.experience.award`: it names no address, script or fingerprint and has no `vm`. `ModLuaLinkTests` runs it
  on `ADDEXP.BIN` and compares it with the guide's OMS patch too.
- `example.kamidori-double-exp-event` (Lua scripting gate 13) is the same subscriber on Kamidori, of `kamidori-base`'s
  `kamidori.experience.award`. `ModLuaLinkTests` runs it on both Kamidori installs' `ADDEXP.BIN` and compares it
  with the Kamidori guide's OMS patch.
- `example.lua-random` (Lua scripting gate 11) rolls `math.random` when `SC0000.BIN` is entered, in a `pairs` loop
  and with `math.random()`, and keeps the rolls in `maid.state`; `describe()` gives them to the driver's `lua` step.
  `tools/drive/scenarios/port/himegari-lua-random.steps` runs a new game under `rand-seed 7` and fails unless the
  rolls are the ones every seeded run gives. It also serves to try `--lua-reload` on a copy of the folder.
- `example.random-enemies` (Lua scripting plan §11) is a tech demo of `himegari-base`'s stage events: at
  `himegari.stage.loaded` it replaces each ordinary enemy of the stage with one drawn from every ordinary enemy of the
  game, bosses and named characters kept. It draws a seed at a playthrough's first stage and keeps it in `maid.state`,
  so the playthrough's saves keep its draws and a new game draws another. The pick is a function of the seed, the
  stage and the slot, so the loaders' later runs in a stage get the same answer.
  `tools/drive/scenarios/port/himegari-random-enemies.steps` plays a new game to stage 1 under `rand-seed 7` and fails
  unless the draw is the one every seeded run gives.

- `example.stage-enemies` (data patches gate 8) is a data file and nothing else: `himegari-base`'s
  `himegari.tables` applies its stage parts at `himegari.stage.loaded`. Stage 1's slot 2 gets ハルピュア (810) in
  place of 緑プテテット (200), and stage 2's slot 3 サーペント (834), so at stage 1 slot 3 keeps the stage's own
  unit. `example.stage-enemies-mistake` is the same file with a unit's name the save's code page cannot encode, on
  purpose (`é` in unit 810's `display_name`). No shape can say that, so the link takes the file, which matches the
  kind's shape; the boot's notice and `diagnostics/lua.log` name the file and the path, and nothing of it is applied,
  its stage part included. A mistake a shape can say, such as a misspelt field, fails the link instead
  (`omp check`; [docs/modding/data-files.md](../../../docs/modding/data-files.md), "Shapes"). The port
  scenarios `tools/drive/scenarios/port/himegari-stage-enemies.steps` (a new game to stage 1, the camp and back, a
  field save and its load), `himegari-stage-enemies-load.steps` and `-load-without.steps` (that save loaded from the
  title with the mod and without it) and `himegari-stage-enemies-mistake.steps` drive them; their headers give the
  commands.
- `example.kamidori-stage-enemies` (data patches gate 8) does the same on Kamidori with `kamidori.tables`: slot 1 of
  ◆開けた涼風西湖畔◆ (stage 51), which its spawner places at the floor's start, gets 緑プテテット (761) in place of
  ハルピュア (331), and slot 3 of 蒼月の南湖畔 (stage 52) 赤プテテット (762), so stage 51's slot 3 keeps its own 水精
  (402). Its part is applied again where INFO's third tab, アイテム情報, runs the floor's loaders again for its
  獲得地点 view, and where the stage list runs a stage's loaders for its preview.
  `example.kamidori-stage-enemies-mistake` gives unit 761 a `display_name` with `é` on purpose, which the base mod
  refuses at the boot, as the Himegari twin does. The port scenarios
  `tools/drive/scenarios/port/kamidori-stage-enemies.steps` (INFO off a floor, the floor entered afresh, INFO on it,
  a floor save and its load), `kamidori-stage-enemies-list.steps` (the stage list's preview),
  `kamidori-stage-enemies-lake.steps` (saves on 蒼月の南湖畔 loaded with the mod),
  `kamidori-stage-enemies-load-without.steps` (the floor save loaded from the title without the mod) and
  `kamidori-stage-enemies-mistake.steps` drive them. They start from saves in the clean install's story: one in ウィル's
  workshop when シセティカ湖 has just opened, before the first visit to 蒼月の南湖畔, and two on 蒼月の南湖畔 (turns 1
  and 5), at the slots each header names. The repository does not ship them.
- `example.unit-stats` and `example.kamidori-unit-stats` (the data patches plan's derived values, §5.3) each raise
  one unit's maximum HP, which the game copies into the unit's saved stats when it joins (each game's guide page,
  "A unit keeps a copy of its definition" and "A character keeps a copy of its definition").
  `tools/drive/scenarios/port/himegari-unit-stats.steps` starts a new game with the Himegari one, where リリィ (unit
  2) joins and her saved stats take the edit, and saves; `himegari-unit-stats-load-without.steps` loads that save
  without the mod, where her definition is the game's own and her saved stats keep the edit.
  `kamidori-unit-stats.steps` loads the Kamidori workshop save (above) with the Kamidori one: ウィル (unit 1)
  joined long before, so his definition holds the edit and his saved stats the save's own.
- `example.kamidori-fixed-floor` is one data file and nothing else: it adds a whole fixed stage to Kamidori,
  忘れられた試掘坑 (stage 40, floor 40 of ユイドラ鉱脈), through `kamidori.tables`. The file gives the stage list's
  entry, the stage's header (backdrops, BGM, what wins and loses it, the description), the objective and reward
  texts, a map of three rooms as rows of the game's grid, the party's tiles, three objects and three enemies; its
  comments say what each part is and what a new stage must set. `kamidori-base` applies the stage's tables each time
  the game has run the stage's loaders and the map each time it has run the map's.
  `tools/drive/scenarios/port/kamidori-fixed-floor.steps` shows the stage in the stage list, on the party screen, on
  the field and after the load of a save made on it, and checks the game's cells against the file at each;
  `DataPatchWorkspaceTests` runs the installed FIELD on it headless.
- `example.kamidori-random-dungeon` is a larger mod, made on 2026-12-01 to see what a mod of several parts takes:
  five new floors in ユイドラ鉱脈 (stages 46 to 50, for levels 1 to 99 in five ranges) whose rooms, doors, enemies and
  treasure are drawn anew each time the party sets out. A `kamidori.tables` file holds the stage list's entries and
  what every layout of a stage shares (its rules, backdrops, description and objective texts), a
  data kind of the mod's own (`example.random-dungeon.floors`, with a shape) holds what each floor is drawn from,
  and Lua draws a layout, keeps it in `maid.state` and writes it at `kamidori-base`'s events for the map's and the
  stage's loaders (`kamidori.map.layered`, `kamidori.stage.layered`), with no `vm`. So one stage is filled in by a
  file and by Lua at the same event, each with its own cells. It
  has no OMS: nothing it does needs the game's bytecode changed. Its own `README.md` explains each part, why the
  layout and not a seed is saved, what it clears of the game's memory of a floor, and its limits.
  `tools/drive/scenarios/port/kamidori-random-dungeon.steps` drives one floor from the workshop save (above) through
  the stage list's preview, the party screen, the field, a save, a clear, a second layout, a withdrawal and the
  load of the first layout's save; the mod's `verify()` fails wherever the game's tables are not the layout it holds,
  or lack the file's part of the stage.
  The file's texts are Japanese, and the mod carries their English as a text catalog (`text/en/`), with a
  `[[language]]` table of the tag alone so that it links without a language package for the game; the scenario's
  second visit runs in English, switched to in the town, and its shots show the floors' names, description and
  objective in English beside the game's own Japanese.
  The mod marks a save made on one of its floors as needing it (`maid.save.needs_mod`), and
  `kamidori-random-dungeon-load-without.steps` then runs without the mod on the same sandbox: the load of that save
  stops at the port's question, which names the mod and its reason, and 読み込まない returns to the title.

- `example.kamidori-title-hover` makes Kamidori's title draw the hovered button in the same tick that finds it. The
  title's 50 ms mouse callback (`TITLE@0x182`) draws the highlight first and reads the cursor second, so a hover
  shows one tick late, 50 to 100 ms after the cursor arrives, on native AGE and the port alike. Himegari's title and
  every other Kamidori menu read the cursor first. The fragment swaps the two calls and skips the draw on a tick
  that started an action, which draws its own. Measured on native AGE on 2026-11-15, the hover showed within
  50 ms (the original took up to about 100 ms), and Load Data and Option still opened and returned. It targets the untranslated
  `TITLE.BIN`; the translated one has the same code at the same offsets, and the fragment names its fingerprint.

Each folder is an unpacked Open Maid Pack; `Ome.Cli omp build DIR` packs one into a `.omp` with stored plans.

- `example.bg2-prologue-line` is 戦女神2's first mod (`docs/modding/games/bg2.md`), and the first of a SYS3 game: a page
  before the first one of its prologue (SC2990, site 0xfa7, the instruction that resets the text layout), through
  `bg2.adv`. `NaturalBootIntegrationTests.IkusaMegami2PrologueFragmentIsTheFirstPage` boots a new game into it, and
  `tools/drive/scenarios/bg2-prologue-line.steps` plays it on both targets, native AGE on the exported `SC2990.BIN`.
- `example.bg2-new-scene` adds two scripts in its own append catalog. AUTO, its startup script, renames 飛翔の耳飾り; the
  link adds the call that runs it, since the game has none. SCENE is two pages with the game's own scene header, which the
  prologue runs before its first page, and the second shows the new name. It targets `native`.
  `NaturalBootIntegrationTests.IkusaMegami2NewSceneModPlaysItsSceneBeforeTheProloguesFirstPage` boots into it, and
  `tools/drive/scenarios/bg2-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.bg2-event-log` logs every event `bg2-base` raises, with its fields, gives one item at `bg2.game.started` through the
  base mod's `give_item`, and keeps the list for the driver's `lua` step. `example.bg2-new-item` is 戦女神2's data file example
  (M3): item 188 with its record, a row of a shop and a fusion that makes it, and its description by a fragment in ITMES.
  `example.bg2-test-start` turns the title's Quit into a start on the first map with all 16 characters
  (`docs/modding/games/bg2.md`, "A test start"). It targets `native`: the exported `TITLE.BIN` starts the same map on native AGE.
  `tools/drive/scenarios/port/bg2-base-events.steps` runs the three through a new game, a battle won, a save and its load, a
  purchase and a fusion.
- `example.bg2-map-battle` is a data file's part for one map of 戦女神2, where closed chests are drawn open, and a Lua handler
  that makes the map's first battle two enemies in place of one. `tools/drive/scenarios/port/bg2-map-battle.steps` plays both.

- `example.pg2-prologue-line` is 幻燐の姫将軍2's first mod (`docs/modding/games/pg2.md`): a page before the first one of its
  prologue (SC000, site 0x2a96, the instruction that resets the text layout), through `pg2.adv`.
  `NaturalBootIntegrationTests.GenrinNoKishougun2PrologueFragmentIsTheFirstPage` boots a new game into it, and
  `tools/drive/scenarios/pg2-prologue-line.steps` plays it on both targets, native AGE on the exported `SC000.BIN`.
- `example.pg2-new-scene` adds two scripts in its own append catalog, the second selector beside the game's own append. AUTO,
  its startup script, renames 治癒の水・小 through a call the link adds, and SCENE is two pages that the prologue runs before its
  first page, the second with the new name. It targets `native`.
  `NaturalBootIntegrationTests.GenrinNoKishougun2NewSceneModPlaysItsSceneBeforeTheProloguesFirstPage` boots into it, and
  `tools/drive/scenarios/pg2-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.pg2-event-log` logs every event `pg2-base` raises, with its fields, gives one item at `pg2.game.started` through the
  base mod's `give_item`, and keeps the list for the driver's `lua` step. `example.pg2-new-item` is 幻燐の姫将軍2's data file
  example (M3): item 196 with its record, a row of a shop and a fusion that makes it, and its animation on the map by a
  fragment in MAPANIME. `example.pg2-test-start` turns the title's Quit into a start on the first map with its two characters
  (`docs/modding/games/pg2.md`, "A test start"). It targets `native`: the exported `TITLE.BIN` starts the same map on native
  AGE. `tools/drive/scenarios/port/pg2-base-events.steps` runs the three through a new game, a round's end with its save and the
  load, a fight won, a week passed, a purchase and a fusion.
- `example.pg2-map-units` is a data file's part for one map of 幻燐の姫将軍2, where another enemy stands at a place and carries a
  potion, and a Lua handler that halves the HP of every enemy built there. `tools/drive/scenarios/port/pg2-map-units.steps`
  checks both.

- `example.kuutei-prologue-line` is 空帝戦騎's first mod (`docs/modding/games/kuutei.md`): a page before the first one of its
  prologue (SC000, site 0x112b, the test for the window the text goes to), through `kuutei.adv`.
  `NaturalBootIntegrationTests.KuuteiSenkiPrologueFragmentIsTheFirstPage` boots a new game into it, and
  `tools/drive/scenarios/kuutei-prologue-line.steps` plays it on both targets, native AGE on the exported `SC000.BIN`.
- `example.kuutei-new-scene` adds two scripts in its own append catalog, the first selector, since the game has no append.
  AUTO, its startup script, renames card 301 through a call the link adds, and SCENE is two pages that the prologue runs before
  its first page, the second with a speaker's name and the card's new one. It targets `native`.
  `NaturalBootIntegrationTests.KuuteiSenkiNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage` boots into it, and
  `tools/drive/scenarios/kuutei-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.kuutei-event-log` logs every event `kuutei-base` raises, with its fields, puts one card into the captain's storage at
  `kuutei.game.started` through the base mod's `store_card`, and keeps the list for the driver's `lua` step.
  `example.kuutei-new-card` is 空帝戦騎's data file example (M3): battle card 429 with its record, and one of it in the hold a
  captain starts with, from Lua. `example.kuutei-test-start` turns the title's Quit into a start on the first map
  (`docs/modding/games/kuutei.md`, "A test start"). It targets `native`: the exported `TITLE.BIN` starts the same map on native
  AGE. `tools/drive/scenarios/port/kuutei-base-events.steps` runs the three through a new game, the storage, a map with a card
  used, the shop where the new card is sold, a save on the map and its load, a battle won with it, and the map's end.
- `example.kuutei-map-ships` is a data file's part for one map of 空帝戦騎, where a ship has another name, a higher level and more
  money, and a Lua handler that halves the HP of the enemies there and puts a card on board the player's ship.
  `tools/drive/scenarios/port/kuutei-map-ships.steps` checks both.

- `example.reiki-prologue-line` is 冥色の隷姫's first mod (`docs/modding/games/reiki.md`): a page before the first one of its
  prologue (SC480, site 0x3ae5, the instruction that empties the upper window), through `reiki.adv`.
  `NaturalBootIntegrationTests.MeishokuNoReikiPrologueFragmentIsTheFirstPage` boots a new game into it, and
  `tools/drive/scenarios/reiki-prologue-line.steps` plays it on both targets, native AGE on the exported `SC480.BIN`.
- `example.reiki-new-scene` adds two scripts in its own append catalog, the first selector, since the install has no append.
  AUTO, its startup script, renames item 1 through a call the link adds, and SCENE is two pages that the prologue runs before
  its first page, the second with a speaker's name and the item's new one. It targets `native`.
  `NaturalBootIntegrationTests.MeishokuNoReikiNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage` boots into it, and
  `tools/drive/scenarios/reiki-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.reiki-event-log` logs the events `reiki-base` raises, with their fields, gives the player three of item 1 and fifty of
  unit 11 at `reiki.game.started` through the base mod's `give_item` and `give_unit`, and keeps the list for the driver's `lua`
  step. `example.reiki-new-unit` is 冥色の隷姫's data file example (M3): unit 124 with its record, a template of legions with it and
  a line of the shop's list, and from Lua what the file cannot say: that the player can raise it, a legion of it at the start
  (`raise_legion`), and its place among the goods. `example.reiki-new-start` changes what a play starts with by a data file alone:
  money, items, troops, a base and the relation to a country. `example.reiki-test-start` turns the title's Quit into a start on
  the map (`docs/modding/games/reiki.md`, "A test start"). It targets `native`:
  `tools/drive/scenarios/reiki-test-start.steps` plays it on both targets, native AGE on the exported `TITLE.BIN` and
  `GAMESTART.BIN`. `tools/drive/scenarios/port/reiki-base-events.steps` runs the four through a legion raised, a battle that takes
  a country's last base, the shop, a save on the map and its load, and the end of the week.

- `example.tayuuta-prologue-line` is 峰深き瀬にたゆたう唄's first mod (`docs/modding/games/tayuuta.md`): a page before the first
  one of its prologue (SC0000, site 0x5046, the instruction that empties the window), through `tayuuta.adv`.
  `NaturalBootIntegrationTests.MinefukakiSeNiTayutauUtaPrologueFragmentIsTheFirstPage` boots a new game into it, and
  `tools/drive/scenarios/tayuuta-prologue-line.steps` plays it on both targets, native AGE on the exported `SC0000.BIN`.
- `example.tayuuta-new-scene` adds two scripts in its own append catalog, the first selector, since the install has no append.
  AUTO, its startup script, renames item 1 at its first rank through a call the link adds, and SCENE is two pages that the
  prologue runs before its first page, the second with a speaker's name and the item's new one. It targets `native`.
  `NaturalBootIntegrationTests.MinefukakiSeNiTayutauUtaNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage` boots into it, and
  `tools/drive/scenarios/tayuuta-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.tayuuta-event-log` logs the events `tayuuta-base` raises, with their fields, puts three of item 1 and one of item 47
  into the store at `tayuuta.game.started` through the base mod's `store_item`, and keeps the list for the driver's `lua` step.
  `example.tayuuta-new-enemy` is 峰深き瀬にたゆたう唄's data file example (M3): unit 137 and item 40 with their records, a group of
  the first floor's list of enemies and a line of its found things, and from Lua what the file cannot say, that a shop sells the
  item. `example.tayuuta-test-start` turns the title's Quit into a start on the first floor (`docs/modding/games/tayuuta.md`, "A
  test start"). It targets `native`: `tools/drive/scenarios/tayuuta-test-start.steps` plays it on both targets, native AGE on the
  exported `TITLE.BIN` and `GAMESTART.BIN`. `tools/drive/scenarios/port/tayuuta-base-events.steps` runs the three through a battle
  with the new enemy, a save on the floor and its load, a purchase and a night.

- `example.mahosuku-prologue-line` is 魔法が世界を救います！'s first mod (`docs/modding/games/mahosuku.md`): a page before the first
  one of its prologue (SC000, site 0x3625, the instruction that empties the window), through `mahosuku.adv`.
  `NaturalBootIntegrationTests.MahouGaSekaiOSukuimasuPrologueFragmentIsTheFirstPage` boots a new game into it, and
  `tools/drive/scenarios/mahosuku-prologue-line.steps` plays it on both targets, native AGE on the exported `SC000.BIN`.
- `example.mahosuku-new-scene` adds two scripts in its own append catalog, the first selector, since the install has no append.
  AUTO, its startup script, renames item 1 through a call the link adds, and SCENE is two pages that the prologue runs before
  its first page, the second with a speaker's name and the item's new one. It targets `native`.
  `NaturalBootIntegrationTests.MahouGaSekaiOSukuimasuNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage` boots into it, and
  `tools/drive/scenarios/mahosuku-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.mahosuku-event-log` logs the events `mahosuku-base` raises, with their fields, gives two items, a level and some
  affection at `mahosuku.game.started` through the base mod's helpers, and keeps the list for the driver's `lua` step.
  `example.mahosuku-new-enemy` is 魔法が世界を救います！'s data file example (M3): combatant 22, its routine 21 and its item 25 with
  their records, a fragment that puts its face into the sheet a battle opens with, and from Lua what the file cannot say, whom
  it stands in for and what its item does. `example.mahosuku-test-start` turns the title's Quit into a start with the first battle
  of the second chapter (`docs/modding/games/mahosuku.md`, "A test start"). It targets `native`:
  `tools/drive/scenarios/mahosuku-test-start.steps` plays it on both targets, native AGE on the exported `TITLE.BIN`.
  `tools/drive/scenarios/port/mahosuku-base-events.steps` runs the three through a new play with a save and its load, a battle with
  the new enemy, a round of the training, the end of the game and a second play.
- `example.kozukuri-prologue-line` is みんな大好き子づくりばんちょう's first mod (`docs/modding/games/kozukuri.md`): a page before the
  first one of its prologue (SC0000, site 0x9ebe, the instruction that empties the window), through `kozukuri.adv`.
  `NaturalBootIntegrationTests.MinnaDaisukiKozukuriBanchouPrologueFragmentIsTheFirstPage` boots a new game into it, and
  `tools/drive/scenarios/kozukuri-prologue-line.steps` plays it on both targets, native AGE on the exported `SC0000.BIN`.
- `example.kozukuri-new-scene` adds two scripts in its own append catalog, the fourth after the install's three. AUTO, its startup
  script, renames item 1, and `SYSTEM3` runs it as it runs the first script of the game's own appends. SCENE is two pages that
  the prologue runs before its first page, the second with a speaker and the item's new name. It targets `native`.
  `NaturalBootIntegrationTests.MinnaDaisukiKozukuriBanchouNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage` boots into it, and
  `tools/drive/scenarios/kozukuri-new-scene.steps` plays it on both targets, with a save made in the scene and its load.
- `example.kozukuri-event-log` logs the events `kozukuri-base` raises, with their fields, gives points, a companion, some affection
  and training at `kozukuri.game.started` through the base mod's helpers, and keeps the list for the driver's `lua` step.
  `example.kozukuri-new-enemy` is みんな大好き子づくりばんちょう's data file example (M3): unit 300 and item 49 with their records, both put
  into the first battle, by the file alone. `example.kozukuri-test-start` turns the title's Quit into a start with that battle
  (`docs/modding/games/kozukuri.md`, "A test start"). It targets `native`: `tools/drive/scenarios/kozukuri-test-start.steps`
  plays it on both targets, native AGE on the exported `TITLE.BIN`.
  `tools/drive/scenarios/port/kozukuri-base-events.steps` runs the three through every event of `kozukuri-base`.

- `example.maidinbunny-prologue-line` is めいどいんばに～'s first mod (`docs/modding/games/maidinbunny.md`): a page before the first
  one of its prologue (S_001, site 0xf59, the instruction that resets the text box), through `maidinbunny.adv`, whose lines
  name the box they stand in. `NaturalBootIntegrationTests.MaidInBunnyPrologueFragmentIsTheFirstPage` boots a new game into
  it, and `tools/drive/scenarios/maidinbunny-prologue-line.steps` plays it on both targets, the original on the exported
  `S_001.BIN`.
- `example.maidinbunny-signpost` puts a signpost into the first room: one more object in the room's script, a picture (`SIGN.AGF`)
  and a scene (`SIGN`) of the mod's own, which the cell in front of the post runs. Its files go after the game's one list. It
  targets `native`. `NaturalBootIntegrationTests.MaidInBunnySignpostModPutsItsPostAndItsSceneIntoTheFirstRoom` runs the room
  and the scene, and `tools/drive/scenarios/maidinbunny-signpost.steps` plays it on both targets.
- `example.maidinbunny-event-log` logs every event `maidinbunny-base` raises, with its fields, counts the field's frames, gives three
  bombs at `maidinbunny.game.started` through the base mod's `give_item`, and keeps the list for the driver's `lua` step.
  `tools/drive/scenarios/port/maidinbunny-base-events.steps` runs it through a new game, an enemy beaten, a save, an
  entrance, a game over and the save's load.
