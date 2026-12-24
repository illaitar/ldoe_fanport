extends Node
## Comprehensive visual + functional audit for all 8 Nikita playtest bug fixes.

const OUT_DIR := "user://playtest_fixes_audit"
var _out_abs := ""


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	_out_abs = ProjectSettings.globalize_path(OUT_DIR)
	DirAccess.make_dir_recursive_absolute(_out_abs)
	call_deferred("_run")


func _snap(fname: String) -> void:
	for _i in range(6):
		await get_tree().process_frame
	RenderingServer.force_draw(false)
	await RenderingServer.frame_post_draw
	var img := get_viewport().get_texture().get_image()
	if img != null and not img.is_empty():
		var p := _out_abs.path_join(fname)
		img.save_png(p)
		print("SAVED ", fname, " -> ", p)


func _run() -> void:
	var main_scn := load("res://scenes/Main.tscn") as PackedScene
	var main: Node = main_scn.instantiate()
	add_child(main)
	for _i in range(8):
		await get_tree().process_frame

	var zm: ZoneManager = main.get("zone_mgr") as ZoneManager
	var p: PlayerController = zm.player

	# === BUG 1 + NEW BUG 2 FUNCTIONAL TEST ===
	# (A) With ONLY 1 wood_log in inventory (9 empty slots), picking grass MUST SUCCEED and add plant_fiber!
	# (B) With ALL slots full of stone x20, auto-mode MUST stop cleanly without infinite grass loop!
	zm.load_location("pine_grove", 0)
	for _i in range(6):
		await get_tree().physics_frame
	for en in get_tree().get_nodes_in_group("enemies"):
		if is_instance_valid(en):
			en.queue_free()
	await get_tree().process_frame

	for si in range(p.inventory.get_capacity()):
		p.inventory.set_slot(si, {})
	p.inventory.set_slot(0, {"item_id": "wood_log", "count": 1, "durability": 0})
	var fiber_nodes: Array[Node3D] = []
	for ch in zm.active_zone.get_children():
		if ch is HarvestableNode and (ch as HarvestableNode).resource_kind == "fiber":
			fiber_nodes.append(ch as Node3D)
	assert(fiber_nodes.size() >= 2, "Expected at least 2 fiber nodes in pine_grove")
	var f0 := fiber_nodes[0] as HarvestableNode
	var can_add_fiber := p.inventory.can_add_item(f0.yield_item, 1)
	var hit_ok := f0.apply_hit(p)
	var got_fiber := p.inventory.count_item("plant_fiber")
	print("NEW_BUG2_GRASS_EMPTY_INV: yield=%s can_add=%s hit_ok=%s plant_fiber_count=%d" % [f0.yield_item, str(can_add_fiber), str(hit_ok), got_fiber])
	assert(can_add_fiber and hit_ok and got_fiber > 0, "Grass harvesting with empty slots must add plant_fiber!")

	# Now fill ALL slots with stone x20 and verify auto-mode stops immediately!
	for si in range(p.inventory.get_capacity()):
		p.inventory.set_slot(si, {"item_id": "stone", "count": 20, "durability": 0})
	var f1 := fiber_nodes[1]
	p.global_position = f1.global_position + Vector3(0.9, 0.0, 0.0)
	p.set_auto_mode(true)
	for _f in range(30):
		await get_tree().physics_frame
	var auto_stopped := not p.is_auto_mode
	var not_harvesting := (p.state != PlayerController.State.HARVEST)
	print("BUG1_AUTO_FULL_INV: auto_stopped=%s not_harvesting=%s state=%d" % [str(auto_stopped), str(not_harvesting), int(p.state)])
	assert(auto_stopped and not_harvesting, "Auto-mode must stop cleanly when inventory is full!")

	# === NEW BUG 1 SCREENSHOT: 1-to-1 Bike Assembly Menu (Unbuilt Chopper CollectionPanel) ===
	zm.load_location("home_base", 0)
	for _i in range(6):
		await get_tree().physics_frame
	WorldState.chopper_built = false
	WorldState.chopper_parts = {"chopper_wheel": 1, "chopper_fork": 0, "chopper_gastank": 0, "engine_parts": 3}
	for si in range(p.inventory.get_capacity()):
		p.inventory.set_slot(si, {})
	p.inventory.add_item("chopper_wheel", 1)
	p.inventory.add_item("chopper_fork", 1)
	p.inventory.add_item("engine_parts", 4)
	p.inventory.add_item("wood_log", 12)
	p.inventory.add_item("stone", 8)
	p.inventory.add_item("plant_fiber", 6)
	var duv: DeathAndUtilityViews = main.get("util_views") as DeathAndUtilityViews
	duv.open_chopper(p.inventory)
	await _snap("fix_08_bike_assembly_menu.png")
	duv.close_utility()

	# === NEW BUG 3 SCREENSHOT: 1-to-1 Skill Selection Screen (Real APK PerksDialog) ===
	WorldState.coins = 25
	if WorldState.perks != null:
		WorldState.perks.pending_perk_points = 2
		WorldState.perks.perk_ranks["bruiser"] = 1
		var pv: PerkModalView = main.get("perk_view") as PerkModalView
		var sample_choices: Array[Dictionary] = [
			WorldState.perks.get_perk_def("bruiser"),
			WorldState.perks.get_perk_def("sprint"),
			WorldState.perks.get_perk_def("burglar"),
		]
		sample_choices[0]["current_rank"] = 1; sample_choices[0]["next_rank"] = 2
		sample_choices[1]["current_rank"] = 0; sample_choices[1]["next_rank"] = 1
		sample_choices[2]["current_rank"] = 0; sample_choices[2]["next_rank"] = 1
		pv.open_for(WorldState.perks, sample_choices)
		await _snap("fix_09_skill_selection_perks.png")
		pv.close_modal()

	# === BUG 2 & 3 SCREENSHOTS: 1-to-1 Global Map (Home + North Factory/Pine Wood + GoTo Factory) ===
	WorldState.last_playable_location_id = "home_base"
	WorldState.energy = float(WorldState.MAX_ENERGY)
	zm.load_location("global_map", 0)
	for _i in range(8):
		await get_tree().physics_frame
	await _snap("fix_01_global_map_home.png")

	# Pan north to frame Factory, Pine Forest, Gas Station, Pine Wood, Port, Bunker Bravo, Islands
	zm.global_map._cam_target = Vector3(-9.5, 0.0, 14.0)
	zm.global_map._cam_dist = 27.5
	zm.global_map._update_camera_transform()
	await _snap("fix_02_global_map_north_factory_pine.png")

	# Open GoToDialogNew on Factory
	main.map_view.open_location_dialog("factory")
	await _snap("fix_03_global_map_goto_factory.png")
	main.map_view.close_location_dialog()

	# === BUG 4 SCREENSHOTS: Bunker Alfa Surface (Entry + Elevator close-up, ZERO yellow glow!) ===
	WorldState.bunker_unlocked = false
	zm.load_location("bunker_alfa", 0)
	for _i in range(6):
		await get_tree().physics_frame
	p.health.reset(100)
	zm.iso_cam.snap_to_target()
	await _snap("fix_04a_bunker_surface_spawn.png")
	p.global_position = Vector3(-1.5, 0.0, 1.5)
	p.rotation_degrees.y = 45.0
	zm.iso_cam.snap_to_target()
	await get_tree().physics_frame
	await _snap("fix_04b_bunker_surface_elevator.png")

	# === BUG 4 & 5 SCREENSHOT: Bunker Alfa Lobby (player on open tiled lobby floor in front of VendingMachine!) ===
	WorldState.bunker_unlocked = true
	zm.load_location("bunker_alfa", 1)
	for _i in range(6):
		await get_tree().physics_frame
	p.global_position = Vector3(7.85, 0.0, -5.85)
	p.rotation_degrees.y = -95.0
	zm.iso_cam.snap_to_target()
	for _i in range(4):
		await get_tree().physics_frame
	await _snap("fix_05_bunker_lobby_vending_aligned.png")

	# === BUG 5 SCREENSHOT: Bunker Alfa Floor 2 Washing Machine aligned cyan ring + minimap ===
	zm.load_location("bunker_alfa", 2)
	for _i in range(6):
		await get_tree().physics_frame
	p.global_position = Vector3(-12.75, 0.0, 34.45)
	p.rotation_degrees.y = -45.0
	zm.iso_cam.snap_to_target()
	for _i in range(4):
		await get_tree().physics_frame
	await _snap("fix_06_bunker_f2_laundry_aligned.png")

	# === BUG 5 SCREENSHOT: Police Station Lockers (roof peeled cleanly + aligned cyan ring!) ===
	zm.load_location("police_station", 0)
	for _i in range(6):
		await get_tree().physics_frame
	# Stand cleanly in front of PD Lockers (12.5, 9.2) & (14.5, 9.2) so pd_locker_0 gets focus!
	p.global_position = Vector3(13.1, 0.0, 8.1)
	p.rotation_degrees.y = -25.0
	zm.iso_cam.snap_to_target()
	for _i in range(6):
		await get_tree().physics_frame
	await _snap("fix_07_police_station_lockers_aligned.png")

	print("PLAYTEST_FIXES_AUDIT_COMPLETE")
	get_tree().quit(0)
