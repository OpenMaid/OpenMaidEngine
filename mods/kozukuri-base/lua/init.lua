-- kozukuri-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them. A helper's writes are this
-- base mod's, so a mod that uses one lists none of them under [lua] writes; the trace names the mod whose handler called the
-- helper. None of them calls a script of the game, so they work in the console too.

local g = maid.names.g
local states = maid.names.table("unit_states")
local affections = maid.names.table("unit_affections")
local spent = maid.names.table("unit_money_spent")
local costs = maid.names.table("unit_affection_costs")
local fighters = maid.names.table("fighter_units")
local guts = maid.names.table("fighter_guts")
local gauges = maid.names.table("fighter_gauges")

local TRAINING = {}
for _, value in ipairs { "gain", "brake", "speed", "weight" } do
    TRAINING[value] = { steps = maid.names.table("unit_" .. value .. "_levels"),
                        limits = maid.names.table("unit_" .. value .. "_limits") }
end

local UNITS, FIRST_CHILD, FIELD = 99, 50, 99
local NAMED, JOINED, TAKEN_OVER = 1, 2, 65536   -- bits 0, 1 and 16 of unit_states

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

---Give the player points (番長ポイント), or take some with a number below 0. The game keeps 0 to 999.
---@param points integer the change, -999 to 999
---@return integer money what the player has now
function base.give_points(points)
    whole(points, "#1 to 'give_points'", -999, 999)
    g.money = math.max(0, math.min(999, g.money + points))
    return g.money
end

---Make a unit join, or leave, and count the allies and the children again, as SETCHSTATE does for a scene. One who joins
---has their name in the message window from then on. The event kozukuri.unit.state_set is SETCHSTATE's and does not come.
---@param unit integer a unit, 1 to 49 one of the people, 50 to 99 a child
---@param joined? boolean false to leave; true when nil
function base.set_joined(unit, joined)
    whole(unit, "#1 to 'set_joined'", 1, UNITS)
    local state = states[unit]
    if joined == false then
        state = bit32.band(state, bit32.bnot(JOINED))
    else
        state = bit32.bor(bit32.band(state, bit32.bnot(TAKEN_OVER)), NAMED, JOINED)
    end
    states[unit] = state
    local allies, children = 0, 0
    for each = 1, UNITS do
        if bit32.band(states[each], TAKEN_OVER + JOINED) == JOINED then
            if each < FIRST_CHILD then
                allies = allies + 1
            elseif each ~= 50 and each ~= 61 then       -- SETCHSTATE leaves these two out
                children = children + 1
            end
        end
    end
    g.allies, g.children = allies, children
end

---Bring the hero and a unit closer, as so many points spent at home do, without taking the points. A unit without a price for
---it (unit_affection_costs 0) stays as it is.
---@param unit integer one of the people, 1 to 49
---@param points integer how many points, 0 to 999
---@return integer affection what it is now, 0 to 100
function base.raise_affection(unit, points)
    whole(unit, "#1 to 'raise_affection'", 1, FIRST_CHILD - 1)
    whole(points, "#2 to 'raise_affection'", 0, 999)
    if costs[unit] > 0 then
        spent[unit] = spent[unit] + points
        affections[unit] = math.min(100, math.floor(spent[unit] * 100 / costs[unit]))
    end
    return affections[unit]
end

---Train a unit without points: as many steps as asked for, up to the unit's limit. A step adds 1 to the value in a battle; one
---that has begun keeps its own.
---@param unit integer a unit that can join, 1 to 99
---@param value string "gain" (気合), "brake" (制動), "speed" (速度) or "weight" (重量)
---@param steps? integer how many, 1 to 10; 1 when nil
---@return integer level the steps it has now
function base.train(unit, value, steps)
    whole(unit, "#1 to 'train'", 1, UNITS)
    local training = TRAINING[value]
    if not training then
        error("bad argument #2 to 'train' (\"gain\", \"brake\", \"speed\" or \"weight\" expected, got " ..
              tostring(value) .. ")", 2)
    end
    steps = whole(steps == nil and 1 or steps, "#3 to 'train'", 1, 10)
    local before = training.steps[unit]
    training.steps[unit] = math.max(before, math.min(training.limits[unit], before + steps))
    return training.steps[unit]
end

---Show a section of the story next, as SCJUMP does for one it found. For a handler of kozukuri.section.searched.
---@param section integer a section, 0 to 1999
function base.play_section(section)
    whole(section, "#1 to 'play_section'", 0, 1999)
    g.system_mode, g.scene_entry_label, g.story_section = 1, 0, section
end

---Fill the gauge of who stands at a place of the field, as enough collisions do: the unit is heavier, stops better and can use
---its skill until the gauge is empty again. For a handler of an event of a battle.
---@param place integer 0 the player's unit, 1 and up the enemies
function base.fill_gauge(place)
    whole(place, "#1 to 'fill_gauge'", 0, FIELD)
    if fighters[place] > 0 then gauges[place] = guts[place] end
end

return base
