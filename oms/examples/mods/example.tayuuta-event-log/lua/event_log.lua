-- Every event tayuuta-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.tayuuta-event-log return table.concat(seen, "; ")
-- Those in OFTEN come many times in a play. The list keeps the first of each, and counts holds how often each event came.
-- At tayuuta.game.started it also puts three 治癒の水 (item 1) and one パティア実の香水 (item 47) into the store through the base mod's
-- helpers, and logs how many went in. The bag would not do: a play starts before anybody has joined, and what the party can
-- carry comes from its members.
local game = require("tayuuta-base")

local FIELDS = {
  ["tayuuta.data.layered"] = {},
  ["tayuuta.start.written"] = {},
  ["tayuuta.game.started"] = {"difficulty", "section"},
  ["tayuuta.scene.chosen"] = {"moment", "place", "section", "mode", "leaves"},
  ["tayuuta.encounters.filled"] = {"floor", "table"},
  ["tayuuta.loot.filled"] = {"list"},
  ["tayuuta.floor.entered"] = {"floor", "screen_x", "screen_y"},
  ["tayuuta.enemy.made"] = {"combatant", "unit", "level"},
  ["tayuuta.screen.entered"] = {"floor", "screen_x", "screen_y", "since"},
  ["tayuuta.battle.began"] = {"floor", "member", "enemies"},
  ["tayuuta.battle.round_done"] = {"member", "countdown"},
  ["tayuuta.enemy.decided"] = {"combatant", "routine", "action", "value", "skill_slot"},
  ["tayuuta.damage.calculated"] = {"attacker", "target", "skill_slot", "damage", "result"},
  ["tayuuta.enemy.defeated"] = {"combatant", "unit", "level"},
  ["tayuuta.battle.done"] = {"result", "floor"},
  ["tayuuta.animation.filled"] = {"animation"},
  ["tayuuta.item.added"] = {"item", "rank", "count", "place"},
  ["tayuuta.time.passed"] = {"minute", "in_dungeon"},
  ["tayuuta.day.passed"] = {"money"},
  ["tayuuta.shop.stocked"] = {"shop", "count"},
}
local OFTEN = {
  ["tayuuta.scene.chosen"] = true, ["tayuuta.enemy.made"] = true, ["tayuuta.screen.entered"] = true,
  ["tayuuta.battle.round_done"] = true, ["tayuuta.enemy.decided"] = true, ["tayuuta.damage.calculated"] = true,
  ["tayuuta.animation.filled"] = true, ["tayuuta.item.added"] = true, ["tayuuta.time.passed"] = true,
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
  if name == "tayuuta.game.started" then
    parts[#parts + 1] = "stored=" .. game.store_item(1, 1, 3) + game.store_item(47)
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end
