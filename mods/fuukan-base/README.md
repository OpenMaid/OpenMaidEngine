# fuukan-base

The engine's base mod for 封緘のグラセスタ (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`). The engine ships it and mounts it only when an
enabled mod requires it. A Lua mod reads and writes the game's cells by name through it.

- `manifest.toml` is hand-written. Its major version is the version of the names the base mod exports.
- `layout/` is generated from `vm-map/globals-fuukan.toml` and `vm-map/patch-points-fuukan.toml` by
  `py -3.11 -X utf8 tools/base_mod_build.py --build`. Do not edit it.
- `oms/` is the game's OMS toolchain (modding from a release spec §5,
  `docs/superpowers/specs/2026-11-24-modding-from-a-release-design.md`), which the engine reads from its own copy of
  this base mod to compile fragments and new scripts. `oms/adv.oms` is the module `fuukan.adv`, the ADV prelude: the
  speakers (`enum speaker`, from CNINIT's names), the dialogue line template, the scene header's handlers and the
  library the scenes link. It was drafted from the scenes' core decompile on 2026-11-30 and is kept by hand from here
  on. `oms/globals.json` is the module `fuukan.globals`, generated with `layout/` from `vm-map/globals-fuukan.toml` by
  `tools/base_mod_build.py --build`, with the old names of renamed globals, tables and fields. Do not edit it.
- `events/` is hand-written: the game events the base mod declares, with each field's cell by an exported name:
  - `boot.toml`: `fuukan.data.layered`, once the base and the four appends have written the data tables and before
    INIT2's last work, and `fuukan.data.ready`, once that work is done (on a load inside a labyrinth, after
    SETMAPDATA has rebuilt the floor).
  - `field.toml`: `fuukan.floor.loaded`, when SETFLOOROBJ has walked the FLINIT chain for the place in play (FIELD's
    entry to a place, SETMAPDATA from FIELD, the party screen and INIT2's load inside a labyrinth), and
    `fuukan.encounter.loaded`, when SETENC has walked the ENINIT chain for an encounter group as an encounter starts.
    A fresh boot has no place, so it does not raise `fuukan.floor.loaded`.
  - `battle.toml`: `fuukan.party.loaded`, when SETPARTY has walked the ESINIT chain for an enemy formation (each wave
    of a battle, each arena match), and `fuukan.experience.award`, before ADDEXP adds an award, whose amount a
    handler may change.
  - `town.toml`: `fuukan.shop.loaded`, when SETSALE has walked the SHINIT chain for the studio's shop, before it
    restocks.

  The patch points file says where each runs.
- `lua/init.lua` is hand-written: the helper the base mod returns to a mod that requires it, which changes the game
  through its own script (`give_experience` through ADDEXP). `[lua] calls` in the manifest lists that script.
- `lua/tables.lua` is hand-written: the handlers of the `fuukan.tables` format (data patches spec §6,
  `docs/superpowers/specs/2026-11-17-data-patches-design.md`), which the manifest's `[[accepts]]` declares.
  `apply_boot`, bound at `fuukan.data.layered`, checks a data file's document against the record map and writes its
  boot tables. `apply_floor`, bound at `fuukan.floor.loaded`, writes its part for the place whose loaders just ran
  (`floor.<place>.object`); `apply_encounter`, bound at `fuukan.encounter.loaded`, its part for the encounter group
  (`encounter.<group>.pattern`); `apply_party`, bound at `fuukan.party.loaded`, its part for the enemy formation
  (`party_formation.<formation>.slot`); and `apply_shop`, bound at `fuukan.shop.loaded`, its part for the studio's
  shop (`studio_shop.<shop>.ware`). All five go through `ome-records`, the library the manifest requires. The tables
  the game fills for one screen when it needs them and no event follows (EVINIT's event CGs, CSINIT's standing
  pictures, PAINIT's battle packs, FSINIT's guest sorties, DUINIT's fixed battles, BTANINIT's battle effects, LOINIT's
  first battle logic, MZINIT's maze cells and COINIT's leader sprites), and the item instances ADDASSET writes into the
  save, are not offered: the shape refuses a document that names one. The modder's guide to the format is
  `docs/modding/data-files.md`.
- `lua/generated/tables.lua` is the record map, generated with `layout/` by `tools/base_mod_build.py --build` from
  the registry's `[[table]]` and `[[scope]]` entries and the profile's saved prefix, with the old names of tables
  and fields. Do not edit it. `lua/tables.lua` hands the applier `maid.log.warn`, so a file that writes an old name
  gets a line for it in `lua.log`.
- `shapes/tables.schema.json` is the kind's shape (data patches spec §7), generated with the record map by
  `tools/base_mod_build.py --build`, and named by the manifest's `[[accepts]] shape`. The link checks each data file
  of `fuukan.tables` against it before any code runs; what it cannot say `lua/tables.lua` checks at the file's first
  delivery. Do not edit it. `omp lua-stubs` writes a copy for an editor.
- `layout/exports.txt` is the list of exported names, checked in: the globals, then the record tables
  (`table NAME`) and their fields (`field TABLE.FIELD`), then the scopes (`scope NAME`) and their tables' short
  names (`scope NAME.SHORT`), then the names `oms/*.oms` declares (`module MODULE.NAME`). A name in it stays
  exported, as a global's name or one of its `aliases`, a table's name or one of its `aliases`, or a field's name or
  an old name in its table's `[table.field_aliases]`, until the major version is raised; a scope, a short name and a
  module's name have no old-name form, so renaming a sub or a template of `oms/adv.oms` raises the major version.

The game's modding guide is `docs/modding/games/fuukan.md`.
