# kozukuri-base

The engine's base mod for みんな大好き子づくりばんちょう (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`; `docs/superpowers/specs/2026-12-26-sys3-mods-design.md`, §9). The
engine ships it and mounts it only when an enabled mod requires it. A Lua mod reads and writes the game's cells by name
through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-kozukuri.toml` and `vm-map/patch-points-kozukuri.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `kozukuri.adv`, the ADV prelude: the parts
  of a page, the portraits and the pictures of a scene, the message window, a question, the scene header's handlers and the
  routine that draws the screen. It was drafted from the scenes' core decompile on 2026-12-28 and is kept by hand from here
  on. `oms/globals.json` is the module `kozukuri.globals`, generated with `layout/`. Do not edit it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name. `boot.toml` has
  the tables written (`kozukuri.data.layered`), a play that begins and one that is won (`kozukuri.game.started`,
  `kozukuri.game.cleared`), the story's next section (`kozukuri.section.entered`, `kozukuri.section.searched`,
  `kozukuri.section.checked`), the town map (`kozukuri.place.chosen`) and a unit's state (`kozukuri.unit.state_set`);
  `home.toml` what points are spent on (`kozukuri.home.trained`, `kozukuri.home.affection_raised`); `battle.toml` a battle from
  its pairs to its points (`kozukuri.battle.fighters_chosen`, `kozukuri.battle.field_read`, `kozukuri.battle.began`,
  `kozukuri.fighter.made`, `kozukuri.item.taken`, `kozukuri.skill.used`, `kozukuri.fighter.fell`, `kozukuri.battle.done`,
  `kozukuri.points.counted`, `kozukuri.battle.section_chosen`).
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it. `give_points`, `set_joined`,
  `raise_affection` and `train` change what a play has, `play_section` what the story shows next, and `fill_gauge` a battle.
  None calls a script of the game, so the manifest has no `[lua] calls`.
- `lua/tables.lua` is hand-written: the handler of the `kozukuri.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares. `apply_boot` writes a
  file's tables at `kozukuri.data.layered`, since the boot fills every table of this game. It goes through `ome-records`, the
  library the manifest requires.
- `lua/generated/tables.lua` is the record map and `shapes/tables.schema.json` the kind's shape, both generated with `layout/`
  from the registry's `[[table]]` entries and the profile's saved prefix. Do not edit them.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, and the
  names `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias, until the major version is raised. A
  module's name has no old-name form, so renaming one raises it.

The game's modding guide is `docs/modding/games/kozukuri.md`.
