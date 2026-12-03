# Sylphine and Colette in Kamidori (a crossover mod)

姫狩りダンジョンマイスター's シルフィーヌ and コレット (Himegari's units 5 and 10) as partners in 神採りアルケミーマイスター,
at Kamidori's units 53 and 54, which the game leaves empty. They join in a scene of their own the first time the
party enters town. It is an experiment and a showcase of the mod system, not a mod to share: its pictures and voices
are Himegari's, so the repository holds only how to make them.

## What is here

- `recipe.toml`: how `assets/` is made from an installed Himegari (`tools/asset_recipe.py`). Each one's 22 battle
  voices and the voice-setting preview are copied as they are. The pictures are converted to Kamidori's sizes and
  styles: the status art moved onto a 576-high canvas, the name plate and the framed bust drawn as Kamidori's are, the
  map sprites' green key made transparent, and the cut-ins widened to 1024. Four scene pictures each, in Kamidori's
  scene sprites' names (`CS053AAA`..`AAD`, `CS054AAA`..`AAD`): シルフィーヌ's cropped to Kamidori's height, コレット's
  as they are; the first of each is its profile portrait too. コレット's small, battle and backlog faces are cut from
  her Himegari faces (`CA010`). In all, 46 files copied and 36 pictures made.
- `scripts/AUTO.oms`, record 0: at each boot it writes units 53 and 54's rows (names, pictures, voices, race and
  resistances, weapon, skills, cost, level and stats), voice settings 33 and 34, character profiles 60 and 61, and
  `MEET` in the scene registry at decision `0x2500`, a decision no script of the game uses; it puts `JOIN` in SCJUMP's
  chain and `CLASS` among the class-change rules.
- `scripts/JOIN.oms`: a rule of SCJUMP's chain. The first time the chain runs in town (not at the stage list), while
  the two are not both in the party and their scene has not played, it asks for decision `0x2500`, as the game's own
  rules ask for a scene. A save made with step 2's JOIN, which joined them with no scene, has both in the party, so
  the scene does not play there.
- `scripts/MEET.oms`: their scene. Its header, from the ADV handlers to the code that restores a load, is
  `$3$SC2800`'s, copied unchanged but for the scene's own id, so the player can open the menu, save in it and load
  back into it. In the town square コレット and シルフィーヌ have just arrived from another world; they are `？？？？`
  until they give their names, which marks them as speakers the player has met and so unlocks their profiles. Then
  both join in one UNITECH run, a notice says so, and the scene returns to town as every scene returns. Its lines are
  this mod's own and have no voices, since Himegari's voiced lines would bring Himegari's text; ウィル's carry the
  placeholder `WIL999.OGG` that the game's scenes give his.
- `scripts/CLASS.oms`: their class changes, at Himegari's levels and with its titles: シルフィーヌ's 聖王女 (50, with
  光燐衝撃) and 覚醒した聖王女 (80), コレット's 探索の幼馴染み (25), 疾走の幼馴染み (40) and 忍の幼馴染み (70).
- `scripts/PROFILE.oms`: the profiles' biographies. They are this mod's own lines; Himegari's biographies stay in
  Himegari.
- `assets/`: made by the recipe, ignored by git. The package does not open without it, since the manifest lists
  every asset.

**Numbers.** Kamidori's partners are stronger than Himegari's, so AUTO and CLASS carry Himegari's values over by one
rule: stats ×1.55, growth ×1.5 (HP ×1.1, FS ×1.25) and party cost ×1.25, each rounded half up; movement as it is.
Weapon, skills and resistances are the nearest Kamidori has; AUTO's comments say which.

## Making the assets and running it

Both games must be installed (`games/himegari/`, `games/kamidori/`), with Himegari's asset index built
(`tools/parse_sys4ini.py`), Pillow installed and `Ome.Cli` built in Release. From `age-reimpl/`:

```text
py -3.11 -X utf8 tools/asset_recipe.py oms/examples/crossover/example.kamidori-crossover/recipe.toml
py -3.11 -X utf8 tools/drive.py --game kamidori port start --sandbox crossover --seed port:k1clean --mod oms/examples/crossover/example.kamidori-crossover
```

Load a save from after the town opens and enter the town: their scene plays, and after it they are in the party,
シルフィーヌ at level 28 and コレット at 15.

On native AGE, export the package's catalog and overlay it on a scratch copy of the install (`native_scratch.py` in
`docs/tools-reference.md`):

```text
dotnet run --project engine/Ome.Cli -c Release --no-build -- omp export --output-dir build/kamidori-crossover-export --mod oms/examples/crossover/example.kamidori-crossover --game kamidori
py -3.11 -X utf8 tools/native_scratch.py --game kamidori --name crossover --replace --overlay build/kamidori-crossover-export/APPEND04.AAI --overlay build/kamidori-crossover-export/APPEND04.ALF
py -3.11 -X utf8 tools/drive.py --game kamidori native start --exe build/games/kamidori/native-scratch-crossover/AGE.EXE --sandbox crossover --seed native:k1clean
```

## What was checked (2026-12-02)

From the workshop save (slot 019 of `k1clean`), with step 1 (シルフィーヌ alone): she joined on entering the town. The
party screen listed her card with her name plate; deployed on 工匠会試験地区, the field drew her status art, map
sprite, weapon, four skills, HP and level. A battle drew her battle picture facing the enemy, played her attack,
damage, finishing-blow and level-up voices (`SYL0639`, `SYL0649`, `SYL0656`, `SYL0657`, in the port's timeline log),
and her 防護結界Ⅰ took effect. Her STATUS window drew the framed bust and her resistances. A save made on the field
loaded back from the title with level, experience and the roster as they were.

With step 2, from the same save:

- Both joined on entering the town (roster 1, 2, 3, 4, 53, 54; levels 28 and 15), and both stand in the workshop.
- 情報 → キャラクター一覧 lists シルフィーヌ and コレット on its second page with portrait, race, sex, epithet and
  biography.
- 設定 → キャラ個別設定 lists both after the game's own settings, in their colours, with 再生 buttons and `？？？` as the
  voice actress; turning コレット's voice off set her mute flag.
- In a new sandbox whose starting levels were raised to 50 and 40 before the join, the first join's class-change run
  gave シルフィーヌ 聖王女 (cost, stats and 光燐衝撃 as CLASS says) and コレット 探索の幼馴染み and 疾走の幼馴染み. コレット's
  party card and small face, her field status art, map sprite, weapon, skills (探索, 開錠, 再行動) and her detail window
  (resistances, stats) were drawn.

With step 3, from the same save, in the port and on native AGE:

- Entering the town played MEET: the town square, コレット's and シルフィーヌ's pictures changing with their lines,
  name plates reading `？？？？` until their introductions and their names after, and the join notice. Of four frames
  compared, native AGE's and the port's differed by more than 24 levels in at most 218 of 589,824 pixels.
- A save made in the scene loaded back into it (the port: from the title after a restart; native AGE: from the
  menu), at the same page with its picture.
- At its end both had joined (roster 1, 2, 3, 4, 53, 54; levels 28 and 15), the scene's story flag and its viewed
  flag were set, and the party was back in town. Entering the town again did not play it again.

Not seen yet: コレット in battle (her battle picture and voices), a class change at a level-up in battle, either one's
cut-ins, room art and backlog face, the preview voice playing, and the mute flag after a restart; on native AGE,
anything but the scene and the join; and a save made in the scene on one target loaded on the other. Their voice
actress is left empty.
