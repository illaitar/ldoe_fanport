extends Node
## Standalone headless Godot 4.8 verification suite for Bunker Bravo, IL2CPP Radiation,
## Lobby Terminals (5 buffs, max 2 active), 3 Bosses (Liquidator, Dr. Dread, Cocoon), and UI.

const BunkerBravoZone = preload("res://src/world/BunkerBravoZone.gd")
const BravoTerminalView = preload("res://src/ui/views/BravoTerminalView.gd")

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


func _make_test_player(nav: NavGrid, vfx: VfxPool) -> PlayerController:
	var p := PlayerController.new()
	p.nav_grid = nav
	p.vfx_pool = vfx
	add_child(p)
	p.global_position = Vector3.ZERO
	p.health.reset(100)
	return p


func _run_all() -> void:
	SaveStore.disabled_for_tests = true
	print("=== BUNKER BRAVO & RADIATION VERIFICATION SUITE ===")
	BunkerBravoZone.register_runtime_configs()
	BunkerBravoZone.reset_bravo_state()

	# 1. Verify compiled Bravo scenes JSON & 0 missing meshes against packs/meshes.ldoepak
	var json_path := ProjectSettings.globalize_path("res://../scratch/bravo_scenes_compiled.json")
	_check(FileAccess.file_exists(json_path), "scratch/bravo_scenes_compiled.json exists")
	var parsed: Variant = JSON.parse_string(FileAccess.get_file_as_string(json_path)) if FileAccess.file_exists(json_path) else {}
	_check(parsed is Dictionary and (parsed as Dictionary).has("scenes"), "Compiled JSON parses with 'scenes' dict")
	var scenes: Dictionary = (parsed as Dictionary).get("scenes", {}) as Dictionary
	var summary: Dictionary = (parsed as Dictionary).get("summary", {}) as Dictionary

	var expected_scenes := ["bravo_surface", "bravo_lobby", "bravo_floor2", "bravo_floor3", "bravo_floor4"]
	var total_meshes := 0
	var missing_meshes := 0
	for sid in expected_scenes:
		_check(scenes.has(sid), "Scene '%s' present in compiled JSON" % sid)
		if not scenes.has(sid):
			continue
		var sc := scenes[sid] as Dictionary
		var st := summary.get(sid, {}) as Dictionary
		_check(int(st.get("missing_meshes", 1)) == 0, "%s compiler summary missing_meshes == 0" % sid)
		_check(int(st.get("unreachable", 1)) == 0, "%s compiler summary unreachable == 0" % sid)
		_check(int(st.get("doors_bad", 1)) == 0, "%s compiler summary doors_bad == 0" % sid)
		for bucket_key in ["render_items", "doors"]:
			for it_v in (sc.get(bucket_key, []) as Array):
				if it_v is Dictionary:
					var mk := str((it_v as Dictionary).get("mesh", ""))
					if not mk.is_empty():
						total_meshes += 1
						if AssetRegistry.get_mesh(mk) == null:
							missing_meshes += 1
	_check(total_meshes >= 950 and missing_meshes == 0, "All %d Bravo scene meshes decode via AssetRegistry (missing=%d)" % [total_meshes, missing_meshes])

	# 2. Verify 100% APK sprites & audio for all new Bravo items, location, and terminals
	var broken_sprites := 0
	for iid in BunkerBravoZone.NEW_ITEMS_SNIPPET.keys():
		var sk := str((BunkerBravoZone.NEW_ITEMS_SNIPPET[iid] as Dictionary).get("icon_sprite", ""))
		if sk.is_empty() or AssetRegistry.get_sprite(sk).is_empty():
			broken_sprites += 1
			printerr("    missing item sprite: %s -> %s" % [iid, sk])
	for bid in BunkerBravoZone.TERMINAL_BUFF_SPECS.keys():
		var sk2 := str((BunkerBravoZone.TERMINAL_BUFF_SPECS[bid] as Dictionary).get("icon_sprite", ""))
		if sk2.is_empty() or AssetRegistry.get_sprite(sk2).is_empty():
			broken_sprites += 1
			printerr("    missing terminal sprite: %s -> %s" % [bid, sk2])
	var loc_spr := str((BunkerBravoZone.NEW_LOCATION_SNIPPET["bunker_bravo"] as Dictionary).get("preview_sprite", ""))
	if AssetRegistry.get_sprite(loc_spr).is_empty():
		broken_sprites += 1
	_check(broken_sprites == 0, "100%% of %d Bravo items + 5 terminals + location resolve to real APK sprites" % BunkerBravoZone.NEW_ITEMS_SNIPPET.size())
	_check(
		AssetRegistry.get_audio("sounds_bravo_tumbler_switch") != null
		and AssetRegistry.get_audio("sounds_bunker_bravo_elevator") != null
		and AssetRegistry.get_audio("sounds_bravo_cocoon_baby_detonate") != null
		and AssetRegistry.get_audio("sounds_bravo_zombie_pod_boss_spit") != null,
		"Bravo APK audio streams load cleanly"
	)

	var vfx := VfxPool.new()
	add_child(vfx)
	var nav := NavGrid.new()
	var player := _make_test_player(nav, vfx)

	# 3. Verify Surface & Lobby scene instantiation
	var surf_zone: Node3D = BunkerBravoZone.new()
	add_child(surf_zone)
	var surf_spawn: Vector3 = surf_zone.build_floor(0, player, vfx, nav, scenes.get("bravo_surface", {}) as Dictionary)
	_check(surf_spawn.distance_to(Vector3(0.0, 0.0, -14.0)) < 1.0, "bravo_surface spawns cleanly at KPP entrance")
	surf_zone.queue_free()

	var lobby_zone: Node3D = BunkerBravoZone.new()
	add_child(lobby_zone)
	var lobby_spawn: Vector3 = lobby_zone.build_floor(1, player, vfx, nav, scenes.get("bravo_lobby", {}) as Dictionary)
	_check(lobby_zone.get_node_or_null("StaticWorld") != null, "bravo_lobby instantiates compiled APK geometry")
	var lobby_cell := nav.world_to_cell(lobby_spawn)
	_check(not nav.is_blocked_cell(lobby_cell.x, lobby_cell.y), "bravo_lobby spawn %s is walkable in NavGrid" % str(lobby_spawn))
	lobby_zone.queue_free()

	# 4. Verify Radiation max-HP reduction, CBRN/Rad suit mitigation & Anti-Rad pill/ampoule cure
	BunkerBravoZone.reset_bravo_state()
	player.equipment.set_slot("head", {})
	player.equipment.set_slot("torso", {})
	player.equipment.set_slot("legs", {})
	player.equipment.set_slot("feet", {})
	player.health.reset(100)
	var rad_zone: Node3D = BunkerBravoZone.new()
	add_child(rad_zone)
	var f2_spawn: Vector3 = rad_zone.build_floor(2, player, vfx, nav, scenes.get("bravo_floor2", {}) as Dictionary)
	player.global_position = f2_spawn
	for _s in range(20):
		rad_zone.tick_radiation(1.0)
	var unarmored_rad: float = BunkerBravoZone.radiation_level
	var unarmored_mhp: int = player.health.max_hp
	_check(unarmored_rad > 25.0, "Floor 2 unarmored 20s radiation builds up (rad=%.1f%%)" % unarmored_rad)
	_check(unarmored_mhp < 100 and unarmored_mhp >= 10, "Radiation reduces player Max HP cap (100 -> %d)" % unarmored_mhp)
	_check(player.health.hp <= player.health.max_hp, "Radiation clamps current HP <= effective Max HP (%d <= %d)" % [player.health.hp, player.health.max_hp])

	_check(BunkerBravoZone.compute_effective_max_hp(100, 100.0) == 10, "100%% radiation caps base 100 Max HP down to 10 HP")

	player.inventory.add_item("antirad_pills", 2)
	var rad_before_pill: float = BunkerBravoZone.radiation_level
	var mhp_before_pill: int = player.health.max_hp
	var pill_ok: bool = rad_zone.use_antirad_item(player, "antirad_pills", true)
	_check(pill_ok and BunkerBravoZone.radiation_level < rad_before_pill, "Anti-Rad pills reduce radiation (%.1f -> %.1f)" % [rad_before_pill, BunkerBravoZone.radiation_level])
	_check(player.health.max_hp > mhp_before_pill, "Anti-Rad pills restore Max HP cap (%d -> %d)" % [mhp_before_pill, player.health.max_hp])
	_check(player.inventory.count_item("antirad_pills") == 1, "Anti-Rad pills consume 1 stack from inventory")

	BunkerBravoZone.radiation_level = 85.0
	rad_zone.tick_radiation(0.01)
	player.inventory.add_item("antirad_ampoule", 1)
	var amp_ok: bool = rad_zone.use_antirad_item(player, "antirad_ampoule", true)
	_check(amp_ok and is_equal_approx(BunkerBravoZone.radiation_level, 0.0) and player.health.max_hp >= 100, "Anti-Rad ampoule clears 100%% radiation and restores full Max HP (%d)" % player.health.max_hp)

	BunkerBravoZone.reset_bravo_state()
	player.health.reset(100)
	player.equipment.set_slot("torso", {"item_id": "rad_suit", "count": 1, "durability": 140})
	_check(is_equal_approx(BunkerBravoZone.compute_player_rad_resist(player), 0.55), "Rad Suit grants 55%% radiation mitigation")
	player.equipment.set_slot("torso", {"item_id": "cbrn_suit", "count": 1, "durability": 220})
	var cbrn_resist: float = BunkerBravoZone.compute_player_rad_resist(player)
	_check(cbrn_resist >= 0.74, "CBRN suit grants >=75%% radiation resistance (%.0f%%)" % (cbrn_resist * 100.0))
	for _s2 in range(20):
		rad_zone.tick_radiation(1.0)
	var cbrn_rad: float = BunkerBravoZone.radiation_level
	_check(cbrn_rad < unarmored_rad * 0.35, "CBRN suit cuts 20s radiation accumulation by >=65%% (%.1f vs %.1f)" % [cbrn_rad, unarmored_rad])

	player.equipment.set_slot("head", {"item_id": "cbrn_helmet", "count": 1, "durability": 200})
	player.equipment.set_slot("torso", {"item_id": "cbrn_jacket", "count": 1, "durability": 200})
	player.equipment.set_slot("legs", {"item_id": "cbrn_pants", "count": 1, "durability": 200})
	player.equipment.set_slot("feet", {"item_id": "cbrn_boots", "count": 1, "durability": 200})
	_check(is_equal_approx(BunkerBravoZone.compute_player_rad_resist(player), 0.80), "Full 4-piece CBRN set provides 80%% radiation mitigation")
	rad_zone.queue_free()

	# 5. Verify Bravo Terminal 2-Buff Cap & Live Effects on Turrets / Patrols / Locks / Vents / Water
	BunkerBravoZone.reset_bravo_state()
	_check(BunkerBravoZone.repair_terminal("opening_locks", null, true), "Repair terminal 'opening_locks' succeeds")
	_check(BunkerBravoZone.repair_terminal("ventilation_clearance", null, true), "Repair terminal 'ventilation_clearance' succeeds")
	_check(BunkerBravoZone.repair_terminal("water_pumps", null, true), "Repair terminal 'water_pumps' succeeds")
	_check(BunkerBravoZone.toggle_terminal_buff("turret_deactivation"), "Activate buff #1 (turret_deactivation)")
	_check(BunkerBravoZone.toggle_terminal_buff("patrol_cancel"), "Activate buff #2 (patrol_cancel)")
	_check(not BunkerBravoZone.toggle_terminal_buff("opening_locks"), "Activating 3rd buff is blocked by 2-buff energy cap")
	_check(BunkerBravoZone.get_active_buff_count() == 2, "Active buff count strictly capped at 2")

	BunkerBravoZone.active_terminal_buffs.clear()
	var z_base: Node3D = BunkerBravoZone.new()
	add_child(z_base)
	z_base.build_floor(2, player, vfx, nav, scenes.get("bravo_floor2", {}) as Dictionary)
	var base_turrets: int = z_base.spawned_turrets.size()
	var base_patrols: int = z_base.spawned_patrols.size()
	var base_vents: int = z_base.get_active_hazard_count("vent_spores")
	var base_water: int = z_base.get_active_hazard_count("rad_water")
	var locked_gid: String = z_base.locked_room_doors[0] if not z_base.locked_room_doors.is_empty() else ""
	_check(base_turrets == 2 and base_patrols == 3, "Floor 2 baseline spawns 2 turrets & 3 patrol enemies")
	_check(not locked_gid.is_empty() and not z_base.try_open_door(locked_gid, player), "Locked Bravo storage door blocks entry without 'opening_locks'")
	_check(base_vents == 2 and base_water == 1, "Floor 2 baseline spawns 2 vent hazards & 1 rad_water hazard")
	z_base.queue_free()

	BunkerBravoZone.active_terminal_buffs.clear()
	BunkerBravoZone.toggle_terminal_buff("turret_deactivation")
	BunkerBravoZone.toggle_terminal_buff("patrol_cancel")
	var z_tp: Node3D = BunkerBravoZone.new()
	add_child(z_tp)
	z_tp.build_floor(2, player, vfx, nav, scenes.get("bravo_floor2", {}) as Dictionary)
	_check(z_tp.spawned_turrets.size() == 0, "turret_deactivation removes all Floor 2 turrets (2 -> 0)")
	_check(z_tp.spawned_patrols.size() == 0, "patrol_cancel removes all Floor 2 patrols (3 -> 0)")
	z_tp.queue_free()

	BunkerBravoZone.active_terminal_buffs.clear()
	BunkerBravoZone.toggle_terminal_buff("opening_locks")
	BunkerBravoZone.toggle_terminal_buff("water_pumps")
	var z_lw: Node3D = BunkerBravoZone.new()
	add_child(z_lw)
	z_lw.build_floor(2, player, vfx, nav, scenes.get("bravo_floor2", {}) as Dictionary)
	_check(not z_lw.locked_room_doors.is_empty() and z_lw.is_door_open(z_lw.locked_room_doors[0]), "opening_locks unlocks Floor 2 sealed bonus loot room")
	_check(z_lw.get_active_hazard_count("rad_water") == 0, "water_pumps drains Floor 2 rad_water hazards (1 -> 0)")
	z_lw.queue_free()

	BunkerBravoZone.active_terminal_buffs.clear()
	BunkerBravoZone.toggle_terminal_buff("ventilation_clearance")
	var z_vc: Node3D = BunkerBravoZone.new()
	add_child(z_vc)
	z_vc.build_floor(2, player, vfx, nav, scenes.get("bravo_floor2", {}) as Dictionary)
	_check(z_vc.get_active_hazard_count("vent_spores") == 0, "ventilation_clearance clears Floor 2 vent spore hazards (2 -> 0)")
	z_vc.queue_free()

	# 6. Verify all 3 Floor Bosses: Liquidator (F2), Dr. Dread (F3), Cocoon (F4)
	BunkerBravoZone.active_terminal_buffs.clear()
	var z_f2: Node3D = BunkerBravoZone.new()
	add_child(z_f2)
	z_f2.build_floor(2, player, vfx, nav, scenes.get("bravo_floor2", {}) as Dictionary)
	var liq: EnemyController = z_f2.active_boss
	_check(liq != null and liq.enemy_id == "liquidator" and liq.health.max_hp == 1000, "Floor 2 Liquidator spawns with 1000 HP")
	player.health.reset(100)
	player.global_position = liq.global_position + Vector3(2.0, 0.0, 0.0)
	liq.call("spawn_acid_puddle", player.global_position)
	_check((liq.get("active_acid_puddles") as Array).size() == 1, "Liquidator spawns persistent acid puddle")
	var hp_pre_acid := player.health.hp
	liq.call("tick_boss_mechanics", 0.95)
	_check(player.health.hp < hp_pre_acid, "Liquidator acid puddle damages player standing inside (%d -> %d)" % [hp_pre_acid, player.health.hp])
	liq.receive_damage(1200, false, player, 0.0)
	_check(str(liq.get("boss_phase")) == "enrage_rush", "Liquidator enters 'enrage_rush' phase below 50%% HP (hp=%d)" % liq.health.hp)
	liq.call("trigger_liquidator_rush")
	_check(bool(liq.get("rush_active")) and int(liq.get("rush_count")) >= 1, "Liquidator triggers Rush charge attack")
	liq.receive_damage(4000, false, player, 1.0)
	_check(not liq.is_alive_enemy() and not liq.get_loot_items().is_empty(), "Liquidator death drops Bravo elite corpse loot (%d stacks)" % liq.get_loot_items().size())
	z_f2.queue_free()

	var z_f3: Node3D = BunkerBravoZone.new()
	add_child(z_f3)
	z_f3.build_floor(3, player, vfx, nav, scenes.get("bravo_floor3", {}) as Dictionary)
	var dread: EnemyController = z_f3.active_boss
	_check(dread != null and dread.enemy_id == "dr_dread" and dread.health.max_hp == 1500, "Floor 3 Dr. Dread spawns with 1500 HP")
	var adds_n: int = int(dread.call("summon_dread_adds", 2))
	_check(adds_n == 2 and (dread.get("summoned_adds") as Array).size() == 2, "Dr. Dread summons 2 riot/spewer adds")
	dread.receive_damage(700, false, player, 1.0)
	_check(bool(dread.get("healing_pod_active")) and str(dread.get("boss_phase")) == "healing_pod", "Dr. Dread activates Healing Pod at <=65%% HP")
	var dread_hp_before_heal := dread.health.hp
	dread.call("tick_boss_mechanics", 1.3)
	_check(dread.health.hp > dread_hp_before_heal, "Dr. Dread Healing Pod regenerates boss HP (%d -> %d)" % [dread_hp_before_heal, dread.health.hp])
	_check(bool(dread.call("damage_healing_pod", 200)) and not bool(dread.get("healing_pod_active")), "Destroying Healing Pod stops Dr. Dread regeneration")
	dread.receive_damage(5000, false, player, 1.0)
	_check(not dread.is_alive_enemy() and not dread.get_loot_items().is_empty(), "Dr. Dread death drops Bravo Floor 3 elite loot (%d stacks)" % dread.get_loot_items().size())
	z_f3.queue_free()

	var z_f4: Node3D = BunkerBravoZone.new()
	add_child(z_f4)
	z_f4.build_floor(4, player, vfx, nav, scenes.get("bravo_floor4", {}) as Dictionary)
	var coc: EnemyController = z_f4.active_boss
	_check(coc != null and coc.enemy_id == "cocoon" and coc.health.max_hp == 2000, "Floor 4 Cocoon spawns with 2000 HP")
	player.global_position = coc.global_position + Vector3(2.0, 0.0, 0.0)
	BunkerBravoZone.radiation_level = 0.0
	coc.call("trigger_cocoon_toxic_burst")
	_check(int(coc.get("toxic_burst_count")) == 1 and BunkerBravoZone.radiation_level > 0.0, "Cocoon Toxic Burst fires and inflicts radiation spike")
	var unshielded_hit: int = coc.receive_damage(1100, false, player, 0.0)
	_check(bool(coc.get("shield_active")) and str(coc.get("boss_phase")) == "shielded_phase", "Cocoon enters Shielded Phase at <=70%% HP (unshielded_hit=%d, hp=%d)" % [unshielded_hit, coc.health.hp])
	_check((coc.get("summoned_adds") as Array).size() >= 2, "Cocoon Shielded Phase spawns exploding cocoon_baby parasites (%d)" % (coc.get("summoned_adds") as Array).size())
	var shielded_hit: int = coc.receive_damage(200, false, player, 0.0)
	_check(shielded_hit <= 40, "Cocoon shield armor (95) heavily reduces incoming damage (200 -> %d)" % shielded_hit)
	coc.set("shield_active", false)
	coc.receive_damage(5000, false, player, 1.0)
	_check(not coc.is_alive_enemy() and not coc.get_loot_items().is_empty(), "Cocoon death drops Bravo Floor 4 elite loot (%d stacks)" % coc.get_loot_items().size())
	_check(z_f4.spawned_chests.size() >= 3 and not z_f4.spawned_chests[1].get_loot_items().is_empty(), "Bravo Floor 4 elite chests spawn populated with ATV/Gas/Carbon/Lead loot")

	# 7. Verify BravoTerminalView UI instantiation, buff toggle, floor selection & live Radiation HUD
	var ui: CanvasLayer = BravoTerminalView.new()
	add_child(ui)
	ui.call("bind_zone", z_f4, player)
	ui.call("open_terminal", 1, player)
	ui.call("update_radiation_hud", 52.0, 53, 100, 2.4)
	_check((ui.get("_dialog_root") as Control).visible and (ui.get("_rad_hud") as Control).visible, "BravoTerminalView opens terminal panel and displays live Radiation HUD")
	_check((ui.get("_buff_rows") as Dictionary).size() == 5 and (ui.get("_floor_btns") as Dictionary).size() == 5, "BravoTerminalView builds all 5 buff rows and all 5 floor lift buttons")
	ui.call("close_dialog")
	_check(not (ui.get("_dialog_root") as Control).visible, "BravoTerminalView closes dialog cleanly")
	ui.queue_free()
	z_f4.queue_free()

	print("=== BUNKER BRAVO TEST RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	get_tree().quit(0 if _failed == 0 else 1)
