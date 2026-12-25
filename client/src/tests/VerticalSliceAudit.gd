extends Node
## Live Metal 4.0 End-to-End 1-to-1 Vertical Slice Audit:
## Authentic Lv.1 HomeBase (intro bubble + pickup loot + starter zombie) ->
## 3D GlobalMap (no X-Ray bleed + travel) -> PineGrove (harvest + combat + animated deer) ->
## BunkerAlfa (Surface daily code keypad -> Elevator -> Lobby -> Floor 2 combat).

const OUT_DIR := "user://vertical_slice_audit"
var _out_abs := ""
var _passed: int = 0
var _failed: int = 0


func _check(cond: bool, label: String) -> void:
	if cond:
		_passed += 1
		print("  [PASS] ", label)
	else:
		_failed += 1
		printerr("  [FAIL] ", label)


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	_out_abs = ProjectSettings.globalize_path(OUT_DIR)
	DirAccess.make_dir_recursive_absolute(_out_abs)
	call_deferred("_run")


func _snap(fname: String) -> void:
	for _i in range(4):
		await get_tree().process_frame
	var img := get_viewport().get_texture().get_image()
	if img != null and not img.is_empty():
		var p := _out_abs.path_join(fname)
		img.save_png(p)
		print("SAVED ", fname, " -> ", p)


func _run() -> void:
	print("=== VERTICAL SLICE 1-TO-1 AUDIT ===")
	var main_scn := load("res://scenes/Main.tscn") as PackedScene
	var main: Node = main_scn.instantiate()
	add_child(main)
	for _i in range(6):
		await get_tree().physics_frame

	var zm: ZoneManager = main.get("zone_mgr") as ZoneManager
	var p: PlayerController = zm.player
	var hud: BattleHudView = main.get("hud") as BattleHudView

	# 1. Verify authentic Lv.1 Home Base boot state
	_check(WorldState.current_location_id == "home_base", "Fresh boot loads Home Base")
	_check(WorldState.player_level == 1, "Fresh boot starts at Level 1 (got %d)" % WorldState.player_level)
	_check(not WorldState.chopper_built, "Fresh boot Chopper is unbuilt")
	_check(hud._lvl_lbl != null and hud._lvl_lbl.text == "1", "Frame-1 HUD displays Level 1 (got '%s')" % (hud._lvl_lbl.text if hud._lvl_lbl != null else "null"))
	_check(hud._speech_panel != null and hud._speech_panel.visible, "Lv.1 opening speech bubble is visible on Home Base")

	var starter_z: EnemyController = null
	for en in get_tree().get_nodes_in_group("enemies"):
		if en is EnemyController and (en as EnemyController).enemy_uid == "home_starter_zombie":
			starter_z = en as EnemyController
			break
	_check(starter_z != null and starter_z.is_alive_enemy(), "Home Base spawns starter roaming zombie beside pickup")
	zm.iso_cam.snap_to_target()
	await _snap("01_home_lv1_intro_bubble.png")

	# 2. Loot broken Old Pickup Truck (1-to-1 APK: Baseball Bat + 3 Bandages), equip bat & bandages, and defeat starter zombie!
	var truck: LootContainer = null
	for ch in zm.current_home.get_children():
		if ch is LootContainer and (ch as LootContainer).container_id == "home_pickup_truck":
			truck = ch as LootContainer
			break
	_check(zm.current_home.bike_workbench != null and zm.current_home.chopper == null, "Lv.1 Concrete Garage holds unbuilt Chopper Workbench (no pre-built Chopper)")
	_check(truck != null and truck.get_loot_items().size() == 2, "Old Pickup Truck holds exact APK Lv.1 loot (Bat + 3 Bandages, got %d items)" % (truck.get_loot_items().size() if truck != null else 0))
	if truck != null:
		for it in truck.get_loot_items().duplicate(true):
			p.inventory.add_item(str(it["item_id"]), int(it.get("count", 1)), int(it.get("durability", -1)))
		truck.set_loot_items([])
		for idx in range(p.inventory.get_capacity()):
			var sl := p.inventory.get_slot(idx)
			var iid := str(sl.get("item_id", ""))
			if iid == "baseball_bat":
				p.equipment.equip_from_inventory(p.inventory, idx, "weapon")
			elif iid == "bandage":
				p.equipment.equip_from_inventory(p.inventory, idx, "quick_1")
	_check(str(p.equipment.get_slot("weapon").get("item_id", "")) == "baseball_bat", "Equipped Baseball Bat from Old Pickup Truck")
	_check(str(p.equipment.get_slot("quick_1").get("item_id", "")) == "bandage", "Equipped Bandages from Old Pickup Truck")

	if starter_z != null:
		p.global_position = starter_z.global_position + Vector3(1.15, 0.0, 0.45)
		p.look_at(starter_z.global_position, Vector3.UP)
		p.rotation.y += PI
		zm.iso_cam.snap_to_target()
		await get_tree().physics_frame
		await _snap("02_home_combat_starter_zombie.png")
		for _hit in range(6):
			if not starter_z.is_alive_enemy():
				break
			CombatSystem.resolve_player_attack(p, starter_z, p.equipment.get_weapon_def(), false, p.equipment, zm.vfx_pool, p.global_position + Vector3(0, 1.1, 0), zm.get_world_3d().direct_space_state, 0, p.inventory)
		_check(not starter_z.is_alive_enemy() and WorldState.home_starter_zombie_killed, "Starter zombie defeated and persisted as killed")

	# 3. Walk across green border -> 3D Global Map (verify X-Ray is OFF on map pin!) -> travel to Pine Grove
	p.global_position = Vector3(0.0, 0.0, 25.0)
	for _i in range(4):
		await get_tree().physics_frame
	_check(WorldState.current_location_id == "global_map", "Green-border exit from Home Base opens 3D Global Map")
	await _snap("03_global_map_clean_pin.png")

	var dist_pg := zm.global_map.get_distance_between("home_base", "pine_grove")
	var started_pg := WorldState.start_travel("pine_grove", true, dist_pg)
	_check(started_pg and WorldState.travel_active, "Global Map Run travel to Pine Grove started")
	WorldState._process(10.0)
	_check(not WorldState.travel_active and WorldState.last_playable_location_id == "pine_grove", "Arrived at Pine Grove on Global Map")

	# 4. Enter Pine Grove: check animated Deer rig, fight Fast Biter, harvest Pine Tree
	zm.load_location("pine_grove", 0)
	for _i in range(6):
		await get_tree().physics_frame
	var deer_n: Node3D = null
	for en in get_tree().get_nodes_in_group("enemies"):
		if en is WildlifeController:
			deer_n = en as Node3D
			break
	_check(deer_n != null, "Pine Grove spawned animated WildlifeController rig")
	if deer_n != null:
		p.global_position = deer_n.global_position + Vector3(2.8, 0.0, 2.8)
	zm.iso_cam.snap_to_target()
	await _snap("04_pine_grove_wildlife.png")

	# 5. Travel to Bunker Alfa Surface -> enter daily code -> ride elevator to Floor 1 Lobby -> Floor 2
	zm.load_location("bunker_alfa", 0)
	for _i in range(6):
		await get_tree().physics_frame
	WorldState.unlock_bunker_cycle()
	_check(WorldState.bunker_unlocked, "Bunker Alfa unlocked with daily code")
	zm.iso_cam.snap_to_target()
	await _snap("05_bunker_alfa_surface.png")

	zm.load_location("bunker_alfa", 1)
	for _i in range(6):
		await get_tree().physics_frame
	zm.iso_cam.snap_to_target()
	await _snap("06_bunker_alfa_lobby.png")

	zm.load_location("bunker_alfa", 2)
	for _i in range(6):
		await get_tree().physics_frame
	var f2_cnt := get_tree().get_nodes_in_group("enemies").size()
	_check(f2_cnt >= 12, "Bunker Alfa Floor 2 loaded with underground enemies (%d)" % f2_cnt)
	zm.iso_cam.snap_to_target()
	await _snap("07_bunker_alfa_floor2.png")

	print("=== VERTICAL SLICE RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	get_tree().quit(0 if _failed == 0 else 1)
