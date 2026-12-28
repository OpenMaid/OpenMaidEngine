-- What a data file cannot say of 月影の牙: when フローラ meets it, and what its item does. The scene still names 猛悪なる牙
-- (combatant 3), and the sections after the battle stay that scene's.
local game = require("mahosuku-base")
local FANG, NEW_ENEMY, DROP = 3, 22, 25

function on_battle(event)
  if event.enemy == FANG then event.enemy = NEW_ENEMY end
end

-- The game knows what items 1 to 8 do in a battle. A mod's item shows its animation and does what its handler does.
function on_item(event)
  if event.item ~= DROP then return end
  for colour = 0, 2 do game.restore_stars(event.side, colour, 2) end
end
