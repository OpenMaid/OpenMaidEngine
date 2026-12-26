-- Every event maidinbunny-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.maidinbunny-event-log return table.concat(seen, "; ")
-- maidinbunny.field.frame comes about 30 times a second, so it is counted and not listed. At maidinbunny.game.started the
-- mod also gives Elena three bombs (item 10) through the base mod's helper, and logs how many she has.
local game = require("maidinbunny-base")

local FIELDS = {
  ["maidinbunny.game.started"] = {"room"},
  ["maidinbunny.game.loaded"] = {"room"},
  ["maidinbunny.room.ready"] = {"room", "index", "objects"},
  ["maidinbunny.entrance.taken"] = {"room", "x", "y"},
  ["maidinbunny.object.beaten"] = {"object", "room"},
}

seen = {}
frames = 0

function on_event(event)
  local parts = { event.event }
  for _, name in ipairs(FIELDS[event.event]) do
    parts[#parts + 1] = name .. "=" .. tostring(event[name])
  end
  if event.event == "maidinbunny.game.started" then
    parts[#parts + 1] = "bombs=" .. tostring(game.give_item(10, 3))
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end

function on_frame()
  frames = frames + 1
end
