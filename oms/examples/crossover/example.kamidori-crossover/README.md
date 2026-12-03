# Sylphine in Kamidori (a crossover mod)

姫狩りダンジョンマイスター's シルフィーヌ (Himegari's unit 5) as a partner in 神採りアルケミーマイスター, at Kamidori's
unit 53, which the game leaves empty. It is an experiment and a showcase of the mod system, not a mod to share: its
pictures and voices are Himegari's, so the repository holds only how to make them.

## What is here

- `recipe.toml`: how `assets/` is made from an installed Himegari (`tools/asset_recipe.py`). Her 22 battle voices are
  copied as they are. Her pictures are converted to Kamidori's sizes and styles: the status art moved onto a 576-high
  canvas, the name plate and the framed bust drawn as Kamidori's are, the map sprites' green key made transparent, the
  cut-ins widened to 1024.
- `scripts/AUTO.oms`, record 0: at each boot it writes unit 53's rows (names, pictures, voices, race and
  resistances, weapon, skills, cost, level and stats), and puts `JOIN` in SCJUMP's chain.
- `scripts/JOIN.oms`: the first time the chain runs in town, she joins through UNITECH, as the game's scenes join a
  partner. It is a way to try her out; a scene of her own would replace it.
- `assets/`: made by the recipe, ignored by git. The package does not open without it, since the manifest lists
  every asset.

## Making the assets and running it

Both games must be installed (`games/himegari/`, `games/kamidori/`), with Himegari's asset index built
(`tools/parse_sys4ini.py`), Pillow installed and `Ome.Cli` built in Release. From `age-reimpl/`:

```text
py -3.11 -X utf8 tools/asset_recipe.py oms/examples/crossover/example.kamidori-crossover/recipe.toml
py -3.11 -X utf8 tools/drive.py --game kamidori port start --sandbox crossover --seed port:k1clean --mod oms/examples/crossover/example.kamidori-crossover
```

Load a save from after the town opens and enter the town: she is in the party, at level 28.

## What was checked (2026-12-02, in the port)

From the workshop save (slot 019 of `k1clean`): she joined on entering the town (join flags 3, roster 1, 2, 3, 4, 53).
The party screen listed her card with her name plate; deployed on 工匠会試験地区, the field drew her status art, map
sprite, weapon, four skills, HP 55 and level 28. A battle drew her battle picture facing the enemy, played her
attack, damage, finishing-blow and level-up voices (`SYL0639`, `SYL0649`, `SYL0656`, `SYL0657`, in the port's
timeline log), and her 防護結界Ⅰ took effect. Her STATUS window drew the framed bust and her resistances. A save made
on the field loaded back from the title with level 29, her experience and the roster as they were.

Not seen yet: her cut-ins, her room art and her backlog face. The manifest's target is `native`, but the mod has
not been run on native AGE.
