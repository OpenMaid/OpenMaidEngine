-- kuutei-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them. A helper's writes are this base
-- mod's, so a mod that uses one lists none of them under [lua] writes; the trace names the mod whose handler called the
-- helper. A helper that calls a script of the game (spec §10) runs in a handler the interpreter invoked (a hook, a watch or
-- an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local types = maid.names.table("card_types")
local numbers = maid.names.table("card_numbers")
local storage = maid.names.table("captain_storage")
local owned = maid.names.table("captain_cards_owned")
local crews = maid.names.table("ship_crew")
local battle_cards = maid.names.table("ship_battle_cards")
local event_cards = maid.names.table("ship_event_cards")
local battle_slots = maid.names.table("ship_battle_slots")
local event_slots = maid.names.table("ship_event_slots")
local given = maid.names.table("cards_given")

local STORAGE_LIMIT = 99        -- of a card; STORAGE takes none past it
local PLAYER = 1                -- the player's ship on a map
local POSTS = 5                 -- a ship's crew on a map
local CREW, BATTLE, EVENT, MONSTER, ENEMY_ATTACK = 1, 2, 3, 5, 7    -- card_types

local base = {}

local function whole(value, what, low, high)
    if type(value) ~= "number" or value ~= math.floor(value) or value < low or value > high then
        error(string.format("bad argument %s (an integer from %d to %d expected, got %s)", what, low, high,
                            tostring(value)), 3)
    end
    return value
end

-- Runs a script of the game with argument cells set, and puts the cells back.
local function call_with(cells, script)
    local before = {}
    for cell, value in pairs(cells) do
        before[cell] = g[cell]
        g[cell] = value
    end
    local ok, err = pcall(maid.vm.call, script)
    for cell, value in pairs(before) do g[cell] = value end
    if not ok then error(err, 0) end
end

---Put `count` of a card into the captain's storage (カード保管所), which holds 99 of each. The player takes it out at the base,
---or on a map with card 582. A crew card, a battle card or an event card with a number in the card book: the storage lists
---no other. The shops sell the card from then on, as they do each card the captain has had.
---@param card integer a card id, 1 to 999
---@param count? integer how many, 1 to 99; 1 when nil
---@return integer stored how many found room
function base.store_card(card, count)
    whole(card, "#1 to 'store_card'", 1, 999)
    count = whole(count == nil and 1 or count, "#2 to 'store_card'", 1, STORAGE_LIMIT)
    if types[card] < CREW or types[card] > EVENT or numbers[card] <= 0 then
        error(string.format("bad argument #1 to 'store_card' (the storage does not list card %d)", card), 2)
    end
    local captain = g.chosen_captain
    local before = storage[captain][card]
    local after = math.min(before + count, STORAGE_LIMIT)
    if after <= before then return 0 end
    storage[captain][card] = after
    owned[captain][card] = 1
    return after - before
end

---Put a card on board a ship of the map in play, as the map's events do (GETCARDSUB): a battle card or an event card into a
---free slot, and for the others' ships a crew card to a free post too. The player's crew belongs to the captain and not to
---the map, so give a crew card with store_card.
---@param ship integer the ship, 1 the player's, 2 to 9 the others
---@param card integer a card id, 1 to 999
---@return boolean given false when the ship has no room for it
function base.give_ship_card(ship, card)
    whole(ship, "#1 to 'give_ship_card'", 1, 9)
    whole(card, "#2 to 'give_ship_card'", 1, 999)
    local kind = types[card]
    local slots, room
    if kind == BATTLE or kind == ENEMY_ATTACK then
        slots, room = battle_cards[ship], battle_slots[ship]
    elseif kind == EVENT then
        slots, room = event_cards[ship], event_slots[ship]
    elseif (kind == CREW or kind == MONSTER) and ship ~= PLAYER then
        slots, room = crews[ship], POSTS
    else
        error(string.format("bad argument #2 to 'give_ship_card' (ship %d takes no card %d)", ship, card), 2)
    end
    -- GETCARDSUB writes over a card where no slot is free, so look first.
    local free = false
    for slot = 0, room - 1 do
        if slots[slot] == 0 then
            free = true
            break
        end
    end
    if not free then return false end
    local first = given[0]
    given[0] = card
    local ok, err = pcall(call_with, { card_user = ship, cards_given_count = 1 }, "GETCARDSUB")
    given[0] = first
    if not ok then error(err, 0) end
    if ship == PLAYER then owned[g.chosen_captain][card] = 1 end
    return true
end

return base
