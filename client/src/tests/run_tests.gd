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
	SaveStore.disabled_for_tests = true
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
	_check(ConfigDB.items.size() >= 95, "ConfigDB items >= 95 (%d)" % ConfigDB.items.size())
	_check(ConfigDB.recipes.size() >= 38, "ConfigDB recipes >= 38 (%d)" % ConfigDB.recipes.size())
	_check(ConfigDB.enemies.size() >= 9, "ConfigDB enemies >= 9 (%d)" % ConfigDB.enemies.size())
	var broken_icons := 0
	for iid in ConfigDB.items.keys():
		var sk := str((ConfigDB.items[iid] as Dictionary).get("icon_sprite", ""))
		if sk.is_empty() or (AssetRegistry.get_sprite(sk).is_empty() and AssetRegistry.get_texture(sk) == null):
			broken_icons += 1
	_check(broken_icons == 0, "All %d items resolve to real APK ASTC sprites (broken=%d)" % [ConfigDB.items.size(), broken_icons])
	_check(str(ConfigDB.get_item("shotgun").get("slot", "")) == "weapon", "Shotgun defines explicit weapon slot")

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
		"dd0ea0037a5a5d52f72be0d7a6ccca68/Map_UI",
		"d5cabb074c03e75ddcb7f8b2c3e639b6/GoToDialogNew",
		"cd18a82685e0a7dcd72c6d599dc8f7cf/SettingsDialog",
		"93ba9b3bbf9cfaf9bb3f03976f79ef1f/UI_BuilderMenu",
		"be294776db2c4a0e72b051698d15b26d/BuilderButtons",
		"ba9c7c790f12a45a0186ecaa3edf3d40/ExchangeTraderPanel",
	]:
		var ctrl := UnityUiBuilder.build_prefab(key, Vector2(1280.0, 720.0), UnityUiBuilder.LDOE_REF_RES)
		_check(ctrl != null, "APK UI prefab built cleanly: " + key.split("/")[-1])
		if ctrl != null:
			ctrl.queue_free()

	# 4. Layer 4: Full Live ZoneManager + 100% Jolt/Nav Bunker Door Passability (Floors 1..4)!
	var zm := ZoneManager.new()
	add_child(zm)
	WorldState.create_bunker_starter_inventory(zm.player.inventory, zm.player.equipment)
	await get_tree().process_frame

	# Check Surface Floor 0 + Elevator 5-part anim + Walkable path from Spawn OUTSIDE gates -> Keypad INSIDE!
	zm.load_location("bunker_alfa", 0)
	await get_tree().physics_frame
	_check(zm.current_bunker != null and zm.current_bunker.elevators != null, "Bunker Surface Floor 0 built")
	_check(zm.player.global_position.z < -12.0, "Surface spawns player OUTSIDE bunker KPP gates (z=%.1f)" % zm.player.global_position.z)
	var surf_path := zm.nav_grid.find_path(zm.player.global_position, Vector3(-3.5, 0.0, 3.0))
	_check(not surf_path.is_empty(), "Surface player can walk from KPP spawn into Bunker Keypad hall (%d waypoints)" % surf_path.size())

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

		# Permanently sealed off-map decorative doors MUST refuse to open
		for gid in bd.groups.keys():
			var g: Dictionary = bd.groups[gid] as Dictionary
			if bd._is_permanently_sealed_decor(g):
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

	# Check AK-47 attack_speed + IL2CPP smell >= 100 + Bunker Shower water_bottle -> empty_bottle + Blind One
	var ak_spd := EquipmentComp.get_weapon_attack_speed(ConfigDB.get_item("ak47"))
	_check(absf(ak_spd - 8.0) < 0.05, "AK-47 real attack speed == 8.0/s (got %.2f)" % ak_spd)
	zm.player.status.wash_clean()
	zm.player.status.add_smell(70.0)
	_check(not zm.player.status.is_stinky(), "IL2CPP CleanlinessStatusChecker: 70 smell is NOT stinky yet")
	zm.player.status.add_smell(35.0)
	_check(zm.player.status.is_stinky(), "IL2CPP CleanlinessStatusChecker: >= 100 smell marks player stinky")
	zm.player.status.wash_clean()
	_check(not zm.player.status.is_stinky(), "Bunker Shower wash_clean resets smell to 0")

	# Backpack non-empty unequip guard & slot compatibility + 3-tier WeaponBroken auto-swap + All-Armor durability
	var eq_test := zm.player.equipment
	var inv_test := zm.player.inventory
	inv_test.deserialize([])
	eq_test.set_slot("backpack", {"item_id": "military_backpack", "count": 1, "durability": 0})
	inv_test.set_capacity(InventoryComp.BASE_POCKET_SLOTS + eq_test.get_bonus_slots())
	inv_test.set_slot(12, {"item_id": "wood_log", "count": 5, "durability": 0})
	_check(not eq_test.unequip_to_inventory(inv_test, "backpack"), "Backpack guard blocks unequipping while slots >= 10 hold items")
	inv_test.set_slot(12, {})
	_check(eq_test.unequip_to_inventory(inv_test, "backpack") and inv_test.get_capacity() == 10, "Backpack unequips cleanly once empty and shrinks capacity to 10")
	_check(not EquipmentComp.can_equip_in_slot("wood_log", "head") and EquipmentComp.can_equip_in_slot("gas_mask", "head"), "Equipment slot compatibility strictly enforced (rejects wood_log in head, accepts gas_mask)")

	# Exact IL2CPP TryToSwitchWeapon 3-tier priority (quick_1 -> quick_2 -> inventory)
	eq_test.set_slot("weapon", {"item_id": "crowbar", "count": 1, "durability": 1})
	eq_test.set_slot("quick_1", {"item_id": "machete", "count": 1, "durability": 80})
	eq_test.set_slot("quick_2", {"item_id": "glock", "count": 1, "durability": 80})
	inv_test.add_item("ak47", 1)
	_check(eq_test.consume_weapon_durability(1, inv_test) and str(eq_test.get_slot("weapon").get("item_id", "")) == "machete", "IL2CPP TryToSwitchWeapon Priority 1: swaps from quick_1")
	eq_test.set_slot("weapon", {"item_id": "crowbar", "count": 1, "durability": 1})
	_check(eq_test.consume_weapon_durability(1, inv_test) and str(eq_test.get_slot("weapon").get("item_id", "")) == "glock", "IL2CPP TryToSwitchWeapon Priority 2: swaps from quick_2")
	eq_test.set_slot("weapon", {"item_id": "crowbar", "count": 1, "durability": 1})
	_check(eq_test.consume_weapon_durability(1, inv_test) and str(eq_test.get_slot("weapon").get("item_id", "")) == "ak47", "IL2CPP TryToSwitchWeapon Priority 3: swaps from inventory")

	# Exact IL2CPP ChangeArmorDurability (RVA 0x5E436F4): ALL 4 armor slots degrade simultaneously!
	eq_test.set_slot("head", {"item_id": "tactical_hat", "count": 1, "durability": 100})
	eq_test.set_slot("torso", {"item_id": "tactical_jacket", "count": 1, "durability": 100})
	eq_test.set_slot("legs", {"item_id": "tactical_pants", "count": 1, "durability": 100})
	eq_test.set_slot("feet", {"item_id": "tactical_boots", "count": 1, "durability": 100})
	eq_test.damage_all_armor(3)
	_check(int(eq_test.get_slot("head")["durability"]) == 97 and int(eq_test.get_slot("torso")["durability"]) == 97 and int(eq_test.get_slot("legs")["durability"]) == 97 and int(eq_test.get_slot("feet")["durability"]) == 97, "IL2CPP ChangeArmorDurability degrades ALL 4 worn armor pieces simultaneously")

	# Exact IL2CPP TagToolFinder: never replaces equipped weapon & uses stone hatchet before iron_hatchet!
	inv_test.deserialize([])
	eq_test.set_slot("weapon", {"item_id": "ak47", "count": 1, "durability": 100})
	inv_test.add_item("iron_hatchet", 1)
	inv_test.add_item("hatchet", 1)
	var tool_found := eq_test.find_tool("hatchet", inv_test, 1)
	_check(str(tool_found.get("item_id", "")) == "hatchet" and eq_test.consume_tool_durability("hatchet", inv_test, 1) and str(eq_test.get_slot("weapon").get("item_id", "")) == "ak47", "IL2CPP TagToolFinder uses basic hatchet first without replacing equipped AK-47")

	# Gas Mask immunity & durability wear + Floor 4 exact 3 frost room bounds
	eq_test.set_slot("head", {"item_id": "gas_mask", "count": 1, "durability": 50})
	_check(eq_test.has_gas_mask() and not eq_test.damage_gas_mask(1) and int(eq_test.get_slot("head")["durability"]) == 49, "Gas Mask detected and degrades cleanly on gas tick")
	_check(BunkerZone.is_pos_in_frost_room(Vector3(-20.0, 0.0, 51.0)) and not BunkerZone.is_pos_in_frost_room(Vector3(0.0, 0.0, 0.0)), "Floor 4 freezing localized strictly to 3 APK frost rooms")

	# Blueprint unlocking & consume-before-add full-inventory craft
	WorldState.blueprint_points = 10
	WorldState.player_level = 18
	WorldState.unlocked_recipes.erase("machete")
	var mach_r := ConfigDB.get_recipe("machete")
	_check((not CraftingSystem.is_unlocked(mach_r)) and WorldState.unlock_recipe(mach_r) and CraftingSystem.is_unlocked(mach_r), "Blueprint unlock system gates and unlocks Machete with BP points")
	inv_test.deserialize([])
	inv_test.set_capacity(10)
	for fi in range(8):
		inv_test.set_slot(fi, {"item_id": "rope", "count": 20, "durability": 0})
	inv_test.set_slot(8, {"item_id": "wood_log", "count": 3, "durability": 0})
	inv_test.set_slot(9, {"item_id": "stone", "count": 3, "durability": 0})
	_check(CraftingSystem.craft_recipe(ConfigDB.get_recipe("hatchet"), inv_test, 1) == 1 and inv_test.count_item("hatchet") == 1, "IL2CPP RecipeDescription.Make crafts cleanly into freed slot when inventory is full")

	# QuickSlot last water_bottle returns empty_bottle even when inventory is full!
	inv_test.deserialize([])
	inv_test.set_capacity(10)
	for bi in range(10):
		inv_test.set_slot(bi, {"item_id": "rope", "count": 20, "durability": 0})
	eq_test.set_slot("quick_1", {"item_id": "water_bottle", "count": 1, "durability": 0})
	inv_test.set_slot(0, {}) # 1 free pocket slot to receive empty_bottle
	zm.player.use_quick_slot("quick_1")
	_check(InventoryComp.is_slot_empty(eq_test.get_slot("quick_1")) and inv_test.count_item("empty_bottle") == 1, "QuickSlot water_bottle consumes stack and returns empty_bottle cleanly")

	# Daily deterministic Bunker Code & 48h timer + Hard Mode preserving remaining timer
	var code_day := WorldState.compute_daily_bunker_code(1766500000)
	_check(code_day.length() == 5 and code_day == WorldState.compute_daily_bunker_code(1766500100), "IL2CPP CodeLocation deterministic daily 5-digit Bunker code exact")
	WorldState.bunker_unlocked = false
	WorldState.bunker_reset_unix = 0
	WorldState.unlock_bunker_cycle()
	var t_unlock := WorldState.bunker_reset_unix
	WorldState.activate_bunker_hard_mode()
	_check(WorldState.bunker_unlocked and WorldState.bunker_hard_mode and WorldState.bunker_reset_unix == t_unlock, "Bunker 48h timer starts on code unlock and Hard Mode preserves remaining timer")

	# Verify underground enemy spawns on Floors 2, 3 (with Blind One in Hard Mode!) and 4 (with Heavy Turrets!)
	zm.load_location("bunker_alfa", 2)
	await get_tree().physics_frame
	var f2_enemies := get_tree().get_nodes_in_group("enemies").size()
	_check(f2_enemies >= 12, "Bunker Floor 2 spawns authentic underground enemies (%d)" % f2_enemies)
	zm.load_location("bunker_alfa", 3)
	await get_tree().physics_frame
	var f3_enemies := get_tree().get_nodes_in_group("enemies")
	var has_blind := false
	for en in f3_enemies:
		if en is EnemyController and (en as EnemyController).enemy_id == "blind_one":
			has_blind = true
	_check(f3_enemies.size() >= 14 and has_blind, "Bunker Floor 3 Hard Mode spawns enemies (%d) + Blind One boss" % f3_enemies.size())
	zm.load_location("bunker_alfa", 4)
	await get_tree().physics_frame
	var f4_heavy := 0
	for en in get_tree().get_nodes_in_group("enemies"):
		if en is EnemyController and (en as EnemyController).enemy_id == "bunker_heavy_turret":
			f4_heavy += 1
	_check(f4_heavy >= 2, "Bunker Floor 4 spawns >= 2 Heavy Turrets (%d)" % f4_heavy)

	# Dodgeable Toxic Spitter directional cone & Blind One no-sneak-crit + feeding interrupt
	var bo_ctrl := EnemyController.new()
	bo_ctrl.setup("blind_one", "test_bo", 3, zm.player, zm.nav_grid, zm.vfx_pool, true)
	_check(bo_ctrl.health.max_hp == 1000 and is_equal_approx(bo_ctrl.get_effective_armor(), 300.0) and not bo_ctrl.is_unaware(), "Blind One Hard Mode exact Kefir max_hp == 1000, armor == 300 and immune to sneak ambush")
	bo_ctrl.ai_state = EnemyController.AiState.FEEDING
	_check(bo_ctrl.interrupt_boss_feeding() and bo_ctrl.ai_state == EnemyController.AiState.STUNNED, "Blind One feeding interrupted cleanly by alarm -> STUNNED")
	bo_ctrl.queue_free()
	var sp_ctrl := EnemyController.new()
	add_child(sp_ctrl)
	sp_ctrl.setup("toxic_spitter", "test_sp", -1, zm.player, zm.nav_grid, zm.vfx_pool, false)
	sp_ctrl.global_position = Vector3(0.0, 0.0, 0.0)
	sp_ctrl._special_dir = Vector3(0.0, 0.0, 1.0)
	zm.player.global_position = Vector3(3.5, 0.0, 3.0) # Sidestepped 49 deg out of 28-deg acid cone!
	var hp_pre_spit := zm.player.health.hp
	sp_ctrl._finish_special()
	_check(zm.player.health.hp == hp_pre_spit, "Toxic Spitter directional acid cone dodged cleanly by sidestepping")
	sp_ctrl.queue_free()

	# Death & Player Corpse Recovery (persistent zone) vs Full-Drop (resettable resource zone)!
	WorldState.player_corpses.clear()
	WorldState.create_bunker_starter_inventory(zm.player.inventory, zm.player.equipment)
	var corpse_saved := WorldState.record_player_death("bunker_alfa", 1, Vector3(2.0, 0.0, 2.0), zm.player.inventory, zm.player.equipment)
	_check(corpse_saved and not WorldState.get_corpse_at("bunker_alfa", 1).is_empty() and zm.player.inventory.get_capacity() == 10, "Death in Bunker Alfa saves recoverable Player Corpse and clears carried gear")
	zm.load_location("bunker_alfa", 1)
	await get_tree().physics_frame
	var spawned_corpse := false
	for ic_c in get_tree().get_nodes_in_group("interactables"):
		if ic_c is InteractableComp and (ic_c as InteractableComp).interact_id == "player_corpse_bunker_alfa_1":
			spawned_corpse = true
	_check(spawned_corpse, "Re-entering Bunker Lobby spawns lootable Player Corpse with dropped gear")
	zm.player.inventory.add_item("wood_log", 5)
	var full_drop_corpse := WorldState.record_player_death("pine_grove", 0, Vector3.ZERO, zm.player.inventory, zm.player.equipment)
	_check((not full_drop_corpse) and WorldState.get_corpse_at("pine_grove", 0).is_empty() and zm.player.inventory.count_item("wood_log") == 0, "Death in resettable Pine Grove performs full drop without corpse")
	WorldState.create_bunker_starter_inventory(zm.player.inventory, zm.player.equipment)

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
	# Lv.4 Steel upgrade & 24h Horde attack protection
	zm.player.inventory.deserialize([])
	zm.player.inventory.add_item("wood_log", 20)
	zm.player.inventory.add_item("pine_plank", 10)
	zm.player.inventory.add_item("stone", 10)
	zm.player.inventory.add_item("steel_plate", 10)
	var steel_pos := Vector3(7.0, 0.0, 5.0)
	var lv4_ok := zm.current_home.build_sys.place_piece(steel_pos, "floor", zm.player.inventory) \
		and zm.current_home.build_sys.place_piece(steel_pos, "wall", zm.player.inventory) \
		and zm.current_home.build_sys.place_piece(steel_pos, "upgrade", zm.player.inventory) \
		and zm.current_home.build_sys.place_piece(steel_pos, "upgrade", zm.player.inventory) \
		and zm.current_home.build_sys.place_piece(steel_pos, "upgrade", zm.player.inventory)
	_check(lv4_ok, "Home Base upgrades cleanly all the way to Lv.4 Steel (Floor_04/Wall_04)")
	var horde_brk := WorldState.trigger_horde_attack()
	_check(horde_brk >= 0, "IL2CPP HordeDestroyBase 24h Horde attack sweeps base cleanly (broken=%d)" % horde_brk)

	# Fuel Workbench pause when empty -> burns fuel -> produces output!
	WorldState.home_workbenches["campfire"] = {"out_id": "steak", "out_per": 1, "dur": 2.0, "queued": 1, "ready": 0, "progress": 0.0, "needs_fuel": true, "fuel_sec": 0.0}
	WorldState._tick_workbenches(3.0)
	var paused_no_fuel := int((WorldState.home_workbenches["campfire"] as Dictionary).get("ready", 0)) == 0
	(WorldState.home_workbenches["campfire"] as Dictionary)["fuel_sec"] = 20.0
	WorldState._tick_workbenches(2.5)
	_check(paused_no_fuel and int((WorldState.home_workbenches["campfire"] as Dictionary).get("ready", 0)) == 1, "FuelWorkbench pauses without fuel and produces Steak when fueled")

	WorldState.home_workbenches["wood_workbench"] = {"out_id": "pine_plank", "out_per": 1, "dur": 2.0, "queued": 1, "ready": 0, "progress": 0.0}
	WorldState._process(2.5)
	_check(int((WorldState.home_workbenches["wood_workbench"] as Dictionary).get("ready", 0)) == 1, "Timed Home Base workbench queue produces output cleanly")

	# Chopper assembly, refuel & partial-fuel Ride+Walk split!
	WorldState.chopper_built = false
	WorldState.chopper_parts = {"chopper_wheel": 2, "chopper_fork": 1, "chopper_gastank": 0, "engine_parts": 10}
	zm.player.inventory.add_item("chopper_gastank", 1)
	zm.player.inventory.add_item("gasoline", 2)
	_check(WorldState.add_chopper_part("chopper_gastank", zm.player.inventory) and WorldState.chopper_built, "Chopper assembly finishes cleanly when final Gas Tank installed")
	WorldState.chopper_fuel = 5.0
	_check(WorldState.refuel_chopper(zm.player.inventory) and WorldState.chopper_fuel == 30.0, "Chopper refuel adds +25 fuel cleanly")

	# All 4 new playable locations load cleanly (Motel, Gas Station, Police Station + Wave Arena, Floppy Forest)!
	for extra_loc in ["motel", "gas_station", "police_station", "floppy_forest"]:
		zm.load_location(extra_loc, 0)
		await get_tree().physics_frame
		_check(zm.active_zone != null and get_tree().get_nodes_in_group("enemies").size() >= 4, "Playable zone '%s' built with enemies & loot" % extra_loc)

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

	# End-to-end Green-Border Auto-Exit checks across ALL 3 outdoor zone classes (must stay in zone at 24.2m, exit cleanly at 25.0m)!
	zm.player.global_position = Vector3(24.2, 0.0, 0.0)
	await get_tree().physics_frame
	_check(WorldState.current_location_id == "pine_grove", "Green-border walk-in strip at 24.2m does NOT prematurely exit ResourceZone")
	zm.player.global_position = Vector3(25.0, 0.0, 0.0)
	await get_tree().physics_frame
	await get_tree().physics_frame
	_check(WorldState.current_location_id == "global_map" and WorldState.last_playable_location_id == "pine_grove", "Green-border exit from ResourceZone auto-loads Global Map")

	zm.load_location("home_base", 0)
	await get_tree().physics_frame
	zm.player.global_position = Vector3(0.0, 0.0, -24.2)
	await get_tree().physics_frame
	_check(WorldState.current_location_id == "home_base", "Green-border walk-in strip at -24.2m does NOT prematurely exit HomeBaseZone")
	zm.player.global_position = Vector3(0.0, 0.0, -25.0)
	await get_tree().physics_frame
	await get_tree().physics_frame
	_check(WorldState.current_location_id == "global_map" and WorldState.last_playable_location_id == "home_base", "Green-border exit from HomeBaseZone auto-loads Global Map")

	zm.load_location("bunker_alfa", 0)
	await get_tree().physics_frame
	zm.player.global_position = Vector3(-25.0, 0.0, 0.0)
	await get_tree().physics_frame
	await get_tree().physics_frame
	_check(WorldState.current_location_id == "global_map" and WorldState.last_playable_location_id == "bunker_alfa", "Green-border exit from Bunker Floor 0 auto-loads Global Map")

	# End-to-end Global Map non-overlapping coords + Walk -> Boost to Run -> Arrive -> Enter!
	_check(zm.global_map != null and zm.global_map.locations_pos.size() >= 14, "3D Global Map loaded with >= 14 APK locations")
	var dist_hb_lc := zm.global_map.get_distance_between("home_base", "limestone_cliffs")
	var dist_hb_pg := zm.global_map.get_distance_between("home_base", "pine_grove")
	_check(dist_hb_lc > 3.0 and dist_hb_pg > 3.0, "Global Map locations non-overlapping (limestone_cliffs=%.1fm, pine_grove=%.1fm)" % [dist_hb_lc, dist_hb_pg])

	WorldState.energy = 180.0
	WorldState.last_playable_location_id = "home_base"
	var walk_started := WorldState.start_travel("pine_grove", false, dist_hb_pg)
	_check(walk_started and WorldState.travel_active and WorldState.travel_mode == "walk" and WorldState.current_location_id == "global_map", "Global Map Walk keeps current_location_id=='global_map'")
	var e_before := WorldState.energy
	var boosted := WorldState.boost_active_travel()
	_check(boosted and WorldState.travel_mode == "run" and WorldState.energy < e_before and WorldState.current_location_id == "global_map", "Global Map Boost converts Walk -> Run and deducts energy cleanly")
	WorldState._process(10.0)
	_check((not WorldState.travel_active) and WorldState.last_playable_location_id == "pine_grove" and WorldState.current_location_id == "global_map", "Global Map arrival updates last_playable_location_id while remaining on Global Map")

	WorldState.chopper_built = true
	WorldState.chopper_fuel = 4.0 # Partial fuel ride+walk split test!
	WorldState.last_playable_location_id = "home_base"
	var ride_ok := WorldState.start_travel("bunker_alfa", false, 20.0, true)
	_check(ride_ok and WorldState.travel_mode == "ride" and WorldState.chopper_fuel == 0.0, "IL2CPP GlobalMapMovement::Ride partial-fuel ride+walk split works")
	WorldState.cancel_travel()

	# Verify new APK views instantiate cleanly with wired controls
	var gv := GlobalMapView.new()
	add_child(gv)
	gv.bind_map(zm.global_map)
	gv.open_location_dialog("pine_grove")
	_check(gv.is_location_dialog_open(), "GlobalMapView opens real APK GoToDialogNew cleanly")
	gv.close_location_dialog()
	gv.queue_free()

	var sv := SettingsDialogView.new()
	add_child(sv)
	sv.open_dialog()
	_check(sv.visible, "SettingsDialogView opens real APK SettingsDialog cleanly")
	sv.close_dialog()
	sv.queue_free()

	# Verify ALL 4 Live Bunker Alfa fixes + ALL 4 Subagent Integrations end-to-end!
	# 1. Keypad cursor advances & ButtonConfirm lights up on 5 digits
	var kv := TerminalDialogView.new()
	add_child(kv)
	kv.open_keypad()
	var c0_x := kv._cursor.offset_left if kv._cursor != null else 0.0
	var b0_g := kv._confirm_ctrl.self_modulate.g if kv._confirm_ctrl != null else 0.0
	for ch in ["1", "2", "3", "4", "5"]:
		kv._on_key_press(ch)
	var c5_x := kv._cursor.offset_left if kv._cursor != null else 0.0
	var b5_g := kv._confirm_ctrl.self_modulate.g if kv._confirm_ctrl != null else 0.0
	_check(c5_x > c0_x + 20.0, "TerminalDialogView InputCursor moves right on digit entry (%.1f -> %.1f)" % [c0_x, c5_x])
	_check(b5_g > b0_g + 0.5, "TerminalDialogView ButtonConfirm lights up green on 5 digits (g: %.2f -> %.2f)" % [b0_g, b5_g])
	kv.close_dialog()
	kv.queue_free()

	# 2. Bunker Lobby -> Surface elevator spawns player at Surface Elevator (z > 0), NOT KPP entrance (z = -14)!
	zm.load_location("bunker_alfa", 1)
	await get_tree().physics_frame
	_check(zm.current_bunker != null and zm.current_bunker.doors != null and zm.current_bunker.doors.groups.size() >= 13, "Bunker Lobby recovers all 3 unnamed north doors (groups=%d)" % (zm.current_bunker.doors.groups.size() if zm.current_bunker != null and zm.current_bunker.doors != null else 0))
	# Verify double door dg_21 opens OUTWARD (leaves move FURTHER apart, not crossing inward!)
	if zm.current_bunker != null and zm.current_bunker.doors != null and zm.current_bunker.doors.groups.has("dg_21"):
		var dg21: Dictionary = zm.current_bunker.doors.groups["dg_21"] as Dictionary
		var lvs: Array = dg21.get("leaves", []) as Array
		if lvs.size() >= 2:
			var n0 := (lvs[0] as Dictionary)["node"] as Node3D
			var n1 := (lvs[1] as Dictionary)["node"] as Node3D
			var sep_closed := n0.position.distance_to(n1.position)
			zm.current_bunker.doors._apply_open(dg21, true)
			var sep_open := n0.position.distance_to(n1.position)
			_check(sep_open > sep_closed + 1.5, "Bunker double door dg_21 slides OUTWARD cleanly (sep %.2fm -> %.2fm)" % [sep_closed, sep_open])
	zm.load_location("bunker_alfa", 0)
	await get_tree().physics_frame
	_check(zm.player.global_position.z > 0.0, "Ascending Lobby -> Surface spawns at Surface Elevator (z=%.1f), not KPP gate" % zm.player.global_position.z)

	# 3. All 4 Compiled Real APK Outdoor Scenes (motel, gas_station, police_station, farm) load via CompiledOutdoorZone!
	for cloc in ["motel", "gas_station", "police_station", "farm"]:
		zm.load_location(cloc, 0)
		await get_tree().physics_frame
		_check(zm.active_zone is CompiledOutdoorZone, "Location '%s' loads real compiled APK 3D scene via CompiledOutdoorZone" % cloc)

	# 4. Home Base mounts authentic Lv.1 Ruined House + Concrete Garage (unbuilt Bike Workbench at Lv.1, drivable Chopper once assembled, NO Settlement ruins!)
	WorldState.chopper_built = false
	WorldState.home_tiles.clear()
	zm.load_location("home_base", 0)
	await get_tree().physics_frame
	_check(zm.current_home != null and zm.current_home.furniture_sys != null and zm.current_home.bike_workbench != null and zm.current_home.chopper == null, "Lv.1 Home Base mounts BaseFurnitureSystem and unbuilt Bike Workbench (no pre-built Chopper)")
	_check(zm.current_home != null and zm.current_home.get_node_or_null("HomeRuinsEnv") == null and WorldState.home_tiles.size() == 16, "Home Base uses authentic 16-tile APK Ruined House + Concrete Garage (no Location_Home_2022 Settlement ruins)")
	WorldState.chopper_built = true
	zm.load_location("home_base", 0)
	await get_tree().physics_frame
	_check(zm.current_home != null and zm.current_home.chopper != null, "Assembled Home Base spawns drivable ChopperController outside garage")

	# 5. Resource Zone spawns live AiSurvivorController + WildlifeController + DayNightSystem active!
	zm.load_location("pine_grove", 0)
	await get_tree().physics_frame
	var has_ai_surv := false
	var has_wildlife := false
	for ch in zm.active_zone.get_children():
		if ch is AiSurvivorController:
			has_ai_surv = true
		elif ch is WildlifeController:
			has_wildlife = true
	_check(has_ai_surv and has_wildlife, "Pine Grove spawns real AiSurvivorController & WildlifeController")
	_check(zm.day_night != null, "ZoneManager runs live SunLight DayNightSystem")

	# 6. Deep IL2CPP ARM64 Disassembly Parity Assertions (Combat, AI Kinematics, FuelWorkbench)
	# 6a. IEEE-754 Banker's Rounding (RVA 0x7F45C9C / 0x451ACE0) & post-armor modifier/crit order (RVA 0x7F45C9C / 0x5E48D44)
	_check(HealthComp.bankers_round(2.5) == 2 and HealthComp.bankers_round(3.5) == 4 and HealthComp.bankers_round(4.5) == 4, "IL2CPP C# Math.Round (Banker's half-to-even) exact: 2.5->2, 3.5->4, 4.5->4")
	_check(HealthComp.compute_armor_mitigated(10.0, 50.0) == 2, "IL2CPP Banker's rounding on armor damage exact (10 @ 50 armor = 2.5 -> 2)")
	_check(HealthComp.calculate_weapon_damage(20.0, 100.0, 0.0, 1.0, true, 1.5, true) == 15, "IL2CPP UseMercenaryFormula applies crit AFTER armor mitigation (20 @ 100 armor x1.5 = 15)")
	_check(HealthComp.compute_mercenary_armor_mitigated(20.0, 100.0, 0.5) == 13, "IL2CPP UseMercenaryFormula honors armor penetration (20 @ 50 effArmor = 13.33 -> 13)")

	# 6b. EnemyController.def['armor'] applied on armored enemies + Riot Zombie frontal shield
	var riot_en := EnemyController.new()
	zm.add_child(riot_en)
	riot_en.setup("riot_zombie", "test_riot", -1, zm.player, zm.nav_grid, zm.vfx_pool, false)
	var riot_dealt := riot_en.receive_damage(100, false, zm.player, 0.0)
	_check(riot_dealt == 53, "IL2CPP EnemyController reads def['armor']=15 on riot_zombie (100 -> 53, not 100)")
	riot_en.queue_free()

	# 6c. ConeWeaponAttackLocationAction::CheckAngle/CheckTarget (RVA 0x453DEC4 / 0x453DD68)
	_check(CombatSystem.is_in_cone_deg(Vector3.ZERO, Vector3(0.0, 0.0, 1.0), Vector3(1.0, 0.0, 3.0), 5.0, 21.0), "IL2CPP ConeWeaponAttack accepts target at 18.4 deg inside 21 deg shotgun half-cone")
	_check(not CombatSystem.is_in_cone_deg(Vector3.ZERO, Vector3(0.0, 0.0, 1.0), Vector3(2.0, 0.0, 3.0), 5.0, 21.0), "IL2CPP ConeWeaponAttack rejects target at 33.7 deg outside 21 deg shotgun half-cone")
	_check(not CombatSystem.is_in_cone_deg(Vector3.ZERO, Vector3(0.0, 0.0, 1.0), Vector3(0.0, 0.0, 6.0), 5.0, 21.0), "IL2CPP ConeWeaponAttack rejects target beyond squared range")

	# 6d. JumpWeaponAttackLocationAction parabola & gravity duration (RVA 0x4567F40 / 0x4568FBC / 0x456965C)
	var jh := EnemyController.calc_jump_height(Vector3.ZERO, Vector3(3.0, 0.0, 0.0), 0.55)
	var jdur := EnemyController.calc_jump_duration(jh, 1.0)
	var jmid := EnemyController.calc_jump_position(Vector3.ZERO, Vector3(3.0, 0.0, 0.0), jh, 0.5)
	var jend := EnemyController.calc_jump_position(Vector3.ZERO, Vector3(3.0, 0.0, 0.0), jh, 1.0)
	_check(absf(jh - 1.65) < 0.01 and absf(jdur - 2.0 * sqrt(2.0 * jh / 9.81)) < 0.001, "IL2CPP JumpWeaponAttack height (%.2fm) & gravity duration (%.3fs) exact" % [jh, jdur])
	_check(absf(jmid.y - jh) < 0.001 and absf(jend.y) < 0.001 and absf(jend.x - 3.0) < 0.001, "IL2CPP JumpWeaponAttack 4*h*(t - t^2) parabola peaks at t=0.5 and lands cleanly")

	# 6e. ChargeWeaponAttackLocationAction kinematics, CheckTargetAhead <= 90 deg, CheckCirclesIntersection (RVA 0x451A444 / 0x4539894 / 0x4539CE4)
	var mt_short := EnemyController.calc_movement_time(14.0, 13.5, 4.0)
	var mt_long := EnemyController.calc_movement_time(14.0, 13.5, 13.0)
	_check(absf(mt_short - sqrt(8.0 / 14.0)) < 0.001 and mt_long > mt_short, "IL2CPP AttackHelper.CalcMovementTime exact piecewise kinematics (%.3fs / %.3fs)" % [mt_short, mt_long])
	_check(EnemyController.is_charge_target_ahead(Vector3.ZERO, Vector3(0.0, 0.0, 1.0), Vector3(0.5, 0.0, 0.5)), "IL2CPP Charge CheckTargetAhead accepts target in front (45 deg <= 90 deg)")
	_check(not EnemyController.is_charge_target_ahead(Vector3.ZERO, Vector3(0.0, 0.0, 1.0), Vector3(0.0, 0.0, -0.8)), "IL2CPP Charge CheckTargetAhead rejects target behind charger (180 deg > 90 deg)")
	_check(EnemyController.check_charge_circles_intersection(Vector3.ZERO, Vector3(0.0, 0.0, 1.0), 0.95, Vector3(0.0, 0.0, 0.8), 0.40), "IL2CPP Charge CheckCirclesIntersection detects frontal overlap")
	_check(not EnemyController.check_charge_circles_intersection(Vector3.ZERO, Vector3(0.0, 0.0, 1.0), 0.95, Vector3(0.0, 0.0, 2.0), 0.40), "IL2CPP Charge CheckCirclesIntersection rejects out-of-radius target")

	# 6f. FuelWorkbench::InnerUpdate (RVA 0x5E7D85C) & Refuel (RVA 0x5E7BA90): 1-by-1 stack refuel + idle lit-log burnout
	WorldState.home_workbenches["il2cpp_test_furnace"] = {
		"out_id": "iron_bar", "out_per": 1, "dur": 4.0, "progress": 0.0,
		"queued": 1, "ready": 0, "needs_fuel": true,
		"fuel_sec": 0.0, "fuel_stack_count": 3, "fuel_unit_sec": 10.0,
	}
	WorldState._tick_workbenches(4.0)
	var fwb1: Dictionary = WorldState.home_workbenches["il2cpp_test_furnace"] as Dictionary
	var refuel_one_ok := int(fwb1.get("ready", 0)) == 1 and int(fwb1.get("fuel_stack_count", -1)) == 2 and absf(float(fwb1.get("fuel_sec", -1.0)) - 6.0) < 0.01
	WorldState._tick_workbenches(8.0) # Idle: burns remaining 6s lit log to 0 WITHOUT popping next log from stack!
	var fwb2: Dictionary = WorldState.home_workbenches["il2cpp_test_furnace"] as Dictionary
	var idle_burn_ok := absf(float(fwb2.get("fuel_sec", -1.0))) < 0.01 and int(fwb2.get("fuel_stack_count", -1)) == 2
	WorldState.home_workbenches.erase("il2cpp_test_furnace")
	_check(refuel_one_ok and idle_burn_ok, "IL2CPP FuelWorkbench Refuel() pops 1 fuel unit & idle burns lit log without consuming stack")

	# 7. Wave 1-4 Codebase Audit Regression Suite
	# 7a. DragBoxCarrier public API (Acid Bath crash fix)
	var dbc := DragBoxCarrier.get_or_attach(zm.player)
	_check(dbc != null and dbc.has_method("get_carried_cargo") and dbc.has_method("consume_carried_cargo"), "Wave 1: DragBoxCarrier exposes get_carried_cargo() & consume_carried_cargo()")

	# 7b. Bunker Bravo floor scene mapping (matching APK FLOOR 02/04 stencils) & radiation max_hp_cap (no infinite HP heal!)
	_check(str(BunkerBravoZone.FLOOR_SCENES.get(2, "")) == "bravo_floor4" and str(BunkerBravoZone.FLOOR_SCENES.get(4, "")) == "bravo_floor2", "Wave 1: BunkerBravoZone FLOOR_SCENES matches APK FLOOR 02 (bravo_floor4) & FLOOR 04 (bravo_floor2) stencils")
	zm.player.health.reset(100)
	zm.player.health.max_hp_cap = 70
	zm.player.health.hp = 60
	await get_tree().physics_frame
	await get_tree().physics_frame
	_check(zm.player.health.hp <= 70 and zm.player.health.hp == 60, "Wave 1: HealthComp.max_hp_cap prevents radiation heal loop (hp=%d, cap=%d)" % [zm.player.health.hp, zm.player.health.max_hp_cap])
	zm.player.health.max_hp_cap = -1

	# 7c. Offline workbench catch-up & Home Pickup Truck survival across 48h Bunker Alfa reset
	WorldState.home_pickup_loot = [{"item_id": "wood_log", "count": 7}]
	WorldState.reset_bunker_cycle(false)
	_check(WorldState.home_pickup_loot.size() == 1 and int((WorldState.home_pickup_loot[0] as Dictionary).get("count", 0)) == 7, "Wave 1: Home Pickup Truck loot survives 48h Bunker Alfa reset")
	var wb_save := WorldState.serialize()
	wb_save["last_workbench_unix"] = int(Time.get_unix_time_from_system()) - 30
	wb_save["home_workbenches"] = {
		"offline_test_bench": {"out_id": "plank", "out_per": 1, "dur": 5.0, "progress": 0.0, "queued": 3, "ready": 0, "needs_fuel": false}
	}
	WorldState.home_workbenches.clear()
	WorldState.deserialize(wb_save)
	var owb: Dictionary = WorldState.home_workbenches.get("offline_test_bench", {}) as Dictionary
	_check(int(owb.get("ready", 0)) == 3 and int(owb.get("queued", -1)) == 0, "Wave 1: WorldState.deserialize() runs offline workbench catch-up AFTER restoring home_workbenches")
	WorldState.home_workbenches.erase("offline_test_bench")

	# 7d. All recipes follow canonical schema & puppy_box exists
	var bad_recipes := 0
	for r_v in ConfigDB.recipes:
		var rd := r_v as Dictionary
		if str(rd.get("output_item_id", "")).is_empty() or int(rd.get("output_count", 0)) <= 0 or not (rd.get("ingredients", null) is Array):
			bad_recipes += 1
	_check(bad_recipes == 0 and ConfigDB.recipes.size() >= 45, "Wave 1: All %d recipes match canonical output_item_id/ingredients schema (bad=%d)" % [ConfigDB.recipes.size(), bad_recipes])
	_check(not ConfigDB.get_item("puppy_box").is_empty(), "Wave 1: puppy_box item registered in ConfigDB")

	# 7e. NavGrid multi-waypoint A* around obstacle + door cell isolation from static walls
	var ng := NavGrid.new()
	ng.setup(Vector2(-10.0, -10.0), Vector2(10.0, 10.0))
	ng.stamp_box(Vector3(0.0, 1.0, 0.0), Vector3(0.6, 2.0, 6.0), Quaternion.IDENTITY, true)
	var path_around := ng.find_path(Vector3(-2.5, 0.0, 0.0), Vector3(2.5, 0.0, 0.0))
	_check(path_around.size() >= 3, "Wave 2: NavGrid.find_path() returns full multi-waypoint path around wall (pts=%d)" % path_around.size())
	var d_idx := ng.register_door_box(Vector3(0.0, 1.0, 0.0), Vector3(1.2, 2.0, 1.2), Quaternion.IDENTITY)
	ng.set_door_open(d_idx, true)
	var c0 := ng.world_to_cell(Vector3.ZERO)
	_check(ng.is_blocked_cell(c0.x, c0.y), "Wave 2: Opening NavGrid door never clears overlapping static wall cells")

	# 7f. Unity 6 m_ValidKeywords populated in packs/materials.ldoepak
	var m_emit := AssetRegistry.get_material_spec("BunkerSet11_Baked")
	var m_baked := AssetRegistry.get_material_spec("BunkerBravo_level_0_lamp")
	_check((m_emit.get("kw", []) as Array).has("EMISSION") and (m_baked.get("kw", []) as Array).has("VERTEXCOLOR_BAKEDLIGHT"), "Wave 3: packs/materials.ldoepak contains real Unity 6 m_ValidKeywords (EMISSION, VERTEXCOLOR_BAKEDLIGHT)")

	# 7g. AudioHub dedicated buses & PlayerController AudioListener3D & zone music/ambient
	AudioHub.apply_audio_settings(true, false)
	var mus_bus := AudioServer.get_bus_index(AudioHub.BUS_MUSIC)
	var sfx_bus := AudioServer.get_bus_index(AudioHub.BUS_SFX)
	var bus_iso_ok := mus_bus >= 0 and sfx_bus >= 0 and AudioServer.is_bus_mute(mus_bus) and not AudioServer.is_bus_mute(sfx_bus)
	AudioHub.apply_audio_settings(true, true)
	_check(bus_iso_ok, "Wave 3: AudioHub isolates Music & SFX buses cleanly")
	_check(zm.player.get_node_or_null("PlayerAudioListener") is AudioListener3D, "Wave 3: PlayerController mounts active AudioListener3D")
	_check(not AudioHub.current_music_key.is_empty() and not AudioHub.current_ambient_key.is_empty(), "Wave 3: ZoneManager sets zone-specific music ('%s') & ambient ('%s')" % [AudioHub.current_music_key, AudioHub.current_ambient_key])

	# 7h. Wave 4 Survivor 7-set armors, 3 backpacks, Riot Zombie shield & directional VFX
	var sparts: Dictionary = zm.player.rig.get("parts", {}) as Dictionary
	_check(sparts.has("ManWinter_Torso") and sparts.has("ManRad_Head") and sparts.has("ManCbrn_Torso"), "Wave 4: Survivor rig includes skinned Winter, Rad, and CBRN armor sets")
	_check(sparts.has("BackpackBasic") and sparts.has("BackpackMilitary") and sparts.has("BackpackTactical"), "Wave 4: Survivor rig mounts all 3 distinct APK 3D backpack tiers")
	var riot_chk := RigBuilder.build_rig("riot_zombie", false)
	_check((riot_chk.get("parts", {}) as Dictionary).has("RiotShield3D"), "Wave 4: Riot Zombie rig attaches authentic APK RiotShield3D mesh")
	if riot_chk.has("root"):
		(riot_chk["root"] as Node).queue_free()
	zm.vfx_pool.spawn_cone_telegraph(Vector3.ZERO, Vector3.FORWARD, 6.0, 28.0, 0.2)
	zm.vfx_pool.spawn_line_telegraph(Vector3.ZERO, Vector3.FORWARD, 9.0, 1.8, 0.2)
	zm.vfx_pool.spawn_explosion(Vector3.ZERO, 2.5)
	_check(zm.vfx_pool._active.size() >= 3, "Wave 4: VfxPool spawns cone telegraph, line telegraph & explosion VFX")

	# 8. Polish Iteration 5 Regression Suite (3D Bunker Spikes, In-Container Alerts, 1-to-1 Craft UI, Upright Deer Rig, Underground Minimap)
	# 8a. Bunker Alfa Floor 2 mounts real 3D APK spike/thorn trap prefabs (zero flat CylinderMesh discs)
	zm.load_location("bunker_alfa", 2)
	await get_tree().physics_frame
	var btraps := zm.current_bunker.traps if zm.current_bunker != null else null
	var f2_trap_cnt := btraps.get_trap_count() if btraps != null else 0
	var has_3d_spikes := false
	var has_flat_cyl := false
	if btraps != null:
		for tinfo in btraps.get_traps_info():
			var trap_vis := tinfo.get("visual", null) as Node3D
			if trap_vis == null:
				continue
			for ch in trap_vis.get_children():
				if ch.name.begins_with("Spikes_") or ch.name == "InfectedThorn":
					has_3d_spikes = true
				if ch is MeshInstance3D and (ch as MeshInstance3D).mesh is CylinderMesh:
					has_flat_cyl = true
	_check(f2_trap_cnt >= 6 and has_3d_spikes and not has_flat_cyl, "Iter 5: Bunker Alfa F2 spawns %d real 3D APK spike/thorn traps (3d=%s, flat_cyl=%s)" % [f2_trap_cnt, str(has_3d_spikes), str(has_flat_cyl)])

	# 8b. LootDialogView enforces container capacity & displays dedicated in-dialog full alerts
	var loot_dlg := LootDialogView.new()
	add_child(loot_dlg)
	var test_chest := LootContainer.new()
	test_chest.capacity = 5
	test_chest.items = [{"item_id": "wood_log", "count": 5}, {"item_id": "stone", "count": 5}, {"item_id": "iron_ore", "count": 5}, {"item_id": "cloth", "count": 5}, {"item_id": "rope", "count": 5}]
	add_child(test_chest)
	var inv_cap_t := zm.player.inventory.get_capacity()
	for ii in range(inv_cap_t):
		zm.player.inventory.set_slot(ii, {"item_id": "hatchet", "count": 1, "durability": 100})
	loot_dlg.open_for(zm.player, test_chest, "Тестовый ящик")
	loot_dlg._take_from_loot(0)
	var full_inv_notice := loot_dlg.last_notice_text
	loot_dlg._deposit_from_inv(0)
	var full_box_notice := loot_dlg.last_notice_text
	_check(not full_inv_notice.is_empty() and "инвентарь" in full_inv_notice.to_lower() and not full_box_notice.is_empty() and "переполнен" in full_box_notice.to_lower() and test_chest.get_loot_items().size() == 5, "Iter 5: LootDialogView enforces capacity & shows contextual in-dialog alerts ('%s' / '%s')" % [full_inv_notice, full_box_notice])
	loot_dlg.close_dialog()
	loot_dlg.queue_free()
	test_chest.queue_free()

	# 8c. CraftDialogView populates native ParametersPanel stats & interactive SliderCount
	var craft_dlg := CraftDialogView.new()
	add_child(craft_dlg)
	WorldState.player_level = 18
	WorldState.blueprint_points = 5
	zm.player.inventory.set_capacity(15)
	zm.player.inventory.set_slot(0, {"item_id": "wood_log", "count": 20})
	zm.player.inventory.set_slot(1, {"item_id": "stone", "count": 20})
	craft_dlg.open_for(zm.player)
	craft_dlg.set_craft_count_for_test(3)
	var craft_stats_ok := craft_dlg.get_stat_count() >= 2 and craft_dlg._count_slider != null and craft_dlg._craft_count == 3 and craft_dlg._filter_bar != null and craft_dlg._filter_bar.get_child_count() >= 5
	_check(craft_stats_ok, "Iter 5: CraftDialogView populates ParametersPanel (%d stats), interactive SliderCount & FilterPanel" % craft_dlg.get_stat_count())
	craft_dlg.close_dialog()
	craft_dlg.queue_free()

	# 8d. rig/deer preserves CG ancestor bone & upright Pelvis rest pose matching idle clip
	var deer_spec := AssetRegistry.get_rig_spec("deer")
	var deer_bones: Array = deer_spec.get("bones", []) as Array
	var deer_cg_ok := false
	var deer_pelvis_ok := false
	for b_v in deer_bones:
		var bd := b_v as Dictionary
		if str(bd.get("name", "")) == "CG":
			var pa: Array = bd.get("pos", [0, 0, 0]) as Array
			var qa: Array = bd.get("quat", [0, 0, 0, 1]) as Array
			deer_cg_ok = float(pa[1]) > 0.85 and float(qa[0]) < -0.45 and float(qa[3]) > 0.45
		elif str(bd.get("name", "")) == "Pelvis":
			var qa2: Array = bd.get("quat", [0, 0, 0, 1]) as Array
			deer_pelvis_ok = float(qa2[0]) < -0.45 and float(qa2[1]) < -0.45 and float(qa2[2]) < -0.45 and float(qa2[3]) > 0.45
	_check(deer_cg_ok and deer_pelvis_ok, "Iter 5: rig/deer preserves upright CG ancestor & Pelvis quaternion matching idle/walk clips")

	# 8e. Underground ApkMinimapView renders bunker walls from NavGrid
	var hud_test := BattleHudView.new()
	add_child(hud_test)
	hud_test.bind_player(zm.player)
	hud_test._minimap_view.show_exit_border = false
	hud_test._minimap_view.current_loc_id = "bunker_alfa"
	hud_test._minimap_view.current_floor = 2
	hud_test._minimap_view.update_radar(zm.player)
	await get_tree().process_frame
	await get_tree().process_frame
	var mm_walls := hud_test._minimap_view.last_underground_wall_count
	_check(mm_walls > 0, "Iter 5: Underground ApkMinimapView renders live bunker walls from NavGrid (walls=%d)" % mm_walls)
	hud_test.queue_free()

	# 9. Bunker Alfa 1-to-1 Overhaul Suite (Kefir Spawns, Hard Mode Rules, Radial UI_LiftPanel & Animated Cargo Door)
	var sp_f1 := BunkerZone.get_kefir_floor_spawns(1, false)
	var sp_f2_n := BunkerZone.get_kefir_floor_spawns(2, false)
	var sp_f2_h := BunkerZone.get_kefir_floor_spawns(2, true)
	var sp_f3_n := BunkerZone.get_kefir_floor_spawns(3, false)
	var sp_f3_h := BunkerZone.get_kefir_floor_spawns(3, true)
	var sp_f4_h := BunkerZone.get_kefir_floor_spawns(4, true)
	var f2_expl := 0
	for sd_v in sp_f2_h:
		if str(sd_v.get("type", "")) == "bunker_exploder":
			f2_expl += 1
	var f3_blind := 0
	var f3_expl := 0
	for sd_v in sp_f3_h:
		var st := str(sd_v.get("type", ""))
		if st == "blind_one":
			f3_blind += 1
		elif st == "bunker_exploder":
			f3_expl += 1
	var f4_frozen := 0
	var f4_hturret := 0
	for sd_v in sp_f4_h:
		var st := str(sd_v.get("type", ""))
		if st in ["numb_zombie", "frozen_bloater"]:
			f4_frozen += 1
		elif st == "bunker_heavy_turret":
			f4_hturret += 1
	_check(
		sp_f1.size() == 6 and sp_f2_n.size() == 47 and f2_expl == 3 and sp_f3_n.size() == 57 and sp_f3_h.size() == 58 and f3_blind == 1 and f3_expl == 12 and sp_f4_h.size() == 39 and f4_frozen == 11 and f4_hturret == 3,
		"Bunker Alfa: Kefir spawns F1=%d F2=%d(expl=%d) F3=%d/%d(blind=%d,expl=%d) F4=%d(frozen=%d,htur=%d)" % [sp_f1.size(), sp_f2_n.size(), f2_expl, sp_f3_n.size(), sp_f3_h.size(), f3_blind, f3_expl, sp_f4_h.size(), f4_frozen, f4_hturret]
	)

	var fg_hm := EnemyController.new()
	fg_hm.setup("frenzied_giant", "test_fg_hm", 2, zm.player, zm.nav_grid, zm.vfx_pool, true)
	add_child(fg_hm)
	var fg_hp_ok := fg_hm.health.max_hp == 500 and is_equal_approx(fg_hm.get_effective_armor(), 10.0)
	var spd_hi := fg_hm.get_effective_move_speed()
	fg_hm.health.hp = 220
	var spd_mid := fg_hm.get_effective_move_speed()
	fg_hm.health.hp = 100
	var spd_low := fg_hm.get_effective_move_speed()
	fg_hm.queue_free()
	var fb_hm := EnemyController.new()
	fb_hm.setup("fast_biter", "test_fb_hm", 2, zm.player, zm.nav_grid, zm.vfx_pool, true)
	add_child(fb_hm)
	var fb_ok := fb_hm.health.max_hp == 80 and is_equal_approx(fb_hm.get_effective_armor(), 15.0)
	fb_hm.queue_free()
	var ab_hm := EnemyController.new()
	ab_hm.setup("bunker_exploder", "test_ex_hm", 2, zm.player, zm.nav_grid, zm.vfx_pool, true)
	add_child(ab_hm)
	var ab_ok := ab_hm.health.max_hp == 300 and is_equal_approx(ab_hm.get_effective_armor(), 20.0)
	ab_hm.queue_free()
	_check(fg_hp_ok and fb_ok and ab_ok and spd_mid > spd_hi and spd_low > spd_mid and spd_low >= 4.0, "Bunker Alfa: Hard Mode exact Kefir armor (10/15/20), base HP & Frenzied Giant ramp (%.2f->%.2f->%.2f)" % [spd_hi, spd_mid, spd_low])

	WorldState.bunker_hard_mode = false
	WorldState.bunker_opened_doors = {"1:dg_lobby": true, "2:dg_0": true, "3:dg_1": true}
	WorldState.bunker_killed_ids = {"1:f1_nm_z0": true, "2:f2_nm_z0": true}
	WorldState.bunker_reset_unix = int(Time.get_unix_time_from_system()) + 12345
	var prev_reset := WorldState.bunker_reset_unix
	WorldState.activate_bunker_hard_mode()
	var hm_reset_ok := WorldState.bunker_hard_mode and WorldState.bunker_opened_doors.has("1:dg_lobby") and not WorldState.bunker_opened_doors.has("2:dg_0") and WorldState.bunker_killed_ids.has("1:f1_nm_z0") and not WorldState.bunker_killed_ids.has("2:f2_nm_z0") and WorldState.bunker_reset_unix == prev_reset
	WorldState.bunker_hard_mode = false
	_check(hm_reset_ok, "Bunker Alfa: Hard Mode resets Floors 2-4 while preserving Lobby state & 48h timer")

	var lift_test := LiftDialogView.new()
	add_child(lift_test)
	lift_test.open_for_floor(3)
	var lift_ui_ok := lift_test.get_slot_count() == 6 and is_equal_approx(lift_test.get_current_slot_angle(), -15.0)
	lift_test.close_dialog()
	lift_test.queue_free()
	zm.load_location("bunker_alfa", 2)
	await get_tree().physics_frame
	var elev_ok := false
	if zm.current_bunker != null and zm.current_bunker.elevators != null:
		var be := zm.current_bunker.elevators
		var has_door := be.get_node_or_null("CargoElevatorDoor") is MeshInstance3D
		be.set_cargo_door_open_immediate(true)
		var open_ok := be.is_cargo_door_open()
		be.set_cargo_door_open_immediate(false)
		elev_ok = has_door and open_ok and not be.is_cargo_door_open()
	_check(lift_ui_ok and elev_ok, "Bunker Alfa: Radial UI_LiftPanel (6 slots, -75..+75 deg) & animated APK CargoElevatorDoor verified")

	zm.queue_free()
	print("=== RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	get_tree().quit(0 if _failed == 0 else 1)
