# Modding Fuukan no Grasesta

封緘のグラセスタ-specific facts for the generic guides. The identity block (game id, engine ABI, modules, tables,
patch points) is generated on [the games page](README.md#fuukan-no-grasesta).

Script mods, text packages, data files and Lua mods work for this game, through its base mod, `fuukan-base`: it
names the game's cells, declares its events, gives a helper, accepts the data kind `fuukan.tables` and carries the
game's OMS toolchain. The generated page says which level the game is at.

## Install and options

The install this guide was written against mounts four append catalogs, `APPEND01.AAI` to `APPEND04.AAI` (selectors
1 to 4), and its title screen shows `Version 1.04.0013` and the four appends' badges; its scripts are 1,119 base and
412 append records. Its folder also holds 194 loose scripts and ten loose pictures beside the catalogs, among them
`INIT2.BIN` and `SYSTEM4.BIN` but not `SC0000.BIN`. AGE opens a loose file named for a record before it reads the
record from the archive, and so does the port, so a loose script is the one that runs and the one a fragment's
fingerprint names. A profile made on it in the launcher needs nothing else, so the guides' commands take
`--profile <profile>` alone. Without a profile, they take the game's options:

| Install | Options |
|---|---|
| 封緘のグラセスタ | `--game fuukan --game-root DIR` |

- **From source:** the conventional install is `games/fuukan/` beside the repository, so `--game-root ../games/fuukan`
  from `age-reimpl/`. The port is `.\run-godot.cmd -Game fuukan`, with `-Mod PATH` for a mod. The driver is
  `py -3.11 -X utf8 tools/drive.py --game fuukan port start --mod PATH`. Its points for the game include `title.start`
  (Game Start on the title screen), `title.quit` (Quit), `start.begin` (ゲーム開始 on GAMESTART's settings),
  `adv.next`, and `menu.save` and `menu.load`, the SAVE and LOAD buttons of the menu a page's right click opens (the
  driver's [封緘のグラセスタ points](../../../tools/drive/fuukan.toml)).
- Game Start opens GAMESTART, the new game's settings (基本設定, 引継ぎ設定, 周回プレイ設定). ゲーム開始 starts the
  game at SC0000: its first step sets the novel mode (NOVEL, game mode 2) for the prologue's narration, SN0000, and
  its second plays the prologue's first ADV page.
- Native AGE shows Japanese dialogs, so `dialogs` and `answer` use Japanese labels.
- The menu bar, the fullscreen strip, the 終了 dialog and 設定 are the port's own.
- `use fuukan.globals` names the cells by [the global reference](../../global-reference-fuukan.md); a cell it does not
  name is written by its address (`G[0x3f37]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue's first ADV page, after SN0000's narration:

| Step | Value |
|---|---|
| Page | The prologue's first page (勇ましい女騎士's `「攻め手を緩めるな、反撃にひるまず攻め落とせえぇ──っ」`), in `SC0000.BIN`. |
| Site | `0x1730` |
| Fingerprint | `sha256:8d661b2dc658dce9351c0619290ad061524a71c2e240ff30f8be4e1a01f0136d` |

A page of this game starts at the instruction that tests the game mode (`G[0x0] == 2`, the novel mode), before it
resets the text layouts. That instruction is the site to insert a page before:

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:8d661b2dc658dce9351c0619290ad061524a71c2e240ff30f8be4e1a01f0136d"
use fuukan.adv

before site 0x1730 {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.fuukan-prologue-line](../../../oms/examples/mods/example.fuukan-prologue-line/). A
headless run of a new game reaches its line as SC0000's first page, past SN0000's narration (2026-11-30). In the
exported `SC0000.BIN` the line waits at `SC0000@0x1780` and the game's own first page at `SC0000@0x1972`; the
driver's [prologue line](../../../tools/drive/scenarios/fuukan-prologue-line.steps) scenario plays it on both
targets, and both draw the line and the page after it at those positions (2026-11-30).

SN0000's pages are not a good place for a first line: the novel mode draws its text in batches of lines, at a
cursor each page sets, which the prelude's template does not do.

## Dialogue lines

The prelude's template is `line(text, speaker = none, voice = none, form = 0x0)`:

```text
ジェダル "「アンタがそう言うなら従おう」"
ユトレ "「おや、僕らの本隊が敵に囲まれてしまっているね。このままでは負けてしまいそうだ」" (voice: 0x72)
ユリーシャ "「確認。現在の時代、位置、状況を教えてください」" (voice: 0x219, form: 0x1)
"問題はこれから、別動隊のオレたちがなにを目的として動くのか。"
```

- A **speaker** is a name of the prelude's `speaker` enum, the index into the names CNINIT writes: a row of six name
  forms for each character. The enum names the 91 speakers the scenes set. A name that is not an identifier, or that
  two ids share, carries its id, with the name in a comment: 市民 has three ids (`speaker_0x7b` to `speaker_0x7d`),
  ルイズ・プロア is `speaker_0x30`, and CNINIT names neither `0x76` nor `0x3e7`. エリザスレイン to メロディアーナ
  (`0xf` to `0x12`) are the first append's, and フィア, セリカ to リウイ and 魔神ストラス the second's. A line without
  a speaker is narration.
- `form` picks the name form the name plate shows, 0 (the default) to 5: ユリーシャ's form 1 is `壁画から目覚めた天使`.
  Form 0 shows the character's full name instead while the options say so (bit 0 of `G[0xc96e]`). Any other value
  shows `？？？？`; the scenes' pages in form -1 stay core statements.
- `voice` is the voice clip, played on the first of the game's voice channels at the volume of the speaker's voice
  setting. The template mutes it as the game does: while skipping, for a voice setting the player turned off, and for
  a male speaker while the options mute male voices and the scene allows it. The hero, ジェダル, has no voice.

The scene library is 天結いキャッスルマイスター's, and the subs the two games share take that game's names. The scene
header has that game's button bar at the right of the screen (the charm: nine slots for commands, which CHARMEDIT
edits, and a pin), and a hide button at the message window's lower right as 珊海王の円環's has. Pages in the novel
mode (game mode 2) draw on a text layout of their own; pages that carry furigana, span more than one `show_text` call
or belong to the novel mode's text batches stay core statements in a decompiled scene, as do pages in form -1. The
prelude lifts 12,818 of the scenes' 27,616 pages; 14,757 of the rest carry furigana.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text (252 files and about 36,800 entries for this
install). The game's text uses private-use characters (`U+E000` most, and `U+E001` to `U+E003`), which it draws with
its own font, `AGE Extend`, which the catalog ships: the prologue's first page ends `えぇ`, `U+E001` and `U+E003`,
`っ」`, drawn as a long dash. They do not show in most editors, so copy a `source` from the extracted catalog instead
of typing it; `omp text check` warns of an entry that matches nothing. A translation leaves them out or keeps them as
it likes. The names on the name plates are strings the boot tables store: an entry of `_global.toml` translates one
wherever it is drawn (`source = "ジェダル"`, `text = "Jedal"`).

A language package with SN0000's first three lines (its first page) and the name ジェダル passes `omp text check`
with no warning, and in the port, with its language chosen in the options panel, SN0000's first page is drawn in it
(2026-11-30). Nothing larger has been tried on this game.

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `fuukan-base`
accepts the kind `fuukan.tables`. It applies each file's boot tables at `fuukan.data.layered`, after the base and the
four appends have written them and before INIT2's last work reads them. Four kinds of table are written when the game
needs them, and a file's part for one comes each time the game has written it: a place's objects each time
SETFLOOROBJ has run its loaders (`fuukan.floor.loaded`: each entry to a place, the party screen closed in a
labyrinth, a load inside one), an encounter group's patterns as an encounter starts (`fuukan.encounter.loaded`), an
enemy formation's slots for each wave of a battle and each arena match (`fuukan.party.loaded`), and a studio shop's
wares at each visit (`fuukan.shop.loaded`). This one renames an item and has the studio's shop 1 hold three of a weapon; the comments give
the game's own values:

```toml
# data/shop.toml; the manifest names it with [[data]] kind = "fuukan.tables", file = "shop.toml"
[item.81]
name = "[MOD] 攻撃陣の秘伝書"            # 攻撃陣の秘伝書

[studio_shop.1.ware.2]
stock = 3                               # 1: ブラウザガ改 (item 1223)
```

A fragment can read and write the same tables (`use fuukan.globals`). The tables a file edits, by what they hold (the
generated page lists them with their fields):

| Kind | Tables |
|---|---|
| Scenes and extras | `scene`, `cg_gallery_entry`, `replay`, `music`, `bgm_position`, `room_guide`, `option_item`, `option_control`, `option_page`, `new_game_option`, `tutorial` |
| Reference | `glossary_entry`, `profile`, `rule_book_entry`, `objective` |
| People | `unit`, `speaker`, `voice_setting`, `rank`, `clothes`, `target_logic`, `routine`, `command_combination`, `formation`; `slot` through the scope `party_formation` (below) |
| Items, skills and the battle | `item`, `skill`, `card`, `battle_animation`, `battle_screen_animation`, `field_symbol` |
| The labyrinths | `place`, `place_minimap`, `map`, `object_kind`, `object_category`, `dig_table`, `land_kind`, `mob`, `world_area`; `object` through the scope `floor` and `pattern` through the scope `encounter` (below) |
| The town | `clerk`, `quest`, `arena_match`, `arena_mission`, `arena_prize`, `gem`, `trade_fact`, `brothel_girl`; `ware` through the scope `studio_shop` (below) |

```text
use fuukan.globals

item[81].name = "[MOD] 攻撃陣の秘伝書"
```

- **Tables and fields** are those of [the global reference](../../global-reference-fuukan.md), "Tables", by the names
  in its `field` column. Every table's layout, and what each of its fields holds, is in
  [封緘のグラセスタ's data tables](../../fuukan-data-tables.md).
- **A place's objects** are named through the place: `floor.1.object.1.kind` is the object kind of place 1's slot 1
  (places 1 to 182). FIELD copies the slots into its own cells as it builds the map, and a maze's SETMAZE adds its exits
  after them.
- **An encounter group's patterns** are named through the group: `encounter.1.pattern.0.weight` is the weight of group
  1's first pattern (groups 1 to 632). FIELD draws a pattern by the weights and copies its five waves' formations and
  its pack into the battle.
- **An enemy formation's slots** are named through the formation: `party_formation.101.slot.0.unit` is the unit of
  formation 101's first slot (formations 101 to 1724). The battle places the enemies from them.
- **A studio shop's wares** are named through the shop: `studio_shop.1.ware.2.stock` is how many of shop 1's ware 2 the
  shop sells before the ware runs out (shops 1 and 2). The count sold is saved, and a visit restocks by the days passed.
- **Saved fields are refused:** `scene.played` and `.seen`, `glossary_entry.read`, `profile.read`,
  `rule_book_entry.unlocked`, `objective.read` and `.state`, and `tutorial.seen`. They lie below the saved prefix, so a
  load would bring the saved value back over the edit. Change them from Lua.
- **Tables a file does not edit:** the ones the game fills for one screen when it needs them and the kind has no event
  for: EVINIT's event CGs (`event_cg`) and CSINIT's standing pictures (`standing_picture`), which some 200 scenes walk;
  PAINIT's battle packs (`pack_entry`), FSINIT's guest sorties (`guest_slot`), DUINIT's fixed battles (`battle_row`),
  BTANINIT's battle effects (`battle_effect_part`), LOINIT's first battle logic (`logic_row`), MZINIT's maze cells
  (`maze_object_cell`) and COINIT's leader sprites (`leader_sprite_set`); and the item instances (`item_instance`),
  which ADDASSET writes into the save. A fragment or a Lua hook at the loader's script reaches them.
- **The shape.** `fuukan-base` ships the kind's shape, `shapes/tables.schema.json` ([data files](../data-files.md),
  "Shapes"), so the link, `omp check` and `omp build` refuse a table, field or column the reference does not name, a
  saved field, an id or a column out of range and a value of the wrong kind, with the file's line. `omp lua-stubs
  --game fuukan` writes a copy and prints the `#:schema` line for an editor.
- **Saves.** Past those fields, no table is in a save: boot rebuilds every boot table at each start and each load, and
  SETFLOOROBJ, SETENC, SETPARTY and SETSALE write theirs at each use, so a changed value is there on an old save too,
  where the game reads it from the table. What the game copies out of a table into saved state, so that a change does
  not reach it, is listed in [the data tables](../../fuukan-data-tables.md) under each part's "What is saved": among it
  a character's start level, equipment, cards and first battle logic when it first joins, and an equipment instance's
  rolled bonuses.
- A fragment's write to a table is not saved, and it lasts until the game builds the tables again, at its next start
  at the latest. A data file's edit is made again at each boot and each place, group, formation and shop written,
  while its mod is enabled.
- **Run headless:** [example.fuukan-shop-edits](../../../oms/examples/mods/example.fuukan-shop-edits/), both its parts,
  and a place's, a group's, a formation's and a shop's part, by `ModLuaLinkTests`, on the install's INIT2,
  SETFLOOROBJ, SETENC, SETPARTY and SETSALE. In the port, the boot part is checked at the title and after a load
  (below); no scoped part has been seen in play yet, and none on native AGE (data files are port-only).

## Patch points and events

The named points ([the patch point reference](../../patch-point-reference-fuukan.md) gives each one's description and
fingerprint) sit after the loaders and handlers the appends' layers run as well, so a fragment or a Lua hook there
sees every layer's work:

| Point | Script | Where |
|---|---|---|
| `fuukan.boot.data_layered` | `INIT2.BIN` | after the base tables and the appends' (op `0x143` runs `$1$AUTORUN` to `$4$AUTORUN`) |
| `fuukan.boot.data_ready` | `INIT2.BIN` | INIT2's exit, after its own work on the tables |
| `fuukan.floor.after_loader` | `SETFLOOROBJ.BIN` | SETFLOOROBJ's exit, after the FLINIT chain, for the place in play |
| `fuukan.encounter.after_loader` | `SETENC.BIN` | SETENC's exit, after the ENINIT chain, as an encounter starts |
| `fuukan.party.after_loader` | `SETPARTY.BIN` | SETPARTY's exit, after the ESINIT chain, for each wave of a battle and each arena match |
| `fuukan.shop.after_loader` | `SETSALE.BIN` | after the SHINIT chain, at a visit to the studio, before the shop restocks |
| `fuukan.experience.before_add` | `ADDEXP.BIN` | before ADDEXP adds an award, below the level cap |

`fuukan-base` declares seven game events ([the Lua guide](../lua.md), "Game events"):

| Event | Fields |
|---|---|
| `fuukan.data.layered`, `fuukan.data.ready` | none |
| `fuukan.floor.loaded` | `place` (`field_current_place`) |
| `fuukan.encounter.loaded` | `group` (`encounter_group_selector`) |
| `fuukan.party.loaded` | `formation` (`party_formation_in_play`) |
| `fuukan.shop.loaded` | `shop` (`studio_shop_in_play`, 1 or 2) |
| `fuukan.experience.award` | `amount` (`script_argument`, read and write: the experience ADDEXP adds), `character` (`current_character_id`), `level` and `experience` (the character's, before the award) |

- A fresh boot has no place, so it does not raise `fuukan.floor.loaded`; a load of a save made inside a labyrinth
  raises it between the two boot events, as INIT2 runs SETMAPDATA (`maid.session.restoring` is true). Entering a
  place raises it twice, once from FIELD and once from SETMAPDATA.
- `fuukan.floor.loaded`, `fuukan.encounter.loaded` and `fuukan.party.loaded` come with 0 too, when the game runs the
  loader for no place, group or formation; the loader has cleared the slots and written nothing.
- `fuukan.experience.award` comes once for each award, to a character below its level cap. After a battle RESULT gives
  each character in its list who has not retired (bit 1 of `character_retired`) the battle's pool × the trade facts'
  rate (`trade_fact_exp_rate`, in tenths) × 10 / 100, at least 10. A handler that changes `amount` changes what is
  added. Each level takes (level² / 2 + 1) × 120 of experience, up to the cap, where the experience goes to 0.

Its helper changes the game through its own script, as a battle's result does, and puts back the cells it used:

- `give_experience(character, amount)` (character 1 to 99, which must have joined; amount 1 to 999999) runs `ADDEXP`.
  It adds the amount to the character's experience below its level cap and raises the level as a battle's does,
  reworking its rank and stats (CALCCC, CALCREVISE) when the level changes. It returns the character's new level and
  experience. ADDEXP raises `fuukan.experience.award`, so a handler of that event should not call it.

Every event binds on the install, and `ModLuaLinkTests` raises the boot events, the place, encounter, formation and
shop events and the helper headless, on the install's INIT2, SETFLOOROBJ, SETENC, SETPARTY, SETSALE and ADDEXP. In the
port, the [fuukan-base-events](../../../tools/drive/scenarios/port/fuukan-base-events.steps) scenario checks the boot's
events and the item's new name at the title, then saves a new game on SN0000's fourth page and loads it back: the
boot's events come again, and the helper's gift raises `fuukan.experience.award` (2026-11-30). After the shared
[fuukan-field-battle](../../../tools/drive/scenarios/fuukan-field-battle.steps) run, from a new game through the
battle at 谷底の川 and back to the field, the
[fuukan-base-events-play](../../../tools/drive/scenarios/port/fuukan-base-events-play.steps) scenario checks the
events in play: `fuukan.floor.loaded` for place 151 as the field starts and again after the battle,
`fuukan.party.loaded` for formation 101 as the battle loads its enemies, and `fuukan.experience.award` as RESULT gives
character 1 his 10 experience (2026-12-04). No run has met a field symbol's encounter or opened the studio's shop yet,
so `fuukan.encounter.loaded` and `fuukan.shop.loaded` have not been raised in the port.

## Catalogs, scenes and saves

- **Selectors.** The install ships four append catalogs (`APPEND01.AAI` to `APPEND04.AAI`, selectors 1 to 4), so a
  first mod's catalog normally gets selector 5.
- **Untested.** No 封緘のグラセスタ mod that adds a scene or a script has been tested, on either target. Start from one
  of the game's own append scenes, and test saving on native AGE as well as in the port.

## Examples

| Path | What it shows |
|---|---|
| [example.fuukan-prologue-line](../../../oms/examples/mods/example.fuukan-prologue-line/) | a line inserted before the prologue's first page |
| [example.fuukan-shop-edits](../../../oms/examples/mods/example.fuukan-shop-edits/) | a data file with a boot part (an item's name) and a shop's part (a ware's stock) |
| [example.fuukan-event-log](../../../oms/examples/mods/example.fuukan-event-log/) | a Lua mod that logs every event of `fuukan-base` and gives experience through its helper |
