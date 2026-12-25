class_name ZoneManager
extends Node3D
## Switches seamlessly between Bunker Alfa (Floors 0-4), Home Base, Resource Zones & 3D Global Map,
## managing PlayerController, IsoCamera yaw (45 outdoor vs 135 underground), lighting & NavGrid.

signal modal_requested(modal_kind: String, payload: Dictionary)
signal zone_ready(location_id: String, sub_floor: int)
signal zone_unloading()

var player: PlayerController = null
var iso_cam: IsoCamera = null
var vfx_pool: VfxPool = null
var target_ring: TargetRing = null
var nav_grid: NavGrid = null

var active_zone: Node3D = null
var global_map: GlobalMapWorld = null
var current_bunker: BunkerZone = null
var current_bravo: BunkerBravoZone = null
var current_endgame: EndgameLocationZone = null
var current_home: HomeBaseZone = null
var day_night: DayNightSystem = null
var _raid_exiting: bool = false

var _sun: DirectionalLight3D = null
var _world_env: WorldEnvironment = null


func _ready() -> void:
	name = "ZoneManager"
	_setup_lighting()

	day_night = DayNightSystem.new()
	add_child(day_night)
	day_night.bind_scene_lights(_sun, _world_env)
	day_night.set_hour(WorldState.day_night_hour)
	day_night.time_updated.connect(func(h: float, _clk: String) -> void: WorldState.day_night_hour = h)
	day_night.phase_changed.connect(func(_p: String, is_n: bool) -> void:
		if is_instance_valid(player) and not day_night.is_indoor_override():
			player.set_torch_enabled(is_n)
	)

	nav_grid = NavGrid.new()
	vfx_pool = VfxPool.new()
	add_child(vfx_pool)

	target_ring = TargetRing.new()
	add_child(target_ring)

	player = PlayerController.new()
	player.vfx_pool = vfx_pool
	player.target_ring = target_ring
	player.nav_grid = nav_grid
	add_child(player)

	iso_cam = IsoCamera.new()
	iso_cam.target = player
	add_child(iso_cam)


func _setup_lighting() -> void:
	_sun = DirectionalLight3D.new()
	_sun.name = "MainSun"
	_sun.shadow_enabled = true
	_sun.shadow_bias = 0.055
	_sun.shadow_normal_bias = 1.25
	_sun.shadow_blur = 1.4
	_sun.directional_shadow_mode = DirectionalLight3D.SHADOW_PARALLEL_2_SPLITS
	_sun.directional_shadow_blend_splits = true
	_sun.directional_shadow_pancake_size = 24.0
	_sun.directional_shadow_max_distance = 55.0
	add_child(_sun)

	_world_env = WorldEnvironment.new()
	_world_env.name = "WorldEnv"
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	# Exact Unity LDoE Gamma color space -> LINEAR tonemapper (ZERO Filmic desaturation!)
	env.tonemap_mode = Environment.TONE_MAPPER_LINEAR
	_world_env.environment = env
	add_child(_world_env)


func load_location(loc_id: String, sub_floor: int = 0) -> void:
	var t_load0 := Time.get_ticks_usec()
	var prev_loc := WorldState.current_location_id
	var prev_floor := WorldState.bunker_floor
	var from_bunker_floor := prev_floor if (loc_id == "bunker_alfa" and prev_loc == "bunker_alfa" and prev_floor != sub_floor) else -1
	_clear_active()
	if iso_cam != null:
		iso_cam.clear_cinematic_focus()
	if loc_id != "global_map":
		WorldState.last_playable_location_id = loc_id
	WorldState.current_location_id = loc_id
	WorldState.bunker_floor = sub_floor
	if player != null:
		player.current_enemy_target = null
		player.nearest_interactable = null
	EventBus.attack_target_changed.emit(null)
	EventBus.interact_target_changed.emit(null)

	if loc_id == "global_map":
		if day_night != null:
			day_night.set_indoor_override(true)
		if is_instance_valid(player):
			player.set_torch_enabled(false)
		_apply_zone_audio("global_map", 0, false)
		player.visible = false
		player.set_physics_process(false)
		iso_cam.current = false
		_sun.visible = false
		global_map = GlobalMapWorld.new()
		add_child(global_map)
		global_map.location_clicked.connect(func(lid: String) -> void:
			modal_requested.emit("global_map_select", {"loc_id": lid})
		)
		EventBus.location_changed.emit("global_map", 0)
		zone_ready.emit("global_map", 0)
		return

	_sun.visible = true
	player.visible = true
	player.set_physics_process(true)
	iso_cam.current = true
	var spawn := Vector3.ZERO
	var is_underground := (loc_id == "bunker_alfa" and sub_floor >= 1) or (loc_id == "bunker_bravo" and sub_floor >= 1) or EndgameLocationZone.is_underground_zone(loc_id)
	_raid_exiting = false

	if loc_id == "bunker_alfa":
		current_bunker = BunkerZone.new()
		add_child(current_bunker)
		spawn = current_bunker.build_floor(sub_floor, player, vfx_pool, nav_grid, from_bunker_floor)
		active_zone = current_bunker
		current_bunker.request_floor_change.connect(func(tf: int) -> void: load_location("bunker_alfa", tf))
		current_bunker.request_open_lift.connect(func(ff: int) -> void: modal_requested.emit("lift", {"from_floor": ff}))
		current_bunker.request_open_keypad.connect(func() -> void: modal_requested.emit("keypad", {}))
		current_bunker.request_open_coupon_panel.connect(func(t: String) -> void: modal_requested.emit("coupon", {"tier": t}))
		current_bunker.request_open_hardmode.connect(func() -> void: modal_requested.emit("hardmode", {}))
		current_bunker.request_open_specialist.connect(func() -> void: modal_requested.emit("specialist", {}))
		current_bunker.request_exit_to_map.connect(func() -> void: load_location("global_map", 0))
	elif loc_id == "bunker_bravo":
		current_bravo = BunkerBravoZone.new()
		add_child(current_bravo)
		spawn = current_bravo.build_floor(sub_floor, player, vfx_pool, nav_grid)
		active_zone = current_bravo
		current_bravo.request_floor_change.connect(func(tf: int) -> void: load_location("bunker_bravo", tf))
		current_bravo.request_open_terminal.connect(func(cf: int) -> void: modal_requested.emit("bravo_terminal", {"floor": cf}))
		current_bravo.request_open_lift.connect(func(cf: int) -> void: modal_requested.emit("bravo_terminal", {"floor": cf}))
		current_bravo.request_exit_to_map.connect(func() -> void: load_location("global_map", 0))
	elif EndgameLocationZone.has_compiled_scene(loc_id):
		current_endgame = EndgameLocationZone.new()
		add_child(current_endgame)
		spawn = current_endgame.build(loc_id, player, vfx_pool, nav_grid)
		active_zone = current_endgame
		current_endgame.request_exit_to_map.connect(func() -> void: load_location("global_map", 0))
		current_endgame.request_enter_subzone.connect(func(sub: String) -> void: load_location(sub, 0))
		current_endgame.request_port_delivery.connect(func() -> void: modal_requested.emit("port_delivery", {}))
		current_endgame.request_lab_terminal.connect(func() -> void: modal_requested.emit("lab_terminal", {}))
		current_endgame.request_chopper.connect(func() -> void: modal_requested.emit("chopper", {}))
		current_endgame.request_motorboat_voyage.connect(func(_dest: String) -> void: modal_requested.emit("boat", {}))
	elif loc_id == "raid_base":
		var raid_ctx := WorldState.raid_sys.build_raid_base_zone(self, player, vfx_pool, nav_grid)
		active_zone = raid_ctx.get("root", null) as Node3D
		spawn = raid_ctx.get("spawn_pos", Vector3(0.0, 0.0, 16.0)) as Vector3
	elif loc_id == "home_base":
		current_home = HomeBaseZone.new()
		add_child(current_home)
		spawn = current_home.build(player, vfx_pool, nav_grid)
		active_zone = current_home
		current_home.request_exit_to_map.connect(func() -> void: load_location("global_map", 0))
		current_home.request_workbench.connect(func(bk: String) -> void: modal_requested.emit("workbench", {"kind": bk}))
		current_home.request_chopper.connect(func() -> void: modal_requested.emit("chopper", {}))
		current_home.request_radio.connect(func() -> void: modal_requested.emit("radio", {}))
		current_home.request_shower.connect(func() -> void: modal_requested.emit("shower", {}))
		current_home.request_recycler.connect(func(fid: String) -> void: modal_requested.emit("recycler", {"fid": fid}))
		current_home.request_acid_bath.connect(func(fid: String) -> void: modal_requested.emit("acid_bath", {"fid": fid}))
		current_home.request_gunsmith.connect(func(fid: String) -> void: modal_requested.emit("gunsmith", {"fid": fid}))
		current_home.request_furniture_ui.connect(func(fid: String) -> void: modal_requested.emit("furniture", {"fid": fid}))
		current_home.request_dog_kennel.connect(func() -> void: modal_requested.emit("dog_kennel", {}))
		current_home.request_atv.connect(func() -> void: modal_requested.emit("atv", {}))
		current_home.request_boat.connect(func() -> void: modal_requested.emit("boat", {}))
		current_home.request_raiders.connect(func() -> void: modal_requested.emit("raiders", {}))
	elif CompiledOutdoorZone.has_compiled_scene(loc_id):
		var coz := CompiledOutdoorZone.new()
		add_child(coz)
		spawn = coz.build(loc_id, player, vfx_pool, nav_grid)
		active_zone = coz
		coz.request_exit_to_map.connect(func() -> void: load_location("global_map", 0))
		coz.request_trader_dialog.connect(func() -> void: modal_requested.emit("trader", {}))
		coz.request_police_terminal.connect(func() -> void: modal_requested.emit("police_terminal", {}))
		coz.request_chopper.connect(func() -> void: modal_requested.emit("chopper", {}))
	else:
		var rz := ResourceZone.new()
		add_child(rz)
		spawn = rz.build(loc_id, player, vfx_pool, nav_grid)
		active_zone = rz
		rz.request_exit_to_map.connect(func() -> void: load_location("global_map", 0))
		rz.request_trader_dialog.connect(func() -> void: modal_requested.emit("trader", {}))
		rz.request_police_terminal.connect(func() -> void: modal_requested.emit("police_terminal", {}))
		rz.request_chopper.connect(func() -> void: modal_requested.emit("chopper", {}))

	# Park real drivable Chopper near entrance on outdoor zones (CompiledOutdoorZone / EndgameLocationZone mount their own!)
	if not is_underground and loc_id != "home_base" and loc_id != "raid_base" and not (active_zone is CompiledOutdoorZone) and not (active_zone is EndgameLocationZone) and WorldState.chopper_built and WorldState.arrived_by_chopper and is_instance_valid(active_zone):
		var ch_park := ChopperController.new()
		active_zone.add_child(ch_park)
		ch_park.global_position = Vector3(spawn.x + 3.2, 0.0, spawn.z)
		ch_park.rotation.y = deg_to_rad(-25.0)
		ch_park.setup(vfx_pool, WorldState.chopper_trunk, int(WorldState.chopper_trunk.get("capacity", 4)))
		ch_park.assembly_requested.connect(func(_c: ChopperController) -> void: modal_requested.emit("chopper", {}))
		ch_park.request_exit_to_map_mounted.connect(func() -> void: load_location("global_map", 0))

	# Connect Chopper zoom-out on every ChopperController in the active zone!
	for ch_n in get_tree().get_nodes_in_group("chopper"):
		if ch_n is ChopperController and not (ch_n as ChopperController).mounted_changed.is_connected(_on_chopper_mounted_changed):
			(ch_n as ChopperController).mounted_changed.connect(_on_chopper_mounted_changed)

	_apply_zone_atmosphere(is_underground, loc_id)
	_apply_zone_audio(loc_id, sub_floor, is_underground)
	if day_night != null:
		day_night.set_indoor_override(is_underground)
		if not is_underground:
			var cycle_nm := "Winter" if "winter" in loc_id else ("Swamp" if ("swamp" in loc_id or "ash" in loc_id) else ("Autumn" if "oak" in loc_id else "Common"))
			day_night.set_cycle_preset(cycle_nm)
	if is_instance_valid(player):
		player.set_torch_enabled(is_underground or (day_night != null and day_night.is_night()), is_underground)
	var yaw := 135.0 if is_underground else (225.0 if ((loc_id == "bunker_alfa" or loc_id == "bunker_bravo") and sub_floor == 0) else 45.0)
	iso_cam.set_camera_params(IsoCamera.DEFAULT_FOV, IsoCamera.DEFAULT_PITCH_DEG, yaw, IsoCamera.DEFAULT_DISTANCE)
	player.camera_yaw_deg = yaw
	player.global_position = Vector3(spawn.x, 0.0, spawn.z)
	player.velocity = Vector3.ZERO
	if player.is_inside_tree():
		player.reset_physics_interpolation()
	iso_cam.snap_to_target()
	if loc_id == "bunker_alfa" and current_bunker != null and from_bunker_floor >= 0:
		current_bunker.play_arrival_sequence(player, from_bunker_floor)
	if DebugProfiler != null:
		DebugProfiler.log_event("zone_load", {"loc": loc_id, "floor": sub_floor, "ms": snappedf(float(Time.get_ticks_usec() - t_load0) * 0.001, 0.1)})

	# Spawn live 3D True Friend Companion Dog on all expedition/combat zones when equipped!
	if loc_id != "home_base" and WorldState.dog_kennel != null and WorldState.dog_kennel.has_equipped_true_friend() and is_instance_valid(active_zone):
		var tf_dog := WorldState.dog_kennel.get_equipped_companion_dog()
		if not tf_dog.is_empty():
			var comp := CompanionDogController.new()
			active_zone.add_child(comp)
			comp.setup(tf_dog, player, WorldState.dog_kennel, nav_grid, vfx_pool)

	# Spawn recoverable Player Corpse if player previously died in this persistent zone/floor!
	var corpse := WorldState.get_corpse_at(loc_id, sub_floor)
	if not corpse.is_empty() and is_instance_valid(active_zone):
		var citems: Array = corpse.get("items", []) as Array
		var cpos_a: Array = corpse.get("pos", [spawn.x, spawn.z]) as Array
		if not citems.is_empty() and cpos_a.size() >= 2:
			var pc := LootContainer.new()
			pc.setup_player_corpse(loc_id, sub_floor, citems)
			pc.position = Vector3(float(cpos_a[0]), 0.0, float(cpos_a[1]))
			active_zone.add_child(pc)

	WorldState.notify_progression_event("visit_location", loc_id, 1)
	EventBus.location_changed.emit(loc_id, sub_floor)
	zone_ready.emit(loc_id, sub_floor)


func _apply_zone_atmosphere(is_underground: bool, loc_id: String = "") -> void:
	var env := _world_env.environment
	if is_underground:
		# Prefer exact extracted APK FixedSunLightSystemData (bunker / bunkerbravo / laboratory / sewerage)
		var fixed_key := "bunkerbravo" if loc_id == "bunker_bravo" else ("laboratory" if loc_id == "genesis_lab" else ("sewerage" if loc_id == "sewers" else "bunker"))
		if day_night != null and day_night.apply_fixed_preset(fixed_key):
			return
		# Exact APK FixedSunLightSystemData/bunker.asset + BunkerBattle.unity!
		_sun.rotation_degrees = Vector3(-68.0, 90.0, 0.0)
		_sun.light_color = Color(0.890, 0.954, 1.000)
		_sun.light_energy = 1.0
		_sun.shadow_enabled = true
		_sun.shadow_opacity = 0.52
		env.background_color = Color(0.05, 0.06, 0.07)
		env.ambient_light_color = Color(0.200, 0.220, 0.250)
		env.ambient_light_energy = 1.0
		RenderingServer.global_shader_parameter_set("ldoe_sun_dir", Vector3(0.0, 1.0, 0.0))
		RenderingServer.global_shader_parameter_set("ldoe_sun_color", Vector3(0.784, 0.831, 0.906))
		RenderingServer.global_shader_parameter_set("ldoe_sun_mult", 0.38)
		RenderingServer.global_shader_parameter_set("ldoe_ambient_sky", Vector3(0.320, 0.355, 0.405))
		RenderingServer.global_shader_parameter_set("ldoe_ambient_equator", Vector3(0.471, 0.557, 0.613))
		RenderingServer.global_shader_parameter_set("ldoe_ambient_ground", Vector3(0.514, 0.530, 0.547))
		RenderingServer.global_shader_parameter_set("ldoe_fog_color", Vector3(0.06, 0.07, 0.08))
		RenderingServer.global_shader_parameter_set("ldoe_fog_power", 0.0)
	else:
		# Warm golden daylight + crisp cool slate shadows matching live APK 05_home_base.png!
		_sun.rotation_degrees = Vector3(-50.0, -70.0, 0.0)
		_sun.light_color = Color(1.0, 0.94, 0.82)
		_sun.light_energy = 1.0
		_sun.shadow_enabled = true
		env.background_color = Color(0.28, 0.34, 0.38)
		env.ambient_light_color = Color(0.28, 0.33, 0.38)
		env.ambient_light_energy = 1.0
		RenderingServer.global_shader_parameter_set("ldoe_sun_dir", Vector3(0.604, 0.766, -0.219).normalized())
		RenderingServer.global_shader_parameter_set("ldoe_sun_color", Vector3(0.95, 0.85, 0.68))
		RenderingServer.global_shader_parameter_set("ldoe_sun_mult", 0.95)
		RenderingServer.global_shader_parameter_set("ldoe_ambient_sky", Vector3(0.26, 0.31, 0.37))
		RenderingServer.global_shader_parameter_set("ldoe_ambient_equator", Vector3(0.70, 0.68, 0.62))
		RenderingServer.global_shader_parameter_set("ldoe_ambient_ground", Vector3(0.42, 0.38, 0.33))
		RenderingServer.global_shader_parameter_set("ldoe_fog_color", Vector3(0.574, 0.412, 0.169))
		RenderingServer.global_shader_parameter_set("ldoe_fog_power", 0.0)
		RenderingServer.global_shader_parameter_set("ldoe_border_color", Color(0.082, 0.463, 0.133, 1.0))
		RenderingServer.global_shader_parameter_set("ldoe_border_offset", Vector2(24.8, 24.8))
		RenderingServer.global_shader_parameter_set("ldoe_chunk_size", 3.8)


func _apply_zone_audio(loc_id: String, sub_floor: int, is_underground: bool) -> void:
	var music_key := "music_resources_location"
	var amb_key := "sounds_ambient_wasteland"
	var amb_db := -18.0
	if loc_id == "global_map":
		music_key = "music_Unknown"
		amb_key = "audio_sounds_weather_wind"
		amb_db = -21.0
	elif loc_id in ["home_base", "settlement"]:
		music_key = "audio_music_home_district_1"
		amb_key = "sounds_ambient_shelter"
		amb_db = -19.0
	elif is_underground:
		music_key = "audio_music_cave" if loc_id == "sewers" else "music_DangerZone"
		amb_key = "sounds_ambient_dungeon"
		amb_db = -16.0
	elif "winter" in loc_id:
		music_key = "music_winter_locations"
		amb_key = "sounds_ambient_winter"
		amb_db = -17.0
	elif "swamp" in loc_id or "ash" in loc_id:
		music_key = "audio_music_swamp"
		amb_key = "sounds_ambience_swamp"
		amb_db = -17.0
	elif "oak" in loc_id:
		music_key = "music_oak_locations"
		amb_key = "sounds_ambient_wasteland"
	elif loc_id in ["port", "dead_island"]:
		music_key = "audio_music_port"
		amb_key = "audio_sounds_weather_wind"
	elif loc_id in ["factory", "gas_station", "police_station", "raid_base"]:
		music_key = "audio_music_factory"
		amb_key = "sounds_ambient_wasteland"
	elif loc_id in ["farm", "motel", "bunker_alfa", "bunker_bravo"]:
		music_key = "music_Despair"
		amb_key = "sounds_ambient_wasteland"
	AudioHub.play_music(music_key, -15.0)
	AudioHub.play_ambient(amb_key, amb_db)


func _on_chopper_mounted_changed(is_mounted: bool, _rider: PlayerController) -> void:
	if iso_cam != null:
		iso_cam.follow_distance = (IsoCamera.DEFAULT_DISTANCE + 4.5) if is_mounted else IsoCamera.DEFAULT_DISTANCE


func _physics_process(_delta: float) -> void:
	if WorldState.current_location_id == "raid_base" and not _raid_exiting and is_instance_valid(player) and player.state != PlayerController.State.DEAD:
		if absf(player.global_position.x) >= 24.8 or absf(player.global_position.z) >= 24.8:
			_raid_exiting = true
			if WorldState.raid_sys != null:
				WorldState.raid_sys.finish_raid()
			load_location("global_map", 0)
			modal_requested.emit("raiders_share", {})


func _clear_active() -> void:
	zone_unloading.emit()
	if is_instance_valid(player) and player.health != null:
		player.health.max_hp_cap = -1
	current_bunker = null
	current_bravo = null
	current_endgame = null
	current_home = null
	if is_instance_valid(active_zone):
		active_zone.set_physics_process(false)
		active_zone.set_process(false)
		if active_zone.get_parent() == self:
			remove_child(active_zone)
		active_zone.queue_free()
		active_zone = null
	if is_instance_valid(global_map):
		global_map.set_physics_process(false)
		global_map.set_process(false)
		if global_map.get_parent() == self:
			remove_child(global_map)
		global_map.queue_free()
		global_map = null
	# Clear stale interactables & enemies cleanly
	for n in get_tree().get_nodes_in_group("interactables"):
		if n.get_parent() != player:
			n.remove_from_group("interactables")
	for n in get_tree().get_nodes_in_group("enemies"):
		n.remove_from_group("enemies")
	if target_ring != null:
		target_ring.hide_ring()
	if vfx_pool != null:
		vfx_pool.clear_all()
