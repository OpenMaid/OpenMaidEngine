-- Every event soukaiv-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.soukaiv-event-log return table.concat(seen, "; ")
-- At soukaiv.game.started it also puts a little more weight on the mission, through the base mod's helper.
local game = require("soukaiv-base")

local FIELDS = {
  ["soukaiv.game.started"] = { "scene" },
  ["soukaiv.story.searched"] = { "scene", "script" },
  ["soukaiv.scene.entered"] = { "scene" },
  ["soukaiv.choice.answered"] = { "result" },
}

seen = {}

function on_event(event)
  local name = event.event
  local parts = { name }
  for _, field in ipairs(FIELDS[name] or {}) do
    parts[#parts + 1] = field .. "=" .. tostring(event[field])
  end
  if name == "soukaiv.game.started" then
    parts[#parts + 1] = "weight=" .. game.lean_to_mission(1)
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end
