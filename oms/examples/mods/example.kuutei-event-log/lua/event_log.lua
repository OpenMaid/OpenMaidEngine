-- Every event kuutei-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.kuutei-event-log return table.concat(seen, "; ")
-- At kuutei.game.started it also puts one 鉄球砲 (card 301) into the captain's storage through the base mod's helper, and
-- logs how many found room.
local game = require("kuutei-base")

local FIELDS = {
  ["kuutei.data.layered"] = {},
  ["kuutei.start.written"] = {},
  ["kuutei.game.started"] = {"captain", "difficulty", "arena"},
  ["kuutei.map.loaded"] = {"map"},
  ["kuutei.ships.built"] = {"map"},
  ["kuutei.round.started"] = {"map", "round"},
  ["kuutei.turn.started"] = {"round", "ship"},
  ["kuutei.card.used"] = {"card", "ship", "target"},
  ["kuutei.battle.prepared"] = {"attacker", "defender"},
  ["kuutei.battle.done"] = {"attacker", "defender"},
  ["kuutei.map.won"] = {"map", "rank"},
  ["kuutei.world_map.entered"] = {},
  ["kuutei.shop.opened"] = {},
}

seen = {}

function on_event(event)
  local parts = { event.event }
  for _, name in ipairs(FIELDS[event.event] or {}) do
    parts[#parts + 1] = name .. "=" .. tostring(event[name])
  end
  if event.event == "kuutei.game.started" then
    parts[#parts + 1] = "stored=" .. tostring(game.store_card(301))
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end
