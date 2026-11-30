-- Every event tenmei-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.tenmei-event-log return table.concat(seen, "; ")
-- At each tenmei.data.ready it also gives the party one 治癒の水・小 (item 101) through the base mod's helper, which
-- runs the game's own ADDITEM, and logs how many the party has then: a boot's gift is the first, and each load's adds
-- one to the count the save had. tenmei.class_look.loaded comes once for each battle slot filled and each class
-- picture a screen draws, so the list keeps one line for a run of the same line.
local game = require("tenmei-base")

local FIELDS = {
  ["tenmei.data.layered"] = {},
  ["tenmei.data.ready"] = {},
  ["tenmei.map.loaded"] = {"map", "variant", "stage"},
  ["tenmei.stage.won"] = {"stage", "turn"},
  ["tenmei.class_look.loaded"] = {"class", "unit"},
  ["tenmei.experience.award"] = {"unit", "class", "level", "experience", "amount"},
}

seen = {}

local function note(line)
  if line ~= seen[#seen] then
    seen[#seen + 1] = line
    maid.log.info(line)
  end
end

function on_event(event)
  local parts = { event.event }
  for _, name in ipairs(FIELDS[event.event] or {}) do
    parts[#parts + 1] = name .. "=" .. tostring(event[name])
  end
  if event.event == "tenmei.data.ready" then
    parts[#parts + 1] = "potions=" .. game.give_item(101, 1)
  end
  note(table.concat(parts, " "))
end
