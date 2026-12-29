-- The hyakusen.tables format's handlers (data patches spec §6,
-- docs/superpowers/specs/2026-11-17-data-patches-design.md). Hand-written.
-- A document names records by table, decimal id and field, by the registry's names, as OMS does: item["101"].name is
-- item[101].name. A table the record map keys by a scope is named through it: shop["1"].ware["4"].stock is what shop 1 has
-- of its ware 4. ome-records checks the whole document against the record map before its first write, and writes through
-- this base mod's own accessors. What builds each table, its scope, and which fields a save holds come from
-- lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    -- A one-record table's single cell is written through the base mod's scalars.
    g = maid.names.g,
    labels = { "boot", "setfloorobj", "setenc", "setparty", "setsite", "setsale", "setabi" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = {
        boot = "hyakusen.data.layered",
        setfloorobj = "hyakusen.floor.loaded",
        setenc = "hyakusen.encounter.loaded",
        setparty = "hyakusen.party.loaded",
        setsite = "hyakusen.town.loaded",
        setsale = "hyakusen.shop.loaded",
        setabi = "hyakusen.growth.loaded",
    },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At hyakusen.data.layered: a contribution's boot tables, after every layer and before INIT2's last work.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At hyakusen.floor.loaded: a contribution's part for a floor whose objects SETFLOOROBJ has just read.
function apply_floor(event, contribution)
    return applier:apply(contribution, { built_by = "setfloorobj", scope = { floor_stage = event.floor } })
end

--- At hyakusen.encounter.loaded: a contribution's part for an encounter group whose parties SETENC has just read.
function apply_encounter(event, contribution)
    return applier:apply(contribution, { built_by = "setenc", scope = { encounter = event.group } })
end

--- At hyakusen.party.loaded: a contribution's part for a party whose enemies SETPARTY has just read.
function apply_party(event, contribution)
    return applier:apply(contribution, { built_by = "setparty", scope = { party_formation = event.formation } })
end

--- At hyakusen.town.loaded: a contribution's part for a town whose places SETSITE has just read.
function apply_town(event, contribution)
    return applier:apply(contribution, { built_by = "setsite", scope = { town = event.town } })
end

--- At hyakusen.shop.loaded: a contribution's part for a shop whose wares SETSALE has just read.
function apply_shop(event, contribution)
    return applier:apply(contribution, { built_by = "setsale", scope = { shop = event.shop } })
end

--- At hyakusen.growth.loaded: a contribution's part for a member whose growth SETABI has just read.
function apply_growth(event, contribution)
    return applier:apply(contribution, { built_by = "setabi", scope = { growth = event.unit } })
end
