# mahosuku-base

The engine's base mod for 魔法が世界を救います！ (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`; `docs/superpowers/specs/2026-12-26-sys3-mods-design.md`, §9). The
engine ships it and mounts it only when an enabled mod requires it. A Lua mod reads and writes the game's cells by name
through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-mahosuku.toml` and `vm-map/patch-points-mahosuku.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it. The link reads the place where a mod's startup script
  runs from `layout/points.json`: the point whose `role` is `startup-scripts`.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `mahosuku.adv`, the ADV prelude: the parts
  of a page, the pictures of a scene, the message window, a question, what a section of a chapter ends with, the scene
  header's handlers and the routine that draws the screen. The scenes write a speaker's name out, so the module has no
  `enum speaker`. It was drafted from the chapters' core decompile on 2026-12-28 and is kept by hand from here on.
  `oms/globals.json` is the module `mahosuku.globals`, generated with `layout/`. Do not edit it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name. `boot.toml` has
  the tables written (`mahosuku.data.layered`), the values of a new game (`mahosuku.start.written`), a play that begins and one
  that is won (`mahosuku.game.started`, `mahosuku.game.cleared`), the next section (`mahosuku.section.chosen`), the bag and the
  stars a page counts (`mahosuku.item.added`, `mahosuku.stars.counted`); `battle.toml` a battle from its enemy to its end
  (`mahosuku.battle.chosen`, `mahosuku.battle.began`, `mahosuku.enemy.decided`, `mahosuku.attack.reckoned`,
  `mahosuku.battle.item_used`, `mahosuku.battle.done`) and the animation shown (`mahosuku.animation.filled`); `training.toml` the
  training (`mahosuku.training.began`, `mahosuku.training.level_gained`, `mahosuku.training.done`).
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it. `give_item` changes the bag,
  `raise_level` and `raise_affection` what lasts, and `restore_stars` a battle. None calls a script of the game, so the manifest
  has no `[lua] calls`.
- `lua/tables.lua` is hand-written: the handlers of the `mahosuku.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares. `apply_boot` writes a
  file's boot tables at `mahosuku.data.layered`, and `apply_animation` its part for an animation's clips each time the game fills
  them. Both go through `ome-records`, the library the manifest requires.
- `lua/generated/tables.lua` is the record map and `shapes/tables.schema.json` the kind's shape, both generated with `layout/`
  from the registry's `[[table]]` entries and the profile's saved prefix. Do not edit them.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, the scopes
  with their tables' short names, and the names `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias,
  until the major version is raised. A scope, a short name and a module's name have no old-name form, so renaming one raises it.

The game's modding guide is `docs/modding/games/mahosuku.md`.
