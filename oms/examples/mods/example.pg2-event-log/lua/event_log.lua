-- Every event pg2-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.pg2-event-log return table.concat(seen, "; ")
-- pg2.attack.prepared comes for every target the enemies weigh, so the list has it only when it differs from the one before.
-- At pg2.game.started it also gives the player one 治癒の水・小 (item 100) through the base mod's helper, which runs the
-- game's own ADDITEM, and logs how many found room.
local game = require("pg2-base")

local FIELDS = {
  ["pg2.data.layered"] = {},
  ["pg2.characters.written"] = {},
  ["pg2.start.written"] = {},
  ["pg2.game.started"] = {},
  ["pg2.map.loaded"] = {"map"},
  ["pg2.unit.built"] = {"unit", "enemy"},
  ["pg2.round.started"] = {"map", "round"},
  ["pg2.map.won"] = {"map", "round"},
  ["pg2.attack.prepared"] = {"attacker", "defender", "hit", "answer_hit", "critical", "answer_critical"},
  ["pg2.attack.done"] = {"attacker", "defender", "dealt"},
  ["pg2.week.passed"] = {"week", "money"},
  ["pg2.shop.loaded"] = {"shop"},
  ["pg2.fusion.loaded"] = {"material"},
}

seen = {}

function on_event(event)
  local parts = { event.event }
  for _, name in ipairs(FIELDS[event.event] or {}) do
    parts[#parts + 1] = name .. "=" .. tostring(event[name])
  end
  if event.event == "pg2.game.started" then
    parts[#parts + 1] = "given=" .. tostring(game.give_item(100))
  end
  local line = table.concat(parts, " ")
  if line == seen[#seen] and event.event == "pg2.attack.prepared" then return end
  seen[#seen + 1] = line
  maid.log.info(line)
end
