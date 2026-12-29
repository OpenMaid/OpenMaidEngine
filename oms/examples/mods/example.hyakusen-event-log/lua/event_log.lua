-- Every event hyakusen-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.hyakusen-event-log return table.concat(seen, "; ")
-- At hyakusen.play.started it also gives three 治癒の水・小 (item 104) through the base mod's helper, which runs the
-- game's own ADDITEM, and logs the stock it returns. The game asks for a unit's growth many times over, so the list keeps
-- the first line of each unit, and one line for a run of the same line.
local game = require("hyakusen-base")

local FIELDS = {
  ["hyakusen.data.layered"] = {},
  ["hyakusen.data.ready"] = {},
  ["hyakusen.play.started"] = {"difficulty", "carried_over", "money"},
  ["hyakusen.map.loaded"] = {"map", "drawing"},
  ["hyakusen.floor.loaded"] = {"floor", "objects"},
  ["hyakusen.encounter.loaded"] = {"group"},
  ["hyakusen.party.loaded"] = {"formation"},
  ["hyakusen.town.loaded"] = {"town"},
  ["hyakusen.shop.loaded"] = {"shop"},
  ["hyakusen.growth.loaded"] = {"unit"},
  ["hyakusen.battle.ready"] = {"battle", "formation", "background", "bgm", "enemy_level"},
  ["hyakusen.battle.over"] = {"battle", "result"},
}

seen = {}
local grown = {}

function on_event(event)
  local parts = { event.event }
  for _, name in ipairs(FIELDS[event.event] or {}) do
    parts[#parts + 1] = name .. "=" .. tostring(event[name])
  end
  if event.event == "hyakusen.play.started" then
    parts[#parts + 1] = "item104=" .. tostring(game.give_item(104, 3))
  end
  local line = table.concat(parts, " ")
  local again = event.event == "hyakusen.growth.loaded" and grown[event.unit]
  if event.event == "hyakusen.growth.loaded" then
    grown[event.unit] = true
  end
  if not again and line ~= seen[#seen] then
    seen[#seen + 1] = line
    maid.log.info(line)
  end
end
