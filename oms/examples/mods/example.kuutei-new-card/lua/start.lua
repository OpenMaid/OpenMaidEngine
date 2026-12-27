-- One 試作鉄球砲 among the cards the first captain, ガウェン, starts with. The game's script CHINIT has just written them into the
-- captain's hold, whose slots 0 to 20 it fills. Choosing the captain then marks each of them as had, so the shops sell it.
local game = require("kuutei-base")
local GAWAIN, NEW_CARD = 0, 429

function on_start()
  local hold = game.table("captain_battle_cards")[GAWAIN]
  local slot = 0
  while hold[slot] ~= 0 do slot = slot + 1 end
  hold[slot] = NEW_CARD
end
