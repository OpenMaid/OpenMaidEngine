-- amayui-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them, by calling its own scripts
-- (spec §10). A helper's writes are this base mod's, so a mod that uses one lists none of them under [lua] writes; the
-- trace names the mod whose handler called the helper. A helper that calls a script runs in a handler the interpreter
-- invoked (a hook, a watch or an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local stocks = maid.names.table("item_stock")

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

---Give the player `count` of item `item`, as the game does: ADDITEM adds the count to the item's stock (item_stock)
---when the item has a category (item_categories above 0; it gives nothing of category 0), and keeps the stock within
---0 and 99, or 1 for an item of category 1 (重要); what goes past that is sold at the item's second price, into the
---money. It sets G[0x8edfb + item] and, unless the game is in a mode that marks nothing (G[0x708024] or
---debug_reign_active), marks the item known (item_known_flags) and its skills learned, in the save and the shared
---profile. For an item of category 1 it sets cell 9000 + item of scene_played_flags to whether the player holds one. On
---a floor (G[0x5cd87] 1) it runs CHECKMISSION and counts the item for the stage's missions that collect it. The
---argument cells ADDITEM reads are put back as they were.
---@param item integer an item id, 1 to 3999
---@param count? integer how many, 1 to 99; 1 when nil
---@return integer stock the item's stock after the gift
function base.give_item(item, count)
    whole(item, "#1 to 'give_item'", 1, 3999)
    count = whole(count == nil and 1 or count, "#2 to 'give_item'", 1, 99)
    local item_before, count_before = g.item_in_work, g.item_count_in_work
    g.item_in_work, g.item_count_in_work = item, count
    local ok, err = pcall(maid.vm.call, "ADDITEM")
    g.item_in_work, g.item_count_in_work = item_before, count_before
    if not ok then error(err, 0) end
    return stocks[item]
end

return base
