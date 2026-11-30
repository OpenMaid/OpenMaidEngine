-- The tenmei.tables format's handlers (data patches spec §6, docs/superpowers/specs/2026-11-17-data-patches-design.md).
-- Hand-written. A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- item["101"].name is item[101].name. A table the record map keys by a scope is named through it:
-- map["1"].units["3"].unit is map 1's unit setup slot 3, map["1"].row["2"].land the land kinds of its row 2, and
-- look_class["11"].look["0"].scale class 11's look.
-- ome-records checks the whole document against the record map before its first write, and writes through this base
-- mod's own accessors. What builds each table, its scope, and which fields a save holds come from
-- lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    g = maid.names.g,
    labels = { "boot", "setmapdata", "setcp" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = {
        boot = "tenmei.data.layered",
        setmapdata = "tenmei.map.loaded",
        setcp = "tenmei.class_look.loaded",
    },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At tenmei.data.layered: a contribution's boot tables, after every layer and before INIT2's last work.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At tenmei.map.loaded: a contribution's part for the map whose size, grids and unit setup SETMAPDATA has just
--- written, before it places the setup's slots.
function apply_map(event, contribution)
    return applier:apply(contribution, { built_by = "setmapdata", scope = { map = event.map } })
end

--- At tenmei.class_look.loaded: a contribution's part for the class whose look SETCP has just written.
function apply_class_look(event, contribution)
    return applier:apply(contribution, { built_by = "setcp", scope = { look_class = event.class } })
end
