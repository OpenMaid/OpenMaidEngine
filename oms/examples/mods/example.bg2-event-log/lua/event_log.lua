-- Every event bg2-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.bg2-event-log return table.concat(seen, "; ")
-- At bg2.game.started it also gives the party one 治癒の水・小 (item 100) through the base mod's helper, which runs the
-- game's own ADDITEM, and logs how many found room.
local game = require("bg2-base")

local FIELDS = {
  ["bg2.data.layered"] = {},
  ["bg2.start.written"] = {},
  ["bg2.game.started"] = {},
  ["bg2.map.loaded"] = {"map"},
  ["bg2.encounter.loaded"] = {"map"},
  ["bg2.encounter.drawn"] = {"map", "set", "roll"},
  ["bg2.battle.enemies_chosen"] = {"map", "set", "count"},
  ["bg2.battle.loaded"] = {"map", "set", "enemies"},
  ["bg2.battle.award"] = {"ex", "money"},
  ["bg2.shop.loaded"] = {"kind", "place"},
  ["bg2.fusion.loaded"] = {"crystal"},
}

seen = {}

function on_event(event)
  local parts = { event.event }
  for _, name in ipairs(FIELDS[event.event] or {}) do
    parts[#parts + 1] = name .. "=" .. tostring(event[name])
  end
  if event.event == "bg2.game.started" then
    parts[#parts + 1] = "given=" .. tostring(game.give_item(100))
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end
