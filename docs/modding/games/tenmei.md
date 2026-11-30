# Modding Tenmei no Conquista

天冥のコンキスタ-specific facts for the generic guides. The identity block (game id, engine ABI, modules, tables,
patch points) is generated on [the games page](README.md#tenmei-no-conquista).

Script mods and text packages work for this game, through its base mod, `tenmei-base`: it names the game's cells and
carries the game's OMS toolchain. The generated page says which level the game is at.

## Install and options

The install this guide was written against mounts four append catalogs, `APPEND01.AAI`, `APPEND02.AAI`,
`APPEND03.AAI` and `APPEND11.AAI` (selectors 1, 2, 3 and 11), and its title screen shows `Version 1.07.0016` and the
badges of the first three; its scripts are 336 base and 269 append records. Its folder also holds 94 loose scripts and
18 loose pictures beside the catalogs, among them `INIT2.BIN` and `SC2000.BIN`. AGE opens a loose file named for a
record before it reads the record from the archive, and so does the port, so a loose script is the one that runs and
the one a fragment's fingerprint names. A profile made on it in the launcher needs nothing else, so the guides'
commands take `--profile <profile>` alone. Without a profile, they take the game's options:

| Install | Options |
|---|---|
| 天冥のコンキスタ | `--game tenmei --game-root DIR` |

- **From source:** the conventional install is `games/tenmei/` beside the repository, so `--game-root ../games/tenmei`
  from `age-reimpl/`. The port is `.\run-godot.cmd -Game tenmei`, with `-Mod PATH` for a mod. The driver is
  `py -3.11 -X utf8 tools/drive.py --game tenmei port start --mod PATH`. Its points for the game include `title.start`
  (GAME START on the title screen), `title.quit` (QUIT), `start.previous` and `start.next` (the scenario card's arrows
  on GAMESTART), `start.begin` (the card's name plate, which starts its scenario) and `adv.next` (the driver's
  [天冥のコンキスタ points](../../../tools/drive/tenmei.toml)).
- GAME START opens GAMESTART: the new game's settings on the left, the scenario cards on the right. A new profile shows
  the newest card, the third (天上決戦編); two clicks on its left arrow reach メインシナリオ, and its name plate starts
  the game in the camp. The camp plays the prologue, scene 0 in SC0000, which sends the game to the novel mode (NOVEL,
  game mode 2) for its narration, SN0000. The narration's end plays scene 1, which sends the game to the field for the
  first stage, and the field's start plays SC2000, 序説開始: the first ADV page.
- Native AGE shows Japanese dialogs, so `dialogs` and `answer` use Japanese labels.
- The menu bar, the fullscreen strip, the 終了 dialog and 設定 are the port's own.
- `use tenmei.globals` names the cells by [the global reference](../../global-reference-tenmei.md); a cell it does not
  name is written by its address (`G[0x3f37]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the first ADV page of a new game, after SN0000's narration:

| Step | Value |
|---|---|
| Page | The first stage's opening page (クラウス's `「来るべき時が来たか……」`), in `SC2000.BIN`. |
| Site | `0xf34` |
| Fingerprint | `sha256:9ce3661c5b260b32e45dab94dfd825dc4aa35ac7d4e9402f0b7ce4cf658756ba` |

A page of this game starts at the instruction that tests the game mode (`G[0x0] == 2`, the novel mode), before it
resets the text layouts. That instruction is the site to insert a page before:

```text
oms 1
patch "SC2000.BIN" fingerprint "sha256:9ce3661c5b260b32e45dab94dfd825dc4aa35ac7d4e9402f0b7ce4cf658756ba"
use tenmei.adv

before site 0xf34 {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.tenmei-prologue-line](../../../oms/examples/mods/example.tenmei-prologue-line/). A
headless run of a new game reaches its line as SC2000's first page, past SN0000's narration (2026-11-30). In the
exported `SC2000.BIN` the line waits at `SC2000@0xf84` and the game's own first page at `SC2000@0xfc4`; the driver's
[prologue line](../../../tools/drive/scenarios/tenmei-prologue-line.steps) scenario plays it in the port, which draws
the line and the page after it at those positions (2026-11-30). It has not been run on native AGE yet.

SN0000's pages are not a good place for a first line: the novel mode draws its text in batches of lines, at a
cursor each page sets, which the prelude's template does not do.

## Dialogue lines

The prelude's template is `line(text, speaker = none, voice = none, form = 0x0)`:

```text
クラウス "「来るべき時が来たか……」"
ヘルミィナ "「それで、これからどうするつもり？」" (voice: 0x163)
セルージュ "「っ、な、なんで居場所がバレてるの！？」" (voice: 0x204, form: 0x1)
"男の言葉を受け、対面に座っていた睡魔が口を開く。"
```

- A **speaker** is a name of the prelude's `speaker` enum, the index into the names CNINIT writes: a row of six name
  forms for each character. The enum names the 62 speakers the scenes set. A name that is not an identifier carries
  its id, with the name in a comment: レジ―ニア is `speaker_0x4`, and her `レジ―ニア？` is `speaker_0x239`;
  オルガ＝ニザ＝カイト, ベルガ・プロア and ニル・デュナミス are the others. リリィ is the first append's, ラムエル
  to カミラ and the speakers after them the second's, マルティーナ to デムト the third's and くぷ子 the fourth's
  (`$11$`). A line without a speaker is narration.
- `form` picks the name form the name plate shows, 0 (the default) to 5: セルージュ's form 1 is `小柄な睡魔`. Form 0
  shows the character's full name instead while the options say so (bit 0 of `G[0xcd31]`). Any other value shows
  `？？？？`; the scenes' pages in form -1 stay core statements.
- `voice` is the voice clip, played on the first of the game's voice channels at the volume of the speaker's voice
  setting. The template mutes it as the game does: while skipping, for a voice setting the player turned off, and for
  a male speaker while the options mute male voices and the scene allows it. The hero, クラウス, has a voice in few
  lines: 13 of those the prelude lifts, all in the third append's `$3$SC0020`.

The scene library is 封緘のグラセスタ's with this game's cells, and the subs the two games share take that game's
names; it has no lookups of standing pictures or event CGs. The scene header is the game's own: a panel of nine
buttons beside the message window (hide, voice replay, skip, read skip, auto, history, menu, quick load and quick
save). Pages in the novel mode (game mode 2) draw on a text layout of their own; pages that carry furigana, span more
than one `show_text` call or belong to the novel mode's text batches stay core statements in a decompiled scene, as do
pages in form -1. The prelude lifts 26,707 of the scenes' 29,078 pages; 2,326 of the rest carry furigana.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text (191 files and about 33,000 entries for this
install). The game's text uses private-use characters (`U+E000` most, and `U+E001` to `U+E003`), which it draws with
its own font, `AGE Extend`, which the catalog ships: SC2000's first page ends `来たか`, `U+E000` twice and `」`, drawn
as `……`. They do not show in most editors, so copy a `source` from the extracted catalog instead of typing it;
`omp text check` warns of an entry that matches nothing. A translation leaves them out or keeps them as it likes. The
names on the name plates are strings the boot tables store: an entry of `_global.toml` translates one wherever it is
drawn (`source = "クラウス"`, `text = "Klaus"`).

A language package with SN0000's first two lines (its first page), SC2000's first page and the name クラウス passes
`omp text check` with no warning, and in the port, with its language chosen in the options panel, both pages are drawn
in it, the name plate too (2026-11-30). Nothing larger has been tried on this game.

## Catalogs, scenes and saves

- **Selectors.** The install's append catalogs have the selectors 1, 2, 3 and 11, so a first mod's catalog normally
  gets selector 4, the lowest free one, and its record 0 runs at boot after the third append's `AUTORUN` and before
  the fourth's.
- **Untested.** No 天冥のコンキスタ mod that adds a scene or a script has been tested, on either target. Start from
  one of the game's own append scenes, and test saving on native AGE as well as in the port.

## Examples

| Path | What it shows |
|---|---|
| [example.tenmei-prologue-line](../../../oms/examples/mods/example.tenmei-prologue-line/) | a line inserted before the first stage's opening page |
