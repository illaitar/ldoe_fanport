class_name CompiledOutdoorZone
extends Node3D
## Loads compiled real APK 3D outdoor locations (Motel, Gas Station, Blackport PD, Crooked Creek Farm)
## via SceneAssembler, stamps Jolt colliders into NavGrid, mounts openable doors, per-building roof fog,
## authentic terminals/NPCs/chests/enemies, Chopper entrance parking, and dynamic green exit border.

signal request_exit_to_map()
signal request_trader_dialog()
signal request_police_terminal()
signal request_chopper()

const COMPILED_OUTDOOR_IDS := ["motel", "gas_station", "police_station", "farm"]

var location_id: String = "motel"
var nav_grid: NavGrid = null
var fog: BunkerFogOfWar = null
var spawn_pos: Vector3 = Vector3(0.0, 0.0, 14.0)

var _player: PlayerController = null
var _vfx: VfxPool = null
var _spec: Dictionary = {}
var _exit_half_x: float = 24.2
var _exit_half_z: float = 24.2
var _exiting_to_map: bool = false
var _fog_timer: float = 0.0
var _last_fog_pos: Vector3 = Vector3(1e9, 0.0, 1e9)
var _door_groups: Dictionary = {}
var _arena_wave: int = 0
var _arena_active: bool = false
var _arena_enemies: Array[EnemyController] = []
var _arena_spawns: Array[Vector3] = []


static func has_compiled_scene(loc_id: String) -> bool:
	if not (loc_id in COMPILED_OUTDOOR_IDS):
		return false
	return not AssetRegistry.get_scene_spec(loc_id).is_empty()


func build(loc_id: String, player: PlayerController, vfx: VfxPool, p_nav: NavGrid) -> Vector3:
	location_id = loc_id
	_player = player
	_vfx = vfx
	nav_grid = p_nav
	_exiting_to_map = false
	_door_groups.clear()
	_arena_wave = 0
	_arena_active = false
	_arena_enemies.clear()
	_arena_spawns.clear()
	name = "CompiledZone_" + loc_id

	var assembled := SceneAssembler.assemble_scene(loc_id, self, false)
	_spec = assembled.get("spec", {}) as Dictionary
	if _spec.is_empty():
		nav_grid.setup(Vector2(-28.0, -28.0), Vector2(28.0, 28.0), 0.5)
		add_child(BunkerZone._make_wasteland_ground(60.0))
		spawn_pos = Vector3(0.0, 0.0, 12.0)
		return spawn_pos

	var b: Dictionary = _spec.get("bounds", {"min_x": -24.0, "min_z": -24.0, "max_x": 24.0, "max_z": 24.0}) as Dictionary
	var min_x := float(b.get("min_x", -24.0))
	var max_x := float(b.get("max_x", 24.0))
	var min_z := float(b.get("min_z", -24.0))
	var max_z := float(b.get("max_z", 24.0))
	# Strip stray out-of-bounds invisible fence fragments outside scene bounds (e.g. PD z=-38.6)
	var col_root := get_node_or_null("StaticColliders")
	if col_root != null:
		for cs_ch in col_root.get_children():
			if cs_ch is CollisionShape3D:
				var cp := (cs_ch as CollisionShape3D).position
				if cp.x < min_x - 0.4 or cp.x > max_x + 0.4 or cp.z < min_z - 0.4 or cp.z > max_z + 0.4:
					(cs_ch as CollisionShape3D).disabled = true
	nav_grid.setup(Vector2(min_x - 4.0, min_z - 4.0), Vector2(max_x + 4.0, max_z + 4.0), 0.5)

	var eb: Array = _spec.get("exit_border", [24.2, 24.2]) as Array
	_exit_half_x = float(eb[0]) if eb.size() >= 1 else 24.2
	_exit_half_z = float(eb[1]) if eb.size() >= 2 else _exit_half_x

	# Underlying wasteland ground with emerald exit border shader (nudged below y=0 to avoid Z-fighting)
	var ground_sz := maxf(maxf(_exit_half_x, _exit_half_z) * 2.0 + 28.0, 64.0)
	var ground := BunkerZone._make_wasteland_ground(ground_sz)
	ground.position.y = float(_spec.get("ground_y", -0.05))
	add_child(ground)
	call_deferred("_apply_border_shader")

	# Rasterize all static scene colliders into NavGrid
	for c_v in (_spec.get("colliders", []) as Array):
		if not (c_v is Dictionary):
			continue
		var cd := c_v as Dictionary
		var pa: Array = cd.get("pos", [0.0, 1.0, 0.0]) as Array
		var sa: Array = cd.get("size", [1.0, 2.0, 1.0]) as Array
		var qa: Array = cd.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
		nav_grid.stamp_box(
			Vector3(float(pa[0]), float(pa[1]), float(pa[2])),
			Vector3(float(sa[0]), float(sa[1]), float(sa[2])),
			Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized(),
			true
		)

	var sp_a: Array = _spec.get("spawn", [0.0, 0.0, 14.0]) as Array
	spawn_pos = Vector3(float(sp_a[0]), 0.0, float(sp_a[2])) if sp_a.size() >= 3 else Vector3(0.0, 0.0, 14.0)
	if location_id == "motel":
		spawn_pos = Vector3(6.8, 0.0, -15.2)

	_setup_doors(assembled.get("doors", []) as Array)

	var room_nodes: Dictionary = assembled.get("rooms", {}) as Dictionary
	if not room_nodes.is_empty():
		fog = BunkerFogOfWar.new()
		add_child(fog)
		fog.setup(room_nodes, _spec.get("rooms", {}) as Dictionary)
		fog.reveal_near(spawn_pos, 7.5, nav_grid)

	_setup_chopper_parking()
	_setup_terminals()
	_setup_npcs()
	_setup_chests()
	_setup_enemies()
	_cache_arena_spawns()

	return spawn_pos


func _apply_border_shader() -> void:
	RenderingServer.global_shader_parameter_set("ldoe_border_color", Color(0.082, 0.463, 0.133, 1.0))
	RenderingServer.global_shader_parameter_set("ldoe_border_offset", Vector2(_exit_half_x, _exit_half_z))
	RenderingServer.global_shader_parameter_set("ldoe_chunk_size", 3.5)


func _setup_doors(assembled_doors: Array) -> void:
	for entry_v in assembled_doors:
		if not (entry_v is Dictionary):
			continue
		var entry := entry_v as Dictionary
		var ds: Dictionary = entry.get("spec", {}) as Dictionary
		var leaf := entry.get("node", null) as MeshInstance3D
		if leaf == null:
			continue
		var gid := str(ds.get("group_id", ""))
		if gid.is_empty():
			continue
		if not _door_groups.has(gid):
			var rp: Array = ds.get("root_pos", ds.get("pos", [0.0, 0.0, 0.0])) as Array
			_door_groups[gid] = {
				"group_id": gid,
				"kind": str(ds.get("door_kind", "normal")),
				"swing_style": str(ds.get("swing_style", "hinge")),
				"root_pos": Vector3(float(rp[0]), float(rp[1]), float(rp[2])),
				"leaves": [],
				"colliders": [],
				"col_specs": [],
				"open": false,
				"interact": null,
			}
		var g: Dictionary = _door_groups[gid] as Dictionary
		(g["leaves"] as Array).append({
			"node": leaf,
			"closed_pos": leaf.position,
			"closed_rot_y": leaf.rotation.y,
			"name": str(ds.get("name", "")),
		})

	var door_body := StaticBody3D.new()
	door_body.name = "OutdoorDoorColliders"
	door_body.collision_layer = 2
	door_body.collision_mask = 0
	add_child(door_body)

	for dc_v in (_spec.get("door_colliders", []) as Array):
		if not (dc_v is Dictionary):
			continue
		var dc := dc_v as Dictionary
		var pa: Array = dc.get("pos", [0.0, 1.1, 0.0]) as Array
		var sa: Array = dc.get("size", [1.2, 2.2, 0.26]) as Array
		var qa: Array = dc.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
		var dpos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var dsz := Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		var dq := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()

		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		bs.size = dsz
		cs.shape = bs
		cs.transform = Transform3D(Basis(dq), dpos)
		door_body.add_child(cs)

		var target_gid := str(dc.get("group_id", ""))
		if target_gid.is_empty() or not _door_groups.has(target_gid):
			var best_d := 2.4
			for gid in _door_groups.keys():
				var rp: Vector3 = (_door_groups[gid] as Dictionary)["root_pos"] as Vector3
				var d := Vector2(rp.x - dpos.x, rp.z - dpos.z).length()
				if d < best_d:
					best_d = d
					target_gid = str(gid)
		if not target_gid.is_empty() and _door_groups.has(target_gid):
			var g: Dictionary = _door_groups[target_gid] as Dictionary
			(g["colliders"] as Array).append(cs)
			(g["col_specs"] as Array).append({"pos": dpos, "size": dsz, "quat": dq})
			if nav_grid != null:
				nav_grid.stamp_box(dpos, dsz, dq, true)

	for gid in _door_groups.keys():
		var g: Dictionary = _door_groups[gid] as Dictionary
		var kind := str(g["kind"])
		var rp: Vector3 = g["root_pos"] as Vector3
		var ic := InteractableComp.new()
		ic.interact_id = "%s_door_%s" % [location_id, str(gid)]
		ic.interact_kind = "door"
		ic.display_name = "Взломать дверь ломом" if kind == "crowbar" else "Открыть дверь"
		ic.radius = 2.25
		ic.ring_radius = 0.85
		ic.position = Vector3(rp.x, 0.0, rp.z)
		ic.add_to_group("interactables")
		add_child(ic)
		g["interact"] = ic
		var gid_s := str(gid)
		ic.interacted.connect(func(actor: Node3D) -> void: try_open_door(gid_s, actor))


func try_open_door(group_id: String, actor: Node3D) -> bool:
	if not _door_groups.has(group_id):
		return false
	var g: Dictionary = _door_groups[group_id] as Dictionary
	if bool(g["open"]):
		return true
	var kind := str(g["kind"])
	if kind == "crowbar" and actor is PlayerController:
		var pc := actor as PlayerController
		var used_cb := pc.equipment.consume_tool_durability("crowbar", pc.inventory, 5)
		if not used_cb:
			EventBus.toast_requested.emit("Нужен лом, чтобы взломать закрытую комнату!")
			AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
			return false
		EventBus.toast_requested.emit("Дверь взломана ломом (-5 прочности)")

	g["open"] = true
	var ic := g.get("interact", null) as InteractableComp
	if ic != null:
		ic.enabled = false
	for cs_v in (g["colliders"] as Array):
		(cs_v as CollisionShape3D).disabled = true
	if nav_grid != null:
		for cspec_v in (g["col_specs"] as Array):
			var cspec := cspec_v as Dictionary
			nav_grid.stamp_box(
				cspec["pos"] as Vector3,
				(cspec["size"] as Vector3) + Vector3(0.45, 0.0, 0.45),
				cspec["quat"] as Quaternion,
				false
			)

	var style := str(g.get("swing_style", "hinge"))
	var leaves: Array = g["leaves"] as Array
	var mid := Vector3.ZERO
	if leaves.size() >= 2:
		for lv in leaves:
			mid += (lv as Dictionary)["closed_pos"] as Vector3
		mid /= float(leaves.size())
	for li in range(leaves.size()):
		var ld := leaves[li] as Dictionary
		var leaf := ld["node"] as MeshInstance3D
		if not is_instance_valid(leaf):
			continue
		var tw := leaf.create_tween()
		if style == "double_slide":
			var base_p := ld["closed_pos"] as Vector3
			var out_v := base_p - mid
			out_v.y = 0.0
			var slide_dir := (out_v.normalized() * 0.95) if out_v.length_squared() > 0.001 else (leaf.global_transform.basis.x.normalized() * (0.95 if li == 0 else -0.95))
			tw.tween_property(leaf, "position", base_p + slide_dir, 0.38).set_trans(Tween.TRANS_SINE)
		else:
			var target_rot := float(ld["closed_rot_y"]) + deg_to_rad(95.0)
			tw.tween_property(leaf, "rotation:y", target_rot, 0.36).set_trans(Tween.TRANS_SINE)

	AudioHub.play_sfx("sounds_loot_stone_wood_open", -3.0)
	if fog != null:
		fog.reveal_near(g["root_pos"] as Vector3, 8.5, nav_grid)
	return true


func _setup_chopper_parking() -> void:
	if not WorldState.chopper_built and WorldState.travel_mode != "ride":
		return
	var cp: Array = _spec.get("chopper_pos", []) as Array
	if cp.size() < 3:
		return
	var bike_pos := Vector3(float(cp[0]), 0.0, float(cp[2]))
	var bike_yaw := float(cp[3]) if cp.size() >= 4 else 25.0
	var ch := ChopperController.new()
	ch.name = "ParkedChopper"
	add_child(ch)
	ch.global_position = bike_pos
	ch.rotation_degrees.y = bike_yaw
	ch.exit_border_m = maxf(_exit_half_x, _exit_half_z)
	ch.setup(_vfx, WorldState.chopper_trunk, int(WorldState.chopper_trunk.get("capacity", 4)))
	ch.assembly_requested.connect(func(_c: ChopperController) -> void: request_chopper.emit())
	ch.request_exit_to_map_mounted.connect(func() -> void:
		if not _exiting_to_map:
			_exiting_to_map = true
			WorldState.arrived_by_chopper = true
			request_exit_to_map.emit()
	)


func _setup_terminals() -> void:
	for tm_v in (_spec.get("terminals", []) as Array):
		if not (tm_v is Dictionary):
			continue
		var tm := tm_v as Dictionary
		var pa: Array = tm.get("pos", [0.0, 0.0, 0.0]) as Array
		var tpos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var tyaw := float(tm.get("yaw", 0.0))
		var mname := str(tm.get("mesh", ""))
		var matname := str(tm.get("mat", ""))
		if not mname.is_empty():
			_spawn_static_prop(mname, matname, tpos, tyaw)

		var ic := InteractableComp.new()
		ic.interact_id = str(tm.get("id", "term"))
		ic.interact_kind = "terminal"
		ic.display_name = str(tm.get("name", "Терминал"))
		ic.radius = 2.6
		ic.ring_radius = 0.95
		ic.position = Vector3(tpos.x, 0.0, tpos.z)
		ic.add_to_group("interactables")
		add_child(ic)

		var tkind := str(tm.get("kind", ""))
		if tkind == "police_badge":
			ic.interacted.connect(func(_actor: Node3D) -> void: request_police_terminal.emit())
		elif tkind == "police_arena":
			ic.interacted.connect(func(_actor: Node3D) -> void: _start_next_police_wave())


func _setup_npcs() -> void:
	for npc_v in (_spec.get("npcs", []) as Array):
		if not (npc_v is Dictionary):
			continue
		var nd := npc_v as Dictionary
		var pa: Array = nd.get("pos", [0.0, 0.0, 0.0]) as Array
		var npos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var nyaw := float(nd.get("yaw", 0.0))
		var rig_id := str(nd.get("rig", "trader_npc"))
		var rig := RigBuilder.build_rig(rig_id, true)
		if not rig.is_empty():
			var nr := rig["root"] as Node3D
			nr.position = npos
			nr.rotation_degrees.y = nyaw
			add_child(nr)

		var ic := InteractableComp.new()
		ic.interact_id = str(nd.get("id", "npc"))
		ic.interact_kind = "npc"
		ic.display_name = str(nd.get("name", "Выживший"))
		ic.radius = 2.6
		ic.ring_radius = 0.9
		ic.position = Vector3(npos.x, 0.0, npos.z)
		ic.add_to_group("interactables")
		add_child(ic)

		var nkind := str(nd.get("kind", ""))
		if nkind == "chopper_mechanic":
			ic.interacted.connect(func(_actor: Node3D) -> void: request_chopper.emit())
		elif nkind == "trader":
			ic.interacted.connect(func(_actor: Node3D) -> void: request_trader_dialog.emit())


func _setup_chests() -> void:
	for ch_v in (_spec.get("chests", []) as Array):
		if not (ch_v is Dictionary):
			continue
		var cd := ch_v as Dictionary
		var pa: Array = cd.get("pos", [0.0, 0.0, 0.0]) as Array
		var cpos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var tbl := _resolve_loot_table(str(cd.get("loot_table", "yellow_crate")), str(cd.get("fallback_loot_table", "yellow_crate")))
		var lc := LootContainer.new()
		var cid := str(cd.get("id", "chest"))
		var persist_fl := 0 if WorldState.ZONE_CYCLE_SEC.has(location_id) else -1
		lc.setup(
			cid,
			str(cd.get("name", "Ящик")),
			str(cd.get("prefab", "crate")),
			tbl,
			persist_fl,
			1.05,
			0.9,
			location_id if persist_fl >= 0 else ""
		)
		lc.position = cpos
		add_child(lc)


func _setup_enemies() -> void:
	var spawns: Array = _spec.get("enemy_spawns", []) as Array
	var persist_fl := 0 if WorldState.ZONE_CYCLE_SEC.has(location_id) else -1
	for ei in range(spawns.size()):
		if not (spawns[ei] is Dictionary):
			continue
		var ed := spawns[ei] as Dictionary
		var euid := "%s_z_%d" % [location_id, ei]
		if persist_fl >= 0 and WorldState.is_zone_enemy_killed(location_id, persist_fl, euid):
			continue
		var pa: Array = ed.get("pos", [0.0, 0.0, 0.0]) as Array
		var epos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var etype := _resolve_enemy_type(str(ed.get("type", "roaming_zombie")), str(ed.get("fallback", "roaming_zombie")))
		var en := EnemyController.new()
		en.persist_zone = location_id if persist_fl >= 0 else ""
		en.setup(etype, euid, persist_fl, _player, nav_grid, _vfx, false)
		en.position = epos
		en.rotation_degrees.y = float(ed.get("yaw", 0.0))
		add_child(en)


func _cache_arena_spawns() -> void:
	for ap_v in (_spec.get("arena_spawns", []) as Array):
		if ap_v is Array and (ap_v as Array).size() >= 3:
			var a := ap_v as Array
			_arena_spawns.append(Vector3(float(a[0]), 0.0, float(a[2])))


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
	var pool: Array[String] = [
		"fast_biter",
		"toxic_spitter",
		_resolve_enemy_type("riot_zombie", "floater_bloater"),
		"toxic_abomination",
	]
	for i in range(count):
		var etype := pool[(i + _arena_wave) % pool.size()]
		var en := EnemyController.new()
		en.setup(etype, "pd_w%d_%d" % [_arena_wave, i], -1, _player, nav_grid, _vfx, _arena_wave >= 5)
		if not _arena_spawns.is_empty():
			var base_pt := _arena_spawns[i % _arena_spawns.size()]
			var jitter := Vector3(randf_range(-0.6, 0.6), 0.0, randf_range(-0.6, 0.6))
			en.position = base_pt + jitter
		else:
			var ang := float(i) * TAU / float(count)
			en.position = Vector3(cos(ang) * 6.5, 0.0, 10.0 + sin(ang) * 6.5)
		add_child(en)
		en.alert_from_noise(_player.global_position)
		_arena_enemies.append(en)
	EventBus.toast_requested.emit("Арена ПУ: Волна %d началась! Врагов: %d" % [_arena_wave, count])


func _spawn_static_prop(mesh_name: String, mat_name: String, pos: Vector3, rot_y: float = 0.0) -> void:
	var m := AssetRegistry.get_mesh(mesh_name)
	if m == null:
		return
	var mi := MeshInstance3D.new()
	mi.mesh = m
	mi.position = pos
	mi.rotation_degrees.y = rot_y
	var mat: Material = MaterialFactory.get_material(mat_name)
	if mat == null and not mat_name.is_empty():
		mat = MaterialFactory.make_prop_material(mat_name)
	if mat != null:
		for si in range(m.get_surface_count()):
			mi.set_surface_override_material(si, mat)
	add_child(mi)


func _resolve_enemy_type(preferred: String, fallback: String) -> String:
	if ConfigDB.enemies.has(preferred):
		return preferred
	if not fallback.is_empty() and ConfigDB.enemies.has(fallback):
		return fallback
	return "roaming_zombie"


func _resolve_loot_table(preferred: String, fallback: String) -> String:
	if ConfigDB.loot_tables.has(preferred):
		return preferred
	if not fallback.is_empty() and ConfigDB.loot_tables.has(fallback):
		return fallback
	return "yellow_crate"


func _process(delta: float) -> void:
	if fog == null or not is_instance_valid(_player):
		return
	_fog_timer += delta
	var moved_far := _player.global_position.distance_squared_to(_last_fog_pos) > 0.25
	if _fog_timer >= 0.25 or moved_far:
		_fog_timer = 0.0
		_last_fog_pos = _player.global_position
		fog.reveal_near(_player.global_position, 8.5, nav_grid)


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
			WorldState.notify_progression_event("arena_wave", "police_station", 1)
			AudioHub.play_sfx("sounds_character_level_up", -3.0)
			EventBus.toast_requested.emit("Волна %d Арены ПУ пройдена! Награда: %s" % [_arena_wave, str(ConfigDB.get_item(reward_id).get("name", reward_id))])

	if _exiting_to_map or not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD:
		return
	var p := _player.global_position
	if absf(p.x) >= _exit_half_x or absf(p.z) >= _exit_half_z:
		_exiting_to_map = true
		request_exit_to_map.emit()
