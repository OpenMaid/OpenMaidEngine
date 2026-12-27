-- pg2-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them, by calling its own scripts
-- (spec §10). A helper's writes are this base mod's, so a mod that uses one lists none of them under [lua] writes; the
-- trace names the mod whose handler called the helper. A helper that calls a script runs in a handler the interpreter
-- invoked (a hook, a watch or an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local store = maid.names.table("store_counts")
local abilities = maid.names.table("character_abilities")
local levels = maid.names.table("character_ability_levels")

local STORE_LIMIT = 99          -- of a kind; ADDITEM adds none past it
local HIGHEST_LEVEL = 4         -- an ability's five levels are 0 to 4

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

-- Runs a script of the game with argument cells set, and puts the cells back.
local function call_with(cells, script)
    local before = {}
    for cell, value in pairs(cells) do
        before[cell] = g[cell]
        g[cell] = value
    end
    local ok, err = pcall(maid.vm.call, script)
    for cell, value in pairs(before) do g[cell] = value end
    if not ok then error(err, 0) end
end

---Give the player `count` of item `item`, one by one, as the game does (ADDITEM): each goes to the common store, which
---holds 99 of a kind, and marks the item known and found, for all saves.
---@param item integer an item id, 100 to 999
---@param count? integer how many, 1 to 99; 1 when nil
---@return integer given how many found room
function base.give_item(item, count)
    whole(item, "#1 to 'give_item'", 100, 999)
    count = whole(count == nil and 1 or count, "#2 to 'give_item'", 1, STORE_LIMIT)
    for given = 0, count - 1 do
        if store[item] >= STORE_LIMIT then return given end
        call_with({ item_arg_id = item }, "ADDITEM")
    end
    return count
end

---Raise one of a character's five abilities by a level, as the talks on a map do (ADDSP), up to the fifth. On a map it
---takes hold of the character's unit at once.
---@param character integer a character id, 0 to 99
---@param slot integer which of the five, 1 to 5
---@return boolean raised false when the slot is empty or at its highest level already
function base.raise_ability(character, slot)
    whole(character, "#1 to 'raise_ability'", 0, 99)
    whole(slot, "#2 to 'raise_ability'", 1, 5)
    if abilities[character][slot - 1] == 0 or levels[character][slot - 1] >= HIGHEST_LEVEL then return false end
    call_with({ ability_gain_character = character, ability_gain_slot = slot }, "ADDSP")
    return true
end

return base
