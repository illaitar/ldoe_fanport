class_name BunkerZone
extends Node3D
## Modular Bunker Alfa floor orchestrator (Floor 0 Surface, Floor 1 Lobby, Floors 2-4 Underground).

signal request_floor_change(target_floor: int)
signal request_open_lift(from_floor: int)
signal request_open_keypad()
signal request_open_coupon_panel(tier: String)
signal request_open_hardmode()
signal request_open_specialist()
signal request_exit_to_map()

const FLOOR_SCENES := {
	0: "bunker_surface",
	1: "bunker_lobby",
	2: "bunker_level0",
	3: "bunker_level1",
	4: "bunker_level2",
}

const EXIT_BORDER_M: float = 24.8

# Exact APK Bunker_Decor_Frost_Trap freezing room volumes on Floor 4 (bunker_level2)
const FLOOR4_FROST_ROOMS := [
	{"pos": Vector3(-20.11, 0.0, 51.17), "size": Vector2(11.4, 8.1)},
	{"pos": Vector3(-2.0, 0.0, 36.0), "size": Vector2(9.5, 6.8)},
	{"pos": Vector3(34.03, 0.0, 35.8), "size": Vector2(15.0, 3.7)},
]

# Authentic Bunker Alfa Floor 2-4 room-verified enemy & boss placements (matching APK room centers!)
const CANON_BUNKER_SPAWNS := {
	2: [
		{"type": "roaming_zombie", "pos": Vector3(0.0, 0.0, 9.0)},
		{"type": "fast_biter", "pos": Vector3(3.0, 0.0, 3.0)},
		{"type": "roaming_zombie", "pos": Vector3(13.0, 0.0, 7.0)},
		{"type": "toxic_spitter", "pos": Vector3(18.0, 0.0, 20.0)},
		{"type": "floater_bloater", "pos": Vector3(23.0, 0.0, 22.0)},
		{"type": "bunker_turret", "pos": Vector3(20.0, 0.0, 38.0), "yaw": 180.0},
		{"type": "frenzied_giant", "pos": Vector3(18.0, 0.0, 33.0)},
		{"type": "fast_biter", "pos": Vector3(26.0, 0.0, 33.0)},
		{"type": "toxic_abomination", "pos": Vector3(34.0, 0.0, 33.0)},
		{"type": "toxic_spitter", "pos": Vector3(31.0, 0.0, 27.0)},
		{"type": "frenzied_giant", "pos": Vector3(45.5, 0.0, 30.0)},
		{"type": "floater_bloater", "pos": Vector3(44.0, 0.0, 26.0)},
		{"type": "fast_biter", "pos": Vector3(17.0, 0.0, -5.0)},
		{"type": "frenzied_giant", "pos": Vector3(38.0, 0.0, -4.0)},
		{"type": "toxic_abomination", "pos": Vector3(0.0, 0.0, 43.0)},
	],
	3: [
		{"type": "fast_biter", "pos": Vector3(-5.0, 0.0, 6.0)},
		{"type": "toxic_spitter", "pos": Vector3(-16.0, 0.0, 10.0)},
		{"type": "floater_bloater", "pos": Vector3(-22.0, 0.0, 6.0)},
		{"type": "frenzied_giant", "pos": Vector3(-22.0, 0.0, -10.0)},
		{"type": "toxic_abomination", "pos": Vector3(-36.0, 0.0, -9.0)},
		{"type": "fast_biter", "pos": Vector3(-40.0, 0.0, -1.0)},
		{"type": "bunker_turret", "pos": Vector3(-24.0, 0.0, 22.0), "yaw": 90.0},
		{"type": "toxic_spitter", "pos": Vector3(-38.0, 0.0, 26.0)},
		{"type": "frenzied_giant", "pos": Vector3(-49.0, 0.0, 16.0)},
		{"type": "toxic_abomination", "pos": Vector3(-56.0, 0.0, 13.0)},
		{"type": "floater_bloater", "pos": Vector3(-56.0, 0.0, 4.0)},
		{"type": "frenzied_giant", "pos": Vector3(-51.0, 0.0, -4.0)},
		{"type": "fast_biter", "pos": Vector3(-11.0, 0.0, 38.0)},
		{"type": "frenzied_giant", "pos": Vector3(-3.0, 0.0, 28.0)},
		{"type": "toxic_abomination", "pos": Vector3(-27.0, 0.0, 42.0)},
		{"type": "blind_one", "pos": Vector3(-27.0, 0.0, 50.0), "hard_only": true},
	],
	4: [
		{"type": "fast_biter", "pos": Vector3(-9.0, 0.0, 51.0)},
		{"type": "toxic_spitter", "pos": Vector3(-7.0, 0.0, 51.0)},
		{"type": "bunker_heavy_turret", "pos": Vector3(1.0, 0.0, 51.0), "yaw": -90.0},
		{"type": "floater_bloater", "pos": Vector3(11.0, 0.0, 49.0)},
		{"type": "frenzied_giant", "pos": Vector3(22.0, 0.0, 49.0)},
		{"type": "toxic_abomination", "pos": Vector3(33.0, 0.0, 49.0)},
		{"type": "bunker_heavy_turret", "pos": Vector3(26.5, 0.0, 48.0), "yaw": 0.0},
		{"type": "frenzied_giant", "pos": Vector3(12.0, 0.0, 40.0)},
		{"type": "toxic_spitter", "pos": Vector3(-4.0, 0.0, 49.0)},
		{"type": "floater_bloater", "pos": Vector3(4.0, 0.0, 49.0)},
		{"type": "frenzied_giant", "pos": Vector3(23.0, 0.0, 57.0)},
		{"type": "toxic_abomination", "pos": Vector3(34.0, 0.0, 57.0)},
		{"type": "frenzied_giant", "pos": Vector3(27.0, 0.0, 66.0)},
		{"type": "toxic_abomination", "pos": Vector3(34.0, 0.0, 67.0)},
	],
}


static func is_pos_in_frost_room(pos: Vector3) -> bool:
	for fr_v in FLOOR4_FROST_ROOMS:
		var fr := fr_v as Dictionary
		var p: Vector3 = fr["pos"] as Vector3
		var sz: Vector2 = fr["size"] as Vector2
		if absf(pos.x - p.x) <= sz.x * 0.5 and absf(pos.z - p.z) <= sz.y * 0.5:
			return true
	return false

var floor_idx: int = 0
var doors: BunkerDoors = null
var elevators: BunkerElevators = null
var conveyors: BunkerConveyors = null
var fog: BunkerFogOfWar = null
var traps: BunkerTraps = null
var nav_grid: NavGrid = null
var spawn_pos: Vector3 = Vector3.ZERO
var _player: PlayerController = null
var _fog_timer: float = 0.0
var _last_fog_pos: Vector3 = Vector3(1e9, 0.0, 1e9)
var _exiting_to_map: bool = false


static var _kefir_spawns_cache: Dictionary = {}


static func get_kefir_floor_spawns(p_floor: int, hard_mode: bool) -> Array[Dictionary]:
	if _kefir_spawns_cache.is_empty():
		var f := FileAccess.open("res://data/bunker_alfa_spawns.json", FileAccess.READ)
		if f != null:
			var parsed: Variant = JSON.parse_string(f.get_as_text())
			if parsed is Dictionary:
				_kefir_spawns_cache = parsed as Dictionary
	var raw_list: Array = _kefir_spawns_cache.get(str(p_floor), []) as Array
	var out: Array[Dictionary] = []
	for item_v in raw_list:
		if not (item_v is Dictionary):
			continue
		var sd := item_v as Dictionary
		var mode := str(sd.get("mode", "both"))
		if mode == "hard" and not hard_mode:
			continue
		if mode == "normal" and hard_mode:
			continue
		out.append(sd)
	return out


func build_floor(p_floor: int, player: PlayerController, vfx: VfxPool, p_nav: NavGrid, from_floor: int = -1) -> Vector3:
	floor_idx = clampi(p_floor, 0, 4)
	_player = player
	_exiting_to_map = false
	nav_grid = p_nav
	name = "BunkerFloor_%d" % floor_idx

	if floor_idx == 0:
		return _build_surface(player, vfx, from_floor >= 1)
	return _build_underground(player, vfx, from_floor)


func play_arrival_sequence(player: PlayerController, from_floor: int) -> void:
	if elevators == null or not is_instance_valid(player) or from_floor < 0 or from_floor == floor_idx:
		return
	if floor_idx == 0 and from_floor >= 1:
		elevators.play_surface_arrival_doors(player)
	elif floor_idx >= 1:
		elevators.play_underground_arrival(player, from_floor)


func _build_surface(player: PlayerController, vfx: VfxPool, from_underground: bool = false) -> Vector3:
	var spec := AssetRegistry.get_scene_spec("bunker_surface")
	nav_grid.setup(Vector2(-32.0, -32.0), Vector2(32.0, 32.0), 0.5)

	# Authentic wasteland ground surrounding bunker slab
	var ground := _make_wasteland_ground(64.0)
	add_child(ground)

	# Static surface bunker meshes (Decor_Bunker_A)
	var static_root := Node3D.new()
	static_root.name = "SurfaceStatic"
	add_child(static_root)
	for ri_v in (spec.get("render_items", []) as Array):
		if ri_v is Dictionary:
			SceneAssembler.build_render_item(ri_v as Dictionary, static_root, true)

	# Surface static colliders + NavGrid stamp
	var col_body := StaticBody3D.new()
	col_body.name = "SurfaceColliders"
	col_body.collision_layer = 1
	add_child(col_body)
	for c_v in (spec.get("colliders", []) as Array):
		if not (c_v is Dictionary):
			continue
		var cd := c_v as Dictionary
		var pa: Array = cd.get("pos", [0, 1, 0])
		var sa: Array = cd.get("size", [1, 2, 1])
		var qa: Array = cd.get("quat", [0, 0, 0, 1])
		var p := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var sz := Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		var q := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		bs.size = sz
		cs.shape = bs
		cs.transform = Transform3D(Basis(q), p)
		col_body.add_child(cs)
		nav_grid.stamp_box(p, sz, q, true)

	elevators = BunkerElevators.new()
	add_child(elevators)
	elevators.setup_surface(spec)
	elevators.keypad_requested.connect(func() -> void: request_open_keypad.emit())
	elevators.lift_requested.connect(func(_f: int) -> void:
		elevators.play_elevator_ride(_player, true, func() -> void: request_floor_change.emit(1))
	)

	# Surface outdoor military locker outside KPP entrance (clear of fence colliders!)
	var locker := LootContainer.new()
	locker.setup("surface_locker", "Армейский шкафчик", "bunker_locker", "bunker_surface_locker", 0, 0.85)
	locker.position = Vector3(6.8, 0.0, -14.2)
	add_child(locker)

	# Dead military soldier holding daily radio code note right outside Bunker Alfa checkpoint gates (static frozen death pose!)
	var corpse_rig := RigBuilder.build_rig("survivor", true, false, false)
	if not corpse_rig.is_empty():
		var cr := corpse_rig["root"] as Node3D
		RigBuilder.apply_survivor_outfit(corpse_rig["parts"] as Dictionary, {
			"head": {"item_id": "army_cap"},
			"torso": {"item_id": "tactical_body"},
			"legs": {"item_id": "tactical_legs"},
			"feet": {"item_id": "tactical_boots"},
			"backpack": {"item_id": "military_backpack"},
		})
		cr.position = Vector3(-5.2, 0.08, -13.4)
		cr.rotation_degrees = Vector3(0.0, 42.0, 0.0)
		var cap: AnimationPlayer = corpse_rig.get("anim_player", null) as AnimationPlayer
		var freeze_corpse := func() -> void:
			if not is_instance_valid(cap):
				return
			if cap.has_animation("death"):
				var danim := cap.get_animation("death")
				cap.play("death")
				if danim != null:
					cap.seek(maxf(0.0, danim.length - 0.02), true)
					cap.advance(0.0)
				cap.speed_scale = 0.0
				cap.pause()
			else:
				cap.stop(true)
			cap.set_process(false)
			cap.set_physics_process(false)
		cr.ready.connect(freeze_corpse, CONNECT_ONE_SHOT)
		add_child(cr)
		if cr.is_inside_tree():
			freeze_corpse.call()
	var soldier_ic := InteractableComp.new()
	soldier_ic.interact_id = "dead_soldier_code"
	soldier_ic.interact_kind = "corpse"
	soldier_ic.display_name = "Погибший солдат (код дня)"
	soldier_ic.radius = 2.4
	soldier_ic.ring_radius = 0.85
	soldier_ic.position = Vector3(-5.2, 0.0, -13.6)
	soldier_ic.add_to_group("interactables")
	add_child(soldier_ic)
	soldier_ic.interacted.connect(func(_actor: Node3D) -> void:
		WorldState.bunker_code_known = true
		EventBus.toast_requested.emit("Найдена записка! Код дня бункера «Альфа»: %s" % WorldState.bunker_code)
	)

	# Surface perimeter roaming zombies outside compound gates (away from spawn!)
	var z_spots: Array[Vector3] = [
		Vector3(-9.2, 0.0, -16.8),
		Vector3(9.5, 0.0, -16.0),
		Vector3(14.0, 0.0, -4.5),
	]
	for zi in range(z_spots.size()):
		var uid := "surf_z_%d" % zi
		if WorldState.is_enemy_killed(0, uid):
			continue
		var en := EnemyController.new()
		en.setup("roaming_zombie" if zi < 2 else "fast_biter", uid, 0, player, nav_grid, vfx, WorldState.bunker_hard_mode)
		en.position = z_spots[zi]
		add_child(en)

	if from_underground and elevators != null:
		spawn_pos = elevators.get_surface_exit_spawn()
	else:
		spawn_pos = Vector3(0.0, 0.0, -14.0)
	return spawn_pos


func _build_underground(player: PlayerController, vfx: VfxPool, from_floor: int = -1) -> Vector3:
	var sid := str(FLOOR_SCENES[floor_idx])
	var assembled := SceneAssembler.assemble_scene(sid, self, false)
	var spec: Dictionary = assembled.get("spec", {}) as Dictionary
	var b: Dictionary = spec.get("bounds", {"min_x": -40.0, "min_z": -40.0, "max_x": 40.0, "max_z": 40.0})
	nav_grid.setup(Vector2(float(b["min_x"]) - 4.0, float(b["min_z"]) - 4.0), Vector2(float(b["max_x"]) + 4.0, float(b["max_z"]) + 4.0), 0.5)

	# Stamp static walls into NavGrid
	for c_v in (spec.get("colliders", []) as Array):
		if c_v is Dictionary:
			var cd := c_v as Dictionary
			var pa: Array = cd.get("pos", [0, 1, 0])
			var sa: Array = cd.get("size", [1, 2, 1])
			var qa: Array = cd.get("quat", [0, 0, 0, 1])
			nav_grid.stamp_box(
				Vector3(float(pa[0]), float(pa[1]), float(pa[2])),
				Vector3(float(sa[0]), float(sa[1]), float(sa[2])),
				Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized(),
				true
			)

	doors = BunkerDoors.new()
	add_child(doors)
	doors.setup(floor_idx, spec, assembled.get("doors", []) as Array, nav_grid)

	fog = BunkerFogOfWar.new()
	add_child(fog)
	fog.setup(assembled.get("rooms", {}) as Dictionary, spec.get("rooms", {}) as Dictionary)
	doors.door_opened.connect(func(_gid: String, wp: Vector3) -> void: fog.reveal_near(wp, 7.5, nav_grid))

	elevators = BunkerElevators.new()
	add_child(elevators)
	spawn_pos = elevators.setup_underground(floor_idx, spec, from_floor)
	elevators.lift_requested.connect(func(f: int) -> void:
		elevators.enter_cargo_elevator_for_panel(_player, func() -> void:
			request_open_lift.emit(f)
		)
	)
	if floor_idx == 1:
		fog.reveal_all()
	else:
		fog.reveal_near(spawn_pos, 9.0, nav_grid)

	if floor_idx == 1:
		conveyors = BunkerConveyors.new()
		add_child(conveyors)
		conveyors.setup(spec)
		conveyors.coupon_terminal_requested.connect(func(tid: String) -> void: request_open_coupon_panel.emit(tid))
		# Exact APK Bunker_Terminal_Hard_Mode coordinates [-9.8, 0, -2.68]
		var hm_ic := InteractableComp.new()
		hm_ic.interact_id = "lobby_hardmode_terminal"
		hm_ic.interact_kind = "terminal"
		hm_ic.display_name = "Терминал протокола безопасности"
		hm_ic.radius = 2.6
		hm_ic.ring_radius = 0.9
		hm_ic.position = Vector3(-9.8, 0.0, -2.68)
		hm_ic.add_to_group("interactables")
		add_child(hm_ic)
		hm_ic.interacted.connect(func(_actor: Node3D) -> void: request_open_hardmode.emit())

		# Exact APK Bunker_Shower coordinates [2.71, 0, -12.0] (CleanlinessLocationAction: consumes 1 water_bottle -> empty_bottle!)
		var shower_ic := InteractableComp.new()
		shower_ic.interact_id = "lobby_bunker_shower"
		shower_ic.interact_kind = "terminal"
		shower_ic.display_name = "Душ бункера (1 бутылка воды — смыть запах)"
		shower_ic.radius = 2.6
		shower_ic.ring_radius = 0.9
		shower_ic.position = Vector3(2.71, 0.0, -12.0)
		shower_ic.add_to_group("interactables")
		add_child(shower_ic)
		shower_ic.interacted.connect(func(actor: Node3D) -> void:
			if actor is PlayerController:
				var pc := actor as PlayerController
				if pc.inventory.count_item("water_bottle") <= 0:
					EventBus.toast_requested.emit("Для душа нужна 1 бутылка воды!")
					return
				pc.inventory.remove_item("water_bottle", 1)
				pc.inventory.add_item("empty_bottle", 1)
				if pc.status != null:
					pc.status.wash_clean()
			AudioHub.play_sfx("audio_sounds_port_water_pump", -4.0)
			EventBus.toast_requested.emit("Вы приняли душ (-1 вода, +1 пустая бутылка). Запах смыт!")
		)

		# Exact APK Bunker_Terminal_Reward [-12.53, 0, -7.62] & Bunker_Terminal_Map [-12.17, 0, -2.93]
		var spec_rig := RigBuilder.build_rig("trader_npc", true)
		var spec_pos := Vector3(-12.53, 0.0, -7.62)
		if not spec_rig.is_empty():
			var sr := spec_rig["root"] as Node3D
			sr.position = spec_pos
			sr.rotation_degrees.y = 90.0
			add_child(sr)
		var spec_ic := InteractableComp.new()
		spec_ic.interact_id = "lobby_specialist_npc"
		spec_ic.interact_kind = "npc"
		spec_ic.display_name = "Специалист бункера (репутация / дискета)"
		spec_ic.radius = 2.8
		spec_ic.ring_radius = 0.95
		spec_ic.position = spec_pos
		spec_ic.add_to_group("interactables")
		add_child(spec_ic)
		spec_ic.interacted.connect(func(_actor: Node3D) -> void: request_open_specialist.emit())

		var map_ic := InteractableComp.new()
		map_ic.interact_id = "lobby_floppy_terminal"
		map_ic.interact_kind = "terminal"
		map_ic.display_name = "Терминал координат (расшифровка дискеты)"
		map_ic.radius = 2.6
		map_ic.ring_radius = 0.9
		map_ic.position = Vector3(-12.17, 0.0, -2.93)
		map_ic.add_to_group("interactables")
		add_child(map_ic)
		map_ic.interacted.connect(func(_actor: Node3D) -> void: request_open_specialist.emit())
	else:
		var extra_traps: Array = []
		if floor_idx == 3:
			# Exact APK Floor 3 Gas Room, Electric Wires, and 2 single-use Blind One Alarm Boxes!
			extra_traps.append({"kind": "gas", "pos": [-41.0, 0.0, 12.0], "size": [9.0, 3.0, 11.0]})
			extra_traps.append({"kind": "electro", "pos": [-11.19, 0.0, -6.0], "size": [1.9, 3.0, 1.4]})
			extra_traps.append({"kind": "electro", "pos": [-14.78, 0.0, -6.0], "size": [1.9, 3.0, 1.4]})
			extra_traps.append({"kind": "alarm_box", "pos": [-33.67, 0.0, 46.43], "size": [1.4, 2.0, 1.4]})
			extra_traps.append({"kind": "alarm_box", "pos": [-23.58, 0.0, 55.66], "size": [1.4, 2.0, 1.4]})
		elif floor_idx == 4:
			# Exact APK Floor 4 3 Freezing Rooms + Electric/Spike corridors!
			for fr_v in FLOOR4_FROST_ROOMS:
				var fr := fr_v as Dictionary
				var fp: Vector3 = fr["pos"] as Vector3
				var fs: Vector2 = fr["size"] as Vector2
				extra_traps.append({"kind": "frost", "pos": [fp.x, 0.0, fp.z], "size": [fs.x, 2.0, fs.y]})
			extra_traps.append({"kind": "electro", "pos": [19.0, 0.0, 49.0], "size": [3.0, 2.0, 2.0]})
			extra_traps.append({"kind": "steam", "pos": [31.24, 0.0, 31.0], "size": [2.2, 3.0, 2.2]})

		traps = BunkerTraps.new()
		add_child(traps)
		traps.setup(spec, player, vfx, extra_traps)
		if floor_idx == 3:
			# Exact APK Floor 3 Acid Bath Blueprint table [-19.0, 0, 13.0]
			var ab_ic := InteractableComp.new()
			ab_ic.interact_id = "floor3_acid_bath_scheme"
			ab_ic.interact_kind = "chest"
			ab_ic.display_name = "Схема кислотной ванны"
			ab_ic.radius = 2.6
			ab_ic.ring_radius = 0.85
			ab_ic.position = Vector3(-19.0, 0.0, 13.0)
			ab_ic.add_to_group("interactables")
			add_child(ab_ic)
			ab_ic.interacted.connect(func(actor: Node3D) -> void:
				if actor is PlayerController:
					(actor as PlayerController).inventory.add_item("acid_bath_scheme", 1)
				ab_ic.enabled = false
				EventBus.toast_requested.emit("Получена «Схема кислотной ванны»!")
			)

			# Exact Floor 3 Gas Shutoff Valve mounted flush beside Gas Room doorway on catwalk (LDoE VertexLit shaded steel + red wheel!)
			var gv_pos := Vector3(-34.82, 0.0, 10.6)
			var valve_root := Node3D.new()
			valve_root.name = "Floor3GasValve"
			valve_root.position = Vector3(-35.58, 1.08, 10.60)
			valve_root.rotation_degrees = Vector3(0.0, 90.0, 0.0)
			add_child(valve_root)
			var wimg := Image.create(2, 2, false, Image.FORMAT_RGBA8)
			wimg.fill(Color.WHITE)
			var wtex := ImageTexture.create_from_image(wimg)
			var vlit_sh := load("res://shaders/ldoe_vertexlit.gdshader") as Shader
			var box_mat := ShaderMaterial.new()
			box_mat.shader = vlit_sh
			box_mat.set_shader_parameter("main_tex", wtex)
			box_mat.set_shader_parameter("tint_color", Color(0.42, 0.46, 0.48, 1.0))
			var vhousing := MeshInstance3D.new()
			var bh := BoxMesh.new()
			bh.size = Vector3(0.32, 0.42, 0.12)
			vhousing.mesh = bh
			vhousing.material_override = box_mat
			valve_root.add_child(vhousing)
			var wheel_mat := ShaderMaterial.new()
			wheel_mat.shader = vlit_sh
			wheel_mat.set_shader_parameter("main_tex", wtex)
			wheel_mat.set_shader_parameter("tint_color", Color(0.80, 0.22, 0.18, 1.0))
			var vwheel := MeshInstance3D.new()
			var wt := TorusMesh.new()
			wt.inner_radius = 0.10
			wt.outer_radius = 0.15
			vwheel.mesh = wt
			vwheel.rotation_degrees = Vector3(90.0, 0.0, 0.0)
			vwheel.position = Vector3(0.0, 0.0, 0.13)
			vwheel.material_override = wheel_mat
			valve_root.add_child(vwheel)
			var vstem := MeshInstance3D.new()
			var sc := CylinderMesh.new()
			sc.top_radius = 0.028; sc.bottom_radius = 0.028; sc.height = 0.12
			vstem.mesh = sc
			vstem.rotation_degrees = Vector3(90.0, 0.0, 0.0)
			vstem.position = Vector3(0.0, 0.0, 0.07)
			vstem.material_override = box_mat
			valve_root.add_child(vstem)
			var gv_ic := InteractableComp.new()
			gv_ic.interact_id = "floor3_gas_valve"
			gv_ic.interact_kind = "terminal"
			gv_ic.display_name = "Газовый вентиль (перекрыть утечку)"
			gv_ic.radius = 2.6
			gv_ic.ring_radius = 0.44
			gv_ic.position = gv_pos
			gv_ic.enabled = not WorldState.bunker_gas_valve_closed
			gv_ic.add_to_group("interactables")
			add_child(gv_ic)
			gv_ic.interacted.connect(func(_actor: Node3D) -> void:
				WorldState.bunker_gas_valve_closed = true
				gv_ic.enabled = false
				AudioHub.play_sfx("sounds_hydraulic_door", -3.0)
				EventBus.toast_requested.emit("Газовый вентиль перекрыт! Утечка на 3-м этаже остановлена.")
			)
		elif floor_idx == 4:
			# Exact APK Floor 4 Bunker_Generator1 at [27.0, 0, 33.15] (disables freezing rooms!)
			var wg_ic := InteractableComp.new()
			wg_ic.interact_id = "floor4_warm_generator"
			wg_ic.interact_kind = "terminal"
			wg_ic.display_name = "Тёплый генератор (отключить мороз)"
			wg_ic.radius = 2.8
			wg_ic.ring_radius = 0.95
			wg_ic.position = Vector3(27.0, 0.0, 33.15)
			wg_ic.enabled = not WorldState.bunker_warm_gen_fixed
			wg_ic.add_to_group("interactables")
			add_child(wg_ic)
			wg_ic.interacted.connect(func(_actor: Node3D) -> void:
				WorldState.bunker_warm_gen_fixed = true
				wg_ic.enabled = false
				AudioHub.play_sfx("sounds_chopper_start_engine", -4.0)
				EventBus.toast_requested.emit("Тёплый генератор запущен! Морозильные камеры 4-го этажа разморожены.")
			)

	_spawn_bunker_chests(spec)
	if floor_idx >= 1:
		_spawn_bunker_enemies(spec, player, vfx)
		if floor_idx >= 2:
			for n in get_tree().get_nodes_in_group("enemies"):
				if n is EnemyController:
					(n as EnemyController).visible = fog.is_point_revealed((n as EnemyController).position, spawn_pos)
	return spawn_pos


func _spawn_bunker_chests(spec: Dictionary) -> void:
	var table := "bunker_lobby_locker" if floor_idx == 1 else ("bunker_floor2_chest" if floor_idx == 2 else "bunker_floor3_chest")
	if not ConfigDB.loot_tables.has(table):
		table = "yellow_crate" if floor_idx <= 2 else "red_crate"
	var idx := 0
	var placed: Array[Vector2] = []
	for ch_v in (spec.get("chests", []) as Array):
		if not (ch_v is Dictionary):
			continue
		var cd := ch_v as Dictionary
		var pa: Array = cd.get("pos", [0, 0, 0])
		var pos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		# Filter off-map Unity prefab staging chests (Floor 2 (28,-31), Floor 3 (-90,91.8), Floor 4 (-79,58.6))
		if pos.x < -64.0 or pos.x > 64.0 or pos.z < -24.0 or pos.z > 74.0:
			continue
		# Deduplicate multi-mesh child entries stacked on the same chest (0.55m preserves adjacent lockers!)
		var p2 := Vector2(pos.x, pos.z)
		var dup := false
		for prev in placed:
			if prev.distance_to(p2) < 0.55:
				dup = true
				break
		if dup:
			continue
		placed.append(p2)
		var cname_raw := str(cd.get("name", "")).to_lower()
		var disp_nm := "Армейский ящик"
		var ctable := table
		if "locker" in cname_raw:
			disp_nm = "Шкафчик бункера"
		elif "cupboard" in cname_raw:
			disp_nm = "Шкаф бункера"
		elif "fridge" in cname_raw:
			disp_nm = "Холодильник"
			ctable = "green_crate"
		elif "laundry" in cname_raw:
			disp_nm = "Стиральная машина"
		elif "distributing" in cname_raw:
			disp_nm = "Раздаточный стол"
		elif "toolbox" in cname_raw:
			disp_nm = "Ящик с инструментами"
			ctable = "yellow_crate" if floor_idx <= 2 else "red_crate"
		elif "vending" in cname_raw:
			disp_nm = "Торговый автомат"
			ctable = "green_crate"
		elif "bin" in cname_raw or "desk" in cname_raw:
			disp_nm = "Ящик бункера"
		elif "chest_small" in cname_raw:
			disp_nm = "Малый ящик"
		elif "chest_large" in cname_raw or "drag_box" in cname_raw:
			disp_nm = "Большой ящик"
			ctable = "red_crate" if floor_idx >= 3 else "yellow_crate"
		var lc := LootContainer.new()
		var r_rad := 0.86 if ("vending" in cname_raw or "laundry" in cname_raw or "locker" in cname_raw or "fridge" in cname_raw or "toolbox" in cname_raw or "bin" in cname_raw) else 0.90
		# Mesh is already baked into Combined scene — empty prefab_id creates clean interactable overlay!
		lc.setup("ch_%d_%d" % [floor_idx, idx], disp_nm, "", ctable, floor_idx, 0.95, r_rad)
		lc.position = pos
		add_child(lc)
		idx += 1


func _spawn_bunker_enemies(_spec: Dictionary, player: PlayerController, vfx: VfxPool) -> void:
	var hm := WorldState.bunker_hard_mode and floor_idx >= 2
	var kefir_spawns := get_kefir_floor_spawns(floor_idx, hm)
	if not kefir_spawns.is_empty():
		for ti in range(kefir_spawns.size()):
			var sd := kefir_spawns[ti]
			var uid := "f%d_%s_z%d" % [floor_idx, "hm" if hm else "nm", ti]
			if WorldState.is_enemy_killed(floor_idx, uid):
				continue
			var pa: Array = sd.get("pos", [0.0, 0.0, 0.0]) as Array
			var raw_pos := Vector3(float(pa[0]), 0.0, float(pa[2]))
			if floor_idx == 1 and raw_pos.distance_to(spawn_pos) < 3.0:
				continue
			var pos := _snap_to_open_cell(raw_pos)
			var etype := str(sd.get("type", "fast_biter"))
			var en := EnemyController.new()
			en.setup(etype, uid, floor_idx, player, nav_grid, vfx, hm)
			en.position = pos
			if sd.has("yaw"):
				en.rotation_degrees.y = float(sd["yaw"])
			add_child(en)
		return
	var spawns: Array = CANON_BUNKER_SPAWNS.get(floor_idx, []) as Array
	for ti in range(spawns.size()):
		var sd := spawns[ti] as Dictionary
		if bool(sd.get("hard_only", false)) and not WorldState.bunker_hard_mode:
			continue
		var uid := "f%d_z%d" % [floor_idx, ti]
		if WorldState.is_enemy_killed(floor_idx, uid):
			continue
		var pos := _snap_to_open_cell(sd["pos"] as Vector3)
		var etype := str(sd["type"])
		var en := EnemyController.new()
		en.setup(etype, uid, floor_idx, player, nav_grid, vfx, hm)
		en.position = pos
		if sd.has("yaw"):
			en.rotation_degrees.y = float(sd["yaw"])
		add_child(en)


func _physics_process(_delta: float) -> void:
	if floor_idx != 0 or _exiting_to_map or not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD:
		return
	var p := _player.global_position
	if absf(p.x) >= EXIT_BORDER_M or absf(p.z) >= EXIT_BORDER_M:
		_exiting_to_map = true
		request_exit_to_map.emit()


func _snap_to_open_cell(p: Vector3) -> Vector3:
	if nav_grid == null:
		return p
	var c0 := nav_grid.world_to_cell(p)
	if not nav_grid.is_blocked_cell(c0.x, c0.y):
		return p
	for r in range(1, 10):
		for dz in range(-r, r + 1):
			for dx in range(-r, r + 1):
				if abs(dx) != r and abs(dz) != r:
					continue
				if not nav_grid.is_blocked_cell(c0.x + dx, c0.y + dz):
					return nav_grid.cell_to_world(Vector2i(c0.x + dx, c0.y + dz))
	return p


func _process(delta: float) -> void:
	if fog == null or not is_instance_valid(_player):
		return
	_fog_timer += delta
	var moved_far := _player.global_position.distance_squared_to(_last_fog_pos) > 1.0
	if _fog_timer >= 0.25 or moved_far:
		_fog_timer = 0.0
		_last_fog_pos = _player.global_position
		fog.reveal_near(_player.global_position, 8.5, nav_grid)
		if floor_idx >= 2:
			for n in get_tree().get_nodes_in_group("enemies"):
				if n is EnemyController:
					var en := n as EnemyController
					en.visible = fog.is_point_revealed(en.global_position, _player.global_position)
			if traps != null:
				traps.sync_fog_visibility(fog, _player.global_position)


static func _make_wasteland_ground(size_m: float, biome: String = "pine") -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	mi.name = "WastelandGround"
	var pm := PlaneMesh.new()
	pm.size = Vector2(size_m, size_m)
	pm.subdivide_width = 16
	pm.subdivide_depth = 16
	mi.mesh = pm
	# Exact 1-to-1 LDoE/Terrain shader with authentic APK ASTC textures + green exit border!
	var sm := ShaderMaterial.new()
	sm.shader = load("res://shaders/ldoe_terrain.gdshader") as Shader
	var l0: Texture2D = null
	var l1: Texture2D = null
	var l2: Texture2D = null
	var lm: Texture2D = null
	if biome == "winter":
		l0 = AssetRegistry.get_texture("rocks0")
		l1 = AssetRegistry.get_texture("snow4")
		if l1 == null: l1 = AssetRegistry.get_texture("Snow")
		l2 = AssetRegistry.get_texture("Snow")
		if l2 == null: l2 = l1
		lm = AssetRegistry.get_texture("Noise_Snow")
		if lm == null: lm = AssetRegistry.get_texture("Wasteland_noise2")
	else:
		l0 = AssetRegistry.get_texture("rocks0")
		if l0 == null: l0 = AssetRegistry.get_texture("Wasteland_rocks5")
		l1 = AssetRegistry.get_texture("mud4")
		if l1 == null: l1 = AssetRegistry.get_texture("mud2")
		l2 = AssetRegistry.get_texture("grass0")
		if l2 == null: l2 = AssetRegistry.get_texture("grass1")
		lm = AssetRegistry.get_texture("Wasteland_noise2")
		if lm == null: lm = AssetRegistry.get_texture("noise1")
	if l0 != null: sm.set_shader_parameter("layer0_tex", l0)
	if l1 != null: sm.set_shader_parameter("layer1_tex", l1)
	if l2 != null: sm.set_shader_parameter("layer2_tex", l2)
	if lm != null: sm.set_shader_parameter("layer_mix_tex", lm)
	sm.set_shader_parameter("layer0_st", Vector4(0.30, 0.30, 0.0, 0.0))
	sm.set_shader_parameter("layer1_st", Vector4(0.40, 0.40, 0.0, 0.0))
	sm.set_shader_parameter("layer2_st", Vector4(0.30, 0.30, 0.0, 0.0))
	sm.set_shader_parameter("layer_mix_st", Vector4(0.20, 0.20, 0.0, 0.0))
	sm.set_shader_parameter("use_procedural_splat", true)
	sm.set_shader_parameter("enable_border", true)
	mi.material_override = sm
	return mi
