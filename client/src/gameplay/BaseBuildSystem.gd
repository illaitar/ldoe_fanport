class_name BaseBuildSystem
extends Node3D
## Authentic Home Base 2m grid using real APK Home_Structures 3D meshes (Floor_01..03, Wall_01..03,
## Wall_Door_01..02, Door_01..02), home_structures_n normal map, and auto-swinging proximity doors (1.85m/2.35m).

const TILE_SIZE: float = 2.0
const DOOR_OPEN_DIST: float = 1.85
const DOOR_CLOSE_DIST: float = 2.35
const DOOR_SWING_DEG: float = 88.0
const DOOR_SWING_SPEED_DEG: float = 340.0

var _struct_mat: Material = null
var _doors: Array[Dictionary] = []
var _grid_overlay: Node3D = null
var build_mode: bool = false
var selected_tool: String = "floor"


func _ready() -> void:
	name = "BaseBuildGrid"
	var sm := ShaderMaterial.new()
	sm.shader = load("res://shaders/ldoe_vertexlit_twosided.gdshader") as Shader
	var rec := AssetRegistry.get_texture_record("Home_Structures")
	if not rec.is_empty():
		sm.set_shader_parameter("main_tex", rec["tex"])
		sm.set_shader_parameter("flip_v", 0.0 if bool(rec.get("v_flip", true)) else 1.0)
	_struct_mat = sm
	_build_grid_overlay()
	rebuild_all()


func set_build_mode(active: bool) -> void:
	build_mode = active
	if _grid_overlay != null:
		_grid_overlay.visible = active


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
	for i in range(-5, 6):
		var v := float(i) * TILE_SIZE
		im.surface_add_vertex(Vector3(v, 0.06, -10.0))
		im.surface_add_vertex(Vector3(v, 0.06, 10.0))
		im.surface_add_vertex(Vector3(-10.0, 0.06, v))
		im.surface_add_vertex(Vector3(10.0, 0.06, v))
	im.surface_end()
	_grid_overlay.add_child(mi)
	add_child(_grid_overlay)


func rebuild_all() -> void:
	for ch in get_children():
		if ch != _grid_overlay:
			ch.queue_free()
	_doors.clear()
	if WorldState.home_tiles.is_empty():
		for gx in range(-2, 2):
			for gz in range(-2, 2):
				var entry := {"floor": 1}
				if gz == -2:
					entry["wall_n"] = 1
				if gz == 1:
					entry["wall_s"] = 20 if gx == 0 else 1 # framed doorway (20) on south center
				if gx == -2:
					entry["wall_w"] = 1
				if gx == 1:
					entry["wall_e"] = 1
				WorldState.home_tiles["%d,%d" % [gx, gz]] = entry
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
		# Authentic LDoE smart demolish: remove wall/door/window on nearest edge first, floor last, with partial refund!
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
			if inv.count_item("pine_plank") >= 3: inv.remove_item("pine_plank", 3)
			else: inv.remove_item("wood_log", 5)
		elif flv == 2:
			if inv.count_item("stone") < 6:
				EventBus.toast_requested.emit("Ур.3 (Камень): нужно 6 Известняка")
				return false
			inv.remove_item("stone", 6)
		else:
			if inv.count_item("steel_plate") < 4 and inv.count_item("steel_bar") < 5:
				EventBus.toast_requested.emit("Ур.4 (Сталь): нужно 4 Стальных пластины или 5 Стальных слитков")
				return false
			if inv.count_item("steel_plate") >= 4: inv.remove_item("steel_plate", 4)
			else: inv.remove_item("steel_bar", 5)
		td["floor"] = flv + 1
		for sk in ["wall_n", "wall_s", "wall_w", "wall_e"]:
			var wv := int(td.get(sk, 0))
			if wv in [1, 2, 3]:
				td[sk] = mini(4, wv + 1)
			elif wv == 20:
				td[sk] = 21 # Upgraded Lv.2+ door!
		WorldState.home_tiles[key] = td
		rebuild_all()
		AudioHub.play_sfx("sounds_builder_landing", -1.5)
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
		td[side_key] = 10 # 10 = window!
	elif kind == "door":
		td["floor"] = maxi(1, int(td.get("floor", 0)))
		td[side_key] = 20 # 20 = door!
	WorldState.home_tiles[key] = td
	rebuild_all()
	AudioHub.play_sfx("sounds_builder_landing", -2.0)
	return true


func _spawn_apk_mesh(parent: Node3D, mesh_name: String, pos: Vector3, rot_y_deg: float, sc: Vector3 = Vector3.ONE) -> MeshInstance3D:
	var m := AssetRegistry.get_mesh(mesh_name)
	if m == null:
		return null
	var mi := MeshInstance3D.new()
	mi.mesh = m
	mi.position = pos
	mi.rotation_degrees = Vector3(0.0, rot_y_deg, 0.0)
	mi.scale = sc
	for si in range(m.get_surface_count()):
		mi.set_surface_override_material(si, _struct_mat)
	parent.add_child(mi)
	return mi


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
		var fmesh := "Floor_0%d" % flv
		var fsc := 0.91 if flv == 1 else (0.93 if flv == 2 else 0.95)
		if _spawn_apk_mesh(root, fmesh, Vector3.ZERO, 0.0, Vector3(fsc, 1.0, fsc)) == null:
			var fb := MeshInstance3D.new()
			var bm := BoxMesh.new(); bm.size = Vector3(TILE_SIZE - 0.02, 0.10, TILE_SIZE - 0.02)
			fb.mesh = bm; fb.position.y = 0.05; fb.material_override = _struct_mat
			root.add_child(fb)

	for pair in [
		# LDoE Home_Structures walls only model their full plank facade on -Z; orient all edges toward isometric (+X,+Z) camera!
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
		if (pair[0] == "wall_s" and wlv == 2) or wlv in [20, 21]:
			_spawn_home_door(root, wpos, ry, 2 if wlv == 21 else 1)
		elif wlv == 10:
			_spawn_apk_mesh(root, "Wall_Window_01", wpos + Vector3(0.0, 0.0, 0.0), ry, Vector3(0.88, 1.0, 1.0))
			var sbw := StaticBody3D.new()
			sbw.collision_layer = 1
			sbw.position = wpos + Vector3(0.0, 1.25, 0.0)
			sbw.rotation_degrees.y = ry
			var csw := CollisionShape3D.new()
			var bsw := BoxShape3D.new(); bsw.size = Vector3(TILE_SIZE, 2.5, 0.22)
			csw.shape = bsw
			sbw.add_child(csw)
			root.add_child(sbw)
		else:
			var wmesh := "Wall_0%d" % clampi(wlv, 1, 4)
			var wmi := _spawn_apk_mesh(root, wmesh, wpos, ry, Vector3(0.88, 1.0, 1.0))
			if wmi != null and wlv == 2:
				# Wall_02 mesh in APK has its 2.5m height along +Z; pitch upright -90 deg!
				wmi.rotation_degrees.x = -90.0
			var sb := StaticBody3D.new()
			sb.collision_layer = 1
			sb.position = wpos + Vector3(0.0, 1.25, 0.0)
			sb.rotation_degrees.y = ry
			var cs := CollisionShape3D.new()
			var bs := BoxShape3D.new(); bs.size = Vector3(TILE_SIZE, 2.5, 0.22)
			cs.shape = bs
			sb.add_child(cs)
			root.add_child(sb)


func _spawn_home_door(parent: Node3D, pos: Vector3, rot_y_deg: float, tier: int = 1) -> void:
	var holder := Node3D.new()
	holder.position = pos
	holder.rotation_degrees.y = rot_y_deg
	parent.add_child(holder)

	# Authentic APK Wall_Doorway_01/02 frame seated flush onto the floor + hinged Door_01/02!
	var frame_mesh := "Wall_Doorway_02" if (tier >= 2 and AssetRegistry.get_mesh("Wall_Doorway_02") != null) else "Wall_Doorway_01"
	var leaf_mesh := "Door_02" if (tier >= 2 and AssetRegistry.get_mesh("Door_02") != null) else "Door_01"
	_spawn_apk_mesh(holder, frame_mesh, Vector3.ZERO, 0.0, Vector3(0.88, 1.0, 1.0))
	var open_half := 0.43 * 0.88
	var pivot := Node3D.new()
	pivot.position = Vector3(-open_half, 0.04 if leaf_mesh == "Door_02" else 0.99, 0.0)
	holder.add_child(pivot)
	var leaf_sx := (open_half * 2.0) / 0.858
	_spawn_apk_mesh(pivot, leaf_mesh, Vector3.ZERO, 0.0, Vector3(leaf_sx, 1.0, 1.0))

	# Left & right door jamb static colliders + toggleable center leaf blocker
	var jamb_w := maxf(0.18, TILE_SIZE * 0.5 - open_half)
	var jamb_x := open_half + jamb_w * 0.5
	var jamb_sb := StaticBody3D.new()
	jamb_sb.collision_layer = 1
	for jx in [-jamb_x, jamb_x]:
		var jcs := CollisionShape3D.new()
		var jbs := BoxShape3D.new(); jbs.size = Vector3(jamb_w, 2.45, 0.20)
		jcs.shape = jbs
		jcs.position = Vector3(jx, 1.225, 0.0)
		jamb_sb.add_child(jcs)
	holder.add_child(jamb_sb)

	var sb := StaticBody3D.new()
	sb.collision_layer = 2
	sb.position = Vector3(0.0, 1.225, 0.0)
	var cs := CollisionShape3D.new()
	var bs := BoxShape3D.new(); bs.size = Vector3(open_half * 2.0, 2.45, 0.18)
	cs.shape = bs
	sb.add_child(cs)
	holder.add_child(sb)

	_doors.append({"holder": holder, "pivot": pivot, "blocker": cs, "open": false, "cur_deg": 0.0, "target_deg": 0.0})


func _process(delta: float) -> void:
	if _doors.is_empty():
		return
	var player := get_tree().get_root().find_child("Player", true, false) as Node3D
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
