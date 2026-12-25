class_name ResourceZone
extends Node3D
## Procedural LDOE outdoor zone: Pine Grove/Forest/Wood, Limestone Ridge/Cliffs, Airdrop & Trader.

signal request_exit_to_map()
signal request_trader_dialog()
signal request_police_terminal()
signal request_chopper()

const EXIT_BORDER_M: float = 24.2

var location_id: String = "pine_grove"
var nav_grid: NavGrid = null
var spawn_pos: Vector3 = Vector3(0.0, 0.0, 17.5)
var _player: PlayerController = null
var _vfx: VfxPool = null
var _exiting_to_map: bool = false
var _arena_wave: int = 0
var _arena_active: bool = false
var _arena_enemies: Array[EnemyController] = []


func build(loc_id: String, player: PlayerController, vfx: VfxPool, p_nav: NavGrid) -> Vector3:
	location_id = loc_id
	_player = player
	_vfx = vfx
	_exiting_to_map = false
	_arena_wave = 0
	_arena_active = false
	_arena_enemies.clear()
	nav_grid = p_nav
	spawn_pos = Vector3(0.0, 0.0, 17.5)
	name = "Zone_" + loc_id
	nav_grid.setup(Vector2(-28.0, -28.0), Vector2(28.0, 28.0), 0.5)

	var loc_def := ConfigDB.get_location(loc_id)
	var danger := int(loc_def.get("danger", 1))
	var biome := str(loc_def.get("biome", "pine"))
	var kind := str(loc_def.get("kind", "resource"))

	add_child(BunkerZone._make_wasteland_ground(60.0, biome))

	if loc_id in ["swamp_marsh", "swamp_mire", "ash_grove", "sand_quarry", "dead_island"]:
		var biome_key := "swamp_marsh" if loc_id == "swamp_mire" else loc_id
		var bres := EndgameVehiclesSystem.build_endgame_biome(self, biome_key, player, vfx, nav_grid)
		spawn_pos = bres.get("spawn_pos", Vector3(0.0, 0.0, 17.5)) as Vector3
		return spawn_pos

	var rng := RandomNumberGenerator.new()
	rng.seed = int(Time.get_ticks_usec()) ^ loc_id.hash()

	# Grass tufts for rich outdoor detail (skip lush green grass on snowy winter maps)
	if biome != "winter":
		for _g in range(48):
			var tuft := RigBuilder.build_prefab("grass_tuft", false)
			tuft.position = Vector3(rng.randf_range(-21.0, 21.0), 0.0, rng.randf_range(-21.0, 21.0))
			tuft.rotation.y = rng.randf() * TAU
			add_child(tuft)

	if kind == "trader":
		_build_trader(rng)
	elif kind == "event":
		_build_airdrop(rng, player, vfx)
	elif kind == "rest_stop":
		_build_rest_stop(rng, player, vfx)
	elif kind == "convoy":
		_build_destroyed_convoy(rng, player, vfx)
	elif kind == "motel":
		_build_motel(rng, player, vfx)
	elif kind == "gas_station":
		_build_gas_station(rng, player, vfx)
	elif kind == "police_station":
		_build_police_station(rng, player, vfx)
	elif kind == "floppy":
		_build_floppy_forest(rng, player, vfx)
	else:
		_build_resource_biome(biome, danger, rng, player, vfx)

	return spawn_pos


func _physics_process(_delta: float) -> void:
	if _arena_active and not _arena_enemies.is_empty():
		var alive := 0
		for e in _arena_enemies:
			if is_instance_valid(e) and e.is_alive_enemy():
				alive += 1
		if alive == 0:
			_arena_active = false
			_arena_enemies.clear()
			if _arena_wave > WorldState.police_wave_best:
				WorldState.police_wave_best = _arena_wave
			var reward_id := "police_badge_blue" if (_arena_wave % 5 == 0) else ("police_badge_green" if (_arena_wave % 3 == 0) else "police_badge_brown")
			if is_instance_valid(_player):
				_player.inventory.add_item(reward_id, 1)
				WorldState.add_xp(80 + _arena_wave * 20)
			AudioHub.play_sfx("sounds_character_level_up", -3.0)
			EventBus.toast_requested.emit("Волна %d Арены ПУ пройдена! Награда: %s" % [_arena_wave, str(ConfigDB.get_item(reward_id).get("name", reward_id))])
	if _exiting_to_map or not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD:
		return
	var p := _player.global_position
	if absf(p.x) >= EXIT_BORDER_M or absf(p.z) >= EXIT_BORDER_M:
		_exiting_to_map = true
		request_exit_to_map.emit()


func _build_resource_biome(biome: String, danger: int, rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	# Exact APK Quadtree Space Partition (LocationGeneratorSpacePartition) with inner/outer rings!
	var partition := LocationSpacePartition.new()
	partition.setup(Vector2(-21.0, -21.0), Vector2(42.0, 38.0), 6)
	# Reserve PlayerSpawnFreeArea at southern frontier (ProceduralLocationGeneratorUtils)
	partition.occupy_area(Vector2(spawn_pos.x, spawn_pos.z), Vector2(5.5, 5.5))

	# Real Kefir server resource balance from packs/configs.ldoepak -> so/kefir_resource_zones (scaled to playable yard)
	var kz_all := AssetRegistry.get_so_data("so/kefir_resource_zones")
	var kz_counts: Dictionary = ((kz_all.get(location_id, {}) as Dictionary).get("counts", {}) as Dictionary)
	var tree_cnt := clampi(int(kz_counts.get("tree", 22 if biome in ["pine", "oak"] else 8)), 6, 30)
	var rock_cnt := clampi(int(kz_counts.get("rock", 8 if biome in ["pine", "oak"] else 20)), 4, 22)
	var iron_cnt := clampi(int(kz_counts.get("iron", 4 + danger * 3)), 0 if (biome == "pine" and danger == 1) else 2, 14)
	var berry_cnt := clampi(int(kz_counts.get("berry", 7)), 4, 12)
	var fiber_cnt := clampi(int(kz_counts.get("fiber", 8)), 6, 16)
	var wood_cnt := clampi(int(kz_counts.get("wood", 6)), 4, 14)
	var stone_cnt := clampi(int(kz_counts.get("stone", 5 if biome == "pine" else 8)), 4, 14)
	var mush_cnt := clampi(int(kz_counts.get("mushroom", 4 if biome in ["pine", "oak"] else 2)), 2, 10)

	var tree_kind := "oak" if biome == "oak" else "tree"
	var tree_variants: Array[String] = ["pine_tree", "pine_tree", "pine_tree", "pine_tree_1"]
	if biome == "oak":
		tree_variants = ["oak_tree", "maple_tree"]

	# Place resources with exact Unity prefab_meta collider footprints & LocationGrounding!
	ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, tree_kind, tree_cnt, rng, vfx, 0, tree_variants, 1.0)
	ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "rock", rock_cnt, rng, vfx, 0, [], 0.8)
	if biome == "winter":
		var copper_cnt := clampi(int(kz_counts.get("copper", 5 + danger)), 4, 10)
		ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "copper", copper_cnt, rng, vfx, 0, [], 0.9)
		ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "iron", maxi(2, iron_cnt / 2), rng, vfx, 0, [], 0.8)
	else:
		ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "iron", iron_cnt, rng, vfx, 0, [], 0.8)
	ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "berry", berry_cnt, rng, vfx, 0, [], 0.6)
	ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "mushroom", mush_cnt, rng, vfx, 0, [], 0.6)
	ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "fiber", fiber_cnt, rng, vfx, 0, [], 0.5)
	ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "wood", wood_cnt, rng, vfx, 0, [], 0.5)
	ProceduralLocationGenerator.spawn_resource_batch(self, partition, nav_grid, "stone", stone_cnt, rng, vfx, 0, [], 0.5)

	# Crates (2-4 per zone) with exact Chest_Medium footprint
	var crate_table := "pine_crate" if danger == 1 else ("yellow_crate" if danger == 2 else "red_crate")
	var crate_sz := ProceduralLocationGenerator.get_prefab_placement_size("crate", 1.2)
	for ci in range(2 + danger):
		var slot := ProceduralLocationGenerator.place_in_partition(partition, crate_sz, rng)
		if not bool(slot.get("found", false)):
			continue
		var lc := LootContainer.new()
		lc.setup("%s_crate_%d" % [location_id, ci], "Ящик с припасами", "crate", crate_table, -1, 1.2)
		lc.position = slot["pos"] as Vector3
		lc.rotation.y = rng.randf() * TAU
		LocationGrounding.ground_prefab_node(lc, "crate", 0.0)
		add_child(lc)

	# Enemies scaled by danger tier (1=green, 2=yellow, 3=red)
	var pool: Array[String] = ["roaming_zombie", "fast_biter"]
	if danger == 2:
		pool = ["roaming_zombie", "fast_biter", "floater_bloater", "toxic_spitter"]
	elif danger >= 3:
		pool = ["fast_biter", "toxic_spitter", "floater_bloater", "toxic_abomination"]
	var z_cnt := 4 + danger * 3
	for zi in range(z_cnt):
		var slot := ProceduralLocationGenerator.place_in_partition(partition, Vector2(2.6, 2.6), rng)
		if not bool(slot.get("found", false)):
			continue
		var en := EnemyController.new()
		en.setup(pool[zi % pool.size()], "%s_z_%d" % [location_id, zi], -1, player, nav_grid, vfx, false)
		en.position = slot["pos"] as Vector3
		en.rotation.y = rng.randf() * TAU
		add_child(en)

	# Authentic AI Survivor bots (heal <45% HP, flee <25%, drop lootable corpse with partial-durability gear!)
	var bot_cnt := 2 if danger >= 3 else 1
	for bi in range(bot_cnt):
		var slot := ProceduralLocationGenerator.place_in_partition(partition, Vector2(1.4, 1.4), rng)
		var bpos: Vector3 = (slot["pos"] as Vector3) if bool(slot.get("found", false)) else Vector3(rng.randf_range(-14.0, 14.0), 0.0, rng.randf_range(-14.0, 6.0))
		var bot := AiSurvivorController.new()
		bot.position = bpos
		add_child(bot)
		bot.setup(danger, "%s_bot_%d" % [location_id, bi], player, nav_grid, vfx)

	# Authentic Wildlife (Deer stealth ambush, Wolf/Rabid Wolf aggro, Fox) using real APK animal meshes!
	var wildlife_list: Array[String] = ["deer", "deer", "wolf" if danger < 2 else "rabid_wolf"]
	if biome == "pine" or biome == "winter":
		wildlife_list.append("fox")
	if biome == "winter":
		wildlife_list.append("fox")
	for wi in range(wildlife_list.size()):
		var slot := ProceduralLocationGenerator.place_in_partition(partition, Vector2(1.4, 1.4), rng)
		var wpos: Vector3 = (slot["pos"] as Vector3) if bool(slot.get("found", false)) else Vector3(rng.randf_range(-15.0, 15.0), 0.0, rng.randf_range(-15.0, 8.0))
		var wl := WildlifeController.new()
		wl.position = wpos
		add_child(wl)
		wl.setup(wildlife_list[wi], "%s_wl_%d" % [location_id, wi], player, nav_grid, vfx)
		wl.effect_system = WorldState.perks


func _build_airdrop(rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	spawn_pos = Vector3(0.0, 0.0, 9.2)
	var drop := LootContainer.new()
	drop.setup("airdrop_main", "Гуманитарный груз", "airdrop_crate", "airdrop_crate", -1, 1.5)
	drop.position = Vector3(0.0, 0.0, 0.0)
	add_child(drop)
	for zi in range(5):
		var ang := float(zi) * TAU / 5.0
		var en := EnemyController.new()
		en.setup("fast_biter" if zi < 3 else "floater_bloater", "airdrop_z_%d" % zi, -1, player, nav_grid, vfx, false)
		en.position = Vector3(cos(ang) * 7.5, 0.0, sin(ang) * 7.5)
		add_child(en)
	for _i in range(10):
		var hn := HarvestableNode.new()
		hn.setup("tree", vfx)
		hn.position = Vector3(rng.randf_range(-18, 18), 0.0, rng.randf_range(-18, 12))
		if hn.position.length() < 6.0:
			hn.position.x += 9.0
		add_child(hn)


func _build_rest_stop(rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	spawn_pos = Vector3(0.0, 0.0, 14.0)
	for ci in range(3):
		var ang := float(ci) * (TAU / 3.0) + 0.4
		var pos := Vector3(cos(ang) * 3.8, 0.0, sin(ang) * 3.8)
		var lc := LootContainer.new()
		lc.setup("rest_stop_crate_%d" % ci, "Багаж байкера", "crate", "red_crate" if ci == 0 else "gas_station_chest", -1, 1.1)
		lc.position = pos
		lc.rotation.y = rng.randf() * TAU
		add_child(lc)
	for bi in range(3):
		var bot := AiSurvivorController.new()
		bot.position = Vector3(-4.5 + float(bi) * 4.5, 0.0, -3.5 + rng.randf_range(-1.5, 1.5))
		add_child(bot)
		bot.setup(3, "rest_stop_biker_%d" % bi, player, nav_grid, vfx)
	for zi in range(4):
		var en := EnemyController.new()
		en.setup("fast_biter" if zi < 3 else "toxic_abomination", "rest_stop_z_%d" % zi, -1, player, nav_grid, vfx, false)
		en.position = Vector3(rng.randf_range(-10.0, 10.0), 0.0, rng.randf_range(-10.0, 4.0))
		add_child(en)


func _build_destroyed_convoy(rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	spawn_pos = Vector3(0.0, 0.0, 15.0)
	var car := RigBuilder.build_prefab("old_pickup_car", true)
	car.position = Vector3(-2.5, 0.0, -1.5)
	car.rotation_degrees.y = 28.0
	add_child(car)
	for ci in range(3):
		var lc := LootContainer.new()
		lc.setup("convoy_crate_%d" % ci, "Военный ящик конвоя", "crate", "airdrop_crate" if ci == 0 else "yellow_crate", -1, 1.15)
		lc.position = Vector3(-3.0 + float(ci) * 3.2, 0.0, 2.2 - float(ci) * 1.4)
		lc.rotation.y = rng.randf() * TAU
		add_child(lc)
	for zi in range(6):
		var etype := "fast_biter" if zi < 3 else ("toxic_spitter" if zi < 5 else "floater_bloater")
		var en := EnemyController.new()
		en.setup(etype, "convoy_z_%d" % zi, -1, player, nav_grid, vfx, false)
		en.position = Vector3(rng.randf_range(-9.0, 9.0), 0.0, rng.randf_range(-8.0, 6.0))
		add_child(en)


func _build_trader(rng: RandomNumberGenerator) -> void:
	spawn_pos = Vector3(0.0, 0.0, 8.2)
	var van := RigBuilder.build_prefab("caravan_pickup", true)
	van.position = Vector3(-2.5, 0.0, -1.5)
	van.rotation_degrees.y = 22.0
	add_child(van)

	var npc_rig := RigBuilder.build_rig("trader_npc", true)
	if not npc_rig.is_empty():
		var nr := npc_rig["root"] as Node3D
		nr.position = Vector3(1.8, 0.0, 0.8)
		nr.rotation_degrees.y = -20.0
		add_child(nr)
	var tic := InteractableComp.new()
	tic.interact_id = "trader_joe"
	tic.interact_kind = "npc"
	tic.display_name = "Торговец Джо (Обмен)"
	tic.radius = 2.6
	tic.ring_radius = 0.9
	tic.position = Vector3(1.8, 0.0, 0.8)
	tic.add_to_group("interactables")
	add_child(tic)
	tic.interacted.connect(func(_actor: Node3D) -> void: request_trader_dialog.emit())


func _spawn_static_mesh_prop(mesh_name: String, mat_name: String, pos: Vector3, rot_y: float = 0.0, scl: float = 1.0) -> void:
	var m := AssetRegistry.get_mesh(mesh_name)
	if m == null:
		return
	var mi := MeshInstance3D.new()
	mi.mesh = m
	mi.position = pos
	mi.rotation_degrees.y = rot_y
	mi.scale = Vector3(scl, scl, scl)
	var mat: Material = MaterialFactory.get_material(mat_name)
	if mat == null:
		mat = MaterialFactory.make_prop_material(mat_name)
	if mat != null:
		for si in range(m.get_surface_count()):
			mi.set_surface_override_material(si, mat)
	add_child(mi)


func _build_motel(rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	# Abandoned roadside Motel with guaranteed Grenade chest, abandoned vehicles, billboard & infected!
	spawn_pos = Vector3(0.0, 0.0, 9.2)
	var truck := RigBuilder.build_prefab("pickup_truck", true)
	truck.position = Vector3(-4.6, 0.0, 5.6)
	truck.rotation_degrees.y = 22.0
	add_child(truck)
	_spawn_static_mesh_prop("car_small_jeep_common", "Car_Small_Jeep_Common", Vector3(4.8, 0.0, 4.8), -32.0)
	_spawn_static_mesh_prop("motel_billboard", "motel_billboard_rips", Vector3(-6.2, 0.0, 9.0), 18.0)
	_spawn_static_mesh_prop("Barrel_fuel", "Barrel_Explosive", Vector3(2.4, 0.0, 6.4), 15.0)
	_spawn_static_mesh_prop("Barrel_fuel", "Barrel_Rust", Vector3(3.3, 0.0, 6.8), 110.0)

	# Motel rooms crates (guaranteed grenade room + 2 side luggage boxes)
	for idx in range(3):
		var cpos: Array[Vector3] = [Vector3(0.0, 0.0, 2.2), Vector3(-5.8, 0.0, -0.8), Vector3(6.0, 0.0, -0.5)]
		var lc := LootContainer.new()
		lc.setup("motel_chest_%d" % idx, "Сейф мотеля (граната)" if idx == 0 else "Ящик мотеля", "crate", "motel_chest" if idx == 0 else "yellow_crate", -1, 1.0)
		lc.position = cpos[idx]
		add_child(lc)

	var z_specs := [
		["roaming_zombie", Vector3(-2.0, 0.0, 4.2)],
		["roaming_zombie", Vector3(2.8, 0.0, 3.6)],
		["fast_biter", Vector3(-4.5, 0.0, 0.4)],
		["fast_biter", Vector3(4.5, 0.0, 0.6)],
		["floater_bloater", Vector3(0.0, 0.0, -3.5)],
		["roaming_zombie", Vector3(6.8, 0.0, -3.0)],
	]
	for zi in range(z_specs.size()):
		var en := EnemyController.new()
		en.setup(str(z_specs[zi][0]), "motel_z_%d" % zi, -1, player, nav_grid, vfx, false)
		en.position = z_specs[zi][1] as Vector3
		add_child(en)
	for pt in [Vector3(-9.5, 0.0, 4.0), Vector3(9.5, 0.0, 4.5), Vector3(-8.5, 0.0, -5.0), Vector3(8.5, 0.0, -5.5)]:
		var hn := HarvestableNode.new()
		hn.setup("tree", vfx)
		hn.position = pt
		add_child(hn)
	for _i in range(6):
		var hn := HarvestableNode.new()
		hn.setup("tree" if rng.randf() < 0.6 else "rock", vfx)
		hn.position = Vector3(rng.randf_range(-17.0, 17.0), 0.0, rng.randf_range(-16.0, -7.0))
		add_child(hn)


func _build_gas_station(rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	# Roadside Gas Station: Mechanic Jane (Chopper upgrades/refuel!), fuel barrels & salvage chests!
	spawn_pos = Vector3(0.0, 0.0, 9.2)
	var van := RigBuilder.build_prefab("caravan_pickup", true)
	van.position = Vector3(-4.8, 0.0, 4.8)
	van.rotation_degrees.y = 35.0
	add_child(van)
	_spawn_static_mesh_prop("gas_station_billboard", "gas_station_billboard", Vector3(5.8, 0.0, 7.6), -20.0)
	for bpair in [[Vector3(1.6, 0.0, 4.8), "Barrel_Explosive"], [Vector3(2.8, 0.0, 4.2), "Barrel_Fire_Red"], [Vector3(2.4, 0.0, 5.6), "Barrel_Rust"]]:
		_spawn_static_mesh_prop("Barrel_fuel", str(bpair[1]), bpair[0] as Vector3, rng.randf() * 360.0)

	# Mechanic Jane NPC (opens Chopper assembly/refuel!)
	var npc := RigBuilder.build_rig("trader_npc", true)
	var mpos := Vector3(-2.4, 0.0, 6.8)
	if not npc.is_empty():
		var nr := npc["root"] as Node3D
		nr.position = mpos
		nr.rotation_degrees.y = 18.0
		add_child(nr)
	var mic := InteractableComp.new()
	mic.interact_id = "gas_mechanic_jane"
	mic.interact_kind = "npc"
	mic.display_name = "Механик Джейн (чоппер и топливо)"
	mic.radius = 2.6
	mic.ring_radius = 0.9
	mic.position = mpos
	mic.add_to_group("interactables")
	add_child(mic)
	mic.interacted.connect(func(_actor: Node3D) -> void: request_chopper.emit())

	for ci in range(3):
		var cpos: Array[Vector3] = [Vector3(4.5, 0.0, 1.5), Vector3(-5.5, 0.0, 0.5), Vector3(0.5, 0.0, -3.5)]
		var lc := LootContainer.new()
		lc.setup("gas_chest_%d" % ci, "Ящик механика (бензин/чоппер)", "crate", "gas_station_chest", -1, 1.0)
		lc.position = cpos[ci]
		add_child(lc)

	for zi in range(6):
		var en := EnemyController.new()
		en.setup("fast_biter" if zi % 2 == 0 else "roaming_zombie", "gas_z_%d" % zi, -1, player, nav_grid, vfx, false)
		en.position = Vector3(rng.randf_range(-8.0, 8.0), 0.0, rng.randf_range(-7.0, 2.0))
		add_child(en)


func _build_police_station(rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	# Blackport Police Department: Badge Exchange Terminal + 99-Wave Arena Terminal + PD Lockers!
	spawn_pos = Vector3(0.0, 0.0, 9.2)
	var truck := RigBuilder.build_prefab("pickup_truck", true)
	truck.position = Vector3(-5.8, 0.0, 6.2)
	truck.rotation_degrees.y = -24.0
	add_child(truck)
	_spawn_static_mesh_prop("car_small_jeep_common", "Car_Small_Jeep_Common", Vector3(6.0, 0.0, 6.4), 28.0)
	_spawn_static_mesh_prop("Barrel_fuel", "Barrel_Explosive", Vector3(-6.2, 0.0, 2.8), 10.0)
	_spawn_static_mesh_prop("Barrel_fuel", "Barrel_Explosive", Vector3(6.2, 0.0, 2.8), 95.0)

	# 1. Blackport PD Badge Distributor Terminal
	_spawn_static_mesh_prop("TerminalControl", "Bunker_Terminal", Vector3(-3.0, 0.0, 5.2), 0.0)
	var term_ic := InteractableComp.new()
	term_ic.interact_id = "pd_badge_terminal"
	term_ic.interact_kind = "terminal"
	term_ic.display_name = "Терминал Полицейского участка (обмен карт ПУ)"
	term_ic.radius = 2.6
	term_ic.ring_radius = 0.95
	term_ic.position = Vector3(-3.0, 0.0, 5.2)
	term_ic.add_to_group("interactables")
	add_child(term_ic)
	term_ic.interacted.connect(func(_actor: Node3D) -> void: request_police_terminal.emit())

	# 2. Authentic 99-Wave Police Station Arena Terminal (PoliceStationWavesTerminalController!)
	_spawn_static_mesh_prop("TerminalWithoutMonitors", "Terminal", Vector3(3.0, 0.0, 5.2), 0.0)
	var wave_ic := InteractableComp.new()
	wave_ic.interact_id = "pd_arena_terminal"
	wave_ic.interact_kind = "terminal"
	wave_ic.display_name = "Терминал Арены волн ПУ (запустить волну)"
	wave_ic.radius = 2.6
	wave_ic.ring_radius = 0.95
	wave_ic.position = Vector3(3.0, 0.0, 5.2)
	wave_ic.add_to_group("interactables")
	add_child(wave_ic)
	wave_ic.interacted.connect(func(_actor: Node3D) -> void: _start_next_police_wave())

	# Initial PD yard guards & lockers
	for ci in range(3):
		var cpos: Array[Vector3] = [Vector3(-4.2, 0.0, 1.8), Vector3(0.0, 0.0, 1.2), Vector3(4.2, 0.0, 1.8)]
		var lc := LootContainer.new()
		lc.setup("pd_locker_%d" % ci, "Полицейский шкафчик", "crate", "police_chest_brown", -1, 1.0)
		lc.position = cpos[ci]
		add_child(lc)
	for zi in range(5):
		var en := EnemyController.new()
		en.setup("fast_biter" if zi < 3 else "floater_bloater", "pd_yard_%d" % zi, -1, player, nav_grid, vfx, false)
		en.position = Vector3(-4.0 + float(zi) * 2.0, 0.0, -1.8 - float(zi % 2) * 2.2)
		add_child(en)


func _start_next_police_wave() -> void:
	if _arena_active:
		EventBus.toast_requested.emit("Сначала добейте текущую волну (%d)!" % _arena_wave)
		return
	if not is_instance_valid(_player):
		return
	_arena_wave += 1
	_arena_active = true
	_arena_enemies.clear()
	AudioHub.play_sfx("sounds_police_station_siren", -2.0)
	var count := mini(12, 3 + _arena_wave)
	var pool: Array[String] = ["fast_biter", "toxic_spitter", "floater_bloater", "toxic_abomination"]
	for i in range(count):
		var ang := float(i) * TAU / float(count)
		var etype := pool[(i + _arena_wave) % pool.size()]
		var en := EnemyController.new()
		en.setup(etype, "pd_w%d_%d" % [_arena_wave, i], -1, _player, nav_grid, _vfx, _arena_wave >= 5)
		en.position = Vector3(cos(ang) * 9.5, 0.0, -4.0 + sin(ang) * 7.5)
		add_child(en)
		en.alert_from_noise(_player.global_position)
		_arena_enemies.append(en)
	EventBus.toast_requested.emit("Арена ПУ: Волна %d началась! Врагов: %d" % [_arena_wave, count])


func _build_floppy_forest(rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	# Secret Floppy Disk Coordinates Stash (high-tier infected/military crate!)
	spawn_pos = Vector3(0.0, 0.0, 8.8)
	var drop := LootContainer.new()
	drop.setup("floppy_main_chest", "Схрон по дискете (элитный лут)", "airdrop_crate", "floppy_chest", -1, 1.6)
	drop.position = Vector3(0.0, 0.0, -2.0)
	add_child(drop)
	# Carryable Infected Box (DragBoxEffect -> load onto Chopper rear rack -> Acid Bath at Home Base!)
	DragBoxCarrier.spawn_world_pickup("infected_box", self, Vector3(2.2, 0.0, -1.6))
	for zi in range(7):
		var ang := float(zi) * TAU / 7.0
		var en := EnemyController.new()
		en.setup("toxic_abomination" if zi < 3 else ("toxic_spitter" if zi < 5 else "fast_biter"), "floppy_z_%d" % zi, -1, player, nav_grid, vfx, false)
		en.position = Vector3(cos(ang) * 8.5, 0.0, -2.0 + sin(ang) * 8.5)
		add_child(en)
	for _i in range(14):
		var hn := HarvestableNode.new()
		hn.setup("tree" if rng.randf() < 0.7 else "iron", vfx)
		hn.position = Vector3(rng.randf_range(-19.0, 19.0), 0.0, rng.randf_range(-19.0, 12.0))
		if hn.position.length() < 6.5:
			hn.position.x += 9.0
		add_child(hn)
