-- maidinbunny-base's helpers (Lua scripting spec §9.3): changes made the way the game's own scripts make them. A helper's
-- writes are this base mod's, so a mod that uses one lists none of them under [lua] writes; the trace names the mod whose
-- handler called the helper. redraw calls two of the game's scripts (spec §10), so it runs in a handler the interpreter
-- invoked (a hook, a watch or an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local levels = maid.names.table("item_levels")

-- Items 10 and 11 hold a count. What holds them sets the most she can carry: the bag (item 17, levels 0 to 2) for the
-- bombs, the bucket (item 15, levels 1 to 3; without one she has no rags) for the rags (CARROT, ITEM_015).
local BOMBS, RAGS, BUCKET, BAG, LAST_ITEM = 10, 11, 15, 17, 28
local MOST = {
    [BOMBS] = { holder = BAG, [0] = 4, 8, 16 },
    [RAGS] = { holder = BUCKET, [0] = 0, 10, 20, 50 },
}

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

---Draw the status bar and the room again. The game's loop draws the money, the keys and the hit points by itself when they
---change. It leaves the weapon, the chosen item and the number beside it to the script that changes them, so a handler
---that changes one of those in the middle of a room calls this (SHSTATE draws the bar, and FIELDS the map in it and the
---room's two pictures). Before the first room, and in maidinbunny.room.ready, it is not needed for the room.
function base.redraw()
    maid.vm.call("SHSTATE")
    maid.vm.call("FIELDS")
end

---Give Elena an item, by its number in the menu's order (0 to 28). Bombs (10) and rags (11) are counted: `amount` more, up
---to the most her bag or her bucket holds, and none of the rags without a bucket. Of every other item she has a level:
---`amount` is that level, 1 when nil, and one she has already never falls. The first bucket gives her no rags, and the
---first bag no bombs.
---@param item integer an item, 0 to 28
---@param amount? integer how many, or which level; 1 when nil
---@return integer has what she has of the item now, 0 for none
function base.give_item(item, amount)
    whole(item, "#1 to 'give_item'", 0, LAST_ITEM)
    amount = whole(amount == nil and 1 or amount, "#2 to 'give_item'", 1, 99)
    local most = MOST[item]
    if most then
        local holds = most[levels[most.holder]] or most[#most]
        -- Both counts are -1 in a new game: the bombs until she has one, the rags until she has a bucket.
        if holds == 0 then return math.max(levels[item], 0) end
        levels[item] = math.max(levels[item], math.min(math.max(levels[item], 0) + amount, holds))
    else
        levels[item] = math.max(levels[item], amount)
        -- The rags are counted from 0 once she has a bucket (SGET15).
        if item == BUCKET then levels[RAGS] = math.max(levels[RAGS], 0) end
    end
    return levels[item]
end

---Give Elena hit points back, up to the most she can have. One carrot of the status bar is two points.
---@param points integer how many, 1 or more
---@return integer has her hit points now
function base.heal(points)
    whole(points, "#1 to 'heal'", 1, 9999)
    local hit_points = maid.names.table("object_hit_points")
    hit_points[0] = math.max(hit_points[0], math.min(hit_points[0] + points, g.max_hit_points))
    return hit_points[0]
end

return base
