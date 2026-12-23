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


func build_floor(p_floor: int, player: PlayerController, vfx: VfxPool, p_nav: NavGrid) -> Vector3:
	floor_idx = clampi(p_floor, 0, 4)
	_player = player
	nav_grid = p_nav
	name = "BunkerFloor_%d" % floor_idx

	if floor_idx == 0:
		return _build_surface(player, vfx)
	return _build_underground(player, vfx)


func _build_surface(player: PlayerController, vfx: VfxPool) -> Vector3:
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
	elevators.lift_requested.connect(func(_f: int) -> void: request_floor_change.emit(1))

	# Surface outdoor military locker (guaranteed starter loot!)
	var locker := LootContainer.new()
	locker.setup("surface_locker", "Армейский шкафчик", "bunker_locker", "bunker_surface_locker", 0, 0.85)
	locker.position = Vector3(-7.5, 0.0, 9.0)
	add_child(locker)

	# Dead soldier holding daily radio code note
	var soldier_ic := InteractableComp.new()
	soldier_ic.interact_id = "dead_soldier_code"
	soldier_ic.interact_kind = "corpse"
	soldier_ic.display_name = "Погибший солдат (код дня)"
	soldier_ic.radius = 2.4
	soldier_ic.ring_radius = 0.85
	soldier_ic.position = Vector3(5.8, 0.0, 11.2)
	soldier_ic.add_to_group("interactables")
	add_child(soldier_ic)
	soldier_ic.interacted.connect(func(_actor: Node3D) -> void:
		WorldState.bunker_code_known = true
		EventBus.toast_requested.emit("Найдена записка! Код дня бункера «Альфа»: %s" % WorldState.bunker_code)
	)

	# Surface perimeter roaming zombies (away from player entry!)
	for zi in range(3):
		var uid := "surf_z_%d" % zi
		if WorldState.is_enemy_killed(0, uid):
			continue
		var en := EnemyController.new()
		en.setup("roaming_zombie" if zi < 2 else "fast_biter", uid, 0, player, nav_grid, vfx, WorldState.bunker_hard_mode)
		en.position = Vector3(-11.0 + float(zi) * 7.5, 0.0, 15.5)
		add_child(en)

	# Green perimeter exit to Global Map
	var exit_ic := InteractableComp.new()
	exit_ic.interact_id = "surface_exit_map"
	exit_ic.interact_kind = "door"
	exit_ic.display_name = "Выйти на глобальную карту"
	exit_ic.radius = 3.2
	exit_ic.ring_radius = 1.4
	exit_ic.position = Vector3(0.0, 0.0, 21.0)
	exit_ic.add_to_group("interactables")
	add_child(exit_ic)
	exit_ic.interacted.connect(func(_actor: Node3D) -> void: request_exit_to_map.emit())

	# Spawn outside Bunker Alfa entrance so the red hatch, keypad & compound frame squarely at 15° FOV!
	spawn_pos = Vector3(1.2, 0.0, 9.2)
	return spawn_pos


func _build_underground(player: PlayerController, vfx: VfxPool) -> Vector3:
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
	doors.door_opened.connect(func(_gid: String, wp: Vector3) -> void: fog.reveal_near(wp, 8.5))

	elevators = BunkerElevators.new()
	add_child(elevators)
	spawn_pos = elevators.setup_underground(floor_idx, spec)
	elevators.lift_requested.connect(func(f: int) -> void: request_open_lift.emit(f))
	if floor_idx == 1:
		fog.reveal_all()
	else:
		fog.reveal_near(spawn_pos, 11.5)

	if floor_idx == 1:
		conveyors = BunkerConveyors.new()
		add_child(conveyors)
		conveyors.setup(spec)
		conveyors.coupon_terminal_requested.connect(func(tid: String) -> void: request_open_coupon_panel.emit(tid))
		# Overseer Hard-Mode security terminal in Lobby
		var hm_ic := InteractableComp.new()
		hm_ic.interact_id = "lobby_hardmode_terminal"
		hm_ic.interact_kind = "terminal"
		hm_ic.display_name = "Терминал протокола безопасности"
		hm_ic.radius = 2.4
		hm_ic.ring_radius = 0.85
		hm_ic.position = Vector3(-9.2, 0.0, 11.8)
		hm_ic.add_to_group("interactables")
		add_child(hm_ic)
		hm_ic.interacted.connect(func(_actor: Node3D) -> void: request_open_hardmode.emit())

		# Authentic Bunker Lobby Shower (BunkerShowerController — removes smell!)
		var shower_ic := InteractableComp.new()
		shower_ic.interact_id = "lobby_bunker_shower"
		shower_ic.interact_kind = "terminal"
		shower_ic.display_name = "Душ бункера (смыть запах)"
		shower_ic.radius = 2.4
		shower_ic.ring_radius = 0.85
		shower_ic.position = Vector3(-12.4, 0.0, 5.2)
		shower_ic.add_to_group("interactables")
		add_child(shower_ic)
		shower_ic.interacted.connect(func(actor: Node3D) -> void:
			if actor is PlayerController and (actor as PlayerController).status != null:
				(actor as PlayerController).status.wash_clean()
			AudioHub.play_sfx("sounds_other_water", -4.0)
			EventBus.toast_requested.emit("Вы приняли душ! Запах смыт — стелс снова эффективен.")
		)

		# Authentic Bunker Specialist NPC (Overseer — accepts Dog Tags & Notebooks -> Floppy Disk!)
		var spec_rig := RigBuilder.build_rig("trader_npc", true)
		var spec_pos := Vector3(-6.8, 0.0, 12.2)
		if not spec_rig.is_empty():
			var sr := spec_rig["root"] as Node3D
			sr.position = spec_pos
			sr.rotation_degrees.y = 145.0
			add_child(sr)
		var spec_ic := InteractableComp.new()
		spec_ic.interact_id = "lobby_specialist_npc"
		spec_ic.interact_kind = "npc"
		spec_ic.display_name = "Специалист бункера (репутация / дискета)"
		spec_ic.radius = 2.6
		spec_ic.ring_radius = 0.9
		spec_ic.position = spec_pos
		spec_ic.add_to_group("interactables")
		add_child(spec_ic)
		spec_ic.interacted.connect(func(_actor: Node3D) -> void: request_open_specialist.emit())
	else:
		traps = BunkerTraps.new()
		add_child(traps)
		traps.setup(spec, player, vfx)
		if floor_idx == 3:
			# Authentic Floor 3 Acid Bath Blueprint table
			var ab_ic := InteractableComp.new()
			ab_ic.interact_id = "floor3_acid_bath_scheme"
			ab_ic.interact_kind = "chest"
			ab_ic.display_name = "Схема кислотной ванны"
			ab_ic.radius = 2.4
			ab_ic.ring_radius = 0.85
			ab_ic.position = spawn_pos + Vector3(4.5, 0.0, 4.5)
			ab_ic.add_to_group("interactables")
			add_child(ab_ic)
			ab_ic.interacted.connect(func(actor: Node3D) -> void:
				if actor is PlayerController:
					(actor as PlayerController).inventory.add_item("acid_bath_scheme", 1)
				ab_ic.enabled = false
				EventBus.toast_requested.emit("Получена «Схема кислотной ванны»!")
			)
		elif floor_idx == 4:
			# Authentic Floor 4 Warm Generator (disables freezing rooms!)
			var wg_ic := InteractableComp.new()
			wg_ic.interact_id = "floor4_warm_generator"
			wg_ic.interact_kind = "terminal"
			wg_ic.display_name = "Тёплый генератор (отключить мороз)"
			wg_ic.radius = 2.6
			wg_ic.ring_radius = 0.95
			wg_ic.position = spawn_pos + Vector3(3.2, 0.0, -3.5)
			wg_ic.enabled = not WorldState.bunker_warm_gen_fixed
			wg_ic.add_to_group("interactables")
			add_child(wg_ic)
			wg_ic.interacted.connect(func(_actor: Node3D) -> void:
				WorldState.bunker_warm_gen_fixed = true
				wg_ic.enabled = false
				EventBus.toast_requested.emit("Тёплый генератор запущен! Морозильные камеры разморожены.")
			)

	_spawn_bunker_chests(spec)
	if floor_idx >= 2:
		_spawn_bunker_enemies(spec, player, vfx)
		for n in get_tree().get_nodes_in_group("enemies"):
			if n is EnemyController:
				(n as EnemyController).visible = fog.is_point_revealed((n as EnemyController).position, spawn_pos)
	return spawn_pos


func _spawn_bunker_chests(spec: Dictionary) -> void:
	var table := "bunker_lobby_locker" if floor_idx == 1 else ("bunker_floor2_chest" if floor_idx == 2 else "bunker_floor3_chest")
	if not ConfigDB.loot_tables.has(table):
		table = "yellow_crate" if floor_idx <= 2 else "red_crate"
	var idx := 0
	for ch_v in (spec.get("chests", []) as Array):
		if not (ch_v is Dictionary):
			continue
		var cd := ch_v as Dictionary
		var pa: Array = cd.get("pos", [0, 0, 0])
		var pos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var lc := LootContainer.new()
		# Mesh is already baked into Combined scene — empty prefab_id creates clean interactable overlay!
		lc.setup("ch_%d_%d" % [floor_idx, idx], "Шкафчик бункера" if floor_idx == 1 else "Армейский ящик", "", table, floor_idx, 0.95)
		lc.position = pos
		add_child(lc)
		idx += 1


func _spawn_bunker_enemies(spec: Dictionary, player: PlayerController, vfx: VfxPool) -> void:
	var pool: Array[String] = ["fast_biter", "toxic_spitter", "floater_bloater", "toxic_abomination", "frenzied_giant"]
	var triggers: Array = spec.get("zombie_triggers", []) as Array
	for ti in range(triggers.size()):
		var td := triggers[ti] as Dictionary
		var pa: Array = td.get("pos", [0, 0, 0])
		var pos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		if pos.distance_to(spawn_pos) < 5.0:
			continue
		var uid := "f%d_z%d" % [floor_idx, ti]
		if WorldState.is_enemy_killed(floor_idx, uid):
			continue
		var etype := pool[ti % pool.size()]
		if ti == 4 and floor_idx >= 2:
			etype = "bunker_turret"
		elif floor_idx == 3 and ti == triggers.size() - 1 and WorldState.bunker_hard_mode:
			etype = "blind_one"
		var en := EnemyController.new()
		en.setup(etype, uid, floor_idx, player, nav_grid, vfx, WorldState.bunker_hard_mode)
		en.position = pos
		add_child(en)


func _process(delta: float) -> void:
	if fog == null or not is_instance_valid(_player):
		return
	_fog_timer += delta
	if _fog_timer >= 0.25:
		_fog_timer = 0.0
		fog.reveal_near(_player.global_position, 9.5)
		if floor_idx >= 2:
			for n in get_tree().get_nodes_in_group("enemies"):
				if n is EnemyController:
					var en := n as EnemyController
					en.visible = fog.is_point_revealed(en.global_position, _player.global_position)
			if traps != null:
				traps.sync_fog_visibility(fog, _player.global_position)


static func _make_wasteland_ground(size_m: float) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	mi.name = "WastelandGround"
	var pm := PlaneMesh.new()
	pm.size = Vector2(size_m, size_m)
	pm.subdivide_width = 16
	pm.subdivide_depth = 16
	mi.mesh = pm
	# Exact 1-to-1 LDoE/Terrain shader with authentic APK Terrain_Slope ASTC textures + green exit border!
	var sm := ShaderMaterial.new()
	sm.shader = load("res://shaders/ldoe_terrain.gdshader") as Shader
	var l0 := AssetRegistry.get_texture("rocks0")
	if l0 == null: l0 = AssetRegistry.get_texture("Wasteland_rocks5")
	var l1 := AssetRegistry.get_texture("mud4")
	if l1 == null: l1 = AssetRegistry.get_texture("mud2")
	var l2 := AssetRegistry.get_texture("grass0")
	if l2 == null: l2 = AssetRegistry.get_texture("grass1")
	var lm := AssetRegistry.get_texture("Wasteland_noise2")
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
