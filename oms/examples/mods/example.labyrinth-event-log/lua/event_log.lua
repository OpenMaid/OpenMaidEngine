-- Every event labyrinth-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.labyrinth-event-log return table.concat(seen, "; ")
-- At each labyrinth.data.ready it also gives one 水色の木の実 (item 201) through the base mod's helper, which runs the
-- game's own ADDITEM, and logs the stock it returns. labyrinth.town.loaded comes on every pass of the town, so the list
-- keeps one line for a run of the same line.
local game = require("labyrinth-base")

local FIELDS = {
  ["labyrinth.data.layered"] = {},
  ["labyrinth.data.ready"] = {},
  ["labyrinth.stage.loaded"] = {"stage"},
  ["labyrinth.stage.ready"] = {"stage"},
  ["labyrinth.stage.round"] = {"stage", "turn"},
  ["labyrinth.stage.close"] = {"stage", "result", "turn"},
  ["labyrinth.town.loaded"] = {"area"},
  ["labyrinth.shop.loaded"] = {"shop"},
  ["labyrinth.experience.award"] = {"member", "slot", "unit", "character", "level", "experience", "amount", "mode"},
}

seen = {}

function on_event(event)
  local parts = { event.event }
  for _, name in ipairs(FIELDS[event.event] or {}) do
    parts[#parts + 1] = name .. "=" .. tostring(event[name])
  end
  if event.event == "labyrinth.data.ready" then
    parts[#parts + 1] = "item201=" .. tostring(game.give_item(201))
  end
  local line = table.concat(parts, " ")
  if line ~= seen[#seen] then
    seen[#seen + 1] = line
    maid.log.info(line)
  end
end
