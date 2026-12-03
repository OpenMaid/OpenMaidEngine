# Asset recipes design

**Date:** 2026-12-03
**Status:** a draft, not accepted, and held. On 2026-12-03 the user set finalizing it aside until after a 1.0 release;
the backlog item "Asset recipes in a release" says why and when to reopen it. Nothing in it is built beyond the
experiment's tool, `tools/asset_recipe.py`. An agent reviewed it against the repository the same day, and §15 says
what that changed.
**How it came about:** the crossover experiment's fourth step. The notes
`docs/superpowers/specs/2026-12-02-asset-recipes-notes.md` looked at the experiment's tool again and leaned towards
standardizing it. They ended by asking "Should I write the design spec to standardize recipes along those lines?",
and on 2026-12-03 the user answered "Ok, go ahead and write up the standardization spec". This spec takes the notes'
leans (their §8) as its starting points. §12 lists the choices it makes, and marks where it departs from a lean or
from the backlog item.
**Checked against:** `91244beb` on `feature/kamidori-crossover`. Code references name files and members, not lines.
Paths are relative to `age-reimpl/`; a short path is under `engine/`.
**Builds on:**
- the mod loader design (`docs/superpowers/specs/2026-11-03-mod-loader-design.md`, cited as "loader §n");
- the launcher design (`docs/superpowers/specs/2026-11-15-launcher-design.md`, "launcher §n");
- the modding-from-a-release design (`docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`,
  "release §n");
- the localization design's assets (`docs/superpowers/specs/2026-11-10-localization-design.md` §12).

It changes none of their rules. It adds a content kind to packages, a step to the link, a table to `profile.toml`, a
command group to the mod tool, and a check to the launcher.

## 1. Purpose and scope

### 1.1 The problem

A mod that brings one game's character into another needs the first game's pictures and voices, and the project
ships no game's assets. The crossover example solves this with a recipe: `recipe.toml` lists the source game's files
to copy and the pictures to convert, step by step, and `tools/asset_recipe.py` makes the package's `assets/` from an
installed copy of the source game. The repository holds only the recipe.

The tool works only for the experiment:

- it needs a checkout, Python with Pillow and a built `Ome.Cli`, so a player with a release cannot run it;
- it writes into the package's `assets/`, which the loader never does (loader §6.4), and which cannot work for a
  `.omp` or for a library package that several profiles share (launcher §7);
- a package whose assets are not made yet fails with a bare `assets.names: 'X' has no assets/X`
  (`ModLayout.Classify`);
- it checks no fingerprint, so another release of the source game would be misread silently;
- two of its steps, `plate` and `panel`, draw Kamidori's styles in code, and the user's rule is that the engine knows
  nothing about a game (memory, "engine stays game-agnostic").

### 1.2 What this design delivers

- **A recipe is a package's content kind** (§5): `recipe/recipe.toml` with the images it overlays, in a format that
  names no game but by its id, and steps that are generic.
- **The engine makes the assets when it starts** (§6). The linker makes a package's recipe into a store in the
  profile, and the made assets join the package's append catalog as its new assets do today. A player who has the
  source game sees the mod work, and nothing is written into a package.
- **The checks say what a package needs** (§6.3). `omp check` and the launcher report a package whose source game is
  missing as not ready, with how to supply it, and make nothing.
- **The source game is found** through `profile.toml`'s new `[source_installs]` table, which the launcher fills from the
  player's profiles (§6.4, §8), or through `--source-root` on a command line.
- **The mod tool makes and checks recipes** from a release (§7): `OME-Tool omp recipe make` and `check`. `omp check`,
  `build`, `export` and `explain` know recipes.
- **Made assets are never shipped** (§6.7). A package whose `assets/` holds a file its recipe makes does not open,
  and `omp recipe make` writes nowhere inside a package.
- **The crossover example uses it** (§11, M3), and the Python tool is retired.

### 1.3 Not in this design

- **Translations' region patches and text recipes** (localization §12, "Later"). They are the same mechanism with
  the package's own game as the source, but they override an existing asset, by language. Version 1 makes new assets
  only (§6.1). §13 says what they would add.
- **Drawing text.** No step draws text. A name on a plate is part of an image the author ships (§5.5).
- **Recolouring** (`tint`). No recipe needs it yet. §13 has it.
- **Converting sounds.** A sound is copied as it is. 封緘のグラセスタ, 天冥のコンキスタ and 天結いラビリンスマイスター keep
  their voices as xWMA, and whether an older AGE plays one is not known (the notes' §5). A recipe that copies one into
  an older game is the author's risk, and §13 has the conversion.
- **Native AGE making assets.** Native AGE never runs a recipe. `omp export` writes the made assets into the
  package's append catalog, as it writes new assets today (§6.6).

## 2. What the code gives to build on

- **Packages.**
  - `ManifestReader.Parse` reads a manifest into `ModManifest`. `TableReader` refuses every unknown key, and each new
    table or folder has needed a new format version: the current one is 5 (`ModManifest.CurrentOmpVersion`).
  - `ModLayout.Classify` sorts a package's files by their top folder, puts any other file in a note ("is outside the
    package layout and is ignored"), refuses a PNG in `assets/` outside a language folder, and refuses a name in
    `[assets].names` without its `assets/` file.
  - `ModLayout.ChangesNoContent`, and so `ModPackage.PresentationOnly`, which save stamps record, counts `assets/`
    files among a package's content.
  - `ModPackage.ComputeHash` hashes every entry, notes included.
- **The link.** Three callers run `ModLinker.Link`:
  - `ModStack.Prepare` at an engine start. It computes the cache key (`ModLinkCache.ComputeKey`), and on a miss
    links and writes the cache (`ModLinkCache.Write`). The cache keeps eight entries and removes none younger than an
    hour. The key ends with the machine value (`ModLinkBase.MachineValue`), so an entry another machine wrote is
    never used (launcher §5.3).
  - `ModInspection.Inspect`, below.
  - `omp build` (`OmpCommands.Build`), which links the package before it packs every entry of it.

  `ModCatalogBuilder.Build` reads each new asset's bytes from its package (`mod.ReadAll(file.File)`) into the mod's
  append catalog, after its scripts, in `[assets].names` order.
- **Inspection.** `ModInspection.Inspect` links without writing a cache, selectors or diagnostics. The launcher's link
  check (`LinkComposition.Link`), `omp check`, `explain`, `export`, `lua-stubs`, the `omp text` commands and `locate`
  link through it. `omp check` prints its report (`OmpCommands.CheckReport`).
- **Installs.**
  - `Sys4AssetCatalog.Load` mounts an install's catalog and its `APPENDnn` catalogs; `Sys4AssetStore` reads a record.
    `ResolveMountedName` finds a name in the base or an append (`$n$NAME`).
  - An install's fingerprint is `OmsPatchPlan.FingerprintOf` over its `SYS4INI.BIN` (`ModLinkBase.ForInstall`,
    `RunResolver.CheckInstall`, `Installs`), and `GameCatalogIdentity.ReadSys4IniHeader` tells which game it is.
  - The fingerprint covers `SYS4INI.BIN` alone. It tells one release from another, and it "only detects that the
    catalog changed" (launcher §4.3). That is why the link cache keys on the bytes of every script it reads.
  - `omp text import-scripts` already opens a second install (`--from`).
- **Pictures.**
  - `AgfDecoder.Decode` returns an `RgbaImage` (tightly packed, top-down RGBA8, straight alpha). It refuses a BMP
    stored under an AGF name unless asked (`--allow-bmp-as-agf`).
  - `AgfEncoder.Encode` writes type 1, or type 2 with an alpha plane, 8-bit palette or 24-bit, each section LZSS or
    stored. `PngDecoder` (straight alpha, sides up to 16384) and `PngWriter` exist.
  - `RgbaSurfaceOps` fills, colour-keys and copies rectangles. Its `ScaleCopyRect` shrinks by area as AGE does. The
    renderers composite into the screen (`SoftwareAffineRasterizer`, `AgeGlyphMaskCompositor`).
  - Nothing resamples with a Lanczos filter or composites one `RgbaImage` onto another. The engine references no image
    library: the engine and the mod tool are NativeAOT programs (release §6.4).
- **Commands.**
  - `ToolCommands` holds the commands `Ome.Cli` and `OME-Tool` share; `OmpCommand.Run` dispatches the `omp` verbs to
    `OmpCommands`.
  - `CommandInputs.Open` resolves `--data-root`, `--profile` and the game options through `RunResolver`. Every
    command needs the package's own install.
- **Profiles.**
  - `ProfileFile` reads `profile.toml`. `ome_profile` must be 1 and unknown keys are errors. Its tables are
    `[install]`, `[mods]`, `[launch]` and the free-form `[launcher]`, which the engine ignores.
  - The launcher writes the file through `ProfileDocuments`, always at the current version.
  - A network path a profile names opens only once this machine's player approved it (`RootSafety`,
    `UnapprovedNetworkPaths`, launcher §5.2 and §12). A link inside a root is allowed (the user's decision,
    2026-11-16).
- **Machine state.** `MachineState` keeps this machine's own state outside OME home and every data root, in Godot's
  user folder for the project: the approved network locations and the machine value.
- **The launcher.**
  - `ProfileChecks.Run` returns rows (`ProfileCheck`: kind, status, message), in `ProfileCheckKind`'s order: Install,
    Fingerprint, Root, Packages, Link, Lock.
  - Play is off when a row failed. Under `on_failure = "skip"`, a failed link is a warning (launcher §8.5).
  - Discovery reads only manifests, skips dot-folders, and opens and hashes only the enabled packages (launcher §5.3).
- **Saves.**
  - `ModSaveStamp` records the link key, the order, the selectors, and each mod's id, version, package hash and
    whether it is presentation only.
  - A load compares the mods, their order and the selectors, not the key (`ModSaveStamp.Compare`), and only warns
    (loader §8).

## 3. Decisions

### 3.1 The user's

- **Standardize the recipe** (2026-12-03, "Ok, go ahead and write up the standardization spec"). This answered the
  notes' question, which came with these leans: generic steps with the author's own images in place of `plate` and
  `panel`, assets made at link time, translations later, and a store shared by profiles. §12 departs from the last
  one and asks again.
- **The motive** (2026-12-02): "useful to standardize as way to port content cross-game without redistributing
  assets".
- **The engine knows nothing about a game** (2026-11-16; memory, "engine stays game-agnostic").
- **The profile's table is `[source_installs]`** (2026-12-03, "Yes, rename it"). The draft called it `[sources]`,
  which read as part of the recipe format and so as a path a shared mod would carry (§6.4).

### 3.2 This design's

- **The steps are generic, and a picture's game-styled parts are images the author ships** (§5.5).
- **The engine's start makes the assets, into a store in the profile** (§6.2). The store is keyed by what the assets
  are made from, so a change elsewhere in the stack does not make them again. A check makes nothing: it says whether
  the assets are made (§6.3).
- **A missing source makes a package not ready, not broken.** A check reports it with how to supply it. The engine's
  start fails the package, as it fails one for any link error (§6.1, §6.3).
- **A recipe makes new assets only** (§6.1). An override by recipe waits for translations (§13).
- **A source is read without its overlays** (§5.2). The recipe's coordinates were checked against the release its
  `revisions` name, not against a patch over it.
- **The recipe's key covers the bytes it reads** (§6.1), since the fingerprint covers only `SYS4INI.BIN`.
- **The manifest names the source games** (§5.1). So the launcher can say what a package needs from its index of
  manifests, without opening the package.
- **The source install must be reachable at each link,** as the profile's own install must be (§6.4).

## 4. Terms

- **Recipe:** `recipe/recipe.toml` in a package, with the images it uses.
- **Source:** a game a recipe reads, by its game id. The package's own game may be one.
- **Source install:** an install of a source game, found through `[source_installs]` or `--source-root`.
- **Made asset:** an asset a recipe makes: a copied file or a converted picture.
- **Step:** one operation on a picture.
- **Reference:** how a recipe names an image or a file: a file of the package under `recipe/`, or an asset of a
  source.
- **Store:** where a profile keeps made assets, `mods/.made/` in its root.
- **Stand-in:** an empty record that a check's link puts in place of a made asset when it makes nothing (§6.3).

## 5. The recipe

### 5.1 In the package

```text
<mod>/
├── manifest.toml
├── recipe/
│   ├── recipe.toml        the recipe
│   └── *.png              images its steps start from, overlay or mask with (§5.5)
└── …
```

```toml
omp = 6

[game]
profile = "kamidori"
target = "native"

[assets]
names = ["SYL0629.OGG", "CS053AZA.AGF", …]   # made assets are listed as every new asset is

[recipe]
sources = ["himegari"]                       # every game the recipe reads, its own game included when it reads it
```

- **Format version 6.** `[recipe]` is a new table and `recipe/` a new folder, so they need `omp = 6`, as each table
  and folder before them needed its version (§2). A version 6 reader reads the older versions. Before version 6,
  `recipe/` is outside the layout, and so a note, as today.
- **`[recipe] sources`** lists the source game ids, at least one, each a known game. They must match the recipe's
  `[source.*]` tables exactly, or the package is refused.
- **From version 6, `[recipe]` and `recipe/recipe.toml` come together.** A package with one has the other.
- **`ModLayout.Classify` reads `recipe/recipe.toml` when the package opens.** It reads the format only (§5.2 to
  §5.5), without the sources. So the made names are known wherever the package is opened, `omp build` included.
- **`recipe/` holds `recipe.toml` and the PNGs it names.** Any other file there is a note ("is not used by the
  recipe"), as a file outside the layout is.
- **A package without `[game]` has no recipe,** just as it has no `assets/` (`ModLayout`, localization §11.1).
- **The made assets are in `[assets].names`, and the two agree both ways.**
  - Every name the recipe makes is in `[assets].names`.
  - Every name in `[assets].names` has an `assets/` file or a recipe entry.
  - Either gap is an error.

  So the append catalog's record order, and the packed ids that saves hold, are the manifest's, as for every new
  asset (loader §4.4). A made asset has no file in `assets/` (§6.7).
- **A package with a recipe changes content.** `ChangesNoContent` counts a recipe as it counts `assets/` files. So a
  package with a recipe and a language is never stamped presentation only (§6.8).

### 5.2 Sources

```toml
recipe = 2

[source.himegari]
revisions = ["sha256:…"]          # the SYS4INI.BIN fingerprints the recipe was made against
```

- **`recipe = 2`.** Version 1 is the experiment's tool's format. The engine refuses it, and the message says what
  changed (§11, M3 converts the crossover's).
- **`revisions` is required, and not empty.** A source install whose fingerprint is not listed is refused. The
  refusal prints the installed fingerprint, as a refusal by `[game].revisions` does (loader §3.3). A recipe crops at
  fixed coordinates, so another release of the source would make wrong pictures without an error.
- **A source install is read without its overlays:** its `SYS4INI.BIN`, archives and `APPENDnn` catalogs. A profile's
  `[install] overlays` hold loose files, often a fan translation's, and a recipe's coordinates were checked against
  the release that `revisions` names, not against a patch over it.
- **The fingerprint names the release, and the key covers the bytes.** The fingerprint is over `SYS4INI.BIN` alone
  (§2), so two installs of one release could still hold different archive bytes. The recipe's key covers every
  source record the recipe reads (§6.1), as the link cache covers every script it reads.
- **The package's own game as a source** is read from the profile's own install, without its overlays, and its
  fingerprint must be listed too.
- **A package never names a path.** It names a source by its game id and releases only. Where a player's copy is
  installed is the player's own: `[source_installs]` in their `profile.toml`, or `--source-root` (§6.4).

### 5.3 Entries

```toml
[[file]]                          # copied byte for byte
name = "SYL0629.OGG"              # the made asset; from = "…" when the source's name differs

[[picture]]                       # decoded, converted, encoded as an AGF
name = "CS053AZA.AGF"
from = "CS005ZA.AGF"
steps = [ { canvas = [300, 576], anchor = "bottom" } ]
```

- **`name`** is the made asset's name, by the rule for `[assets].names` (`ManifestReader`). A picture's name ends in
  `.AGF`. A name the package's game has is refused, because a recipe makes new assets only (§6.1). A name made twice
  is refused.
- **`from`** names what the entry starts from (§5.4).
  - A file's `from` is a source asset, and defaults to its `name`.
  - A picture's `from` is a source asset, or a `recipe/` PNG that the steps put source assets on (for example, an
    author's background under a game's sprite).
- **A source picture** is an AGF, or a PNG by its signature (some later games store PNG records). A BMP stored under
  an AGF name is refused, as the engine refuses one unless asked (§2).
- **The steps** run in order (§5.5). A picture without steps is decoded and encoded again.
- **Bounds:** at most 4096 entries in a recipe, and 32 steps in a picture (§9).

### 5.4 References

A reference names an image or a file in one of three forms:

| Form | Names |
|---|---|
| `recipe/<path>` | a PNG of the package, under `recipe/` |
| `<game>:<name>` | the asset `<name>` of the source `<game>` |
| `<name>` | the asset `<name>` of the recipe's only source; an error when it has several |

- **A `<name>`** is any name the source's catalog resolves (`ResolveMountedName`), looked up as the catalog looks up
  names: case-insensitively, in the base, then in its appends. `$n$NAME` names append `n`'s record.
- **A name holds neither `/` nor `:`,** so the three forms cannot be confused.
- **A made name** follows the rule for `[assets].names` (`ManifestReader`'s pattern), which has no `$n$` form.
- **A `<game>`** is one of the recipe's sources.
- **A `recipe/` path** follows the package's path rules (loader §11) and names a file that exists.

### 5.5 Steps

Each step is an inline table whose first key names it. A picture is straight-alpha RGBA between steps. `W` and `H`
are the picture's size before the step.

| Step | Effect |
|---|---|
| `key = "rrggbb"` | every pixel of that colour, whatever its alpha, becomes transparent (0, 0, 0, 0) |
| `crop = [x, y, w, h]` | a `w` × `h` picture of the region whose top-left is (`x`, `y`); what lies outside the picture is transparent |
| `scale = F` | resample to round(`W`·`F`) × round(`H`·`F`) |
| `width = N` | resample to `N` × round(`H`·`N`/`W`) |
| `height = N` | resample to round(`W`·`N`/`H`) × `N` |
| `resize = [w, h]` | resample to `w` × `h` |
| `canvas = [w, h]` | place the picture on a transparent `w` × `h` canvas, cut to it, at `anchor` (below), moved by `offset = [dx, dy]` |
| `fade = EDGE` | for each `k` below `length` (12 by default), the `k`-th row or column from that edge (`left`, `right`, `top` or `bottom`, `k` from 0) has its alpha multiplied by round(255·(`k`+1)/(`length`+1)) and divided by 255, rounded down |
| `cut = [tl, tr, br, bl]` | each corner's triangle becomes transparent: for the top-left, the pixels with `x` + `y` < `tl`, and the other corners alike, measured from their own edges |
| `mirror = true` | flip left to right |
| `overlay = REF` | composite the image `REF` with its top-left at `at = [x, y]` (`[0, 0]` by default), above the picture, or under it with `below = true`; the picture keeps its size |
| `mask = REF` | multiply each pixel's alpha by the image's alpha and divide by 255, rounded to nearest; the image has the picture's size |

- **Anchors.** `center` is the default. The others are `top`, `bottom`, `left`, `right`, or a pair such as
  `bottom-left`. Left and top put the picture at 0, and right and bottom at the canvas's size less the picture's.
  Center puts it at half the difference, rounded down (towards minus infinity, also when the picture is the larger).
- **Rounding.** round(·) is to nearest, half to even, of the quotient in double precision, as Python's `round` and
  C#'s `Math.Round` do. So a recipe the experiment made keeps its sizes. A size below 1 is 1.
- **Resampling** is Lanczos with three lobes, separable, on premultiplied alpha, so transparent pixels' colours do not
  bleed into edges. When it shrinks, the filter is widened by the factor. The experiment's tool does this with
  Pillow. Matching Pillow byte for byte is not a goal; tests pin the steps' own outputs instead (§10).
- **The same bytes everywhere.** The maker computes the filter's weights with its own sine: a polynomial in plain
  double arithmetic, which .NET evaluates alike on every platform. It does not use `Math.Sin`, whose last bit depends
  on the platform's C library. The weights are then rounded to fixed point and the sums are integers, so a recipe
  makes the same bytes on every machine (§6.1).
- **Compositing** is the usual "over" on straight alpha, computed in integers and rounded to nearest.
- **An `overlay` or `mask` image** is a `recipe/` PNG, or a source asset. For example, `kamidori:CA001AB.AGF`
  overlays a frame of the package's own game.
- **Game styles are images.** The experiment's `plate` drew Kamidori's name plate (a banner and the name, with a
  system font), and `panel` its framed bust. In this format the author ships the banner with the name as an overlay,
  and the frame as an overlay with a mask. The author drew them, so they may ship. No step needs a font.
- **Errors** name the entry and the step's number. They cover an unknown step, a missing or extra parameter, a
  reference that does not resolve, a mask of another size, and an image past the bounds (§9).

## 6. Making the assets

### 6.1 In the link

`ModLinker.Link` gains a parameter: its caller says how to treat recipes, in one of three ways (§6.3): make and keep,
make in memory, or stand in. For each package with a recipe, before it builds the package's append catalog (loader
§6.1, step 7), the linker:

1. **finds the sources** (§6.4), and checks each install's game (`GameCatalogIdentity`) and fingerprint (§5.2);
2. **computes the recipe's key:** a SHA-256 over
   - the maker's version,
   - the bytes of every file under `recipe/`,
   - for each source, its game id, its fingerprint and the SHA-256 of every source record the recipe reads,
   - and the machine value (§2);
3. **looks in the store** (§6.2), where the way allows;
4. **makes what the store lacks,** where the way allows: it copies the files, converts the pictures and encodes each
   as an AGF;
5. **hands the made assets, or stand-ins, to the catalog builder,** which takes them in place of `assets/` files
   (`ModCatalogBuilder.Build`).

- **New assets only.** A made asset's name is in `[assets].names` and is not one of the game's. An override needs a
  rule for which of a stack's packages wins and, for translations, a language (§13).
- **The link key covers each recipe's key** (`ModLinkCache.ComputeKey`). A missing source enters the link key as
  "missing", so a link made with the package skipped is not used once the source is there. The package hash covers
  the recipe and its images, but not the source records.
- **A failure is the package's.**
  - When a link makes assets (an engine start, `omp export`), each of these fails the package as any link error does:
    a missing source, a refused fingerprint, a step's error. `on_failure = "skip"` (launcher §4.3) drops the package
    with the rest of its content.
  - A check reports a missing source or a refused fingerprint as not ready (§6.3).
- **The maker's version** is a number in the code, raised by hand whenever a step's output changes. Gate 2 pins each
  step's output on synthetic images. So a change that moves a byte fails until the pin and the version are raised
  together.
- **Deterministic.** The same recipe and source records make the same bytes on every machine (§5.5). So the store,
  the link cache and an export agree, and a test can say so (§10).

### 6.2 The store

- **The place:** `mods/.made/<package id>/<key>/` in the profile root, beside the link cache and the selectors, which
  are also the engine's own state there (launcher §5.3). Discovery skips dot-folders.
  - An entry holds the made assets and `made.json`. `made.json` records each name with its size and SHA-256, the
    sources' fingerprints, and the maker's version.
- **Used only when this machine made the entry, and the entry is whole.**
  - The key holds the machine value, so an entry from another machine's profile root is never found.
  - An entry is used only when every file `made.json` lists is there at its size and SHA-256. Otherwise the assets
    are made again.
- **Written whole, then renamed.** The entry is written in a temporary folder, then renamed to its key. Two engines
  that make one key at once write the same bytes. The second rename finds the folder there, and that engine uses it.
- **Kept small.** Writing an entry removes the package's entries past its four newest by write time. It removes none
  younger than an hour, as the link cache does (§2), so an engine still starting from one keeps it.
- **Derived, and safe to delete,** as the link cache is (loader §6.4).
- **Why not one store for every profile.** The notes leaned towards one in OME home.
  - The engine does not know OME home. A profile's root can be anywhere, and only the launcher and the mod tool
    resolve OME home (`OmeHome`).
  - The engine's machine folder (`MachineState`) could hold a shared store. But the link cache copies every new asset
    into the mod's append archive in each profile anyway (`ModCatalogBuilder`, `LinkedCatalog.Write`). A shared store
    would save only the making, once for each profile, which takes a few seconds.
  - Nothing would clean a folder outside every profile when a profile or a package goes.

  §12 asks the user.

### 6.3 Making, or saying what is needed

The linker's callers choose one of three ways:

| Way | The store | A missing source or a refused fingerprint | Used by |
|---|---|---|---|
| make and keep | read, and written with what it lacked | fails the package | the engine's start (`ModStack.Prepare`) |
| make in memory | read; what it lacks is made in memory; nothing is written | fails the package | `omp export`, `omp recipe make`, `omp recipe check` |
| stand in | looked up, never read | not ready | the launcher's link check, `omp check`, `explain`, `lua-stubs`, `omp text`, `locate`; `omp build`, without sources (§6.7) |

A stand-in is an empty record in the append catalog. A link that holds stand-ins is only reported, never mounted.
Its findings say, for each recipe:

- whether each source is set and found, is the right game and has a listed fingerprint; if not, "not ready", with
  how to supply it (§6.4);
- whether every reference resolves, every `recipe/` PNG reads (its header and size), and each entry's steps fit the
  format (§5.5);
- whether the store holds the key: "made", or "made at the next start: 82 assets".

`ModInspection` writes nothing (§2). The launcher links through it at every switch on a profile's Mods page, so it
never runs the steps. Some step errors only show when the step runs, such as a mask whose size differs after a
resample. They appear at the engine's start, or in `omp recipe check` (§7). `omp check` exits 1, a failed check
(release §6.2), for a package that is not ready. `omp build` stands in without looking for sources: it checks the
recipe's format and its `recipe/` files only.

### 6.4 Finding a source install

**In `profile.toml`:**

```toml
ome_profile = 2

[source_installs]
himegari = "D:/Games/Himegari"     # an install root of that game; absolute, or relative to the profile root
```

- **The table is the player's, never the package's.** It says where this player's copy of each source game is
  installed. A package names a source only by its game id and releases (§5.2), and the table's name keeps the two
  apart: the recipe's `[source.<game>]` and the manifest's `[recipe] sources` travel with the mod, and
  `[source_installs]` stays on the player's machine.
- **`ome_profile = 2`** adds `[source_installs]`. `ProfileFile` refuses unknown keys and every version but 1 (§2), so
  the table needs the version. A version 2 reader reads version 1. The launcher writes version 2 only while
  `[source_installs]` has an entry (§8), so a profile without one stays readable by an older engine.
- **Paths are absolute, or relative to the profile root,** as `[install] root` is (launcher §4.3). The launcher writes
  a relative path when both ends are inside OME home, so a portable OME home keeps working. A profile copied to
  another machine with a path that is wrong there fails the Sources check (§8), as a wrong `[install] root` fails the
  Install check.
- **A value is an install root, not a profile id.** The engine runs a profile from its folder alone (launcher §2),
  and only the launcher and the mod tool resolve a profile id through OME home. The launcher writes the root of one
  of the player's profiles of that game, and records which profile in its own `[launcher]` table (§8).
- **A network root needs the player's approval on this machine,** as `[install] root` does. `UnapprovedNetworkPaths`
  gains a key, `source_installs.<game>` (launcher §5.2 and §12).

**On a command line,** for the engine and every command that links: `--source-root <game>=<dir>`, repeatable. With a
profile file it adds or replaces that game's source for the run and is written nowhere, as `--mod` adds a package.

**A missing source is reported with how to supply it:**

```text
example.kamidori-crossover: its recipe reads 姫狩りダンジョンマイスター (himegari), which this profile has no install of:
add it as a profile in the launcher, or pass --source-root himegari=<install>
```

- **Reachable at each link.** The recipe's key needs each source's fingerprint and records. So a source install that
  is gone (an unplugged drive) fails the package at a start even when the store holds its assets, and makes it not
  ready in a check. The profile's own install is needed the same way.

### 6.5 The report

- **The link report** lists each recipe: its sources with their fingerprints, and the count of files and pictures.
  At a start it says whether the store held them or they were made, with the time. In a check it gives the findings
  of §6.3.
- **`omp explain NAME`** says which recipe entry made an asset, from which source asset, with which steps.

### 6.6 Native export

`omp export` links with the make-in-memory way (§6.3). It takes what the store holds, under `--data-root` or
`--profile`, makes the rest and writes no store. Then it writes the made assets into the mod's `APPENDnn` pair, as it
writes new assets today (`OmpCommands.Export`). Native AGE reads them as any new asset. The export is the player's
own, from their own installs, and the project ships none of it.

### 6.7 Never shipped

- **A file in `assets/` with a name the recipe makes is refused** (`ModLayout`): "made by the recipe; remove
  assets/NAME". The package then opens nowhere, so `omp build` cannot pack a made asset.
- **`omp recipe make` refuses an output folder inside the package** (§7), for `--output` and `--png` alike. A made
  asset written there would be a note, which `omp build` packs with every other entry.
- **`omp build` needs no source.** It links with stand-ins, without looking for sources (§6.3), and checks the
  recipe's format and its `recipe/` files. So an author's CI can build a recipe package without the source game.
- **The store is in the profile,** never in the package, so a library package stays as the author built it.

### 6.8 Saves

Nothing in the comparison changes.

- **Records stay put.** A made asset is a new asset of the mod's append catalog, at the record the manifest gives it,
  so a save's packed ids keep pointing at it.
- **Another source install gives no warning.** A load compares each mod's id, version and package hash, the order and
  the selectors (`ModSaveStamp.Compare`). Another source install changes none of them. That is right: the records
  are where they were, and only their pixels could differ.
- **The stamp says the package adds records.** A package with a recipe is never presentation only (§5.1).

## 7. The mod tool

`omp` gains a verb group, shared by `Ome.Cli` and `OME-Tool` (`ToolCommands`):

| Command | Effect |
|---|---|
| `omp recipe make <package> --output DIR [--png DIR] [--source-root GAME=DIR …]` | make the recipe's assets into `DIR` the make-in-memory way (§6.3): what a profile's store holds is taken from it, and no store is written; `--png` also writes each converted picture as a PNG to look at; a `DIR` inside the package is refused |
| `omp recipe check <package> [--source-root …]` | the checks of §6.3 for one package, then every step run in memory, writing nothing |

- **The package's own game** comes from `--data-root` or `--profile`, or from `--game-root` without them (release
  §6.3). Every command needs it (§2).
- **The source installs** come from the profile's `[source_installs]`, or from `--source-root`, which adds or
  replaces one for the run.
- **Exit codes** are the tool's: 0 success, 1 a failed check (which includes a package that is not ready), 2 a usage
  or link error (release §6.2). A missing source in `omp recipe make` is a link error.
- **`picture --encode`** stays, for an author's own pictures in `assets/`.
- **The Python tool is retired** when the crossover is converted (§11, M3). That covers `tools/asset_recipe.py`, its
  test and its place in `tools/validate.py`, and its `tools-reference.md` rows.

## 8. The launcher

- **The library shows what a package needs.** A package whose manifest has `[recipe]` shows its source games by
  title. A source game the player has no profile of reads "needs 姫狩りダンジョンマイスター". This needs only the
  manifest, which discovery reads (launcher §5.3).
- **Enabling such a package fills `[source_installs]`.**
  - For each source game the profile lacks, the launcher picks the player's profile of that game whose install
    fingerprint the recipe lists.
  - With several, it takes the first in the profile list. The Mods page shows which, and lets the player choose
    another.
  - It writes that profile's `[install] root`, and records the profile's id in `[launcher] source_installs_from`
    (`himegari = "<profile id>"`), which the engine ignores.
- **Disabling the last package that needs a source removes its entry,** when the launcher wrote it (by
  `source_installs_from`). With `[source_installs]` empty, the profile goes back to version 1. The profile writer
  (`ProfileDocuments`) always writes the current version today, so it has to learn to write 2 only with
  `[source_installs]`.
- **A check row: "Sources"** (`ProfileChecks`), after Packages and before Link (`ProfileCheckKind`). It holds the
  findings of a link with stand-ins (§6.3). The Link row passes over a package that is not ready, so each finding
  shows once.

  | Finding | On failure |
  |---|---|
  | Every enabled package's sources are set and found | Play is off; "add 姫狩りダンジョンマイスター as a profile", or "locate the install…" |
  | Each source install is the right game, at a listed fingerprint | Play is off; the installed fingerprint and the listed ones |
  | A source root the launcher wrote is still its profile's install root | a warning; "use the new location" rewrites it |

  Under `on_failure = "skip"`, a failed finding is only a warning that the package will be dropped, as a failed Link
  row is (launcher §8.5).
- **The first start after enabling** makes the assets, which the launcher's log shows. Nothing else changes in the
  launch (launcher §8.5).

## 9. Untrusted input

A recipe and its images are a package's content, and untrusted (loader §11).

- **References** follow §5.4: `recipe/` paths by the package's path rules, source names through the source's
  catalog only. A recipe names no path in a source install.
- **Bounds.** These are provisional, as the loader's are:
  - 4096 entries in a recipe, and 32 steps in a picture;
  - an image, made or read, at most 8192 pixels on a side and 32 Mi pixels in all;
  - the pictures one recipe makes, at most 256 Mi pixels together;
  - its made assets, at most 1 GiB, so a store entry is bounded well below the package's own limits (loader §11).
- **Decoding** is the engine's own (`AgfDecoder`, `PngDecoder`), with the limits they have.
- **Nothing runs:** a recipe is data. Its steps are the format's, with no expressions.
- **The store** is trusted only when this machine made it, and whole (§6.2).
- **Paths** in `[source_installs]` and `--source-root` need the player's approval for a network path, as an install
  root does (§6.4).

## 10. Validation gates

| Gate | Passes when |
|---|---|
| 1. Format | the reader takes the examples of §5 and refuses, each with its message: a missing or empty `revisions`, `[recipe] sources` that differ from the `[source.*]` tables, a version-1 recipe, an unknown step, a bad reference, a name the game has, a name made twice, a picture not named `.AGF`, a made name missing from `[assets].names`, a name there with neither a file nor an entry, a BMP under an AGF name, a recipe past the bounds |
| 2. Steps | each step gives the expected pixels on synthetic images, the resample among them (a flat colour stays flat, an edge next to transparency does not darken); sizes round half to even; a centred anchor rounds down when the picture is the larger; each step's output bytes match their pinned hashes |
| 3. Link | a synthetic package with a recipe over a synthetic install links, and its made assets read back from the append catalog; a second link takes them from the store; a changed recipe image, or a changed source record at the same fingerprint, makes them again; an entry with a missing or changed file is made again; an entry written under another machine value is not used; another source fingerprint is refused with the installed one; a missing source fails the package at a start with the message of §6.4, and `on_failure = "skip"` drops it; a check reports it not ready, with stand-ins, and `omp check` exits 1 |
| 4. Never shipped | a package whose `assets/` holds a made name does not open; `omp recipe make` refuses an output inside the package; `omp build` of a recipe package, with no source install, packs no made asset |
| 5. Deterministic | making a recipe twice, in two stores, gives the same bytes; `omp export` writes those bytes; gate 2's pinned hashes hold on every platform the tests run on |
| 6. The crossover | the converted crossover makes its assets from Himegari; in the port, its pictures match the experiment's, kept aside before the tool was retired, to the eye, and the plates by their layout (their font changes, §11); its scene and join play as in step 3; exported to native AGE, the scene plays (the step 3 check again) |
| 7. Launcher | a synthetic profile that enables a synthetic recipe package, beside a profile of the source game, gets `[source_installs]` and `source_installs_from`, at version 2, and passes its checks; disabling the package takes it back to version 1; without the source profile, the Sources row fails with its message, and under `on_failure = "skip"` it warns |
| 8. Release | `OME-Tool omp recipe make` runs in the packaged smoke, over a synthetic install and package |

Tests are content-free: gates 1 to 5, 7 and 8 use synthetic installs and packages. Gate 6 needs both games
installed and runs locally, as the crossover does now.

## 11. Milestones

0. **The format and the steps.** The recipe reader (in `Ome.Mods`), and the steps over `RgbaImage`: the resample with
   its own sine, compositing, the mask, and the rest. Also the maker's version, and `omp recipe make` and `check`.
   Gates 1, 2 and 5.
1. **The link.**
   - `omp = 6` and `[recipe]`, `ModLayout`'s rules (§5.1, §6.7) and `ChangesNoContent`;
   - the three ways in `ModLinker.Link`, and their callers (§6.3);
   - the store and the key;
   - `[source_installs]` with `ome_profile = 2`, and `--source-root`;
   - the report, `omp explain`, `omp export` and `omp build`.

   Gates 3 and 4.
2. **The launcher.** The library's "needs", filling and emptying `[source_installs]` with `source_installs_from`, the
   profile writer's version, and the Sources check row. Gate 7.
3. **The crossover and the docs.**
   - Before anything changes, the experiment's made pictures are kept aside, outside the repository, for gate 6.
   - The crossover's recipe is converted to version 2. Its two name plates and two framed busts get overlay and mask
     PNGs, drawn once from the experiment's `plate` and `panel` code.
     - The name is drawn in Noto Sans JP, the font the port already ships (`godot/assets/NotoSansJP-Regular.otf`), in
       place of the experiment's Meiryo Bold. So the plates will not match the experiment's glyph for glyph.
   - The Python tool is retired: `tools/asset_recipe.py`, `tools/test_asset_recipe.py` and its line in
     `tools/validate.py`. The comment over the crossover's line in `.gitignore` is updated; the rule stays as a guard
     against leftovers.
   - The guides (§14).
   - Gates 6 and 8.

## 12. Choices for the user

The notes' leans, as this spec settles them:

1. **Generic steps, with the author's own images for game styles** (§5.5). As the notes leaned.
2. **Made by the engine's start** (§6.1), with `omp recipe make` for authors (§7). As the notes leaned.
3. **Translations later** (§1.3, §13). As the notes leaned.
4. **A store in each profile, not one for every profile** (§6.2). **This departs from the notes' lean.**
   - One store would save only a few seconds of making per profile, since the link cache copies made assets into
     each profile anyway.
   - The engine cannot find OME home, and nothing would clean the machine folder it does know when a profile or a
     package goes.
   - One store could come later, with no change to the format.

New with this spec:

5. **New assets only** (§6.1): a recipe cannot override an asset of the game in version 1.
6. **Sources read without their overlays** (§5.2).
7. **`[source_installs]` holds an install root, not a profile id** (§6.4). **This departs from the backlog item**, whose
   "done when" names the source by its profile id. The engine cannot resolve a profile id (§6.4).
8. **No step draws text** (§5.5). **This departs from the backlog item** too, which asked for `plate`'s text drawn
   with an installed font. The author's overlay replaces it, as the notes leaned.
9. **A missing source is "not ready" in a check, and fails the package only at a start** (§6.3). This is what the
   notes (their §4.7) and the backlog item asked.
10. **The crossover's overlay images are committed** (§11, M3). The project draws them; they are not taken from a
    game.

## 13. Future work

- **Overrides, for translations.** A recipe entry that replaces an existing asset, by language
  (`assets/<language>/`, localization §12), with the package's own game as the source: the region patches. A text
  recipe would add a step that draws a catalog key in a font the package ships.
- **`tint`**, for recoloured sprites.
- **Converting sounds**, for crossovers from the xWMA games into the older ones, once it is known that an older AGE
  cannot play xWMA. It needs an encoder in C#.
- **One store for every profile**, in the engine's machine folder or in OME home, with a way to clean it, if making
  turns out to be slow.

## 14. Docs this will touch when built

- `docs/modding/`:
  - a new guide for recipes (writing one, the format, the steps, references, sources, making and checking), linked
    from its `README.md`;
  - `packages.md`: the layout and `[recipe]`;
  - `cli.md`: `omp recipe`, `--source-root`;
  - `troubleshooting.md`: a package not ready, a refused fingerprint.
- `docs/tools-reference.md`: the Python tool's rows removed, and a pointer for `omp recipe`.
- The crossover example's README.
- `docs/backlog.md`: "Asset recipes in a release" removed.
- `AGENTS.md`'s map: this spec's row, saying it is built.

## 15. What the review changed

An agent with no part in writing the draft checked it against the repository and the specs it cites, the same day.
Its review changed the following.

- **Facts corrected.**
  - C# does resample (`RgbaSurfaceOps.ScaleCopyRect`) and composite (the renderers). What it lacks is Lanczos, and
    compositing one `RgbaImage` onto another (§2).
  - The draft said a link was refused in a source root. In fact a link inside a root is allowed, and only a network
    path needs approval (§2, §6.4).
  - The draft said another source install gives a warning at a load. It does not: a save's comparison does not look
    at the link key (§6.8).
  - The fingerprint covers `SYS4INI.BIN` alone. So the recipe's key now covers the source records it reads (§5.2,
    §6.1).
- **Where the assets are made.**
  - The draft had inspection make nothing and export make the assets, but both link through `ModInspection`, and the
    catalog builder reads every asset's bytes.
  - The linker now takes one of three ways from its caller, with stand-ins for the checks (§6.3).
  - A missing source is "not ready" in a check, as the notes and the backlog item asked, and the launcher reports it
    once.
  - `omp build` needs no source (§6.7).
- **The store's trust.**
  - Its key holds the machine value, and an entry is checked against `made.json`, so an entry from another profile
    root is never used (§6.2).
  - Its pruning spares entries younger than an hour.
- **Never shipped, again.** `omp recipe make` wrote to `made/` in the current folder by default, which could be inside
  the package and be packed as notes. It now refuses an output inside the package (§6.7, §7).
- **Gaps filled.**
  - `ModLayout` reads the recipe when a package opens, the names agree both ways, and other files in `recipe/` are
    notes (§5.1).
  - A recipe package is never presentation only (§5.1, §6.8).
  - A BMP under an AGF name is refused (§5.3).
  - The reference grammar, and a picture's `recipe/` base, are stated (§5.3, §5.4).
  - The steps' formulas are written down, with the anchor's rounding down, and the resample has its own sine so it
    makes the same bytes everywhere (§5.5).
  - The maker's version is defined, with its pinned outputs (§6.1).
  - A missing source has a value in the link key (§6.1).
  - A recipe's totals are bounded (§9).
  - The launcher records where a source came from and empties `[source_installs]`, the profile writer's version is
    addressed, and the Sources row has a place and a behaviour under `on_failure = "skip"` (§8).
- **The package's own install** is always needed by the mod tool, not only when a recipe reads it (§7).
- **The gates.** Gate 7 is synthetic. Gate 6 keeps the experiment's pictures aside, and judges the plates by layout
  (§10, §11).
- **Two departures named,** both from the backlog item: the profile id, and drawing text (§12, choices 7 and 8).
