-- The mahosuku.tables format's handlers (data patches spec §6, docs/superpowers/specs/2026-11-17-data-patches-design.md).
-- Hand-written. A document names records by table, decimal id and field, by the registry's names, as OMS does:
-- combatant["3"].levels["0"] is combatant[3].levels[0], the level in red of 猛悪なる牙. A table the record map keys by a scope
-- is named through it: animation_shown["151"].clip["0"] is the first layer's clip of the animation 151. ome-records checks the
-- whole document against the record map before its first write, and writes through this base mod's own accessors. What builds
-- each table, its scope, and which fields a save holds come from lua/generated/tables.lua.
local records = require("ome-records")

local applier = records.applier {
    map = require("generated.tables"),
    table = maid.names.table,
    -- A one-record table's single cell is written through the base mod's scalars.
    g = maid.names.g,
    labels = { "boot", "animation" },
    -- The event each label is applied at: a document with a part at an event this install does not raise is refused
    -- whole, rather than applied in part (spec §6.2).
    events = { boot = "mahosuku.data.layered", animation = "mahosuku.animation.filled" },
    -- A file that names a table or a field by an old name gets one line for each old name in lua.log.
    log = maid.log.warn,
}

--- At mahosuku.data.layered: a contribution's boot tables, after the game's table scripts and every startup script.
function apply_boot(event, contribution)
    return applier:apply(contribution, { built_by = "boot" })
end

--- At mahosuku.animation.filled: a contribution's part for the animation a battle is about to show.
function apply_animation(event, contribution)
    return applier:apply(contribution, { built_by = "animation", scope = { animation_shown = event.animation } })
end
