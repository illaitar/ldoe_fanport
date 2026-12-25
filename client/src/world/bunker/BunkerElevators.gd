class_name BunkerElevators
extends Node3D
## Surface 5-part animated outdoor_bunker_elevator_open (7.267s) & underground Lobby/Cargo
## animated vertical cargo doors (APK Elevatro_03_mesh_door) with survivor walk-in & walk-out choreography.

signal lift_requested(from_floor: int)
signal keypad_requested()

const CARGO_DOOR_OPEN_Y: float = 2.02

var floor_idx: int = 0
var _elev_root: Node3D = null
var _elev_parts: Dictionary = {}
var _elev_anim: Dictionary = {}
var _anim_playing: bool = false
var _anim_t: float = 0.0
var _riding: bool = false
var _in_cabin: bool = false
var _elev_interact: InteractableComp = null
var _term_interact: InteractableComp = null

var _cargo_door: MeshInstance3D = null
var _cargo_door_closed_y: float = 0.0
var _cargo_door_open: bool = false
var _cargo_cabin_pos: Vector3 = Vector3.ZERO
var _cargo_hall_pos: Vector3 = Vector3.ZERO
var _cargo_out_dir: Vector3 = Vector3(0.0, 0.0, -1.0)

var _entrance_cabin_pos: Vector3 = Vector3(9.0, 0.0, 6.25)
var _entrance_hall_pos: Vector3 = Vector3(9.0, 0.0, 4.0)
var _entrance_out_dir: Vector3 = Vector3(0.0, 0.0, -1.0)
var _active_tween: Tween = null


func setup_surface(spec: Dictionary) -> void:
	name = "BunkerElevators"
	floor_idx = 0
	_elev_anim = spec.get("elevator_anim", {}) as Dictionary
	var epa: Array = spec.get("elevator_pos", [1.0, 0.0, 4.0])
	_elev_root = Node3D.new()
	_elev_root.name = "SurfaceElevatorRoot"
	_elev_root.position = Vector3(float(epa[0]), float(epa[1]), float(epa[2]))
	add_child(_elev_root)

	for p_v in (spec.get("elevator_parts", []) as Array):
		if not (p_v is Dictionary):
			continue
		var pd := p_v as Dictionary
		var pname := str(pd.get("name", ""))
		var mesh := AssetRegistry.get_scene_mesh(str(pd.get("mesh_local", "")))
		if mesh == null:
			continue
		var mi := MeshInstance3D.new()
		mi.name = pname
		mi.mesh = mesh
		var mats: Array = pd.get("mats", [])
		if not mats.is_empty():
			var mat := MaterialFactory.get_material(str(mats[0]))
			if mat != null:
				for si in range(mesh.get_surface_count()):
					mi.set_surface_override_material(si, mat)
		var rp: Array = pd.get("rest_pos", [0.0, 0.0, 0.0])
		mi.position = Vector3(float(rp[0]), float(rp[1]), float(rp[2]))
		_elev_root.add_child(mi)
		_elev_parts[pname] = mi

	var dur := float(_elev_anim.get("duration", 7.267))
	apply_surface_pose(dur if WorldState.bunker_unlocked else 0.0)

	var term_ic := InteractableComp.new()
	term_ic.interact_id = "bunker_surface_keypad"
	term_ic.interact_kind = "terminal"
	term_ic.display_name = "Терминал бункера «Альфа»"
	term_ic.radius = 2.6
	term_ic.ring_radius = 0.85
	term_ic.position = Vector3(-4.62, 0.0, 3.32)
	term_ic.enabled = not WorldState.bunker_unlocked
	term_ic.add_to_group("interactables")
	add_child(term_ic)
	_term_interact = term_ic
	term_ic.interacted.connect(func(_actor: Node3D) -> void:
		if WorldState.bunker_unlocked or _anim_playing:
			EventBus.toast_requested.emit("Лифт Бункера «Альфа» уже поднят (%s)." % WorldState.get_bunker_reset_remaining_str())
			return
		keypad_requested.emit()
	)

	_elev_interact = InteractableComp.new()
	_elev_interact.interact_id = "bunker_surface_elevator"
	_elev_interact.interact_kind = "elevator"
	_elev_interact.display_name = "Спуститься в бункер (Лобби)"
	_elev_interact.radius = 2.6
	_elev_interact.ring_radius = 1.15
	_elev_interact.position = _elev_root.position + Vector3(0.0, 0.0, 1.8)
	_elev_interact.enabled = WorldState.bunker_unlocked
	_elev_interact.add_to_group("interactables")
	add_child(_elev_interact)
	_elev_interact.interacted.connect(func(_actor: Node3D) -> void: lift_requested.emit(0))


func get_surface_exit_spawn() -> Vector3:
	if _elev_root != null:
		return _elev_root.position + Vector3(0.0, 0.0, 2.35)
	return Vector3(1.0, 0.0, 6.35)


func get_surface_cabin_pos() -> Vector3:
	if _elev_root != null:
		return _elev_root.position + Vector3(0.0, 0.0, 0.25)
	return Vector3(1.0, 0.0, 4.25)


func play_surface_arrival_doors(player: Node3D = null) -> void:
	if _elev_anim.is_empty():
		return
	var dur := float(_elev_anim.get("duration", 7.267))
	var t_start := dur * 0.78
	apply_surface_pose(t_start)
	var base_y := _elev_root.position.y
	var cabin_p := get_surface_cabin_pos()
	var exit_p := get_surface_exit_spawn()
	if is_instance_valid(player):
		InputHub.set_gameplay_blocked(true)
		player.global_position = Vector3(cabin_p.x, -1.65, cabin_p.z)
		player.rotation.y = 0.0
		if player.is_inside_tree():
			player.reset_physics_interpolation()
		_set_player_anim(player, "idle")
	_elev_root.position.y = base_y - 1.65
	AudioHub.play_sfx("sounds_other_open_bunker_alpha", -5.0)
	var tw := create_tween()
	tw.set_process_mode(Tween.TWEEN_PROCESS_PHYSICS)
	tw.tween_property(_elev_root, "position:y", base_y, 0.45).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
	if is_instance_valid(player):
		tw.parallel().tween_property(player, "global_position:y", 0.0, 0.45).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
	tw.tween_callback(func() -> void: AudioHub.play_sfx("sounds_hydraulic_door", -3.0))
	tw.tween_method(apply_surface_pose, t_start, dur, 0.58).set_trans(Tween.TRANS_SINE)
	if is_instance_valid(player):
		tw.tween_callback(func() -> void: _set_player_anim(player, "walk"))
		tw.tween_property(player, "global_position", exit_p, 0.52).set_trans(Tween.TRANS_SINE)
		tw.tween_callback(func() -> void:
			_set_player_anim(player, "idle")
			InputHub.set_gameplay_blocked(false)
		)


func play_surface_open_animation() -> void:
	if WorldState.bunker_unlocked or _anim_playing:
		return
	if _term_interact != null:
		_term_interact.enabled = false
	if _elev_anim.is_empty():
		WorldState.bunker_unlocked = true
		if _elev_interact != null:
			_elev_interact.enabled = true
		return
	_anim_playing = true
	_anim_t = 0.0
	AudioHub.play_sfx("sounds_other_open_bunker_alpha", -1.0)
	var cam := get_viewport().get_camera_3d()
	if cam is IsoCamera:
		var icam := cam as IsoCamera
		icam.add_shake(0.55)
		if _elev_root != null:
			icam.set_cinematic_focus(_elev_root.global_position + Vector3(0.0, 0.8, 0.0))
	EventBus.toast_requested.emit("Код принят! Подъём лифта бункера «Альфа»...")


func enter_cargo_elevator_for_panel(player: Node3D, on_ready: Callable) -> void:
	if _riding:
		return
	_riding = true
	InputHub.set_gameplay_blocked(true)
	if _active_tween != null and _active_tween.is_valid():
		_active_tween.kill()
	var tw := create_tween()
	tw.set_process_mode(Tween.TWEEN_PROCESS_PHYSICS)
	_active_tween = tw

	var out_yaw := atan2(_cargo_out_dir.x, _cargo_out_dir.z)
	var in_yaw := atan2(-_cargo_out_dir.x, -_cargo_out_dir.z)

	# 1. Retract steel cargo gate smoothly UP into upper lintel (never poking above elevator roof)
	tw.tween_callback(func() -> void: AudioHub.play_sfx("sounds_hydraulic_door", -3.0))
	if is_instance_valid(_cargo_door):
		tw.tween_property(_cargo_door, "position:y", _cargo_door_closed_y + 1.88, 0.46).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
		tw.parallel().tween_property(_cargo_door, "scale:y", 0.04, 0.46).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
		tw.tween_callback(func() -> void:
			_cargo_door.visible = false
			_cargo_door_open = true
		)

	# 2. Survivor walks smoothly INSIDE cabin and turns to face outward toward the doors
	if is_instance_valid(player):
		tw.tween_callback(func() -> void:
			_set_player_anim(player, "walk")
			player.rotation.y = in_yaw
		)
		tw.tween_property(player, "global_position", _cargo_cabin_pos, 0.48).set_trans(Tween.TRANS_SINE)
		tw.tween_callback(func() -> void: _set_player_anim(player, "idle"))
		tw.tween_property(player, "rotation:y", _shortest_target_angle(in_yaw, out_yaw), 0.20).set_trans(Tween.TRANS_SINE)

	tw.tween_callback(func() -> void:
		_riding = false
		_in_cabin = true
		if on_ready.is_valid():
			on_ready.call()
	)


func exit_cargo_elevator_cancel(player: Node3D) -> void:
	if _riding or not _in_cabin:
		return
	_riding = true
	InputHub.set_gameplay_blocked(true)
	if _active_tween != null and _active_tween.is_valid():
		_active_tween.kill()
	var tw := create_tween()
	tw.set_process_mode(Tween.TWEEN_PROCESS_PHYSICS)
	_active_tween = tw
	var out_yaw := atan2(_cargo_out_dir.x, _cargo_out_dir.z)
	if is_instance_valid(player):
		tw.tween_callback(func() -> void:
			player.rotation.y = out_yaw
			_set_player_anim(player, "walk")
		)
		tw.tween_property(player, "global_position", _cargo_hall_pos, 0.42).set_trans(Tween.TRANS_SINE)
		tw.tween_callback(func() -> void: _set_player_anim(player, "idle"))
	if is_instance_valid(_cargo_door):
		tw.tween_callback(func() -> void:
			AudioHub.play_sfx("sounds_hydraulic_door", -4.0)
			_cargo_door.visible = true
		)
		tw.tween_property(_cargo_door, "position:y", _cargo_door_closed_y, 0.42).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN)
		tw.parallel().tween_property(_cargo_door, "scale:y", 1.0, 0.42).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN)
		tw.tween_callback(func() -> void: _cargo_door_open = false)
	tw.tween_callback(func() -> void:
		_in_cabin = false
		_riding = false
		InputHub.set_gameplay_blocked(false)
	)


func play_underground_arrival(player: Node3D, from_floor: int) -> void:
	if not is_instance_valid(player):
		return
	var use_entrance := (floor_idx == 1 and from_floor <= 0)
	var cabin_p := _entrance_cabin_pos if use_entrance else _cargo_cabin_pos
	var hall_p := _entrance_hall_pos if use_entrance else _cargo_hall_pos
	var out_dir := _entrance_out_dir if use_entrance else _cargo_out_dir
	var out_yaw := atan2(out_dir.x, out_dir.z)

	InputHub.set_gameplay_blocked(true)
	player.global_position = cabin_p
	player.rotation.y = out_yaw
	if player.is_inside_tree():
		player.reset_physics_interpolation()
	_set_player_anim(player, "idle")
	if not use_entrance and is_instance_valid(_cargo_door):
		_cargo_door.visible = true
		_cargo_door.position.y = _cargo_door_closed_y
		_cargo_door.scale.y = 1.0
		_cargo_door_open = false

	if _active_tween != null and _active_tween.is_valid():
		_active_tween.kill()
	var tw := create_tween()
	tw.set_process_mode(Tween.TWEEN_PROCESS_PHYSICS)
	_active_tween = tw
	tw.tween_interval(0.12)
	if not use_entrance and is_instance_valid(_cargo_door):
		tw.tween_callback(func() -> void: AudioHub.play_sfx("sounds_hydraulic_door", -3.0))
		tw.tween_property(_cargo_door, "position:y", _cargo_door_closed_y + 1.88, 0.48).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
		tw.parallel().tween_property(_cargo_door, "scale:y", 0.04, 0.48).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_OUT)
		tw.tween_callback(func() -> void:
			_cargo_door.visible = false
			_cargo_door_open = true
		)
	else:
		tw.tween_callback(func() -> void: AudioHub.play_sfx("sounds_hydraulic_door", -4.0))
	tw.tween_callback(func() -> void: _set_player_anim(player, "walk"))
	tw.tween_property(player, "global_position", hall_p, 0.48).set_trans(Tween.TRANS_SINE)
	tw.tween_callback(func() -> void: _set_player_anim(player, "idle"))
	if not use_entrance and is_instance_valid(_cargo_door):
		tw.tween_callback(func() -> void:
			AudioHub.play_sfx("sounds_hydraulic_door", -5.0)
			_cargo_door.visible = true
		)
		tw.tween_property(_cargo_door, "position:y", _cargo_door_closed_y, 0.42).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN)
		tw.parallel().tween_property(_cargo_door, "scale:y", 1.0, 0.42).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN)
		tw.tween_callback(func() -> void: _cargo_door_open = false)
	tw.tween_callback(func() -> void:
		_in_cabin = false
		InputHub.set_gameplay_blocked(false)
	)


func play_elevator_ride(player: Node3D, going_down: bool, on_complete: Callable, use_entrance: bool = false) -> void:
	if _riding:
		return
	_riding = true
	InputHub.set_gameplay_blocked(true)
	if _active_tween != null and _active_tween.is_valid():
		_active_tween.kill()
	var cam := get_viewport().get_camera_3d()
	var tw := create_tween()
	tw.set_process_mode(Tween.TWEEN_PROCESS_PHYSICS)
	_active_tween = tw

	if floor_idx == 0 and _elev_root != null:
		var cabin_p := get_surface_cabin_pos()
		if is_instance_valid(player):
			tw.tween_callback(func() -> void:
				player.rotation.y = PI
				_set_player_anim(player, "walk")
			)
			tw.tween_property(player, "global_position", cabin_p, 0.42).set_trans(Tween.TRANS_SINE)
			tw.tween_callback(func() -> void: _set_player_anim(player, "idle"))
			tw.tween_property(player, "rotation:y", 0.0, 0.18).set_trans(Tween.TRANS_SINE)
		var dur := float(_elev_anim.get("duration", 7.267))
		if not _elev_anim.is_empty():
			tw.tween_callback(func() -> void: AudioHub.play_sfx("sounds_hydraulic_door", -3.0))
			tw.tween_method(apply_surface_pose, dur, dur * 0.78, 0.46).set_trans(Tween.TRANS_SINE)
		tw.tween_callback(func() -> void:
			AudioHub.play_sfx("sounds_other_open_bunker_alpha", -4.0)
			if cam is IsoCamera:
				(cam as IsoCamera).add_shake(0.32)
		)
		var start_y := _elev_root.position.y
		tw.tween_property(_elev_root, "position:y", start_y - 2.35, 0.65).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_IN)
		if is_instance_valid(player):
			tw.parallel().tween_property(player, "global_position:y", -2.35, 0.65).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_IN)
	elif use_entrance:
		var in_yaw := atan2(-_entrance_out_dir.x, -_entrance_out_dir.z)
		var out_yaw := atan2(_entrance_out_dir.x, _entrance_out_dir.z)
		if is_instance_valid(player):
			tw.tween_callback(func() -> void:
				player.rotation.y = in_yaw
				_set_player_anim(player, "walk")
			)
			tw.tween_property(player, "global_position", _entrance_cabin_pos, 0.45).set_trans(Tween.TRANS_SINE)
			tw.tween_callback(func() -> void: _set_player_anim(player, "idle"))
			tw.tween_property(player, "rotation:y", _shortest_target_angle(in_yaw, out_yaw), 0.18).set_trans(Tween.TRANS_SINE)
		tw.tween_callback(func() -> void:
			AudioHub.play_sfx("sounds_bunker_bravo_elevator2", -3.0)
			if cam is IsoCamera:
				(cam as IsoCamera).add_shake(0.24)
		)
		tw.tween_interval(0.45)
	else:
		# Underground Cargo Elevator: if not already inside cabin, open gate & walk inside first!
		if not _in_cabin:
			var out_yaw := atan2(_cargo_out_dir.x, _cargo_out_dir.z)
			var in_yaw := atan2(-_cargo_out_dir.x, -_cargo_out_dir.z)
			if is_instance_valid(_cargo_door) and not _cargo_door_open:
				tw.tween_callback(func() -> void: AudioHub.play_sfx("sounds_hydraulic_door", -3.0))
				tw.tween_property(_cargo_door, "position:y", _cargo_door_closed_y + 1.88, 0.44).set_trans(Tween.TRANS_SINE)
				tw.parallel().tween_property(_cargo_door, "scale:y", 0.04, 0.44).set_trans(Tween.TRANS_SINE)
				tw.tween_callback(func() -> void:
					_cargo_door.visible = false
					_cargo_door_open = true
				)
			if is_instance_valid(player):
				tw.tween_callback(func() -> void:
					player.rotation.y = in_yaw
					_set_player_anim(player, "walk")
				)
				tw.tween_property(player, "global_position", _cargo_cabin_pos, 0.42).set_trans(Tween.TRANS_SINE)
				tw.tween_callback(func() -> void: _set_player_anim(player, "idle"))
				tw.tween_property(player, "rotation:y", _shortest_target_angle(in_yaw, out_yaw), 0.16).set_trans(Tween.TRANS_SINE)
		# Slide steel cargo gate DOWN shut behind the survivor
		if is_instance_valid(_cargo_door):
			tw.tween_callback(func() -> void:
				AudioHub.play_sfx("sounds_hydraulic_door", -3.0)
				_cargo_door.visible = true
			)
			tw.tween_property(_cargo_door, "position:y", _cargo_door_closed_y, 0.45).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN)
			tw.parallel().tween_property(_cargo_door, "scale:y", 1.0, 0.45).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN)
			tw.tween_callback(func() -> void: _cargo_door_open = false)
		tw.tween_callback(func() -> void:
			AudioHub.play_sfx("sounds_other_open_bunker_alpha" if going_down else "sounds_bunker_bravo_elevator2", -4.0)
			if cam is IsoCamera:
				(cam as IsoCamera).add_shake(0.26)
		)
		tw.tween_interval(0.50)

	tw.tween_callback(func() -> void:
		_riding = false
		_in_cabin = false
		InputHub.set_gameplay_blocked(false)
		if on_complete.is_valid():
			on_complete.call()
	)


func set_cargo_door_open_immediate(opened: bool) -> void:
	_cargo_door_open = opened
	if is_instance_valid(_cargo_door):
		_cargo_door.visible = not opened
		_cargo_door.position.y = _cargo_door_closed_y + (1.88 if opened else 0.0)
		_cargo_door.scale.y = 0.04 if opened else 1.0


func cancel_active_sequence() -> void:
	if _active_tween != null and _active_tween.is_valid():
		_active_tween.kill()
	_riding = false
	_in_cabin = false
	InputHub.set_gameplay_blocked(false)


func is_cargo_door_open() -> bool:
	return _cargo_door_open


func get_cargo_cabin_pos() -> Vector3:
	return _cargo_cabin_pos


func get_cargo_hall_pos() -> Vector3:
	return _cargo_hall_pos


func play_surface_stuck_shake() -> void:
	if _elev_root == null:
		return
	var cam := get_viewport().get_camera_3d()
	if cam is IsoCamera:
		(cam as IsoCamera).add_shake(0.28)
	var base_y := _elev_root.position.y
	var tw := create_tween()
	tw.tween_property(_elev_root, "position:y", base_y + 0.08, 0.09)
	tw.tween_property(_elev_root, "position:y", base_y, 0.12)


func _process(delta: float) -> void:
	if not _anim_playing:
		return
	var dur := float(_elev_anim.get("duration", 7.267))
	_anim_t = minf(dur, _anim_t + delta)
	apply_surface_pose(_anim_t)
	if _anim_t >= dur:
		_anim_playing = false
		WorldState.bunker_unlocked = true
		if _elev_interact != null:
			_elev_interact.enabled = true
		var cam := get_viewport().get_camera_3d()
		if cam is IsoCamera:
			(cam as IsoCamera).clear_cinematic_focus()
		EventBus.toast_requested.emit("Лифт готов! Подойдите к кабине для спуска.")
		EventBus.bunker_state_changed.emit()


func apply_surface_pose(t: float) -> void:
	var tracks: Dictionary = _elev_anim.get("tracks", {}) as Dictionary
	var dt := maxf(0.01, float(_elev_anim.get("dt", 0.1)))
	var idx_f := t / dt
	var i0 := int(floor(idx_f))
	var frac := idx_f - float(i0)
	for pname in _elev_parts.keys():
		if not tracks.has(pname):
			continue
		var tr := tracks[pname] as Dictionary
		var plist: Array = tr.get("pos", [])
		var rlist: Array = tr.get("rot", [])
		if plist.is_empty():
			continue
		var k0 := clampi(i0, 0, plist.size() - 1)
		var k1 := clampi(i0 + 1, 0, plist.size() - 1)
		var p0a: Array = plist[k0]
		var p1a: Array = plist[k1]
		var p := Vector3(float(p0a[0]), float(p0a[1]), float(p0a[2])).lerp(Vector3(float(p1a[0]), float(p1a[1]), float(p1a[2])), frac)
		var r0a: Array = rlist[k0]
		var r1a: Array = rlist[k1]
		var q0 := Quaternion(float(r0a[0]), float(r0a[1]), float(r0a[2]), float(r0a[3])).normalized()
		var q1 := Quaternion(float(r1a[0]), float(r1a[1]), float(r1a[2]), float(r1a[3])).normalized()
		var node := _elev_parts[pname] as Node3D
		node.position = p
		node.quaternion = q0.slerp(q1, frac)


func setup_underground(p_floor: int, spec: Dictionary, from_floor: int = -1) -> Vector3:
	name = "BunkerElevators"
	floor_idx = p_floor
	var spawn_pos := Vector3.ZERO
	var seen_kinds: Dictionary = {}
	var pspawns: Dictionary = spec.get("player_spawns", {}) as Dictionary

	for el_v in (spec.get("elevators", []) as Array):
		if not (el_v is Dictionary):
			continue
		var el := el_v as Dictionary
		var kind := str(el.get("kind", "cargo"))
		var tp: Array = el.get("target_pos", el.get("pos", [0.0, 0.0, 0.0]))
		var pos := Vector3(float(tp[0]), 0.0, float(tp[2]))

		# Mount real APK animated corrugated steel cargo gate (Elevatro_03_mesh_door)
		if kind == "cargo" and _cargo_door == null and el.has("door_local") and el["door_local"] is Dictionary:
			var dl := el["door_local"] as Dictionary
			var dmesh := AssetRegistry.get_scene_mesh(str(dl.get("mesh_local", "cargo_elevator_door")))
			if dmesh != null:
				var dmi := MeshInstance3D.new()
				dmi.name = "CargoElevatorDoor"
				dmi.mesh = dmesh
				dmi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
				var mats: Array = dl.get("mats", []) as Array
				if not mats.is_empty():
					var mat := MaterialFactory.get_material(str(mats[0]))
					if mat != null:
						for si in range(dmesh.get_surface_count()):
							dmi.set_surface_override_material(si, mat)
				var dpa: Array = dl.get("pos", [pos.x, 0.0, pos.z]) as Array
				var dqa: Array = dl.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
				var dsa: Array = dl.get("scale", [1.0, 1.0, 1.0]) as Array
				dmi.position = Vector3(float(dpa[0]), float(dpa[1]), float(dpa[2]))
				dmi.quaternion = Quaternion(float(dqa[0]), float(dqa[1]), float(dqa[2]), float(dqa[3])).normalized()
				dmi.scale = Vector3(float(dsa[0]), float(dsa[1]), float(dsa[2]))
				_add_cargo_door_industrial_trim(dmi)
				add_child(dmi)
				_cargo_door = dmi
				_cargo_door_closed_y = dmi.position.y
				_cargo_door_open = false

		var key := "%s_%d_%d" % [kind, int(round(pos.x * 0.5)), int(round(pos.z * 0.5))]
		if seen_kinds.has(key):
			continue
		seen_kinds[key] = true

		if kind == "cargo":
			var sp_key := "lift_bunker" if pspawns.has("lift_bunker") else "lift_ground"
			var hall_p := pos + Vector3(0.0, 0.0, -1.2)
			if pspawns.has(sp_key) and pspawns[sp_key] is Dictionary:
				var spa: Array = (pspawns[sp_key] as Dictionary).get("pos", [hall_p.x, 0.0, hall_p.z]) as Array
				hall_p = Vector3(float(spa[0]), 0.0, float(spa[2]))
			var out_v := hall_p - pos
			out_v.y = 0.0
			_cargo_out_dir = out_v.normalized() if out_v.length_squared() > 0.04 else (Vector3(1.0, 0.0, 0.0) if p_floor == 1 else Vector3(0.0, 0.0, -1.0))
			_cargo_hall_pos = hall_p
			_cargo_cabin_pos = pos - _cargo_out_dir * 0.42
			if p_floor >= 2 or (p_floor == 1 and from_floor >= 2):
				spawn_pos = _cargo_hall_pos
		elif p_floor == 1 and kind == "entrance":
			var ehall := Vector3(9.0, 0.0, 4.0)
			if pspawns.has("lift_ground") and pspawns["lift_ground"] is Dictionary:
				var epa: Array = (pspawns["lift_ground"] as Dictionary).get("pos", [9.0, 0.0, 4.0]) as Array
				ehall = Vector3(float(epa[0]), 0.0, float(epa[2]))
			var eout := ehall - pos
			eout.y = 0.0
			_entrance_out_dir = eout.normalized() if eout.length_squared() > 0.04 else Vector3(0.0, 0.0, -1.0)
			_entrance_hall_pos = ehall
			_entrance_cabin_pos = pos - _entrance_out_dir * 0.85
			if from_floor <= 0:
				spawn_pos = _entrance_hall_pos

		var ic := InteractableComp.new()
		ic.interact_id = "elev_%d_%s" % [p_floor, kind]
		ic.interact_kind = "elevator"
		ic.display_name = "Выйти на поверхность" if (p_floor == 1 and kind == "entrance") else "Лифт (выбор этажа)"
		ic.radius = 2.6
		ic.ring_radius = 0.72
		ic.position = pos + (_cargo_out_dir * 1.55 if kind == "cargo" else _entrance_out_dir * 1.05)
		ic.add_to_group("interactables")
		add_child(ic)
		ic.interacted.connect(func(_actor: Node3D) -> void:
			if p_floor == 1 and kind == "entrance":
				EventBus.modal_opened.emit("bunker_surface_exit")
			else:
				lift_requested.emit(p_floor)
		)

	return spawn_pos


static func _set_player_anim(player: Node3D, anim_name: String) -> void:
	if not is_instance_valid(player):
		return
	if player.has_method("play_scripted_anim"):
		player.call("play_scripted_anim", anim_name)
	elif player.get("anim_player") is AnimationPlayer:
		var ap := player.get("anim_player") as AnimationPlayer
		if ap.has_animation(anim_name):
			ap.play(anim_name, 0.10)


static func _add_cargo_door_industrial_trim(door_mesh: MeshInstance3D) -> void:
	# Adds crisp recessed steel shutter ribs + yellow-black hazard bottom sill onto the APK door mesh
	var rib_mat := StandardMaterial3D.new()
	rib_mat.albedo_color = Color(0.24, 0.27, 0.28)
	rib_mat.roughness = 0.72
	rib_mat.metallic = 0.35
	var haz_mat := StandardMaterial3D.new()
	haz_mat.albedo_color = Color(0.76, 0.58, 0.14)
	haz_mat.roughness = 0.75
	for ry in [0.48, 0.96, 1.44, 1.90]:
		var bar := MeshInstance3D.new()
		var bm := BoxMesh.new()
		bm.size = Vector3(0.035, 0.055, 2.22)
		bar.mesh = bm
		bar.material_override = rib_mat
		bar.position = Vector3(0.055, ry, 0.99)
		door_mesh.add_child(bar)
	var sill := MeshInstance3D.new()
	var sm := BoxMesh.new()
	sm.size = Vector3(0.04, 0.14, 2.24)
	sill.mesh = sm
	sill.material_override = haz_mat
	sill.position = Vector3(0.052, 0.10, 0.99)
	door_mesh.add_child(sill)


static func _shortest_target_angle(from_rad: float, to_rad: float) -> float:
	var diff := wrapf(to_rad - from_rad, -PI, PI)
	return from_rad + diff
