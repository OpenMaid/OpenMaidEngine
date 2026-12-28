-- What a data file cannot say of 苔の薬水: that a shop sells it. SHINIT writes a shop's goods each time its page opens.
local game = require("tayuuta-base")
local MEDICINE, CHURCH = 40, 4

function on_shop(event)
  if event.shop ~= CHURCH then return end           -- 1 to 3 the workshop: weapons, armor, accessories
  for rank = 1, 3 do game.sell_item(MEDICINE, rank) end
end
