class_name BunkerElevators
extends Node3D
## Surface 5-part animated outdoor_bunker_elevator_open (7.267s) & underground Lobby/Cargo elevators.

signal lift_requested(from_floor: int)
signal keypad_requested()

var floor_idx: int = 0
var _elev_root: Node3D = null
var _elev_parts: Dictionary = {}
var _elev_anim: Dictionary = {}
var _anim_playing: bool = false
var _anim_t: float = 0.0
var _riding: bool = false
var _elev_interact: InteractableComp = null
var _underground_doors: Array[MeshInstance3D] = []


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

	# Pose immediately at closed (t=0) or open (t=dur) depending on WorldState.bunker_unlocked
	var dur := float(_elev_anim.get("duration", 7.267))
	apply_surface_pose(dur if WorldState.bunker_unlocked else 0.0)

	# Surface Keypad Terminal at exact APK BunkerComputer position (-4.62, 0.0, 3.32) inside bunker hall!
	var term_ic := InteractableComp.new()
	term_ic.interact_id = "bunker_surface_keypad"
	term_ic.interact_kind = "terminal"
	term_ic.display_name = "Терминал бункера «Альфа»"
	term_ic.radius = 2.6
	term_ic.ring_radius = 0.85
	term_ic.position = Vector3(-4.62, 0.0, 3.32)
	term_ic.add_to_group("interactables")
	add_child(term_ic)
	term_ic.interacted.connect(func(_actor: Node3D) -> void: keypad_requested.emit())

	# Surface Elevator entry trigger (enabled once bunker_unlocked!)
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
		return _elev_root.position + Vector3(0.0, 0.0, 2.3)
	return Vector3(1.0, 0.0, 6.3)


func play_surface_arrival_doors() -> void:
	if _elev_anim.is_empty():
		return
	var dur := float(_elev_anim.get("duration", 7.267))
	# Start at risen cabin with doors shut (~82% of clip), smoothly slide doors open!
	var t_start := dur * 0.80
	apply_surface_pose(t_start)
	AudioHub.play_sfx("sounds_hydraulic_door", -3.0)
	var tw := create_tween()
	tw.tween_method(apply_surface_pose, t_start, dur, 0.65).set_trans(Tween.TRANS_SINE)


func play_surface_open_animation() -> void:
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


func play_elevator_ride(player: Node3D, going_down: bool, on_complete: Callable) -> void:
	if _riding:
		return
	_riding = true
	InputHub.set_gameplay_blocked(true)
	AudioHub.play_sfx("sounds_hydraulic_door", -3.0)
	var cam := get_viewport().get_camera_3d()
	var tw := create_tween()
	if floor_idx == 0 and _elev_root != null:
		# Step into surface elevator cabin, close doors, lower cabin into shaft!
		if is_instance_valid(player):
			tw.tween_property(player, "global_position", _elev_root.global_position + Vector3(0.0, 0.0, 0.25), 0.35).set_trans(Tween.TRANS_SINE)
		var dur := float(_elev_anim.get("duration", 7.267))
		if not _elev_anim.is_empty():
			tw.tween_method(apply_surface_pose, dur, dur * 0.78, 0.45).set_trans(Tween.TRANS_SINE)
		tw.tween_callback(func() -> void:
			AudioHub.play_sfx("sounds_other_open_bunker_alpha", -4.0)
			if cam is IsoCamera:
				(cam as IsoCamera).add_shake(0.32)
		)
		var start_y := _elev_root.position.y
		tw.tween_property(_elev_root, "position:y", start_y - 2.35, 0.65).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_IN)
		if is_instance_valid(player):
			tw.parallel().tween_property(player, "global_position:y", -2.35, 0.65).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_IN)
	else:
		# Underground elevator door slide + cabin rumble transition!
		tw.tween_callback(func() -> void:
			AudioHub.play_sfx("sounds_other_open_bunker_alpha", -5.0)
			if cam is IsoCamera:
				(cam as IsoCamera).add_shake(0.28)
		)
		for dm in _underground_doors:
			if is_instance_valid(dm):
				tw.parallel().tween_property(dm, "position:y", dm.position.y + (-0.25 if going_down else 0.25), 0.55).set_trans(Tween.TRANS_SINE)
		tw.tween_interval(0.75)
	tw.tween_callback(func() -> void:
		_riding = false
		InputHub.set_gameplay_blocked(false)
		if on_complete.is_valid():
			on_complete.call()
	)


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


func setup_underground(p_floor: int, spec: Dictionary) -> Vector3:
	name = "BunkerElevators"
	floor_idx = p_floor
	var spawn_pos := Vector3(0.0, 0.0, 0.0)
	var seen_kinds: Dictionary = {}

	for el_v in (spec.get("elevators", []) as Array):
		if not (el_v is Dictionary):
			continue
		var el := el_v as Dictionary
		var kind := str(el.get("kind", "cargo"))
		var tp: Array = el.get("target_pos", el.get("pos", [0.0, 0.0, 0.0]))
		var pos := Vector3(float(tp[0]), 0.0, float(tp[2]))

		# Render elevator door mesh if present
		if el.has("door") and el["door"] is Dictionary:
			var dmi := SceneAssembler.build_render_item(el["door"] as Dictionary, self, true)
			if dmi != null:
				_underground_doors.append(dmi)

		# Avoid duplicate overlapping triggers of the same elevator kind
		var key := "%s_%d_%d" % [kind, int(round(pos.x * 0.5)), int(round(pos.z * 0.5))]
		if seen_kinds.has(key):
			continue
		seen_kinds[key] = true

		# Spawn player in front of Entrance elevator on Lobby, or 1.2m clear of Cargo elevator wall on Floors 2-4!
		if p_floor == 1 and kind == "entrance":
			spawn_pos = pos
		elif p_floor >= 2 and kind == "cargo":
			spawn_pos = pos + Vector3(0.0, 0.0, -1.2)

		var ic := InteractableComp.new()
		ic.interact_id = "elev_%d_%s" % [p_floor, kind]
		ic.interact_kind = "elevator"
		ic.display_name = "Выйти на поверхность" if (p_floor == 1 and kind == "entrance") else "Лифт (выбор этажа)"
		ic.radius = 2.6
		ic.ring_radius = 1.15
		ic.position = pos
		ic.add_to_group("interactables")
		add_child(ic)
		ic.interacted.connect(func(_actor: Node3D) -> void:
			if p_floor == 1 and kind == "entrance":
				EventBus.modal_opened.emit("bunker_surface_exit")
			else:
				lift_requested.emit(p_floor)
		)

	return spawn_pos
