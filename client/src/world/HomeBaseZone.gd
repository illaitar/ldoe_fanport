class_name HomeBaseZone
extends Node3D
## Player's Home Base: buildable 2m grid cabin, Pickup Truck storage, Radio (daily Bunker code),
## Campfire/Workbenches, perimeter resources, and green edge exit to Global Map.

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

const EXIT_BORDER_M: float = 24.2

var build_sys: BaseBuildSystem = null
var furniture_sys: BaseFurnitureSystem = null
var chopper: ChopperController = null
var nav_grid: NavGrid = null
var spawn_pos: Vector3 = Vector3(0.0, 0.0, 6.2)
var _player: PlayerController = null
var _exiting_to_map: bool = false


func build(player: PlayerController, vfx: VfxPool, p_nav: NavGrid) -> Vector3:
	name = "HomeBaseZone"
	_player = player
	_exiting_to_map = false
	nav_grid = p_nav
	nav_grid.setup(Vector2(-30.0, -30.0), Vector2(30.0, 30.0), 0.5)

	add_child(BunkerZone._make_wasteland_ground(64.0))

	# Mount compiled Location_Home_2022 approach road & perimeter trees/bushes!
	if not AssetRegistry.get_scene_spec("home_ruins").is_empty():
		var ruins_root := Node3D.new()
		ruins_root.name = "HomeRuinsEnv"
		add_child(ruins_root)
		SceneAssembler.assemble_scene("home_ruins", ruins_root, true)

	build_sys = BaseBuildSystem.new()
	add_child(build_sys)

	# Authentic APK broken Pickup Truck starter storage right beside cabin entrance (1-to-1 with 05_home_base.png!)
	var truck := LootContainer.new()
	truck.setup("home_pickup_truck", AssetRegistry.tr_i2("lootbox_old_pickup", "Старый пикап"), "pickup_truck", "pine_crate", 99, 0.45)
	if not WorldState.bunker_container_states.has("99:home_pickup_truck"):
		var starter_loot: Array[Dictionary] = [
			{"item_id": "baseball_bat", "count": 1, "durability": 60},
			{"item_id": "bandage", "count": 5, "durability": 0},
			{"item_id": "water_bottle", "count": 2, "durability": 0},
			{"item_id": "berries", "count": 5, "durability": 0},
			{"item_id": "basic_backpack", "count": 1, "durability": 0},
			{"item_id": "hatchet", "count": 1, "durability": 50},
			{"item_id": "pickaxe", "count": 1, "durability": 50},
		]
		truck.set_loot_items(starter_loot)
	truck.position = Vector3(-3.3, 0.0, 5.4)
	truck.rotation_degrees.y = 32.0
	var tsb := StaticBody3D.new()
	tsb.collision_layer = 1
	tsb.collision_mask = 0
	var tcs := CollisionShape3D.new()
	var tbs := BoxShape3D.new()
	tbs.size = Vector3(2.1, 1.8, 4.4)
	tcs.shape = tbs
	tcs.position = Vector3(0.0, 0.9, 0.0)
	tsb.add_child(tcs)
	truck.add_child(tsb)
	add_child(truck)

	# Free-placement BaseFurnitureSystem (Chests Tier 1-4, Workbenches, Radio, Shower, Recycler, Acid Bath, Gunsmith Bench, Spike Traps!)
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

	# Real drivable 3D ChopperController right outside Home Base cabin (Khaki mesh + physics + trunk + rear cargo rack!)
	chopper = ChopperController.new()
	add_child(chopper)
	chopper.global_position = Vector3(-1.4, 0.0, 8.2)
	chopper.rotation_degrees.y = 48.0
	chopper.setup(vfx, WorldState.chopper_trunk, int(WorldState.chopper_trunk.get("capacity", 4)))
	chopper.assembly_requested.connect(func(_c: ChopperController) -> void: request_chopper.emit())
	chopper.request_exit_to_map_mounted.connect(func() -> void:
		if not _exiting_to_map:
			_exiting_to_map = true
			WorldState.arrived_by_chopper = true
			request_exit_to_map.emit()
	)

	# Endgame Home Base Stations (real APK meshes: Dog Enclosure, ATV assembly pad, Motorboat pier/hull!)
	DogKennelSystem.spawn_home_kennel_prop(self, Vector3(7.4, 0.0, 7.6), -20.0, func() -> void: request_dog_kennel.emit())
	EndgameVehiclesSystem.spawn_atv_prop(self, Vector3(-7.6, 0.0, 9.2), 25.0, func() -> void: request_atv.emit())
	EndgameVehiclesSystem.spawn_boat_prop(self, Vector3(8.8, 0.0, 14.5), -15.0, func() -> void: request_boat.emit())

	# Authentic Lv.1 starter roaming zombie beside the broken Pickup Truck (matching 05_home_base.png / 18_apk_combat.png)
	if not WorldState.home_starter_zombie_killed and is_instance_valid(_player):
		var sz := EnemyController.new()
		sz.setup("roaming_zombie", "home_starter_zombie", -1, _player, nav_grid, vfx, false)
		sz.position = Vector3(-4.6, 0.0, 7.6)
		sz.rotation_degrees.y = 145.0
		if sz.health != null:
			sz.health.died.connect(func(_k: Node) -> void:
				WorldState.home_starter_zombie_killed = true
			)
		add_child(sz)

	if not WorldState.home_intro_shown:
		WorldState.home_intro_shown = true
		var intro_txt := AssetRegistry.tr_i2("tutor_first_phrase", "А-а, как же болит голова... Где я? Что происходит?")
		EventBus.speech_bubble_requested.emit(intro_txt, 6.0)

	# Perimeter trees, rocks, berry bushes, mushrooms & grass tufts
	var rng := RandomNumberGenerator.new()
	rng.seed = 202612
	for _i in range(21):
		var ang := rng.randf() * TAU
		var rad := rng.randf_range(12.5, 22.0)
		var pt := Vector3(cos(ang) * rad, 0.0, sin(ang) * rad)
		var rv := rng.randf()
		var kind := "tree" if rv < 0.48 else ("rock" if rv < 0.68 else ("berry" if rv < 0.84 else "mushroom"))
		var hn := HarvestableNode.new()
		hn.setup(kind, vfx)
		hn.position = pt
		hn.rotation.y = rng.randf() * TAU
		add_child(hn)

	for _g in range(36):
		var pt := Vector3(rng.randf_range(-20.0, 20.0), 0.0, rng.randf_range(-20.0, 20.0))
		if pt.length() < 5.5:
			continue
		var tuft := RigBuilder.build_prefab("grass_tuft", false)
		tuft.position = pt
		tuft.rotation.y = rng.randf() * TAU
		add_child(tuft)

	return spawn_pos


func _physics_process(_delta: float) -> void:
	if _exiting_to_map or not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD:
		return
	var p := _player.global_position
	if absf(p.x) >= EXIT_BORDER_M or absf(p.z) >= EXIT_BORDER_M:
		_exiting_to_map = true
		request_exit_to_map.emit()
