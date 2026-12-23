extends Node
## Live Metal 4.0 visual audit, 30-consecutive-frame joystick motion test & uncapped FPS benchmark.

const OUT_DIR := "/Users/nik/.gemini/antigravity/brain/e1655690-7690-4f6a-9a0f-7b7bec23e466/scratch/audit"


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	DirAccess.make_dir_recursive_absolute(OUT_DIR)
	call_deferred("_run_audit")


func _snap(filename: String) -> void:
	await RenderingServer.frame_post_draw
	await RenderingServer.frame_post_draw
	var img := get_viewport().get_texture().get_image()
	img.save_png(OUT_DIR.path_join(filename))
	print("[SHOT] ", filename, " ", img.get_width(), "x", img.get_height())


func _wait_frames(n: int) -> void:
	for _i in range(n):
		await get_tree().process_frame


func _run_audit() -> void:
	var main_scn := load("res://scenes/Main.tscn") as PackedScene
	var main := main_scn.instantiate()
	add_child(main)
	await _wait_frames(10)

	var zm: ZoneManager = main.get("zone_mgr") as ZoneManager
	var term_v: TerminalDialogView = main.get("term_view") as TerminalDialogView
	var lift_v: LiftDialogView = main.get("lift_view") as LiftDialogView
	var coupon_v: BunkerCouponView = main.get("coupon_view") as BunkerCouponView
	var inv_v: InventoryDialogView = main.get("inv_view") as InventoryDialogView
	var craft_v: CraftDialogView = main.get("craft_view") as CraftDialogView

	# Reset to clean fresh starter Bunker Alfa Surface Floor 0 (no duplicate stacks!)
	WorldState.bunker_unlocked = false
	WorldState.bunker_opened_conveyors.clear()
	WorldState.bunker_opened_doors.clear()
	zm.player.inventory.deserialize([])
	WorldState.create_bunker_starter_inventory(zm.player.inventory, zm.player.equipment)
	zm.load_location("bunker_alfa", 0)
	await _wait_frames(12)
	await _snap("audit_01_surface_locked.png")

	# 2. Surface Keypad Dialog
	term_v.open_keypad()
	await _wait_frames(6)
	await _snap("audit_02_keypad.png")
	term_v.close_dialog()

	# 3. Surface Elevator Risen (t = 7.267s) inside Bunker Alfa surface hall!
	zm.player.global_position = Vector3(-1.5, 0.0, 1.2)
	zm.iso_cam.snap_to_target()
	zm.current_bunker.elevators.apply_surface_pose(7.267)
	WorldState.bunker_unlocked = true
	await _wait_frames(8)
	await _snap("audit_03_surface_risen.png")

	# 4. Bunker Lobby Floor 1 (135 deg yaw)
	zm.load_location("bunker_alfa", 1)
	await _wait_frames(12)
	await _snap("audit_04_lobby_hud.png")

	# 5. Bunker Coupon Terminal Panel (split-screen APK BunkerPanel)
	coupon_v.open_for_tier("green", zm.player.inventory)
	await _wait_frames(8)
	await _snap("audit_05_coupon_panel.png")
	coupon_v.close_dialog()

	# 6. Bunker Lift Floor Selector (APK LiftDialog)
	lift_v.open_for_floor(1)
	await _wait_frames(8)
	await _snap("audit_06_lift.png")
	lift_v.close_dialog()

	# 7. Bunker Floor 2 + Real Underground Zombie + Live AK-47 Gunshot Smoke VFX + FPS Benchmark!
	zm.load_location("bunker_alfa", 2)
	await _wait_frames(12)
	# Move into open Floor 2 corridor facing real spawned zombie so muzzle flash + soft smoke puff are center-screen!
	zm.player.global_position = Vector3(0.0, 0.0, 6.2)
	zm.player.rotation.y = 0.0
	zm.iso_cam.snap_to_target()
	if zm.current_bunker.fog != null:
		zm.current_bunker.fog.reveal_near(zm.player.global_position, 14.0, zm.nav_grid)
	var fwd := Vector3(0.0, 0.0, 1.0)
	var muzzle := zm.player.global_position + Vector3(0.0, 1.25, 0.0) + fwd * 0.55
	zm.vfx_pool.spawn_gunshot(muzzle, Vector3(0.0, 1.0, 9.0), true)
	await _wait_frames(3)
	await _snap("audit_07_floor2_combat.png")

	# Uncapped-like FPS measurement in Bunker Floor 2 (60 frames)
	var t0_b := Time.get_ticks_usec()
	await _wait_frames(60)
	var dt_b := float(Time.get_ticks_usec() - t0_b) / 1e6
	var fps_bunker := 60.0 / maxf(0.001, dt_b)
	print("[BENCH] Bunker Floor 2: %.1f FPS (60 frames in %.3fs)" % [fps_bunker, dt_b])

	# 8. Inventory Dialog + Live 3D Survivor SubViewport
	inv_v.open_for(zm.player)
	await _wait_frames(10)
	await _snap("audit_08_inventory.png")
	inv_v.close_dialog()

	# 9. Craft Dialog (APK CraftDialogNew)
	craft_v.open_for(zm.player)
	await _wait_frames(10)
	await _snap("audit_09_craft.png")
	craft_v.close_dialog()

	# 10. 3D Global Map (Real APK Map_UI + GoToDialogNew Walk/Run & Enter!)
	zm.load_location("global_map", 0)
	await _wait_frames(14)
	await _snap("audit_10_global_map.png")

	var map_v: GlobalMapView = main.get("map_view") as GlobalMapView
	if map_v != null:
		WorldState.chopper_built = true
		WorldState.chopper_fuel = 140.0
		WorldState.floppy_unlocked = true
		map_v.bind_map(zm.global_map)
		map_v.open_location_dialog("police_station")
		await _wait_frames(8)
		await _snap("audit_10b_goto_dialog.png")
		map_v.open_location_dialog(WorldState.last_playable_location_id)
		await _wait_frames(8)
		await _snap("audit_10c_goto_enter.png")
		map_v.close_location_dialog()

	# 11. Pine Grove + 30-CONSECUTIVE-FRAME DEFLECTED-JOYSTICK MOTION CAPTURE!
	zm.load_location("pine_grove", 0)
	await _wait_frames(12)
	await _snap("audit_11_pine_grove.png")

	# Deflect virtual joystick NE (0.85, -0.52) and capture 30 consecutive frames!
	var motion_dir := OUT_DIR.path_join("motion30")
	DirAccess.make_dir_recursive_absolute(motion_dir)
	InputHub.set_virtual_stick(Vector2(0.85, -0.52))
	var prev_pos := zm.player.global_position
	var prev_cam := zm.iso_cam.global_position
	var steps_d: Array[float] = []
	var reversals := 0
	var prev_dir := Vector3.ZERO
	var anim_backsteps := 0
	var prev_anim_t := -1.0
	var prev_anim_nm := ""

	for f in range(30):
		await RenderingServer.frame_post_draw
		var p := zm.player.global_position
		var cp := zm.iso_cam.global_position
		var dv := p - prev_pos
		dv.y = 0.0
		var step_len := dv.length()
		steps_d.append(step_len)
		if f >= 3 and step_len > 0.001:
			var nd := dv / step_len
			if prev_dir.length_squared() > 0.5 and nd.dot(prev_dir) < 0.0:
				reversals += 1
			prev_dir = nd
		if zm.player.anim_player != null:
			var cur_nm := zm.player.anim_player.current_animation
			var cur_t := zm.player.anim_player.current_animation_position
			var cur_len := zm.player.anim_player.current_animation_length
			if cur_nm == prev_anim_nm and prev_anim_t >= 0.0:
				if cur_t < prev_anim_t - 0.01 and prev_anim_t < cur_len - 0.12:
					anim_backsteps += 1
			prev_anim_nm = cur_nm
			prev_anim_t = cur_t
		prev_pos = p
		prev_cam = cp
		var fimg := get_viewport().get_texture().get_image()
		fimg.save_png(motion_dir.path_join("f_%02d.png" % f))

	InputHub.set_virtual_stick(Vector2.ZERO)
	var tot_move := 0.0
	for s in steps_d:
		tot_move += s
	print("[MOTION30] total_dist=%.2fm reversals=%d anim_backsteps=%d anim=%s" % [tot_move, reversals, anim_backsteps, prev_anim_nm])

	# Pine Grove FPS benchmark (60 frames)
	var t0_p := Time.get_ticks_usec()
	await _wait_frames(60)
	var dt_p := float(Time.get_ticks_usec() - t0_p) / 1e6
	print("[BENCH] Pine Grove: %.1f FPS (60 frames in %.3fs)" % [60.0 / maxf(0.001, dt_p), dt_p])

	# 12. Home Base + Real Loot Split-Screen Dialog (1-to-1 vs live APK 13_apk_loot_open.png!)
	zm.load_location("home_base", 0)
	await _wait_frames(12)
	await _snap("audit_12_home_base.png")
	var loot_v: LootDialogView = main.get("loot_view") as LootDialogView
	if loot_v != null and zm.current_home != null:
		for ch in zm.current_home.get_children():
			if ch is LootContainer:
				loot_v.open_for(zm.player, ch, "Старый пикап")
				await _wait_frames(8)
				await _snap("audit_13_loot.png")
				loot_v.close_dialog()
				break

	# 14. Real APK SettingsDialog
	var set_v: SettingsDialogView = main.get("settings_view") as SettingsDialogView
	if set_v != null:
		set_v.open_dialog()
		await _wait_frames(8)
		await _snap("audit_14_settings.png")
		set_v.close_dialog()

	# 15. Real APK UI_BuilderMenu + BuilderButtons on Home Base
	var util_v: DeathAndUtilityViews = main.get("util_views") as DeathAndUtilityViews
	var hud_v: BattleHudView = main.get("hud") as BattleHudView
	if util_v != null:
		if zm.current_home != null and zm.current_home.build_sys != null:
			zm.current_home.build_sys.set_build_mode(true)
		util_v.set_build_toolbar_visible(true)
		if hud_v != null:
			hud_v.set_build_mode_active(true)
		await _wait_frames(8)
		await _snap("audit_15_builder.png")
		util_v.set_build_toolbar_visible(false)
		if hud_v != null:
			hud_v.set_build_mode_active(false)
		if zm.current_home != null and zm.current_home.build_sys != null:
			zm.current_home.build_sys.set_build_mode(false)

		# 16. Split-Screen Fuel Workbench (Костёр с топливом)
		util_v.open_workbench("campfire", zm.player.inventory)
		await _wait_frames(8)
		await _snap("audit_16_workbench.png")
		util_v.close_utility()

		# 17. Real APK ExchangeTraderPanel (Trader Joe split-screen)
		util_v.open_trader(zm.player.inventory)
		await _wait_frames(8)
		await _snap("audit_17_trader.png")
		util_v.close_utility()

		# 18. Compiled Real APK Motel, 19. Blackport PD, 20. Crooked Creek Farm, 21. Gas Station, 22. Perk Modal & Gunsmith!
		zm.load_location("motel", 0)
		await _wait_frames(12)
		await _snap("audit_18_motel.png")

		zm.load_location("police_station", 0)
		await _wait_frames(12)
		await _snap("audit_19_police_station.png")

		zm.load_location("farm", 0)
		await _wait_frames(12)
		await _snap("audit_21_farm.png")

		zm.load_location("gas_station", 0)
		await _wait_frames(12)
		await _snap("audit_22_gas_station.png")

		util_v.open_chopper(zm.player.inventory)
		await _wait_frames(8)
		await _snap("audit_20_chopper.png")
		util_v.close_utility()

		var pv: PerkModalView = main.get("perk_view") as PerkModalView
		if pv != null and WorldState.perks != null:
			WorldState.perks.pending_perk_points = 1
			pv.open_for(WorldState.perks)
			await _wait_frames(8)
			await _snap("audit_23_perks.png")
			pv.close_modal()

		var bv: BaseAdvancedViews = main.get("base_views") as BaseAdvancedViews
		if bv != null and WorldState.weapon_mods != null:
			bv.open_gunsmith(WorldState.weapon_mods, zm.player.inventory, "glock")
			await _wait_frames(8)
			await _snap("audit_24_gunsmith.png")
			bv.close_all()

	print("=== LIVE METAL AUDIT COMPLETE ===")
	get_tree().quit(0)
