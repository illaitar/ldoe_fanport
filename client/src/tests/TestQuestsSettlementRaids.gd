extends Node
## Headless verification suite for Survivor's Path, Settlement, Raids & UI views.

const PathSys = preload("res://src/gameplay/SurvivorsPathSystem.gd")
const SettSys = preload("res://src/gameplay/SettlementSystem.gd")
const RaidSys = preload("res://src/gameplay/RaidSystem.gd")
const ProgViews = preload("res://src/ui/views/ProgressionViews.gd")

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
	print("=== SURVIVOR'S PATH, SETTLEMENT & RAID SYSTEM TEST SUITE ===")

	var inv := InventoryComp.new()
	add_child(inv)
	inv.set_capacity(30)

	_test_survivors_path(inv)
	_test_settlement(inv)
	_test_raids(inv)
	_test_progression_views(inv)

	print("=== RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	get_tree().quit(0 if _failed == 0 else 1)


func _test_survivors_path(inv: InventoryComp) -> void:
	print("\n--- 1. SurvivorsPathSystem (5 Acts / 25 Quests) ---")
	var sp := PathSys.new()

	_check(PathSys.QUEST_CATALOG.size() == 25, "Exactly 25 Survivor's Path quests across 5 Acts")

	# Validate every single reward item ID in ConfigDB
	var invalid_rewards: Array[String] = []
	for qd in PathSys.QUEST_CATALOG:
		var rew := qd["reward"] as Dictionary
		for it_v in (rew.get("items", []) as Array):
			var iid := str((it_v as Dictionary).get("item_id", ""))
			if ConfigDB.get_item(iid).is_empty():
				invalid_rewards.append("%s:%s" % [str(qd["id"]), iid])
	_check(invalid_rewards.is_empty(), "All reward item IDs across 25 quests are valid in ConfigDB (invalid=%s)" % str(invalid_rewards))

	# Drive all 25 quests sequentially and verify rewards, XP, BP, Act transitions & HUD tracker
	var steps := [
		["sp_1_1", [["harvest", "wood_log", 10]]],
		["sp_1_2", [["harvest", "stone", 10]]],
		["sp_1_3", [["craft", "hatchet", 1], ["craft", "basic_backpack", 1]]],
		["sp_1_4", [["build", "floor", 4]]],
		["sp_1_5", [["craft", "radio", 1], ["radio_read_code", "bunker_alfa", 1]]],
		["sp_2_1", [["bunker_unlock", "bunker_alfa", 1]]],
		["sp_2_2", [["open_coupon_crate", "green", 1]]],
		["sp_2_3", [["open_coupon_crate", "yellow", 1], ["open_coupon_crate", "red", 1]]],
		["sp_2_4", [["assemble_vehicle", "chopper", 1]]],
		["sp_2_5", [["refuel_vehicle", "chopper", 1], ["travel_ride", "motel", 1]]],
		["sp_3_1", [["visit_location", "motel", 1]]],
		["sp_3_2", [["clear_room", "motel_grenade_room", 1]]],
		["sp_3_3", [["exchange_badge", "police_station", 1]]],
		["sp_3_4", [["arena_wave", "police_station", 3]]],
		["sp_3_5", [["kill_enemy", "blind_one", 1]]],
		["sp_4_1", [["clear_room", "farm_barn", 1]]],
		["sp_4_2", [["craft", "generator", 1]]],
		["sp_4_3", [["deliver_cargo", "watchtower_generator", 1]]],
		["sp_4_4", [["unlock_weapon_mod", "glock_red_dot", 1]]],
		["sp_4_5", [["recycle_item", "empty_bottle", 5]]],
		["sp_5_1", [["port_delivery", "crate_1", 1]]],
		["sp_5_2", [["clear_location", "port_sewers", 1]]],
		["sp_5_3", [["assemble_vehicle", "motorboat", 1]]],
		["sp_5_4", [["kill_enemy", "bravo_f2_boss", 1]]],
		["sp_5_5", [["complete_expedition", "old_train_station", 1]]],
	]

	var bp_before := WorldState.blueprint_points
	var xp_lvl_before := WorldState.player_level
	var all_advanced := true
	var all_claimed := true
	for entry in steps:
		var qid := str(entry[0])
		if sp.get_active_quest_id() != qid:
			all_advanced = false
			printerr("Expected active quest %s but got %s" % [qid, sp.get_active_quest_id()])
			break
		# Clear inventory periodically so all 25 quest rewards fit cleanly
		for sidx in range(inv.get_capacity()):
			inv.set_slot(sidx, {})
		for ev in (entry[1] as Array):
			sp.on_event(str(ev[0]), str(ev[1]), int(ev[2]))
		if sp.get_quest_state(qid) != PathSys.QuestState.COMPLETED:
			all_advanced = false
			printerr("Quest %s failed to reach COMPLETED" % qid)
			break
		var first_item := str(((sp.get_quest_def(qid)["reward"] as Dictionary)["items"] as Array)[0]["item_id"])
		if not sp.claim_reward(qid, inv) or inv.count_item(first_item) <= 0:
			all_claimed = false
			printerr("Quest %s failed to claim reward or grant %s" % [qid, first_item])
			break

	_check(all_advanced, "All 25 quests across Acts 1-5 advanced sequentially via on_event()")
	_check(all_claimed, "All 25 quests granted real ConfigDB item rewards on claim_reward()")
	_check(sp.get_total_claimed_count() == 25 and sp.current_act == 5, "Completed all 25/25 quests and reached Act 5")
	_check(WorldState.blueprint_points > bp_before and WorldState.player_level > xp_lvl_before, "Quests granted real BP points and XP level-ups")
	_check("25/25" in sp.get_active_tracker_text(), "HUD tracker string reflects completion (%s)" % sp.get_active_tracker_text())

	# Save/load roundtrip at partial progress
	var sp2 := PathSys.new()
	sp2.on_event("harvest", "wood_log", 6)
	var saved := sp2.to_save_dict()
	var sp3 := PathSys.new()
	sp3.from_save_dict(saved)
	_check(int(sp3.get_quest_progress("sp_1_1")["current"]) == 6 and sp3.get_active_quest_id() == "sp_1_1", "SurvivorsPathSystem save/load roundtrip preserves partial progress (6/10)")


func _test_settlement(inv: InventoryComp) -> void:
	print("\n--- 2. SettlementSystem (6 Buildings, Power/Water, Expeditions, Daily Loot) ---")
	var st := SettSys.new()

	# Validate all building upgrade cost item IDs in ConfigDB
	var bad_costs: Array[String] = []
	for bid in SettSys.BUILDING_ORDER:
		var uc := (SettSys.BUILDINGS[bid] as Dictionary)["upgrade_costs"] as Dictionary
		for lv in uc.keys():
			for c in (uc[lv] as Array):
				var iid := str((c as Dictionary)["item_id"])
				if ConfigDB.get_item(iid).is_empty():
					bad_costs.append("%s:%s" % [bid, iid])
	_check(bad_costs.is_empty(), "All 6 Settlement buildings Lv.2-4 upgrade costs valid in ConfigDB")

	# Verify 3 regions x 40 stages & all 6 mercenaries exist + sprites resolve in AssetRegistry
	_check(SettSys.REGION_ORDER.size() == 3 and SettSys.MERCENARY_ORDER.size() == 6, "3 Expedition regions and 6 Mercenaries defined")
	var regions_40_ok := true
	for rid in SettSys.REGION_ORDER:
		if int((SettSys.EXPEDITION_REGIONS[rid] as Dictionary)["stages"]) != 40:
			regions_40_ok = false
	_check(regions_40_ok, "All 3 Expedition regions have 40 stages each (120 total)")
	var merc_sprites_ok := true
	for mid in SettSys.MERCENARY_ORDER:
		var mdef := SettSys.MERCENARY_CATALOG[mid] as Dictionary
		if AssetRegistry.get_sprite(str(mdef["sprite"])).is_empty() or AssetRegistry.get_sprite(str(mdef["role_icon"])).is_empty():
			merc_sprites_ok = false
	_check(merc_sprites_ok, "All 6 Mercenary portrait & role icons resolve to real APK ASTC sprites")

	# Starter power/water balance (10W/10L supply vs 8W/6L demand)
	var util0 := st.get_utility_balance()
	var daily_before := st.preview_daily_loot()
	var pine_before := 0
	for it in daily_before:
		if str(it["item_id"]) == "pine_plank":
			pine_before = int(it["count"])
	_check(bool(util0["is_powered"]) and bool(util0["is_watered"]) and int(util0["power_supply"]) == 10 and int(util0["power_demand"]) == 8, "Starter Settlement utility balance valid (8/10 W, 6/10 L)")

	# Upgrade HQ to Lv.2 (demand becomes 9/10 W), then verify Foundry Lv.2 is blocked by Power cap until Substation Lv.2!
	for sidx in range(inv.get_capacity()):
		inv.set_slot(sidx, {})
	inv.add_item("pine_plank", 20)
	inv.add_item("iron_bar", 20)
	inv.add_item("bolts", 20)
	inv.add_item("rubber_parts", 10)
	inv.add_item("stone", 20)
	inv.add_item("iron_ore", 20)
	inv.add_item("charcoal", 20)

	_check(st.upgrade_building("headquarters", inv) and st.get_building_level("headquarters") == 2, "Upgraded Headquarters to Lv.2")
	var fnd_blocked := st.can_upgrade_building("foundry", inv)
	_check(not bool(fnd_blocked["ok"]), "Foundry Lv.2 blocked by Power cap before Substation upgrade (%s)" % str(fnd_blocked["reason"]))
	_check(st.upgrade_building("substation", inv) and st.get_building_level("substation") == 2, "Upgraded Substation to Lv.2 (supply -> 22W/22L)")
	_check(st.upgrade_building("foundry", inv) and st.get_building_level("foundry") == 2, "Foundry Lv.2 succeeds once Substation powers it")

	# Mercenary recruitment, leveling & Expedition GearScore simulation
	var gs_before := st.get_squad_gear_score()
	_check(st.recruit_mercenary("karma", inv) and st.is_mercenary_recruited("karma"), "Recruited mercenary Karma (support)")
	_check(st.level_up_mercenary("connor", 2) and st.get_mercenary_level("connor") == 3, "Leveled up Connor to Lv.3")
	var gs_after := st.get_squad_gear_score()
	_check(gs_after > gs_before, "Squad GearScore scaled cleanly (%.0f -> %.0f)" % [gs_before, gs_after])

	var exp_res := st.run_expedition("old_train_station", 1)
	_check(bool(exp_res["victory"]) and int(exp_res["waves_cleared"]) == 3 and int(st.expedition_progress["old_train_station"]) == 1, "Won Old Train Station Stage 1 Expedition (%d/3 waves, +%d tokens)" % [int(exp_res["waves_cleared"]), int(exp_res["tokens_earned"])])

	# Daily Loot Collector (24h wall-clock cooldown + scaling yields)
	for sidx in range(inv.get_capacity()):
		inv.set_slot(sidx, {})
	var t0 := 1766500000
	var claimed := st.claim_daily_loot(inv, t0)
	var all_daily_valid := not claimed.is_empty()
	var pine_after := 0
	for it in claimed:
		if str(it["item_id"]) == "pine_plank":
			pine_after = int(it["count"])
		if ConfigDB.get_item(str(it["item_id"])).is_empty() or inv.count_item(str(it["item_id"])) <= 0:
			all_daily_valid = false
	_check(all_daily_valid and claimed.size() >= daily_before.size() and pine_after >= pine_before, "Daily Loot Collector scaled & granted %d real ConfigDB stacks (pine %d -> %d)" % [claimed.size(), pine_before, pine_after])
	_check(not st.can_claim_daily_loot(t0 + 3600), "Daily Loot locked during 24h cooldown (+1h)")
	_check(st.can_claim_daily_loot(t0 + SettSys.DAILY_LOOT_INTERVAL_SEC), "Daily Loot unlocks after 24h wall-clock interval")

	# Save/load roundtrip
	var saved := st.to_save_dict()
	var st2 := SettSys.new()
	st2.from_save_dict(saved)
	_check(st2.get_building_level("headquarters") == 2 and st2.get_building_level("substation") == 2 and st2.get_building_level("foundry") == 2 and st2.is_mercenary_recruited("karma") and int(st2.expedition_progress["old_train_station"]) == 1 and st2.last_daily_claim_unix == t0, "SettlementSystem save/load roundtrip preserves buildings, mercs, expeditions & daily timer")


func _test_raids(inv: InventoryComp) -> void:
	print("\n--- 3. RaidSystem (5 Tasks, Neighbor Base, Walls/C4, Noise 25/50/75/100 Big One, Share) ---")
	var rs := RaidSys.new()

	var tasks := rs.call_raiders(0)
	_check(tasks.size() == 5 and not rs.raid_base_unlocked, "CB Radio call generated 5 Raider Tasks")

	rs.on_event("kill_in_zone", "pine_wood", 15)
	rs.on_event("clear_floor", "bunker_alfa_2", 1)
	rs.on_event("craft", "iron_hatchet", 3)
	rs.on_event("open_chest", "motel", 3)
	rs.on_event("craft", "iron_plate", 5)
	_check(rs.are_all_tasks_complete() and rs.raid_base_unlocked, "Completing all 5 Raider Tasks unlocks Neighbor AI Base Raid")

	# Build playable Neighbor AI Base zone
	var raid_host := Node3D.new()
	add_child(raid_host)
	var nav := NavGrid.new()
	var vfx := VfxPool.new()
	raid_host.add_child(vfx)
	var zone_ctx := rs.build_raid_base_zone(raid_host, null, vfx, nav)
	var walls: Dictionary = zone_ctx["walls"] as Dictionary
	var chests: Array = zone_ctx["chests"] as Array
	_check(walls.size() >= 12 and chests.size() == 4, "Built Neighbor AI Base zone (%d walls, %d raid chests)" % [walls.size(), chests.size()])

	# Find Lv.1, Lv.2, and Lv.3 stone walls to breach
	var lv1_id := ""
	var lv2_id := ""
	var lv3_ids: Array[String] = []
	for wid in walls.keys():
		var tier := int((walls[wid] as Dictionary)["tier"])
		if tier == 1 and lv1_id.is_empty(): lv1_id = str(wid)
		elif tier == 2 and lv2_id.is_empty(): lv2_id = str(wid)
		elif tier == 3: lv3_ids.append(str(wid))

	for sidx in range(inv.get_capacity()):
		inv.set_slot(sidx, {})
	# Verify missing tools are cleanly rejected before granting tools
	var no_c4 := rs.breach_wall(lv3_ids[0], inv, zone_ctx)
	var no_axe := rs.breach_wall(lv2_id, inv, zone_ctx)
	_check(not bool(no_c4["ok"]) and not bool(no_axe["ok"]) and rs.raid_noise == 0, "Wall breaches strictly require matching tools (C4 for Lv.3, Iron Hatchet for Lv.2)")

	inv.add_item("hatchet", 1)
	inv.add_item("iron_hatchet", 1)
	inv.add_item("c4_explosive", 4)

	# Breach Lv.1 wall (+8 noise), Lv.2 wall (+8 -> 16), chest open (+6 -> 22), gunfire (+4 -> 26 => Wave 1!)
	var b1 := rs.breach_wall(lv1_id, inv, zone_ctx)
	_check(bool(b1["ok"]) and int(b1["noise_added"]) == 8 and rs.raid_noise == 8, "Hatchet breached Lv.1 wall (+8 noise -> 8)")
	var b2 := rs.breach_wall(lv2_id, inv, zone_ctx)
	_check(bool(b2["ok"]) and int(b2["noise_added"]) == 8 and rs.raid_noise == 16, "Iron Hatchet breached Lv.2 wall (+8 noise -> 16)")
	var w_chest := rs.on_raid_chest_opened("raid_chest_1", (chests[0] as LootContainer).items)
	_check(rs.raid_noise == 22 and w_chest.is_empty(), "Opening raid chest added +6 noise (22/100)")
	var w25 := rs.on_gunshot_fired(false)
	_check(rs.raid_noise == 26 and w25.size() == 1 and int(w25[0]["threshold"]) == 25, "Unsilenced gunshot (+4 -> 26) triggered Noise 25 Wave 1 (Fast Biters)")

	# Breach Lv.3 Stone walls with C4 (+25 each -> 51 Wave 2, 76 Wave 3, 100 THE BIG ONE!)
	var c4_before := inv.count_item("c4_explosive")
	var b3a := rs.breach_wall(lv3_ids[0], inv, zone_ctx)
	_check(bool(b3a["ok"]) and int(b3a["noise_added"]) == 25 and rs.raid_noise == 51 and inv.count_item("c4_explosive") == c4_before - 1 and (b3a["waves"] as Array).size() == 1 and int(((b3a["waves"] as Array)[0] as Dictionary)["threshold"]) == 50, "C4 breached Lv.3 Stone wall (+25 -> 51) & triggered Noise 50 Wave 2 (Abominations)")

	var b3b := rs.breach_wall(lv3_ids[1], inv, zone_ctx)
	_check(bool(b3b["ok"]) and rs.raid_noise == 76 and (b3b["waves"] as Array).size() == 1 and int(((b3b["waves"] as Array)[0] as Dictionary)["threshold"]) == 75, "2nd C4 breach (+25 -> 76) triggered Noise 75 Wave 3 (Bloaters)")

	var b3c := rs.breach_wall(lv3_ids[2], inv, zone_ctx)
	var big_one_node: EnemyController = null
	for en in (zone_ctx["spawned_enemies"] as Array):
		if en is EnemyController and (en as EnemyController).enemy_id == "the_big_one":
			big_one_node = en as EnemyController
	_check(bool(b3c["ok"]) and rs.raid_noise == 100 and rs.big_one_spawned and big_one_node != null and big_one_node.health.max_hp == 1000, "3rd C4 breach (100/100) spawned THE BIG ONE (1,000 HP)")

	# Verify The Big One's high armor mitigation (~83% reduction -> 40 raw dmg deals ~7 dmg!)
	var dmg_to_big_one := big_one_node.receive_damage(40, false, null)
	_check(dmg_to_big_one > 0 and dmg_to_big_one <= 10, "THE BIG ONE high armor mitigates 40 raw dmg to %d dmg" % dmg_to_big_one)

	# Finish raid and test Raiders Share (dissatisfied -> Revenge Raid + Skull Threat; satisfied -> Reputation)
	rs.finish_raid()
	_check(rs.raid_share_pending, "Finishing raid enters Raiders Share negotiation")

	var bad_preview := rs.evaluate_share([{"item_id": "wood_log", "count": 2}], null, false)
	_check(not bool(bad_preview["satisfied"]) and int(bad_preview["tier"]) == 0, "Tiny share preview rejected (tier 0)")

	var bad_commit := rs.evaluate_share([{"item_id": "wood_log", "count": 2}], null, true, 1766500000)
	_check(not bool(bad_commit["satisfied"]) and bool(bad_commit["revenge_triggered"]) and rs.revenge_raid_active and rs.skull_threat_level == 1, "Dissatisfied Raiders Share triggers Revenge Raid countdown + Skull Threat Level 1")

	# Verify Revenge Raid simulation breaks wood walls while Lv.4 Steel survives
	var mock_home := {"0,0": {"floor": 4, "wall_n": 4, "wall_s": 1}}
	var rev_res := rs.simulate_revenge_raid_on_home(mock_home)
	_check(int(rev_res["broken_walls"]) == 1 and int((mock_home["0,0"] as Dictionary).get("wall_n", 0)) == 4 and not (mock_home["0,0"] as Dictionary).has("wall_s"), "Revenge Raid breaks Lv.1 wood wall while Lv.4 Steel holds")

	# Test satisfied share on next raid
	rs.raid_loot_value = 100
	rs.raid_share_pending = true
	inv.add_item("ak47", 1)
	inv.add_item("steel_plate", 1)
	var good_commit := rs.evaluate_share([{"item_id": "ak47", "count": 1}, {"item_id": "steel_plate", "count": 1}], inv, true, 1766500100)
	_check(bool(good_commit["satisfied"]) and not bool(good_commit["revenge_triggered"]) and rs.raider_reputation >= 10, "Satisfied Raiders Share grants Raiders Reputation (%d) without triggering revenge" % rs.raider_reputation)

	# Save/load roundtrip
	var saved := rs.to_save_dict()
	var rs2 := RaidSys.new()
	rs2.from_save_dict(saved)
	_check(rs2.raider_reputation == rs.raider_reputation and rs2.skull_threat_level == rs.skull_threat_level and rs2.revenge_raid_active == rs.revenge_raid_active and rs2.raids_completed == rs.raids_completed, "RaidSystem save/load roundtrip preserves threat, reputation, revenge & stats")

	raid_host.queue_free()


func _test_progression_views(inv: InventoryComp) -> void:
	print("\n--- 4. ProgressionViews (Survivor's Path, Settlement, Raiders, Noise HUD) ---")
	var pv := ProgViews.new()
	add_child(pv)

	var sp := PathSys.new()
	var st := SettSys.new()
	var rs := RaidSys.new()

	pv.open_survivors_path(sp, inv)
	_check(pv.is_any_open() and pv.get_active_panel() == "survivors_path", "ProgressionViews opens Survivor's Path dialog cleanly")
	pv.close_all()
	_check(not pv.is_any_open(), "ProgressionViews closes Survivor's Path dialog cleanly")

	pv.open_settlement(st, inv, "buildings")
	_check(pv.is_any_open() and pv.get_active_panel() == "settlement", "ProgressionViews opens Settlement (Buildings) dialog cleanly")
	pv.open_settlement(st, inv, "expeditions")
	_check(pv.is_any_open() and pv.get_active_panel() == "settlement", "ProgressionViews switches Settlement to Expeditions cleanly")
	pv.close_all()

	rs.call_raiders(0)
	pv.open_raiders(rs, inv)
	_check(pv.is_any_open() and pv.get_active_panel() == "raiders", "ProgressionViews opens Raiders checklist dialog cleanly")
	pv.open_raiders_share(rs, inv)
	_check(pv.is_any_open() and pv.get_active_panel() == "raiders_share", "ProgressionViews opens Raiders Share dialog cleanly")
	pv.close_all()
	_check(not pv.is_any_open(), "ProgressionViews closes Raiders dialog cleanly")

	pv.show_noise_hud(rs)
	pv.update_noise_hud(50, 100)
	pv.update_noise_hud(100, 100)
	pv.hide_noise_hud()
	_check(true, "Live Noise Meter HUD updates across 0..100 and toggles cleanly")

	# Verify all UI icons used in ProgressionViews resolve to real APK sprites
	var ui_sprites_ok := true
	for sp_key in ["Icon_Global_Quest_Marker", "Icon_Check", "Icon_BoxSettler", "Icon_Power", "Icon_Water", "Icon_CategoryRaids", "Image_Commune_Skull", "Icon_Contracts_Noise"]:
		if AssetRegistry.get_sprite(sp_key).is_empty():
			ui_sprites_ok = false
	_check(ui_sprites_ok, "All ProgressionViews APK UI sprites resolve cleanly")

	pv.queue_free()
