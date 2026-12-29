-- soukai-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them. A helper's writes are this base
-- mod's, so a mod that uses one lists none of them under [lua] writes; the trace names the mod whose handler called the
-- helper. None of them calls a script of the game, so they work in the console too.

local g = maid.names.g
local scripts = maid.names.table("scene_scripts")
local places = maid.names.table("scene_places")
local dates = maid.names.table("scene_dates")
local times = maid.names.table("scene_times")

local AFFECTIONS = { stia = "affection_stia", rino = "affection_rino", safine = "affection_safine",
                     merika = "affection_merika", rani = "affection_rani", ulrike = "affection_ulrike" }
local SCENE, BATTLE = 1, 4                              -- system_mode

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

---Show a scene next, as SCJUMP and BTJUMP do for the one they chose. For a handler of soukai.game.started,
---soukai.story.searched (kind 1), soukai.scene.entered or soukai.battle.branch_chosen.
---@param scene integer a scene that has a script, 1 to 1999
function base.play_scene(scene)
    whole(scene, "#1 to 'play_scene'", 1, 1999)
    if scripts[scene] == 0 then error("scene " .. scene .. " has no script", 2) end
    g.system_mode, g.scene_loop, g.scene_id, g.scene_script_id = SCENE, 0, scene, scripts[scene]
    if scene < 1000 then
        g.scene_place, g.scene_date, g.scene_time = places[scene], dates[scene], times[scene]
    end
end

---Begin a battle next, as a scene that leads to one does: its numbers and flags are cleared, and its first step follows. For a
---handler of soukai.game.started: the battle comes in place of the first scene.
---@param battle integer a battle BTJUMP knows, such as 110
function base.begin_battle(battle)
    whole(battle, "#1 to 'begin_battle'", 1, 999)
    g.battle_step_bits, g.battle_step = 0, 0
    g.battle_turn, g.battle_success, g.battle_alert = 0, 0, 0
    g.ship_depth, g.enemy_range, g.ship_damage = 0, 0, 0
    g.battle_clock_speed = 10
    for name, count in pairs { battle_situation = 5, effect_changes = 6, effect_situation = 5, effect_flags_set = 2,
                               effect_flags_cleared = 2, effect_affections = 6, battle_flags = 1000 } do
        local cells = maid.names.table(name)
        for index = 0, count - 1 do cells[index] = 0 end
    end
    g.effect_clock_speed = 0
    g.battle, g.battle_running, g.system_mode = battle, 1, BATTLE
end

---Bring the captain and a woman closer, as a choice does.
---@param woman string "stia", "rino", "safine", "merika", "rani" or "ulrike"
---@param points integer the change, -99 to 99
---@return integer affection what it is now, 0 to 99
function base.raise_affection(woman, points)
    local name = AFFECTIONS[woman]
    if not name then
        error("bad argument #1 to 'raise_affection' (\"stia\", \"rino\", \"safine\", \"merika\", \"rani\" or \"ulrike\" " ..
              "expected, got " .. tostring(woman) .. ")", 2)
    end
    whole(points, "#2 to 'raise_affection'", -99, 99)
    g[name] = math.max(0, math.min(99, g[name] + points))
    return g[name]
end

return base
