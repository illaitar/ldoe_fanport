extends SceneTree

var _passed: int = 0
var _failed: int = 0


class MockEnemy extends Node3D:
	var hp: int = 80
	var max_hp: int = 80

	func is_alive_enemy() -> bool:
		return hp > 0

	func receive_damage(amount: int, _is_crit: bool = false, _attacker: Node3D = null, _armor_pen: float = 0.0) -> int:
		var dealt := mini(hp, maxi(1, amount))
		hp -= dealt
		return dealt


func _check(cond: bool, label: String) -> void:
	if cond:
		_passed += 1
		print("  [PASS] ", label)
	else:
		_failed += 1
		printerr("  [FAIL] ", label)


func _initialize() -> void:
	call_deferred("_run_all")


func _run_all() -> void:
	var save_store := root.get_node("SaveStore")
	var asset_reg := root.get_node("AssetRegistry")
	var config_db := root.get_node("ConfigDB")
	save_store.set("disabled_for_tests", true)

	var InvComp: GDScript = load("res://src/ecs/InventoryComp.gd")
	var FurnSys: GDScript = load("res://src/gameplay/BaseFurnitureSystem.gd")
	var ModSys: GDScript = load("res://src/gameplay/WeaponModSystem.gd")
	var AdvViews: GDScript = load("res://src/ui/views/BaseAdvancedViews.gd")

	FurnSys.register_missing_config_items()
	print("=== BASE FURNITURE, STATIONS & WEAPON MODS TEST SUITE ===")

	var host := Node3D.new()
	root.add_child(host)

	var sys = FurnSys.new()
	host.add_child(sys)

	var inv = InvComp.new()
	host.add_child(inv)
	inv.set_capacity(30)

	# 1. Verify all new items & weapon mod sprites resolve to real APK ASTC sprites
	var missing_item_sprites := 0
	for iid in FurnSys.NEW_ITEMS_SNIPPET.keys():
		var sk := str((FurnSys.NEW_ITEMS_SNIPPET[iid] as Dictionary).get("icon_sprite", ""))
		if asset_reg.call("get_sprite", sk).is_empty() and asset_reg.call("get_texture", sk) == null:
			missing_item_sprites += 1
	_check(missing_item_sprites == 0, "All %d new furniture/station item sprites resolve to real APK sprites" % FurnSys.NEW_ITEMS_SNIPPET.size())

	var missing_mod_sprites := 0
	for mid in ModSys.MOD_CATALOG.keys():
		var sk := str((ModSys.MOD_CATALOG[mid] as Dictionary).get("icon", ""))
		if asset_reg.call("get_sprite", sk).is_empty() and asset_reg.call("get_texture", sk) == null:
			missing_mod_sprites += 1
	_check(missing_mod_sprites == 0, "All %d weapon mod sprites resolve to real APK sprites" % ModSys.MOD_CATALOG.size())

	# 2. Floor requirement enforcement (indoor requires floor >= 1; outdoor allows bare grass or floor; prevents overlap)
	var test_tiles := {
		"0,0": {"floor": 1},
		"1,0": {"floor": 1},
		"0,1": {"floor": 2},
		"-1,0": {"floor": 1},
		"-1,-1": {"floor": 1},
	}
	_check(not sys.can_place_furniture("small_box", 3, 3, test_tiles), "Indoor small_box blocked on bare grass (floor=0)")
	_check(not sys.can_place_furniture("recycler", 3, 3, test_tiles), "Indoor recycler blocked on bare grass (floor=0)")
	_check(not sys.can_place_furniture("gunsmith_bench", 3, 3, test_tiles), "Indoor gunsmith_bench blocked on bare grass (floor=0)")
	_check(not sys.can_place_furniture("wood_workbench", 3, 3, test_tiles), "Indoor wood_workbench blocked on bare grass (floor=0)")
	_check(not sys.can_place_furniture("smeltery", 3, 3, test_tiles), "Indoor smeltery blocked on bare grass (floor=0)")
	_check(not sys.can_place_furniture("sewing_table", 3, 3, test_tiles), "Indoor sewing_table blocked on bare grass (floor=0)")
	_check(not sys.can_place_furniture("radio_station", 3, 3, test_tiles), "Indoor radio_station blocked on bare grass (floor=0)")
	_check(sys.can_place_furniture("small_box", 0, 0, test_tiles), "Indoor small_box allowed on floor >= 1")
	_check(sys.can_place_furniture("campfire", 4, 4, test_tiles), "Outdoor campfire allowed on bare grass")
	_check(sys.can_place_furniture("acid_bath", 4, 3, test_tiles), "Outdoor acid_bath allowed on bare grass")
	_check(sys.can_place_furniture("spike_trap", 5, 0, test_tiles), "Outdoor spike_trap allowed on bare grass")
	_check(sys.can_place_furniture("rain_catcher", 0, 0, test_tiles), "Outdoor rain_catcher also allowed on floor")
	_check(not sys.can_place_furniture("campfire", 99, 0, test_tiles), "Out-of-bounds grid cell rejected")

	# 3. Free placement, overlap block, rotation, movement, and pack (blocking pack on non-empty chest!)
	inv.add_item("small_box", 1)
	var box_fid: String = sys.place_furniture("small_box", 0, 0, 0, test_tiles, inv)
	_check(not box_fid.is_empty() and inv.count_item("small_box") == 0, "Placed small_box from inventory on (0,0)")
	_check(not sys.can_place_furniture("recycler", 0, 0, test_tiles), "Cell overlap strictly prevented on occupied (0,0)")
	_check(sys.rotate_furniture(box_fid, 1) and int((sys.furniture[box_fid] as Dictionary)["rot_step"]) == 1, "Rotate furniture 90 deg increments rot_step cleanly")
	_check(not sys.move_furniture(box_fid, 4, 4, -1, test_tiles), "Move indoor chest onto bare grass rejected")
	_check(sys.move_furniture(box_fid, 1, 0, 2, test_tiles) and int((sys.furniture[box_fid] as Dictionary)["gx"]) == 1 and int((sys.furniture[box_fid] as Dictionary)["rot_step"]) == 2, "Move indoor chest to valid floor cell (1,0) with rotation succeeds")

	var added_to_box: int = sys.chest_add_item(box_fid, "wood_log", 15)
	_check(added_to_box == 15, "Added 15 wood_log into small_box")
	_check(not sys.pack_furniture(box_fid, inv), "Packing non-empty chest is strictly blocked")

	var camp_fid: String = sys.place_furniture("campfire", 4, 4, 0, test_tiles)
	_check(not camp_fid.is_empty() and sys.pack_furniture(camp_fid, inv) and inv.count_item("campfire") == 1 and not sys.furniture.has(camp_fid), "Packing empty campfire returns item to inventory and removes station")

	# 4. Upgradable Chests: Tier 1 (15) -> Tier 2 (25) -> Tier 3 (45) -> Tier 4 (75) preserving items!
	sys.chest_add_item(box_fid, "ak47", 1, 88)
	_check(sys.get_chest_capacity(box_fid) == 15, "Tier 1 small_box has 15 slots")
	inv.add_item("pine_plank", 25)
	inv.add_item("nails", 10)
	inv.add_item("iron_bar", 10)
	inv.add_item("bolts", 15)
	inv.add_item("iron_plate", 30)
	inv.add_item("oak_plank", 20)
	inv.add_item("steel_plate", 15)

	var up1: bool = sys.upgrade_chest(box_fid, inv)
	_check(up1 and sys.get_chest_capacity(box_fid) == 25 and str((sys.furniture[box_fid] as Dictionary)["kind"]) == "chest", "Chest upgraded Tier 1->2 (chest, 25 slots)")
	var up2: bool = sys.upgrade_chest(box_fid, inv)
	_check(up2 and sys.get_chest_capacity(box_fid) == 45 and str((sys.furniture[box_fid] as Dictionary)["kind"]) == "trunk", "Chest upgraded Tier 2->3 (trunk, 45 slots)")
	var up3: bool = sys.upgrade_chest(box_fid, inv)
	_check(up3 and sys.get_chest_capacity(box_fid) == 75 and str((sys.furniture[box_fid] as Dictionary)["kind"]) == "rack", "Chest upgraded Tier 3->4 (rack, 75 slots)")
	_check(not sys.upgrade_chest(box_fid, inv), "Chest refuses upgrade past Tier 4 max")
	var preserved: Array = sys.get_chest_items(box_fid)
	var found_wood := false
	var found_ak := false
	for it in preserved:
		if str(it["item_id"]) == "wood_log" and int(it["count"]) == 15:
			found_wood = true
		if str(it["item_id"]) == "ak47" and int(it["durability"]) == 88:
			found_ak = true
	_check(found_wood and found_ak, "All chest items & exact durability preserved through Tier 1->4 upgrades")

	# 5. Working Recycler: category XP level-up, yield chance scaling, output collection & durability scaling
	var rec_fid: String = sys.place_furniture("recycler", 0, 0, 0, test_tiles)
	_check(not rec_fid.is_empty(), "Recycler placed on floor (0,0)")
	var rec_inv = InvComp.new()
	host.add_child(rec_inv)
	rec_inv.set_capacity(20)
	rec_inv.add_item("transistor", 4)
	var prev_lv1: Dictionary = sys.get_recycler_preview("transistor")
	var ch_lv1 := float((prev_lv1["outputs"][2] as Dictionary)["chance"])
	_check(sys.recycler_insert_item(rec_fid, rec_inv, 0) and rec_inv.count_item("transistor") == 0, "Inserted 4 transistors into Recycler")

	var det_rng := RandomNumberGenerator.new()
	det_rng.seed = 424242
	var rec_done: int = sys.recycler_tick(rec_fid, 125.0, det_rng)
	var elec_skill: Dictionary = sys.get_recycler_skill("electronics")
	var prev_lv_after: Dictionary = sys.get_recycler_preview("transistor")
	var ch_lv_after := float((prev_lv_after["outputs"][2] as Dictionary)["chance"])
	var collected_rec: int = sys.recycler_collect_output(rec_fid, rec_inv)
	_check(rec_done == 4, "Recycler processed all 4 transistors in 125s (done=%d)" % rec_done)
	_check(int(elec_skill["level"]) >= 3, "Recycler electronics category leveled up cleanly (Lv.%d, XP=%d)" % [int(elec_skill["level"]), int(elec_skill["xp"])])
	_check(ch_lv_after > ch_lv1, "Higher Recycler skill strictly increases rare copper_bar yield chance (%.3f -> %.3f)" % [ch_lv1, ch_lv_after])
	_check(collected_rec > 0, "Collected recycled salvage resources into inventory (count=%d)" % collected_rec)

	var glock_full: Dictionary = sys.get_recycler_preview("glock", 100)
	var glock_half: Dictionary = sys.get_recycler_preview("glock", 50)
	var gf_ch := float((glock_full["outputs"][0] as Dictionary)["chance"])
	var gh_ch := float((glock_half["outputs"][0] as Dictionary)["chance"])
	_check(absf(gh_ch - gf_ch * 0.5) < 0.001, "IL2CPP Recycler durability ratio halves output chance at 50%% durability (%.3f vs %.3f)" % [gh_ch, gf_ch])

	# 6. Working Acid Bath: consumables (sulphuric_acid + air_filter) + infected_box -> timer -> elite loot!
	var ab_fid: String = sys.place_furniture("acid_bath", 4, 3, 0, test_tiles)
	_check(not ab_fid.is_empty(), "Acid Bath placed outdoors on bare grass (4,3)")
	var ab_inv = InvComp.new()
	host.add_child(ab_inv)
	ab_inv.set_capacity(20)
	ab_inv.add_item("sulphuric_acid", 2)
	ab_inv.add_item("air_filter", 2)
	ab_inv.add_item("infected_box", 1)
	_check(sys.acid_bath_add_consumable(ab_fid, ab_inv, "sulphuric_acid", 1) == 1, "Loaded 1 sulphuric_acid into Acid Bath")
	_check(sys.acid_bath_add_consumable(ab_fid, ab_inv, "air_filter", 1) == 1, "Loaded 1 air_filter into Acid Bath")
	_check(sys.acid_bath_insert_box_from_inv(ab_fid, ab_inv, "infected_box"), "Inserted infected_box and auto-started cleaning")
	var ab_mid: Dictionary = sys.get_acid_bath_state(ab_fid)
	_check(bool(ab_mid["cleaning"]) and absf(float(ab_mid["filter_charge"]) - 1.0) < 0.01, "Acid Bath entered cleaning state with 100% active filter charge")
	sys.acid_bath_tick(ab_fid, 30.0, det_rng)
	var ab_half: Dictionary = sys.get_acid_bath_state(ab_fid)
	_check(bool(ab_half["cleaning"]) and absf(float(ab_half["filter_charge"]) - 0.5) < 0.02, "IL2CPP UpdateFilter tracks 50% filter charge at half clean duration")
	var ab_fin: bool = sys.acid_bath_tick(ab_fid, 35.0, det_rng)
	var ab_done: Dictionary = sys.get_acid_bath_state(ab_fid)
	var ab_loot_cnt: int = sys.acid_bath_collect_loot(ab_fid, ab_inv)
	_check(ab_fin and bool(ab_done["cleaned_ready"]) and (ab_done["cleaned_items"] as Array).size() >= 4, "Acid Bath finished cleaning and generated >= 4 elite loot stacks")
	_check(ab_loot_cnt >= 4 and not bool(sys.get_acid_bath_state(ab_fid)["cleaned_ready"]), "Collected all Acid Bath elite loot and reset bath for next box")

	# DragBoxCarrier direct drop into Acid Bath + Recycler Lv.50 cap check
	_check(sys.acid_bath_add_consumable(ab_fid, ab_inv, "sulphuric_acid", 1) == 1 and sys.acid_bath_add_consumable(ab_fid, ab_inv, "air_filter", 1) == 1, "Reloaded Acid Bath consumables for DragBoxCarrier drop")
	_check(sys.acid_bath_insert_drag_box(ab_fid, "infected_box") and bool(sys.get_acid_bath_state(ab_fid)["cleaning"]), "DragBoxCarrier direct drop starts Acid Bath cleaning cleanly")
	sys.acid_bath_tick(ab_fid, 65.0, det_rng)
	sys.acid_bath_collect_loot(ab_fid, ab_inv)

	sys.recycler_skills["firearms"] = {"level": 49, "xp": 2450}
	var prev_lv50_pre: Dictionary = sys.get_recycler_preview("ak47")
	sys._add_recycler_xp("firearms", 500)
	var sk_fa: Dictionary = sys.get_recycler_skill("firearms")
	var prev_lv50_post: Dictionary = sys.get_recycler_preview("ak47")
	_check(int(sk_fa["level"]) == 50 and int(sk_fa["xp"]) == 0, "Recycler category caps cleanly at Lv.50 (got Lv.%d)" % int(sk_fa["level"]))
	_check(float((prev_lv50_post["outputs"][1] as Dictionary)["chance"]) >= float((prev_lv50_pre["outputs"][1] as Dictionary)["chance"]), "Lv.50 firearms recycler reaches max factory_parts yield chance (%.2f)" % float((prev_lv50_post["outputs"][1] as Dictionary)["chance"]))

	# Verify ALL 16 furniture kinds resolve real APK 3D meshes (zero BoxMesh fallback)
	var fallback_meshes := 0
	for fk in FurnSys.FURNITURE_CATALOG.keys():
		var vis: Node3D = sys._build_mesh_visual(str(fk), false)
		var has_real_apk := false
		for ch in vis.get_children():
			if ch is MeshInstance3D and not ((ch as MeshInstance3D).mesh is BoxMesh):
				has_real_apk = true
		if not has_real_apk:
			fallback_meshes += 1
			printerr("  [WARN] Fallback mesh on furniture kind: ", fk)
		vis.queue_free()
	_check(fallback_meshes == 0, "All %d furniture kinds build real APK 3D meshes (fallbacks=%d)" % [FurnSys.FURNITURE_CATALOG.size(), fallback_meshes])

	# 7. Spike Trap overlap damage, cooldown & durability degradation to destruction
	var trap_fid: String = sys.place_furniture("spike_trap", 5, 0, 0, test_tiles)
	_check(not trap_fid.is_empty(), "Spike Trap placed outdoors on bare grass (5,0)")
	var enemy := MockEnemy.new()
	host.add_child(enemy)
	enemy.global_position = FurnSys.grid_to_world(5, 0) + Vector3(0.3, 0.0, 0.0)
	var hits1: Array = sys.check_spike_traps_against_enemies([enemy], 0.1)
	_check(hits1.size() == 1 and enemy.hp == 55 and int((sys.furniture[trap_fid] as Dictionary)["durability"]) == 90, "Spike Trap damaged overlapping enemy (-25 HP) and lost 10 durability")
	var hits_cd: Array = sys.check_spike_traps_against_enemies([enemy], 0.2)
	_check(hits_cd.is_empty(), "Spike Trap respects per-enemy hit cooldown")
	var hits2: Array = sys.check_spike_traps_against_enemies([enemy], 1.2)
	_check(hits2.size() == 1 and enemy.hp == 30 and int((sys.furniture[trap_fid] as Dictionary)["durability"]) == 80, "Spike Trap hits again after cooldown expires")
	for _k in range(8):
		sys.trigger_spike_trap(trap_fid, null)
	_check(bool((sys.furniture[trap_fid] as Dictionary)["broken"]) and int((sys.furniture[trap_fid] as Dictionary)["durability"]) == 0, "Spike Trap breaks cleanly at 0 durability")

	# 8. WeaponModSystem: blueprint unlock, assemble, equip/toggle, exact stat modifiers & active skills + cooldown!
	var wms = ModSys.new()
	var mod_inv = InvComp.new()
	host.add_child(mod_inv)
	mod_inv.set_capacity(30)
	mod_inv.add_item("factory_parts", 20)
	mod_inv.add_item("carbon_fiber", 20)
	mod_inv.add_item("spring", 20)
	mod_inv.add_item("steel_bar", 20)
	mod_inv.add_item("steel_plate", 20)
	mod_inv.add_item("iron_bar", 20)
	mod_inv.add_item("iron_plate", 20)
	mod_inv.add_item("bolts", 20)
	mod_inv.add_item("rubber_parts", 20)

	_check(not wms.is_blueprint_unlocked("glock_elite_shutter"), "Extra-rare Glock Elite Shutter starts locked")
	_check(not wms.assemble_mod("glock_elite_shutter", mod_inv), "Cannot assemble locked blueprint before unlocking")
	_check(wms.unlock_blueprint("glock_elite_shutter") and wms.assemble_mod("glock_elite_shutter", mod_inv), "Unlocked and assembled Glock Elite Shutter")
	_check(wms.assemble_mod("glock_muzzle_brake", mod_inv) and wms.assemble_mod("glock_ext_mag", mod_inv), "Assembled Glock Long Muzzle Brake & Extended Magazine")
	_check(wms.equip_mod("glock", "glock_elite_shutter") and wms.equip_mod("glock", "glock_muzzle_brake") and wms.equip_mod("glock", "glock_ext_mag"), "Equipped 3 Glock mods across slots")

	var glock_base: Dictionary = config_db.call("get_item", "glock")
	var glock_mod: Dictionary = wms.compute_modified_stats("glock", glock_base)
	_check(int(glock_mod["damage"]) == 26, "Glock modified damage exact (20 + 3 + 3 = 26, got %d)" % int(glock_mod["damage"]))
	_check(absf(float(glock_mod["crit_chance"]) - 0.20) < 0.001, "Glock modified crit_chance exact (0.10 + 0.10 = 0.20)")
	_check(absf(float(glock_mod["crit_mult"]) - 1.75) < 0.001, "Glock modified crit_mult exact (1.50 + 0.25 = 1.75)")
	_check(int(glock_mod["durability"]) == 150, "Glock IL2CPP PercentWeaponStatAmount durability exact (100 * (1 + 0.15 + 0.10 + 0.25) = 150, got %d)" % int(glock_mod["durability"]))
	_check(float(glock_mod["spread_stability"]) > 0.30 and str(glock_mod["active_skill"]) == "leg_shot", "Glock stability boosted & active skill == leg_shot")

	var sk_use: Dictionary = wms.trigger_active_skill("glock", glock_base)
	_check(bool(sk_use["ok"]) and str(sk_use["skill_id"]) == "leg_shot" and int(sk_use["damage"]) == 39 and float(sk_use["slow_factor"]) < 0.5, "Glock Leg Shot active skill executes cleanly (dmg=39, slow=0.45)")
	_check(not wms.can_use_active_skill("glock") and not bool(wms.trigger_active_skill("glock", glock_base)["ok"]), "Leg Shot blocked while on 12s cooldown")
	wms.tick_cooldowns(12.5)
	_check(wms.can_use_active_skill("glock"), "Leg Shot ready again after 12.5s cooldown tick")

	for pair in [
		["ak47", "ak47_grenade_launcher", "grenade_launcher"],
		["shotgun", "shotgun_heavy_barrel", "spread_shot"],
		["machete", "machete_gut_hook", "gut_hook"],
	]:
		wms.unlock_blueprint(pair[1])
		wms.assemble_mod(pair[1], mod_inv)
		wms.equip_mod(pair[0], pair[1])
		var res: Dictionary = wms.trigger_active_skill(pair[0])
		_check(bool(res["ok"]) and str(res["skill_id"]) == pair[2], "Active weapon skill '%s' triggers cleanly on %s" % [pair[2], pair[0]])

	_check(wms.toggle_mod("glock", "glock_elite_shutter") and str(wms.compute_modified_stats("glock", glock_base)["active_skill"]).is_empty(), "Toggle mod unequips slot and removes active skill")

	var all_7_weapons_ok := true
	for wid_v in ModSys.CORE_WEAPONS:
		var wid := str(wid_v)
		var sls: Array = ModSys.get_slots_for_weapon(wid)
		var bdef: Dictionary = config_db.call("get_item", wid)
		var mdef: Dictionary = wms.compute_modified_stats(wid, bdef)
		if sls.size() < 2 or int(mdef.get("damage", 0)) <= 0:
			all_7_weapons_ok = false
	_check(all_7_weapons_ok, "All 7 core weapons (glock/m16/ak47/shotgun/machete/crowbar/spear) have valid mod slots & stats")

	# 9. Full Save / Load roundtrip (including offline catch-up!) + Starter Base migration + BaseAdvancedViews UI smoke test
	var furn_save: Dictionary = sys.to_save_dict()
	var sys2 = FurnSys.new()
	host.add_child(sys2)
	sys2.from_save_dict(furn_save, false)
	_check(sys2.furniture.size() == sys.furniture.size(), "BaseFurnitureSystem save/load preserves all %d furniture items" % sys.furniture.size())
	_check(sys2.get_chest_capacity(box_fid) == 75 and sys2.get_chest_items(box_fid).size() == 2, "Save/load preserves Tier 4 Rack capacity (75) and stored items")
	_check(int(sys2.get_recycler_skill("electronics")["level"]) == int(elec_skill["level"]), "Save/load preserves Recycler category level (Lv.%d)" % int(elec_skill["level"]))

	# Offline catch-up save/load test: put a transistor in recycler, rewind last_station_unix by 120s, reload with catch-up!
	rec_inv.add_item("transistor", 1)
	var tr_slot: int = rec_inv.find_first("transistor")
	sys2.recycler_insert_item(rec_fid, rec_inv, tr_slot)
	var offline_save: Dictionary = sys2.to_save_dict()
	offline_save["last_station_unix"] = int(Time.get_unix_time_from_system()) - 120
	var sys_off = FurnSys.new()
	host.add_child(sys_off)
	sys_off.from_save_dict(offline_save, true)
	var off_rs: Dictionary = sys_off.get_recycler_state(rec_fid)
	_check(InvComp.is_slot_empty(off_rs.get("input", {}) as Dictionary), "Offline wall-clock catch-up completes queued Recycler job cleanly")

	var mod_save: Dictionary = wms.to_save_dict()
	var wms2 = ModSys.new()
	wms2.from_save_dict(mod_save)
	_check(wms2.is_mod_assembled("glock_elite_shutter") and wms2.get_equipped_mod_ids("ak47").has("ak47_grenade_launcher"), "WeaponModSystem save/load preserves assembled & equipped mods cleanly")

	var sys_mig = FurnSys.new()
	host.add_child(sys_mig)
	sys_mig.migrate_starter_home_base({})
	_check(sys_mig.furniture.size() == 4, "Starter Home Base migration populates %d authentic APK starter interactables" % sys_mig.furniture.size())

	var views = AdvViews.new()
	root.add_child(views)
	await process_frame
	views.open_furniture_panel(sys, inv, box_fid, Vector2i(0, 1))
	_check(views.is_any_open(), "BaseAdvancedViews Furniture & Chest Upgrade panel opens cleanly")
	views.open_recycler(sys, rec_fid, rec_inv)
	_check(views.is_any_open(), "BaseAdvancedViews Recycler dialog opens cleanly")
	views.open_gunsmith(wms, mod_inv, "ak47")
	_check(views.is_any_open(), "BaseAdvancedViews Gunsmith Weapon Mod Bench dialog opens cleanly")
	views.open_acid_bath(sys, ab_fid, ab_inv)
	_check(views.is_any_open(), "BaseAdvancedViews Acid Bath dialog opens cleanly")
	views.close_all()
	_check(not views.is_any_open(), "BaseAdvancedViews closes all panels cleanly")

	views.queue_free()
	host.queue_free()
	print("=== RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	quit(0 if _failed == 0 else 1)
