-- DO NOT EDIT -- generated from vm-map/globals-mahosuku.toml and engine/Ome.Engine/Profiles/mahosuku.json by tools/base_mod_build.py --build
-- The record tables of mahosuku-base (data patches spec §6.3), for its tables.lua: each table's
-- record count and the part of the game that builds it (the registry's built_by), and for each field its
-- global, its kind, a row's width and named columns (from 0), and state = true where the field's array
-- lies in its bank's saved prefix, so that a load brings the saved value back. one marks a one-record
-- table's field whose global is the record itself: "cell" a scalar, "row" a 1-D array of its columns.
-- old_fields and old_tables give each old name of a field or a table its current one. scopes gives each
-- scope's ids (first to last) and its tables by short name, which a document reaches as
-- scope.<id>.<short name>.
return {
    format = 1,
    tables = {
        animation = {
            records = 1000,
            built_by = "boot",
            fields = {
                clips = { global = "battle_animation_clips", kind = "integer", width = 3 },
                starts = { global = "battle_animation_starts", kind = "integer", width = 3 },
                x = { global = "battle_animation_x", kind = "integer", width = 3 },
                y = { global = "battle_animation_y", kind = "integer", width = 3 },
            },
        },
        battle_line = {
            records = 1000,
            built_by = "boot",
            fields = {
                actor = { global = "battle_line_actors", kind = "integer" },
                balloons = { global = "battle_line_balloons", kind = "integer", width = 4 },
                colour = { global = "battle_line_colours", kind = "integer" },
                event = { global = "battle_line_events", kind = "integer" },
                item = { global = "battle_line_items", kind = "integer" },
                result = { global = "battle_line_results", kind = "integer" },
                special = { global = "battle_line_specials", kind = "integer" },
                star_limits = { global = "battle_line_star_limits", kind = "integer", width = 2 },
                target = { global = "battle_line_targets", kind = "integer" },
                voices = { global = "battle_line_voices", kind = "integer", width = 2 },
            },
        },
        clip = {
            records = 3,
            built_by = "animation",
            fields = {
                columns = { global = "clip_columns", kind = "integer" },
                frames = { global = "clip_frames", kind = "integer", width = 100 },
                hits = { global = "clip_hits", kind = "integer", width = 5 },
                kind = { global = "clip_kinds", kind = "integer" },
                length = { global = "clip_lengths", kind = "integer" },
                opacities = { global = "clip_opacities", kind = "integer", width = 100 },
                picture = { global = "clip_pictures", kind = "integer" },
                rows = { global = "clip_rows", kind = "integer" },
                sound_frames = { global = "clip_sound_frames", kind = "integer", width = 2 },
                sounds = { global = "clip_sounds", kind = "integer", width = 2 },
                x = { global = "clip_x", kind = "integer", width = 100 },
                y = { global = "clip_y", kind = "integer", width = 100 },
            },
        },
        combatant = {
            records = 30,
            built_by = "boot",
            fields = {
                affinities = { global = "combatant_affinities", kind = "integer", width = 3 },
                attack_animations = { global = "combatant_animations", kind = "integer", width = 15 },
                attack_seconds = { global = "combatant_attack_seconds", kind = "integer" },
                background = { global = "combatant_backgrounds", kind = "integer" },
                balloons = { global = "combatant_balloons", kind = "integer" },
                colour_weights = { global = "combatant_colour_weights", kind = "integer", width = 3 },
                cut_in = { global = "combatant_cut_ins", kind = "integer" },
                cut_in_voice = { global = "combatant_cut_in_voices", kind = "integer" },
                items = { global = "combatant_items", kind = "integer", width = 10 },
                levels = { global = "combatant_levels", kind = "integer", width = 3 },
                name = { global = "combatant_names", kind = "string" },
                pictures = { global = "combatant_pictures", kind = "integer", width = 3 },
                routine = { global = "combatant_routines", kind = "integer" },
                special_animation = { global = "combatant_special_animations", kind = "integer" },
                special_damage = { global = "combatant_special_damages", kind = "integer" },
                time_limit = { global = "combatant_time_limits", kind = "integer" },
            },
        },
        gallery_picture = {
            records = 1000,
            built_by = "boot",
            fields = {
                order = { global = "gallery_orders", kind = "integer" },
                page = { global = "gallery_pages", kind = "integer" },
                pictures = { global = "gallery_pictures", kind = "integer", width = 2 },
                set = { global = "gallery_sets", kind = "integer" },
            },
        },
        item = {
            records = 100,
            built_by = "boot",
            fields = {
                animations = { global = "item_animations", kind = "integer", width = 2 },
                kind = { global = "item_kinds", kind = "integer" },
                level_bonuses = { global = "item_level_bonuses", kind = "integer", width = 3 },
                name = { global = "item_names", kind = "string" },
                texts = { global = "item_texts", kind = "string", width = 3 },
            },
        },
        roulette = {
            records = 36,
            built_by = "boot",
            fields = {
                cells = { global = "roulette_cells", kind = "integer", width = 10 },
            },
        },
        routine = {
            records = 30,
            built_by = "boot",
            fields = {
                actions = { global = "routine_actions", kind = "integer", width = 20 },
                chances = { global = "routine_chances", kind = "integer", width = 20 },
                flags_excluded = { global = "routine_flags_excluded", kind = "integer", width = 20 },
                flags_needed = { global = "routine_flags_needed", kind = "integer", width = 20 },
                values_a = { global = "routine_values_a", kind = "integer", width = 20 },
                values_b = { global = "routine_values_b", kind = "integer", width = 20 },
                values_c = { global = "routine_values_c", kind = "integer", width = 20 },
            },
        },
    },
    scopes = {
        animation_shown = { first = 1, last = 999, tables = { clip = "clip" } },
    },
}
