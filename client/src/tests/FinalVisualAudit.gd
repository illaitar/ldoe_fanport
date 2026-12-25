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
	if main.hud != null and main.hud._speech_panel != null:
		main.hud._speech_panel.visible = false
		main.hud._speech_timer = 0.0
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
	p.health.reset(100)
	p.current_enemy_target = null
	EventBus.attack_target_changed.emit(null)
	if main.hud != null:
		main.hud._dmg_vignette_alpha = 0.0
		if main.hud._dmg_vignette != null:
			main.hud._dmg_vignette.color.a = 0.0
	zm.iso_cam.snap_to_target()
	await get_tree().physics_frame
	await _snap("01_home_base_fixed.png")

	# 2. 1-to-1 APK DeathDialog (clean, zero HUD/speech bleed, survivor lying dead!)
	WorldState.last_death_had_corpse = true
	WorldState.last_death_loc_name = "Бункер «Альфа»"
	p.health.hp = 0
	p.state = PlayerController.State.DEAD
	if zm.target_ring != null:
		zm.target_ring.hide_ring()
	if p.anim_player != null and p.anim_player.has_animation("death"):
		p.anim_player.play("death")
		p.anim_player.advance(1.5)
	main.util_views.show_death()
	await _snap("02_death_dialog_1to1.png")
	main.util_views._death_root.visible = false
	InputHub.set_gameplay_blocked(false)
	p.health.reset(100)
	p.state = PlayerController.State.IDLE
	if p.anim_player != null and p.anim_player.has_animation("rifle_idle"):
		p.anim_player.play("rifle_idle")
		p.anim_player.advance(0.1)
	elif p.anim_player != null and p.anim_player.has_animation("idle"):
		p.anim_player.play("idle")
		p.anim_player.advance(0.1)

	# 3. 1-to-1 APK ConversionPanel (Campfire with fuel + Woodworking Bench without fuel + RecipesDialog!)
	WorldState.home_workbenches["campfire"] = {
		"in_id": "raw_meat", "in_per": 1, "out_id": "steak", "out_per": 1, "dur": 4.5, "progress": 2.2,
		"queued": 4, "ready": 2, "needs_fuel": true, "fuel_sec": 15.0,
		"fuel_stack_id": "wood_log", "fuel_stack_count": 3, "fuel_unit_sec": 20.0,
	}
	main.util_views.open_workbench("campfire", p.inventory)
	await _snap("03_workbench_conversion_1to1.png")
	main.util_views.close_utility()

	WorldState.home_workbenches["wood_workbench"] = {
		"in_id": "wood_log", "in_per": 1, "out_id": "pine_plank", "out_per": 1, "dur": 4.0, "progress": 2.1,
		"queued": 12, "ready": 4, "needs_fuel": false,
	}
	main.util_views.open_workbench("wood_workbench", p.inventory)
	await _snap("03b_woodworking_bench_1to1.png")
	main.util_views._toggle_conv_recipes_modal(true)
	await _snap("03c_woodworking_recipes_1to1.png")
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

	# 7. Rebuilt 1-to-1 APK CraftDialogNew (7-col RecipeCell grid, CraftFilterButton icons, ParametersPanel stats, interactive SliderCount!)
	main.craft_view.open_for(p)
	main.craft_view.set_craft_count_for_test(2)
	await _snap("07_craft_tabs_fixed.png")
	main.craft_view.close_dialog()

	# 7b. Rebuilt 1-to-1 APK NewTrophyRoadDialog (Horizontal 9-chapter Survivor's Path + 4-chapter Settlement tabs!)
	if WorldState.survivors_path != null:
		WorldState.survivors_path.on_event("harvest", "wood_log", 10)
	main.prog_views.open_survivors_path(WorldState.survivors_path, p.inventory)
	await _snap("15_survivors_path_1to1.png")
	main.prog_views.select_trophy_road_section("settlement")
	await _snap("15b_survivors_path_settlement.png")
	main.prog_views.close_all()

	# 8. Bunker Alfa Floor 3 Gas Valve (murky translucent BunkerWater + standing survivor cleanly on catwalk!)
	zm.load_location("bunker_alfa", 3)
	for _i in range(6):
		await get_tree().physics_frame
	p.health.reset(100)
	if main.hud != null:
		main.hud._dmg_vignette_alpha = 0.0
		if main.hud._dmg_vignette != null:
			main.hud._dmg_vignette.color.a = 0.0
	p.global_position = Vector3(-34.6, 0.0, 10.6)
	p.rotation_degrees.y = -90.0
	if p.anim_player != null and p.anim_player.has_animation("rifle_idle"):
		p.anim_player.play("rifle_idle")
		p.anim_player.advance(0.05)
	zm.iso_cam.snap_to_target()
	await _snap("08_bunker_f3_gas_fixed.png")

	# 9. Bunker Alfa Floor 2: restored containers + 31m camera + 1-to-1 white world-space Search Progress Bar!
	zm.load_location("bunker_alfa", 2)
	if zm.current_bunker != null and zm.current_bunker.elevators != null:
		zm.current_bunker.elevators.cancel_active_sequence()
	InputHub.set_gameplay_blocked(false)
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
	# Stand cleanly on open bathroom tile directly in front of washing machine drum (never inside toilet partition!)
	p.global_position = Vector3(first_chest_pos.x + 1.15, 0.0, first_chest_pos.z - 0.35)
	p.rotation_degrees.y = -72.0
	if p.anim_player != null and p.anim_player.has_animation("rifle_idle"):
		p.anim_player.play("rifle_idle")
		p.anim_player.advance(0.05)
	zm.iso_cam.snap_to_target()
	EventBus.search_progress_changed.emit(true, 0.62, p.global_position)
	await _snap("09_bunker_f2_search_bar.png")
	EventBus.search_progress_changed.emit(false, 0.0, Vector3.ZERO)

	# 9b. Bunker Alfa Floor 2 Trap Corridor: uniform 3D APK Spikes + visible HUD + Underground Minimap walls!
	p.global_position = Vector3(-0.20, 0.0, 17.55)
	p.rotation_degrees.y = 0.0
	if zm.current_bunker != null and zm.current_bunker.fog != null:
		zm.current_bunker.fog.reveal_all()
		if zm.current_bunker.traps != null:
			zm.current_bunker.traps.sync_fog_visibility(zm.current_bunker.fog, p.global_position)
	zm.iso_cam.snap_to_target()
	await get_tree().physics_frame
	await _snap("09b_bunker_f2_spikes.png")

	# 9c. LootDialogView with Full Inventory in-dialog alert strip + slot counters (zero overlap!)
	var demo_chest := LootContainer.new()
	demo_chest.capacity = 25
	demo_chest.items = [
		{"item_id": "ak47", "count": 1, "durability": 100},
		{"item_id": "medkit", "count": 4},
		{"item_id": "iron_bar", "count": 12},
		{"item_id": "coupon_red", "count": 3},
	]
	zm.active_zone.add_child(demo_chest)
	var saved_slots: Array[Dictionary] = []
	for si in range(p.inventory.get_capacity()):
		saved_slots.append(p.inventory.get_slot(si).duplicate(true))
		if InventoryComp.is_slot_empty(p.inventory.get_slot(si)):
			p.inventory.set_slot(si, {"item_id": "stone", "count": 20})
	main.loot_view.open_for(p, demo_chest, "Армейский ящик")
	main.loot_view._take_from_loot(0)
	await _snap("09c_loot_full_inventory.png")
	main.loot_view.close_dialog()
	for si2 in range(saved_slots.size()):
		p.inventory.set_slot(si2, saved_slots[si2])
	demo_chest.queue_free()

	# 9d. Bunker Alfa Floor 2 Cargo Elevator OPEN + survivor inside cabin + 1-to-1 APK UI_LiftPanel radial wheel!
	if zm.current_bunker != null and zm.current_bunker.elevators != null:
		var be := zm.current_bunker.elevators
		WorldState.bunker_unlocked = true
		WorldState.bunker_reset_unix = int(Time.get_unix_time_from_system()) + 47 * 3600
		# Clear lobby/f2 nearby zombie aggro for clean elevator showcase
		for en_n in get_tree().get_nodes_in_group("enemies"):
			if en_n is EnemyController and (en_n as EnemyController).global_position.distance_to(be.get_cargo_hall_pos()) < 8.0:
				(en_n as Node).queue_free()
		be.set_cargo_door_open_immediate(false)
		p.global_position = be.get_cargo_hall_pos()
		p.rotation_degrees.y = 0.0
		p.play_scripted_anim("idle")
		zm.iso_cam.snap_to_target()
		await get_tree().physics_frame
		await _snap("09f_bunker_f2_elevator_closed.png")

		be.set_cargo_door_open_immediate(true)
		p.global_position = be.get_cargo_cabin_pos()
		p.rotation_degrees.y = 180.0
		p.play_scripted_anim("idle")
		zm.iso_cam.snap_to_target()
		main.lift_view.open_for_floor(2)
		for _lf in range(12):
			await get_tree().process_frame
		await _snap("09d_bunker_lift_radial.png")
		main.lift_view.close_dialog()

	# 9e. Bunker Alfa Lobby Hard Mode Security Protocol Terminal (official Russian APK text!)
	zm.load_location("bunker_alfa", 1)
	for _i in range(6):
		await get_tree().physics_frame
	WorldState.bunker_hard_mode = false
	main.term_view.open_hardmode()
	await _snap("09e_bunker_hardmode_terminal.png")
	main.term_view.close_dialog()

	# 9g. Bunker Alfa Surface KPP: Dead Military Soldier Corpse (static frozen death pose, military gear) + raised elevator
	zm.load_location("bunker_alfa", 0)
	for _i in range(6):
		await get_tree().physics_frame
	p.set_sneaking(false)
	p.global_position = Vector3(-2.6, 0.0, -12.6)
	p.rotation_degrees.y = -115.0
	p.play_scripted_anim("rifle_idle")
	zm.iso_cam.snap_to_target()
	await get_tree().physics_frame
	await _snap("09g_bunker_surface_soldier.png")

	# 10. Pine Grove: Mushrooms + Shotgun 5-pellet cone blast aligned with barrel + Gradient_TwoWays amber toast!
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
	EventBus.toast_requested.emit("Найден гриб! Дробовик готов к бою.")
	for _i in range(3):
		await get_tree().process_frame
	var shot_fwd: Vector3 = p.global_transform.basis.z.normalized()
	var muz: Vector3 = p.global_position + shot_fwd * 0.72 + Vector3(0.0, 1.32, 0.0)
	zm.vfx_pool.spawn_blood(p.global_position + shot_fwd * 2.3)
	zm.vfx_pool.spawn_shotgun_blast(muz, shot_fwd, 5.5)
	await get_tree().process_frame
	var img_shot := get_viewport().get_texture().get_image()
	if img_shot != null and not img_shot.is_empty():
		img_shot.save_png(_out_abs.path_join("10_pine_mushrooms_shotgun.png"))
		print("SAVED 10_pine_mushrooms_shotgun.png")

	# 10b. Standing upright Deer in Pine Grove (clear prior toasts & shotgun VFX, framed cleanly beside survivor!)
	main._clear_toasts()
	zm.vfx_pool.clear_all()
	var deer_demo := WildlifeController.new()
	zm.active_zone.add_child(deer_demo)
	deer_demo.setup("deer", "audit_upright_deer", p, zm.nav_grid, zm.vfx_pool, -1)
	deer_demo.global_position = p.global_position + Vector3(-2.4, 0.0, 1.4)
	deer_demo.rotation_degrees.y = 45.0
	p.rotation_degrees.y = -60.0
	for _i in range(6):
		await get_tree().physics_frame
	zm.iso_cam.snap_to_target()
	await _snap("10b_pine_deer_upright.png")

	# 11. Wave-2/3/4 Bunker Bravo Floor 2 (APK 3D scene + Unity 6 Emission + CBRN Armor + Tactical Backpack!)
	zm.load_location("bunker_bravo", 2)
	p.equipment.set_slot("head", {"item_id": "cbrn_helmet", "count": 1, "durability": 100})
	p.equipment.set_slot("torso", {"item_id": "cbrn_jacket", "count": 1, "durability": 100})
	p.equipment.set_slot("legs", {"item_id": "cbrn_pants", "count": 1, "durability": 100})
	p.equipment.set_slot("feet", {"item_id": "cbrn_boots", "count": 1, "durability": 100})
	p.equipment.set_slot("backpack", {"item_id": "tactical_backpack", "count": 1, "durability": 100})
	p._on_equipment_changed()
	p.global_position = Vector3(-16.2, 0.0, -15.4)
	p.rotation_degrees.y = -35.0
	for _i in range(6):
		await get_tree().physics_frame
	zm.iso_cam.snap_to_target()
	await _snap("11_bunker_bravo_f2.png")

	# 11b. Wave-4 Winter Fur Armor + Riot Zombie with Shield + Cone Telegraph on Winter Pine Forest!
	zm.load_location("winter_pine_forest", 0)
	for en_w in get_tree().get_nodes_in_group("enemies"):
		if en_w is Node:
			(en_w as Node).queue_free()
	p.health.reset(100)
	p.equipment.set_slot("head", {"item_id": "winter_hat", "count": 1, "durability": 100})
	p.equipment.set_slot("torso", {"item_id": "winter_jacket", "count": 1, "durability": 100})
	p.equipment.set_slot("legs", {"item_id": "winter_pants", "count": 1, "durability": 100})
	p.equipment.set_slot("feet", {"item_id": "winter_boots", "count": 1, "durability": 100})
	p.equipment.set_slot("backpack", {"item_id": "military_backpack", "count": 1, "durability": 100})
	p._on_equipment_changed()
	p.global_position = Vector3(2.0, 0.0, 2.0)
	p.play_scripted_anim("rifle_idle")
	var riot_pos := p.global_position + Vector3(2.8, 0.0, -2.0)
	for ch_w in zm.active_zone.get_children():
		if ch_w is Node3D and ch_w != p and (ch_w is HarvestableNode or "Tree" in ch_w.name or "Rock" in ch_w.name or "Pine" in ch_w.name):
			var wp3 := (ch_w as Node3D).global_position
			if wp3.distance_to(p.global_position) < 5.0 or wp3.distance_to(riot_pos) < 4.0:
				ch_w.queue_free()
	var riot_demo := EnemyController.new()
	zm.active_zone.add_child(riot_demo)
	riot_demo.setup("riot_zombie", "demo_riot", -1, p, zm.nav_grid, zm.vfx_pool, false)
	riot_demo.set_physics_process(false)
	riot_demo.global_position = riot_pos
	riot_demo.rotation_degrees.y = -48.0
	p.rotation_degrees.y = 128.0
	p.current_enemy_target = riot_demo
	EventBus.attack_target_changed.emit(riot_demo)
	zm.vfx_pool.spawn_cone_telegraph(riot_demo.global_position, (p.global_position - riot_demo.global_position).normalized(), 4.5, 24.0, 2.0, Color(0.92, 0.16, 0.12, 0.88))
	for _i in range(6):
		await get_tree().physics_frame
	zm.iso_cam.snap_to_target()
	await _snap("11b_winter_armor_riot_shield.png")

	# 12. Wave-2 Genesis Lab (515 APK meshes!) + Global Map 1-to-1
	zm.load_location("genesis_lab", 0)
	p.global_position = Vector3(3.2, 0.0, -14.2)
	p.rotation_degrees.y = -25.0
	for _i in range(6):
		await get_tree().physics_frame
	zm.iso_cam.snap_to_target()
	await _snap("12_genesis_lab.png")

	WorldState.last_playable_location_id = "home_base"
	zm.load_location("global_map", 0)
	for _i in range(8):
		await get_tree().physics_frame
	await _snap("14_global_map_1to1.png")

	# 14b. Global Map GoToDialogNew ("ВОЙТИ" at current location)
	main.map_view.open_location_dialog("home_base")
	for _i in range(4):
		await get_tree().physics_frame
	await _snap("14b_global_map_goto_enter.png")

	# 14c. Global Map GoToDialogNew ("ЕХАТЬ / БЕЖАТЬ / ИДТИ" to Pine Grove)
	main.map_view.open_location_dialog("pine_grove")
	for _i in range(4):
		await get_tree().physics_frame
	await _snap("14c_global_map_goto_travel.png")

	# Verify Enter button ACTUALLY triggers enter_location -> loads Home Base!
	main.map_view.open_location_dialog("home_base")
	for _i in range(2):
		await get_tree().physics_frame
	var enter_btn := UnityUiBuilder.get_button(main.map_view._goto_btn_enter)
	if enter_btn == null and main.map_view._goto_btn_enter != null:
		enter_btn = main.map_view._goto_btn_enter.get_node_or_null("_ClickCatcher") as BaseButton
	var enter_ok := false
	if enter_btn != null and main.map_view._goto_btn_enter.is_visible_in_tree():
		enter_btn.emit_signal("pressed")
		for _i in range(6):
			await get_tree().physics_frame
		enter_ok = (WorldState.current_location_id == "home_base")
	print("GLOBAL_MAP_ENTER_TEST: btn_exists=%s entered_home=%s cur_loc=%s" % [str(enter_btn != null), str(enter_ok), WorldState.current_location_id])

	print("FINAL_VISUAL_AUDIT_DONE:", _out_abs)
	get_tree().quit(0)
