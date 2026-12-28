-- Every event mahosuku-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.mahosuku-event-log return table.concat(seen, "; ")
-- Those in OFTEN come many times in a play. The list keeps the first of each, and counts holds how often each event came.
-- At mahosuku.game.started it also puts an 輪命の聖杯 (item 6) and a 結界のローブ (item 20) into the bag, raises フローラ's level in
-- blue by one and brings クロイツ and マリア closer, through the base mod's helpers, and logs what came of it.
local game = require("mahosuku-base")

local FIELDS = {
  ["mahosuku.data.layered"] = {},
  ["mahosuku.start.written"] = {},
  ["mahosuku.game.started"] = {"carried_over"},
  ["mahosuku.game.cleared"] = {"stored"},
  ["mahosuku.section.chosen"] = {"section"},
  ["mahosuku.item.added"] = {"item", "count", "held"},
  ["mahosuku.stars.counted"] = {},
  ["mahosuku.battle.chosen"] = {"enemy"},
  ["mahosuku.battle.began"] = {"enemy"},
  ["mahosuku.enemy.decided"] = {"enemy", "routine", "special", "item", "attack"},
  ["mahosuku.attack.reckoned"] = {"attacker", "damage"},
  ["mahosuku.battle.item_used"] = {"side", "item", "damage"},
  ["mahosuku.battle.done"] = {"enemy", "result", "next"},
  ["mahosuku.animation.filled"] = {"animation"},
  ["mahosuku.training.began"] = {"days"},
  ["mahosuku.training.level_gained"] = {"colour", "level"},
  ["mahosuku.training.done"] = {"section"},
}
local OFTEN = {
  ["mahosuku.section.chosen"] = true, ["mahosuku.item.added"] = true,
  ["mahosuku.stars.counted"] = true, ["mahosuku.enemy.decided"] = true,
  ["mahosuku.attack.reckoned"] = true, ["mahosuku.battle.item_used"] = true,
  ["mahosuku.animation.filled"] = true, ["mahosuku.training.level_gained"] = true,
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
  if name == "mahosuku.game.started" then
    parts[#parts + 1] = "given=" .. game.give_item(6) + game.give_item(20)
    parts[#parts + 1] = "blue=" .. game.raise_level(2)
    parts[#parts + 1] = "maria=" .. game.raise_affection(4)
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end
