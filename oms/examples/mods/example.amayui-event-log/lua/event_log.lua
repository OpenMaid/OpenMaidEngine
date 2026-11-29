-- Every event amayui-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.amayui-event-log return table.concat(seen, "; ")
-- At each amayui.data.ready it also gives one 治癒の水・大 (item 205) through the base mod's helper, which runs the
-- game's own ADDITEM, and logs the stock it returns. amayui.drill.loaded comes often: SETDRILL runs whenever the game
-- works out a battle unit's revisions for a training ground pupil, so the list keeps one line for a run of the same
-- line.
local game = require("amayui-base")

local FIELDS = {
  ["amayui.data.layered"] = {},
  ["amayui.data.ready"] = {},
  ["amayui.stage.loaded"] = {"stage"},
  ["amayui.stage.ready"] = {"stage"},
  ["amayui.stage.round"] = {"stage", "turn"},
  ["amayui.stage.close"] = {"stage", "result", "turn"},
  ["amayui.shop.loaded"] = {"shop"},
  ["amayui.drill.loaded"] = {"character"},
  ["amayui.experience.award"] = {"slot", "unit", "character", "level", "experience", "amount", "mode", "skill"},
}

seen = {}

function on_event(event)
  local parts = { event.event }
  for _, name in ipairs(FIELDS[event.event] or {}) do
    parts[#parts + 1] = name .. "=" .. tostring(event[name])
  end
  if event.event == "amayui.data.ready" then
    parts[#parts + 1] = "item205=" .. tostring(game.give_item(205))
  end
  local line = table.concat(parts, " ")
  if line ~= seen[#seen] then
    seen[#seen + 1] = line
    maid.log.info(line)
  end
end
