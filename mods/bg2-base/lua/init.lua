-- bg2-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them, by calling its own scripts
-- (spec §10). A helper's writes are this base mod's, so a mod that uses one lists none of them under [lua] writes; the
-- trace names the mod whose handler called the helper. A helper that calls a script runs in a handler the interpreter
-- invoked (a hook, a watch or an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local store = maid.names.table("item_counts")

-- The key items, which ADDITEM puts in the party's own bag (ADDITEM@0x49), and the cells that bag has.
local FIRST_KEY_ITEM, LAST_KEY_ITEM = 300, 398
local TEAM_BAG_CELLS = 32

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

-- Runs a script of the game with one argument cell set, and puts the cell back. Returns what the script left in it.
local function call_with(cell, value, script)
    local before = g[cell]
    g[cell] = value
    local ok, err = pcall(maid.vm.call, script)
    local left = g[cell]
    g[cell] = before
    if not ok then error(err, 0) end
    return left
end

---Give the player `count` of item `item`, one by one, as the game does (ADDITEM): each goes to the bag of the first
---character with the party who has a free cell (32 each), and else to the common store, which holds 99 of a kind. A
---key item (300 to 398) goes to the party's own bag instead, which has 32 cells; the game does not check them, so this
---does. Each marks the item found, for all saves. Stops when one finds no room.
---@param item integer an item id, 100 to 2999
---@param count? integer how many, 1 to 99; 1 when nil
---@return integer given how many found room
function base.give_item(item, count)
    whole(item, "#1 to 'give_item'", 100, 2999)
    count = whole(count == nil and 1 or count, "#2 to 'give_item'", 1, 99)
    local key_item = item >= FIRST_KEY_ITEM and item <= LAST_KEY_ITEM
    for given = 0, count - 1 do
        if key_item and g.team_item_count >= TEAM_BAG_CELLS then return given end
        local stored = math.max(store[item], 0)          -- -1 while the party never had one
        local left = call_with("item_arg_id", item, "ADDITEM")
        -- ADDITEM clears its argument once a character's bag took the item; the store took it if its count rose.
        if not key_item and left ~= 0 and store[item] == stored then return given end
    end
    return count
end

---Work a character's values out again from its parameters and what it wears, as the character pages do (CALCBATP): the
---level, the highest HP, MP and TP, the attack, the defense and the rest. HP, MP and TP above their new highest come
---down to it. The game does this by itself when a character page shows the character, but not in the field, so call it
---after changing a parameter, a worn item or the bonuses of one.
---@param character integer a character id, 0 to 15
function base.recalculate(character)
    whole(character, "#1 to 'recalculate'", 0, 15)
    call_with("character_arg_id", character, "CALCBATP")
end

return base
