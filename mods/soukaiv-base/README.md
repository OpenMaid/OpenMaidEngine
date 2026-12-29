# soukaiv-base

The engine's base mod for 蒼海のヴァルキュリア (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`). The engine ships it and mounts it only when an
enabled mod requires it. A Lua mod reads and writes the game's cells by name through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-soukaiv.toml` and `vm-map/patch-points-soukaiv.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `soukaiv.adv`, the ADV prelude: the
  speakers (`enum speaker`, from CNINIT's names), the dialogue line template, the template for a layer's
  picture, the scene header's handlers and the library the scenes link. It was drafted from the scenes'
  core decompile on 2026-12-28 and is kept by hand from here on. `oms/globals.json` is the module `soukaiv.globals`,
  generated with `layout/`. Do not edit it.
- `events/story.toml` is hand-written: the game events the base mod declares, with each field's cell by an exported name:
  the tables written (`soukaiv.data.layered`), a play that begins (`soukaiv.game.started`), the search for a scene and the
  scene itself (`soukaiv.story.searched`, `soukaiv.scene.entered`), and a choice (`soukaiv.choice.answered`).
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it. `play_scene` says what the
  game shows next, and `lean_to_mission` shifts the weight the story's choices shift. None calls a script of the game, so
  the manifest has no `[lua] calls`.
- `lua/tables.lua` is hand-written: the handler of the `soukaiv.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares. `apply_boot`
  writes a file's tables at `soukaiv.data.layered`, since the boot fills every table of this game. It goes through
  `ome-records`, the library the manifest requires.
- `lua/generated/tables.lua` is the record map and `shapes/tables.schema.json` the kind's shape, both generated with
  `layout/` from the registry's `[[table]]` entries and the profile's saved prefix. Do not edit them.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, and
  the names `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias, until the major version is
  raised. A module's name has no old-name form, so renaming one raises it.

The game's modding guide is `docs/modding/games/soukaiv.md`.
