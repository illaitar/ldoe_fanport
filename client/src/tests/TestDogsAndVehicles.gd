extends Node

const KennelSys = preload("res://src/gameplay/DogKennelSystem.gd")
const CompanionDog = preload("res://src/gameplay/CompanionDogController.gd")
const VehicleSys = preload("res://src/gameplay/EndgameVehiclesSystem.gd")
const ViewsCls = preload("res://src/ui/views/DogAndVehicleViews.gd")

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
	call_deferred("_run_all")


func _run_all() -> void:
	print("=== LDOE DOGS, COMPANION, ATV, BOAT & ENDGAME BIOMES TEST SUITE ===")
	var reg_counts := VehicleSys.register_runtime_configs()
	print("  Runtime config overlay registered: ", reg_counts)

	var arena := Node3D.new()
	arena.name = "DogsVehiclesTestArena"
	add_child(arena)
	await get_tree().process_frame

	_test_apk_assets_and_sprites()
	await _test_dog_kennel_system(arena)
	await _test_companion_dog_3d(arena)
	await _test_endgame_vehicles_and_biomes(arena)
	await _test_ui_views(arena)

	arena.queue_free()
	await get_tree().process_frame

	print("=== RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	get_tree().quit(0 if _failed == 0 else 1)


func _test_apk_assets_and_sprites() -> void:
	print("-- 1. APK Meshes, Audio & Verified Item/Location/Trait Sprites --")
	var req_meshes := [
		"shepherd_1", "husky_1", "Corgi", "Puppy", "PuppyHusky", "PuppyCorgi",
		"Dog_Enclosure_Grade_1_Builder", "doghouse",
		"ATV_Body", "ATV_RunningGear", "ATV_Tracks_Left", "ATV_Tracks_Right",
		"boat", "Islands_pier",
		"Alligator_Common", "Alligator_Elite",
		"Peat_Resource_1", "Peat_Resource_2", "Corn_01",
		"Swamp_Tree_Trunk_Dark_01", "Swamp_Tree_Stump_Dark_01", "Tree_Swamp_Huge",
		"swamp_chest_box", "puddle_full", "sync_reed",
		"Resource_Quartz_Full", "Resource_Quartz_Split",
		"Titanium_ore_big", "titanium_ore_small_cut",
	]
	var missing_m: Array[String] = []
	for mn in req_meshes:
		var m := AssetRegistry.get_mesh(mn)
		if m == null or m.get_surface_count() <= 0:
			missing_m.append(mn)
	_check(missing_m.is_empty(), "All %d APK dog/vehicle/endgame meshes decode cleanly (missing=%s)" % [req_meshes.size(), str(missing_m)])

	var missing_s: Array[String] = []
	for iid in VehicleSys.NEW_ITEMS_SNIPPET.keys():
		var sk := str((VehicleSys.NEW_ITEMS_SNIPPET[iid] as Dictionary).get("icon_sprite", ""))
		if AssetRegistry.get_sprite(sk).is_empty():
			missing_s.append(iid + ":" + sk)
	_check(missing_s.is_empty(), "All %d NEW_ITEMS_SNIPPET sprites resolve in AssetRegistry (missing=%s)" % [VehicleSys.NEW_ITEMS_SNIPPET.size(), str(missing_s)])

	var missing_loc_s: Array[String] = []
	for lid in VehicleSys.NEW_LOCATIONS_SNIPPET.keys():
		var sk := str((VehicleSys.NEW_LOCATIONS_SNIPPET[lid] as Dictionary).get("preview_sprite", ""))
		if AssetRegistry.get_sprite(sk).is_empty():
			missing_loc_s.append(lid + ":" + sk)
	_check(missing_loc_s.is_empty(), "All 4 endgame location preview sprites resolve (missing=%s)" % str(missing_loc_s))

	var missing_dog_s: Array[String] = []
	for tid in KennelSys.TRAIT_DEFS.keys():
		var ic := str((KennelSys.TRAIT_DEFS[tid] as Dictionary).get("icon", ""))
		if AssetRegistry.get_sprite(ic).is_empty():
			missing_dog_s.append(tid + ":" + ic)
	for br in KennelSys.BREEDS.keys():
		var bd := KennelSys.BREEDS[br] as Dictionary
		for sk_k in ["adult_sprite", "puppy_sprite"]:
			var sk := str(bd[sk_k])
			if AssetRegistry.get_sprite(sk).is_empty():
				missing_dog_s.append(br + ":" + sk)
	_check(missing_dog_s.is_empty(), "All Dog traits & breed portrait sprites resolve (missing=%s)" % str(missing_dog_s))

	var missing_aud: Array[String] = []
	for akey in [
		"sounds_dog_attack", "sounds_dog_bark1", "sounds_dog_bark2", "sounds_dog_chewing",
		"sounds_dog_dig", "sounds_puppy_voice1", "sounds_atv_engine_start",
		"audio_sounds_port_boat", "sounds_boss_alligator_attack_bite_01",
		"sounds_tools_shovel_digging_swamp1", "sounds_interface_fuel",
	]:
		if AssetRegistry.get_audio(akey) == null:
			missing_aud.append(akey)
	_check(missing_aud.is_empty(), "All dog, ATV, boat & swamp APK audio clips resolve (missing=%s)" % str(missing_aud))


func _test_dog_kennel_system(arena: Node3D) -> void:
	print("-- 2. DogKennelSystem (Adoption, Feeding, 24h Growth, Rank I-IV Breeding, Traits, Save) --")
	var inv := InventoryComp.new()
	arena.add_child(inv)
	inv.set_capacity(20)
	inv.add_item("raw_meat", 12)
	inv.add_item("raw_turkey", 6)
	inv.add_item("dry_food", 4)

	var kennel := KennelSys.new()
	var rng := RandomNumberGenerator.new()
	rng.seed = 1552

	# Adopt Rank I Male + Female Shepherd puppies
	var p_m := kennel.adopt_puppy("shepherd", "male", 1, "Рекс", rng)
	var p_f := kennel.adopt_puppy("shepherd", "female", 1, "Альфа", rng)
	var p_h := kennel.adopt_puppy("husky", "male", 1, "Байкал", rng)
	var p_c := kennel.adopt_puppy("corgi", "female", 1, "Луна", rng)
	_check(
		not p_m.is_empty() and not p_f.is_empty() and not p_h.is_empty() and not p_c.is_empty() and kennel.get_puppies().size() == 4,
		"Adopted 4 Rank I puppies across shepherd, husky & corgi breeds"
	)

	# Unfed puppies MUST NOT grow even when 24h passes
	var unfed_tick := kennel.fast_forward_hours(24.0)
	_check(
		not kennel.is_fed() and (unfed_tick["grown_ids"] as Array).is_empty() and kennel.get_adults().is_empty(),
		"Unfed puppies pause growth (0 adults after 24h without food)"
	)

	# Feed meat, turkey, dry food -> converts to food_hours
	var fm := kennel.feed_from_inventory("raw_meat", inv, 6)
	var ft := kennel.feed_from_inventory("raw_turkey", inv, 2)
	var fd := kennel.feed_from_inventory("dry_food", inv, 2)
	_check(
		bool(fm["ok"]) and bool(ft["ok"]) and bool(fd["ok"]) and kennel.is_fed() and kennel.get_food_hours() >= 33.0,
		"Feeder accepts raw_meat, raw_turkey & dry_food (food_hours=%.1fh)" % kennel.get_food_hours()
	)

	# Tick 12h -> 50% growth, still puppies; tick another 12h -> 24h total -> all 4 become Adults!
	kennel.fast_forward_hours(12.0)
	var mid_ratio := kennel.get_puppy_growth_ratio(kennel.get_dog(str(p_m["id"])))
	_check(absf(mid_ratio - 0.5) < 0.01 and kennel.get_adults().is_empty(), "12h fed tick advances puppy growth to 50%% (ratio=%.2f)" % mid_ratio)

	var grow_res := kennel.fast_forward_hours(12.0)
	_check(
		(grow_res["grown_ids"] as Array).size() == 4 and kennel.get_adults().size() == 4 and kennel.get_puppies().is_empty(),
		"24h fed wall-clock grows all 4 puppies into Adults"
	)

	# Breeding validation: same gender / different breed rejected
	var bad_breed := kennel.can_breed(str(p_m["id"]), str(p_h["id"]))
	_check(not bool(bad_breed["ok"]), "Breeding same gender / different breed correctly rejected")

	# Breed Rank I -> Rank II -> Rank III -> Rank IV True Friend!
	var b1 := kennel.breed_dogs(str(p_m["id"]), str(p_f["id"]), rng, 1)
	_check(
		bool(b1["ok"]) and bool(b1["ranked_up"]) and int(b1["new_rank"]) == 2 and kennel.get_dog(str(p_m["id"])).is_empty(),
		"Rank I Male + Female breeds Rank II puppy & consumes parents"
	)
	var r2_a := b1["puppy"] as Dictionary
	var r2_b := kennel.adopt_puppy("shepherd", "female" if str(r2_a["gender"]) == "male" else "male", 2, "Нора", rng)
	kennel.add_food_hours(30.0)
	kennel.fast_forward_hours(24.0)

	var b2 := kennel.breed_dogs(str(r2_a["id"]), str(r2_b["id"]), rng, 1)
	_check(bool(b2["ok"]) and int(b2["new_rank"]) == 3, "Rank II pair breeds Rank III puppy")
	var r3_a := b2["puppy"] as Dictionary
	var r3_b := kennel.adopt_puppy("shepherd", "female" if str(r3_a["gender"]) == "male" else "male", 3, "Гром", rng)
	kennel.add_food_hours(30.0)
	kennel.fast_forward_hours(24.0)

	var b3 := kennel.breed_dogs(str(r3_a["id"]), str(r3_b["id"]), rng, 1, true)
	_check(
		bool(b3["ok"]) and int(b3["new_rank"]) == 4 and kennel.dog_has_trait(b3["puppy"] as Dictionary, "true_friend"),
		"Rank III pair breeds Rank IV puppy with True Friend trait!"
	)
	var r4_id := str((b3["puppy"] as Dictionary)["id"])
	kennel.add_food_hours(30.0)
	kennel.fast_forward_hours(24.0)

	# Force known traits on r4 + second adult dog to verify exact bonus math
	var r4_dog := kennel.dogs[r4_id] as Dictionary
	r4_dog["traits"] = [
		{"id": "well_stocked", "rank": 1, "value_pct": 4.0},
		{"id": "bloodhound", "rank": 2, "value_pct": 5.0},
		{"id": "leader", "rank": 3, "value_pct": 5.0},
		{"id": "true_friend", "rank": 4, "value_pct": 100.0},
	]
	kennel.dogs[r4_id] = r4_dog

	var h_id := str(p_h["id"])
	var h_dog := kennel.dogs[h_id] as Dictionary
	h_dog["traits"] = [
		{"id": "well_stocked", "rank": 1, "value_pct": 3.0},
		{"id": "bloodhound", "rank": 2, "value_pct": 3.0},
		{"id": "leader", "rank": 3, "value_pct": 4.0},
	]
	kennel.dogs[h_id] = h_dog

	var act_ok := kennel.set_dog_active(h_id, true)
	var tf_ok := kennel.set_true_friend_companion(r4_id)
	kennel.add_food_hours(10.0)
	_check(
		bool(act_ok["ok"]) and bool(tf_ok["ok"]) and kennel.has_true_friend() and kennel.has_equipped_true_friend(),
		"Equipped active dog + Rank IV True Friend companion cleanly"
	)
	_check(
		absf(kennel.get_bloodhound_bonus() - 0.08) < 0.0001 and absf(kennel.get_damage_bonus() - 0.09) < 0.0001 and absf(kennel.get_xp_bonus() - 0.07) < 0.0001,
		"Active trait bonuses exact while fed (bloodhound=+8%%, leader_dmg=+9%%, xp=+7%%)"
	)

	# Drain food to 0 -> perks MUST deactivate immediately!
	kennel.fast_forward_hours(48.0)
	_check(
		(not kennel.is_fed()) and kennel.get_bloodhound_bonus() == 0.0 and kennel.get_damage_bonus() == 0.0 and kennel.get_xp_bonus() == 0.0,
		"Perks deactivate (0.0) immediately when feeder runs dry"
	)
	kennel.add_food_hours(12.0)

	# Save/Load roundtrip
	var saved := kennel.to_save_dict()
	var kennel2 := KennelSys.new()
	kennel2.from_save_dict(saved, false)
	_check(
		kennel2.get_all_dogs().size() == kennel.get_all_dogs().size() and kennel2.companion_dog_id == r4_id \
		and absf(kennel2.get_damage_bonus() - 0.09) < 0.0001 and absf(kennel2.get_food_hours() - kennel.get_food_hours()) < 0.01,
		"DogKennelSystem save/load roundtrip preserves dogs, slots, companion, food & trait bonuses"
	)

	# 3D Kennel prop spawns with real APK mesh
	var prop := KennelSys.spawn_home_kennel_prop(arena, Vector3(6.0, 0.0, 6.0))
	_check(prop != null and bool(prop.get_meta("used_apk_mesh", false)), "Home Base 3D DogEnclosure spawns with real APK mesh")
	prop.queue_free()
	inv.queue_free()


func _test_companion_dog_3d(arena: Node3D) -> void:
	print("-- 3. CompanionDogController (3D Mesh, Follow, Bite Combat, Stamina Rest, Treats, TF Crate) --")
	var nav := NavGrid.new()
	nav.setup(Vector2(-24.0, -24.0), Vector2(24.0, 24.0), 0.5)
	var vfx := VfxPool.new()
	arena.add_child(vfx)

	var player := PlayerController.new()
	player.vfx_pool = vfx
	player.nav_grid = nav
	arena.add_child(player)
	await get_tree().physics_frame
	player.global_position = Vector3(0.0, 0.0, 0.0)
	player.inventory.set_capacity(20)
	player.inventory.add_item("dog_treat", 2)

	var kennel := KennelSys.new()
	kennel.add_food_hours(12.0)
	var tf := kennel.adopt_puppy("shepherd", "male", 4, "Рекс", null, true)
	var tf_id := str(tf["id"])
	var drec := kennel.dogs[tf_id] as Dictionary
	drec["is_adult"] = true
	drec["traits"] = [
		{"id": "well_stocked", "rank": 1, "value_pct": 5.0},
		{"id": "bloodhound", "rank": 2, "value_pct": 5.0},
		{"id": "leader", "rank": 3, "value_pct": 5.0},
		{"id": "true_friend", "rank": 4, "value_pct": 100.0},
	]
	kennel.dogs[tf_id] = drec
	kennel.set_true_friend_companion(tf_id)

	# Verify all 3 breeds spawn with real APK meshes
	var all_breeds_apk := true
	for br in ["shepherd", "husky", "corgi"]:
		var tmp := CompanionDog.new()
		arena.add_child(tmp)
		tmp.setup({"id": "chk_" + br, "name": br, "breed": br, "rank": 4}, player, kennel, nav, vfx)
		if not tmp.used_apk_mesh:
			all_breeds_apk = false
		tmp.queue_free()
	_check(all_breeds_apk, "All 3 companion dog breeds (shepherd, husky, corgi) load real APK meshes")

	# Spawn Shepherd True Friend companion
	var dog := CompanionDog.new()
	arena.add_child(dog)
	dog.setup(kennel.get_equipped_companion_dog(), player, kennel, nav, vfx)
	await get_tree().physics_frame
	_check(dog.used_apk_mesh and dog.mesh_name_loaded == "shepherd_1", "Active companion uses real APK mesh (%s)" % dog.mesh_name_loaded)

	# Follow test: move player 9m away -> dog catches up to ~2.0m over ~2s of 60Hz physics!
	dog.global_position = Vector3(0.0, 0.0, 0.0)
	player.global_position = Vector3(9.0, 0.0, 0.0)
	for _i in range(130):
		dog._physics_process(1.0 / 60.0)
	var fdist := dog.global_position.distance_to(player.global_position)
	_check(fdist <= CompanionDog.FOLLOW_DIST + 0.4, "Companion dog follows player smoothly (final dist=%.2fm <= 2.4m)" % fdist)

	# Combat test: target enemy -> dog chases, bites for rank+Leader scaled damage, drains stamina!
	var en := EnemyController.new()
	en.setup("floater_bloater", "tf_combat_z", -1, player, nav, vfx, false)
	en.position = Vector3(11.5, 0.0, 0.0)
	arena.add_child(en)
	await get_tree().physics_frame
	player.current_enemy_target = en
	var hp_before := en.health.hp
	var expected_bite := dog.compute_bite_damage() # base 5 + (4-1)*2 = 11, * 1.05 leader = 12
	var stam_before := dog.stamina
	for _i in range(140):
		dog._physics_process(1.0 / 60.0)
	_check(
		en.health.hp < hp_before and expected_bite == 12 and dog.stamina < stam_before,
		"Companion attacks target enemy (HP %d->%d, bite=%d, stamina %.0f->%.0f)" % [hp_before, en.health.hp, expected_bite, stam_before, dog.stamina]
	)

	# Stamina exhaustion -> REST state -> Dog Treat wakes immediately!
	dog.spend_stamina(dog.stamina)
	_check(dog.is_exhausted and dog.dog_state == CompanionDog.DogState.REST and dog.stamina == 0.0, "At 0 stamina companion enters REST state")
	dog._physics_process(1.0)
	var stam_after_rest := dog.stamina
	_check(stam_after_rest > 0.0 and dog.dog_state == CompanionDog.DogState.REST, "Resting regenerates stamina (%.1f/100)" % stam_after_rest)
	var treat_ok := dog.give_treat(player.inventory, "dog_treat")
	_check(
		treat_ok and (not dog.is_exhausted) and dog.dog_state == CompanionDog.DogState.FOLLOW and dog.stamina > stam_after_rest + 50.0,
		"Dog treat restores +60 stamina and immediately wakes companion (stamina=%.1f)" % dog.stamina
	)

	# True Friend locked crate fetch!
	en.queue_free()
	player.current_enemy_target = null
	await get_tree().process_frame
	var tf_loot: Array[Dictionary] = [
		{"item_id": "atv_transmission", "count": 1, "durability": 0},
		{"item_id": "titanium_bar", "count": 2, "durability": 0},
	]
	var crate := CompanionDog.spawn_tf_locked_crate(arena, "alfa_f4_tf_crate", Vector3(13.0, 0.0, 0.0), tf_loot)
	var qres := dog.fetch_true_friend_crate("alfa_f4_tf_crate", crate.global_position, tf_loot, player.inventory, false)
	_check(bool(qres["ok"]) and dog.dog_state == CompanionDog.DogState.FETCH_CRATE, "Companion enters FETCH_CRATE state for True Friend locked chest")
	for _i in range(120):
		dog._physics_process(1.0 / 60.0)
	_check(
		dog.is_tf_crate_opened("alfa_f4_tf_crate") and player.inventory.count_item("atv_transmission") >= 1 and player.inventory.count_item("titanium_bar") >= 2,
		"Companion fetches True Friend locked crate loot into player inventory"
	)

	crate.queue_free()
	dog.queue_free()
	player.queue_free()
	vfx.queue_free()
	await get_tree().process_frame


func _test_endgame_vehicles_and_biomes(arena: Node3D) -> void:
	print("-- 4. EndgameVehiclesSystem (ATV, Boat, Swamp, Ash Grove, Sand Quarry, Dead Island) --")
	var veh := VehicleSys.new()
	var inv := InventoryComp.new()
	arena.add_child(inv)
	inv.set_capacity(30)

	# Verify exact APK table & balanced table both present
	veh.set_balance_mode("exact_apk")
	var exact_atv := veh.get_required_parts("atv")
	var exact_boat := veh.get_required_parts("boat")
	_check(
		int(exact_atv["atv_transmission"]) == 10 and int(exact_atv["engine_parts"]) == 200 and int(exact_boat["propeller"]) == 6 and int(exact_boat["water_pump"]) == 8,
		"Exact APK ATV (10 trans, 200 engine) & Boat (6 prop, 8 pump) tables match LDoE"
	)
	veh.set_balance_mode("balanced")

	# Verify all 4 zones are gated before assembly
	_check(
		(not bool(veh.can_travel_to("swamp_marsh")["ok"])) and (not bool(veh.can_travel_to("ash_grove")["ok"])) \
		and (not bool(veh.can_travel_to("sand_quarry")["ok"])) and (not bool(veh.can_travel_to("dead_island")["ok"])),
		"All 4 endgame biomes blocked before ATV & Boat are assembled"
	)

	# Assemble ATV
	var atv_req := veh.get_required_parts("atv")
	for k in atv_req.keys():
		var need := int(atv_req[k])
		while need > 0:
			var batch := mini(need, 20)
			inv.add_item(str(k), batch)
			veh.install_part("atv", str(k), inv, batch)
			need -= batch
	inv.add_item("gasoline", 4)
	var r_atv := veh.refuel_vehicle("atv", inv)
	_check(
		veh.is_vehicle_built("atv") and bool(r_atv["ok"]) and bool(veh.can_travel_to("swamp_marsh")["ok"]) and bool(veh.can_travel_to("ash_grove")["ok"]),
		"ATV assembly + refuel unlocks Swamp & Ash Grove (fuel=%.0f)" % veh.get_fuel("atv")
	)
	var fuel_pre_atv := veh.get_fuel("atv")
	_check(veh.consume_travel_fuel("swamp_marsh") and veh.get_fuel("atv") < fuel_pre_atv, "ATV consumes travel fuel on Swamp departure")

	# Assemble Motorboat
	var boat_req := veh.get_required_parts("boat")
	for k in boat_req.keys():
		var need := int(boat_req[k])
		while need > 0:
			var batch := mini(need, 20)
			inv.add_item(str(k), batch)
			veh.install_part("boat", str(k), inv, batch)
			need -= batch
	var r_boat := veh.refuel_vehicle("boat", inv)
	_check(
		veh.is_vehicle_built("boat") and bool(r_boat["ok"]) and bool(veh.can_travel_to("sand_quarry")["ok"]) and bool(veh.can_travel_to("dead_island")["ok"]),
		"Motorboat assembly + refuel unlocks Sand Quarry & Dead Island (fuel=%.0f)" % veh.get_fuel("boat")
	)
	var fuel_pre_boat := veh.get_fuel("boat")
	_check(veh.consume_travel_fuel("dead_island") and veh.get_fuel("boat") < fuel_pre_boat, "Motorboat consumes travel fuel on Dead Island departure")

	# Save/Load roundtrip
	var vsaved := veh.to_save_dict()
	var veh2 := VehicleSys.new()
	veh2.from_save_dict(vsaved)
	_check(
		veh2.is_vehicle_built("atv") and veh2.is_vehicle_built("boat") and absf(veh2.get_fuel("atv") - veh.get_fuel("atv")) < 0.01 \
		and veh2.get_unlocked_locations().size() == 4,
		"EndgameVehiclesSystem save/load preserves ATV/Boat build, fuel & all 4 unlocked biomes"
	)

	# Build all 4 playable biomes & verify APK meshes, mud slow, harvesting & alligators!
	var nav := NavGrid.new()
	var vfx := VfxPool.new()
	arena.add_child(vfx)
	var player := PlayerController.new()
	player.vfx_pool = vfx
	player.nav_grid = nav
	arena.add_child(player)
	await get_tree().physics_frame
	player.inventory.set_capacity(30)
	player.inventory.add_item("iron_hatchet", 1)
	player.inventory.add_item("iron_pickaxe", 1)

	for loc_id in ["swamp_marsh", "ash_grove", "sand_quarry", "dead_island"]:
		var znode := Node3D.new()
		znode.name = "Biome_" + loc_id
		arena.add_child(znode)
		var bres := VehicleSys.build_endgame_biome(znode, loc_id, player, vfx, nav)
		var hlist: Array = bres["harvestables"] as Array
		var elist: Array = bres["enemies"] as Array
		var clist: Array = bres["chests"] as Array
		var apk_n := int(bres["apk_meshes_used"])
		_check(
			apk_n >= 10 and not hlist.is_empty() and not elist.is_empty() and not clist.is_empty(),
			"Biome '%s' populated cleanly (apk_meshes=%d, nodes=%d, enemies=%d, chests=%d)" % [loc_id, apk_n, hlist.size(), elist.size(), clist.size()]
		)

		# Test harvesting one node of each distinct resource kind in this biome
		var tested_kinds: Dictionary = {}
		for hn_v in hlist:
			var hn := hn_v as Node3D
			var rk := str(hn.get("resource_kind"))
			if tested_kinds.has(rk):
				continue
			tested_kinds[rk] = true
			var yid := str(hn.get("yield_item"))
			var pre_cnt := player.inventory.count_item(yid)
			var hit_ok := bool(hn.call("apply_hit", player))
			_check(hit_ok and player.inventory.count_item(yid) > pre_cnt, "Harvested '%s' -> +%s in '%s'" % [rk, yid, loc_id])

		# On Swamp Marsh, verify Mud Slow zone AND Alligator combat/loot!
		if loc_id == "swamp_marsh":
			var mzones: Array = bres["mud_zones"] as Array
			var mon := znode.get_node_or_null("MudSlowMonitor")
			_check(not mzones.is_empty() and mon != null, "Swamp Marsh spawns mud slow zones & MudSlowMonitor (%d puddles)" % mzones.size())
			if not mzones.is_empty() and mon != null:
				player.global_position = (mzones[0] as Dictionary)["pos"] as Vector3
				mon.call("_physics_process", 0.05)
				var slowed := bool(player.get_meta("in_swamp_mud", false)) and WorldState.perks.has_effect("slow")
				_check(slowed, "Standing in Swamp mud puddle flags in_swamp_mud & applies slow speed debuff")
				WorldState.perks.clear_effects()

			var gator: Node3D = null
			for ev in elist:
				if str((ev as Node).name).begins_with("Alligator_"):
					gator = ev as Node3D
					break
			_check(gator != null and bool(gator.get_meta("used_apk_mesh", false)) and bool(gator.call("is_alive_enemy")), "Swamp Alligator spawns with real APK mesh in 'enemies' group")
			if gator != null:
				gator.call("receive_damage", 500, true, player)
				_check((not bool(gator.call("is_alive_enemy"))) and not (gator.call("get_loot_items") as Array).is_empty(), "Defeated Swamp Alligator drops lootable corpse")

		znode.queue_free()
		await get_tree().process_frame

	player.queue_free()
	vfx.queue_free()
	inv.queue_free()


func _test_ui_views(arena: Node3D) -> void:
	print("-- 5. DogAndVehicleViews UI (Dog Kennel, ATV & Boat Panels) --")
	var inv := InventoryComp.new()
	arena.add_child(inv)
	inv.set_capacity(20)
	inv.add_item("raw_meat", 5)
	inv.add_item("gasoline", 3)
	inv.add_item("atv_transmission", 2)
	inv.add_item("propeller", 2)

	var kennel := KennelSys.new()
	kennel.add_food_hours(6.0)
	kennel.adopt_puppy("shepherd", "male", 1, "Рекс")
	var veh := VehicleSys.new()

	var views := ViewsCls.new()
	arena.add_child(views)
	await get_tree().process_frame

	views.open_dog_kennel(kennel, inv)
	_check(views.is_any_open() and views.get_active_panel() == "dog_kennel", "Dog Kennel UI opens cleanly")

	views.open_atv(veh, inv)
	_check(views.is_any_open() and views.get_active_panel() == "atv", "ATV Assembly & Refuel UI opens cleanly")

	views.open_boat(veh, inv)
	_check(views.is_any_open() and views.get_active_panel() == "boat", "Motorboat Assembly & Refuel UI opens cleanly")

	views.close_all()
	_check(not views.is_any_open(), "DogAndVehicleViews closes cleanly and unblocks gameplay input")

	views.queue_free()
	inv.queue_free()
