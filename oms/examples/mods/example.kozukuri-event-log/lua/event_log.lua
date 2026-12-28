-- Every event kozukuri-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.kozukuri-event-log return table.concat(seen, "; ")
-- Those in OFTEN come many times in a play. The list keeps the first of each, and counts holds how often each event came.
-- At kozukuri.game.started it also gives 50 points, makes 女神っこ (unit 50) join, brings 金城　椿 (unit 3) closer and trains the
-- hero's 気合, through the base mod's helpers, and logs what came of it.
local game = require("kozukuri-base")

local FIELDS = {
  ["kozukuri.data.layered"] = {},
  ["kozukuri.game.started"] = {"carried_over", "difficulty", "money"},
  ["kozukuri.game.cleared"] = {"stored"},
  ["kozukuri.section.entered"] = {"section"},
  ["kozukuri.section.searched"] = {"kind", "mode", "section", "label"},
  ["kozukuri.section.checked"] = {"section", "allowed"},
  ["kozukuri.place.chosen"] = {"place"},
  ["kozukuri.unit.state_set"] = {"unit", "bit", "value"},
  ["kozukuri.home.trained"] = {"unit", "money"},
  ["kozukuri.home.affection_raised"] = {"unit", "affection"},
  ["kozukuri.battle.fighters_chosen"] = {"battle"},
  ["kozukuri.battle.field_read"] = {"battle"},
  ["kozukuri.battle.began"] = {"battle"},
  ["kozukuri.fighter.made"] = {"place", "unit", "guts", "gain", "brake", "speed", "weight", "skill"},
  ["kozukuri.item.taken"] = {"place", "unit", "item"},
  ["kozukuri.skill.used"] = {"place", "unit", "skill"},
  ["kozukuri.fighter.fell"] = {"place", "unit"},
  ["kozukuri.battle.done"] = {"battle", "result", "points", "time"},
  ["kozukuri.points.counted"] = {"points"},
  ["kozukuri.battle.section_chosen"] = {"battle", "section"},
}
local OFTEN = {
  ["kozukuri.section.searched"] = true,
  ["kozukuri.section.checked"] = true,
  ["kozukuri.unit.state_set"] = true,
  ["kozukuri.fighter.made"] = true,
  ["kozukuri.item.taken"] = true,
  ["kozukuri.skill.used"] = true,
  ["kozukuri.fighter.fell"] = true,
}

seen, counts = {}, {}

function on_event(event)
  local name = event.event
  counts[name] = (counts[name] or 0) + 1
  if OFTEN[name] and counts[name] > 1 then return end
  local parts = { name }
  for _, field in ipairs(FIELDS[name] or {}) do
    parts[#parts + 1] = field .. "=" .. tostring(event[field])
  end
  if name == "kozukuri.game.started" then
    game.set_joined(50)
    parts[#parts + 1] = "points=" .. game.give_points(50)
    parts[#parts + 1] = "affection=" .. game.raise_affection(3, 46)
    parts[#parts + 1] = "gain=" .. game.train(1, "gain", 2)
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end
