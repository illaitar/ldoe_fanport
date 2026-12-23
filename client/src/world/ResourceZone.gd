class_name ResourceZone
extends Node3D
## Procedural LDOE outdoor zone: Pine Grove/Forest/Wood, Limestone Ridge/Cliffs, Airdrop & Trader.

signal request_exit_to_map()
signal request_trader_dialog()

var location_id: String = "pine_grove"
var nav_grid: NavGrid = null
var spawn_pos: Vector3 = Vector3(0.0, 0.0, 17.5)


func build(loc_id: String, player: PlayerController, vfx: VfxPool, p_nav: NavGrid) -> Vector3:
	location_id = loc_id
	nav_grid = p_nav
	name = "Zone_" + loc_id
	nav_grid.setup(Vector2(-28.0, -28.0), Vector2(28.0, 28.0), 0.5)

	add_child(BunkerZone._make_wasteland_ground(60.0))

	var loc_def := ConfigDB.get_location(loc_id)
	var danger := int(loc_def.get("danger", 1))
	var biome := str(loc_def.get("biome", "pine"))
	var kind := str(loc_def.get("kind", "resource"))

	var rng := RandomNumberGenerator.new()
	rng.seed = loc_id.hash() + 1337

	# Grass tufts for rich outdoor detail
	for _g in range(48):
		var tuft := RigBuilder.build_prefab("grass_tuft", false)
		tuft.position = Vector3(rng.randf_range(-21.0, 21.0), 0.0, rng.randf_range(-21.0, 21.0))
		tuft.rotation.y = rng.randf() * TAU
		add_child(tuft)

	if kind == "trader":
		_build_trader(rng)
	elif kind == "event":
		_build_airdrop(rng, player, vfx)
	else:
		_build_resource_biome(biome, danger, rng, player, vfx)

	# Perimeter border visual + exit to Global Map
	_build_green_border()
	return spawn_pos


func _build_resource_biome(biome: String, danger: int, rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
	# Scatter harvestables
	var tree_cnt := 22 if biome == "pine" else 8
	var rock_cnt := 8 if biome == "pine" else 20
	var iron_cnt := 4 + danger * 3
	var berry_cnt := 7
	var fiber_cnt := 8
	var wood_cnt := 6

	var used: Array[Vector2] = [Vector2(spawn_pos.x, spawn_pos.z)]
	var pick_spot := func(min_sep: float) -> Vector3:
		for _t in range(25):
			var p := Vector2(rng.randf_range(-19.5, 19.5), rng.randf_range(-19.5, 15.0))
			var ok := true
			for u in used:
				if u.distance_to(p) < min_sep:
					ok = false
					break
			if ok:
				used.append(p)
				return Vector3(p.x, 0.0, p.y)
		return Vector3(rng.randf_range(-18.0, 18.0), 0.0, rng.randf_range(-18.0, 12.0))

	for pair in [
		["tree", tree_cnt, 2.6],
		["rock", rock_cnt, 2.4],
		["iron", iron_cnt, 2.4],
		["berry", berry_cnt, 2.0],
		["fiber", fiber_cnt, 1.8],
		["wood", wood_cnt, 1.8],
	]:
		for _i in range(int(pair[1])):
			var hn := HarvestableNode.new()
			hn.setup(str(pair[0]), vfx)
			hn.position = pick_spot.call(float(pair[2]))
			hn.rotation.y = rng.randf() * TAU
			add_child(hn)

	# Crates (2-4 per zone)
	var crate_table := "pine_crate" if danger == 1 else ("yellow_crate" if danger == 2 else "red_crate")
	for ci in range(2 + danger):
		var lc := LootContainer.new()
		lc.setup("%s_crate_%d" % [location_id, ci], "Ящик с припасами", "crate", crate_table, -1, 1.2)
		lc.position = pick_spot.call(3.2)
		lc.rotation.y = rng.randf() * TAU
		add_child(lc)

	# Enemies scaled by danger tier (1=green, 2=yellow, 3=red)
	var pool: Array[String] = ["roaming_zombie", "fast_biter"]
	if danger == 2:
		pool = ["roaming_zombie", "fast_biter", "floater_bloater", "toxic_spitter"]
	elif danger >= 3:
		pool = ["fast_biter", "toxic_spitter", "floater_bloater", "toxic_abomination"]
	var z_cnt := 4 + danger * 3
	for zi in range(z_cnt):
		var en := EnemyController.new()
		en.setup(pool[zi % pool.size()], "%s_z_%d" % [location_id, zi], -1, player, nav_grid, vfx, false)
		en.position = pick_spot.call(3.5)
		en.rotation.y = rng.randf() * TAU
		add_child(en)


func _build_airdrop(rng: RandomNumberGenerator, player: PlayerController, vfx: VfxPool) -> void:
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


func _build_trader(rng: RandomNumberGenerator) -> void:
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


func _build_green_border() -> void:
	# Authentic LDOE green exit strip along southern border
	var exit_ic := InteractableComp.new()
	exit_ic.interact_id = "zone_exit_map"
	exit_ic.interact_kind = "door"
	exit_ic.display_name = "Выйти на глобальную карту"
	exit_ic.radius = 3.5
	exit_ic.ring_radius = 1.5
	exit_ic.position = Vector3(0.0, 0.0, 21.0)
	exit_ic.add_to_group("interactables")
	add_child(exit_ic)
	exit_ic.interacted.connect(func(_actor: Node3D) -> void: request_exit_to_map.emit())
