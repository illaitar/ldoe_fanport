class_name HomeBaseZone
extends Node3D
## Authentic 1-to-1 Player Home Base reproduced from LDoE APK 1.55.2:
## - SW Corner: Old rusted wheel-less Pickup Truck (Pickup_Car.prefab, Bat + 3 Bandages) + Lv.1 spawn + Starter Roaming Zombie
## - Center-North (~14m NE of Pickup): Ruined Lv.2 Wooden House (Sofa, Dining Table, Small Box, Campfire, back room, indoor Zombie)
##   attached via Lv.2 Doorway to Ruined Lv.3 Concrete Garage with unbuilt Chopper Workbench (or drivable Chopper when assembled)
## - Yard harvestables placed cleanly via APK LocationSpacePartition (Quadtree) + prefab_meta collider bounds + LocationGrounding
## - Green edge exit border at +/-24.2m to 3D Global Map.

signal request_exit_to_map()
signal request_workbench(bench_kind: String)
signal request_chopper()
signal request_radio()
signal request_shower()
signal request_recycler(fid: String)
signal request_acid_bath(fid: String)
signal request_gunsmith(fid: String)
signal request_furniture_ui(fid: String)
signal request_dog_kennel()
signal request_atv()
signal request_boat()
signal request_raiders()

const EXIT_BORDER_M: float = 24.8

var build_sys: BaseBuildSystem = null
var furniture_sys: BaseFurnitureSystem = null
var chopper: ChopperController = null
var bike_workbench: Node3D = null
var nav_grid: NavGrid = null
var space_partition: LocationSpacePartition = null
var spawn_pos: Vector3 = Vector3(1.8, 0.0, 12.5)
var _player: PlayerController = null
var _exiting_to_map: bool = false


func build(player: PlayerController, vfx: VfxPool, p_nav: NavGrid) -> Vector3:
	name = "HomeBaseZone"
	_player = player
	_exiting_to_map = false
	nav_grid = p_nav
	nav_grid.setup(Vector2(-30.0, -30.0), Vector2(30.0, 30.0), 0.5)

	add_child(BunkerZone._make_wasteland_ground(64.0))
	RenderingServer.global_shader_parameter_set("ldoe_border_offset", Vector2(EXIT_BORDER_M, EXIT_BORDER_M))
	RenderingServer.global_shader_parameter_set("ldoe_chunk_size", 3.8)

	# Real APK Quadtree Space Partition over playable yard [-22..+22]m
	space_partition = LocationSpacePartition.new()
	space_partition.setup(Vector2(-22.0, -22.0), Vector2(44.0, 44.0), 6)

	# 1. Ruined Lv.2 Wooden House + Ruined Lv.3 Concrete Garage (x in -4..+6, z in -8..0)
	build_sys = BaseBuildSystem.new()
	add_child(build_sys)
	# Reserve Ruined House + Concrete Garage + front apron + Campfire in SpacePartition
	space_partition.occupy_rect(Rect2(Vector2(-7.5, -10.5), Vector2(17.0, 15.5)))

	# 2. Free-placement BaseFurnitureSystem (Campfire NW outside house, Small Box, Wood Bench & Radio inside back room)
	furniture_sys = BaseFurnitureSystem.new()
	add_child(furniture_sys)
	if WorldState.home_furniture_data.is_empty():
		furniture_sys.migrate_starter_home_base(WorldState.home_tiles)
		WorldState.home_furniture_data = furniture_sys.to_save_dict()
	else:
		furniture_sys.from_save_dict(WorldState.home_furniture_data, true)
	furniture_sys.furniture_changed.connect(func() -> void:
		WorldState.home_furniture_data = furniture_sys.to_save_dict()
	)
	furniture_sys.workbench_requested.connect(func(bk: String, _fid: String) -> void: request_workbench.emit(bk))
	furniture_sys.recycler_requested.connect(func(fid: String) -> void: request_recycler.emit(fid))
	furniture_sys.acid_bath_requested.connect(func(fid: String) -> void:
		if is_instance_valid(_player):
			var db := DragBoxCarrier.get_or_attach(_player)
			if db != null and db.get_carried_cargo() == "infected_box":
				if furniture_sys.acid_bath_insert_drag_box(fid, "infected_box"):
					db.consume_carried_cargo()
		request_acid_bath.emit(fid)
	)
	furniture_sys.gunsmith_requested.connect(func(fid: String) -> void: request_gunsmith.emit(fid))
	furniture_sys.radio_requested.connect(func(_fid: String) -> void:
		WorldState.bunker_code_known = true
		WorldState.notify_progression_event("radio_read_code", "bunker_alfa", 1)
		request_radio.emit()
	)
	furniture_sys.shower_requested.connect(func(_fid: String, _actor: Node3D) -> void:
		request_shower.emit()
	)

	# 3. Authentic APK ruined house decor props using compiled APK Obstacle colliders
	_spawn_static_decor("HomeSofa", "home_sofa", Vector3(-3.0, 0.16, -1.0), -90.0)
	_spawn_static_decor("HomeDiningTable", "home_dining_table", Vector3(0.55, 0.16, -3.0), 90.0)

	# 4. Concrete Garage: unbuilt Chopper Workbench (Builder_Collection_Bike Workbench) at Lv.1,
	#    or real drivable ChopperController outside garage once assembled!
	if WorldState.chopper_built:
		chopper = ChopperController.new()
		add_child(chopper)
		chopper.global_position = Vector3(6.6, 0.0, 3.2)
		chopper.rotation_degrees.y = 145.0
		chopper.setup(vfx, WorldState.chopper_trunk, int(WorldState.chopper_trunk.get("capacity", 4)))
		chopper.assembly_requested.connect(func(_c: ChopperController) -> void: request_chopper.emit())
		chopper.request_exit_to_map_mounted.connect(func() -> void:
			if not _exiting_to_map:
				_exiting_to_map = true
				WorldState.arrived_by_chopper = true
				request_exit_to_map.emit()
		)
	else:
		_spawn_bike_workbench(Vector3(3.6, 0.16, -3.7), -90.0)

	# 5. Authentic SW Corner Old Pickup Truck (Pickup_Car.prefab — exact APK Obstacle + ResourceChecker clearance!)
	var truck_pos := Vector3(-1.5, 0.0, 11.5)
	var truck := LootContainer.new()
	truck.setup("home_pickup_truck", AssetRegistry.tr_i2("lootbox_old_pickup", "Старый пикап"), "old_pickup_car", "pine_crate", -1, 0.45)
	truck.custom_save_cb = func(new_items: Array[Dictionary]) -> void:
		WorldState.home_pickup_initialized = true
		WorldState.home_pickup_loot = new_items.duplicate(true)
	if WorldState.home_pickup_initialized:
		truck.searched = true
		truck.items = WorldState.home_pickup_loot.duplicate(true)
	else:
		var starter_loot: Array[Dictionary] = [
			{"item_id": "baseball_bat", "count": 1, "durability": 60},
			{"item_id": "bandage", "count": 3, "durability": 0},
		]
		truck.set_loot_items(starter_loot)
	truck.position = truck_pos
	truck.rotation_degrees.y = 0.0
	var tsb := StaticBody3D.new()
	tsb.collision_layer = 1
	tsb.collision_mask = 0
	var tcs := RigBuilder.build_prefab_obstacle("old_pickup_car")
	if tcs == null:
		tcs = CollisionShape3D.new()
		var tbs := BoxShape3D.new()
		tbs.size = Vector3(1.8, 3.0, 5.0)
		tcs.shape = tbs
		tcs.position = Vector3(-0.1, 1.0, 0.0)
	tsb.add_child(tcs)
	truck.add_child(tsb)
	add_child(truck)
	ProceduralLocationGenerator.reserve_prefab_footprint(space_partition, nav_grid, "old_pickup_car", truck_pos, 0.0, true)
	# Reserve player spawn & starter zombie clear area around Pickup Truck
	space_partition.occupy_rect(Rect2(Vector2(-6.5, 7.0), Vector2(12.0, 11.0)))

	# 6. Endgame stations ONLY when unlocked/progressed (never cluttering Lv.1 Home Base!)
	if _has_dog_kennel_unlocked():
		var kp := Vector3(14.5, 0.0, 10.0)
		DogKennelSystem.spawn_home_kennel_prop(self, kp, -25.0, func() -> void: request_dog_kennel.emit())
		ProceduralLocationGenerator.reserve_prefab_footprint(space_partition, nav_grid, "dog_enclosure", kp, -25.0, true)
	if _has_vehicle_unlocked("atv", 20):
		var ap := Vector3(-14.5, 0.0, -4.0)
		EndgameVehiclesSystem.spawn_atv_prop(self, ap, 25.0, func() -> void: request_atv.emit())
		ProceduralLocationGenerator.reserve_prefab_footprint(space_partition, nav_grid, "atv_full", ap, 25.0, true)
	if _has_vehicle_unlocked("boat", 25):
		var bp := Vector3(15.0, 0.0, 16.0)
		EndgameVehiclesSystem.spawn_boat_prop(self, bp, -15.0, func() -> void: request_boat.emit())
		ProceduralLocationGenerator.reserve_prefab_footprint(space_partition, nav_grid, "boat_full", bp, -15.0, true)

	# 7. Authentic Lv.1 starter zombies:
	#    (a) Roaming Zombie cleanly outside front bumper of Old Pickup Truck (05_home_base.png)
	if not WorldState.home_starter_zombie_killed and is_instance_valid(_player):
		var sz := EnemyController.new()
		sz.setup("roaming_zombie", "home_starter_zombie", -1, _player, nav_grid, vfx, false)
		sz.position = Vector3(-2.4, 0.0, 15.2)
		sz.rotation_degrees.y = 45.0
		if sz.health != null:
			sz.health.died.connect(func(_k: Node) -> void:
				WorldState.home_starter_zombie_killed = true
			)
		add_child(sz)

	#    (b) Ruined House Roaming Zombie inside the wooden house (41_inspect_house.png)
	if not WorldState.home_house_zombie_killed and is_instance_valid(_player):
		var hz := EnemyController.new()
		hz.setup("roaming_zombie", "home_house_zombie", -1, _player, nav_grid, vfx, false)
		hz.position = Vector3(-1.2, 0.16, -4.6)
		hz.rotation_degrees.y = 160.0
		if hz.health != null:
			hz.health.died.connect(func(_k: Node) -> void:
				WorldState.home_house_zombie_killed = true
			)
		add_child(hz)

	if not WorldState.home_intro_shown:
		WorldState.home_intro_shown = true
		if is_instance_valid(_player):
			_player.rotation_degrees.y = -75.0
		var intro_txt := AssetRegistry.tr_i2("tutor_first_phrase", "А-а, как же болит голова... Где я? Что происходит?")
		EventBus.speech_bubble_requested.emit(intro_txt, 6.0)

	# 8. Authentic APK yard harvestables near house/garage (25_after_berries.png, 33_back_home.png, 41_inspect_house.png)
	_spawn_harvestable("berry", Vector3(5.2, 0.0, 1.1), 0.4, vfx)
	_spawn_harvestable("wood", Vector3(-2.6, 0.0, 2.6), 0.7, vfx)
	_spawn_harvestable("wood", Vector3(-1.2, 0.0, 1.8), 2.1, vfx)
	_spawn_harvestable("stone", Vector3(2.4, 0.0, 2.2), 1.3, vfx)
	_spawn_harvestable("fiber", Vector3(-6.2, 0.0, 2.2), 0.2, vfx)

	# 9. Outer perimeter harvestables strictly placed by APK LocationSpacePartition (zero overlaps, zero floating!)
	var rng := RandomNumberGenerator.new()
	rng.seed = 202612
	var pine_variants: Array[String] = ["pine_tree"]
	ProceduralLocationGenerator.spawn_resource_batch(self, space_partition, nav_grid, "tree", 12, rng, vfx, 0, pine_variants, 1.2)
	ProceduralLocationGenerator.spawn_resource_batch(self, space_partition, nav_grid, "rock", 4, rng, vfx, 0, [], 1.0)
	ProceduralLocationGenerator.spawn_resource_batch(self, space_partition, nav_grid, "berry", 3, rng, vfx, 0, [], 0.8)
	ProceduralLocationGenerator.spawn_resource_batch(self, space_partition, nav_grid, "fiber", 3, rng, vfx, 0, [], 0.8)
	ProceduralLocationGenerator.spawn_resource_batch(self, space_partition, nav_grid, "wood", 2, rng, vfx, 0, [], 0.8)
	ProceduralLocationGenerator.spawn_resource_batch(self, space_partition, nav_grid, "stone", 2, rng, vfx, 0, [], 0.8)

	for _g in range(42):
		var pt := Vector3(rng.randf_range(-21.0, 21.0), 0.0, rng.randf_range(-21.0, 21.0))
		if _is_inside_structures(pt):
			continue
		var tuft := RigBuilder.build_prefab("grass_tuft", false)
		tuft.position = pt
		tuft.rotation.y = rng.randf() * TAU
		add_child(tuft)

	return spawn_pos


func _spawn_harvestable(kind: String, pos: Vector3, yaw_rad: float, vfx: VfxPool, pref_override: String = "") -> void:
	var hn := HarvestableNode.new()
	hn.setup(kind, vfx, pref_override)
	hn.position = pos
	hn.rotation.y = yaw_rad
	LocationGrounding.ground_prefab_node(hn, hn.prefab_id, pos.y)
	add_child(hn)
	ProceduralLocationGenerator.reserve_prefab_footprint(space_partition, nav_grid, hn.prefab_id, pos, rad_to_deg(yaw_rad), false)


func _spawn_static_decor(node_name: String, prefab_id: String, pos: Vector3, rot_y_deg: float) -> void:
	var root := Node3D.new()
	root.name = node_name
	root.position = pos
	root.rotation_degrees.y = rot_y_deg
	var vis := RigBuilder.build_prefab(prefab_id, true)
	root.add_child(vis)
	var sb := StaticBody3D.new()
	sb.collision_layer = 1
	sb.collision_mask = 0
	var cs := RigBuilder.build_prefab_obstacle(prefab_id)
	if cs != null:
		sb.add_child(cs)
	root.add_child(sb)
	add_child(root)


func _spawn_bike_workbench(pos: Vector3, rot_y_deg: float) -> void:
	bike_workbench = Node3D.new()
	bike_workbench.name = "HomeBikeWorkbench"
	bike_workbench.position = pos
	bike_workbench.rotation_degrees.y = rot_y_deg
	var vis := RigBuilder.build_prefab("home_bike_workbench", true)
	bike_workbench.add_child(vis)

	var sb := StaticBody3D.new()
	sb.collision_layer = 1
	sb.collision_mask = 0
	var cs := RigBuilder.build_prefab_obstacle("home_bike_workbench")
	if cs == null:
		cs = CollisionShape3D.new()
		var bs := BoxShape3D.new()
		bs.size = Vector3(2.0, 3.0, 2.0)
		cs.shape = bs
		cs.position = Vector3(0.0, 1.0, 0.0)
	sb.add_child(cs)
	bike_workbench.add_child(sb)

	var ic := InteractableComp.new()
	ic.interact_id = "home_bike_workbench"
	ic.interact_kind = "chopper"
	ic.display_name = AssetRegistry.tr_i2("builder_collection_bike_name", "Чоппер (сборка)")
	ic.radius = 2.8
	ic.ring_radius = 1.4
	ic.add_to_group("interactables")
	ic.interacted.connect(func(_actor: Node3D) -> void: request_chopper.emit())
	bike_workbench.add_child(ic)
	add_child(bike_workbench)


func _is_inside_structures(pt: Vector3) -> bool:
	# House + Concrete Garage footprint (x: -4.8..6.8, z: -8.8..0.8) + Pickup Truck (x: -3.8..0.8, z: 8.3..14.7)
	if pt.x >= -4.8 and pt.x <= 6.8 and pt.z >= -8.8 and pt.z <= 0.8:
		return true
	if pt.x >= -3.8 and pt.x <= 0.8 and pt.z >= 8.3 and pt.z <= 14.7:
		return true
	return false


func _has_dog_kennel_unlocked() -> bool:
	if WorldState.player_level >= 15:
		return true
	return WorldState.dog_kennel != null and not WorldState.dog_kennel.dogs.is_empty()


func _has_vehicle_unlocked(veh_key: String, min_lvl: int) -> bool:
	if WorldState.player_level >= min_lvl:
		return true
	if WorldState.endgame_vehicles == null:
		return false
	if veh_key == "atv":
		if WorldState.endgame_vehicles.atv_built:
			return true
		for v in WorldState.endgame_vehicles.atv_parts.values():
			if int(v) > 0:
				return true
	elif veh_key == "boat":
		if WorldState.endgame_vehicles.boat_built:
			return true
		for v in WorldState.endgame_vehicles.boat_parts.values():
			if int(v) > 0:
				return true
	return false


func _physics_process(_delta: float) -> void:
	if _exiting_to_map or not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD:
		return
	var p := _player.global_position
	if absf(p.x) >= EXIT_BORDER_M or absf(p.z) >= EXIT_BORDER_M:
		_exiting_to_map = true
		request_exit_to_map.emit()
