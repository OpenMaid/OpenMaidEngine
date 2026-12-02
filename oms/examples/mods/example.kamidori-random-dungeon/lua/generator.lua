-- Draws one layout of a floor: its rooms and doors, then what stands in them. It reads nothing of the game and writes
-- nothing: it takes a floor's definition (lua/floors.lua) and returns a plan of plain numbers, strings and tables, which
-- maid.state can hold and lua/dungeon.lua writes into the game's tables.
--
-- The layout: the floor's rectangle is cut in two again and again until every piece is a room of 2 to 4 tiles a side.
-- A door opens between rooms along a random spanning tree, so every room can be reached, and a few more doors make
-- loops. Some dead ends are then filled back in with rock. The party starts in a large room, and the goal is the room
-- the most doors away.

local M = {}

local MIN_SIDE, MAX_SIDE = 2, 4
local SPLIT_SMALL = 20    -- percent: a piece that is small enough is cut once more
local EXTRA_DOOR = 20     -- percent: a wall the spanning tree left closed gets a door too
local FILL_DEAD_END = 35  -- percent: a room with one door is filled in
local CHEST = 34          -- percent: a layout has a 宝箱

-- A floor's map is the game's own (docs/kamidori-data-tables.md, Maps): tile (x, y) is cell [2y][2x], and the cells
-- between two tiles are the edge they share. An edge holds 0 for a wall, 1 for a door, and a terrain to leave the two
-- tiles open to each other, which makes them one room.
local WALL, DOOR = 0, 1
local START_TERRAIN = 2   -- 平地 the party sees from the start
local TERRAINS = {        -- the rooms to explore: 平地, 平地 with the other ground texture, 浅瀬
  { id = 13, slot = 1, weight = 7 },
  { id = 15, slot = 4, weight = 2 },
  { id = 34, slot = 3, weight = 1 },
}

-- Object types (OBINIT).
local BASE, GATE, VORTEX, CHEST_BOX, TREASURE, FEATHER, GATHER, MINE = 1, 2, 5, 7, 8, 15, 32, 33

local OBJECT_SLOTS, ENEMY_SLOTS, ALLY_SLOTS = 49, 29, 9
local GOAL_SLOT = 2   -- the object slot of the 拠点 to take

local function roll(range)
  if range == nil then return 0 end
  if range[2] <= range[1] then return range[1] end
  return math.random(range[1], range[2])
end

local function chance(percent)
  return math.random(100) <= percent
end

local function shuffle(list)
  for i = #list, 2, -1 do
    local j = math.random(i)
    list[i], list[j] = list[j], list[i]
  end
  return list
end

-- One entry of a list, by the entries' weights.
local function draw(list)
  local total = 0
  for _, entry in ipairs(list) do total = total + (entry.weight or 1) end
  local n = math.random(total)
  for _, entry in ipairs(list) do
    n = n - (entry.weight or 1)
    if n <= 0 then return entry end
  end
end

local function split(rooms, x, y, w, h)
  local wide, tall = w > MAX_SIDE, h > MAX_SIDE
  if not wide and not tall then
    local splits = w >= 2 * MIN_SIDE or h >= 2 * MIN_SIDE
    if not (splits and chance(SPLIT_SMALL)) then
      rooms[#rooms + 1] = { x = x, y = y, w = w, h = h, links = {} }
      return
    end
  end
  local across   -- true cuts the width
  if wide ~= tall then across = wide
  elseif w ~= h then across = w > h
  else across = chance(50) end
  if across and w < 2 * MIN_SIDE then across = false end
  if not across and h < 2 * MIN_SIDE then across = true end
  if across then
    local cut = math.random(MIN_SIDE, w - MIN_SIDE)
    split(rooms, x, y, cut, h)
    split(rooms, x + cut, y, w - cut, h)
  else
    local cut = math.random(MIN_SIDE, h - MIN_SIDE)
    split(rooms, x, y, w, cut)
    split(rooms, x, y + cut, w, h - cut)
  end
end

-- The walls two rooms share, each with the places a door can go: the tile (x, y) and its neighbour to the right
-- (side 1) or below (side 2).
local function shared_walls(owner, width, height)
  local walls, by_pair = {}, {}
  local function add(a, b, x, y, side)
    if a > b then a, b = b, a end
    local key = a * 1000 + b
    local wall = by_pair[key]
    if wall == nil then
      wall = { a = a, b = b, spots = {} }
      by_pair[key] = wall
      walls[#walls + 1] = wall
    end
    wall.spots[#wall.spots + 1] = { x = x, y = y, side = side }
  end
  for y = 1, height do
    for x = 1, width do
      local a = owner[y][x]
      if x < width and owner[y][x + 1] ~= a then add(a, owner[y][x + 1], x, y, 1) end
      if y < height and owner[y + 1][x] ~= a then add(a, owner[y + 1][x], x, y, 2) end
    end
  end
  return walls
end

-- How many doors away each room is from one room.
local function distances(rooms, from)
  local far = { [from] = 0 }
  local queue, head = { from }, 1
  while head <= #queue do
    local id = queue[head]
    head = head + 1
    for _, next_id in ipairs(rooms[id].links) do
      if far[next_id] == nil then
        far[next_id] = far[id] + 1
        queue[#queue + 1] = next_id
      end
    end
  end
  return far
end

local function unlink(room, id)
  for i, other in ipairs(room.links) do
    if other == id then
      table.remove(room.links, i)
      return
    end
  end
end

function M.generate(floor)
  local width, height = roll(floor.width), roll(floor.height)

  -- Rooms.
  local rooms = {}
  split(rooms, 1, 1, width, height)
  local owner = {}
  for y = 1, height do owner[y] = {} end
  for id, room in ipairs(rooms) do
    room.id = id
    for y = room.y, room.y + room.h - 1 do
      for x = room.x, room.x + room.w - 1 do owner[y][x] = id end
    end
  end

  -- Doors: a spanning tree over the shared walls in a random order, and a few of the walls it left closed.
  local group = {}
  for id = 1, #rooms do group[id] = id end
  local function find(id)
    while group[id] ~= id do
      group[id] = group[group[id]]
      id = group[id]
    end
    return id
  end
  local doors = {}
  for _, wall in ipairs(shuffle(shared_walls(owner, width, height))) do
    local a, b = find(wall.a), find(wall.b)
    if a ~= b or chance(EXTRA_DOOR) then
      group[a] = b
      local spot = wall.spots[math.random(#wall.spots)]
      doors[#doors + 1] = { x = spot.x, y = spot.y, side = spot.side, a = wall.a, b = wall.b }
      table.insert(rooms[wall.a].links, wall.b)
      table.insert(rooms[wall.b].links, wall.a)
    end
  end

  -- Rock: some rooms with one door are filled in. What is left is still one piece, since a dead end leads nowhere.
  local kept = #rooms
  local fewest = math.max(4, math.floor(#rooms * 0.7))
  local order = {}
  for id = 1, #rooms do order[id] = id end
  for _, id in ipairs(shuffle(order)) do
    local room = rooms[id]
    if kept > fewest and #room.links == 1 and chance(FILL_DEAD_END) then
      room.rock = true
      unlink(rooms[room.links[1]], id)
      room.links = {}
      kept = kept - 1
    end
  end

  -- The start is a large room, so the party has tiles to stand on; the goal is the room the most doors from it.
  local largest = 0
  for _, room in ipairs(rooms) do
    if not room.rock then largest = math.max(largest, room.w * room.h) end
  end
  local roomy = {}
  for id, room in ipairs(rooms) do
    if not room.rock and room.w * room.h >= math.min(largest, ALLY_SLOTS) then roomy[#roomy + 1] = id end
  end
  local start = roomy[math.random(#roomy)]
  local far = distances(rooms, start)
  local deepest, goal_candidates = 0, {}
  for id, room in ipairs(rooms) do
    if not room.rock and far[id] > deepest then deepest = far[id] end
  end
  for id, room in ipairs(rooms) do
    if not room.rock and far[id] == deepest then goal_candidates[#goal_candidates + 1] = id end
  end
  local goal = goal_candidates[math.random(#goal_candidates)]

  -- The map's cells.
  local cells = {}
  for r = 1, 2 * height do
    cells[r] = {}
    for c = 1, 2 * width do cells[r][c] = WALL end
  end
  local slots = {}   -- the ground texture slots the layout's terrains use, beside the first
  for id, room in ipairs(rooms) do
    if not room.rock then
      local terrain = START_TERRAIN
      if id ~= start then
        local choice = draw(TERRAINS)
        terrain = choice.id
        if choice.slot ~= 1 then slots[choice.slot] = true end
      end
      for y = room.y, room.y + room.h - 1 do
        for x = room.x, room.x + room.w - 1 do
          cells[2 * y][2 * x] = terrain
          if x < room.x + room.w - 1 then cells[2 * y][2 * x + 1] = terrain end
          if y < room.y + room.h - 1 then cells[2 * y + 1][2 * x] = terrain end
        end
      end
    end
  end
  local open_doors = 0
  for _, door in ipairs(doors) do
    if not rooms[door.a].rock and not rooms[door.b].rock then
      open_doors = open_doors + 1
      if door.side == 1 then cells[2 * door.y][2 * door.x + 1] = DOOR else cells[2 * door.y + 1][2 * door.x] = DOOR end
    end
  end
  local rows = {}
  for r = 1, 2 * height do
    local row = {}
    for c = 1, 2 * width do row[c] = string.char(48 + cells[r][c]) end
    rows[r] = table.concat(row)
  end

  -- What stands on the floor. A tile holds one thing.
  local taken = {}
  local function free(x, y) return not taken[y * 100 + x] end
  local function take(x, y) taken[y * 100 + x] = true end
  local function free_tile(id)
    local room, tiles = rooms[id], {}
    for y = room.y, room.y + room.h - 1 do
      for x = room.x, room.x + room.w - 1 do
        if free(x, y) then tiles[#tiles + 1] = { x = x, y = y } end
      end
    end
    if #tiles == 0 then return nil end
    return tiles[math.random(#tiles)]
  end
  local function centre(id)
    local room = rooms[id]
    return room.x + math.floor((room.w - 1) / 2), room.y + math.floor((room.h - 1) / 2)
  end

  local objects, enemies = {}, {}
  local function object(kind, x, y, fields)
    if #objects >= OBJECT_SLOTS then return nil end
    local entry = fields or {}
    entry.type, entry.x, entry.y = kind, x, y
    objects[#objects + 1] = entry
    take(x, y)
    return #objects
  end
  -- A room drawn from the rooms that pass, by weight, with a free tile in it.
  local function room_with_space(passes, weight)
    local list = {}
    for id, room in ipairs(rooms) do
      if not room.rock and passes(id, room) and free_tile(id) ~= nil then
        list[#list + 1] = { id = id, weight = weight and weight(id, room) or 1 }
      end
    end
    if #list == 0 then return nil end
    return draw(list).id
  end
  local function object_in(kind, passes, weight, fields)
    local id = room_with_space(passes, weight)
    if id == nil then return nil end
    local tile = free_tile(id)
    return object(kind, tile.x, tile.y, fields), tile
  end

  -- Slot 1 is the party's 拠点, which it loses the floor with, and slot 2 the 拠点 it must take. The goal's slot is
  -- the same in every layout because the stage's rules name it, and those are data (data/stages.toml,
  -- victory_capture_object_slots).
  local base_x, base_y = centre(start)
  object(BASE, base_x, base_y, { value = 1, primary = 1 })
  local goal_x, goal_y = centre(goal)
  local goal_slot = object(BASE, goal_x, goal_y)
  assert(goal_slot == GOAL_SLOT, "the goal is not in the slot the stage's rules name")

  -- The party's tiles: the 拠点, then the start room's tiles from the nearest out.
  local allies = {}
  do
    local room, tiles = rooms[start], {}
    for y = room.y, room.y + room.h - 1 do
      for x = room.x, room.x + room.w - 1 do
        tiles[#tiles + 1] = { x = x, y = y, far = math.max(math.abs(x - base_x), math.abs(y - base_y)) * 100 + #tiles }
      end
    end
    table.sort(tiles, function(a, b) return a.far < b.far end)
    for i = 1, math.min(#tiles, ALLY_SLOTS) do
      allies[i] = { x = tiles[i].x, y = tiles[i].y }
      take(tiles[i].x, tiles[i].y)
    end
  end

  local function beyond(doors_away)
    return function(id) return id ~= start and far[id] >= math.min(doors_away, deepest) end
  end
  local function dead_ends_first(id, room) return (#room.links == 1 and 3 or 1) end
  local function by_size(id, room) return room.w * room.h end

  if kept >= 5 then
    local halfway = math.floor(deepest / 2)
    object_in(FEATHER, function(id) return id ~= start and id ~= goal and far[id] >= halfway end)
  end
  if kept >= 7 then
    object_in(GATE, function(id) return id ~= start and id ~= goal and far[id] >= 2 end)
  end

  -- 魔物の渦: each spawns two kinds of the floor's enemies, which are enemy slots that name the vortex.
  for _ = 1, roll(floor.vortexes) do
    local vortex = floor.vortex or { interval = 5, limit = 8 }
    local slot, tile = object_in(VORTEX, beyond(2), nil, { interval = vortex.interval, limit = vortex.limit })
    if slot ~= nil then
      for _ = 1, 2 do
        if #enemies < ENEMY_SLOTS then
          local kind = draw(floor.enemy)
          enemies[#enemies + 1] = {
            unit = kind.unit, move = kind.move, battle = kind.battle,
            x = tile.x, y = tile.y, object = slot, weight = math.random(1, 3),
          }
        end
      end
    end
  end

  if #floor.treasure > 0 then
    for _ = 1, roll(floor.treasures) do
      local loot = draw(floor.treasure)
      object_in(TREASURE, beyond(1), dead_ends_first, { primary = loot.item, secondary = loot.count })
    end
  end
  if #floor.chest > 0 and chance(CHEST) then
    object_in(CHEST_BOX, beyond(2), dead_ends_first, { primary = draw(floor.chest).item, secondary = 1 })
  end
  for _ = 1, roll(floor.gathering) do
    local kind, list = GATHER, floor.gather
    if #floor.mine > 0 and (#floor.gather == 0 or chance(50)) then kind, list = MINE, floor.mine end
    if #list > 0 then
      local point = draw(list)
      object_in(kind, function() return true end, nil, { primary = point.table, secondary = point.rolls })
    end
  end

  -- The enemies that stand on the floor at the start: two by the goal, the rest two doors or more from the party.
  local function enemy_in(passes, weight)
    if #enemies >= ENEMY_SLOTS then return end
    local id = room_with_space(passes, weight)
    if id == nil then return end
    local tile, kind = free_tile(id), draw(floor.enemy)
    take(tile.x, tile.y)
    enemies[#enemies + 1] = { unit = kind.unit, move = kind.move, battle = kind.battle, x = tile.x, y = tile.y }
  end
  local standing = roll(floor.enemies)
  for i = 1, standing do
    if i <= 2 and goal ~= start then
      enemy_in(function(id) return id == goal end)
    else
      enemy_in(beyond(2), by_size)
    end
  end

  local texture_slots = {}
  for slot = 2, 19 do
    if slots[slot] then texture_slots[#texture_slots + 1] = slot end
  end
  local bgm = 14
  if floor.bgm ~= nil and #floor.bgm > 0 then bgm = floor.bgm[math.random(#floor.bgm)] end

  return {
    width = width, height = height, rows = rows, rooms = kept, doors = open_doors,
    texture_slots = texture_slots, bgm = bgm,
    goal = goal_slot, objects = objects, enemies = enemies, allies = allies,
    levels = { floor.levels[1], floor.levels[2] },
    entered = false,
  }
end

-- The plan's map as text, for the log and the console: a tile as "." (the start room), "," (a room to explore) or "~"
-- (浅瀬), a wall as "#", a door as "+", and over them B the party's 拠点, G the goal, e an enemy, v a 魔物の渦, $ a
-- 財宝 or 宝箱, * a 採取 or 発掘 point, f a 回復の羽, g a 出撃門.
function M.picture(plan)
  local marks = {}
  for slot, entry in ipairs(plan.objects) do
    local mark = "?"
    if entry.type == BASE then mark = slot == plan.goal and "G" or "B"
    elseif entry.type == VORTEX then mark = "v"
    elseif entry.type == TREASURE or entry.type == CHEST_BOX then mark = "$"
    elseif entry.type == GATHER or entry.type == MINE then mark = "*"
    elseif entry.type == FEATHER then mark = "f"
    elseif entry.type == GATE then mark = "g" end
    marks[entry.y * 100 + entry.x] = mark
  end
  for _, entry in ipairs(plan.enemies) do
    if entry.object == nil then marks[entry.y * 100 + entry.x] = "e" end
  end
  local lines = {}   -- the plan's rows start at the top wall and its columns at the left one
  for r, row in ipairs(plan.rows) do
    local line = {}
    for c = 1, #row do
      local value = row:byte(c) - 48
      local tile = r % 2 == 0 and c % 2 == 0
      local text
      if tile and marks[(r / 2) * 100 + c / 2] then text = marks[(r / 2) * 100 + c / 2]
      elseif value == WALL then text = "#"
      elseif value == DOOR and not tile then text = "+"
      elseif value == START_TERRAIN then text = "."
      elseif value == 34 then text = "~"
      else text = "," end
      line[c] = text
    end
    lines[#lines + 1] = table.concat(line) .. "#"
  end
  lines[#lines + 1] = string.rep("#", 2 * plan.width + 1)
  return table.concat(lines, "\n")
end

return M
