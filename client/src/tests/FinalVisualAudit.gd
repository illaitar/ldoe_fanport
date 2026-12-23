extends Node
## Live Metal 4.0 Visual Proof Audit across all 9+6 Nikita playtest fixes, 1-to-1 APK UI prefabs, and Wave-2 Endgame zones.

const OUT_DIR := "user://final_audit"
var _out_abs := ""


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
	var main_scn := load("res://scenes/Main.tscn") as PackedScene
	var main: Node = main_scn.instantiate()
	add_child(main)
	for _i in range(8):
		await get_tree().process_frame

	var zm: ZoneManager = main.get("zone_mgr") as ZoneManager
	var p: PlayerController = zm.player
	# 0. Authentic 1-to-1 Lv.1 Home Base Start (right on fresh Main.tscn boot, next to Old Pickup Truck!)
	for _i in range(6):
		await get_tree().physics_frame
	zm.iso_cam.snap_to_target()
	await _snap("00_authentic_lv1_start.png")

	# 0a. Authentic 1-to-1 Lv.1 Ruined Starter House (same angle as 41_inspect_house.png!)
	p.global_position = Vector3(-1.1, 0.0, 0.6)
	p.rotation_degrees.y = 180.0
	zm.iso_cam.snap_to_target()
	await get_tree().physics_frame
	await _snap("00b_home_lv1_house.png")

	# 0a2. Authentic 1-to-1 Lv.1 Concrete Garage + Berry Bush + Broken Stone Wall (same angle as 25_after_berries.png!)
	p.global_position = Vector3(5.6, 0.0, 2.2)
	p.rotation_degrees.y = 180.0
	zm.iso_cam.snap_to_target()
	await get_tree().physics_frame
	await _snap("00c_home_lv1_garage.png")

	# 0b. Authentic 1-to-1 Inventory Screen (Lv.1 starter outfit + 3D Survivor + SKILLS button!)
	main.inv_view.open_for(p)
	await _snap("13_inventory_1to1.png")
	main.inv_view.close_dialog()

	WorldState.bunker_unlocked = true
	WorldState.player_level = 18
	WorldState.chopper_built = true
	WorldState.chopper_fuel = 200.0
	WorldState.create_bunker_starter_inventory(p.inventory, p.equipment)
	p.inventory.set_capacity(25)
	p.inventory.add_item("wood_log", 20)
	p.inventory.add_item("raw_meat", 10)
	p.inventory.add_item("gasoline", 5)
	p.inventory.add_item("transistor", 6)
	p.inventory.add_item("sulphuric_acid", 2)
	p.inventory.add_item("air_filter", 2)
	p.inventory.add_item("infected_box", 1)

	# 1. Home Base Fixed: verify Radio collider inside back room (-1,-4) + assembled Chopper outside Concrete Garage!
	zm.load_location("home_base", 0)
	for _i in range(6):
		await get_tree().physics_frame
	# Walk player toward Radio at (-1, -4) -> world (-1.0, 0.16, -7.0) and verify Radio collider blocks passing through!
	p.global_position = Vector3(-1.0, 0.16, -5.4)
	p.rotation_degrees.y = 180.0
	zm.iso_cam.snap_to_target()
	await get_tree().physics_frame
	await get_tree().physics_frame
	for _step in range(25):
		p.velocity = Vector3(0.0, 0.0, -4.5)
		p.move_and_slide()
	print("RADIO_COLLIDER_TEST: player_z=%.2f (radio_center_z=-7.00, blocked=%s)" % [p.global_position.z, str(p.global_position.z > -6.65)])
	print("TARGET_RING_TEST: visible=%s y=%.2f nearest=%s" % [str(zm.target_ring.visible), zm.target_ring.global_position.y, str(p.nearest_interactable.display_name if p.nearest_interactable != null else "NONE")])
	p.global_position = Vector3(5.0, 0.0, 4.2)
	zm.iso_cam.snap_to_target()
	await get_tree().physics_frame
	await _snap("01_home_base_fixed.png")

	# 2. 1-to-1 APK DeathDialog (clean, zero overlapping buttons, zero raw I2 keys!)
	WorldState.last_death_had_corpse = true
	WorldState.last_death_loc_name = "Бункер «Альфа»"
	main.util_views.show_death()
	await _snap("02_death_dialog_1to1.png")
	main.util_views._death_root.visible = false
	InputHub.set_gameplay_blocked(false)

	# 3. 1-to-1 APK ConversionPanel (Campfire / Smeltery with fuel + material cells!)
	WorldState.home_workbenches["campfire"] = {
		"in_id": "raw_meat", "out_id": "steak", "out_per": 1, "dur": 4.5, "progress": 2.2,
		"queued": 4, "ready": 2, "needs_fuel": true, "fuel_sec": 15.0,
		"fuel_stack_id": "wood_log", "fuel_stack_count": 3, "fuel_unit_sec": 20.0,
	}
	main.util_views.open_workbench("campfire", p.inventory)
	await _snap("03_workbench_conversion_1to1.png")
	main.util_views.close_utility()

	# 4. 1-to-1 APK RadioDialog
	main.util_views.open_radio()
	await _snap("04_radio_dialog_1to1.png")
	main.util_views.close_utility()

	# 5. 1-to-1 APK TransportPanel (Chopper)
	main.util_views.open_chopper(p.inventory)
	await _snap("05_chopper_transport_1to1.png")
	main.util_views.close_utility()

	# 6. 1-to-1 APK RecyclingPanel
	var fsys: BaseFurnitureSystem = zm.current_home.furniture_sys
	var rec_fid := ""
	for cand in [Vector2i(-1, -2), Vector2i(-1, -3), Vector2i(-2, -3), Vector2i(1, -1), Vector2i(2, -1)]:
		if fsys.can_place_furniture("recycler", cand.x, cand.y, WorldState.home_tiles):
			rec_fid = fsys.place_furniture("recycler", cand.x, cand.y, 0, WorldState.home_tiles)
			break
	if not rec_fid.is_empty():
		var tidx := -1
		for ii in range(p.inventory.get_capacity()):
			if str(p.inventory.get_slot(ii).get("item_id", "")) == "transistor":
				tidx = ii; break
		if tidx >= 0:
			fsys.recycler_insert_item(rec_fid, p.inventory, tidx)
		main.base_views.open_recycler(fsys, rec_fid, p.inventory)
		await _snap("06_recycler_1to1.png")
		main.base_views.close_all()

	# 7. CraftDialogNew with fixed bottom tabs (centered 20x20 icons, zero overlap!)
	main.craft_view.open_for(p)
	await _snap("07_craft_tabs_fixed.png")
	main.craft_view.close_dialog()

	# 8. Bunker Alfa Floor 3 Gas Valve (orange LightEffectAdd blob 100% GONE!)
	zm.load_location("bunker_alfa", 3)
	for _i in range(6):
		await get_tree().physics_frame
	# Find the gas valve / gas room node in Bunker Alfa Floor 3
	var gas_pos := Vector3(-11.0, 0.0, 48.0)
	for ic_n in get_tree().get_nodes_in_group("interactables"):
		if ic_n is InteractableComp and "gas" in (ic_n as InteractableComp).interact_id.to_lower():
			gas_pos = (ic_n as InteractableComp).global_position + Vector3(1.5, 0.0, 1.5)
			break
	p.global_position = Vector3(gas_pos.x, 0.0, gas_pos.z)
	zm.iso_cam.snap_to_target()
	await _snap("08_bunker_f3_gas_fixed.png")

	# 9. Bunker Alfa Floor 2: restored containers + 31m camera + 1-to-1 white world-space Search Progress Bar!
	zm.load_location("bunker_alfa", 2)
	for _i in range(6):
		await get_tree().physics_frame
	var chest_cnt := 0
	var first_chest_pos: Vector3 = p.global_position
	for ic_n in get_tree().get_nodes_in_group("interactables"):
		if ic_n is InteractableComp and (ic_n as InteractableComp).interact_kind == "chest":
			chest_cnt += 1
			if chest_cnt == 1:
				first_chest_pos = (ic_n as InteractableComp).global_position
	print("BUNKER_F2_CONTAINERS:", chest_cnt)
	p.global_position = Vector3(first_chest_pos.x + 1.0, 0.0, first_chest_pos.z + 1.0)
	zm.iso_cam.snap_to_target()
	EventBus.search_progress_changed.emit(true, 0.62, p.global_position)
	await _snap("09_bunker_f2_search_bar.png")
	EventBus.search_progress_changed.emit(false, 0.0, Vector3.ZERO)

	# 10. Pine Grove: Mushrooms + Shotgun 5-pellet cone blast + Gradient_TwoWays amber toast (ZERO border!)
	zm.load_location("pine_grove", 0)
	for _i in range(6):
		await get_tree().physics_frame
	# Equip Shotgun and find a mushroom node
	p.equipment.set_slot("weapon", {"item_id": "shotgun", "count": 1, "durability": 50})
	p._on_equipment_changed()
	for ch in zm.active_zone.get_children():
		if ch is HarvestableNode and (ch as HarvestableNode).resource_kind == "mushroom":
			p.global_position = ch.global_position + Vector3(1.8, 0.0, 1.8)
			break
	p.rotation_degrees.y = -45.0
	zm.iso_cam.snap_to_target()
	var muz: Vector3 = p.global_position + Vector3(0.0, 1.15, 0.0)
	zm.vfx_pool.spawn_shotgun_blast(muz, Vector3(-1.0, 0.0, -1.0).normalized(), 6.0)
	EventBus.toast_requested.emit("Найден гриб! Дробовик готов к бою.")
	await _snap("10_pine_mushrooms_shotgun.png")

	# 11. Wave-2 Bunker Bravo Floor 2 (APK 3D scene + Radiation HUD)
	zm.load_location("bunker_bravo", 2)
	for _i in range(6):
		await get_tree().physics_frame
	zm.iso_cam.snap_to_target()
	await _snap("11_bunker_bravo_f2.png")

	# 12. Wave-2 Genesis Lab (515 APK meshes!) + Global Map 1-to-1
	zm.load_location("genesis_lab", 0)
	for _i in range(6):
		await get_tree().physics_frame
	zm.iso_cam.snap_to_target()
	await _snap("12_genesis_lab.png")

	zm.load_location("global_map", 0)
	for _i in range(8):
		await get_tree().physics_frame
	await _snap("14_global_map_1to1.png")

	print("FINAL_VISUAL_AUDIT_DONE:", _out_abs)
	get_tree().quit(0)
