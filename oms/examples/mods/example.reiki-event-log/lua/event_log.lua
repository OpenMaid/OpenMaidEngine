-- Every event reiki-base raises, with its fields, in the order raised. The driver's console reads the list:
--   lua mod=example.reiki-event-log return table.concat(seen, "; ")
-- Five of them come often: reiki.frame.passed, reiki.country.acts, reiki.damage.calculated, reiki.units.decided, and
-- reiki.legion.organized, which a new play raises for every legion on the map. The list keeps the first of each, and counts
-- holds how often each event came.
-- At reiki.game.started it also gives the player three 進撃の戦笛 (item 1) and fifty ゴブリン部隊 (unit 11) through the base mod's
-- helpers, and logs how many the player has and how many came.
local game = require("reiki-base")

local FIELDS = {
  ["reiki.data.layered"] = {},
  ["reiki.start.written"] = {},
  ["reiki.game.started"] = {"start_kind", "extra", "difficulty"},
  ["reiki.week.began"] = {"week"},
  ["reiki.frame.passed"] = {"week", "frame"},
  ["reiki.country.acts"] = {"country"},
  ["reiki.legion.organized"] = {"legion", "country", "template"},
  ["reiki.plot.begins"] = {"plot", "country", "legion", "slot", "target_country", "place", "target_legion", "option"},
  ["reiki.plot.done"] = {"plot", "country"},
  ["reiki.battle.began"] = {"attacker", "defender", "place", "kind"},
  ["reiki.battle.skills_chosen"] = {"round"},
  ["reiki.damage.calculated"] = {"attacker", "attacker_slot", "target", "target_slot", "skill", "by_plot", "damage",
                                 "hit_chance"},
  ["reiki.battle.done"] = {"winner", "loser", "winner_side", "place"},
  ["reiki.base.taken"] = {"place", "country", "loser"},
  ["reiki.country.fallen"] = {"country", "by"},
  ["reiki.units.decided"] = {},
  ["reiki.week.affairs_decided"] = {"week"},
  ["reiki.week.settled"] = {"week"},
  ["reiki.shop.stocked"] = {"list"},
}
local OFTEN = {
  ["reiki.frame.passed"] = true, ["reiki.country.acts"] = true, ["reiki.damage.calculated"] = true,
  ["reiki.units.decided"] = true, ["reiki.legion.organized"] = true,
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
  if name == "reiki.game.started" then
    parts[#parts + 1] = "items=" .. tostring(game.give_item(1, 3))
    parts[#parts + 1] = "units=" .. tostring(game.give_unit(11, 50))
  end
  local line = table.concat(parts, " ")
  seen[#seen + 1] = line
  maid.log.info(line)
end
