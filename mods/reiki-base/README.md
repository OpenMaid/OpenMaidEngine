# reiki-base

The engine's base mod for 冥色の隷姫 (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`; `docs/superpowers/specs/2026-12-26-sys3-mods-design.md`, §9). The
engine ships it and mounts it only when an enabled mod requires it. A Lua mod reads and writes the game's cells by name
through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-reiki.toml` and `vm-map/patch-points-reiki.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it. The link reads the place where a mod's startup script
  runs from `layout/points.json`: the point whose `role` is `startup-scripts`.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `reiki.adv`, the ADV prelude: the parts of
  a page, the two message windows with their portraits, a question, the scene header's handlers and the routine that draws
  the screen. The scenes write a speaker's name out, so the module has no `enum speaker`. It was drafted from the scenes'
  core decompile on 2026-12-27 and is kept by hand from here on. `oms/globals.json` is the module `reiki.globals`, generated
  with `layout/`. Do not edit it.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, the scopes
  with their tables' short names, and the names `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias,
  until the major version is raised. A scope, a short name and a module's name have no old-name form, so renaming one raises it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name. `boot.toml` has
  the tables written (`reiki.data.layered`), the values of a new game (`reiki.start.written`) and a play that begins
  (`reiki.game.started`); `week.toml` a frame, a country's turn, a legion made, the units the player can get, and the week's end
  in three steps (`reiki.frame.passed`, `reiki.country.acts`, `reiki.legion.organized`, `reiki.units.decided`,
  `reiki.week.affairs_decided`, `reiki.week.settled`, `reiki.week.began`); `plot.toml` a plot and the shop
  (`reiki.plot.begins`, `reiki.plot.done`, `reiki.shop.stocked`); `battle.toml` a battle, its rounds and attacks, and what
  comes of it (`reiki.battle.began`, `reiki.battle.skills_chosen`, `reiki.damage.calculated`, `reiki.battle.done`,
  `reiki.base.taken`, `reiki.country.fallen`).
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it. `give_item` changes how many of an
  item a country has, as the affairs do. `give_unit` puts units into a country's reserve and `raise_legion` makes a legion of a
  template, through the game's own ADDUNIT and ORGANIZE, which `[lua] calls` in the manifest lists.
- `lua/tables.lua` is hand-written: the handlers of the `reiki.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares. `apply_boot` writes a
  file's boot tables at `reiki.data.layered`, and `apply_start` its tables of a new game (`base`, `country_relation`,
  `country_start`) at `reiki.start.written`. Both go through `ome-records`, the library the manifest requires.
- `lua/generated/tables.lua` is the record map and `shapes/tables.schema.json` the kind's shape, both generated with `layout/`
  from the registry's `[[table]]` entries and the profile's saved prefix. Do not edit them.

The game's modding guide is `docs/modding/games/reiki.md`.
