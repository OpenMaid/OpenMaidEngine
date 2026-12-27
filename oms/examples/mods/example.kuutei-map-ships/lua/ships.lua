-- The first map's enemies have half their HP, and the player gets a card. The game has just worked the ships' values out
-- (SETENP), and a save made on the map keeps what is written here. A ship that comes in a later round gets its full HP as it
-- comes, so this leaves it as it is. A gift belongs here and not at kuutei.round.started,
-- which a load of a save made on the map raises again.
local game = require("kuutei-base")
local FIRST_MAP, PLAYER, ENEMIES = "05", 1, 2
local NINE = 512                        -- ９マス推進: the roulette gives 9

function on_built(event)
  if event.map ~= FIRST_MAP then return end
  local forces, hp = game.table("ship_forces"), game.table("ship_hp")
  for ship = 2, 9 do
    if forces[ship] == ENEMIES then hp[ship] = math.max(1, math.floor(hp[ship] / 2)) end
  end
  game.give_ship_card(PLAYER, NINE)
end
