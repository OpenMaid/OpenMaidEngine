-- The bg2.tables format's handlers (data patches spec §6, docs/superpowers/specs/2026-11-17-data-patches-design.md).
-- Hand-written. A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- item["1000"].buy_price is item[1000].buy_price. A table the record map keys by a scope is named through it:
-- field["42"].chip["3"].flags is map 42's chip kind 3, shop["101"].page["0"].items the first page of the armory at
-- place 1, and crystal["211"].fusion["1001"].result what item 1001 becomes with crystal 211. ome-records checks the
-- whole document against the record map before its first write, and writes through this base mod's own accessors. What
-- builds each table, its scope, and which fields a save holds come from lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    -- A one-record table's single cell is written through the base mod's scalars.
    g = maid.names.g,
    labels = { "boot", "field", "shop", "fusion" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = { boot = "bg2.data.layered", field = "bg2.map.loaded", shop = "bg2.shop.loaded",
               fusion = "bg2.fusion.loaded" },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At bg2.data.layered: a contribution's boot tables, after the game's five table scripts and every startup script.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At bg2.map.loaded: a contribution's part for the map whose script has just run, each time FIELD opens it.
function apply_field(event, contribution)
    return applier:apply(contribution, { built_by = "field", scope = { field = event.map } })
end

--- At bg2.shop.loaded: a contribution's part for the shop SHINIT has just filled. A shop is a kind at a place, and its
--- id in the format is 100 x kind + place (the registry's [[scope]] shop).
function apply_shop(event, contribution)
    return applier:apply(contribution, { built_by = "shop", scope = { shop = 100 * event.kind + event.place } })
end

--- At bg2.fusion.loaded: a contribution's part for the crystal the player has just chosen.
function apply_fusion(event, contribution)
    return applier:apply(contribution, { built_by = "fusion", scope = { crystal = event.crystal } })
end
