# bg2-base

The engine's base mod for 戦女神2 (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`; `docs/superpowers/specs/2026-12-26-sys3-mods-design.md`, §9). The
engine ships it and mounts it only when an enabled mod requires it. A Lua mod reads and writes the game's cells by name
through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-bg2.toml` and `vm-map/patch-points-bg2.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it. The link reads the place where a mod's startup script
  runs from `layout/points.json`: the point whose `role` is `startup-scripts`.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `bg2.adv`, the ADV prelude: the parts of
  a page, the pictures of a scene, the scene header's handlers and the routine that draws the screen. The game has no
  speaker table for its scenes, so the module has no `enum speaker`. It was drafted from the scenes' core decompile on
  2026-12-26 and is kept by hand from here on. `oms/globals.json` is the module `bg2.globals`, generated with `layout/`. Do
  not edit it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name. `boot.toml` has
  the tables written (`bg2.data.layered`), a first new game's values written (`bg2.start.written`) and a play that begins
  (`bg2.game.started`); `field.toml` a map and its encounters (`bg2.map.loaded`, `bg2.encounter.loaded`,
  `bg2.encounter.drawn`); `battle.toml` the enemies chosen, the battle set up and the award (`bg2.battle.enemies_chosen`,
  `bg2.battle.loaded`, `bg2.battle.award`); `town.toml` a shop's stock and a crystal's fusions (`bg2.shop.loaded`,
  `bg2.fusion.loaded`).
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it, which change the game through its
  own scripts (`give_item` through ADDITEM, `recalculate` through CALCBATP). `[lua] calls` in the manifest lists those scripts.
- `lua/tables.lua` is hand-written: the handlers of the `bg2.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares. `apply_boot` writes a
  file's boot tables at `bg2.data.layered`. `apply_field`, `apply_shop` and `apply_fusion` write its part for the map, the shop
  or the crystal whose loader has run. All go through `ome-records`, the library the manifest requires. A shop's id in the
  format is 100 × its kind + its place, which `apply_shop` works out from the event's fields. `battle_slot`, which the game
  builds for each battle, is not offered.
- `lua/generated/tables.lua` is the record map and `shapes/tables.schema.json` the kind's shape, both generated with `layout/`
  from the registry's `[[table]]` and `[[scope]]` entries and the profile's saved prefix. Do not edit them.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, the scopes
  with their tables' short names, and the names `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias,
  until the major version is raised. A scope, a short name and a module's name have no old-name form, so renaming one raises it.

The game's modding guide is `docs/modding/games/bg2.md`.
