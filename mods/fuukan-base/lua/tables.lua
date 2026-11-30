-- The fuukan.tables format's handlers (data patches spec §6, docs/superpowers/specs/2026-11-17-data-patches-design.md).
-- Hand-written. A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- item["81"].name is item[81].name. A table the record map keys by a scope is named through it:
-- floor["12"].object["3"].kind is place 12's object slot 3, studio_shop["1"].ware["4"] shop 1's ware 4,
-- party_formation["101"].slot["0"] formation 101's slot 0 and encounter["5"].pattern["1"] group 5's pattern 1.
-- ome-records checks the whole document against the record map before its first write, and writes through this base
-- mod's own accessors. What builds each table, its scope, and which fields a save holds come from
-- lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    g = maid.names.g,
    labels = { "boot", "setfloorobj", "setenc", "setparty", "setsale" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = {
        boot = "fuukan.data.layered",
        setfloorobj = "fuukan.floor.loaded",
        setenc = "fuukan.encounter.loaded",
        setparty = "fuukan.party.loaded",
        setsale = "fuukan.shop.loaded",
    },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At fuukan.data.layered: a contribution's boot tables, after every layer and before INIT2's last work.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At fuukan.floor.loaded: a contribution's part for the place whose objects SETFLOOROBJ has just written. Place 0,
--- group 0 and formation 0 below are no scope's id, so no part is written for them.
function apply_floor(event, contribution)
    return applier:apply(contribution, { built_by = "setfloorobj", scope = { floor = event.place } })
end

--- At fuukan.encounter.loaded: a contribution's part for the encounter group whose patterns SETENC has just written.
function apply_encounter(event, contribution)
    return applier:apply(contribution, { built_by = "setenc", scope = { encounter = event.group } })
end

--- At fuukan.party.loaded: a contribution's part for the enemy formation whose slots SETPARTY has just written.
function apply_party(event, contribution)
    return applier:apply(contribution, { built_by = "setparty", scope = { party_formation = event.formation } })
end

--- At fuukan.shop.loaded: a contribution's part for the studio's shop whose wares SETSALE has just written.
function apply_shop(event, contribution)
    return applier:apply(contribution, { built_by = "setsale", scope = { studio_shop = event.shop } })
end
