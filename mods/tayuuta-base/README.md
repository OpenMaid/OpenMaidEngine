# tayuuta-base

The engine's base mod for 峰深き瀬にたゆたう唄 (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`; `docs/superpowers/specs/2026-12-26-sys3-mods-design.md`, §9). The
engine ships it and mounts it only when an enabled mod requires it. A Lua mod reads and writes the game's cells by name
through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-tayuuta.toml` and `vm-map/patch-points-tayuuta.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it. The link reads the place where a mod's startup script
  runs from `layout/points.json`: the point whose `role` is `startup-scripts`.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `tayuuta.adv`, the ADV prelude: the parts of
  a page, the pictures of a scene, the message window with its face, a question, what a scene does to the play, the scene
  header's handlers and the routine that draws the screen. The scenes write a speaker's name out, so the module has no
  `enum speaker`. It was drafted from the scenes' core decompile on 2026-12-27 and is kept by hand from here on.
  `oms/globals.json` is the module `tayuuta.globals`, generated with `layout/`. Do not edit it.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, the scopes
  with their tables' short names, and the names `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias,
  until the major version is raised. A scope, a short name and a module's name have no old-name form, so renaming one raises it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name. `boot.toml` has
  the tables written (`tayuuta.data.layered`), the members of a new game (`tayuuta.start.written`), a play that begins
  (`tayuuta.game.started`) and the next scene (`tayuuta.scene.chosen`); `floor.toml` a floor's lists, the floor itself, its
  enemies and its screens (`tayuuta.encounters.filled`, `tayuuta.loot.filled`, `tayuuta.floor.entered`, `tayuuta.enemy.made`,
  `tayuuta.screen.entered`); `battle.toml` a battle, its rounds, what an enemy does, an attack, a fall and the animation shown
  (`tayuuta.battle.began`, `tayuuta.battle.round_done`, `tayuuta.enemy.decided`, `tayuuta.damage.calculated`,
  `tayuuta.enemy.defeated`, `tayuuta.battle.done`, `tayuuta.animation.filled`); `party.toml` the bag, the time and the shops
  (`tayuuta.item.added`, `tayuuta.time.passed`, `tayuuta.day.passed`, `tayuuta.shop.stocked`).
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it. `give_item` and `store_item` put
  things into the bag and the store or take them out, `sell_item` adds one to a shop's goods. `raise_value` and `learn_skill` go
  through the game's own ADDPARA and OPENSKILL, which `[lua] calls` in the manifest lists with CALCPTPARA, the party's weight.
- `lua/tables.lua` is hand-written: the handlers of the `tayuuta.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares. `apply_boot` writes a
  file's boot tables at `tayuuta.data.layered` and `apply_start` its members at `tayuuta.start.written`. `apply_encounters`,
  `apply_loot` and `apply_animation` write its part for a list of enemies, a list of found things and an animation's clips each
  time the game fills one. All go through `ome-records`, the library the manifest requires.
- `lua/generated/tables.lua` is the record map and `shapes/tables.schema.json` the kind's shape, both generated with `layout/`
  from the registry's `[[table]]` entries and the profile's saved prefix. Do not edit them.

The game's modding guide is `docs/modding/games/tayuuta.md`.
