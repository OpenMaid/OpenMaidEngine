-- Every event fuukan-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.fuukan-event-log return table.concat(seen, "; ")
-- At each fuukan.data.ready, once ジェダル (character 1) has joined (a level above 0: a new game's INITGAME joins him
-- after the boot, so a fresh boot's does not, and a load's does), it also gives him 100 experience through the base
-- mod's helper, which runs the game's own ADDEXP and so raises fuukan.experience.award first, and logs the level and
-- experience it returns. fuukan.floor.loaded comes twice for each entry to a place, so the list keeps one line for a
-- run of the same line.
local game = require("fuukan-base")

local FIELDS = {
  ["fuukan.data.layered"] = {},
  ["fuukan.data.ready"] = {},
  ["fuukan.floor.loaded"] = {"place"},
  ["fuukan.encounter.loaded"] = {"group"},
  ["fuukan.party.loaded"] = {"formation"},
  ["fuukan.shop.loaded"] = {"shop"},
  ["fuukan.experience.award"] = {"character", "level", "experience", "amount"},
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
  if event.event == "fuukan.data.ready" and game.table("character_levels")[1] > 0 then
    local level, experience = game.give_experience(1, 100)
    parts[#parts + 1] = "jedal=" .. level .. "/" .. experience
  end
  note(table.concat(parts, " "))
end
