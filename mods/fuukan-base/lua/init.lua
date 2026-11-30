-- fuukan-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them, by calling its own scripts
-- (spec §10). A helper's writes are this base mod's, so a mod that uses one lists none of them under [lua] writes; the
-- trace names the mod whose handler called the helper. A helper that calls a script runs in a handler the interpreter
-- invoked (a hook, a watch or an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local levels = maid.names.table("character_levels")
local experience = maid.names.table("character_exp")

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

---Give character `character` `amount` of experience, as a battle's result does: ADDEXP adds it to the character's
---experience (character_exp) while its level (character_levels) is below its cap, the higher of unit_level_caps for
---the character and trade_fact_level_cap, and raises the level while the experience reaches (level² / 2 + 1) × 120,
---taking that much off each time; at the cap the experience goes to 0. A changed level reruns CALCCC (the rank) and
---CALCREVISE (the stats). ADDEXP raises fuukan.experience.award, so do not call this from a handler of that event. The
---character must have joined (a level above 0): ADDEXP would make one that has not a level-1 character. The cells
---ADDEXP reads, current_character_id and script_argument, are put back as they were.
---@param character integer a character id, 1 to 99, that has joined
---@param amount integer the experience, 1 to 999999
---@return integer level the character's level after the gift
---@return integer experience the character's experience after the gift
function base.give_experience(character, amount)
    whole(character, "#1 to 'give_experience'", 1, 99)
    whole(amount, "#2 to 'give_experience'", 1, 999999)
    if levels[character] <= 0 then
        error(string.format("bad argument #1 to 'give_experience' (character %d has not joined)", character), 2)
    end
    local character_before, argument_before = g.current_character_id, g.script_argument
    g.current_character_id, g.script_argument = character, amount
    local ok, err = pcall(maid.vm.call, "ADDEXP")
    g.current_character_id, g.script_argument = character_before, argument_before
    if not ok then error(err, 0) end
    return levels[character], experience[character]
end

return base
