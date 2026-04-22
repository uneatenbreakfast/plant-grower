extends Node

var main_scene
var test_results = []
var test_phase = 0
var test_timer = 0.0
var click_queue = []

func _ready():
	print("=== TEST RUNNER STARTED ===")
	
	# Load and instantiate main scene
	var main_scene_resource = load("res://Scenes/MainGD.tscn")
	main_scene = main_scene_resource.instantiate()
	add_child(main_scene)
	
	# Wait a moment for scene to initialize
	await get_tree().create_timer(1.0).timeout
	
	# Start tests
	run_tests()

func run_tests():
	print("\n=== BEGINNING AUTOMATED TESTS ===\n")
	
	# Test 1: Check initial state
	test_initial_state()
	
	# Test 2: Test tile placement (simulate clicks)
	await test_tile_placement()
	
	# Test 3: Test day timer (speed up time)
	await test_day_timer()
	
	# Test 4: Test events
	await test_events()
	
	# Print results
	print_results()

func test_initial_state():
	print("TEST 1: Initial State")
	var passed = true
	
	# Check game variables exist
	if not main_scene.has_method("_ready"):
		test_results.append({"name": "Initial state", "passed": false, "reason": "Main scene missing _ready"})
		return
	
	# Check seed exists
	if main_scene.grid.size() == 0:
		passed = false
		test_results.append({"name": "Initial state", "passed": false, "reason": "No seed in grid"})
	else:
		test_results.append({"name": "Initial state", "passed": true, "reason": "Seed found, grid initialized"})
	
	print("  Grid size: ", main_scene.grid.size())
	print("  Day: ", main_scene.day)
	print("  Resources - Water: ", main_scene.water, " Minerals: ", main_scene.minerals, " Energy: ", main_scene.energy)

func test_tile_placement():
	print("\nTEST 2: Tile Placement")
	
	# Simulate clicking on seed
	var seed_pos = main_scene.seed_pos
	var seed_screen_pos = Vector2(
		seed_pos.x * main_scene.TILE_SIZE + main_scene.TILE_SIZE / 2,
		seed_pos.y * main_scene.TILE_SIZE + main_scene.TILE_SIZE / 2
	)
	
	print("  Clicking seed at screen pos: ", seed_screen_pos)
	
	# Create click event on seed
	var click_event = InputEventMouseButton.new()
	click_event.button_index = MOUSE_BUTTON_LEFT
	click_event.pressed = true
	click_event.position = seed_screen_pos
	main_scene._input(click_event)
	
	await get_tree().create_timer(0.5).timeout
	
	# Now click adjacent to grow root (down-left)
	var adjacent_pos = Vector2i(seed_pos.x - 1, seed_pos.y + 1)  # Underground, should grow root
	var adjacent_screen_pos = Vector2(
		adjacent_pos.x * main_scene.TILE_SIZE + main_scene.TILE_SIZE / 2,
		adjacent_pos.y * main_scene.TILE_SIZE + main_scene.TILE_SIZE / 2
	)
	
	print("  Clicking adjacent at: ", adjacent_pos, " screen: ", adjacent_screen_pos)
	
	click_event = InputEventMouseButton.new()
	click_event.button_index = MOUSE_BUTTON_LEFT
	click_event.pressed = true
	click_event.position = adjacent_screen_pos
	main_scene._input(click_event)
	
	await get_tree().create_timer(0.5).timeout
	
	# Check if tile was created
	if main_scene.grid.size() > 1:
		test_results.append({"name": "Tile placement", "passed": true, "reason": "New tile created"})
		print("  SUCCESS: Grid size now ", main_scene.grid.size())
	else:
		test_results.append({"name": "Tile placement", "passed": false, "reason": "No new tile created"})
		print("  FAILED: Grid size still ", main_scene.grid.size())

func test_day_timer():
	print("\nTEST 3: Day Timer (Speed Up)")
	
	var initial_day = main_scene.day
	print("  Initial day: ", initial_day)
	
	# Speed up time - call advance_day directly
	for i in range(5):
		main_scene.advance_day()
		await get_tree().create_timer(0.2).timeout
	
	var final_day = main_scene.day
	print("  Final day: ", final_day)
	
	if final_day > initial_day:
		test_results.append({"name": "Day timer", "passed": true, "reason": "Day advanced from " + str(initial_day) + " to " + str(final_day)})
	else:
		test_results.append({"name": "Day timer", "passed": false, "reason": "Day did not advance"})

func test_events():
	print("\nTEST 4: Events")
	
	# We should be at day 5+ now
	print("  Current day: ", main_scene.day)
	print("  Water before: ", main_scene.water)
	
	# Force day 5 if not already
	if main_scene.day < 5:
		main_scene.day = 5
		main_scene.check_events()
	
	await get_tree().create_timer(0.5).timeout
	
	print("  Water after: ", main_scene.water)
	print("  Event label: ", main_scene.event_label.text)
	
	if "Rain" in main_scene.event_label.text or main_scene.water > 20:
		test_results.append({"name": "Events", "passed": true, "reason": "Rain event triggered"})
	else:
		test_results.append({"name": "Events", "passed": false, "reason": "No event detected"})

func print_results():
	print("\n" + "=".repeat(50))
	print("TEST RESULTS SUMMARY")
	print("=".repeat(50))
	
	var passed = 0
	var failed = 0
	
	for result in test_results:
		var status = "✓ PASS" if result.passed else "✗ FAIL"
		print(status + ": " + result.name)
		print("  Reason: " + result.reason)
		if result.passed:
			passed += 1
		else:
			failed += 1
	
	print("=".repeat(50))
	print("TOTAL: " + str(passed) + " passed, " + str(failed) + " failed")
	print("=".repeat(50) + "\n")
	
	# Save results to file
	var file = FileAccess.open("res://test_results.txt", FileAccess.WRITE)
	file.store_string("AUTOMATED TEST RESULTS\n\n")
	for result in test_results:
		var status = "PASS" if result.passed else "FAIL"
		file.store_line(status + ": " + result.name)
		file.store_line("  Reason: " + result.reason + "\n")
	file.store_line("Total: " + str(passed) + " passed, " + str(failed) + " failed")
	file.close()
	
	print("Results saved to test_results.txt")
