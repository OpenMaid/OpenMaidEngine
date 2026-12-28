-- mahosuku-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them. A helper's writes are this
-- base mod's, so a mod that uses one lists none of them under [lua] writes; the trace names the mod whose handler called the
-- helper. None of them calls a script of the game, so they work in the console too.

local g = maid.names.g
local held = maid.names.table("item_counts")
local seen = maid.names.table("item_seen")
local kinds = maid.names.table("item_kinds")
local levels = maid.names.table("levels")
local affections = maid.names.table("affections")
local stars = maid.names.table("battle_stars")
local most = maid.names.table("battle_max_stars")

local ITEMS, COLOURS, CHARACTERS = 99, 3, 8
local GABUKICHI, ACCESSORY = 1, 3           -- the one item of a battle there is one of, and the kind of the accessories

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

---Put `count` of an item into the bag, or take them out of it with a negative count, as ADDITEM does: the bag takes 9 of an
---item, and 1 of ガブキチ召喚 (item 1) and of each accessory. ADDITEM itself keeps none of an item past 24; this does. An
---accessory that goes is taken off. The event mahosuku.item.added is ADDITEM's and does not come.
---@param item integer an item id, 1 to 99
---@param count? integer the change, -9 to 9; 1 when nil
---@return integer moved how many went in or out
function base.give_item(item, count)
    whole(item, "#1 to 'give_item'", 1, ITEMS)
    count = whole(count == nil and 1 or count, "#2 to 'give_item'", -9, 9)
    local room = (item == GABUKICHI or kinds[item] == ACCESSORY) and 1 or 9
    local before = held[item]
    held[item] = math.max(0, math.min(room, before + count))
    if held[item] > 0 then seen[item] = 1 end
    if held[item] == 0 and g.accessory == item then g.accessory = 0 end
    return math.abs(held[item] - before)
end

---Raise フローラ's level in a colour for good, or lower it with a number below 0: between 1 and 20, as far as the game counts
---it. A level is also the number of stars of that colour she takes into a battle; one that has begun keeps its own.
---@param colour integer 0 紅蓮 (red), 1 翡翠 (green), 2 紺碧 (blue)
---@param by? integer how much, -19 to 19; 1 when nil
---@return integer level the level she has now
function base.raise_level(colour, by)
    whole(colour, "#1 to 'raise_level'", 0, COLOURS - 1)
    by = whole(by == nil and 1 or by, "#2 to 'raise_level'", -19, 19)
    levels[colour] = math.max(1, math.min(20, levels[colour] + by))
    return levels[colour]
end

---Bring クロイツ and one of the heroines closer, as a choice or a scene does by 5. The later chapters ask for 20 to 45.
---@param character integer 2 フローラ, 3 ティーア, 4 マリア, 5 リカ, 6 ミーツ, 7 アンジェラ
---@param by? integer how much, -100 to 100; 5 when nil
---@return integer affection what it is now
function base.raise_affection(character, by)
    whole(character, "#1 to 'raise_affection'", 2, CHARACTERS - 1)
    by = whole(by == nil and 5 or by, "#2 to 'raise_affection'", -100, 100)
    affections[character] = math.max(0, affections[character] + by)
    return affections[character]
end

---Give a side of the battle some of its stars back, as 輪命の聖水 does: never more of a colour than it began with. For a
---handler of mahosuku.battle.item_used or another event of a battle; the page shows them with the next thing it draws.
---@param side integer 0 フローラ, 1 her enemy
---@param colour integer 0 red, 1 green, 2 blue
---@param count integer how many, 1 to 20
---@return integer given how many it got
function base.restore_stars(side, colour, count)
    whole(side, "#1 to 'restore_stars'", 0, 1)
    whole(colour, "#2 to 'restore_stars'", 0, COLOURS - 1)
    whole(count, "#3 to 'restore_stars'", 1, 20)
    local before = stars[side][colour]
    stars[side][colour] = math.max(before, math.min(most[side][colour], before + count))
    return stars[side][colour] - before
end

return base
