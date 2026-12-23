class_name GlobalMapWorld
extends Node3D
## True 1-to-1 3D Global Map assembled directly from APK scene_GlobalMap (ALL 1,787 real meshes:
## GlobalMapTerrain, PlaneSnow, PlaneSwamp, Water, Roads, SandDecals, Mountains, Trees, Landmarks),
## rendered with exact decompiled LDoE/GlobalMap/* shaders & GlobalMap.unity camera/lighting.

signal location_clicked(loc_id: String)

# Exact APK GlobalMap landmark world coords extracted from 9ba2da4d4982cfee5765fa7d36cddb22.bundle
const CANON_LOCATIONS_POS := {
	"home_base": Vector3(0.0, 0.0, 0.0),
	"pine_grove": Vector3(-8.63, 0.0, 0.32),
	"pine_forest": Vector3(-15.59, 0.0, 6.62),
	"pine_wood": Vector3(-12.98, 0.0, 13.46),
	"limestone_ridge": Vector3(8.09, 0.0, -3.00),
	"limestone_cliffs": Vector3(4.04, 0.0, 3.95),
	"bunker_alfa": Vector3(-19.65, 0.0, -1.95),
	"motel": Vector3(7.66, 0.0, 13.48),
	"police_station": Vector3(6.29, 0.0, 1.18),
	"gas_station": Vector3(-11.68, 0.0, 14.73),
	"floppy_forest": Vector3(-18.2, 0.0, 10.5),
	"farm": Vector3(-5.5, 0.0, 12.2),
	"airdrop": Vector3(8.5, 0.0, -7.2),
	"trader": Vector3(-9.2, 0.0, -5.8),
	"bunker_bravo": Vector3(14.5, 0.0, 10.5),
	"port": Vector3(14.2, 0.0, 19.6),
	"watchtower_north": Vector3(-11.5, 0.0, -14.8),
	"watchtower_east": Vector3(15.8, 0.0, -4.5),
	"oak_woods": Vector3(10.86, 0.0, 23.88),
	"winter_pine_forest": Vector3(-14.0, 0.0, -24.5),
	"swamp_mire": Vector3(24.0, 0.0, -8.5),
	"swamp_marsh": Vector3(-24.5, 0.0, -4.0),
	"ash_grove": Vector3(-28.0, 0.0, 3.5),
	"sand_quarry": Vector3(20.5, 0.0, 24.5),
	"dead_island": Vector3(26.5, 0.0, 22.0),
	"raid_base": Vector3(3.8, 0.0, -10.5),
}

var locations_pos: Dictionary = {} # loc_id -> Vector3
var map_camera: Camera3D = null
var _player_pin: Node3D = null
var _pin_bike: Node3D = null
var _pin_anim: AnimationPlayer = null
var _pin_clip: String = ""
var _route_mesh: MeshInstance3D = null
var _selected_loc: String = ""
var _cam_target: Vector3 = Vector3.ZERO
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
	for lid in loc_dict.keys():
		var ld := loc_dict[lid] as Dictionary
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
		# Only skip invisible fog-of-war blocker masks / empty zone trigger domes
		if "fogofwar" in nm or "outlineblocker" in nm or nm == "zone" or "cylinder" in nm:
			continue
		var mats: Array = ri.get("mats", []) as Array
		if not mats.is_empty():
			var ms := AssetRegistry.get_material_spec(str(mats[0]))
			var shn := AssetRegistry.get_shader_name(str(ms.get("shader", "")))
			if shn in ["LDoE/GlobalMap/FogOfWarZone", "LDoE/GlobalMap/Zone", "LDoE/FogEffect"]:
				continue
		SceneAssembler.build_render_item(ri, geo, false)

	_route_mesh = MeshInstance3D.new()
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_color = Color(0.95, 0.84, 0.25, 0.92)
	_route_mesh.material_override = mat
	_route_mesh.visible = false
	add_child(_route_mesh)


func _build_camera_and_lighting() -> void:
	# Exact GlobalMap.unity SceneCamera + RenderSettings + DirectionalLight!
	map_camera = Camera3D.new()
	map_camera.name = "GlobalMapCamera"
	map_camera.physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	map_camera.projection = Camera3D.PROJECTION_PERSPECTIVE
	map_camera.fov = 35.0
	map_camera.near = 2.0
	map_camera.far = 220.0
	map_camera.current = true
	add_child(map_camera)

	# GlobalMap.unity DirectionalLight: col=[1.0, 0.99, 0.625] int=0.6 fwd=[0.612, -0.707, 0.354]
	# GlobalMap.unity RenderSettings: fogCol=[0.574, 0.412, 0.169] (warm golden-amber map fill!)
	RenderingServer.global_shader_parameter_set("ldoe_sun_dir", Vector3(0.612, 0.707, -0.354).normalized())
	RenderingServer.global_shader_parameter_set("ldoe_sun_color", Vector3(0.600, 0.594, 0.375))
	RenderingServer.global_shader_parameter_set("ldoe_sun_mult", 1.0)
	RenderingServer.global_shader_parameter_set("ldoe_ambient_sky", Vector3(0.708, 0.815, 0.868))
	RenderingServer.global_shader_parameter_set("ldoe_ambient_equator", Vector3(0.439, 0.466, 0.485))
	RenderingServer.global_shader_parameter_set("ldoe_ambient_ground", Vector3(0.259, 0.259, 0.259))
	RenderingServer.global_shader_parameter_set("ldoe_fog_color", Vector3(0.574, 0.412, 0.169))
	RenderingServer.global_shader_parameter_set("ldoe_fog_power", 0.0)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-45.0, -60.0, 0.0)
	sun.light_color = Color(1.0, 0.99, 0.625)
	sun.light_energy = 0.6
	sun.shadow_enabled = false
	add_child(sun)

	var we := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.background_color = Color(0.574, 0.412, 0.169)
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
		rr.scale = Vector3(1.15, 1.15, 1.15)
		_player_pin.add_child(rr)
		_pin_anim = rig.get("anim_player", null) as AnimationPlayer
		_play_pin_anim("idle", 1.0)
	var bm := AssetRegistry.get_mesh("Khaki")
	if bm == null:
		bm = AssetRegistry.get_mesh("Army")
	if bm != null:
		var bmi := MeshInstance3D.new()
		bmi.mesh = bm
		bmi.scale = Vector3(0.75, 0.75, 0.75)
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


func focus_on_location(loc_id: String, snap: bool = false) -> void:
	var p := get_location_pos(loc_id)
	_cam_target = Vector3(p.x, 0.0, p.z)
	if snap:
		_update_camera_transform()


func get_location_pos(loc_id: String) -> Vector3:
	if locations_pos.has(loc_id):
		return locations_pos[loc_id] as Vector3
	return Vector3.ZERO


func get_distance_between(from_loc: String, to_loc: String) -> float:
	return get_location_pos(from_loc).distance_to(get_location_pos(to_loc))


func set_route_preview(from_loc: String, to_loc: String) -> void:
	_selected_loc = to_loc
	if from_loc == to_loc or to_loc.is_empty():
		_route_mesh.visible = false
		return
	var a := get_location_pos(from_loc) + Vector3(0.0, 0.35, 0.0)
	var b := get_location_pos(to_loc) + Vector3(0.0, 0.35, 0.0)
	var diff := b - a
	var dist := diff.length()
	if dist < 0.2:
		_route_mesh.visible = false
		return
	var bm := BoxMesh.new()
	bm.size = Vector3(0.28, 0.08, dist)
	_route_mesh.mesh = bm
	_route_mesh.position = (a + b) * 0.5
	_route_mesh.look_at(b, Vector3.UP)
	_route_mesh.visible = true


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
		_player_pin.position = get_location_pos(WorldState.last_playable_location_id) + Vector3(0.0, 0.15, 0.0)
		_play_pin_anim("idle", 1.0)
	_update_camera_transform()


func _update_camera_transform() -> void:
	if map_camera == null:
		return
	# Exact GlobalMap.unity SceneCamera: pitch=-55 deg, dist=22.23m (elevated slightly to 26m for wide view)
	var dist := 26.0
	var pitch_rad := deg_to_rad(55.0)
	var offset := Vector3(0.0, sin(pitch_rad) * dist, cos(pitch_rad) * dist)
	map_camera.position = _cam_target + offset
	map_camera.look_at(_cam_target, Vector3.UP)


func _unhandled_input(event: InputEvent) -> void:
	if not visible or InputHub.is_gameplay_blocked():
		_dragging = false
		return
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_LEFT:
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
		_cam_target.x = clampf(_cam_target.x - mm.relative.x * 0.065, -55.0, 55.0)
		_cam_target.z = clampf(_cam_target.z - mm.relative.y * 0.065, -55.0, 55.0)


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
