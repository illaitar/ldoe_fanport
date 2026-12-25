class_name BaseBuildSystem
extends Node3D
## Authentic 1-to-1 Home Base 2m grid built from compiled APK Home_Structures prefabs
## (Floor_01..04, Wall_01..04, Wall_Broken_01..04, Wall_Windows_01..03, Wall_Doorway_01..02 + hinged Door_01..02).

const TILE_SIZE: float = 2.0
const DOOR_OPEN_DIST: float = 1.85
const DOOR_CLOSE_DIST: float = 2.35
const DOOR_SWING_DEG: float = 88.0
const DOOR_SWING_SPEED_DEG: float = 340.0

var _doors: Array[Dictionary] = []
var _grid_overlay: Node3D = null
var _ghost_tile: MeshInstance3D = null
var build_mode: bool = false
var selected_tool: String = "floor"


static func build_authentic_starter_tiles() -> Dictionary:
	# Exact 1-to-1 Lv.1 Home Base Ruined House + Concrete Garage layout from APK 1.55.2
	# (verified against 41_inspect_house.png, 25_after_berries.png, and 33_back_home.png minimaps).
	# Wall codes: 1..4 = solid wall Lv.1..4; 10..13 = window Lv.1..3; 20..21 = door Lv.1..2; 101..104 = broken wall Lv.1..4.
	return {
		"-2,-4": {"floor": 2, "wall_w": 2, "wall_n": 2},
		"-1,-4": {"floor": 2, "wall_n": 2, "wall_e": 2},
		"-2,-3": {"floor": 2, "wall_w": 2},
		"-1,-3": {"floor": 2},
		"0,-3": {"floor": 2, "wall_n": 2, "wall_e": 2},
		"-2,-2": {"floor": 2, "wall_w": 2},
		"-1,-2": {"floor": 2},
		"0,-2": {"floor": 2, "wall_e": 2},
		"-2,-1": {"floor": 2, "wall_w": 2, "wall_s": 12},
		"0,-1": {"floor": 2, "wall_s": 102, "wall_e": 21},
		"1,-3": {"floor": 3, "wall_n": 3},
		"2,-3": {"floor": 3, "wall_n": 3, "wall_e": 3},
		"1,-2": {"floor": 3},
		"2,-2": {"floor": 3, "wall_e": 13},
		"1,-1": {"floor": 3},
		"2,-1": {"floor": 3, "wall_e": 103},
	}


func _ready() -> void:
	name = "BaseBuildGrid"
	_build_grid_overlay()
	rebuild_all()


func set_build_mode(active: bool) -> void:
	build_mode = active
	if _grid_overlay != null:
		_grid_overlay.visible = active
	if active:
		_sync_ghost_to_player()


func update_ghost(world_pos: Vector3) -> void:
	if _ghost_tile == null:
		return
	var gx := int(floor(world_pos.x / TILE_SIZE))
	var gz := int(floor(world_pos.z / TILE_SIZE))
	_ghost_tile.position = Vector3((float(gx) + 0.5) * TILE_SIZE, 0.11, (float(gz) + 0.5) * TILE_SIZE)


func _sync_ghost_to_player() -> void:
	if not build_mode or _ghost_tile == null:
		return
	var p := get_tree().get_first_node_in_group("player") as Node3D
	if p != null:
		update_ghost(p.global_position)


func _build_grid_overlay() -> void:
	_grid_overlay = Node3D.new()
	_grid_overlay.name = "BuildGridOverlay"
	_grid_overlay.visible = false
	var im := ImmediateMesh.new()
	var mi := MeshInstance3D.new()
	mi.mesh = im
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	mat.albedo_color = Color(0.28, 0.92, 0.78, 0.45)
	mi.material_override = mat
	im.surface_begin(Mesh.PRIMITIVE_LINES)
	for i in range(-6, 7):
		var v := float(i) * TILE_SIZE
		im.surface_add_vertex(Vector3(v, 0.08, -12.0))
		im.surface_add_vertex(Vector3(v, 0.08, 12.0))
		im.surface_add_vertex(Vector3(-12.0, 0.08, v))
		im.surface_add_vertex(Vector3(12.0, 0.08, v))
	im.surface_end()
	_grid_overlay.add_child(mi)

	# Glowing 2m x 2m placement ghost tile preview on the active target grid cell!
	_ghost_tile = MeshInstance3D.new()
	_ghost_tile.name = "BuildPlacementGhost"
	var pm := PlaneMesh.new()
	pm.size = Vector2(TILE_SIZE - 0.08, TILE_SIZE - 0.08)
	_ghost_tile.mesh = pm
	var gmat := StandardMaterial3D.new()
	gmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	gmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	gmat.cull_mode = BaseMaterial3D.CULL_DISABLED
	gmat.albedo_color = Color(0.22, 0.96, 0.72, 0.48)
	_ghost_tile.material_override = gmat
	_ghost_tile.position = Vector3(1.0, 0.11, 11.0)
	_grid_overlay.add_child(_ghost_tile)

	var rim_im := ImmediateMesh.new()
	var rim_mi := MeshInstance3D.new()
	rim_mi.mesh = rim_im
	var rmat := StandardMaterial3D.new()
	rmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	rmat.albedo_color = Color(0.45, 1.0, 0.85, 1.0)
	rim_mi.material_override = rmat
	var h := (TILE_SIZE - 0.06) * 0.5
	rim_im.surface_begin(Mesh.PRIMITIVE_LINE_STRIP)
	rim_im.surface_add_vertex(Vector3(-h, 0.02, -h))
	rim_im.surface_add_vertex(Vector3(h, 0.02, -h))
	rim_im.surface_add_vertex(Vector3(h, 0.02, h))
	rim_im.surface_add_vertex(Vector3(-h, 0.02, h))
	rim_im.surface_add_vertex(Vector3(-h, 0.02, -h))
	rim_im.surface_end()
	_ghost_tile.add_child(rim_mi)

	add_child(_grid_overlay)


func rebuild_all() -> void:
	for ch in get_children():
		if ch != _grid_overlay:
			ch.queue_free()
	_doors.clear()
	if WorldState.home_tiles.is_empty():
		WorldState.home_tiles = build_authentic_starter_tiles()
	for key in WorldState.home_tiles.keys():
		_spawn_tile(str(key), WorldState.home_tiles[key] as Dictionary)


func place_piece(world_pos: Vector3, kind: String, inv: InventoryComp) -> bool:
	var gx := int(floor(world_pos.x / TILE_SIZE))
	var gz := int(floor(world_pos.z / TILE_SIZE))
	var key := "%d,%d" % [gx, gz]
	var td: Dictionary = (WorldState.home_tiles.get(key, {}) as Dictionary).duplicate(true)
	var lx := world_pos.x - (float(gx) + 0.5) * TILE_SIZE
	var lz := world_pos.z - (float(gz) + 0.5) * TILE_SIZE
	var side_key := ("wall_e" if lx >= 0.0 else "wall_w") if absf(lx) >= absf(lz) else ("wall_s" if lz >= 0.0 else "wall_n")

	if kind == "demolish":
		if td.is_empty():
			EventBus.toast_requested.emit("Здесь нечего сносить")
			return false
		var wall_val := int(td.get(side_key, 0))
		if wall_val > 0:
			td.erase(side_key)
			WorldState.home_tiles[key] = td
			inv.add_item("wood_log", 1)
			rebuild_all()
			AudioHub.play_sfx("sounds_builder_destroy", -2.0)
			EventBus.toast_requested.emit("Стена снесена (+1 бревно)")
			return true
		var any_wall := ""
		for sk in ["wall_n", "wall_s", "wall_w", "wall_e"]:
			if int(td.get(sk, 0)) > 0:
				any_wall = sk
				break
		if not any_wall.is_empty():
			td.erase(any_wall)
			WorldState.home_tiles[key] = td
			inv.add_item("wood_log", 1)
			rebuild_all()
			AudioHub.play_sfx("sounds_builder_destroy", -2.0)
			EventBus.toast_requested.emit("Стена снесена (+1 бревно)")
			return true
		WorldState.home_tiles.erase(key)
		inv.add_item("wood_log", 1)
		rebuild_all()
		AudioHub.play_sfx("sounds_builder_destroy", -2.0)
		EventBus.toast_requested.emit("Пол снесён (+1 бревно)")
		return true

	if kind == "upgrade":
		var flv := int(td.get("floor", 0))
		if flv <= 0:
			EventBus.toast_requested.emit("Сначала постройте пол")
			return false
		if flv >= 4:
			EventBus.toast_requested.emit("Максимальный уровень (4 — Сталь)")
			return false
		if flv == 1:
			if inv.count_item("pine_plank") < 3 and inv.count_item("wood_log") < 5:
				EventBus.toast_requested.emit("Ур.2: нужно 3 Доски или 5 Брёвен")
				return false
			if inv.count_item("pine_plank") >= 3:
				inv.remove_item("pine_plank", 3)
			else:
				inv.remove_item("wood_log", 5)
		elif flv == 2:
			if inv.count_item("stone") < 6:
				EventBus.toast_requested.emit("Ур.3 (Камень): нужно 6 Известняка")
				return false
			inv.remove_item("stone", 6)
		else:
			if inv.count_item("steel_plate") < 4 and inv.count_item("steel_bar") < 5:
				EventBus.toast_requested.emit("Ур.4 (Сталь): нужно 4 Стальных пластины или 5 Стальных слитков")
				return false
			if inv.count_item("steel_plate") >= 4:
				inv.remove_item("steel_plate", 4)
			else:
				inv.remove_item("steel_bar", 5)
		td["floor"] = flv + 1
		for sk in ["wall_n", "wall_s", "wall_w", "wall_e"]:
			var wv := int(td.get(sk, 0))
			if wv in [1, 2, 3]:
				td[sk] = mini(4, wv + 1)
			elif wv >= 101 and wv <= 104:
				td[sk] = mini(4, wv - 100)
			elif wv in [10, 11, 12]:
				td[sk] = mini(13, (12 if wv <= 11 else wv + 1))
			elif wv == 20:
				td[sk] = 21
		WorldState.home_tiles[key] = td
		rebuild_all()
		WorldState.notify_progression_event("build", "upgrade", 1)
		AudioHub.play_sfx("audio_sounds_builder_landing", -1.5)
		EventBus.toast_requested.emit("Улучшено до уровня %d!" % (flv + 1))
		return true

	var cost_cnt := 1 if kind == "floor" else 2
	if inv.count_item("wood_log") < cost_cnt:
		EventBus.toast_requested.emit("Нужно %d сосновых брёвен" % cost_cnt)
		return false
	inv.remove_item("wood_log", cost_cnt)
	if kind == "floor":
		td["floor"] = maxi(1, int(td.get("floor", 0)))
	elif kind == "wall":
		td["floor"] = maxi(1, int(td.get("floor", 0)))
		td[side_key] = 1
	elif kind == "window":
		td["floor"] = maxi(1, int(td.get("floor", 0)))
		td[side_key] = 11
	elif kind == "door":
		td["floor"] = maxi(1, int(td.get("floor", 0)))
		td[side_key] = 20
	WorldState.home_tiles[key] = td
	rebuild_all()
	WorldState.notify_progression_event("build", kind, 1)
	AudioHub.play_sfx("audio_sounds_builder_landing", -2.0)
	return true


func _spawn_prefab_piece(parent: Node3D, prefab_id: String, pos: Vector3, rot_y_deg: float, sc: Vector3 = Vector3.ONE, cast_shadows: bool = true) -> Node3D:
	var n := RigBuilder.build_prefab(prefab_id, cast_shadows)
	if n.get_child_count() == 0:
		n.queue_free()
		return null
	n.position = pos
	n.rotation_degrees = Vector3(0.0, rot_y_deg, 0.0)
	n.scale = sc
	parent.add_child(n)
	return n


func _spawn_tile(key: String, td: Dictionary) -> void:
	var parts := key.split(",")
	if parts.size() != 2:
		return
	var cx := (int(parts[0]) + 0.5) * TILE_SIZE
	var cz := (int(parts[1]) + 0.5) * TILE_SIZE
	var root := Node3D.new()
	root.position = Vector3(cx, 0.0, cz)
	add_child(root)

	var flv := clampi(int(td.get("floor", 0)), 0, 4)
	if flv > 0:
		var fpref := "home_floor_0%d" % flv
		var fsc := 0.92 if flv <= 2 else 0.96
		if _spawn_prefab_piece(root, fpref, Vector3.ZERO, 0.0, Vector3(fsc, 1.0, fsc), false) == null:
			var fb := MeshInstance3D.new()
			var bm := BoxMesh.new()
			bm.size = Vector3(TILE_SIZE - 0.02, 0.14, TILE_SIZE - 0.02)
			fb.mesh = bm
			fb.position.y = 0.07
			root.add_child(fb)

	for pair in [
		# LDoE Home_Structures walls model their full plank/stone facade on one side; orient all edges toward isometric (+X,+Z) camera!
		["wall_n", Vector3(0.0, 0.0, -TILE_SIZE * 0.5), 180.0],
		["wall_s", Vector3(0.0, 0.0, TILE_SIZE * 0.5), 180.0],
		["wall_w", Vector3(-TILE_SIZE * 0.5, 0.0, 0.0), -90.0],
		["wall_e", Vector3(TILE_SIZE * 0.5, 0.0, 0.0), -90.0],
	]:
		var wlv := int(td.get(pair[0], 0))
		if wlv <= 0:
			continue
		var wpos := pair[1] as Vector3
		var ry := float(pair[2])
		if wlv in [20, 21]:
			_spawn_home_door(root, wpos, ry, 2 if wlv == 21 else 1)
		elif wlv >= 101 and wlv <= 104:
			# Broken wall rubble (MeshBroken): visually authentic, walk-through with no solid blocker.
			var blv := clampi(wlv - 100, 1, 4)
			_spawn_prefab_piece(root, "home_wall_0%d_broken" % blv, wpos, ry, Vector3(0.95, 1.0, 1.0), true)
		elif wlv >= 10 and wlv <= 13:
			var win_lv := clampi(wlv - 10 if wlv >= 11 else 1, 1, 3)
			_spawn_prefab_piece(root, "home_window_0%d" % win_lv, wpos, ry, Vector3(0.96, 1.0, 1.0), true)
			_add_wall_collider(root, wpos, ry, false)
		else:
			var slv := clampi(wlv, 1, 4)
			_spawn_prefab_piece(root, "home_wall_0%d" % slv, wpos, ry, Vector3(0.96, 1.0, 1.0), true)
			_add_wall_collider(root, wpos, ry, true)


func _add_wall_collider(parent: Node3D, wpos: Vector3, rot_y_deg: float, solid_shadow_caster: bool = false) -> void:
	var sb := StaticBody3D.new()
	sb.collision_layer = 1
	sb.collision_mask = 0
	sb.position = wpos + Vector3(0.0, 1.25, 0.0)
	sb.rotation_degrees.y = rot_y_deg
	var cs := CollisionShape3D.new()
	var bs := BoxShape3D.new()
	bs.size = Vector3(TILE_SIZE, 2.5, 0.24)
	cs.shape = bs
	sb.add_child(cs)
	if solid_shadow_caster:
		# Authentic Unity wall ShadowCaster core: invisible to camera, eliminates plank-gap dotted shadow aliasing!
		var sc_mi := MeshInstance3D.new()
		sc_mi.name = "WallShadowCaster"
		var sbm := BoxMesh.new()
		sbm.size = Vector3(TILE_SIZE - 0.02, 2.48, 0.14)
		sc_mi.mesh = sbm
		sc_mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_SHADOWS_ONLY
		sb.add_child(sc_mi)
	parent.add_child(sb)


func _spawn_home_door(parent: Node3D, pos: Vector3, rot_y_deg: float, tier: int = 1) -> void:
	var holder := Node3D.new()
	holder.position = pos
	holder.rotation_degrees.y = rot_y_deg
	parent.add_child(holder)

	var d_lv := 2 if tier >= 2 else 1
	_spawn_prefab_piece(holder, "home_doorway_0%d" % d_lv, Vector3.ZERO, 0.0, Vector3(0.96, 1.0, 1.0), true)

	var hinge_x := -0.428 * 0.96
	var hinge_y := 1.15 if d_lv == 2 else 0.97
	var hinge_z := 0.028 if d_lv == 2 else 0.0
	var pivot := Node3D.new()
	pivot.position = Vector3(hinge_x, hinge_y, hinge_z)
	holder.add_child(pivot)
	_spawn_prefab_piece(pivot, "home_door_0%d" % d_lv, Vector3.ZERO, 0.0, Vector3(0.96, 1.0, 1.0), true)

	var open_half := 0.43 * 0.96
	var jamb_w := maxf(0.18, TILE_SIZE * 0.5 - open_half)
	var jamb_x := open_half + jamb_w * 0.5
	var jamb_sb := StaticBody3D.new()
	jamb_sb.collision_layer = 1
	jamb_sb.collision_mask = 0
	for jx in [-jamb_x, jamb_x]:
		var jcs := CollisionShape3D.new()
		var jbs := BoxShape3D.new()
		jbs.size = Vector3(jamb_w, 2.45, 0.22)
		jcs.shape = jbs
		jcs.position = Vector3(jx, 1.225, 0.0)
		jamb_sb.add_child(jcs)
		var jsc := MeshInstance3D.new()
		var jbm := BoxMesh.new()
		jbm.size = Vector3(jamb_w + 0.04, 2.46, 0.14)
		jsc.mesh = jbm
		jsc.position = Vector3(jx, 1.23, 0.0)
		jsc.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_SHADOWS_ONLY
		jamb_sb.add_child(jsc)
	holder.add_child(jamb_sb)

	var dsc := MeshInstance3D.new()
	var dbm := BoxMesh.new()
	dbm.size = Vector3(open_half * 2.0 + 0.04, 2.24, 0.10)
	dsc.mesh = dbm
	dsc.position = Vector3(open_half, 0.14, 0.0)
	dsc.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_SHADOWS_ONLY
	pivot.add_child(dsc)

	var sb := StaticBody3D.new()
	sb.collision_layer = 2
	sb.collision_mask = 0
	sb.position = Vector3(0.0, 1.225, 0.0)
	var cs := CollisionShape3D.new()
	var bs := BoxShape3D.new()
	bs.size = Vector3(open_half * 2.0, 2.45, 0.18)
	cs.shape = bs
	sb.add_child(cs)
	holder.add_child(sb)

	_doors.append({"holder": holder, "pivot": pivot, "blocker": cs, "open": false, "cur_deg": 0.0, "target_deg": 0.0})


func _process(delta: float) -> void:
	var player := get_tree().get_root().find_child("Player", true, false) as Node3D
	if build_mode and player != null:
		update_ghost(player.global_position)
	if _doors.is_empty():
		return
	for d in _doors:
		var holder := d["holder"] as Node3D
		var pivot := d["pivot"] as Node3D
		var blocker := d["blocker"] as CollisionShape3D
		if not is_instance_valid(holder) or not is_instance_valid(pivot):
			continue
		var is_open := bool(d["open"])
		var target_deg := float(d["target_deg"])
		if is_instance_valid(player):
			var diff := player.global_position - holder.global_position
			var dist_xz := Vector2(diff.x, diff.z).length()
			if not is_open and dist_xz <= DOOR_OPEN_DIST:
				var normal := holder.global_transform.basis.z
				var sign_s := 1.0 if diff.dot(normal) >= 0.0 else -1.0
				target_deg = sign_s * DOOR_SWING_DEG
				is_open = true
				AudioHub.play_sfx("sounds_hydraulic_door", -7.0)
			elif is_open and dist_xz >= DOOR_CLOSE_DIST:
				target_deg = 0.0
				is_open = false
		d["open"] = is_open
		d["target_deg"] = target_deg
		var cur := move_toward(float(d["cur_deg"]), target_deg, DOOR_SWING_SPEED_DEG * delta)
		d["cur_deg"] = cur
		pivot.rotation_degrees.y = cur
		if is_instance_valid(blocker):
			blocker.disabled = is_open or absf(cur) > 22.0
