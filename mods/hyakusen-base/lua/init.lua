-- hyakusen-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them, by calling its own
-- scripts (spec §10). A helper's writes are this base mod's, so a mod that uses one lists none of them under
-- [lua] writes; the trace names the mod whose handler called the helper. Each of them calls a script, so it runs in a
-- handler the interpreter invoked (a hook, a watch or an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local stocks = maid.names.table("item_stock")
local learned = maid.names.table("character_learned_skill_levels")

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

-- Calls a game script with its argument cells set, and puts the cells back as they were.
local function call(script, arguments)
    local before = {}
    for name, value in pairs(arguments) do
        before[name] = g[name]
        g[name] = value
    end
    local ok, err = pcall(maid.vm.call, script)
    for name, value in pairs(before) do g[name] = value end
    if not ok then error(err, 0) end
end

---Give the party `count` of item `item`, as the game does (docs/hyakusen-data-tables.md, "Items"): ADDITEM adds them to
---item_stock, up to 99, or 1 of a key item (item_kinds 1), and sells what goes past that for item_prices. It counts them for
---the missions, marks the item and its skill as known, and after a key item sets its flag and works out the members' titles.
---An item without a kind gives nothing.
---@param item integer an item that can be held, 1 to 1999
---@param count? integer how many, 1 to 99; 1 when nil
---@return integer stock what the party has of it now
function base.give_item(item, count)
    whole(item, "#1 to 'give_item'", 1, 1999)
    count = whole(count == nil and 1 or count, "#2 to 'give_item'", 1, 99)
    call("ADDITEM", { item_in_work = item, item_count_in_work = count, script_argument = g.script_argument,
                      script_argument_2 = g.script_argument_2, script_argument_3 = g.script_argument_3,
                      script_argument_4 = g.script_argument_4, join_unit_id = g.join_unit_id })
    return stocks[item]
end

---Teach a member a skill, as the game does: ADDSKILL keeps the higher of the level it has learned and `level`, marks the
---skill as known, and CALCREVISE works the member out again.
---@param member integer a member, 1 to 99
---@param skill integer a skill, 1 to 999
---@param level? integer 1 to 9; 1 when nil
---@return integer level the level the member has learned now
function base.teach_skill(member, skill, level)
    whole(member, "#1 to 'teach_skill'", 1, 99)
    whole(skill, "#2 to 'teach_skill'", 1, 999)
    level = whole(level == nil and 1 or level, "#3 to 'teach_skill'", 1, 9)
    call("ADDSKILL", { unit_script_argument = member, skill_id_in_work = skill, skill_level_in_work = level,
                       join_unit_id = g.join_unit_id, revise_unit_id = g.revise_unit_id })
    return learned[member][skill]
end

---Restore every member who is with the party, as a place to rest does: RECOVERALL fills HP and SP and takes away the
---conditions that can go.
function base.recover_party()
    call("RECOVERALL", { join_unit_id = g.join_unit_id })
end

return base
