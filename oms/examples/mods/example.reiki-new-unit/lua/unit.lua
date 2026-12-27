-- What a data file cannot say of 重装ゴブリン隊: that the player can raise it, that the player starts with a legion of it, and that the
-- shop sells it.
local game = require("reiki-base")
local NEW_UNIT, TEMPLATE, GOODS_LINE = 124, 450, 199

-- The game has gone through its own units and left this one at 0.
function on_units()
  game.table("unit_player_may_have")[NEW_UNIT] = 1
end

function on_started()
  local player = game.g.player_country
  if game.raise_legion(player, TEMPLATE) == nil then
    maid.log.info("no legion of 重装ゴブリン隊: the country has ten, or cannot have it")
  end
end

-- The last of the twelve goods.
function on_shop(event)
  if event.list == 1 then game.table("gifts_drawn")[11] = GOODS_LINE end
end
