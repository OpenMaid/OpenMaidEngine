-- Map 0's first set of enemies is one ヘルハウンド (enemy 140), anywhere. Here two stand in the row next to the party, in
-- columns 2 and 4. The game's own SETENPOS reads the three arrays next: it places the enemies and builds them.
local game = require("bg2-base")
local HELLHOUND = 140
local COLUMNS = {2, 4}

function on_enemies(event)
  if event.map ~= 0 or event.set ~= 1 then return end
  for i, column in ipairs(COLUMNS) do
    game.table("battle_formation_enemies")[i - 1] = HELLHOUND
    game.table("battle_formation_x")[i - 1] = column
    game.table("battle_formation_y")[i - 1] = 5
  end
  event.count = #COLUMNS
end
