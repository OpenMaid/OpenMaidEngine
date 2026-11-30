-- tenmei-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them, by calling its own scripts
-- (spec §10). A helper's writes are this base mod's, so a mod that uses one lists none of them under [lua] writes; the
-- trace names the mod whose handler called the helper. A helper that calls a script runs in a handler the interpreter
-- invoked (a hook, a watch or an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local counts = maid.names.table("item_counts")
local classes = maid.names.table("item_classes")
local kinds = maid.names.table("item_kinds")

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

---Give the party `count` of item `item`, as a mission's reward does (RESULT): ADDITEM adds the count to item_counts,
---keeps it from 0 to 999 (an item of class 1 and kind 1 to 1), sets the item's item_obtained_flags, marks it known (and
---the skill it gives) in the save and in the shared profile, and inside a stage counts it toward the stage's missions
---to get that item. A negative count takes items away, down to 0. It raises no event of this base mod. The cells
---ADDITEM reads, item_in_work and item_count_in_work, are put back as they were.
---@param item integer an item id, 1 to 3999, whose class and kind ITINIT has written
---@param count integer how many to add, -999 to 999 and not 0; a negative count takes them away
---@return integer count how many of the item the party has after the gift
function base.give_item(item, count)
    whole(item, "#1 to 'give_item'", 1, 3999)
    whole(count, "#2 to 'give_item'", -999, 999)
    if count == 0 then error("bad argument #2 to 'give_item' (a count other than 0 expected)", 2) end
    if classes[item] < 1 or kinds[item] < 1 then
        error(string.format("bad argument #1 to 'give_item' (item %d has no class or kind: ITINIT writes no such item)",
                            item), 2)
    end
    local item_before, count_before = g.item_in_work, g.item_count_in_work
    g.item_in_work, g.item_count_in_work = item, count
    local ok, err = pcall(maid.vm.call, "ADDITEM")
    g.item_in_work, g.item_count_in_work = item_before, count_before
    if not ok then error(err, 0) end
    return counts[item]
end

return base
