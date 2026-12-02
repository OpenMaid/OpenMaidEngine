-- Shifting tunnels: five floors of ユイドラ鉱脈 whose layout is drawn anew each time the party sets out.
--
-- The game builds a floor from two sets of loaders. The map loaders write the floor's map for the labyrinth and floor
-- number, and the stage loaders write the stage's tables for the stage id: its rules and texts, its objects, its
-- enemies and the party's tiles. A save keeps the map and none of the stage's tables, so the game runs the loaders
-- again wherever it needs them: on the way in, on the party screen, for the stage list's preview, and at a load of a
-- save made on the floor. None of them knows these floors, so the mod fills them in after the loaders have run, at
-- kamidori-base's events. What every layout shares (the rules, the backdrops, the texts) is a data file,
-- data/stages.toml, which kamidori-base applies. What a layout draws is written here: on_map at kamidori.map.layered,
-- on_stage_tables at kamidori.stage.layered.
--
-- What they write is a plan (lua/generator.lua) kept in maid.state, which every save holds. So a floor is the same
-- floor from the stage list to the party screen to the field, and after a load of a save made on it. A plan the party
-- has set out on is spent: the next time the stage list opens, on_stage_list draws another and clears what the game
-- remembers of the stage's floor, which its save keeps by stage id: the tiles seen and held, the treasure taken, whose
-- each 拠点 is. That the stage was once cleared stays, and with it the game's 撤退 button, which it offers on a
-- stage that was.

local game = require("kamidori-base")
local floors = require("floors")
local generator = require("generator")

local OBJECT_SLOTS, ENEMY_SLOTS, ALLY_SLOTS = 50, 30, 10   -- each table's rows; row 0 is not a slot

-- A data file of the mod's own kind (the manifest's [[accepts]]): the floors' definitions.
function on_floors(event, contribution)
  floors.add(contribution, maid.log.warn)
end

-- What the game remembers of a stage's floor between visits, set as a first visit finds it. The game does the same
-- itself on the way into a stage that was never cleared (FIELD), and for a cleared one keeps all of it. The clear and
-- the rewards given stay: a stage's rewards pay once, and the game counts a withdrawal as a win, so a reward that came
-- back with each layout would pay for walking in and out.
local function forget(stage, plan)
  game.table("stage_occupation_percent")[stage] = 0
  local seen = game.table("stage_revealed_tile_bitmask")[stage]
  local held = game.table("stage_player_occupied_tile_bitmask")[stage]
  for row = 0, #seen - 1 do
    seen[row] = 0
    held[row] = 0
  end
  local used = game.table("stage_object_use_counts")[stage]
  local state = game.table("stage_object_persistent_state")[stage]
  local keeps_owner = game.table("object_type_state_mode")   -- 1: a 拠点 or a 出撃門, whose state is its owner
  for slot = 0, #used - 1 do
    local entry = plan.objects[slot]
    used[slot] = 0
    state[slot] = entry ~= nil and keeps_owner[entry.type] == 1 and (entry.primary or 0) or 0
  end
end

local function draw_plan(stage, floor)
  local plan = generator.generate(floor)
  maid.state.floors = maid.state.floors or {}
  maid.state.floors[stage] = plan
  maid.log.info(string.format("stage %d: a new layout, %dx%d, %d rooms, %d doors, %d objects, %d enemy slots\n%s",
    stage, plan.width, plan.height, plan.rooms, plan.doors, #plan.objects, #plan.enemies, generator.picture(plan)))
  return plan
end

-- The stage's plan, drawn if it has none yet. The party is not on the floor then, but for a save that lost the mod's
-- state, and there the game's memory of the floor is left alone.
local function plan_of(stage)
  local floor = floors.get(stage)
  if floor == nil then return nil end
  local plan = maid.state.floors and maid.state.floors[stage]
  if plan == nil then
    plan = draw_plan(stage, floor)
    if game.g.party_on_field == 1 and game.g.current_stage_id == stage then
      maid.log.warn(string.format("stage %d has no saved layout, and the party is on it: the floor is drawn again", stage))
    else
      forget(stage, plan)
    end
  end
  return plan, floor
end

-- The map loaders have run for the floor of event.stage. They cleared the map first and wrote none for this floor, so
-- only the cells that are not walls are written. The event is raised where the game builds a floor's map: on the
-- party screen, on the way in, and when the field is entered again after a load of a save made with the floor's own
-- SAVE. It is not raised where the game runs the stage loaders alone (the stage list, INFO, the arena, the boot's
-- rebuild at a load).
function on_map(event)
  local plan = plan_of(event.stage)
  if plan == nil then return end
  local map = game.table("floor_terrain_template")
  for r, row in ipairs(plan.rows) do
    local cells = map[r]
    for c = 1, #row do
      local value = row:byte(c) - 48
      if value ~= 0 then cells[c] = value end
    end
  end
  game.g.current_floor_width_tiles = plan.width
  game.g.current_floor_height_tiles = plan.height
end

-- The stage loaders have run for event.stage, wherever the game runs them, and cleared the stage's slots. What is the
-- same in every layout is not written here: the stage's rules, its backdrops and its texts are in data/stages.toml,
-- which kamidori-base applies at this same event. This handler writes what the layout holds, and the two settings
-- that follow from it: the music drawn for the layout and the ground textures its terrains need. The file names
-- neither, and the two write no cell in common, so it does not matter which runs first.
function on_stage_tables(event)
  local plan = plan_of(event.stage)
  if plan == nil then return end

  game.g.stage_bgm_id = plan.bgm                  -- the loaders leave the last stage's, so every run sets it
  local textures = game.table("stage_map_texture_asset_overrides")
  textures[1] = -1                                -- below zero: the game's own texture for the slot
  for _, slot in ipairs(plan.texture_slots) do textures[slot] = -1 end

  local x, y = game.table("stage_object_tile_x"), game.table("stage_object_tile_y")
  local kind, value = game.table("stage_object_type_id"), game.table("stage_object_base_value")
  local primary, secondary = game.table("stage_object_primary_param"), game.table("stage_object_secondary_param")
  local interval = game.table("stage_object_reinforcement_interval_turns")
  local limit = game.table("stage_object_reinforcement_spawn_limit")
  local difficulty = game.table("stage_object_difficulty_mask")
  for slot, entry in ipairs(plan.objects) do
    if slot < OBJECT_SLOTS then
      x[slot], y[slot], kind[slot] = entry.x, entry.y, entry.type
      value[slot], primary[slot], secondary[slot] = entry.value or 0, entry.primary or 0, entry.secondary or 0
      interval[slot], limit[slot] = entry.interval or 0, entry.limit or 0
      difficulty[slot] = 7                        -- on every difficulty
    end
  end

  x, y = game.table("stage_enemy_spawn_tile_x"), game.table("stage_enemy_spawn_tile_y")
  local unit, from = game.table("stage_enemy_unit_id"), game.table("stage_enemy_spawn_object_slot")
  local weight = game.table("stage_enemy_random_selection_weight")
  local lowest, highest = game.table("stage_enemy_min_level"), game.table("stage_enemy_max_level")
  local divisor = game.table("stage_enemy_auto_level_scale_divisor")
  local move = game.table("stage_enemy_movement_routine_set_ids")
  local battle = game.table("stage_enemy_battle_routine_set_ids")
  difficulty = game.table("stage_enemy_difficulty_mask")
  for slot, entry in ipairs(plan.enemies) do
    if slot < ENEMY_SLOTS then
      x[slot], y[slot], unit[slot] = entry.x, entry.y, entry.unit
      from[slot], weight[slot] = entry.object or 0, entry.weight or 0
      lowest[slot], highest[slot], divisor[slot] = plan.levels[1], plan.levels[2], 1
      for i = 0, 2 do   -- one routine set for each difficulty
        move[slot][i] = entry.move
        battle[slot][i] = entry.battle
      end
      difficulty[slot] = 7
    end
  end

  x, y = game.table("stage_ally_start_tile_x"), game.table("stage_ally_start_tile_y")
  for slot, entry in ipairs(plan.allies) do
    if slot < ALLY_SLOTS then x[slot], y[slot] = entry.x, entry.y end
  end
end

-- The party has set out on the stage: its plan is spent.
function on_stage_ready(event)
  local plan = maid.state.floors and maid.state.floors[event.stage]
  if plan ~= nil then plan.entered = true end
end

-- The stage list opens. Each floor the party has set out on gets another layout before the list shows it. A load of
-- a save made on a floor enters the list's script again on its way back to the floor: nothing is drawn then.
function on_stage_list(event)
  if maid.session.restoring or game.g.party_on_field ~= 0 then return end
  for _, stage in ipairs(floors.stages()) do
    local plan = maid.state.floors and maid.state.floors[stage]
    local floor = floors.get(stage)
    if plan ~= nil and plan.entered and floor ~= nil then
      forget(stage, draw_plan(stage, floor))
    end
  end
end

-- A save is being written. One made on a floor holds the floor's map and none of the stage's tables, which only this
-- mod writes: without the mod the game cannot build the floor again, and stops at its error box. So the save is marked
-- as needing the mod, and the port asks before it loads such a save without it. The mark is this save's alone: a save
-- made anywhere else, a later one in the same slot included, is not marked.
function on_save(event)
  if game.g.party_on_field == 1 and floors.get(game.g.current_stage_id) ~= nil then
    maid.save.needs_mod("The save was made on a floor of 変幻の坑道, which only this mod can build.")
  end
end

-- For the console and the driver's lua step: lua mod=example.kamidori-random-dungeon return describe(46)
function describe(stage)
  local plan = maid.state.floors and maid.state.floors[stage]
  if plan == nil then return string.format("stage %s has no layout", tostring(stage)) end
  return string.format("stage %d %dx%d rooms=%d doors=%d objects=%d enemies=%d allies=%d entered=%s\n%s",
    stage, plan.width, plan.height, plan.rooms, plan.doors, #plan.objects, #plan.enemies, #plan.allies,
    tostring(plan.entered), generator.picture(plan))
end

-- For the driver: fails unless the game's tables hold the stage's plan, as the handlers wrote it, and beside it what
-- data/stages.toml gives every layout of the stage, as kamidori-base applied it. Pass true for `map` where the map
-- loaders have run for the floor, which is the party screen and the field, and the first line of the stage's
-- description for `first_line` to check that the texts are this stage's and not the last stage's.
function verify(stage, map, first_line)
  local plan = maid.state.floors and maid.state.floors[stage]
  assert(plan ~= nil, "the stage has no layout")
  assert(game.g.current_stage_id == stage, "another stage is the current one")
  if map then
    assert(game.g.current_floor_width_tiles == plan.width and game.g.current_floor_height_tiles == plan.height, "size")
    local cells = game.table("floor_terrain_template")
    for r, row in ipairs(plan.rows) do
      for c = 1, #row do
        assert(cells[r][c] == row:byte(c) - 48, string.format("map cell [%d][%d]", r, c))
      end
    end
  end
  local kind, x, y = game.table("stage_object_type_id"), game.table("stage_object_tile_x"), game.table("stage_object_tile_y")
  for slot = 1, OBJECT_SLOTS - 1 do
    local entry = plan.objects[slot]
    if entry == nil then
      assert(kind[slot] == 0, "object slot " .. slot .. " is not empty")
    else
      assert(kind[slot] == entry.type and x[slot] == entry.x and y[slot] == entry.y, "object slot " .. slot)
    end
  end
  local unit = game.table("stage_enemy_unit_id")
  for slot = 1, ENEMY_SLOTS - 1 do
    local entry = plan.enemies[slot]
    assert(unit[slot] == (entry and entry.unit or 0), "enemy slot " .. slot)
  end
  x, y = game.table("stage_ally_start_tile_x"), game.table("stage_ally_start_tile_y")
  for slot = 1, ALLY_SLOTS - 1 do
    local entry = plan.allies[slot]
    assert(x[slot] == (entry and entry.x or 0) and y[slot] == (entry and entry.y or 0), "party tile " .. slot)
  end
  assert(game.g.stage_bgm_id == plan.bgm, "the music")
  local textures = game.table("stage_map_texture_asset_overrides")
  for _, slot in ipairs(plan.texture_slots) do assert(textures[slot] == -1, "ground texture " .. slot) end

  -- The file's part. The slot it names as the one to take is where the layout has its goal.
  assert(game.table("stage_victory_capture_object_slots")[0] == plan.goal, "the goal")
  local background = game.table("stage_background_texture_asset_ids")
  assert(background[0] == 13339 and background[1] == 13340, "the backdrops")
  assert(game.g.stage_defeat_base_loss_mode == 2, "the defeat rule")
  assert(game.table("stage_objective_texts")[0][0] == "最奥の拠点への到達", "the objective")
  assert(game.table("stage_reward_condition_texts")[1] == "ステージクリア", "the reward's row")
  local lines = game.table("stage_description_lines")
  assert(lines[0] ~= "" and lines[3] == "", "the description")
  if first_line ~= nil then assert(lines[0] == first_line, "the description is " .. lines[0]) end
  return string.format("stage %d holds its layout and its file's part: %dx%d, %d objects, %d enemy slots, %d party tiles%s",
    stage, plan.width, plan.height, #plan.objects, #plan.enemies, #plan.allies, map and ", map" or "")
end
