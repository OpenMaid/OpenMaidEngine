-- tayuuta-base's helpers (Lua scripting spec §9.3): changes made the way the game makes them. A helper's writes are this
-- base mod's, so a mod that uses one lists none of them under [lua] writes; the trace names the mod whose handler called the
-- helper. A helper that calls a script of the game (spec §10) runs in a handler the interpreter invoked (a hook, a watch or
-- an event), not in init.lua, ome.session.start or the console.

local g = maid.names.g
local icons = maid.names.table("item_icons")
local uses = maid.names.table("item_uses")
local weights = maid.names.table("item_weights")
local met = maid.names.table("items_met")
local goods = maid.names.table("shop_goods")

-- What a thing is, for each place of the bag (1 to 100) and of the store (0 to 499).
local BAG = { first = 1, last = 100, items = maid.names.table("bag_items"), ranks = maid.names.table("bag_ranks"),
              uses = maid.names.table("bag_uses"), experience = maid.names.table("bag_experience") }
local STORE = { first = 0, last = 499, items = maid.names.table("store_items"), ranks = maid.names.table("store_ranks"),
                uses = maid.names.table("store_uses"), experience = maid.names.table("store_experience") }
-- The places of the bag that hold what a member wears.
local WORN = { maid.names.table("member_weapon_slots"), maid.names.table("member_armor_slots"),
               maid.names.table("member_accessory_slots") }

local ITEMS, RANKS, MEMBERS, VALUES, SKILLS, GOODS = 999, 5, 5, 19, 28, 1000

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

local function set_place(where, place, item, rank)
    where.items[place], where.ranks[place], where.experience[place] = item, rank, 0
    where.uses[place] = uses[item][rank]
end

local function worn(place)
    for _, slots in ipairs(WORN) do
        for member = 1, MEMBERS do
            if slots[member] == place then return true end
        end
    end
    return false
end

local function take(where, item, rank, count)
    local taken = 0
    for place = where.first, where.last do
        if taken == count then break end
        if where.items[place] == item and where.ranks[place] == rank and not (where == BAG and worn(place)) then
            where.items[place], where.ranks[place], where.uses[place], where.experience[place] = 0, 0, 0, 0
            taken = taken + 1
        end
    end
    return taken
end

---Put `count` of an item into the bag, or take them out of it with a negative count, as ADDITEM does. The bag has 100 places,
---and the party carries only so much weight (party_carry_limit). ADDITEM asks the player what to leave behind when there is
---no room; this puts in what fits, and you can give the rest to store_item. It takes away nothing that a member wears. The
---event tayuuta.item.added is ADDITEM's and does not come.
---@param item integer an item id, 1 to 999
---@param rank? integer 1 to 5; 1 when nil
---@param count? integer the change, -100 to 100; 1 when nil
---@return integer moved how many went in or out, 0 when the item has no such rank or nobody has joined yet
function base.give_item(item, rank, count)
    whole(item, "#1 to 'give_item'", 1, ITEMS)
    rank = whole(rank == nil and 1 or rank, "#2 to 'give_item'", 1, RANKS)
    count = whole(count == nil and 1 or count, "#3 to 'give_item'", -100, 100)
    local moved = 0
    if count < 0 then
        moved = take(BAG, item, rank, -count)
    elseif icons[item][rank] ~= 0 then
        maid.vm.call("CALCPTPARA")          -- the bag's weight as it is now
        local weight = g.bag_weight
        for place = BAG.first, BAG.last do
            if moved == count or weight + weights[item][rank] > g.party_carry_limit then break end
            if BAG.items[place] == 0 then
                set_place(BAG, place, item, rank)
                weight = weight + weights[item][rank]
                moved = moved + 1
            end
        end
        if moved > 0 then met[item][rank] = 1 end
    end
    maid.vm.call("CALCPTPARA")
    return moved
end

---The same for the store at home (倉庫), as ADDITEM2 does: 500 places and no weight. It is there from the start of a play on.
---@param item integer an item id, 1 to 999
---@param rank? integer 1 to 5; 1 when nil
---@param count? integer the change, -500 to 500; 1 when nil
---@return integer moved how many went in or out
function base.store_item(item, rank, count)
    whole(item, "#1 to 'store_item'", 1, ITEMS)
    rank = whole(rank == nil and 1 or rank, "#2 to 'store_item'", 1, RANKS)
    count = whole(count == nil and 1 or count, "#3 to 'store_item'", -500, 500)
    if count < 0 then return take(STORE, item, rank, -count) end
    local moved = 0
    if icons[item][rank] == 0 then return moved end
    for place = STORE.first, STORE.last do
        if moved == count then break end
        if STORE.items[place] == 0 then
            set_place(STORE, place, item, rank)
            moved = moved + 1
        end
    end
    if moved > 0 then met[item][rank] = 1 end
    return moved
end

---Put an item on sale, in a handler of tayuuta.shop.stocked: the shop sells it at item[...].price. One the shop has already
---is not added again. The page puts its goods in the order of item[...].order.
---@param item integer an item id, 1 to 999
---@param rank? integer 1 to 5; 1 when nil
---@return boolean added false when the shop has it already, or has no room for more
function base.sell_item(item, rank)
    whole(item, "#1 to 'sell_item'", 1, ITEMS)
    rank = whole(rank == nil and 1 or rank, "#2 to 'sell_item'", 1, RANKS)
    local line, count = item * 10 + rank, g.shop_goods_count
    for place = 0, count - 1 do
        if goods[place] == line then return false end
    end
    if count >= GOODS then return false end
    goods[count] = line
    g.shop_goods_count = count + 1
    return true
end

---Raise one of a member's values for good, as the story does (ADDPARA): up to 9999 for the HP and 999 for the others. The
---party's HP go up with a member's.
---@param member integer 1 フィーノ to 5 フォーチェラ
---@param value integer 1 the HP, 2 the MP, 3 the SP, and from 4 to 19 命中, 回避, 攻撃 and 防御 in turn for each of the four
---kinds of attack: 4 to 7 of 物理, 8 to 11 of 魔法, 12 to 15 of 肉体, 16 to 19 of 精神
---@param by integer how much, -9999 to 9999
function base.raise_value(member, value, by)
    whole(member, "#1 to 'raise_value'", 1, MEMBERS)
    whole(value, "#2 to 'raise_value'", 1, VALUES)
    whole(by, "#3 to 'raise_value'", -9999, 9999)
    call_with({ argument_1 = member, argument_2 = value, argument_3 = by }, "ADDPARA")
end

---Teach the member it belongs to one of the members' skills, as a level or the story does (OPENSKILL), at rank 1, or at 5 for
---one that has no ranks. Each skill has its place among the member's five, and takes the place of the one there.
---@param skill integer 1 to 28
function base.learn_skill(skill)
    whole(skill, "#1 to 'learn_skill'", 1, SKILLS)
    call_with({ argument_1 = skill }, "OPENSKILL")
end

return base
