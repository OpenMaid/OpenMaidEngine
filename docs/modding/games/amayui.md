# Modding Amayui Castle Meister

天結いキャッスルマイスター-specific facts for the generic guides. The identity block (game id, engine ABI, modules,
tables, patch points) is generated on [the games page](README.md#amayui-castle-meister).

Script mods and text packages work for this game (modding level M1), through its base mod, `amayui-base`: it names
the game's cells and carries its OMS toolchain. The generated page says which level the game is at.

## Install and options

The install this guide was written against mounts five append catalogs, `APPEND01.AAI` to `APPEND05.AAI` (selectors
1 to 5), and its title screen shows `Version 1.07.0019` and the five appends' badges; its scripts are 565 base and 376
append records. Its folder also holds 104 loose scripts and eight loose pictures beside the catalogs, among them
`SC0000.BIN`. AGE opens a loose file named for a record before it reads the record from the archive, and so does the
port, so a loose script is the one that runs and the one a fragment's fingerprint names. A profile made on it in the
launcher needs nothing else, so the guides' commands take `--profile <profile>` alone. Without a profile, they take
the game's options:

| Install | Options |
|---|---|
| 天結いキャッスルマイスター | `--game amayui --game-root DIR` |

- **From source:** the conventional install is `games/amayui/` beside the repository, so `--game-root ../games/amayui`
  from `age-reimpl/`. The port is `.\run-godot.cmd -Game amayui`, with `-Mod PATH` for a mod. The driver is
  `py -3.11 -X utf8 tools/drive.py --game amayui port start --mod PATH`. Its points for the game include `title.start`
  (Game Start on the title screen), `title.quit` (Quit), `start.begin` (ゲーム開始 on GAMESTART's settings),
  `adv.next`, and `menu.save` and `menu.load`, the セーブ and ロード buttons of the column a page's right click opens
  (the driver's [天結いキャッスルマイスター points](../../../tools/drive/amayui.toml)).
- Game Start opens GAMESTART, the new game's settings (基本設定, 引継ぎ設定, 周回プレイ設定). ゲーム開始 starts the
  game at SC0000: its first step plays the prologue's narration, SN0000, in the novel mode (NOVEL, game mode 6), and
  its second the prologue's first ADV page.
- The title and GAMESTART draw the heroine's Live2D model.
- Native AGE shows Japanese dialogs, so `dialogs` and `answer` use Japanese labels. コメント編集 on a saved slot keeps
  a comment to 324 pixels at 18 for a full-width character and 9 for a half-width one: at most 18 full-width
  characters, as its prompt says.
- The menu bar, the fullscreen strip, the 終了 dialog and 設定 are the port's own.
- `use amayui.globals` names the cells by [the global reference](../../global-reference-amayui.md); a cell it does not
  name is written by its address (`G[0x3f37]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue's first ADV page, after SN0000's narration:

| Step | Value |
|---|---|
| Page | The prologue's first page (アヴァロ's `「凄いな、年代物の遺跡だ。修理の依頼を受けて正解だった」`), in `SC0000.BIN`. |
| Site | `0x1a81` |
| Fingerprint | `sha256:6a3907c8265f3f19d92434c0d355006f970b52b7da487196b6b5d36a4405130f` |

A page of this game starts at the instruction that tests the game mode (`G[0x0] == 6`, the novel mode), before it
resets the text layouts. That instruction is the site to insert a page before:

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:6a3907c8265f3f19d92434c0d355006f970b52b7da487196b6b5d36a4405130f"
use amayui.adv

before site 0x1a81 {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.amayui-prologue-line](../../../oms/examples/mods/example.amayui-prologue-line/). A
headless run of a new game reaches its line as SC0000's first page, past SN0000's narration (2026-11-29). In the
exported `SC0000.BIN` the line waits at `SC0000@0x1ad1` and the game's own first page at `SC0000@0x1b11`; the
driver's [prologue line](../../../tools/drive/scenarios/amayui-prologue-line.steps) scenario plays it on both
targets, but it has not been run yet.

SN0000's pages are not a good place for a first line: the novel mode draws its text in batches of lines, at a
cursor each page sets, which the prelude's template does not do.

## Dialogue lines

The prelude's template is `line(text, speaker = none, voice = none, form = 0x0)`:

```text
アヴァロ "「凄いな、年代物の遺跡だ。修理の依頼を受けて正解だった」"
年老いた技師 "「お、戻って来たなハーフエルフのあんちゃん。迷子になっちまったかと思ったぜ」" (voice: 0x89)
キスニル "「ふふ、機会があればお願いしよう」" (voice: 0x85, form: 0x1)
"遺跡に散乱している判別の難しい金属の塊や機械仕掛けのような遺物を見ると、自然と口がにやけてしまう。"
```

- A **speaker** is a name of the prelude's `speaker` enum, the index into the names CNINIT writes: a row of six name
  forms for each character. The enum names the 70 speakers the scenes set. A name that is not an identifier, or that
  two ids share, carries its id, with the name in a comment: カトリト has three ids (`speaker_0xa` to `speaker_0xc`)
  and フィア two (`speaker_0x2` and `speaker_0x170`). まおーさま (`0x81`) is the first append's. A line without a
  speaker is narration.
- `form` picks the name form the name plate shows, 0 (the default) to 5: キスニル's form 1 is `異国風の女騎士`. Form 0
  shows the character's full name instead while the options say so (bit 0 of `G[0xa9e2]`). Any other value shows
  `？？？？`; the scenes' pages in form -1 stay core statements.
- `voice` is the voice clip, played on the first of the game's voice channels at the volume of the speaker's voice
  setting. The template mutes it as the game does: while skipping, for a voice setting the player turned off, and for
  a male speaker while the options mute male voices and the scene allows it. The hero, アヴァロ, has no voice.

The scene library is 珊海王の円環's, and the subs the two games share take that game's names. The scene header has
this game's own button bar at the right of the screen (the charm): nine slots for commands, which CHARMEDIT edits, and
a pin, with no hide button. Pages in the novel mode (game mode 6) draw on a text layout of their own; pages that carry
furigana, span more than one `show_text` call or belong to the novel mode's text batches stay core statements in a
decompiled scene, as do pages in form -1. The prelude lifts 25,260 of the scenes' 30,079 pages; 4,741 of the rest
carry furigana.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text (343 files and about 38,100 entries for this
install). The game's text uses private-use characters (`U+E000` most, and `U+E001` to `U+E003`; a name has a
`U+E010`), which it draws with its own font, `AGE Extend`, which the catalog ships: SN0000's second line starts
`世界にて`, `U+E001` and `U+E003`, `かつて、世界の命運を分ける『三神戦争』と`. They do not show in most editors, so
copy a `source` from the extracted catalog instead of typing it; `omp text check` warns of an entry that matches
nothing. A translation leaves them out or keeps them as it likes. The names on the name plates are strings the boot
tables store: an entry of `_global.toml` translates one wherever it is drawn (`source = "フィア"`, `text = "Fia"`).

A language package with SN0000's first three lines (its first page) and the name フィア passes `omp text check` with
no warning (2026-11-29). It has not been run in the port yet, and nothing larger has been tried on this game.

## The debug menu

The title builds the developers' デバッグメニュー right after its Quit calls QUIT, which ends the game
(`TITLE@0x548`), so no retail run reaches it. `example.amayui-debug-menu` deletes that call, so Quit opens the menu.
It targets `native`: `omp export` gives a `TITLE.BIN` that opens the same menu on native AGE.

*(entries: see the main session)*

## Catalogs, scenes and saves

- **Selectors.** The install ships five append catalogs (`APPEND01.AAI` to `APPEND05.AAI`, selectors 1 to 5), so a
  first mod's catalog normally gets selector 6.
- **Untested.** No 天結いキャッスルマイスター mod that adds a scene or a script has been tested, on either target. Start
  from one of the game's own append scenes, and test saving on native AGE as well as in the port.

## Examples

| Path | What it shows |
|---|---|
| [example.amayui-prologue-line](../../../oms/examples/mods/example.amayui-prologue-line/) | a line inserted before the prologue's first page |
