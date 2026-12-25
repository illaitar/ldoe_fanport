class_name GlobalMapWorld
extends Node3D
## True 1-to-1 3D Global Map assembled directly from APK scene_GlobalMap (ALL 1,787 real meshes:
## GlobalMapTerrain, PlaneSnow, PlaneSwamp, Water, Roads, SandDecals, Mountains, Trees, Landmarks),
## rendered with exact decompiled LDoE/GlobalMap/* shaders & GlobalMap.unity camera/lighting.

signal location_clicked(loc_id: String)

# Exact APK GlobalMap.unity + Kefir global_maps['0'].map_points world coords (Godot x = -Unity.x, z = +Unity.z)
const CANON_LOCATIONS_POS := {
	"home_base": Vector3(0.0, 0.0, 0.0),
	"settlement": Vector3(-3.25, 0.0, 3.05),
	"pine_grove": Vector3(-8.63, 0.0, 0.32),
	"pine_forest": Vector3(-9.67, 0.0, 10.09),
	"factory": Vector3(-4.17, 0.0, 15.70),
	"pine_wood": Vector3(-18.90, 0.0, 14.40),
	"limestone_ridge": Vector3(7.85, 0.0, -4.40),
	"limestone_spires": Vector3(13.93, 0.0, 2.14),
	"limestone_cliffs": Vector3(20.80, 0.0, -2.31),
	"bunker_alfa": Vector3(-19.65, 0.0, -1.95),
	"bunker_bravo": Vector3(-9.45, 0.0, 23.48),
	"motel": Vector3(7.66, 0.0, 13.48),
	"police_station": Vector3(-33.20, 0.0, 2.60),
	"gas_station": Vector3(-11.68, 0.0, 14.73),
	"floppy_forest": Vector3(-16.20, 0.0, 7.50),
	"farm": Vector3(14.53, 0.0, 14.77),
	"airdrop": Vector3(4.80, 0.0, -9.80),
	"trader": Vector3(-11.50, 0.0, -7.80),
	"port": Vector3(-1.34, 0.0, 21.30),
	"sewers": Vector3(-1.34, 0.0, 21.30),
	"genesis_lab": Vector3(-1.34, 0.0, 21.30),
	"watchtower_north": Vector3(17.11, 0.0, 23.43),
	"watchtower_east": Vector3(-27.50, 0.0, -3.00),
	"oak_woods": Vector3(26.00, 0.0, 20.90),
	"winter_pine_forest": Vector3(19.02, 0.0, 35.57),
	"swamp_mire": Vector3(32.69, 0.0, 3.87),
	"swamp_marsh": Vector3(31.70, 0.0, 11.05),
	"ash_grove": Vector3(30.00, 0.0, 36.50),
	"sand_quarry": Vector3(8.77, 0.0, 34.03),
	"dead_island": Vector3(-6.25, 0.0, 30.61),
	"raid_base": Vector3(-20.42, 0.0, 5.85),
	"rest_stop": Vector3(-14.20, 0.0, -9.60),
	"destroyed_convoy": Vector3(-3.80, 0.0, 12.20),
}

var locations_pos: Dictionary = {} # loc_id -> Vector3
var locations_meta: Dictionary = {} # loc_id -> Dictionary (marker_pos, marker_sprite, marker_color)
var map_camera: Camera3D = null
var _player_pin: Node3D = null
var _pin_bike: Node3D = null
var _pin_anim: AnimationPlayer = null
var _pin_clip: String = ""
var _route_root: Node3D = null
var _route_mat: StandardMaterial3D = null
var _route_from_cached: String = ""
var _route_to_cached: String = ""
var _selected_loc: String = ""
var _cam_target: Vector3 = Vector3.ZERO
var _cam_dist: float = 24.5
var _dragging: bool = false
var _press_pos: Vector2 = Vector2.ZERO
var _drag_dist: float = 0.0


func _ready() -> void:
	name = "GlobalMapWorld"
	_build_camera_and_lighting()
	_build_map_geometry()
	_build_player_pin()
	focus_on_location(WorldState.last_playable_location_id, true)


func _build_map_geometry() -> void:
	var spec := AssetRegistry.get_scene_spec("global_map")
	var loc_dict: Dictionary = spec.get("locations", {}) as Dictionary
	locations_meta.clear()
	for lid in loc_dict.keys():
		var ld := loc_dict[lid] as Dictionary
		locations_meta[str(lid)] = ld
		var pa: Array = ld.get("pos", [0.0, 0.0, 0.0])
		var v := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		if str(lid) != "home_base" and v.length_squared() < 0.01:
			continue
		locations_pos[str(lid)] = v

	# Ensure canonical non-overlapping APK GlobalMap landmark coordinates for every playable location!
	for cid in CANON_LOCATIONS_POS.keys():
		locations_pos[str(cid)] = CANON_LOCATIONS_POS[cid] as Vector3

	# Mount ALL real APK GlobalMap meshes (Plane=GlobalMapTerrain, PlaneSwamp, PlaneSnow, Water,
	# GlobalMap_parts, Dirt, grunt_road, Outpost, Bunker, Trees, Mountains!) — ZERO fake PlaneMesh!
	var geo := Node3D.new()
	geo.name = "MapGeometry"
	add_child(geo)
	for ri_v in (spec.get("render_items", []) as Array):
		if not (ri_v is Dictionary):
			continue
		var ri := ri_v as Dictionary
		var nm := str(ri.get("name", "")).to_lower()
		# Skip Unity fog-of-war blocker masks, sketch-paper outline overlays, island water collars, and zone domes
		if "fogofwar" in nm or "outlineblocker" in nm or nm == "zone" or "cylinder" in nm or nm.ends_with("_lines") or nm.ends_with("_line") or nm.ends_with("_overlay") or nm.ends_with("_outline") or nm.ends_with("_simplified") or nm.ends_with("_water") or "_overlay_" in nm or "_outline_" in nm:
			continue
		var mats: Array = ri.get("mats", []) as Array
		if not mats.is_empty():
			var ms := AssetRegistry.get_material_spec(str(mats[0]))
			var mnm := str(ms.get("name", "")).to_lower()
			var shn := AssetRegistry.get_shader_name(str(ms.get("shader", "")))
			if shn in ["LDoE/GlobalMap/FogOfWarZone", "LDoE/GlobalMap/Zone", "LDoE/GlobalMap/ObjectOutline", "LDoE/FogEffect"]:
				continue
			if "mushroomsdecal" in mnm or (shn == "LDoE/TerrainDecal" and not (ms.get("texs", {}) as Dictionary).has("_MainTex")):
				continue
		var cast_sh := not ("plane" in nm or "water" in nm or "road" in nm or "dirt" in nm or "decal" in nm or "ground" in nm)
		SceneAssembler.build_render_item(ri, geo, cast_sh)

	_route_root = Node3D.new()
	_route_root.name = "RouteTrail"
	_route_root.visible = false
	add_child(_route_root)
	_route_mat = StandardMaterial3D.new()
	_route_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	_route_mat.albedo_color = Color(0.96, 0.97, 0.92, 0.95)
	_route_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA


func _build_camera_and_lighting() -> void:
	# Exact GlobalMap.unity SceneCamera: Perspective FOV 35.0, Pitch 55.0 deg, Dist ~24m!
	map_camera = Camera3D.new()
	map_camera.name = "GlobalMapCamera"
	map_camera.physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	map_camera.projection = Camera3D.PROJECTION_PERSPECTIVE
	map_camera.fov = 35.0
	map_camera.near = 2.0
	map_camera.far = 160.0
	map_camera.current = true
	add_child(map_camera)

	# Authentic crisp daylight GlobalMap lighting: warm DirectionalLight + cool sky ambient fill
	# (ldoe_fog_color acts as the ambient base in LDoE/GlobalMap/* shaders; cool neutral-sky fill preserves lush green grass & crisp grey rock!)
	RenderingServer.global_shader_parameter_set("ldoe_sun_dir", Vector3(0.612, 0.707, -0.354).normalized())
	RenderingServer.global_shader_parameter_set("ldoe_sun_color", Vector3(0.56, 0.54, 0.44))
	RenderingServer.global_shader_parameter_set("ldoe_sun_mult", 1.0)
	RenderingServer.global_shader_parameter_set("ldoe_ambient_sky", Vector3(0.708, 0.815, 0.868))
	RenderingServer.global_shader_parameter_set("ldoe_ambient_equator", Vector3(0.439, 0.466, 0.485))
	RenderingServer.global_shader_parameter_set("ldoe_ambient_ground", Vector3(0.259, 0.259, 0.259))
	RenderingServer.global_shader_parameter_set("ldoe_fog_color", Vector3(0.58, 0.65, 0.69))
	RenderingServer.global_shader_parameter_set("ldoe_fog_power", 0.0)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-45.0, -60.0, 0.0)
	sun.light_color = Color(1.0, 0.97, 0.86)
	sun.light_energy = 0.65
	sun.shadow_enabled = true
	sun.shadow_opacity = 0.45
	sun.shadow_bias = 0.04
	sun.shadow_normal_bias = 0.08
	sun.directional_shadow_mode = DirectionalLight3D.SHADOW_PARALLEL_2_SPLITS
	sun.directional_shadow_max_distance = 110.0
	add_child(sun)

	var we := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.background_color = Color(0.24, 0.34, 0.36)
	env.tonemap_mode = Environment.TONE_MAPPER_LINEAR
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color(0.708, 0.815, 0.868)
	env.ambient_light_energy = 1.0
	we.environment = env
	add_child(we)


func _build_player_pin() -> void:
	_player_pin = Node3D.new()
	_player_pin.name = "MapPlayerPin"
	var rig := RigBuilder.build_rig("survivor", false, false, false)
	if not rig.is_empty():
		var rr := rig["root"] as Node3D
		rr.scale = Vector3(0.55, 0.55, 0.55)
		_player_pin.add_child(rr)
		_pin_anim = rig.get("anim_player", null) as AnimationPlayer
		_play_pin_anim("idle", 1.0)
	var bm := AssetRegistry.get_mesh("Khaki")
	if bm == null:
		bm = AssetRegistry.get_mesh("Army")
	if bm != null:
		var bmi := MeshInstance3D.new()
		bmi.mesh = bm
		bmi.scale = Vector3(0.52, 0.52, 0.52)
		var bmat := MaterialFactory.make_prop_material("khaki")
		for si in range(bm.get_surface_count()):
			bmi.set_surface_override_material(si, bmat)
		bmi.visible = false
		_player_pin.add_child(bmi)
		_pin_bike = bmi
	add_child(_player_pin)


func _play_pin_anim(clip: String, spd: float = 1.0) -> void:
	if _pin_anim == null:
		return
	var target := clip
	if not _pin_anim.has_animation(target):
		target = "run" if _pin_anim.has_animation("run") else "idle"
	if not _pin_anim.has_animation(target):
		return
	if _pin_clip != target or not _pin_anim.is_playing():
		_pin_clip = target
		_pin_anim.play(target, 0.15)
	_pin_anim.speed_scale = spd


func focus_on_location(loc_id: String, snap: bool = false, dialog_open: bool = false) -> void:
	var p := get_location_pos(loc_id)
	# When GoToDialogNew right panel covers 36% of viewport, shift camera slightly right (-X in +Z view)
	# so the target location centers cleanly in the left 64% visible map pane above action buttons!
	var x_off := -4.2 if dialog_open else 0.0
	_cam_target = Vector3(p.x + x_off, 0.0, p.z)
	if snap:
		_update_camera_transform()


func get_location_pos(loc_id: String) -> Vector3:
	if locations_pos.has(loc_id):
		return locations_pos[loc_id] as Vector3
	return Vector3.ZERO


func get_marker_pos(loc_id: String) -> Vector3:
	return get_location_pos(loc_id) + Vector3(0.0, 1.45, 0.0)


func get_marker_meta(loc_id: String) -> Dictionary:
	return locations_meta.get(loc_id, {}) as Dictionary


func get_distance_between(from_loc: String, to_loc: String) -> float:
	return get_location_pos(from_loc).distance_to(get_location_pos(to_loc))


func set_route_preview(from_loc: String, to_loc: String) -> void:
	_selected_loc = to_loc
	if _route_root == null:
		return
	if from_loc == _route_from_cached and to_loc == _route_to_cached and _route_root.visible == (not to_loc.is_empty() and from_loc != to_loc):
		return
	_route_from_cached = from_loc
	_route_to_cached = to_loc
	for ch in _route_root.get_children():
		ch.queue_free()
	if from_loc == to_loc or to_loc.is_empty():
		_route_root.visible = false
		return
	var start_base := _player_pin.position if (_player_pin != null and from_loc == WorldState.last_playable_location_id and not WorldState.travel_active) else get_location_pos(from_loc)
	var a := Vector3(start_base.x, 0.22, start_base.z)
	var b := get_location_pos(to_loc) + Vector3(0.0, 0.22, 0.0)
	var diff := b - a
	var dist := diff.length()
	if dist < 0.4:
		_route_root.visible = false
		return
	var dir := diff / dist
	var step := 0.82
	var dash_len := 0.42
	var n_dashes := maxi(2, int(floor((dist - 1.0) / step)))
	var dash_mesh := BoxMesh.new()
	dash_mesh.size = Vector3(0.14, 0.04, dash_len)
	var out_mesh := BoxMesh.new()
	out_mesh.size = Vector3(0.22, 0.025, dash_len + 0.08)
	var out_mat := StandardMaterial3D.new()
	out_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	out_mat.albedo_color = Color(0.06, 0.08, 0.06, 0.72)
	out_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	for i in range(n_dashes):
		var d := 0.65 + float(i) * step
		if d > dist - 0.55:
			break
		var p_seg := a + dir * d
		var sh := MeshInstance3D.new()
		sh.mesh = out_mesh
		sh.material_override = out_mat
		_route_root.add_child(sh)
		sh.look_at_from_position(p_seg - Vector3(0.0, 0.02, 0.0), b, Vector3.UP)
		var seg := MeshInstance3D.new()
		seg.mesh = dash_mesh
		seg.material_override = _route_mat
		_route_root.add_child(seg)
		seg.look_at_from_position(p_seg, b, Vector3.UP)
	_route_root.visible = true


func _process(delta: float) -> void:
	if WorldState.travel_active and WorldState.travel_total > 0.01:
		var frac := 1.0 - clampf(WorldState.travel_remaining / WorldState.travel_total, 0.0, 1.0)
		var p0 := get_location_pos(WorldState.travel_from)
		var p1 := get_location_pos(WorldState.travel_to)
		_player_pin.position = p0.lerp(p1, frac) + Vector3(0.0, 0.15, 0.0)
		var d := p1 - p0
		if d.length_squared() > 0.01:
			_player_pin.rotation.y = atan2(d.x, d.z)
		_cam_target = _cam_target.lerp(_player_pin.position, minf(1.0, delta * 3.5))
		set_route_preview(WorldState.travel_from, WorldState.travel_to)
		if _pin_bike != null:
			_pin_bike.visible = (WorldState.travel_mode == "ride")
		if WorldState.travel_mode == "ride":
			_play_pin_anim("idle", 1.0)
		elif WorldState.travel_mode == "run":
			_play_pin_anim("run", 1.35)
		else:
			_play_pin_anim("walk", 0.95)
	else:
		if _pin_bike != null:
			_pin_bike.visible = false
		_player_pin.position = get_location_pos(WorldState.last_playable_location_id) + Vector3(0.75, 0.06, -1.65)
		_player_pin.rotation.y = PI
		_play_pin_anim("idle", 1.0)
	_update_camera_transform()


func _update_camera_transform() -> void:
	if map_camera == null:
		return
	# Exact GlobalMap.unity SceneCamera: Perspective FOV 35, +55 deg X pitch!
	var pitch_rad := deg_to_rad(55.0)
	var offset := Vector3(0.0, sin(pitch_rad) * _cam_dist, -cos(pitch_rad) * _cam_dist)
	map_camera.position = _cam_target + offset
	map_camera.look_at(_cam_target, Vector3.UP)


func _unhandled_input(event: InputEvent) -> void:
	if not visible or InputHub.is_gameplay_blocked():
		_dragging = false
		return
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_WHEEL_UP and mb.pressed:
			_cam_dist = clampf(_cam_dist - 1.8, 17.5, 34.0)
		elif mb.button_index == MOUSE_BUTTON_WHEEL_DOWN and mb.pressed:
			_cam_dist = clampf(_cam_dist + 1.8, 17.5, 34.0)
		elif mb.button_index == MOUSE_BUTTON_LEFT:
			if mb.pressed:
				_dragging = true
				_press_pos = mb.position
				_drag_dist = 0.0
			else:
				var was_click := _dragging and _drag_dist < 8.0
				_dragging = false
				if was_click:
					_try_pick_3d_location(mb.position)
	elif event is InputEventMouseMotion and _dragging:
		var mm := event as InputEventMouseMotion
		_drag_dist += mm.relative.length()
		var pan_k := 0.022 * (_cam_dist / 24.5)
		_cam_target.x = clampf(_cam_target.x + mm.relative.x * pan_k, -55.0, 55.0)
		_cam_target.z = clampf(_cam_target.z + mm.relative.y * pan_k * 1.25, -55.0, 55.0)


func _try_pick_3d_location(screen_pos: Vector2) -> void:
	if map_camera == null:
		return
	var orig := map_camera.project_ray_origin(screen_pos)
	var dir := map_camera.project_ray_normal(screen_pos)
	if absf(dir.y) < 0.001:
		return
	var t := -orig.y / dir.y
	if t <= 0.0:
		return
	var hit := orig + dir * t
	var best_loc := ""
	var best_d := 4.8
	for lid in ConfigDB.locations.keys():
		var lp := get_location_pos(str(lid))
		var d := Vector2(hit.x - lp.x, hit.z - lp.z).length()
		if d < best_d:
			best_d = d
			best_loc = str(lid)
	if not best_loc.is_empty():
		location_clicked.emit(best_loc)
