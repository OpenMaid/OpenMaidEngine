-- DO NOT EDIT -- generated from vm-map/globals-soukai.toml and engine/Ome.Engine/Profiles/soukai.json by tools/base_mod_build.py --build
-- The record tables of soukai-base (data patches spec §6.3), for its tables.lua: each table's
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
        gallery_picture = {
            records = 1000,
            built_by = "boot",
            fields = {
                pictures = { global = "gallery_pictures", kind = "integer", width = 2 },
                position = { global = "gallery_positions", kind = "integer" },
                set = { global = "gallery_sets", kind = "integer" },
                tab = { global = "gallery_tabs", kind = "integer" },
            },
        },
        scene = {
            records = 2000,
            built_by = "boot",
            fields = {
                date = { global = "scene_dates", kind = "string" },
                kind = { global = "scene_kinds", kind = "integer" },
                patrol_people = { global = "scene_patrol_people", kind = "integer", width = 3 },
                place = { global = "scene_places", kind = "string" },
                script = { global = "scene_scripts", kind = "integer" },
                time = { global = "scene_times", kind = "string" },
            },
        },
        speaker = {
            records = 1000,
            built_by = "boot",
            fields = {
                character = { global = "speaker_characters", kind = "integer" },
                full_name = { global = "speaker_full_names", kind = "string" },
                history_picture = { global = "speaker_history_pictures", kind = "integer" },
                is_woman = { global = "speaker_is_woman", kind = "integer" },
                name = { global = "speaker_names", kind = "string" },
                voice_group = { global = "character_voice_groups", kind = "integer" },
            },
        },
    },
}
