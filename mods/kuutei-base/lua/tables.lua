-- The kuutei.tables format's handlers (data patches spec §6, docs/superpowers/specs/2026-11-17-data-patches-design.md).
-- Hand-written. A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- card["301"].price is card[301].price. A table the record map keys by a scope is named through it:
-- field["50"].ship["2"].level is the level of ship 2 on map 05, and field["91"] map 09A. ome-records checks the whole
-- document against the record map before its first write, and writes through this base mod's own accessors. What builds each
-- table, its scope, and which fields a save holds come from lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    -- A one-record table's single cell is written through the base mod's scalars.
    g = maid.names.g,
    labels = { "boot", "field" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = { boot = "kuutei.data.layered", field = "kuutei.map.loaded" },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- A map's id in a file. The game knows a map by the text in its scripts' names, "05" or "09A" (map_code), and a file by a
--- number: ten times the text's, and 1 to 4 more for the letters A to D.
local function map_id(code)
    local number, letter = string.match(code, "^(%d+)(%a?)$")
    if not number then return nil end
    return tonumber(number) * 10 + (letter == "" and 0 or string.byte(letter) - string.byte("A") + 1)
end

--- At kuutei.data.layered: a contribution's boot tables, after the game's table scripts and every startup script.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At kuutei.map.loaded: a contribution's part for the map whose scripts have just run. A save made on the map holds what is
--- written here, so a load does not come back to it.
function apply_field(event, contribution)
    return applier:apply(contribution, { built_by = "field", scope = { field = map_id(event.map) } })
end
