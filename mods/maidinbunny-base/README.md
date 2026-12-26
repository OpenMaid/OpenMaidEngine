# maidinbunny-base

The engine's base mod for めいどいんばに～ (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`; `docs/superpowers/specs/2026-12-26-sys3-mods-design.md`, §9). The
engine ships it and mounts it only when an enabled mod requires it. A Lua mod reads and writes the game's cells by name
through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports. It has no
  `[[accepts]]`: the game keeps no data tables, so there is no kind of data file for it (the profile's limit `data-files`).
- `layout/` is generated from `vm-map/globals-maidinbunny.toml` and `vm-map/patch-points-maidinbunny.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `maidinbunny.adv`, the ADV prelude: the five
  text boxes, the lines in them, the pictures beside them, and the beginning and end of a scene in the field. The game names
  no speaker by number: what the module's `enum speaker` holds is the box a line stands in. It was drafted from the core
  decompile of all scripts on 2026-12-26 and is kept by hand from here on. `oms/globals.json` is the module
  `maidinbunny.globals`, generated with `layout/`. Do not edit it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name. `play.toml` has
  a new game's start and a load (`maidinbunny.game.started`, `maidinbunny.game.loaded`); `field.toml` a room written
  (`maidinbunny.room.ready`), Elena about to be moved (`maidinbunny.entrance.taken`), an object without hit points
  (`maidinbunny.object.beaten`) and the loop's frame (`maidinbunny.field.frame`), which was measured before it was offered
  (the design's §14, milestone 5).
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it. `give_item` keeps the most her
  bag and her bucket hold, `heal` the most hit points she can have, and `redraw` draws the status bar and the room through
  the game's own scripts (SHSTATE and FIELDS). `[lua] calls` in the manifest lists those scripts.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, and the names
  `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias, until the major version is raised. A
  module's name has no old-name form, so renaming one raises it.

The game's modding guide is `docs/modding/games/maidinbunny.md`.
