#!/usr/bin/env python3
"""The scopes each globals registry declares ([[scope]]): the lint, and what every registry is expected to have. Needs
no game, so CI runs it. Run: py -3.11 -X utf8 tools/test_globals_scopes.py"""
import json
import os
import sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pathlib import Path

import globals_build as G
import paths

FAILS = []


def check(cond, msg):
    print(("  ok  " if cond else " FAIL ") + msg)
    if not cond:
        FAILS.append(msg)


def test_scopes_lint():
    base = {"category": "data-table", "source": "inference", "confidence": "med"}
    entries = {("G", 0x10): {**base, "_addr": 0x10, "name": "foe_units", "type": "int[4]"},
               ("G", 0x20): {**base, "_addr": 0x20, "name": "hero_levels", "type": "int[4]"}}
    tables = [{"name": "foe", "records": 4, "built_by": "stage", "fields": {"unit": "foe_units"}},
              {"name": "hero", "records": 4, "built_by": "boot", "aliases": ["heroes"], "fields": {"level": "hero_levels"}}]
    good = [{"name": "stage", "first": 1, "last": 999, "tables": {"enemy": "foe"}}]
    check(G.lint_scopes(good, tables, entries) == [], "a scope over a table of the registry lints clean")
    bad = [{"name": "Stage", "first": 1, "last": 2, "tables": {"enemy": "foe"}},
           {"name": "hero", "first": 1, "last": 2, "tables": {"a": "hero"}},
           {"name": "heroes", "first": 1, "last": 2, "tables": {"b": "hero"}},
           {"name": "foe_units", "first": 0, "last": 0, "tables": {"Enemy": "foe"}},
           {"name": "upside", "first": 3, "last": 2, "tables": {"c": "nope"}},
           {"name": "upside", "first": True, "last": 2},
           {"name": "empty", "first": 0, "last": 1, "tables": {}}]
    errors = G.lint_scopes(bad, tables, entries)
    for needle in ("'Stage': name must be", "'hero': also names a table", "'heroes': also an alias of a table",
                   "'foe_units': also names a global", "short name 'Enemy' must be", "c names 'nope', which is no table",
                   "'upside': first and last must be", "'upside': defined twice", "'empty': needs a [scope.tables] map",
                   "table hero is named by scope 'hero' already"):
        check(any(needle in e for e in errors), f"lint_scopes flags {needle!r} ({errors})")
    # Each registry's scopes: the two dungeon games key stage_enemy and stage_object by stage, Himegari its goals and
    # floor sheets and Kamidori its objective rewards too;
    # Arterial keys its area tables by area; Verita a dungeon map's blocks, a war stage's units, a town's sites and a
    # box puzzle's blocks, each by its own number; 戦女神ZERO a world map's areas, a town's sites and a field map's
    # blocks; 魔導巧殻 a battlefield map's cells and deploy entries; 天秤のLa DEA。 a dungeon floor's objects and a
    # place's spots; 神のラプソディ a battle's map cells and deployment slots; 珊海王の円環 a battle field's setting,
    # walls, exit areas, objects and cells, and a world's map, zones and sea areas; 天結いキャッスルマイスター a shop's
    # setting and offers, a training drill's pupils, and a stage's objects, enemies and deployment points;
    # 天冥のコンキスタ a class's battle look, a battle effect's parts, and a map's setting, rows and unit setup;
    # 天結いラビリンスマイスター a town's setting and sites, a shop's offers, and a stage's objects, enemies and deployment
    # points; 戦女神2 a map's chips and objects, a shop's pages and rows, and a crystal's fusions; 幻燐の姫将軍2 a map's
    # units, events and terrain pictures, a shop's pages, and a material's fusions; 空帝戦騎 a map's ships, kinds of cell,
    # objects and events.
    expected = {
        "globals.toml": [("stage", 1, 999, {"enemy": "stage_enemy", "goal": "stage_goal", "object": "stage_object",
                                            "texture": "stage_map_texture"})],
        "globals-kamidori.toml": [("stage", 1, 999, {"enemy": "stage_enemy", "reward": "stage_reward",
                                                     "object": "stage_object", "header": "stage_header",
                                                     "goal": "stage_goal", "ally": "stage_ally", "map": "stage_map",
                                                     "map_row": "stage_map_row"})],
        "globals-arterial.toml": [("area", 1, 299, {"point": "area_point", "route": "area_route", "unit": "area_unit"})],
        "globals-verita.toml": [("dungeon", 1, 49, {"block": "map_block"}), ("war_stage", 1, 5, {"unit": "war_unit"}),
                                ("town", 50, 63, {"site": "town_site"}), ("puzzle", 1, 14, {"block": "puzzle_block"})],
        "globals-bg0.toml": [("world", 1, 4, {"area": "area"}), ("town", 50, 99, {"site": "town_site"}),
                             ("dungeon", 1, 49, {"block": "map_block"})],
        "globals-koukaku.toml": [("battlefield", 1, 221, {"cell": "battlefield_cell", "entry": "battlefield_entry"})],
        "globals-ladea.toml": [("dungeon_floor", 1, 86, {"object": "floor_object"}), ("place", 1, 20, {"spot": "town_spot"})],
        "globals-rhapsody.toml": [("battle", 11, 512, {"cell": "battle_map_cell", "deployment": "deployment_slot"})],
        "globals-sankai.toml": [("battle_field", 0, 373, {"setting": "field_setting", "wall": "field_wall",
                                                          "exit_area": "field_exit_area", "object": "field_object",
                                                          "cell": "field_cell"}),
                                ("world", 1, 29, {"world_map": "world_map", "zone": "zone", "sea_area": "sea_area"})],
        "globals-amayui.toml": [("shop", 1, 2, {"setting": "shop_setting", "offer": "shop_offer"}),
                                ("drill_trainee", 50, 56, {"drill": "drill"}),
                                ("stage", 1, 999, {"object": "stage_object", "enemy": "stage_enemy",
                                                   "deploy_point": "stage_deploy_point"})],
        "globals-fuukan.toml": [("cg_event", 10, 9569, {"cg": "event_cg"}),
                                ("party_formation", 101, 1724, {"slot": "party_slot"}),
                                ("pack", 1, 999, {"entry": "pack_entry"}),
                                ("guest_sortie", 1, 5, {"guest": "guest_slot"}),
                                ("fixed_battle", 1, 257, {"row": "battle_row"}),
                                ("battle_effect", 1, 515, {"part": "battle_effect_part"}),
                                ("floor", 1, 182, {"object": "floor_object"}),
                                ("maze", 40, 125, {"object_cell": "maze_object_cell"}),
                                ("field_leader", 1, 20, {"sprite_set": "leader_sprite_set"}),
                                ("encounter", 1, 632, {"pattern": "encounter_pattern"}),
                                ("studio_shop", 1, 2, {"ware": "studio_ware"})],
        "globals-tenmei.toml": [("look_class", 11, 973, {"look": "class_look"}),
                                ("battle_effect", 10, 713, {"part": "battle_effect_part"}),
                                ("map", 1, 503, {"setting": "map_setting", "row": "map_row", "units": "unit_setup"})],
        "globals-labyrinth.toml": [("town", 1, 99, {"setting": "town_setting", "site": "town_site"}),
                                   ("shop", 1, 1, {"offer": "shop_offer"}),
                                   ("stage", 1, 999, {"object": "stage_object", "enemy": "stage_enemy",
                                                      "deploy_point": "stage_deploy_point"})],
        # Its rooms are scripts, not records built for an id.
        "globals-maidinbunny.toml": [],
        # Its one map and its legions are there from the start.
        "globals-reiki.toml": [],
        "globals-hyakusen.toml": [("floor_stage", 1, 999, {"object": "floor_object"}),
                                   ("encounter", 1, 999, {"party": "encounter_party"}),
                                   ("party_formation", 1, 9999, {"slot": "party_slot"}),
                                   ("town", 1, 99, {"site": "town_site"}),
                                   ("shop", 1, 99, {"ware": "shop_ware"}),
                                   ("growth", 1, 99, {"level": "growth_level"})],
        "globals-soukai.toml": [],
        "globals-soukaiv.toml": [],
        "globals-tayuuta.toml": [("encounter_table", 1, 60, {"group": "encounter_group"}),
                                 ("loot_list", 1, 67, {"entry": "loot"}),
                                 ("animation_shown", 1, 5999, {"clip": "clip"})],
        "globals-mahosuku.toml": [("animation_shown", 1, 999, {"clip": "clip"})],
        "globals-kozukuri.toml": [],
        "globals-bg2.toml": [("field", 0, 199, {"chip": "chip", "object": "map_object"}),
                             ("shop", 1, 239, {"page": "shop_page", "row": "shop_row"}),
                             ("crystal", 210, 239, {"fusion": "fusion"})],
        "globals-pg2.toml": [("field", 0, 69, {"unit": "map_unit", "event": "map_event", "terrain": "field_terrain"}),
                             ("shop", 0, 1, {"page": "shop_page"}), ("material", 164, 195, {"fusion": "fusion"})],
        "globals-kuutei.toml": [("field", 10, 999, {"ship": "map_ship", "tile": "map_tile", "object": "map_object",
                                                    "event": "map_event"})],
    }
    for toml in sorted(Path(G.TOML_DEFAULT).parent.glob("globals*.toml")):
        entries, _ = G.load_toml(toml)
        scopes = G.load_scopes(toml)
        check(G.lint_scopes(scopes, G.load_tables(toml), entries) == [], f"{toml.name} scopes lint clean")
        check([(s["name"], s["first"], s["last"], s["tables"]) for s in scopes] == expected.get(toml.name),
              f"{toml.name} declares the scopes {expected.get(toml.name)}")
    registry = paths.VM_MAP / "globals.toml"
    merged = G.merge(G.load_toml(registry)[0], {})
    tables, scopes = G.load_tables(registry), G.load_scopes(registry)
    reference = G.emit_reference_md(merged, tables, scopes)
    check("### Scope stage" in reference and "| enemy | stage_enemy |" in reference
          and "Ids 1 to 999." in reference, "the reference shows a scope, its ids and its tables")
    out = json.loads(G.emit_json(merged, {}, tables, scopes))
    check([(s["name"], s["first"], s["last"], s["tables"]) for s in out["scopes"]]
          == expected["globals.toml"], "the JSON lists the scopes")


if __name__ == "__main__":
    test_scopes_lint()
    print(f"\n{len(FAILS)} failures")
    sys.exit(1 if FAILS else 0)
