-- reiki-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them. A helper's writes are this base
-- mod's, so a mod that uses one lists none of them under [lua] writes; the trace names the mod whose handler called the
-- helper. A helper that calls a script of the game (spec §10) runs in a handler the interpreter invoked (a hook, a watch or
-- an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local country_items = maid.names.table("country_items")
local item_had = maid.names.table("item_had")
local unit_weights = maid.names.table("unit_country_weights")
local template_units = maid.names.table("template_units")
local template_generals = maid.names.table("template_generals")
local states = maid.names.table("legion_states")

local ITEMS, UNITS, TEMPLATES, PLACES = 90, 499, 499, 28    -- the highest ids
local COUNTRIES = 12            -- those on the map
local MOST = 9999               -- of an item, and of a unit in reserve
local LEGIONS = 10              -- of a country

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

-- Runs a script of the game with argument cells set, and puts the cells back. Gives what the script left in `answer`.
local function call_with(cells, script, answer)
    local before = {}
    for cell, value in pairs(cells) do
        before[cell] = g[cell]
        g[cell] = value
    end
    local ok, err = pcall(maid.vm.call, script)
    local result = answer and g[answer]
    for cell, value in pairs(before) do g[cell] = value end
    if not ok then error(err, 0) end
    return result
end

---Give a country `count` of an item, or take them away with a negative count, as the affairs do: it holds 0 to 9999 of
---each. The player's item counts as had in this play, which the affairs and the gifts look at. The dictionary's page lists
---it once the game itself has given one.
---@param item integer an item id, 1 to 90
---@param count? integer the change, -9999 to 9999; 1 when nil
---@param country? integer the country, 1 to 12; the player's when nil
---@return integer held how many the country has now
function base.give_item(item, count, country)
    whole(item, "#1 to 'give_item'", 1, ITEMS)
    count = whole(count == nil and 1 or count, "#2 to 'give_item'", -MOST, MOST)
    country = whole(country == nil and g.player_country or country, "#3 to 'give_item'", 1, COUNTRIES)
    local held = math.max(0, math.min(MOST, country_items[country][item] + count))
    country_items[country][item] = held
    if count > 0 and country == g.player_country then item_had[item] = 1 end
    return held
end

---Put `count` of a unit into a country's reserve, as the game does (ADDUNIT), up to 9999. Their morale is a fifth of the
---country's control. A country takes only units it can have (unit[...].country_weights is not 0), and the player's only one
---of a single hero.
---@param unit integer a unit id, 1 to 499
---@param count? integer how many, 1 to 9999; 1 when nil
---@param country? integer the country, 1 to 12; the player's when nil
---@return integer given how many came, 0 when the country does not take the unit
function base.give_unit(unit, count, country)
    whole(unit, "#1 to 'give_unit'", 1, UNITS)
    count = whole(count == nil and 1 or count, "#2 to 'give_unit'", 1, MOST)
    country = whole(country == nil and g.player_country or country, "#3 to 'give_unit'", 1, COUNTRIES)
    if unit_weights[unit][country] == 0 then return 0 end
    return call_with({ call_arg1 = country, call_arg2 = unit, call_arg3 = count, unit_by_percent = 0 }, "ADDUNIT", "call_arg3")
end

---Raise a legion for a country out of nothing, as the story does (ORGANIZE): the template's units with all their people and
---the template's items, at a base. It costs the country nothing. The template's general has to be a unit that the country
---can have (unit[...].country_weights is not 0); its other units that are not are left out.
---@param country integer the country, 1 to 12
---@param template integer a template of legions, 1 to 499
---@param place? integer a base, 1 to 28; the country's capital when nil
---@return integer? legion the legion's number, nil when the country has ten legions already or cannot have the general
function base.raise_legion(country, template, place)
    whole(country, "#1 to 'raise_legion'", 1, COUNTRIES)
    whole(template, "#2 to 'raise_legion'", 1, TEMPLATES)
    place = whole(place == nil and 0 or place, "#3 to 'raise_legion'", 0, PLACES)
    -- A general of -1 is one the game draws for the country.
    local general = template_units[template][template_generals[template]]
    if general == 0 or (general > 0 and unit_weights[general][country] == 0) then return nil end
    local first = (country - 1) * LEGIONS + 1
    for legion = first, first + LEGIONS - 1 do
        if states[legion] == 0 then
            call_with({ legion_arg = legion, template_arg = template, acting_country = country, organize_place = place,
                        organize_mode = 0 }, "ORGANIZE")
            return states[legion] ~= 0 and legion or nil
        end
    end
    return nil
end

return base
