-- The pg2.tables format's handlers (data patches spec §6, docs/superpowers/specs/2026-11-17-data-patches-design.md).
-- Hand-written. A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- item["100"].buy_price is item[100].buy_price. A table the record map keys by a scope is named through it:
-- field["0"].unit["30"].record is the record of unit 30 on map 0, shop["1"].page["0"].items the first page of 秘密の店,
-- and material["164"].fusion["105"].result what item 105 becomes with material 164. ome-records checks the whole document
-- against the record map before its first write, and writes through this base mod's own accessors. What builds each
-- table, its scope, and which fields a save holds come from lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    -- A one-record table's single cell is written through the base mod's scalars.
    g = maid.names.g,
    labels = { "boot", "field", "shop", "fusion" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = { boot = "pg2.data.layered", field = "pg2.map.loaded", shop = "pg2.shop.loaded",
               fusion = "pg2.fusion.loaded" },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At pg2.data.layered: a contribution's boot tables, after the game's table scripts and every startup script.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At pg2.map.loaded: a contribution's part for the map whose script has just run. A save made on the map holds what is
--- written here, so a load does not come back to it.
function apply_field(event, contribution)
    return applier:apply(contribution, { built_by = "field", scope = { field = event.map } })
end

--- At pg2.shop.loaded: a contribution's part for the shop SHINIT has just filled.
function apply_shop(event, contribution)
    return applier:apply(contribution, { built_by = "shop", scope = { shop = event.shop } })
end

--- At pg2.fusion.loaded: a contribution's part for the material the player has just chosen.
function apply_fusion(event, contribution)
    return applier:apply(contribution, { built_by = "fusion", scope = { material = event.material } })
end
