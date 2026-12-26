<!-- DO NOT EDIT -- generated from vm-map/patch-points-bg2.toml by tools/patch_points_build.py --build -->
# Named patch points — bg2 (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `bg2.boot.data_layered`

Script: `SYSTEM3.BIN`

The op 0xae after the five table scripts SYSTEM3 runs itself: ITINIT, AMINIT, EPINIT, CHINIT2 and INIT2. The game has no script that runs an append catalog's scripts, so with a mod that has a startup script the link puts op 0x143 here, before everything mods insert: an insertion here, and a hook here, find the tables as the startup scripts left them. Control reaches here at every boot, and again while a load restores, with the save's cells back already (docs/bg2-data-tables.md, "The start" and "What is saved"). At a boot SYSTEM3 goes on to LOGO, then to FINIT, CHINIT and INIT, which write the start values, and to TITLE.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:584c4b2952e1f02b7225dc1b19f741da1129a0f57e249e38a728d3eae47cd757` | `0x1fb` |
| `sha256:785032e43ee1f4796cb25ea2f9a46934bac5c76878d6d1bb95b2af67b058a08f` | `0x1f8` |
