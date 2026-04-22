extends Node2D

# Game State
var day = 0
var water = 20
var minerals = 15
var energy = 10
var score = 0

# Grid
const TILE_SIZE = 32
const GRID_WIDTH = 50
const GRID_HEIGHT = 50
const GROUND_LEVEL = 16

var seed_pos = Vector2i(25, 18)
var grid = {} # Dictionary to store all plant tiles
var selected_tile = null

# Resources sources
var water_sources = []
var mineral_deposits = []

# Day timer
var day_timer = 0.0
const DAY_DURATION = 60.0 # 60 seconds per day

# UI references
var day_label
var event_label
var water_label
var minerals_label
var energy_label
var score_label

# Test mode
var test_mode = true
var test_phase = 0
var test_timer = 0.0
var test_results = []

func _ready():
	print("=== PLANT GROWER STARTED ===")
	
	# Set window size
	get_window().size = Vector2i(720, 1280)
	
	# Create layers
	create_background()
	create_hud()
	
	# Initialize game
	generate_resource_sources()
	create_seed()
	
	# Center camera on seed
	$Camera2D.position = Vector2(seed_pos.x * TILE_SIZE, seed_pos.y * TILE_SIZE)
	
	print("=== GAME READY ===")
	
	if test_mode:
		print("TEST: Starting automated tests in 2 seconds...")
		await get_tree().create_timer(2.0).timeout
		run_tests()

func create_background():
	# Sky (top)
	var sky = ColorRect.new()
	sky.color = Color(0.53, 0.81, 0.92)  # Light blue
	sky.position = Vector2(0, 0)
	sky.size = Vector2(GRID_WIDTH * TILE_SIZE, GROUND_LEVEL * TILE_SIZE)
	sky.z_index = -2
	add_child(sky)
	
	# Ground level (grass line)
	var ground = ColorRect.new()
	ground.color = Color(0.13, 0.55, 0.13)  # Green
	ground.position = Vector2(0, GROUND_LEVEL * TILE_SIZE)
	ground.size = Vector2(GRID_WIDTH * TILE_SIZE, TILE_SIZE)
	ground.z_index = -1
	add_child(ground)
	
	# Underground (soil)
	var underground = ColorRect.new()
	underground.color = Color(0.24, 0.15, 0.09)  # Brown
	underground.position = Vector2(0, (GROUND_LEVEL + 1) * TILE_SIZE)
	underground.size = Vector2(GRID_WIDTH * TILE_SIZE, (GRID_HEIGHT - GROUND_LEVEL) * TILE_SIZE)
	underground.z_index = -2
	add_child(underground)
	
	print("Background created")

func create_hud():
	var hud = Control.new()
	hud.set_anchors_preset(Control.PRESET_TOP_WIDE)
	hud.offset_top = 10
	hud.offset_left = 10
	hud.offset_right = -10
	add_child(hud)
	
	var top_bar = HBoxContainer.new()
	hud.add_child(top_bar)
	
	# Day counter
	day_label = Label.new()
	day_label.text = "Day: " + str(day)
	day_label.add_theme_font_size_override("font_size", 24)
	day_label.add_theme_color_override("font_color", Color.WHITE)
	top_bar.add_child(day_label)
	
	# Event label
	event_label = Label.new()
	event_label.text = "Next: Rain (Day 5)"
	event_label.add_theme_font_size_override("font_size", 16)
	event_label.add_theme_color_override("font_color", Color.YELLOW)
	top_bar.add_child(event_label)
	
	# Spacer
	var spacer = Control.new()
	spacer.size_flags_horizontal = Control.SIZE_EXPAND
	top_bar.add_child(spacer)
	
	# Resources
	water_label = Label.new()
	water_label.text = "💧" + str(water)
	water_label.add_theme_font_size_override("font_size", 20)
	water_label.add_theme_color_override("font_color", Color.WHITE)
	top_bar.add_child(water_label)
	
	minerals_label = Label.new()
	minerals_label.text = "⛏" + str(minerals)
	minerals_label.add_theme_font_size_override("font_size", 20)
	minerals_label.add_theme_color_override("font_color", Color.WHITE)
	top_bar.add_child(minerals_label)
	
	energy_label = Label.new()
	energy_label.text = "⚡" + str(energy)
	energy_label.add_theme_font_size_override("font_size", 20)
	energy_label.add_theme_color_override("font_color", Color.WHITE)
	top_bar.add_child(energy_label)
	
	score_label = Label.new()
	score_label.text = "🌸" + str(score)
	score_label.add_theme_font_size_override("font_size", 20)
	score_label.add_theme_color_override("font_color", Color.WHITE)
	top_bar.add_child(score_label)
	
	print("HUD created")

func create_seed():
	# Create seed as brown rectangle
	var seed_visual = ColorRect.new()
	seed_visual.color = Color(0.55, 0.27, 0.07)  # Brown
	seed_visual.position = Vector2(seed_pos.x * TILE_SIZE, seed_pos.y * TILE_SIZE)
	seed_visual.size = Vector2(TILE_SIZE, TILE_SIZE)
	seed_visual.z_index = 5
	add_child(seed_visual)
	
	# Store in grid
	grid[seed_pos] = {
		"type": "seed",
		"visual": seed_visual,
		"hp": 100
	}
	
	print("Seed created at ", seed_pos)

func generate_resource_sources():
	var rng = RandomNumberGenerator.new()
	rng.randomize()
	
	# Generate water sources (3-5)
	var num_water = rng.randi_range(3, 5)
	for i in range(num_water):
		var pos = Vector2i(
			rng.randi_range(0, GRID_WIDTH - 1),
			rng.randi_range(GROUND_LEVEL + 5, GRID_HEIGHT - 1)
		)
		water_sources.append(pos)
		
		# Create visual
		var water_visual = ColorRect.new()
		water_visual.color = Color(0.12, 0.56, 1.0)  # Blue
		water_visual.position = Vector2(pos.x * TILE_SIZE, pos.y * TILE_SIZE)
		water_visual.size = Vector2(TILE_SIZE, TILE_SIZE)
		water_visual.z_index = -1
		add_child(water_visual)
	
	print("Generated ", num_water, " water sources")
	
	# Generate mineral deposits (5-8)
	var num_minerals = rng.randi_range(5, 8)
	for i in range(num_minerals):
		var pos = Vector2i(
			rng.randi_range(0, GRID_WIDTH - 1),
			rng.randi_range(GROUND_LEVEL + 5, GRID_HEIGHT - 1)
		)
		mineral_deposits.append(pos)
		
		# Create visual
		var mineral_visual = ColorRect.new()
		mineral_visual.color = Color(0.6, 0.2, 0.8)  # Purple
		mineral_visual.position = Vector2(pos.x * TILE_SIZE, pos.y * TILE_SIZE)
		mineral_visual.size = Vector2(TILE_SIZE, TILE_SIZE)
		mineral_visual.z_index = -1
		add_child(mineral_visual)
	
	print("Generated ", num_minerals, " mineral deposits")

func _input(event):
	if event is InputEventMouseButton and event.pressed:
		# Convert click position to grid position
		var click_pos = event.position
		var grid_pos = Vector2i(
			int(click_pos.x / TILE_SIZE),
			int(click_pos.y / TILE_SIZE)
		)
		
		print("Clicked at grid position: ", grid_pos)
		
		# Check if clicking on existing tile
		if grid.has(grid_pos):
			selected_tile = grid_pos
			print("Selected tile at ", grid_pos)
		elif selected_tile != null:
			# Try to grow from selected tile
			try_grow_tile(selected_tile, grid_pos)

func try_grow_tile(from_pos, to_pos):
	# Check if adjacent
	var dx = abs(from_pos.x - to_pos.x)
	var dy = abs(from_pos.y - to_pos.y)
	if dx > 1 or dy > 1 or (dx == 0 and dy == 0):
		print("Not adjacent!")
		return
	
	# Check if empty
	if grid.has(to_pos):
		print("Tile already occupied!")
		return
	
	# Determine tile type based on position
	var tile_type = determine_tile_type(from_pos, to_pos)
	if tile_type == null:
		print("Cannot grow this tile type!")
		return
	
	# Check if can afford
	if not can_afford_tile(tile_type):
		print("Cannot afford tile!")
		return
	
	# Consume resources
	consume_tile_cost(tile_type)
	
	# Create tile
	create_plant_tile(tile_type, to_pos)
	
	# Deselect
	selected_tile = null
	
	update_hud()

func determine_tile_type(from_pos, to_pos):
	var from_tile = grid[from_pos]
	
	# Seed can grow roots underground
	if from_tile.type == "seed" and to_pos.y > GROUND_LEVEL:
		return "root"
	
	# Root can grow more roots or stem at ground
	if from_tile.type == "root":
		if to_pos.y > GROUND_LEVEL:
			return "root"
		elif to_pos.y == GROUND_LEVEL:
			return "stem"
	
	# Stem can grow more stems or leaves
	if from_tile.type == "stem":
		if to_pos.y >= GROUND_LEVEL:
			if to_pos.y < from_pos.y:  # Growing up
				return "leaf"
			else:
				return "stem"
	
	return null

func can_afford_tile(tile_type):
	match tile_type:
		"root":
			return minerals >= 5
		"stem":
			return minerals >= 3 and energy >= 5
		"leaf":
			return water >= 10 and minerals >= 5
		_:
			return false

func consume_tile_cost(tile_type):
	match tile_type:
		"root":
			minerals -= 5
		"stem":
			minerals -= 3
			energy -= 5
		"leaf":
			water -= 10
			minerals -= 5

func create_plant_tile(tile_type, pos):
	# Choose color based on type
	var color
	match tile_type:
		"root":
			color = Color(0.63, 0.32, 0.18)  # Brown
		"stem":
			color = Color(0.13, 0.55, 0.13)  # Green
		"leaf":
			color = Color(0.2, 0.8, 0.2)  # Bright green
		_:
			color = Color.GRAY
	
	# Create visual
	var tile_visual = ColorRect.new()
	tile_visual.color = color
	tile_visual.position = Vector2(pos.x * TILE_SIZE, pos.y * TILE_SIZE)
	tile_visual.size = Vector2(TILE_SIZE, TILE_SIZE)
	tile_visual.z_index = 5
	add_child(tile_visual)
	
	# Store in grid
	grid[pos] = {
		"type": tile_type,
		"visual": tile_visual,
		"hp": 50 if tile_type == "root" else 30 if tile_type == "stem" else 20,
		"water": 0,
		"minerals": 0,
		"energy": 0
	}
	
	print("Created ", tile_type, " at ", pos)

func update_hud():
	day_label.text = "Day: " + str(day)
	water_label.text = "💧" + str(water)
	minerals_label.text = "⛏" + str(minerals)
	energy_label.text = "⚡" + str(energy)
	score_label.text = "🌸" + str(score)

func _process(delta):
	# Day timer
	day_timer += delta
	if day_timer >= DAY_DURATION:
		day_timer = 0.0
		advance_day()

func advance_day():
	day += 1
	print("=== Day ", day, " ===")
	
	# Collect resources from roots
	collect_resources()
	
	# Generate energy from leaves
	generate_energy()
	
	# Check for events
	check_events()
	
	# Update score
	update_score()
	
	update_hud()

func collect_resources():
	for pos in grid.keys():
		var tile = grid[pos]
		if tile.type == "root":
			# Check if adjacent to water
			for water_pos in water_sources:
				if is_adjacent(pos, water_pos):
					water += 1
					tile.water += 1
			
			# Check if adjacent to minerals
			for mineral_pos in mineral_deposits:
				if is_adjacent(pos, mineral_pos):
					minerals += 1
					tile.minerals += 1

func generate_energy():
	for pos in grid.keys():
		var tile = grid[pos]
		if tile.type == "leaf" and pos.y < GROUND_LEVEL:
			energy += 1
			tile.energy += 1

func is_adjacent(pos1, pos2):
	var dx = abs(pos1.x - pos2.x)
	var dy = abs(pos1.y - pos2.y)
	return (dx <= 1 and dy <= 1) and (dx + dy > 0)

func check_events():
	# Events every 5 days
	if day % 5 == 0:
		var event_type = day / 5
		
		match event_type:
			1:  # Day 5
				execute_rain_event()
			2:  # Day 10
				execute_lawnmower_event()
			3:  # Day 15
				execute_rain_event()
			4:  # Day 20
				execute_drought_event()

func execute_rain_event():
	print("=== RAIN EVENT ===")
	event_label.text = "🌧️ Rain!"
	
	# Add water to all tiles
	water += 5
	
	# Visual feedback - you could add rain particles here
	print("Water +5")

func execute_lawnmower_event():
	print("=== LAWNMOWER EVENT ===")
	event_label.text = "🚜 Lawnmower!"
	
	# Destroy 1-3 random above-ground tiles
	var above_ground_tiles = []
	for pos in grid.keys():
		if pos.y <= GROUND_LEVEL and grid[pos].type != "seed":
			above_ground_tiles.append(pos)
	
	var rng = RandomNumberGenerator.new()
	rng.randomize()
	var num_destroy = min(rng.randi_range(1, 3), above_ground_tiles.size())
	
	for i in range(num_destroy):
		if above_ground_tiles.size() > 0:
			var idx = rng.randi_range(0, above_ground_tiles.size() - 1)
			var pos = above_ground_tiles[idx]
			remove_tile(pos)
			above_ground_tiles.remove_at(idx)

func execute_drought_event():
	print("=== DROUGHT EVENT ===")
	event_label.text = "☀️ Drought!"
	
	# Reduce water
	water = max(0, water - 2)

func remove_tile(pos):
	if grid.has(pos):
		var tile = grid[pos]
		tile.visual.queue_free()
		grid.erase(pos)
		print("Removed tile at ", pos)

func update_score():
	score = grid.size() * 10

func run_tests():
	print("\n" + "=".repeat(50))
	print("RUNNING AUTOMATED TESTS")
	print("=".repeat(50))
	
	# TEST 1: Initial State
	print("\n--- TEST 1: Initial State ---")
	var initial_grid_size = grid.size()
	var initial_day = day
	print("Grid size: %d (expected: 1)" % initial_grid_size)
	print("Day: %d (expected: 0)" % initial_day)
	print("Resources: Water=%d, Minerals=%d, Energy=%d" % [water, minerals, energy])
	test_results.append({"name": "Initial State", "passed": initial_grid_size == 1 and initial_day == 0})
	
	await get_tree().create_timer(1.0).timeout
	
	# TEST 2: Tile Placement
	print("\n--- TEST 2: Tile Placement ---")
	var minerals_before = minerals
	
	# Click on seed to select
	print("Clicking on seed at position: %s" % seed_pos)
	var click1 = InputEventMouseButton.new()
	click1.button_index = MOUSE_BUTTON_LEFT
	click1.pressed = true
	click1.position = Vector2(seed_pos.x * TILE_SIZE + TILE_SIZE/2, seed_pos.y * TILE_SIZE + TILE_SIZE/2)
	_input(click1)
	
	await get_tree().create_timer(0.5).timeout
	
	# Click adjacent to grow root
	var root_pos = Vector2i(seed_pos.x, seed_pos.y + 1)  # Below seed (underground)
	print("Clicking adjacent position for root: %s" % root_pos)
	var click2 = InputEventMouseButton.new()
	click2.button_index = MOUSE_BUTTON_LEFT
	click2.pressed = true
	click2.position = Vector2(root_pos.x * TILE_SIZE + TILE_SIZE/2, root_pos.y * TILE_SIZE + TILE_SIZE/2)
	_input(click2)
	
	await get_tree().create_timer(0.5).timeout
	
	var new_grid_size = grid.size()
	print("Grid size after click: %d (expected: 2)" % new_grid_size)
	print("Minerals consumed: %d (expected: 5)" % (minerals_before - minerals))
	var placement_passed = new_grid_size == 2 and grid.has(root_pos)
	test_results.append({"name": "Tile Placement", "passed": placement_passed})
	
	await get_tree().create_timer(1.0).timeout
	
	# TEST 3: Day Timer
	print("\n--- TEST 3: Day Timer ---")
	print("Day before: %d" % day)
	print("Manually advancing 5 days...")
	for i in range(5):
		advance_day()
		await get_tree().create_timer(0.1).timeout
	
	print("Day after: %d (expected: 5)" % day)
	var timer_passed = day == 5
	test_results.append({"name": "Day Timer", "passed": timer_passed})
	
	await get_tree().create_timer(1.0).timeout
	
	# TEST 4: Events
	print("\n--- TEST 4: Events (Day 5 = Rain) ---")
	print("Water before rain: %d" % water)
	print("Event label: %s" % event_label.text)
	
	# Rain should have added water
	var event_passed = water >= 25 or "Rain" in event_label.text
	print("Water after rain: %d (expected: >= 25)" % water)
	test_results.append({"name": "Events", "passed": event_passed})
	
	# Print results
	print("\n" + "=".repeat(50))
	print("TEST RESULTS")
	print("=".repeat(50))
	var passed = 0
	var failed = 0
	for result in test_results:
		var status = "PASS" if result.passed else "FAIL"
		print("[%s] %s" % [status, result.name])
		if result.passed:
			passed += 1
		else:
			failed += 1
	print("=".repeat(50))
	print("TOTAL: %d passed, %d failed" % [passed, failed])
	print("=".repeat(50))
	
	update_hud()
