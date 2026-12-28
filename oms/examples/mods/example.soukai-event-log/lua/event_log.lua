-- Every event soukai-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.soukai-event-log return table.concat(seen, "; ")
-- A search for a patrol's places and a question for a battle's times come many times. The list leaves them out, and counts holds how
-- often each event came. At soukai.game.started it also brings スティア closer, through the base mod's helper.
local game = require("soukai-base")

local FIELDS = {
  ["soukai.data.layered"] = {},
  ["soukai.game.started"] = {"scene"},
  ["soukai.story.searched"] = {"kind", "place", "scene"},
  ["soukai.scene.entered"] = {"scene", "battle_running"},
  ["soukai.patrol.begun"] = {"kind", "rounds"},
  ["soukai.patrol.ended"] = {"kind", "rounds_done"},
  ["soukai.choice.answered"] = {"result"},
  ["soukai.battle.step_begun"] = {"battle", "turn", "success", "alert", "depth", "range", "damage", "command"},
  ["soukai.battle.branch_chosen"] = {"battle", "step", "mode", "scene", "windows"},
  ["soukai.battle.effects_applied"] = {"battle", "scene", "turn", "success", "alert", "depth", "range", "damage"},
  ["soukai.battle.command_given"] = {"battle", "command", "elapsed"},
}

seen, counts = {}, {}

function on_event(event)
  local name = event.event
  counts[name] = (counts[name] or 0) + 1
  if name == "soukai.story.searched" and event.kind ~= 1 then return end
  if name == "soukai.battle.branch_chosen" and event.windows == 1 then return end
  local parts = { name }
  for _, field in ipairs(FIELDS[name] or {}) do
    parts[#parts + 1] = field .. "=" .. tostring(event[field])
  end
  if name == "soukai.game.started" then
    parts[#parts + 1] = "affection=" .. game.raise_affection("stia", 2)
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end
