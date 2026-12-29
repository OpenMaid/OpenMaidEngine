# hyakusen-base

The engine's base mod for 百千の定にかわたれし剋 (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`). The engine ships it and mounts it only when an
enabled mod requires it. A Lua mod reads and writes the game's cells by name through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-hyakusen.toml` and `vm-map/patch-points-hyakusen.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `hyakusen.adv`, the ADV prelude: the
  speakers (`enum speaker`, from CNINIT's names), the dialogue line template, the scene header's handlers and the library
  the scenes link. It was drafted from the scenes' core decompile on 2026-12-29 and is kept by hand from here on.
  `oms/globals.json` is the module `hyakusen.globals`, generated with `layout/`. Do not edit it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name.
  `boot.toml` has the tables written, the boot done and a play that begins; `field.toml` a map, a floor's objects, an
  encounter group and a party of enemies; `town.toml` a town and a shop; `battle.toml` a member's growth and a battle's
  start and end. The patch points file says where each runs.
- `lua/init.lua` is hand-written: the helpers the base mod returns to a mod that requires it, which change the game
  through its own scripts: `give_item` (ADDITEM), `teach_skill` (ADDSKILL) and `recover_party` (RECOVERALL). `[lua] calls`
  in the manifest lists the scripts.
- `lua/tables.lua` is hand-written: the handlers of the `hyakusen.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares. `apply_boot`
  writes a file's boot tables at `hyakusen.data.layered`. The other six write a file's part for what the game has just
  asked for: a floor's objects, an encounter group, a party, a town, a shop and a member's growth. All go through
  `ome-records`, the library the manifest requires.
- `lua/generated/tables.lua` is the record map and `shapes/tables.schema.json` the kind's shape, both generated with
  `layout/` from the registry's `[[table]]` and `[[scope]]` entries and the profile's saved prefix. Do not edit them.
- `layout/exports.txt` is the list of exported names, checked in: the globals, the record tables with their fields, the
  scopes, and the names `oms/adv.oms` declares. A name in it stays exported, by itself or as an alias, until the major
  version is raised. A scope and a module's name have no old-name form, so renaming one raises it.

The game's modding guide is `docs/modding/games/hyakusen.md`.
