extends Node
## Exhaustive 33-screen 1-to-1 UX Visual Audit capturing EVERY UX dialog and HUD in the game.

const OUT_DIR := "user://full_ux_audit"
var _out_abs := ""


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	_out_abs = ProjectSettings.globalize_path(OUT_DIR)
	DirAccess.make_dir_recursive_absolute(_out_abs)
	call_deferred("_run")


func _snap(fname: String) -> void:
	for _i in range(3):
		await get_tree().process_frame
	await RenderingServer.frame_post_draw
	var img := get_viewport().get_texture().get_image()
	if img != null and not img.is_empty():
		var p := _out_abs.path_join(fname)
		img.save_png(p)
		print("UX_SNAP ", fname)


func _run() -> void:
	var main_scn := load("res://scenes/Main.tscn") as PackedScene
	var main: Node = main_scn.instantiate()
	add_child(main)
	for _i in range(8):
		await get_tree().process_frame

	var zm: ZoneManager = main.get("zone_mgr") as ZoneManager
	var p: PlayerController = zm.player
	var duv: DeathAndUtilityViews = main.get("util_views") as DeathAndUtilityViews
	var bv: BaseAdvancedViews = main.get("base_views") as BaseAdvancedViews
	var dv: DogAndVehicleViews = main.get("dog_veh_views") as DogAndVehicleViews
	var plv: PortAndLabViews = main.get("port_lab_views") as PortAndLabViews
	var prgv: ProgressionViews = main.get("prog_views") as ProgressionViews
	var brv: BravoTerminalView = main.get("bravo_view") as BravoTerminalView

	zm.load_location("home_base", 0)
	for _i in range(6):
		await get_tree().physics_frame

	# Seed rich realistic survivor state & inventory for every screen
	WorldState.coins = 45
	WorldState.player_level = 18
	WorldState.bunker_specialist_rep = 145
	WorldState.police_wave_best = 12
	p.equipment.set_slot("weapon", {"item_id": "glock", "count": 1, "durability": 80})
	p.equipment.set_slot("head", {"item_id": "tactical_hat", "count": 1, "durability": 60})
	p.equipment.set_slot("torso", {"item_id": "tactical_jacket", "count": 1, "durability": 60})
	p.equipment.set_slot("legs", {"item_id": "tactical_pants", "count": 1, "durability": 60})
	p.equipment.set_slot("feet", {"item_id": "tactical_boots", "count": 1, "durability": 60})
	p.equipment.set_slot("backpack", {"item_id": "military_backpack", "count": 1, "durability": 0})
	p.inventory.set_capacity(InventoryComp.BASE_POCKET_SLOTS + p.equipment.get_bonus_slots())
	for si in range(p.inventory.get_capacity()):
		p.inventory.set_slot(si, {})
	for pair in [
		["wood_log", 18], ["stone", 15], ["pine_plank", 12], ["iron_bar", 10],
		["plant_fiber", 16], ["raw_meat", 6], ["gasoline", 4], ["medkit", 5],
		["glock", 1], ["ak47", 1], ["chopper_wheel", 1], ["chopper_fork", 1],
		["engine_parts", 5], ["coupon_green", 22], ["bunker_chevron", 4], ["dog_tag", 3],
		["floppy_disk", 1], ["police_badge_brown", 12], ["police_badge_green", 2],
		["rubber_parts", 6], ["wiring", 8], ["bolts", 10], ["duct_tape", 8],
	]:
		p.inventory.add_item(str(pair[0]), int(pair[1]))
	main.call("_clear_toasts")
	var hud_v: BattleHudView = main.get("hud") as BattleHudView
	if hud_v != null:
		if hud_v.get("_speech_panel") != null:
			(hud_v.get("_speech_panel") as Control).visible = false
			hud_v.set("_speech_timer", 0.0)
		hud_v.call("_refresh_all")

	# 1. Live HUD on Home Base
	await _snap("ux_01_hud_home.png")

	# 2. Inventory + 3D Survivor
	var inv_v: InventoryDialogView = main.get("inv_view") as InventoryDialogView
	inv_v.open_for(p)
	await _snap("ux_02_inventory.png")
	inv_v.close_dialog()

	# 3. Craft Dialog
	var cr_v: CraftDialogView = main.get("craft_view") as CraftDialogView
	cr_v.open_for(p)
	await _snap("ux_03_craft.png")
	cr_v.close_dialog()

	# 4. Loot Split-Screen Dialog
	var dummy_box := LootContainer.new()
	dummy_box.display_name = "Военный ящик"
	var dummy_items: Array[Dictionary] = [
		{"item_id": "ak47", "count": 1, "durability": 90},
		{"item_id": "medkit", "count": 4, "durability": 0},
		{"item_id": "coupon_red", "count": 3, "durability": 0},
		{"item_id": "steel_bar", "count": 5, "durability": 0},
		{"item_id": "gasoline", "count": 2, "durability": 0},
	]
	dummy_box.set_loot_items(dummy_items)
	add_child(dummy_box)
	var lt_v: LootDialogView = main.get("loot_view") as LootDialogView
	lt_v.open_for(p, dummy_box, "Военный ящик")
	await _snap("ux_04_loot.png")
	lt_v.close_dialog()
	dummy_box.queue_free()

	# 5. Skill Selection PerksDialog (verifies right-pointing green arrow + ribbon gap)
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
		await _snap("ux_05_perks.png")
		pv.close_modal()

	# 6. Chopper Assembly (CollectionPanel)
	WorldState.chopper_built = false
	WorldState.chopper_parts = {"chopper_wheel": 1, "chopper_fork": 0, "chopper_gastank": 0, "engine_parts": 3}
	duv.open_chopper(p.inventory)
	await _snap("ux_06_chopper_assembly.png")
	duv.close_utility()

	# 7. Built Chopper (TransportPanel)
	WorldState.chopper_built = true
	WorldState.chopper_fuel = 65.0
	WorldState.chopper_trunk["capacity"] = 8
	duv.open_chopper(p.inventory)
	await _snap("ux_07_chopper_built.png")
	duv.close_utility()

	# 8. Workbench ConversionPanel (Campfire)
	WorldState.home_workbenches["campfire"] = {
		"in_id": "raw_meat", "out_id": "steak", "out_per": 1, "dur": 5.0,
		"progress": 2.4, "queued": 3, "ready": 2, "needs_fuel": true,
		"fuel_sec": 18.0, "fuel_stack_id": "wood_log", "fuel_stack_count": 4, "fuel_unit_sec": 20.0,
	}
	duv.open_workbench("campfire", p.inventory)
	await _snap("ux_08_workbench.png")
	duv.close_utility()

	# 9. RadioDialog
	duv.open_radio()
	await _snap("ux_09_radio.png")
	duv.close_utility()

	# 10. ShowerDialog
	duv.open_shower(p)
	await _snap("ux_10_shower.png")
	duv.close_utility()

	# 11. Trader Joe (ExchangeTraderPanel)
	duv.open_trader(p.inventory)
	await _snap("ux_11_trader.png")
	duv.close_utility()

	# 12. DeathDialog
	WorldState.last_death_loc_name = "Бункер «Альфа»"
	WorldState.last_death_had_corpse = true
	duv.show_death()
	await _snap("ux_12_death.png")
	if duv.get("_death_root") != null:
		(duv.get("_death_root") as Control).visible = false

	# 13. Builder Toolbar (UI_BuilderMenu + BuilderButtons + real 3D build ghost & grid!)
	duv.set("_active_inv", p.inventory)
	if zm.current_home != null and zm.current_home.build_sys != null:
		zm.current_home.build_sys.set_build_mode(true)
		zm.current_home.build_sys.update_ghost(p.global_position)
	duv.set_build_toolbar_visible(true)
	await _snap("ux_13_builder.png")
	duv.set_build_toolbar_visible(false)
	if zm.current_home != null and zm.current_home.build_sys != null:
		zm.current_home.build_sys.set_build_mode(false)

	# 14. SettingsDialog
	var sv: SettingsDialogView = main.get("settings_view") as SettingsDialogView
	sv.open_dialog()
	await _snap("ux_14_settings.png")
	sv.close_dialog()

	# 15. Terminal Keypad
	WorldState.bunker_code_known = false
	var tv: TerminalDialogView = main.get("term_view") as TerminalDialogView
	tv.open_keypad()
	await _snap("ux_15_terminal_keypad.png")
	tv.close_dialog()

	# 16. Lift Dialog (inside unlocked Bunker Alfa on Floor 1)
	WorldState.bunker_unlocked = true
	WorldState.bunker_reset_unix = int(Time.get_unix_time_from_system()) + 48 * 3600
	var lv: LiftDialogView = main.get("lift_view") as LiftDialogView
	lv.open_for_floor(1)
	await _snap("ux_16_lift.png")
	lv.close_dialog()

	# 17. Bunker Coupon Terminal
	var cv: BunkerCouponView = main.get("coupon_view") as BunkerCouponView
	cv.open_for_tier("green", p.inventory)
	await _snap("ux_17_bunker_coupon.png")
	cv.close_dialog()

	# 18. Bunker Specialist (upgraded with real APK GeneralInventoryRightPanelReputation)
	duv.open_specialist(p.inventory)
	await _snap("ux_18_specialist.png")
	duv.close_utility()

	# 19. Police Card Terminal
	duv.open_police_terminal(p.inventory)
	await _snap("ux_19_police_terminal.png")
	duv.close_utility()

	# 20. Bunker Bravo Terminal (rebuilt on APK TerminalBravoDialog)
	var BravoZoneScript = preload("res://src/world/BunkerBravoZone.gd")
	BravoZoneScript.repaired_terminals["turret_deactivate"] = true
	BravoZoneScript.repaired_terminals["patrol_cancel"] = true
	BravoZoneScript.repaired_terminals["water_pumps"] = true
	BravoZoneScript.active_terminal_buffs.clear()
	BravoZoneScript.toggle_terminal_buff("turret_deactivate")
	brv.open_terminal(1, p)
	await _snap("ux_20_bravo_terminal.png")
	brv.close_dialog()

	# 21-24. BaseAdvancedViews (Recycler, Acid Bath, Gunsmith, Furniture)
	if zm.current_home != null and zm.current_home.furniture_sys != null:
		var fsys = zm.current_home.furniture_sys
		var rec_fid := ""
		var acid_fid := ""
		var chest_fid := ""
		for fid_k in fsys.furniture.keys():
			var fd := fsys.furniture[fid_k] as Dictionary
			var fk := str(fd.get("kind", ""))
			if fk == "recycler" and rec_fid.is_empty(): rec_fid = str(fid_k)
			if fk == "acid_bath" and acid_fid.is_empty(): acid_fid = str(fid_k)
			if fk == "chest" and chest_fid.is_empty(): chest_fid = str(fid_k)
		if rec_fid.is_empty():
			rec_fid = fsys.place_furniture("recycler", 1, 1, 0, WorldState.home_tiles, null)
		if acid_fid.is_empty():
			acid_fid = fsys.place_furniture("acid_bath", -2, 1, 0, WorldState.home_tiles, null)
		bv.open_recycler(fsys, rec_fid, p.inventory)
		await _snap("ux_21_recycler.png")
		bv.close_all()

		bv.open_acid_bath(fsys, acid_fid, p.inventory)
		await _snap("ux_22_acid_bath.png")
		bv.close_all()

		var pick_fid := chest_fid
		if pick_fid.is_empty():
			for fid_k2 in fsys.furniture.keys():
				var fk2 := str((fsys.furniture[fid_k2] as Dictionary).get("kind", ""))
				if "chest" in fk2 or "box" in fk2:
					pick_fid = str(fid_k2)
					break
		if pick_fid.is_empty() and not fsys.furniture.is_empty():
			pick_fid = str(fsys.furniture.keys()[0])
		bv.open_furniture_panel(fsys, p.inventory, pick_fid)
		await _snap("ux_24_furniture.png")
		bv.close_all()

	if WorldState.weapon_mods != null:
		bv.open_gunsmith(WorldState.weapon_mods, p.inventory, "glock")
		await _snap("ux_23_gunsmith.png")
		bv.close_all()

	# 25-27. DogAndVehicleViews (Dog Kennel, ATV, Motorboat)
	if WorldState.dog_kennel != null:
		var dk = WorldState.dog_kennel
		if dk.get_all_dogs().size() < 2:
			dk.adopt_puppy("shepherd", "male", 2, "Рекс")
			dk.adopt_puppy("husky", "female", 2, "Луна")
			dk.adopt_puppy("corgi", "male", 4, "Барон")
			dk.add_food_hours(48.0, false)
			dk.fast_forward_hours(26.0)
			dk.add_food_hours(18.0, false)
		dv.open_dog_kennel(dk, p.inventory)
		await _snap("ux_25_dog_kennel.png")
		dv.close_all()

	if WorldState.endgame_vehicles != null:
		dv.open_atv(WorldState.endgame_vehicles, p.inventory)
		await _snap("ux_26_atv_assembly.png")
		dv.close_all()

		dv.open_boat(WorldState.endgame_vehicles, p.inventory)
		await _snap("ux_27_boat_assembly.png")
		dv.close_all()

	# 28-29. PortAndLabViews (Port Delivery, Genesis Lab Terminal)
	plv.open_port_delivery(p.inventory, null)
	await _snap("ux_28_port_delivery.png")
	plv.close_all()

	var EndgameZone = preload("res://src/world/EndgameLocationZone.gd")
	EndgameZone.state["lab_bioreactor_charge"] = 60
	EndgameZone.state["lab_a1_powered"] = true
	EndgameZone.state["lab_a2_powered"] = false
	plv.open_lab_terminal(p.inventory, null)
	await _snap("ux_29_genesis_lab.png")
	plv.close_all()

	# 30-33. ProgressionViews (Survivor's Path, Settlement, Raiders Tasks, Raiders Share)
	if WorldState.survivors_path != null:
		prgv.open_survivors_path(WorldState.survivors_path, p.inventory)
		await _snap("ux_30_survivors_path.png")
		prgv.close_all()

	if WorldState.settlement != null:
		prgv.open_settlement(WorldState.settlement, p.inventory, "buildings")
		await _snap("ux_31_settlement.png")
		prgv.close_all()

	if WorldState.raid_sys != null:
		WorldState.raid_sys.call_raiders(0)
		WorldState.raid_sys.skull_threat_level = 2
		WorldState.raid_sys.raider_reputation = 85
		WorldState.raid_sys.raid_share_pending = false
		prgv.open_raiders(WorldState.raid_sys, p.inventory)
		await _snap("ux_32_raiders_tasks.png")
		prgv.close_all()

		WorldState.raid_sys.raid_share_pending = true
		prgv.open_raiders_share(WorldState.raid_sys, p.inventory)
		await _snap("ux_33_raiders_share.png")
		prgv.close_all()

	print("FULL_UX_AUDIT_COMPLETE dir=", _out_abs)
	get_tree().quit(0)
