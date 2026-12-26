# bg2-base

The engine's base mod for 戦女神2 (Lua scripting spec §9,
`docs/superpowers/specs/2026-11-10-lua-scripting-design.md`; `docs/superpowers/specs/2026-12-26-sys3-mods-design.md`, §9). The
engine ships it and mounts it only when an enabled mod requires it. It is an M1 base mod (`docs/adding-a-game.md`, step 10):
it carries the game's OMS toolchain and the names of its cells. It declares no event yet, has no Lua and accepts no data
file.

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
- `layout/exports.txt` is the list of exported names, checked in. A name in it stays exported, by itself or as an alias,
  until the major version is raised; a module's name has no old-name form, so renaming a template of `oms/adv.oms` raises it.

The game's modding guide is `docs/modding/games/bg2.md`.
