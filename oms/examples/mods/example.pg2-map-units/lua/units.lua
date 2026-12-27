-- Every enemy of map 0 has half its HP. The game has just worked its values out from its record (SETENPSUB), and a save made
-- on the map keeps what is written here.
local game = require("pg2-base")
local FIRST_MAP = 0

function on_unit(event)
  if game.g.map_id ~= FIRST_MAP then return end
  local hp = game.table("unit_hp")
  hp[event.unit] = math.max(1, math.floor(hp[event.unit] / 2))
end
