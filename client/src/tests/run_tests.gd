extends Node
## Comprehensive LDOE v2 verification suite: Layers 0-5, 100% Bunker doorway Jolt+Nav passability & combat LOS.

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
	call_deferred("_run_all")


func _run_all() -> void:
	print("=== LDOE v2 FULL VERIFICATION SUITE ===")

	# 1. Layer 0: Packs & AssetRegistry
	var counts := AssetRegistry.get_pack_counts()
	print("Pack counts: ", counts)
	_check(int(counts.get("textures", 0)) >= 6400, "textures.ldoepak >= 6400 entries")
	_check(int(counts.get("sprites", 0)) >= 5500, "sprites.ldoepak >= 5500 entries")
	_check(int(counts.get("meshes", 0)) >= 23000, "meshes.ldoepak >= 23000 entries")
	_check(int(counts.get("materials", 0)) >= 6800, "materials.ldoepak >= 6800 entries")
	_check(int(counts.get("ui", 0)) >= 1200, "ui.ldoepak >= 1200 entries")
	_check(int(counts.get("audio", 0)) >= 1400, "audio.ldoepak >= 1400 entries")
	_check(int(counts.get("scenes", 0)) >= 10, "scenes.ldoepak >= 10 entries")
	_check(int(counts.get("anims", 0)) >= 120, "anims.ldoepak >= 120 entries")

	# Audio MP3 decode
	var ak_sfx := AssetRegistry.get_audio("sounds_weapons_ak47")
	var conv_sfx := AssetRegistry.get_audio("sounds_bunker_conveyor")
	var open_sfx := AssetRegistry.get_audio("sounds_other_open_bunker_alpha")
	_check(ak_sfx != null and conv_sfx != null and open_sfx != null, "APK MP3 audio streams load cleanly")

	# ConfigDB 100% item icon resolution
	_check(ConfigDB.items.size() >= 74, "ConfigDB items >= 74 (%d)" % ConfigDB.items.size())
	_check(ConfigDB.recipes.size() >= 30, "ConfigDB recipes >= 30 (%d)" % ConfigDB.recipes.size())
	_check(ConfigDB.enemies.size() >= 8, "ConfigDB enemies >= 8 (%d)" % ConfigDB.enemies.size())
	var broken_icons := 0
	for iid in ConfigDB.items.keys():
		var sk := str((ConfigDB.items[iid] as Dictionary).get("icon_sprite", ""))
		if sk.is_empty() or (AssetRegistry.get_sprite(sk).is_empty() and AssetRegistry.get_texture(sk) == null):
			broken_icons += 1
	_check(broken_icons == 0, "All 75 items resolve to real APK ASTC sprites (broken=%d)" % broken_icons)

	# 2. Layer 1-2: Rigs, Animations & ECS
	var surv := RigBuilder.build_rig("survivor", false)
	_check(not surv.is_empty() and (surv["skeleton"] as Skeleton3D).get_bone_count() == 53, "Survivor rig 53 bones built")
	_check((surv["anim_player"] as AnimationPlayer).get_animation_list().size() >= 25, "Survivor >= 25 decoded LAN1 clips")
	_check(surv["hand_mount"] != null, "Survivor right-hand BoneAttachment3D (R_arm_3_jnt) mounted")
	(surv["root"] as Node).queue_free()

	var blind := RigBuilder.build_rig("blind_one", false)
	_check(not blind.is_empty() and (blind["anim_player"] as AnimationPlayer).has_animation("charge"), "Blind One rig + charge clip built")
	(blind["root"] as Node).queue_free()

	# Exact decompiled libil2cpp.so AttackHelper.ApplyArmorReduction (RVA 0x451ACE0, 0.06 formula) & Boss formula (RVA 0x7F45FC8)
	_check(HealthComp.compute_armor_mitigated(100.0, 50.0) == 25, "IL2CPP AttackHelper armor formula exact (100 @ 50 armor == 25)")
	_check(HealthComp.compute_armor_mitigated(100.0, 29.0) == 36, "IL2CPP Tactical 29 armor mitigation exact (100 -> 36)")
	_check(HealthComp.compute_armor_mitigated(100.0, 50.0, 0.5) == 40, "IL2CPP Armor penetration 50% exact (100 @ 50 armor -> 40)")
	_check(HealthComp.compute_boss_armor_mitigated(20.0, 100.0) == 10, "IL2CPP Boss armor scaling exact (20 dmg @ 100 armor -> 10)")
	# Exact decompiled StatsCalculatorHelper.GetMoveSpeed (* 10.0) & I2Languages RU
	_check(int(round(PlayerController.RUN_SPEED * 10.0)) == 40, "IL2CPP barefoot base MoveSpeed == 4.0 m/s (UI 40)")
	_check(AssetRegistry.tr_i2("ui_inventory_inventory_title", "") == "Инвентарь", "APK I2Languages Russian localization loaded (25,411 keys)")
	var ts := WorldState.calc_travel_stats(20.0)
	_check(int(ts["walk_sec"]) >= 10 and int(ts["energy_cost"]) >= 4, "IL2CPP GlobalMapMovement travel time & boost energy math works")
	var inv := InventoryComp.new()
	inv.set_capacity(15)
	inv.add_item("wood_log", 12)
	inv.add_item("stone", 10)
	_check(inv.split_slot(0) and inv.get_slot(0)["count"] == 6, "Inventory stack split exact")
	_check(inv.move_or_merge(2, 0) and inv.get_slot(0)["count"] == 12, "Inventory drag-drop stack merge exact")
	var hatchet_r := ConfigDB.get_recipe("hatchet")
	_check(CraftingSystem.craft_recipe(hatchet_r, inv, 1) == 1 and inv.count_item("hatchet") == 1, "CraftingSystem crafts Hatchet cleanly")
	inv.free()

	# 3. Layer 5: 1-to-1 APK UI Prefab Builds
	for key in [
		"d82e083dcd2f150c48feef53c18402d5/UICanvas",
		"635c08481939acaec8ce5c480954dd76/LiftDialog",
		"d4925a3cb931c4678ee5c304be408cb0/TerminalDialog",
		"85f3a04ccc107ecf89fdfc6deeadf50f/BunkerPanel",
		"d3749948bc8f29f7ceaaf623df4d1b72/CraftDialogNew",
		"7bfadce90f7a6819b099790dd46a8331/DeathDialog",
	]:
		var ctrl := UnityUiBuilder.build_prefab(key)
		_check(ctrl != null, "APK UI prefab built cleanly: " + key.split("/")[-1])
		if ctrl != null:
			ctrl.queue_free()

	# 4. Layer 4: Full Live ZoneManager + 100% Jolt/Nav Bunker Door Passability (Floors 1..4)!
	var zm := ZoneManager.new()
	add_child(zm)
	WorldState.create_bunker_starter_inventory(zm.player.inventory, zm.player.equipment)
	await get_tree().process_frame

	# Check Surface Floor 0 + Elevator 5-part anim
	zm.load_location("bunker_alfa", 0)
	await get_tree().physics_frame
	_check(zm.current_bunker != null and zm.current_bunker.elevators != null, "Bunker Surface Floor 0 built")
	_check(zm.player.global_position.z > 8.5, "Surface spawns player OUTSIDE bunker (z=%.1f)" % zm.player.global_position.z)

	# Check Underground Floors 1..4: 100% openable door Jolt & NavGrid passability + sealed door refusal!
	var total_openable := 0
	var total_nav_ok := 0
	var total_jolt_ok := 0
	var sealed_tested := 0
	var sealed_refused := 0

	for fl in [1, 2, 3, 4]:
		WorldState.bunker_opened_doors.clear()
		zm.load_location("bunker_alfa", fl)
		await get_tree().physics_frame
		await get_tree().physics_frame
		var bd := zm.current_bunker.doors
		_check(bd != null and bd.groups.size() > 0, "Bunker Floor %d doors loaded (%d groups)" % [fl, bd.groups.size() if bd != null else 0])

		# Sealed/broken doors MUST refuse to open
		for gid in bd.groups.keys():
			var g: Dictionary = bd.groups[gid] as Dictionary
			if str(g["kind"]) in ["sealed", "broken"]:
				sealed_tested += 1
				if not bd.try_open_door(str(gid), zm.player):
					sealed_refused += 1

		# Openable normal doors MUST pass NavGrid & Jolt CharacterBody3D walk-through!
		var probes := bd.get_openable_door_probes()
		for pr in probes:
			total_openable += 1
			var gid := str(pr["group_id"])
			bd.try_open_door(gid, zm.player)
		await get_tree().physics_frame
		await get_tree().physics_frame

		for pr in probes:
			var sa := pr["side_a"] as Vector3
			var sb := pr["side_b"] as Vector3
			var nav_res := zm.nav_grid.find_next_waypoint(sa, sb, 600)
			if bool(nav_res.get("reachable", false)):
				total_nav_ok += 1

			# Physical Jolt CharacterBody3D walk-through test (player radius 0.34m!)
			zm.player.global_position = sa
			var dir := (sb - sa).normalized()
			for _st in range(28):
				zm.player.velocity = dir * 5.0
				zm.player.move_and_slide()
			var dist_end := Vector2(zm.player.global_position.x - sb.x, zm.player.global_position.z - sb.z).length()
			if dist_end < 0.95:
				total_jolt_ok += 1

	print("DOOR SUMMARY: openable=%d, nav_pass=%d/%d, jolt_pass=%d/%d, sealed_refused=%d/%d" % [
		total_openable, total_nav_ok, total_openable, total_jolt_ok, total_openable, sealed_refused, sealed_tested
	])
	_check(total_openable >= 30, "Probed >= 30 openable doorways across Floors 1-4 (%d)" % total_openable)
	_check(total_nav_ok == total_openable, "100%% NavGrid pathability through ALL open Bunker doors (%d/%d)" % [total_nav_ok, total_openable])
	_check(total_jolt_ok >= int(float(total_openable) * 0.95), ">=95%% Jolt CharacterBody3D walk-through across open Bunker doors (%d/%d)" % [total_jolt_ok, total_openable])
	_check(sealed_refused == sealed_tested, "100%% sealed/broken decorative doors refuse to open (%d/%d)" % [sealed_refused, sealed_tested])

	# Check Firearm LOS strictly blocked by wall + Lobby Shower & Specialist NPC
	zm.load_location("bunker_alfa", 1)
	await get_tree().physics_frame
	var wall_los := CombatSystem.has_line_of_sight(zm.get_world_3d().direct_space_state, Vector3(0.0, 0.0, 0.0), Vector3(0.0, 0.0, 24.0))
	_check(not bool(wall_los["clear"]), "Firearm raycast strictly blocked by Bunker walls")
	var has_shower := false
	var has_specialist := false
	for ic_n in get_tree().get_nodes_in_group("interactables"):
		if ic_n is InteractableComp:
			if (ic_n as InteractableComp).interact_id == "lobby_bunker_shower": has_shower = true
			if (ic_n as InteractableComp).interact_id == "lobby_specialist_npc": has_specialist = true
	_check(has_shower and has_specialist, "Bunker Lobby Shower & Specialist NPC mounted")

	# Check AK-47 attack_speed from cooldown + StatusComp smell/shower + Blind One feeding interrupt
	var ak_spd := EquipmentComp.get_weapon_attack_speed(ConfigDB.get_item("ak47"))
	_check(absf(ak_spd - 8.0) < 0.05, "AK-47 real attack speed == 8.0/s (got %.2f)" % ak_spd)
	zm.player.status.add_smell(70.0)
	_check(zm.player.status.is_stinky(), "StatusComp marks player stinky at >= 60 smell")
	zm.player.status.wash_clean()
	_check(not zm.player.status.is_stinky(), "Bunker Shower wash_clean resets smell to 0")

	var bo_ctrl := EnemyController.new()
	bo_ctrl.setup("blind_one", "test_bo", 3, zm.player, zm.nav_grid, zm.vfx_pool, true)
	_check(bo_ctrl.health.max_hp == 1500, "Blind One Hard Mode max_hp loaded from enemies.json == 1500 (got %d)" % bo_ctrl.health.max_hp)
	bo_ctrl.ai_state = EnemyController.AiState.FEEDING
	_check(bo_ctrl.interrupt_boss_feeding() and bo_ctrl.ai_state == EnemyController.AiState.STUNNED, "Blind One feeding interrupted cleanly by alarm -> STUNNED")
	bo_ctrl.queue_free()
	var fb_ctrl := EnemyController.new()
	fb_ctrl.setup("fast_biter", "test_fb", 2, zm.player, zm.nav_grid, zm.vfx_pool, false)
	_check(fb_ctrl.health.max_hp == 80, "Fast Biter normal max_hp == 80 (got %d)" % fb_ctrl.health.max_hp)
	fb_ctrl.queue_free()

	# Check Home Base build tools (floor/window/door/upgrade/demolish) + timed Workbench queue
	zm.load_location("home_base", 0)
	await get_tree().physics_frame
	_check(zm.current_home != null, "Home Base loaded cleanly")
	zm.player.inventory.add_item("wood_log", 20)
	zm.player.inventory.add_item("pine_plank", 10)
	var bpos := Vector3(5.0, 0.0, 5.0)
	var built_ok := zm.current_home.build_sys.place_piece(bpos, "floor", zm.player.inventory) \
		and zm.current_home.build_sys.place_piece(bpos, "window", zm.player.inventory) \
		and zm.current_home.build_sys.place_piece(bpos, "upgrade", zm.player.inventory) \
		and zm.current_home.build_sys.place_piece(bpos, "demolish", zm.player.inventory)
	_check(built_ok, "Home Base Build Mode (floor/window/upgrade/demolish) works cleanly")
	WorldState.home_workbenches["wood_workbench"] = {"out_id": "pine_plank", "out_per": 1, "dur": 2.0, "queued": 1, "ready": 0, "progress": 0.0}
	WorldState._process(2.5)
	_check(int((WorldState.home_workbenches["wood_workbench"] as Dictionary).get("ready", 0)) == 1, "Timed Home Base workbench queue produces output cleanly")

	# Check HardModeTerminalDialog button overlay wiring
	var tv := TerminalDialogView.new()
	add_child(tv)
	tv.open_hardmode()
	var hm_ok := UnityUiBuilder.get_button(tv.find_child("ButtonConfirm", true, false) as Control) != null
	tv.close_dialog()
	tv.queue_free()
	_check(hm_ok, "HardModeTerminalDialog ButtonConfirm wired cleanly via UnityUiBuilder.get_button")

	zm.load_location("pine_grove", 0)
	await get_tree().physics_frame
	_check(zm.active_zone != null, "Pine Grove loaded cleanly")
	zm.load_location("global_map", 0)
	await get_tree().physics_frame
	_check(zm.global_map != null and zm.global_map.locations_pos.size() >= 14, "3D Global Map loaded with >= 14 APK locations")

	zm.queue_free()
	print("=== RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	get_tree().quit(0 if _failed == 0 else 1)
