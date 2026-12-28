-- The tayuuta.tables format's handlers (data patches spec §6, docs/superpowers/specs/2026-11-17-data-patches-design.md).
-- Hand-written. A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- item["1"].price["1"] is item[1].price[1], the price at rank 1. A table the record map keys by a scope is named through it:
-- encounter_table["1"].group["11"].units["0"] is the first unit of the group 11 in the list 1 of enemies,
-- loot_list["1"].entry["20"].value what a line of the list 1 of found things is, and animation_shown["901"].clip["0"] a clip
-- of the animation 150 at rank 1. ome-records checks the whole document against the record map before its first write, and
-- writes through this base mod's own accessors. What builds each table, its scope, and which fields a save holds come from
-- lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    -- A one-record table's single cell is written through the base mod's scalars.
    g = maid.names.g,
    labels = { "boot", "new_game", "encounter", "floor", "animation" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = { boot = "tayuuta.data.layered", new_game = "tayuuta.start.written", encounter = "tayuuta.encounters.filled",
               floor = "tayuuta.loot.filled", animation = "tayuuta.animation.filled" },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At tayuuta.data.layered: a contribution's boot tables, after the game's table scripts and every startup script.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At tayuuta.start.written: a contribution's members, after CHINIT, before each title. A save keeps its own values, and a
--- load does not come here.
function apply_start(event, contribution)
    return applier:apply(contribution, { built_by = "new_game" })
end

--- At tayuuta.encounters.filled: a contribution's part for the list of enemies ENINIT has just filled. A load of a save made
--- in the dungeon fills it again and comes here again.
function apply_encounters(event, contribution)
    return applier:apply(contribution, { built_by = "encounter", scope = { encounter_table = event.table } })
end

--- At tayuuta.loot.filled: a contribution's part for the list of found things TRINIT has just filled, as above.
function apply_loot(event, contribution)
    return applier:apply(contribution, { built_by = "floor", scope = { loot_list = event.list } })
end

--- At tayuuta.animation.filled: a contribution's part for the animation BTANIME is about to show.
function apply_animation(event, contribution)
    return applier:apply(contribution, { built_by = "animation", scope = { animation_shown = event.animation } })
end
