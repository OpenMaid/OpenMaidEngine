-- The floors' definitions, by stage id: what the data files of the kind example.random-dungeon.floors say. A session
-- builds them at its boot (kamidori.data.layered) and Lua values last one session, so every session has them before a
-- stage's loaders run. A later file's ranges and texts replace an earlier file's, and its lists (enemy, treasure,
-- chest, gather, mine) are added to the earlier ones: that is how another mod puts its monster on a floor.

local game = require("kamidori-base")

local M = {}

local floors = {}   -- [stage] = the floor's definition
local taken = {}    -- the contributions already merged this session: one event may be raised more than once

local RANGES = { "levels", "width", "height", "enemies", "vortexes", "treasures", "gathering" }

local function range(value, where)
  if #value ~= 2 or value[1] > value[2] then error(where .. " takes two values, the lower first", 0) end
  return { value[1], value[2] }
end

-- A unit or an item the installed game does not have (one of an append that is not installed) has no name.
local function named(names, id)
  return id < #names and names[id] ~= ""
end

local function merge(stage, entry, where, warn)
  local floor = floors[stage]
  if floor == nil then
    floor = { stage = stage, enemy = {}, treasure = {}, chest = {}, gather = {}, mine = {} }
    floors[stage] = floor
  end
  for _, key in ipairs(RANGES) do
    if entry[key] ~= nil then floor[key] = range(entry[key], where .. "." .. key) end
  end
  if entry.vortex ~= nil then
    floor.vortex = { interval = entry.vortex.interval or 5, limit = entry.vortex.limit or 8 }
  end
  if entry.bgm ~= nil then
    floor.bgm = {}
    for i, id in ipairs(entry.bgm) do floor.bgm[i] = id end
  end
  if entry.description ~= nil then
    if #entry.description > 4 then error(where .. ".description takes four lines at most", 0) end
    floor.description = {}
    for i, line in ipairs(entry.description) do
      local fits, why = maid.text_fits(line)
      if not fits then error(string.format("%s.description[%d]: %s", where, i, why), 0) end
      floor.description[i] = line
    end
  end

  local units, items = game.table("unit_display_names"), game.table("item_names")
  for _, e in ipairs(entry.enemy or {}) do
    if e.unit == nil then error(where .. ".enemy: an entry names no unit", 0) end
    if named(units, e.unit) then
      floor.enemy[#floor.enemy + 1] = { unit = e.unit, move = e.move or 3, battle = e.battle or 1, weight = e.weight or 1 }
    else
      warn(string.format("%s.enemy: this game has no unit %d, so the floor goes without it", where, e.unit))
    end
  end
  for _, list in ipairs({ "treasure", "chest" }) do
    for _, e in ipairs(entry[list] or {}) do
      if e.item == nil then error(where .. "." .. list .. ": an entry names no item", 0) end
      if named(items, e.item) then
        floor[list][#floor[list] + 1] = { item = e.item, count = e.count or 1, weight = e.weight or 1 }
      else
        warn(string.format("%s.%s: this game has no item %d, so the floor goes without it", where, list, e.item))
      end
    end
  end
  for _, list in ipairs({ "gather", "mine" }) do
    for _, e in ipairs(entry[list] or {}) do
      if e.table == nil then error(where .. "." .. list .. ": an entry names no table", 0) end
      floor[list][#floor[list] + 1] = { table = e.table, rolls = e.rolls or 4, weight = e.weight or 1 }
    end
  end
end

-- Takes one data file. The document is read-only and is not a Lua table, so its values are copied out.
function M.add(contribution, warn)
  if taken[contribution] then return end
  taken[contribution] = true
  for key, entry in pairs(contribution.data.floor or {}) do
    merge(tonumber(key), entry, contribution.file .. ": floor." .. key, warn)
  end
end

-- The floor of a stage, or nil for a stage that is not one of the mod's, or one a file left without what a layout
-- needs: a size, a level range and an enemy.
function M.get(stage)
  local floor = floors[stage]
  if floor == nil then return nil end
  if floor.width == nil or floor.height == nil or floor.levels == nil or #floor.enemy == 0 then return nil end
  return floor
end

function M.stages()
  local list = {}
  for stage in pairs(floors) do list[#list + 1] = stage end
  table.sort(list)
  return list
end

return M
