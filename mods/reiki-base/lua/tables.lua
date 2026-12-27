-- The reiki.tables format's handlers (data patches spec §6, docs/superpowers/specs/2026-11-17-data-patches-design.md).
-- Hand-written. A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- item["1"].price is item[1].price. ome-records checks the whole document against the record map before its first write,
-- and writes through this base mod's own accessors. What builds each table, and which fields a save holds, come from
-- lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    -- A one-record table's single cell is written through the base mod's scalars.
    g = maid.names.g,
    labels = { "boot", "new_game" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = { boot = "reiki.data.layered", new_game = "reiki.start.written" },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At reiki.data.layered: a contribution's boot tables, after the game's table scripts and every startup script.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At reiki.start.written: a contribution's tables of a new game (base, country_relation, country_start), after CHINIT,
--- MPINIT and CNINIT, at each boot and again when a new game begins. A save keeps its own values, and a load does not come
--- here.
function apply_start(event, contribution)
    return applier:apply(contribution, { built_by = "new_game" })
end
