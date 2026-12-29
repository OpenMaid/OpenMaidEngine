-- soukaiv-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them. A helper's writes are this base
-- mod's, so a mod that uses one lists none of them under [lua] writes; the trace names the mod whose handler called the
-- helper. None of them calls a script of the game, so they work in the console too.

local g = maid.names.g
local scripts = maid.names.table("scene_scripts")
local places = maid.names.table("scene_places")
local dates = maid.names.table("scene_dates")
local times = maid.names.table("scene_times")

local SCENE = 1                                         -- system_mode

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

---Show a scene next, as SCJUMP does for the one it found. For a handler of soukaiv.game.started, soukaiv.story.searched or
---soukaiv.scene.entered.
---@param scene integer a scene that has a script, 0 to 1999
function base.play_scene(scene)
    whole(scene, "#1 to 'play_scene'", 0, 1999)
    if scripts[scene] == 0 then error("scene " .. scene .. " has no script", 2) end
    g.system_mode, g.scene_loop, g.scene_id, g.scene_script_id = SCENE, 0, scene, scripts[scene]
    if scene < 1000 then
        g.scene_place, g.scene_date, g.scene_time = places[scene], dates[scene], times[scene]
    end
end

---Shift where ルツィア puts the weight, as a choice does: the mission (above 0) or the crew (below 0).
---@param points integer the change, -99 to 99
---@return integer weight what it is now
function base.lean_to_mission(points)
    whole(points, "#1 to 'lean_to_mission'", -99, 99)
    g.mission_over_crew = g.mission_over_crew + points
    return g.mission_over_crew
end

return base
