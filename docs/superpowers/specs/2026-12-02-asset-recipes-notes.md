# Asset recipes: notes

**Date:** 2026-12-02
**Status:** notes for the crossover experiment's fourth step. They are not a design: nothing here is accepted, and
nothing is built beyond the experiment's own tool. The user asked, on 2026-12-02, to look at the recipe tool again at
this step, "and see about standardizing the design for it somehow or if it's only particularly useful for the
experiment"; earlier the same day they called it "useful to standardize as way to port content cross-game without
redistributing assets". A design spec would start from these notes and settle the questions in §8.
**Checked against:** the working tree of `feature/kamidori-crossover` at `7eb24573`. Each claim names the file it was
read in. Paths are relative to `age-reimpl/`.
**The question:** is a recipe (a package that ships how to make its assets from the player's own installs, not the
assets) worth a standard form in OME, or is it a tool for one experiment?

## 1. The short answer

Worth standardizing, in a smaller form than the experiment's tool:

- **It has more than one use** (§3). Crossovers between any two of the 13 games share it. So would the deferred
  region patches and text recipes of the localization design. So would a content mod that reuses the game's own
  art, cropped, mirrored or recoloured. Each ships only its author's own work.
- **The format can be game-agnostic.** 32 of the crossover's 36 pictures need only generic steps. The other four use
  the two steps that draw Kamidori's styles. An overlay of the author's own image does what those two steps do,
  and it needs no font in C# (§4.2).
- **It fits the loader as it is.** The linker can make the assets into a cache, as it already makes the link result
  (§4.4). Then a player who has the source game as one of their profiles sees the mod just work, and the package
  stays read-only.

## 2. What exists

- **The tool.** `tools/asset_recipe.py` reads `recipe = 1`, `from` and `target` game ids, `[[file]]` entries (copied
  byte for byte, optionally renamed) and `[[picture]]` entries. A picture entry names a source picture and its steps:
  `key`, `crop`, `scale`, `width`, `height`, `resize`, `canvas`, `fade`, `cut`, `mirror`, `plate` and `panel`.
  - The tool decodes the pictures with `Ome.Cli picture`, applies the steps with Pillow, and encodes the results with
    `picture --encode`. It writes them to `assets/` beside the recipe, which git ignores in the example.
  - It refuses a name the target already has, a name made twice, and a `$n$` or non-ASCII name.
  - It reads the source's base catalog only: `build/games/<game>/asset-index.json`, from `SYS4INI.BIN`. A file only an
    append holds cannot be named.
  - It checks no fingerprint, so another release of the source game would be misread silently.
- **Its one user.** `oms/examples/crossover/example.kamidori-crossover/recipe.toml`: 46 files and 36 pictures.
  - Pictures by the steps they use: 6 none, 8 `canvas` alone, 4 `key`, 4 `crop`, 4 `scale` and `crop`, 2 `height` and
    `canvas`, 2 `crop` and `cut`, 2 `crop`, `resize` and `cut`.
  - The other 4 add `plate` (the name plate, Kamidori's `CA_AA`: a banner and the name in white, drawn with a system
    font) or `panel` (the framed bust, Kamidori's `CA_AB`).
- **What the C# side has already.** The AGF decoder, `AgfEncoder` and `PngDecoder` and `PngWriter`
  (`engine/Ome.Engine/Sys4/`). A PNG stands for an AGF only as a language asset (`ModLanguageAssetLinker`; localization
  spec §12). The data export cuts and colour-keys pictures (`Ome.Cli/DataExportCommand.cs`). The engine references
  no image library.
- **The backlog item** "Asset recipes in a release" (`docs/backlog.md`, from `4c5ca630`) lists what a release form
  needs. These notes take its list as given and add where the parts would go.

## 3. Who else would use it

1. **Crossovers between any two of the games.** Every game's pictures are AGF, and its sounds OGG, WAV or xWMA
   (§5), by the asset indexes in `build/games/<game>/`. A recipe names the source by its game id, so nothing in the
   format is Himegari's or Kamidori's.
2. **Translations of pictures.** The localization design defers two features (its §12, "Later"):
   - *region patches*, which composite a small image onto a rectangle of an atlas instead of shipping the whole
     sheet;
   - *text recipes*, which render a catalog key onto a textless base image.

   Both are a recipe whose source is the package's own game. The fan translation the design studied replaces 243
   images, and ships each one whole, so whatever of the game's art surrounds the text ships with it. As region
   patches, it would ship only the translators' work.
3. **Content mods that reuse the game's art.** Today a new unit with a mirrored or recoloured enemy sprite, or a
   portrait cropped from a CG, must ship the derived picture, which is the game's art. A recipe ships the crop and
   the colours.

Not among them: upscaling packs, whose work is a model's and not a list of steps; and audio edits beyond copying,
which no recipe has needed yet.

What the three share is the project's stance elsewhere: the package carries its author's work and instructions,
and the player's own installs supply the rest. `omp text import-scripts` already runs only locally, because the
translated text is its translators' (localization spec §13).

## 4. A standard form

### 4.1 What a recipe names

- **Sources by game id and fingerprint.** For example `[source.himegari] revisions = ["sha256:…"]`, the
  `SYS4INI.BIN` fingerprints the recipe was written against, as a manifest's `[game].revisions` is (mod loader spec
  §3.3).
  - The package's own game is a source too, for translations and content mods.
  - A source install whose fingerprint is not listed is refused, and the refusal prints the installed one.
- **Asset names through the install's resolver,** so a file an append holds can be named, and the lookup is
  case-insensitive, as the loader's is.

### 4.2 The steps: generic only

- **Keep:** `key`, `crop`, `scale`/`width`/`height`/`resize`, `canvas`, `fade`, `cut` and `mirror`.
- **Add:**
  - `overlay`: composite an image at a position, above or below. The image is a file of the package (the author's
    own work, which may ship) or another source asset.
  - `mask`: take alpha from an image of the package.
  - Later, `tint` for recolours.
- **Drop** `plate` and `panel` from the format. Each draws one game's style in code, and the user's rule is that
  the engine knows nothing about a game (memory, "engine stays game-agnostic"). The author ships the banner with the
  name as a PNG overlay, and the frame as an overlay with a mask. `plate` was also the one step that needed a font
  rasterizer, which C# does not have without a library.

### 4.3 Where it sits in a package

- **`recipe.toml` at the package root,** a new content kind beside `patches/`, `scripts/`, `replace/` and `assets/`
  (mod loader spec §3.2).
- **Its outputs are listed in `[assets].names` as today,** so the append catalog's record order, and so the packed
  ids saves hold, do not depend on the recipe.
- **The manifest says the package has one** (for example `[assets] recipe = "recipe.toml"`). Unknown keys stay errors.
- **The images the steps overlay** sit in a folder of the package that the recipe names.

### 4.4 When it runs, and where the made assets go

The loader never writes into a package (mod loader spec §6.4), and a library package is shared by every profile
that enables it (launcher spec §7). So the made assets cannot go into the package's `assets/`, where the
experiment's tool puts them. Three choices:

| | When | Where | For | Against |
|---|---|---|---|---|
| a | an `OME-Tool` command the player runs | a folder package's `assets/` | the least to build | writes into a package; fails for a `.omp`; the player must run it |
| b | the linker, before it builds the append catalog | a cache of derived files | the mod just works; nothing is written into a package; `omp export` includes them | the link must find the source install (§4.5) |
| c | on each load of an asset | memory | no files at all | decodes on every load; errors appear late, mid-game |

The lean is (b), with a command an author runs to make the assets and look at them. The made assets depend only on
the recipe and the source install's fingerprint, not on the profile, so a cache in OME home
(`cache/recipes/<package id>/<hash>/`) serves every profile. A bare `--data-root` run keeps its own under
`mods/.cache`.

### 4.5 Finding the source install

- **`profile.toml` gains `[sources]`:** a game id and the profile that holds its install (or an install root). The
  launcher fills it from the player's profiles of that game, and shows "needs 姫狩りダンジョンマイスター" on a package
  whose source the player lacks.
- **A bare run** names it on the command line, for example `--source-root himegari=PATH`.
- **`OME-Tool` takes the same.**
- **A missing source is a link error** that names the game and how to supply it. Today the failure is a bare
  `assets.names: 'X' has no assets/X`.

### 4.6 The C# side

- **What the steps need:** resampling with premultiplied alpha (Lanczos, as the tool does), compositing and masks.
  Each is a short routine over `RgbaImage` with no library.
- **Matching Pillow byte for byte is not a goal.** Tests would check each step on synthetic images, and the
  crossover's pictures by eye on both targets, as now.

### 4.7 Reporting

The link report lists each made asset, with its recipe entry and its source game. `omp check` reports a package
whose source is missing as not ready, not as broken.

## 5. What stays hard

- **Taste is the author's.** A recipe makes another game's character fit only as well as its author's crops and
  numbers. The format cannot help with that.
- **A source game's other releases.** A fan translation's install of the source has another fingerprint, and its
  pictures may differ. The recipe lists each fingerprint it was checked against, and the player must have one of
  them.
- **Sounds across engine generations.** 封緘のグラセスタ, 天冥のコンキスタ and 天結いラビリンスマイスター keep
  their voices as xWMA (`.XWM`). The port recognizes a clip as xWMA by its content and decodes it through FFmpeg
  (`docs/engine-re.md`, "xWMA"). Whether the older AGE builds, which play through DirectSound, can play one is not
  known. A crossover from one of these games into an older one would need a conversion step, and so an encoder in
  C#.
- **Voices tied to lines.** A voice clip carries its line, so a recipe that copies scene voices brings the source
  game's text along in effect. The crossover avoided it (its README). The format cannot tell a battle cry from a
  line.

## 6. Effort, roughly

Milestones, if it goes ahead:

0. The format and the C# steps, with tests, and an `OME-Tool` command that replaces the Python tool.
1. The manifest key, the linker making the assets into the cache, `[sources]` and the engine flag, and `omp
   check`/`omp export`.
2. The launcher: "needs a source" on a package, and filling `[sources]` from the player's profiles.
3. A modding guide page, the crossover converted (its plate and frame drawn as overlays), and the Python tool
   retired.

Region patches for translations would come later, on the same steps.

## 7. If it stays an experiment

The Python tool keeps working from a checkout, and the crossover keeps its recipe. The backlog item would then be
reworded as an idea for later, or dropped, so that nothing the branch surfaced is left open when it merges (memory,
"handle surfaced work before merge").

## 8. Questions a design would settle

1. **Standardize, or keep it for the experiment?** The lean is to standardize (§1).
2. **When the assets are made:** at link time into a cache (the lean), or only by a command.
3. **The game-styled steps:** drop `plate` and `panel` for overlays of the author's own images (the lean), or keep
   game styles as data a base mod provides.
4. **Translations:** whether region patches and text recipes are in the first version, or later (the lean: later).
5. **Where the cache lives:** in OME home for every profile (the lean), or in each profile.
