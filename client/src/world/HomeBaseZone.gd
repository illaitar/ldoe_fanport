class_name HomeBaseZone
extends Node3D
## Player's Home Base: buildable 2m grid cabin, Pickup Truck storage, Radio (daily Bunker code),
## Campfire/Workbenches, perimeter resources, and green edge exit to Global Map.

signal request_exit_to_map()
signal request_workbench(bench_kind: String)
signal request_chopper()

const EXIT_BORDER_M: float = 24.2

var build_sys: BaseBuildSystem = null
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

	build_sys = BaseBuildSystem.new()
	add_child(build_sys)

	# Authentic APK broken Pickup Truck starter storage right beside cabin entrance (1-to-1 with live APK!)
	var truck := LootContainer.new()
	truck.setup("home_pickup_truck", AssetRegistry.tr_i2("lootbox_old_pickup", "Старый пикап"), "pickup_truck", "pine_crate", -1, 0.45)
	truck.position = Vector3(-3.3, 0.0, 5.4)
	truck.rotation_degrees.y = 32.0
	add_child(truck)

	# Radio Station -> reveals daily Bunker Alfa code
	var radio := RigBuilder.build_prefab("radio_station", true)
	radio.position = Vector3(-1.4, 0.08, -1.2)
	add_child(radio)
	var radio_ic := InteractableComp.new()
	radio_ic.interact_id = "home_radio"
	radio_ic.interact_kind = "radio"
	radio_ic.display_name = "CB-Радио (код бункера)"
	radio_ic.radius = 2.2
	radio_ic.position = Vector3(-1.4, 0.0, -1.2)
	radio_ic.add_to_group("interactables")
	add_child(radio_ic)
	radio_ic.interacted.connect(func(_actor: Node3D) -> void:
		WorldState.bunker_code_known = true
		EventBus.toast_requested.emit("Радиопередача: Код бункера «Альфа» сегодня — %s" % WorldState.bunker_code)
	)

	# Workbenches around base
	for bcfg in [
		{"id": "campfire",       "name": "Костёр",          "pos": Vector3(6.2, 0.0, 4.2)},
		{"id": "wood_workbench", "name": "Столярный станок","pos": Vector3(6.8, 0.0, -1.5)},
		{"id": "smeltery",       "name": "Плавильня",       "pos": Vector3(6.8, 0.0, -4.8)},
		{"id": "sewing_table",   "name": "Швейный стол",    "pos": Vector3(-5.8, 0.0, -2.5)},
		{"id": "rain_catcher",   "name": "Водосборник",     "pos": Vector3(-6.2, 0.0, 1.8)},
		{"id": "garden_bed",     "name": "Грядка",          "pos": Vector3(2.8, 0.0, 7.6)},
	]:
		var pref := RigBuilder.build_prefab(str(bcfg["id"]), true)
		pref.position = bcfg["pos"] as Vector3
		add_child(pref)
		var bic := InteractableComp.new()
		bic.interact_id = "bench_" + str(bcfg["id"])
		bic.interact_kind = "workbench"
		bic.display_name = str(bcfg["name"])
		bic.radius = 2.2
		bic.position = bcfg["pos"] as Vector3
		bic.add_to_group("interactables")
		add_child(bic)
		var bid := str(bcfg["id"])
		bic.interacted.connect(func(_actor: Node3D) -> void: request_workbench.emit(bid))

	# Starter home chest inside cabin
	var home_chest := LootContainer.new()
	home_chest.setup("home_chest_0", "Сундук базы", "crate", "yellow_crate", -1, 0.4)
	home_chest.position = Vector3(1.5, 0.08, -1.5)
	add_child(home_chest)

	# Authentic Chopper Motorcycle right outside Home Base cabin (real APK Chopper mesh Khaki + khaki texture!)
	var bike_pos := Vector3(-1.4, 0.0, 8.2)
	var bike_mesh := AssetRegistry.get_mesh("Khaki")
	if bike_mesh == null:
		bike_mesh = AssetRegistry.get_mesh("Army")
	if bike_mesh != null:
		var bmi := MeshInstance3D.new()
		bmi.name = "ChopperVisual"
		bmi.mesh = bike_mesh
		bmi.position = bike_pos
		bmi.rotation_degrees.y = 48.0
		var bmat := MaterialFactory.make_prop_material("khaki")
		for si in range(bike_mesh.get_surface_count()):
			bmi.set_surface_override_material(si, bmat)
		add_child(bmi)
	var bike_ic := InteractableComp.new()
	bike_ic.interact_id = "home_chopper"
	bike_ic.interact_kind = "workbench"
	bike_ic.display_name = "Чоппер (сборка / заправка)"
	bike_ic.radius = 2.5
	bike_ic.ring_radius = 1.05
	bike_ic.position = bike_pos
	bike_ic.add_to_group("interactables")
	add_child(bike_ic)
	bike_ic.interacted.connect(func(_actor: Node3D) -> void: request_chopper.emit())

	# Authentic Home Base Outdoor Shower (CleanlinessStructureController: uses 2 water_bottles -> 2 empty_bottles!)
	var shower_pos := Vector3(-5.8, 0.0, 5.2)
	var shower_pref := RigBuilder.build_prefab("rain_catcher", true)
	shower_pref.position = shower_pos
	add_child(shower_pref)
	var sh_ic := InteractableComp.new()
	sh_ic.interact_id = "home_shower"
	sh_ic.interact_kind = "workbench"
	sh_ic.display_name = "Душ базы (2 бутылки воды — смыть запах)"
	sh_ic.radius = 2.4
	sh_ic.ring_radius = 0.9
	sh_ic.position = shower_pos
	sh_ic.add_to_group("interactables")
	add_child(sh_ic)
	sh_ic.interacted.connect(func(actor: Node3D) -> void:
		if actor is PlayerController:
			var pc := actor as PlayerController
			if pc.inventory.count_item("water_bottle") < 2:
				EventBus.toast_requested.emit("Для домашнего душа нужно 2 бутылки воды!")
				return
			pc.inventory.remove_item("water_bottle", 2)
			pc.inventory.add_item("empty_bottle", 2)
			if pc.status != null:
				pc.status.wash_clean()
			AudioHub.play_sfx("sounds_other_water", -4.0)
			EventBus.toast_requested.emit("Вы помылись (-2 воды, +2 пустых бутылки). Запах смыт!")
	)

	# Perimeter trees, rocks, berry bushes & grass tufts
	var rng := RandomNumberGenerator.new()
	rng.seed = 202612
	for _i in range(18):
		var ang := rng.randf() * TAU
		var rad := rng.randf_range(12.5, 22.0)
		var pt := Vector3(cos(ang) * rad, 0.0, sin(ang) * rad)
		var kind := "tree" if rng.randf() < 0.55 else ("rock" if rng.randf() < 0.78 else "berry")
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
