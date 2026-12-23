extends Node

const EndgameZone = preload("res://src/world/EndgameLocationZone.gd")
const PortLabViews = preload("res://src/ui/views/PortAndLabViews.gd")

var _passed: int = 0
var _failed: int = 0


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	call_deferred("_run_all")


func _assert(cond: bool, msg: String) -> void:
	if cond:
		_passed += 1
		print("[PASS] %s" % msg)
	else:
		_failed += 1
		push_error("[FAIL] %s" % msg)
		print("[FAIL] %s" % msg)


func _run_all() -> void:
	await get_tree().process_frame
	EndgameZone.reset_state()
	EndgameZone.register_endgame_configs()

	var zm := ZoneManager.new()
	add_child(zm)
	var views := PortLabViews.new()
	add_child(views)
	await get_tree().process_frame

	var player: PlayerController = zm.player
	var vfx: VfxPool = zm.vfx_pool
	var nav: NavGrid = zm.nav_grid
	player.inventory.set_capacity(30)
	for si in range(player.inventory.get_capacity()):
		player.inventory.set_slot(si, {})

	# 1. Verify 100% APK sprite coverage across all snippets, perks, threats, crates, locations
	var sprite_keys: Array[String] = []
	for k in EndgameZone.NEW_ITEMS_SNIPPET.keys():
		sprite_keys.append(str((EndgameZone.NEW_ITEMS_SNIPPET[k] as Dictionary).get("icon_sprite", "")))
	for k in EndgameZone.NEW_LOCATIONS_SNIPPET.keys():
		sprite_keys.append(str((EndgameZone.NEW_LOCATIONS_SNIPPET[k] as Dictionary).get("preview_sprite", "")))
	for k in EndgameZone.DELIVERY_CRATES.keys():
		sprite_keys.append(str((EndgameZone.DELIVERY_CRATES[k] as Dictionary).get("icon_sprite", "")))
	for k in EndgameZone.LAB_PERKS.keys():
		sprite_keys.append(str((EndgameZone.LAB_PERKS[k] as Dictionary).get("icon_sprite", "")))
	for k in EndgameZone.LAB_THREATS.keys():
		sprite_keys.append(str((EndgameZone.LAB_THREATS[k] as Dictionary).get("icon_sprite", "")))
	sprite_keys.append("Icon_Delivery_Currency")
	sprite_keys.append("Icon_GenesisLab")

	var missing_sprites: Array[String] = []
	for sk in sprite_keys:
		if sk.is_empty() or AssetRegistry.resolve_sprite_key(sk).is_empty() or AssetRegistry.get_sprite(sk).is_empty():
			missing_sprites.append(sk)
	_assert(missing_sprites.is_empty(), "100%% verified APK sprites (%d/%d valid, missing=%s)" % [
		sprite_keys.size() - missing_sprites.size(), sprite_keys.size(), str(missing_sprites)
	])

	# 2. Load & verify ALL 5 real compiled APK scenes (0 missing meshes, valid spawns, openable doors)
	for sid in EndgameZone.ENDGAME_ZONE_IDS:
		_assert(EndgameZone.has_compiled_scene(sid), "Compiled APK scene available: %s" % sid)
		var zone := EndgameZone.new()
		add_child(zone)
		var sp := zone.build(sid, player, vfx, nav)
		await get_tree().physics_frame
		_assert(zone.assembled_mesh_count > 20, "%s assembled real APK meshes (%d)" % [sid, zone.assembled_mesh_count])
		_assert(zone.missing_mesh_count == 0, "%s has 0 missing meshes (got %d)" % [sid, zone.missing_mesh_count])
		_assert(sp.length() < 100.0, "%s valid walkable spawn %s" % [sid, str(sp)])
		remove_child(zone)
		zone.queue_free()
		await get_tree().process_frame

	# 3. PORT: Delivery Station (Rep Lv.1-50, Sunken Crane Key), Crane Sunken Box -> DragBox, Motorboat Dock, UI
	var port_zone := EndgameZone.new()
	add_child(port_zone)
	port_zone.build("port", player, vfx, nav)
	await get_tree().physics_frame

	player.inventory.add_item("wood_log", 20)
	player.inventory.add_item("stone", 20)
	player.inventory.add_item("iron_ore", 20)
	player.inventory.add_item("rope", 20)

	var pack1 := EndgameZone.pack_delivery_crate("delivery_box_wood", player.inventory)
	var pack2 := EndgameZone.pack_delivery_crate("delivery_box_mil", player.inventory)
	_assert(bool(pack1.get("ok", false)) and bool(pack2.get("ok", false)), "Port Delivery packed wood & military crates")

	var disp := EndgameZone.dispatch_delivery("quarantine_bridge", player.inventory, true, 0)
	_assert(bool(disp.get("ok", false)) and int(disp.get("new_level", 1)) >= 2, "Port Delivery raised reputation Lv.1 -> Lv.%d (+%d rep)" % [
		int(disp.get("new_level", 1)), int(disp.get("rep_gained", 0))
	])
	var keys_claimed := EndgameZone.claim_sunken_keys(player.inventory)
	_assert(keys_claimed >= 1 and player.inventory.count_item("sunken_crane_key") >= 1, "Claimed Sunken Crane Key (%d)" % keys_claimed)

	var sunken_pickup := port_zone.hoist_sunken_box(player)
	_assert(sunken_pickup != null and bool(sunken_pickup.get_meta("sunken_box", false)), "Port Crane hoisted Sunken Box DragBox pickup")
	var carrier := DragBoxCarrier.get_or_attach(player)
	var picked_sunken := carrier.pickup_cargo("infected_box", sunken_pickup)
	_assert(picked_sunken and carrier.is_carrying(), "Player picked up hoisted Sunken Box via DragBoxCarrier")
	carrier._release_carried_state()
	carrier.cargo_changed.emit("")

	# Motorboat assembly & boarding
	player.inventory.add_item("propeller", 2)
	player.inventory.add_item("water_pump", 4)
	player.inventory.add_item("glass", 8)
	player.inventory.add_item("rubber_hose", 8)
	player.inventory.add_item("fiberglass", 6)
	player.inventory.add_item("engine_parts", 6)
	var boat_res := port_zone.interact_motorboat_dock(player)
	_assert(bool(boat_res.get("built", false)), "Port Dock assembled Motorboat from Sewer boat parts")
	var sailed := [false]
	port_zone.request_motorboat_voyage.connect(func(_dest: String) -> void: sailed[0] = true)
	port_zone.interact_motorboat_dock(player)
	_assert(sailed[0], "Port Dock boards built Motorboat")

	views.open_port_delivery(player.inventory, port_zone)
	_assert(views.is_any_open(), "PortLabViews Port Delivery UI opens cleanly")
	views.close_all()

	remove_child(port_zone)
	port_zone.queue_free()
	await get_tree().process_frame

	# 4. SEWERS: Enemies, Guaranteed Boat Parts, Upper-Floor Collapsing Risk Ladder
	var sewer_zone := EndgameZone.new()
	add_child(sewer_zone)
	sewer_zone.build("sewers", player, vfx, nav)
	await get_tree().physics_frame

	var sewer_enemy_types := {}
	for en in sewer_zone.get_spawned_enemies():
		sewer_enemy_types[en.enemy_id] = true
	_assert(
		sewer_enemy_types.has("toxic_spewer") and sewer_enemy_types.has("berserker") and sewer_enemy_types.has("fetid_corpse"),
		"Sewers spawned Toxic Spewer, Berserker & Fetid Corpse (%s)" % str(sewer_enemy_types.keys())
	)

	var found_boat_parts := {}
	for lc in sewer_zone.get_spawned_chests():
		for s in lc.items:
			var iid := str(s.get("item_id", ""))
			if iid in ["propeller", "water_pump", "glass", "rubber_hose"]:
				found_boat_parts[iid] = true
	_assert(found_boat_parts.size() == 4, "Sewers chests guarantee all 4 boat parts (%s)" % str(found_boat_parts.keys()))

	var warned := [false]
	sewer_zone.sewer_ladder_warning.connect(func(_w: String) -> void: warned[0] = true)
	var ladder_res := sewer_zone.climb_sewer_risk_ladder("east_cellar", player)
	_assert(bool(ladder_res.get("ok", false)) and warned[0] and bool(EndgameZone.state["sewer_upper_risk_active"]), "Sewers risk ladder emits collapsing warning & spawns upper ambush + bonus boat vault")

	remove_child(sewer_zone)
	sewer_zone.queue_free()
	await get_tree().process_frame

	# 5. GENESIS LAB: Bioreactor Fuel, Perk + Threat Modifiers, Sector A1/A2 Doors, Bosses & A-Rank Cards, UI
	var lab_zone := EndgameZone.new()
	add_child(lab_zone)
	lab_zone.build("genesis_lab", player, vfx, nav)
	await get_tree().physics_frame

	var pre_a1 := lab_zone.enter_lab_sector("A1")
	_assert(not bool(pre_a1.get("ok", false)), "Genesis Lab blocks Sector A1 when Bioreactor unpowered")

	player.inventory.add_item("spore_sample", 3)
	player.inventory.add_item("berries", 5)
	var bio1 := EndgameZone.fuel_bioreactor(player.inventory, "spore_sample", 2)
	var bio2 := EndgameZone.fuel_bioreactor(player.inventory, "berries", 2)
	_assert(bool(bio1.get("a1_powered", false)) and bool(bio2.get("a2_powered", false)), "Bioreactor fueled to %d%% powering Sector A1 & A2" % int(bio2.get("charge", 0)))

	var mod_res := lab_zone.select_lab_modifiers("perk_new_rules", "threat_boss_enrage")
	_assert(bool(mod_res.get("ok", false)), "Lab Terminal applied perk_new_rules + threat_boss_enrage")

	var a1_res := lab_zone.enter_lab_sector("A1")
	var a2_res := lab_zone.enter_lab_sector("A2")
	_assert(bool(a1_res.get("ok", false)) and bool(a2_res.get("ok", false)), "Genesis Lab opened Sector A1 & A2 security airlocks")

	var found_necrotic: EnemyController = null
	var found_carrion: EnemyController = null
	for en in lab_zone.get_spawned_enemies():
		if en.enemy_id == "necrotic_hybrid":
			found_necrotic = en
		elif en.enemy_id == "carrion_mk7":
			found_carrion = en
	_assert(found_necrotic != null and found_carrion != null, "Genesis Lab spawned Necrotic Hybrid (A1) & Carrion Mk VII (A2)")
	_assert(found_necrotic.health.max_hp > 1400 and found_carrion.health.max_hp > 1800, "threat_boss_enrage scaled boss HP (%d / %d)" % [
		found_necrotic.health.max_hp, found_carrion.health.max_hp
	])

	var cards_before := player.inventory.count_item("lab_card_a")
	found_necrotic.health.apply_damage(99999, 0.0, false, player, true)
	found_carrion.health.apply_damage(99999, 0.0, false, player, true)
	var cards_after := player.inventory.count_item("lab_card_a")
	var hard_cards := player.inventory.count_item("lab_card_a_hard")
	_assert(cards_after >= cards_before + 6 and hard_cards >= 1, "Lab bosses dropped A-Rank cards (+%d A-cards, +%d A+ cards)" % [
		cards_after - cards_before, hard_cards
	])

	views.open_lab_terminal(player.inventory, lab_zone)
	_assert(views.is_any_open(), "PortLabViews Genesis Lab Terminal UI opens cleanly")
	views.close_all()

	remove_child(lab_zone)
	lab_zone.queue_free()
	await get_tree().process_frame

	# 6. WATCHTOWERS (NORTH & EAST): DragBox Generator + Inventory Generator, Fog Clear, Permanent Unlock, Horde Wave
	_assert(not EndgameZone.is_location_unlocked("oak_woods"), "Oak Woods locked before Northern Watchtower")
	_assert(not EndgameZone.is_location_unlocked("swamp_mire"), "Swamp Mire locked before Eastern Watchtower")

	var wt_north := EndgameZone.new()
	add_child(wt_north)
	wt_north.build("watchtower_north", player, vfx, nav)
	await get_tree().physics_frame

	var picked_gen := carrier.pickup_cargo("generator", null)
	_assert(picked_gen and carrier.carried_cargo_id == "generator", "Player carries real DragBoxCarrier generator at Northern Watchtower")
	var wt_n_res := wt_north.try_install_generator(player)
	_assert(
		bool(wt_n_res.get("ok", false))
		and str(wt_n_res.get("source", "")) == "dragbox"
		and not carrier.is_carrying()
		and EndgameZone.is_region_unlocked("north")
		and EndgameZone.is_location_unlocked("oak_woods")
		and EndgameZone.is_location_unlocked("winter_pine_forest")
		and int(wt_n_res.get("horde_count", 0)) >= 6,
		"Northern Watchtower consumed DragBox generator, cleared North fog, unlocked Oak/Winter & spawned horde (%d)" % int(wt_n_res.get("horde_count", 0))
	)
	remove_child(wt_north)
	wt_north.queue_free()
	await get_tree().process_frame

	var wt_east := EndgameZone.new()
	add_child(wt_east)
	wt_east.build("watchtower_east", player, vfx, nav)
	await get_tree().physics_frame

	player.inventory.add_item("generator", 1)
	var wt_e_res := wt_east.try_install_generator(player)
	_assert(
		bool(wt_e_res.get("ok", false))
		and str(wt_e_res.get("source", "")) == "inventory"
		and EndgameZone.is_region_unlocked("east")
		and EndgameZone.is_location_unlocked("swamp_mire")
		and int(wt_e_res.get("horde_count", 0)) >= 6,
		"Eastern Watchtower consumed crafted generator, cleared East fog, unlocked PD/Swamp & spawned horde (%d)" % int(wt_e_res.get("horde_count", 0))
	)
	remove_child(wt_east)
	wt_east.queue_free()

	# 7. Serialization round-trip check
	var saved := EndgameZone.serialize_state()
	EndgameZone.reset_state()
	EndgameZone.deserialize_state(saved)
	_assert(
		EndgameZone.is_region_unlocked("north")
		and EndgameZone.is_region_unlocked("east")
		and int(EndgameZone.state.get("port_rep_level", 1)) >= 2
		and bool(EndgameZone.state.get("motorboat_built", false)),
		"EndgameZone state serialize/deserialize round-trip preserves all progression"
	)

	print("==============================================")
	print("ENDGAME ZONES TEST SUMMARY: %d PASSED, %d FAILED" % [_passed, _failed])
	print("==============================================")
	zm.queue_free()
	views.queue_free()
	get_tree().quit(0 if _failed == 0 else 1)
