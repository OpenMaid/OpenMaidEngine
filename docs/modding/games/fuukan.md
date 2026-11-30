# Modding Fuukan no Grasesta

封緘のグラセスタ-specific facts for the generic guides. The identity block (game id, engine ABI, modules, tables,
patch points) is generated on [the games page](README.md#fuukan-no-grasesta).

Script mods and text packages work for this game, through its base mod, `fuukan-base`: it names the game's cells and
carries the game's OMS toolchain. The generated page says which level the game is at.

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

## Catalogs, scenes and saves

- **Selectors.** The install ships four append catalogs (`APPEND01.AAI` to `APPEND04.AAI`, selectors 1 to 4), so a
  first mod's catalog normally gets selector 5.
- **Untested.** No 封緘のグラセスタ mod that adds a scene or a script has been tested, on either target. Start from one
  of the game's own append scenes, and test saving on native AGE as well as in the port.

## Examples

| Path | What it shows |
|---|---|
| [example.fuukan-prologue-line](../../../oms/examples/mods/example.fuukan-prologue-line/) | a line inserted before the prologue's first page |
