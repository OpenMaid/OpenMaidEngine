-- The labyrinth.tables format's handlers (data patches spec §6,
-- docs/superpowers/specs/2026-11-17-data-patches-design.md). Hand-written.
-- A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- item["101"].name is item[101].name. A table the record map keys by a scope is named through it:
-- stage["11"].enemy["3"].unit_id is stage 11's enemy slot 3, town["2"].site["4"].x the x of site 4 of the town in
-- world area 2 and shop["1"].offer["4"].price the price of shop 1's offer 4. ome-records checks the whole document
-- against the record map before its first write, and writes through this base mod's own accessors. What builds each
-- table, its scope, and which fields a save holds come from lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    -- A one-record table's single cell is written through the base mod's scalars.
    g = maid.names.g,
    labels = { "boot", "stage", "town", "mart" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = {
        boot = "labyrinth.data.layered",
        stage = "labyrinth.stage.loaded",
        town = "labyrinth.town.loaded",
        mart = "labyrinth.shop.loaded",
    },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At labyrinth.data.layered: a contribution's boot tables, after every layer and before INIT2's last work.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At labyrinth.stage.loaded: a contribution's part for the stage whose loaders SETSTAGE has just run, for a floor's
--- entry, a load inside the stage, the stage select or the party screen.
function apply_stage(event, contribution)
    return applier:apply(contribution, { built_by = "stage", scope = { stage = event.stage } })
end

--- At labyrinth.town.loaded: a contribution's part for the town whose loaders TOWN has just run, on each pass.
function apply_town(event, contribution)
    return applier:apply(contribution, { built_by = "town", scope = { town = event.area } })
end

--- At labyrinth.shop.loaded: a contribution's part for the shop whose loaders MART has just run, at each visit to its
--- buy screen.
function apply_shop(event, contribution)
    return applier:apply(contribution, { built_by = "mart", scope = { shop = event.shop } })
end
