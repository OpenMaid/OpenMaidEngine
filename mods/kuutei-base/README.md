# kuutei-base

The engine's base mod for 空帝戦騎 (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`; `docs/superpowers/specs/2026-12-26-sys3-mods-design.md`, §9). The
engine ships it and mounts it only when an enabled mod requires it. A Lua mod reads and writes the game's cells by name
through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-kuutei.toml` and `vm-map/patch-points-kuutei.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it. The link reads the place where a mod's startup script
  runs from `layout/points.json`: the point whose `role` is `startup-scripts`.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `kuutei.adv`, the ADV prelude: the parts of
  a page, the speaker's name, the face and the portraits of a scene, the scene header's handlers and the routine that draws
  the screen. The scenes write a speaker's name out, so the module has no `enum speaker`. It was drafted from the scenes' core decompile on
  2026-12-27 and is kept by hand from here on. `oms/globals.json` is the module `kuutei.globals`, generated with `layout/`. Do
  not edit it.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, the scopes
  with their tables' short names, and the names `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias,
  until the major version is raised. A scope, a short name and a module's name have no old-name form, so renaming one raises it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name. `boot.toml` has
  the tables written (`kuutei.data.layered`), the captains' start values (`kuutei.start.written`) and a play that begins
  (`kuutei.game.started`); `field.toml` a map, its ships built, a round, a turn, a card used and a won map (`kuutei.map.loaded`,
  `kuutei.ships.built`, `kuutei.round.started`, `kuutei.turn.started`, `kuutei.card.used`, `kuutei.map.won`); `battle.toml` a
  battle's round before it is worked out and the battle's end (`kuutei.battle.prepared`, `kuutei.battle.done`); `realm.toml` the
  world map and the shop (`kuutei.world_map.entered`, `kuutei.shop.opened`).
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it. `store_card` puts a card into the
  captain's storage as STORAGE does, and `give_ship_card` puts one on board a ship of the map through the game's own GETCARDSUB,
  which `[lua] calls` in the manifest lists.
- `lua/tables.lua` is hand-written: the handlers of the `kuutei.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares. `apply_boot` writes a
  file's boot tables at `kuutei.data.layered`, and `apply_field` its part for the map that begins at `kuutei.map.loaded`. The game
  names a map by a text ("05", "09A") and a file by a number (50, 91): `map_id` turns one into the other. Both go through
  `ome-records`, the library the manifest requires.
- `lua/generated/tables.lua` is the record map and `shapes/tables.schema.json` the kind's shape, both generated with `layout/`
  from the registry's `[[table]]` and `[[scope]]` entries and the profile's saved prefix. Do not edit them.

The game's modding guide is `docs/modding/games/kuutei.md`.
