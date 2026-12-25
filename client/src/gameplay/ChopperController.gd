class_name ChopperController
extends CharacterBody3D
## Faithful drivable LDoE Chopper controller porting DynamicMotorcyclePhysicsController (RVA 0x4A60980),
## DriveBikeLocationAction (RVA 0x454F664), HighDeltaImpulseCutter (RVA 0x4A585A4),
## TransportToCharacterImpactReactionLocationAction (RVA 0x45B77DC), GetOnTransportPointController, and BoxSlotController.

signal mounted_changed(is_mounted: bool, rider: PlayerController)
signal trunk_opened(chopper: ChopperController)
signal assembly_requested(chopper: ChopperController)
signal fuel_stalled()
signal zombie_rammed(enemy: Node3D, damage: int, impact_speed: float)
signal rear_cargo_changed(cargo_id: String)
signal trunk_changed()
signal request_exit_to_map_mounted()

# Physics & handling constants derived from DynamicMotorcyclePhysicsController & DriveBikeLocationAction
const MAX_FORWARD_SPEED: float = 13.5
const MAX_REVERSE_SPEED: float = 4.2
const BROKEN_MAX_SPEED: float = 3.0
const ACCEL_RATE: float = 9.5
const REVERSE_ACCEL_RATE: float = 5.5
const BRAKE_DECEL_RATE: float = 16.0
const COAST_DRAG_RATE: float = 5.0
const MAX_TURN_RATE_RAD: float = 2.85
const STEER_LERP_RATE: float = 8.5
const INPUT_DEADZONE: float = 0.001

# Exact IL2CPP DynamicMotorcyclePhysicsController::.ctor (RVA 0x4A60EBC) & UpdateBikeRoll (RVA 0x4A6035C)
const BRAKE_LERP_SPEED: float = 500.0
const MAX_BRAKE_TORQUE: float = 500.0
const MAX_ROLL_DEG: float = 12.5
const ROLL_LIMIT_DEG: float = 45.0
const ROLL_LERP_RATE: float = 5.0

# Exact IL2CPP HighDeltaImpulseCutter (RVA 0x4A585A4, 0x4A588D4)
const IMPULSE_DELTA_TRIGGER: float = 6.5
const IMPULSE_DELTA_LIMIT: float = 2.5
const ANGULAR_DELTA_TRIGGER: float = 20.0

# Fuel burn (TransportDescription::ConsumeFuel RVA 0x5B825C8)
const FUEL_PER_METER: float = 0.08
const FUEL_IDLE_PER_SEC: float = 0.02

# Zombie ramming (TransportToCharacterImpactReactionLocationAction::GetOwnerAttackDamage RVA 0x45B77DC)
const RAM_MIN_SPEED: float = 3.0
const RAM_MAX_EXCESS_SPEED: float = 12.0
const RAM_ANGULAR_DIVIDER: float = 100.0
const RAM_DAMAGE_PER_SPEED: float = 12.0
const RAM_MIN_DAMAGE: int = 12
const RAM_HIT_RADIUS: float = 1.45
const RAM_TARGET_COOLDOWN: float = 0.45
const RAM_KNOCKBACK_DIST: float = 1.4
const RAM_KILL_SLOWDOWN: float = 0.82

# Trunk & zone exit constants
const MIN_TRUNK_SLOTS: int = 4
const MAX_TRUNK_SLOTS: int = 8
const DEFAULT_TRUNK_SLOTS: int = 4
const DEFAULT_EXIT_BORDER_M: float = 24.2

# Exact IL2CPP TransportSoundController::.ctor (RVA 0x4A5B0B0) & verified packs/index.json keys
const SOUND_FADE_SEC: float = 0.35
const SFX_START_ENGINE: String = "sounds_chopper_start_engine"
const SFX_IDLE: String = "sounds_chopper_idle"
const SFX_START_RIDE: String = "sounds_chopper_start_ride"
const SFX_RIDE: String = "sounds_chopper_ride"
const SFX_STOP: String = "sounds_chopper_stop"
const SFX_DAMAGE: String = "sounds_chopper_damage"
const SFX_FUEL_OFF: String = "sounds_chopper_ride_fuel_off"
const SFX_CARGO_DROP: String = "sounds_other_chest_zombie_drop_to_chopper"
const SFX_REFUEL: String = "sounds_interface_fuel"

# Exact Unity BikeChopperDynamic DriverPlace seated over Khaki leather saddle + measured Khaki handlebar grips
const DRIVER_SEAT_OFFSET: Vector3 = Vector3(0.0, 0.03, -0.06)
const REAR_RACK_OFFSET: Vector3 = Vector3(0.0, 0.86, -0.59)
const LEFT_GRIP_LOCAL: Vector3 = Vector3(0.41, 1.07, 0.59)
const RIGHT_GRIP_LOCAL: Vector3 = Vector3(-0.41, 1.07, 0.59)


class _HandlebarIKModifier extends SkeletonModifier3D:
	## 1-to-1 port of Unity BikeDriverController.OnAnimatorIK: locks both survivor wrists onto the exact 3D bike grips.
	var chopper: ChopperController = null

	func _process_modification() -> void:
		var skel := get_skeleton()
		if skel == null or not is_instance_valid(chopper) or not chopper.is_mounted or chopper.visual_root == null:
			return
		var steer_yaw := clampf(chopper._steer_input * 0.24, -0.26, 0.26)
		var pivot := Vector3(0.0, 1.07, 0.68)
		var rot_b := Basis(Vector3.UP, steer_yaw)
		var l_local := pivot + rot_b * (ChopperController.LEFT_GRIP_LOCAL - pivot)
		var r_local := pivot + rot_b * (ChopperController.RIGHT_GRIP_LOCAL - pivot)
		var l_world := chopper.visual_root.to_global(l_local)
		var r_world := chopper.visual_root.to_global(r_local)
		_solve_two_bone(skel, "L_arm_1_jnt", "L_arm_2_jnt", "L_arm_3_jnt", skel.to_local(l_world), 1.0)
		_solve_two_bone(skel, "R_arm_1_jnt", "R_arm_2_jnt", "R_arm_3_jnt", skel.to_local(r_world), -1.0)

	func _solve_two_bone(skel: Skeleton3D, u_name: String, f_name: String, h_name: String, target: Vector3, side_sign: float) -> void:
		var ui := skel.find_bone(u_name)
		var fi := skel.find_bone(f_name)
		var hi := skel.find_bone(h_name)
		if ui < 0 or fi < 0 or hi < 0:
			return
		var u_x := skel.get_bone_global_pose(ui)
		var f_x := skel.get_bone_global_pose(fi)
		var h_x := skel.get_bone_global_pose(hi)
		var p0 := u_x.origin
		var p1 := f_x.origin
		var p2 := h_x.origin
		var l1 := p0.distance_to(p1)
		var l2 := p1.distance_to(p2)
		if l1 < 0.01 or l2 < 0.01:
			return
		var to_t := target - p0
		var max_reach := l1 + l2 - 0.006
		var min_reach := absf(l1 - l2) + 0.015
		var d := clampf(to_t.length(), min_reach, max_reach)
		if d < 0.001:
			return
		var dir_t := to_t.normalized()
		var cos_a := clampf((l1 * l1 + d * d - l2 * l2) / (2.0 * l1 * d), -1.0, 1.0)
		var sin_a := sqrt(maxf(0.0, 1.0 - cos_a * cos_a))
		# Natural motorcycle rider elbow pole: slightly outward, downward, and slightly back
		var pole_vec := Vector3(side_sign * 0.42, -0.78, -0.35)
		var bend_dir := pole_vec - dir_t * pole_vec.dot(dir_t)
		if bend_dir.length_squared() < 1e-6:
			bend_dir = Vector3(side_sign, -1.0, 0.0)
		bend_dir = bend_dir.normalized()
		var elbow := p0 + dir_t * (l1 * cos_a) + bend_dir * (l1 * sin_a)

		var old_u := (p1 - p0).normalized()
		var new_u := (elbow - p0).normalized()
		var q1 := Quaternion(old_u, new_u)
		var b1 := Basis(q1) * u_x.basis
		skel.set_bone_global_pose(ui, Transform3D(b1, p0))

		var p2_after_u := elbow + q1 * (p2 - p1)
		var old_f := (p2_after_u - elbow).normalized()
		var new_f := (target - elbow).normalized()
		var q2 := Quaternion(old_f, new_f)
		var b2 := Basis(q2) * (Basis(q1) * f_x.basis)
		skel.set_bone_global_pose(fi, Transform3D(b2, elbow))

		var bh := Basis(q2) * (Basis(q1) * h_x.basis)
		skel.set_bone_global_pose(hi, Transform3D(bh, target))
const DISMOUNT_SIDE_OFFSETS := [
	Vector3(-1.45, 0.0, 0.0),
	Vector3(1.45, 0.0, 0.0),
	Vector3(0.0, 0.0, -2.05),
	Vector3(0.0, 0.0, 2.25),
]

const _DragBox := preload("res://src/gameplay/DragBoxCarrier.gd")

@export var camera_yaw_deg: float = 45.0
@export var exit_border_m: float = DEFAULT_EXIT_BORDER_M

var is_mounted: bool = false
var is_broken: bool = false
var forward_speed: float = 0.0
var angular_speed_deg: float = 0.0
var drive_speed_normalized: float = 0.0
var rear_cargo_id: String = ""
var mesh_name_loaded: String = ""

var vfx_pool: VfxPool = null
var visual_root: Node3D = null
var chassis_mesh: MeshInstance3D = null
var driver_seat_mount: Node3D = null
var rear_cargo_mount: Node3D = null
var seat_interact: InteractableComp = null
var trunk_interact: InteractableComp = null

var _rider: PlayerController = null
var _rider_saved_layer: int = 4
var _rider_saved_mask: int = 3
var _rider_saved_col: CollisionShape3D = null
var _rider_col_was_disabled: bool = false

var _trunk_capacity: int = DEFAULT_TRUNK_SLOTS
var _trunk_slots: Array[Dictionary] = []
var _trunk_backing_dict: Dictionary = {}
var _has_backing_dict: bool = false
var _trunk_backing_arr: Array = []
var _has_backing_arr: bool = false

var _rear_cargo_visual: Node3D = null
var _col_shape: CollisionShape3D = null
var _engine_player: AudioStreamPlayer3D = null
var _engine_playing_ride: bool = false

var _steer_input: float = 0.0
var _brake_torque: float = 0.0
var _roll_deg: float = 0.0
var _prev_velocity: Vector3 = Vector3.ZERO
var _mount_debounce: float = 0.0
var _impact_sfx_cd: float = 0.0
var _stalled_notified: bool = false
var _exited_border: bool = false
var _ram_cooldowns: Dictionary = {}

var _manual_control_active: bool = false
var _manual_throttle: float = 0.0
var _manual_steer: float = 0.0
var _rider_anim: String = ""
var _dust_timer: float = 0.0
var _ik_mod: _HandlebarIKModifier = null


func _ready() -> void:
	name = "Chopper"
	physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	collision_layer = 16
	collision_mask = 1 | 2
	add_to_group("vehicles")
	add_to_group("chopper")

	_ensure_trunk_size()
	_build_visuals_and_collision()
	_build_interactables()
	_build_engine_audio()

	if not InputHub.action_triggered.is_connected(_on_input_action):
		InputHub.action_triggered.connect(_on_input_action)
	_refresh_interact_labels()


func setup(p_vfx: VfxPool = null, trunk_store: Variant = null, trunk_capacity: int = DEFAULT_TRUNK_SLOTS) -> void:
	vfx_pool = p_vfx
	_trunk_capacity = clampi(trunk_capacity, MIN_TRUNK_SLOTS, MAX_TRUNK_SLOTS)
	_has_backing_dict = false
	_has_backing_arr = false

	if trunk_store is Dictionary:
		_trunk_backing_dict = trunk_store as Dictionary
		_has_backing_dict = true
		if _trunk_backing_dict.has("capacity"):
			_trunk_capacity = clampi(int(_trunk_backing_dict["capacity"]), MIN_TRUNK_SLOTS, MAX_TRUNK_SLOTS)
		_load_slots_from_array(_trunk_backing_dict.get("slots", []) as Array)
		var saved_cargo := str(_trunk_backing_dict.get("rear_cargo", ""))
		if not saved_cargo.is_empty() and _DragBox.is_valid_cargo(saved_cargo):
			rear_cargo_id = saved_cargo
			_rebuild_rear_cargo_visual()
		_sync_trunk_to_backing()
	elif trunk_store is Array:
		_trunk_backing_arr = trunk_store as Array
		_has_backing_arr = true
		_load_slots_from_array(_trunk_backing_arr)
		_sync_trunk_to_backing()
	else:
		_ensure_trunk_size()
	_refresh_interact_labels()


func _build_visuals_and_collision() -> void:
	if visual_root != null:
		return
	visual_root = Node3D.new()
	visual_root.name = "ChopperVisualRoot"
	add_child(visual_root)

	var bike_mesh := AssetRegistry.get_mesh("Khaki")
	if bike_mesh != null:
		mesh_name_loaded = "Khaki"
	else:
		bike_mesh = AssetRegistry.get_mesh("Army")
		if bike_mesh != null:
			mesh_name_loaded = "Army"

	chassis_mesh = MeshInstance3D.new()
	chassis_mesh.name = "ChopperChassis"
	chassis_mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
	if bike_mesh != null:
		chassis_mesh.mesh = bike_mesh
		var bmat := MaterialFactory.make_prop_material("khaki")
		for si in range(bike_mesh.get_surface_count()):
			chassis_mesh.set_surface_override_material(si, bmat)
	else:
		var fallback_box := BoxMesh.new()
		fallback_box.size = Vector3(1.10, 1.05, 2.35)
		chassis_mesh.mesh = fallback_box
		chassis_mesh.position = Vector3(0.0, 0.55, 0.40)
	visual_root.add_child(chassis_mesh)

	driver_seat_mount = Node3D.new()
	driver_seat_mount.name = "DriverSeatMount"
	driver_seat_mount.position = DRIVER_SEAT_OFFSET
	visual_root.add_child(driver_seat_mount)

	rear_cargo_mount = Node3D.new()
	rear_cargo_mount.name = "RearCargoMount"
	rear_cargo_mount.position = REAR_RACK_OFFSET
	visual_root.add_child(rear_cargo_mount)

	if not rear_cargo_id.is_empty():
		_rebuild_rear_cargo_visual()

	# BoxShape3D sized to real Khaki APK mesh AABB (X=[-0.57,0.57], Y=[-0.04,1.20], Z=[-0.80,1.74])
	_col_shape = CollisionShape3D.new()
	_col_shape.name = "ChopperCollider"
	var box := BoxShape3D.new()
	box.size = Vector3(1.10, 1.15, 2.35)
	_col_shape.shape = box
	_col_shape.position = Vector3(0.0, 0.60, 0.40)
	add_child(_col_shape)


func _build_interactables() -> void:
	if seat_interact != null:
		return
	seat_interact = InteractableComp.new()
	seat_interact.name = "MountInteract"
	seat_interact.interact_id = "chopper_mount"
	seat_interact.interact_kind = "vehicle_mount"
	seat_interact.display_name = "Сесть на чоппер"
	seat_interact.radius = 2.5
	seat_interact.ring_radius = 1.05
	seat_interact.position = Vector3(0.0, 0.0, 0.20)
	seat_interact.meta = {"chopper": self, "action": "mount"}
	seat_interact.add_to_group("interactables")
	add_child(seat_interact)
	seat_interact.interacted.connect(_on_seat_interacted)

	trunk_interact = InteractableComp.new()
	trunk_interact.name = "TrunkInteract"
	trunk_interact.interact_id = "chopper_trunk"
	trunk_interact.interact_kind = "vehicle_trunk"
	trunk_interact.display_name = AssetRegistry.tr_i2("ui_inventory_chopper_label_baggage", "Багаж")
	trunk_interact.radius = 2.5
	trunk_interact.ring_radius = 1.15
	trunk_interact.position = Vector3(0.0, 0.0, 0.42)
	trunk_interact.meta = {"chopper": self, "action": "trunk"}
	trunk_interact.add_to_group("interactables")
	add_child(trunk_interact)
	trunk_interact.interacted.connect(_on_trunk_interacted)


func _build_engine_audio() -> void:
	if DisplayServer.get_name() == "headless":
		return
	_engine_player = AudioStreamPlayer3D.new()
	_engine_player.name = "EngineLoopAudio"
	_engine_player.max_distance = 28.0
	_engine_player.unit_size = 6.0
	_engine_player.volume_db = -8.0
	add_child(_engine_player)


func _refresh_interact_labels() -> void:
	if seat_interact != null:
		seat_interact.enabled = not is_mounted
		if not WorldState.chopper_built:
			seat_interact.display_name = "%s (нужна сборка)" % AssetRegistry.tr_i2("bike_default_chopper_name", "Чоппер")
		elif WorldState.chopper_fuel <= 0.0:
			seat_interact.display_name = "%s (нет топлива)" % AssetRegistry.tr_i2("bike_default_chopper_name", "Чоппер")
		else:
			seat_interact.display_name = "Сесть на %s" % AssetRegistry.tr_i2("bike_default_chopper_name", "чоппер").to_lower()
	if trunk_interact != null:
		trunk_interact.enabled = not is_mounted
		if not WorldState.chopper_built:
			trunk_interact.display_name = "Чоппер (сборка / заправка)"
		elif has_rear_cargo():
			trunk_interact.display_name = "Багажник (%s)" % _DragBox.get_cargo_display_name(rear_cargo_id)
		else:
			trunk_interact.display_name = "%s (%d/%d)" % [
				AssetRegistry.tr_i2("ui_inventory_chopper_label_baggage", "Багаж"),
				get_used_trunk_slots(),
				_trunk_capacity,
			]


func _on_seat_interacted(actor: Node3D) -> void:
	if not (actor is PlayerController):
		return
	var pc := actor as PlayerController
	if not WorldState.chopper_built:
		assembly_requested.emit(self)
		EventBus.toast_requested.emit("Сначала соберите чоппер!")
		return
	try_mount(pc)


func _on_trunk_interacted(actor: Node3D) -> void:
	if not WorldState.chopper_built:
		assembly_requested.emit(self)
		return
	if actor is PlayerController:
		var pc := actor as PlayerController
		var carrier := pc.get_node_or_null("DragBoxCarrier")
		if carrier != null and carrier.get_script() == _DragBox and bool(carrier.call("is_carrying")):
			carrier.call("load_onto_chopper", self)
			return
	trunk_opened.emit(self)
	EventBus.modal_opened.emit("chopper_trunk:" + str(get_instance_id()))


func _on_input_action(action_name: String) -> void:
	if not is_mounted:
		return
	if action_name in ["interact", "dismount"] and _mount_debounce <= 0.0:
		dismount()


func set_manual_controls(throttle: float, steer: float, active: bool = true) -> void:
	_manual_control_active = active
	_manual_throttle = clampf(throttle, -1.0, 1.0)
	_manual_steer = clampf(steer, -1.0, 1.0)


func clear_manual_controls() -> void:
	_manual_control_active = false
	_manual_throttle = 0.0
	_manual_steer = 0.0


func get_rider() -> PlayerController:
	return _rider if is_mounted and is_instance_valid(_rider) else null


func try_mount(player: PlayerController) -> bool:
	if is_mounted or not is_instance_valid(player) or player.state == PlayerController.State.DEAD:
		return false
	if not WorldState.chopper_built:
		EventBus.toast_requested.emit("Сначала соберите чоппер!")
		assembly_requested.emit(self)
		return false
	var carrier := player.get_node_or_null("DragBoxCarrier")
	if carrier != null and carrier.get_script() == _DragBox and bool(carrier.call("is_carrying")):
		EventBus.toast_requested.emit("Сначала поставьте или погрузите тяжёлый груз!")
		return false
	if WorldState.chopper_fuel <= 0.0:
		AudioHub.play_sfx(SFX_FUEL_OFF, -2.0)
		EventBus.toast_requested.emit(AssetRegistry.tr_i2("bike_no_fuel_phrase_1", "Бензина больше нет"))
		return false

	_rider = player
	is_mounted = true
	_mount_debounce = 0.18
	_stalled_notified = false
	_exited_border = false
	collision_layer = 4

	_rider_saved_layer = player.collision_layer
	_rider_saved_mask = player.collision_mask
	_rider_saved_col = null
	for ch in player.get_children():
		if ch is CollisionShape3D:
			_rider_saved_col = ch as CollisionShape3D
			_rider_col_was_disabled = _rider_saved_col.disabled
			_rider_saved_col.disabled = true
			break
	player.collision_layer = 0
	player.collision_mask = 0
	player.velocity = Vector3.ZERO
	player.set_sneaking(false)
	player.set_auto_mode(false)
	player.nearest_interactable = null
	player.current_enemy_target = null
	if is_instance_valid(player.target_ring):
		player.target_ring.hide_ring()
	EventBus.interact_target_changed.emit(null)
	EventBus.attack_target_changed.emit(null)
	player.set_physics_process(false)
	player._attack_cd = maxf(player._attack_cd, 0.35)
	if is_instance_valid(player.hand_mount):
		player.hand_mount.visible = false
	_rider_anim = ""
	_attach_rider_ik(player)
	_sync_rider_transform()

	_refresh_interact_labels()
	AudioHub.play_sfx(SFX_START_ENGINE, -2.5)
	_start_engine_loop(false)
	mounted_changed.emit(true, player)
	return true


func dismount() -> bool:
	if not is_mounted:
		return false
	var prev_rider := _rider
	is_mounted = false
	_rider = null
	forward_speed = 0.0
	velocity = Vector3.ZERO
	_prev_velocity = Vector3.ZERO
	_steer_input = 0.0
	_roll_deg = 0.0
	if visual_root != null:
		visual_root.rotation_degrees.z = 0.0
	collision_layer = 16
	clear_manual_controls()
	_stop_engine_loop()
	AudioHub.play_sfx(SFX_STOP, -3.0)

	_detach_rider_ik()
	if is_instance_valid(prev_rider):
		var spot := _find_clear_dismount_position()
		prev_rider.global_position = spot
		prev_rider.rotation = Vector3(0.0, rotation.y, 0.0)
		prev_rider.velocity = Vector3.ZERO
		prev_rider.collision_layer = _rider_saved_layer
		prev_rider.collision_mask = _rider_saved_mask
		if is_instance_valid(_rider_saved_col):
			_rider_saved_col.disabled = _rider_col_was_disabled
		if is_instance_valid(prev_rider.hand_mount):
			prev_rider.hand_mount.visible = true
		if is_instance_valid(prev_rider.anim_player) and prev_rider.anim_player.has_animation("idle"):
			prev_rider.anim_player.play("idle", 0.12)
		prev_rider._cur_anim = "idle"
		prev_rider._attack_cd = 0.0
		prev_rider.set_physics_process(true)
	_rider_anim = ""
	_rider_saved_col = null

	_refresh_interact_labels()
	mounted_changed.emit(false, prev_rider)
	return true


func _find_clear_dismount_position() -> Vector3:
	var space: PhysicsDirectSpaceState3D = get_world_3d().direct_space_state if get_world_3d() != null else null
	var origin := Vector3(global_position.x, 0.65, global_position.z)
	for local_off in DISMOUNT_SIDE_OFFSETS:
		var world_off: Vector3 = global_transform.basis * (local_off as Vector3)
		var cand := Vector3(global_position.x + world_off.x, 0.0, global_position.z + world_off.z)
		if space == null:
			return cand
		var q := PhysicsRayQueryParameters3D.create(origin, Vector3(cand.x, 0.65, cand.z), 1 | 2)
		q.exclude = [get_rid()]
		var hit := space.intersect_ray(q)
		if hit.is_empty():
			return cand
	var fallback_off: Vector3 = global_transform.basis * Vector3(-1.45, 0.0, 0.0)
	return Vector3(global_position.x + fallback_off.x, 0.0, global_position.z + fallback_off.z)


func _attach_rider_ik(player: PlayerController) -> void:
	_detach_rider_ik()
	if not is_instance_valid(player) or player.rig.is_empty():
		return
	var skel := player.rig.get("skeleton", null) as Skeleton3D
	if skel == null:
		return
	_ik_mod = _HandlebarIKModifier.new()
	_ik_mod.name = "ChopperHandlebarIK"
	_ik_mod.chopper = self
	skel.add_child(_ik_mod)


func _detach_rider_ik() -> void:
	if is_instance_valid(_ik_mod):
		_ik_mod.queue_free()
	_ik_mod = null


func _sync_rider_transform() -> void:
	if not is_mounted or not is_instance_valid(_rider):
		return
	if driver_seat_mount != null:
		_rider.global_transform = driver_seat_mount.global_transform
	else:
		_rider.global_position = global_position + DRIVER_SEAT_OFFSET
		_rider.rotation = Vector3(0.0, rotation.y, deg_to_rad(_roll_deg))
	_rider._attack_cd = maxf(_rider._attack_cd, 0.25)

	if is_instance_valid(_rider.anim_player):
		var want := "idle_bike"
		if forward_speed > 3.5 and _steer_input > 0.42:
			want = "bike_in_left_drift"
		elif forward_speed > 3.5 and _steer_input < -0.42:
			want = "bike_in_right_drift"
		elif forward_speed > 0.55:
			want = "bike_forward_move"
		elif forward_speed < -0.35:
			want = "bike_reverse_move"
		if want != _rider_anim and _rider.anim_player.has_animation(want):
			_rider_anim = want
			_rider.anim_player.play(want, 0.10)


func apply_impact_slowdown(multiplier: float) -> void:
	var m := clampf(multiplier, 0.0, 1.0)
	forward_speed *= m
	velocity *= m


func _physics_process(delta: float) -> void:
	_mount_debounce = maxf(0.0, _mount_debounce - delta)
	_impact_sfx_cd = maxf(0.0, _impact_sfx_cd - delta)
	_tick_ram_cooldowns(delta)

	if not is_mounted:
		if absf(forward_speed) > 0.01:
			forward_speed = move_toward(forward_speed, 0.0, BRAKE_DECEL_RATE * delta)
			var h := Vector3(sin(rotation.y), 0.0, cos(rotation.y))
			velocity = h * forward_speed
			move_and_slide()
			global_position.y = 0.0
		else:
			forward_speed = 0.0
			velocity = Vector3.ZERO
		if visual_root != null:
			_roll_deg = lerpf(_roll_deg, 0.0, clampf(delta * ROLL_LERP_RATE, 0.0, 1.0))
			visual_root.rotation_degrees.z = _roll_deg
		return

	if not is_instance_valid(_rider) or _rider.state == PlayerController.State.DEAD:
		dismount()
		return

	var input_torque := 0.0
	var input_steer := 0.0
	var braking := false

	if _manual_control_active:
		input_torque = _manual_throttle
		input_steer = _manual_steer
	else:
		var stick := InputHub.get_move_vector()
		if stick.length() > INPUT_DEADZONE:
			var yaw_rad := deg_to_rad(camera_yaw_deg)
			var cam_fwd := Vector3(-sin(yaw_rad), 0.0, -cos(yaw_rad))
			var cam_right := Vector3(cos(yaw_rad), 0.0, -sin(yaw_rad))
			var world_in := cam_right * stick.x - cam_fwd * stick.y
			var mag := clampf(world_in.length(), 0.0, 1.0)
			if mag > INPUT_DEADZONE:
				var desired_dir := world_in / mag
				var bike_fwd := Vector3(sin(rotation.y), 0.0, cos(rotation.y))
				var fwd_dot := bike_fwd.dot(desired_dir)
				var target_yaw := atan2(desired_dir.x, desired_dir.z)
				var angle_err := wrapf(target_yaw - rotation.y, -PI, PI)

				if forward_speed < 1.2 and fwd_dot < -0.82:
					input_torque = -mag
					var rev_err := wrapf(atan2(-desired_dir.x, -desired_dir.z) - rotation.y, -PI, PI)
					input_steer = clampf(rev_err / deg_to_rad(55.0), -1.0, 1.0)
				elif forward_speed > 2.5 and fwd_dot < -0.55:
					braking = true
					input_steer = clampf(angle_err / deg_to_rad(55.0), -1.0, 1.0)
				else:
					input_torque = mag * clampf(0.55 + 0.45 * maxf(0.0, fwd_dot), 0.55, 1.0)
					input_steer = clampf(angle_err / deg_to_rad(55.0), -1.0, 1.0)

	var has_fuel := WorldState.chopper_fuel > 0.0
	if not has_fuel:
		input_torque = 0.0
		if not _stalled_notified:
			_stalled_notified = true
			_stop_engine_loop()
			AudioHub.play_sfx(SFX_FUEL_OFF, -2.0)
			EventBus.toast_requested.emit(AssetRegistry.tr_i2("out_of_fuel", "Закончилось топливо"))
			fuel_stalled.emit()

	var max_fwd := BROKEN_MAX_SPEED if is_broken else MAX_FORWARD_SPEED
	var max_rev := minf(MAX_REVERSE_SPEED, BROKEN_MAX_SPEED) if is_broken else MAX_REVERSE_SPEED
	var max_spd := max_fwd if input_torque >= 0.0 else max_rev

	if not braking and absf(input_torque) > INPUT_DEADZONE:
		if (input_torque > 0.0 and forward_speed < -0.2) or (input_torque < 0.0 and forward_speed > 0.2):
			braking = true

	if braking:
		_brake_torque = lerpf(_brake_torque, MAX_BRAKE_TORQUE, clampf(BRAKE_LERP_SPEED * delta, 0.0, 1.0))
		var decel := BRAKE_DECEL_RATE * (_brake_torque / MAX_BRAKE_TORQUE)
		forward_speed = move_toward(forward_speed, 0.0, decel * delta)
	elif absf(input_torque) > INPUT_DEADZONE and has_fuel:
		_brake_torque = 0.0
		var speed_frac := clampf(absf(forward_speed) / maxf(0.1, max_spd), 0.0, 1.0)
		var torque_curve := clampf(1.15 - 0.55 * speed_frac, 0.25, 1.15)
		var accel := ACCEL_RATE if input_torque > 0.0 else REVERSE_ACCEL_RATE
		var target_spd := input_torque * max_spd
		forward_speed = move_toward(forward_speed, target_spd, accel * absf(input_torque) * torque_curve * delta)
	else:
		_brake_torque = 0.0
		forward_speed = move_toward(forward_speed, 0.0, COAST_DRAG_RATE * delta)

	_steer_input = move_toward(_steer_input, clampf(input_steer, -1.0, 1.0), STEER_LERP_RATE * delta)
	var min_turn := 0.28 if (absf(input_torque) > 0.05 and has_fuel) else 0.0
	var speed_turn_scale := clampf(absf(forward_speed) / 2.2, min_turn, 1.0)
	var rev_sign := -1.0 if forward_speed < -0.15 else 1.0
	var yaw_delta := _steer_input * MAX_TURN_RATE_RAD * speed_turn_scale * rev_sign * delta
	var max_yaw_step := deg_to_rad(ANGULAR_DELTA_TRIGGER)
	yaw_delta = clampf(yaw_delta, -max_yaw_step, max_yaw_step)
	rotation.y = wrapf(rotation.y + yaw_delta, -PI, PI)
	angular_speed_deg = absf(rad_to_deg(yaw_delta)) / maxf(delta, 0.0001)

	drive_speed_normalized = clampf(absf(forward_speed) / MAX_FORWARD_SPEED, 0.0, 1.0)
	if visual_root != null:
		var target_roll := clampf(-(_steer_input * MAX_TURN_RATE_RAD) * MAX_ROLL_DEG * drive_speed_normalized, -ROLL_LIMIT_DEG, ROLL_LIMIT_DEG)
		_roll_deg = lerpf(_roll_deg, target_roll, clampf(delta * ROLL_LERP_RATE, 0.0, 1.0))
		visual_root.rotation_degrees.z = _roll_deg

	var heading := Vector3(sin(rotation.y), 0.0, cos(rotation.y))
	velocity = heading * forward_speed
	var pos_before := global_position
	move_and_slide()
	global_position.y = 0.0

	var moved_vec := Vector3(global_position.x - pos_before.x, 0.0, global_position.z - pos_before.z)
	var dist_moved := moved_vec.length()
	var actual_vel := moved_vec / maxf(delta, 0.0001)

	# HighDeltaImpulseCutter (RVA 0x4A585A4): clamp collision velocity spikes
	if get_slide_collision_count() > 0:
		var vel_delta := actual_vel - _prev_velocity
		if vel_delta.length() > IMPULSE_DELTA_TRIGGER:
			if actual_vel.length_squared() > _prev_velocity.length_squared():
				var cut_dir := (_prev_velocity - actual_vel).normalized()
				actual_vel = _prev_velocity + cut_dir * IMPULSE_DELTA_LIMIT
			if _impact_sfx_cd <= 0.0:
				_impact_sfx_cd = 0.40
				AudioHub.play_sfx(SFX_DAMAGE, -3.0)
				var cam := get_viewport().get_camera_3d() if get_viewport() != null else null
				if cam is IsoCamera:
					(cam as IsoCamera).add_shake(0.18)
		forward_speed = clampf(actual_vel.dot(heading), -max_rev, max_fwd)
		velocity = actual_vel
	_prev_velocity = velocity

	# Fuel consumption proportional to distance driven
	if has_fuel:
		var fuel_mult := WorldState.perks.get_fuel_cost_multiplier() if WorldState.perks != null else 1.0
		var fuel_used := dist_moved * FUEL_PER_METER * fuel_mult
		if absf(input_torque) > INPUT_DEADZONE:
			fuel_used += FUEL_IDLE_PER_SEC * delta * fuel_mult
		if fuel_used > 0.0:
			WorldState.chopper_fuel = maxf(0.0, WorldState.chopper_fuel - fuel_used)
			if WorldState.chopper_fuel <= 0.0 and not _stalled_notified:
				_stalled_notified = true
				_stop_engine_loop()
				AudioHub.play_sfx(SFX_FUEL_OFF, -2.0)
				EventBus.toast_requested.emit(AssetRegistry.tr_i2("out_of_fuel", "Закончилось топливо"))
				fuel_stalled.emit()

	_sync_rider_transform()
	_check_zombie_ramming()
	_update_engine_audio()

	if not _exited_border and (absf(global_position.x) >= exit_border_m or absf(global_position.z) >= exit_border_m):
		_exited_border = true
		request_exit_to_map_mounted.emit()


func _tick_ram_cooldowns(delta: float) -> void:
	if _ram_cooldowns.is_empty():
		return
	var expired: Array = []
	for k in _ram_cooldowns.keys():
		var rem := float(_ram_cooldowns[k]) - delta
		if rem <= 0.0:
			expired.append(k)
		else:
			_ram_cooldowns[k] = rem
	for k in expired:
		_ram_cooldowns.erase(k)


func _check_zombie_ramming() -> void:
	var cur_spd := maxf(absf(forward_speed), Vector2(velocity.x, velocity.z).length())
	if cur_spd < RAM_MIN_SPEED:
		return
	var heading := Vector3(sin(rotation.y), 0.0, cos(rotation.y))
	var hit_center := global_position + heading * 0.45

	for n in get_tree().get_nodes_in_group("enemies"):
		if not (n is Node3D):
			continue
		var en := n as Node3D
		if not en.has_method("is_alive_enemy") or not bool(en.call("is_alive_enemy")):
			continue
		var eid := en.get_instance_id()
		if _ram_cooldowns.has(eid):
			continue
		var d := Vector2(en.global_position.x - hit_center.x, en.global_position.z - hit_center.z).length()
		if d > RAM_HIT_RADIUS:
			continue

		var target_vel := (en as CharacterBody3D).velocity if en is CharacterBody3D else Vector3.ZERO
		var rel_speed := Vector2(velocity.x - target_vel.x, velocity.z - target_vel.z).length()
		var effective_speed := rel_speed + (angular_speed_deg / RAM_ANGULAR_DIVIDER)
		if effective_speed < RAM_MIN_SPEED:
			continue

		var excess := clampf(effective_speed - RAM_MIN_SPEED, 0.0, RAM_MAX_EXCESS_SPEED)
		var raw_dmg := maxi(RAM_MIN_DAMAGE, int(round(RAM_DAMAGE_PER_SPEED * excess)))
		var is_crit := effective_speed >= 8.0
		var attacker: Node = _rider if is_instance_valid(_rider) else self
		var dealt := 0
		if en.has_method("receive_damage"):
			dealt = int(en.call("receive_damage", raw_dmg, is_crit, attacker))
		_ram_cooldowns[eid] = RAM_TARGET_COOLDOWN

		EventBus.damage_dealt.emit(en, dealt, is_crit, en.global_position)
		if vfx_pool != null:
			vfx_pool.spawn_blood(en.global_position)
		AudioHub.play_sfx(SFX_DAMAGE, -2.5, randf_range(0.92, 1.08))

		# Knock enemy back along bike heading + lateral deflection
		var push_dir := Vector3(en.global_position.x - global_position.x, 0.0, en.global_position.z - global_position.z)
		if push_dir.length_squared() < 0.001:
			push_dir = heading
		else:
			push_dir = (push_dir.normalized() + heading * 0.75).normalized()
		if en is CharacterBody3D and bool(en.call("is_alive_enemy")):
			var eb := en as CharacterBody3D
			var saved_v := eb.velocity
			eb.velocity = push_dir * (RAM_KNOCKBACK_DIST * 10.0)
			eb.move_and_slide()
			eb.global_position.y = 0.0
			eb.velocity = saved_v

		zombie_rammed.emit(en, dealt, effective_speed)

		if not bool(en.call("is_alive_enemy")):
			apply_impact_slowdown(RAM_KILL_SLOWDOWN)


func _start_engine_loop(riding: bool) -> void:
	if _engine_player == null or not WorldState.sound_enabled:
		return
	var clip_key := SFX_RIDE if riding else SFX_IDLE
	var stream := AssetRegistry.get_audio(clip_key)
	if stream == null:
		return
	if "loop" in stream:
		stream.set("loop", true)
	if _engine_player.stream != stream or not _engine_player.playing:
		_engine_player.stream = stream
		_engine_player.play()
	_engine_playing_ride = riding


func _update_engine_audio() -> void:
	if _engine_player == null or not is_mounted or WorldState.chopper_fuel <= 0.0:
		return
	if not WorldState.sound_enabled:
		if _engine_player.playing:
			_engine_player.stop()
		return
	var moving := absf(forward_speed) > 0.65
	if moving != _engine_playing_ride or not _engine_player.playing:
		if moving and not _engine_playing_ride:
			AudioHub.play_sfx(SFX_START_RIDE, -4.5)
		_start_engine_loop(moving)
	_engine_player.pitch_scale = clampf(0.88 + 0.42 * drive_speed_normalized, 0.85, 1.35)


func _stop_engine_loop() -> void:
	if _engine_player != null and _engine_player.playing:
		_engine_player.stop()
	_engine_playing_ride = false


# --- Persistent Trunk Storage (4-8 slots) + 1 Heavy Cargo Rear Rack (BoxSlotController) ---

func get_trunk_capacity() -> int:
	return _trunk_capacity


func set_trunk_capacity(cap: int) -> void:
	_trunk_capacity = clampi(cap, MIN_TRUNK_SLOTS, MAX_TRUNK_SLOTS)
	_ensure_trunk_size()
	_sync_trunk_to_backing()
	_refresh_interact_labels()
	trunk_changed.emit()


func get_used_trunk_slots() -> int:
	var used := 0
	for i in range(mini(_trunk_capacity, _trunk_slots.size())):
		if not InventoryComp.is_slot_empty(_trunk_slots[i]):
			used += 1
	return used


func get_trunk_slot(idx: int) -> Dictionary:
	if idx < 0 or idx >= _trunk_capacity:
		return {}
	_ensure_trunk_size()
	return _trunk_slots[idx].duplicate(true)


func set_trunk_slot(idx: int, slot_data: Dictionary) -> bool:
	if idx < 0 or idx >= _trunk_capacity:
		return false
	_ensure_trunk_size()
	_trunk_slots[idx] = {} if InventoryComp.is_slot_empty(slot_data) else slot_data.duplicate(true)
	_sync_trunk_to_backing()
	_refresh_interact_labels()
	trunk_changed.emit()
	return true


func count_trunk_item(item_id: String) -> int:
	var total := 0
	for i in range(mini(_trunk_capacity, _trunk_slots.size())):
		if str(_trunk_slots[i].get("item_id", "")) == item_id:
			total += int(_trunk_slots[i].get("count", 0))
	return total


func store_item_in_trunk(item_id: String, amount: int = 1, durability: int = -1) -> int:
	if amount <= 0 or item_id.is_empty():
		return 0
	var def := ConfigDB.get_item(item_id)
	var max_stack := maxi(1, int(def.get("max_stack", 20))) if not def.is_empty() else 20
	var max_dur := int(def.get("durability", 0)) if not def.is_empty() else 0
	var dur := max_dur if (durability < 0 and max_dur > 0) else maxi(0, durability)
	_ensure_trunk_size()

	var remaining := amount
	if max_stack > 1:
		for i in range(_trunk_capacity):
			if remaining <= 0:
				break
			if str(_trunk_slots[i].get("item_id", "")) == item_id:
				var cur := int(_trunk_slots[i].get("count", 0))
				var room := max_stack - cur
				if room > 0:
					var put := mini(room, remaining)
					_trunk_slots[i]["count"] = cur + put
					remaining -= put

	for i in range(_trunk_capacity):
		if remaining <= 0:
			break
		if InventoryComp.is_slot_empty(_trunk_slots[i]):
			var put := mini(max_stack, remaining)
			_trunk_slots[i] = {"item_id": item_id, "count": put, "durability": dur}
			remaining -= put

	var stored := amount - remaining
	if stored > 0:
		_sync_trunk_to_backing()
		_refresh_interact_labels()
		trunk_changed.emit()
	return stored


func take_item_from_trunk(item_id: String, amount: int = 1) -> int:
	if amount <= 0 or item_id.is_empty():
		return 0
	_ensure_trunk_size()
	var remaining := amount
	for i in range(_trunk_capacity - 1, -1, -1):
		if remaining <= 0:
			break
		if str(_trunk_slots[i].get("item_id", "")) == item_id:
			var cur := int(_trunk_slots[i].get("count", 0))
			var take := mini(cur, remaining)
			cur -= take
			remaining -= take
			if cur <= 0:
				_trunk_slots[i] = {}
			else:
				_trunk_slots[i]["count"] = cur
	var taken := amount - remaining
	if taken > 0:
		_sync_trunk_to_backing()
		_refresh_interact_labels()
		trunk_changed.emit()
	return taken


func transfer_from_player(player: PlayerController, item_id: String, amount: int = 1) -> int:
	if not is_instance_valid(player) or player.inventory == null or amount <= 0:
		return 0
	var avail := player.inventory.count_item(item_id)
	var want := mini(avail, amount)
	if want <= 0:
		return 0
	var stored := store_item_in_trunk(item_id, want)
	if stored > 0:
		player.inventory.remove_item(item_id, stored)
	return stored


func transfer_to_player(player: PlayerController, item_id: String, amount: int = 1) -> int:
	if not is_instance_valid(player) or player.inventory == null or amount <= 0:
		return 0
	var avail := count_trunk_item(item_id)
	var want := mini(avail, amount)
	if want <= 0:
		return 0
	var added := player.inventory.add_item(item_id, want)
	if added > 0:
		take_item_from_trunk(item_id, added)
	return added


func get_loot_items() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for i in range(mini(_trunk_capacity, _trunk_slots.size())):
		if not InventoryComp.is_slot_empty(_trunk_slots[i]):
			out.append(_trunk_slots[i].duplicate(true))
	return out


func set_loot_items(new_items: Array[Dictionary]) -> void:
	_trunk_slots.clear()
	for v in new_items:
		if _trunk_slots.size() >= _trunk_capacity:
			break
		if not InventoryComp.is_slot_empty(v):
			_trunk_slots.append(v.duplicate(true))
	_ensure_trunk_size()
	_sync_trunk_to_backing()
	_refresh_interact_labels()
	trunk_changed.emit()


func has_rear_cargo() -> bool:
	return not rear_cargo_id.is_empty()


func can_load_rear_cargo(cargo_id: String) -> bool:
	return not has_rear_cargo() and _DragBox.is_valid_cargo(cargo_id)


func load_rear_cargo(cargo_id: String) -> bool:
	if not can_load_rear_cargo(cargo_id):
		return false
	rear_cargo_id = cargo_id
	_rebuild_rear_cargo_visual()
	_sync_trunk_to_backing()
	_refresh_interact_labels()
	AudioHub.play_sfx(SFX_CARGO_DROP, -2.5)
	rear_cargo_changed.emit(rear_cargo_id)
	return true


func unload_rear_cargo() -> String:
	if not has_rear_cargo():
		return ""
	var out := rear_cargo_id
	rear_cargo_id = ""
	_rebuild_rear_cargo_visual()
	_sync_trunk_to_backing()
	_refresh_interact_labels()
	rear_cargo_changed.emit("")
	return out


func _rebuild_rear_cargo_visual() -> void:
	if is_instance_valid(_rear_cargo_visual):
		_rear_cargo_visual.queue_free()
	_rear_cargo_visual = null
	if rear_cargo_id.is_empty() or rear_cargo_mount == null:
		return
	_rear_cargo_visual = _DragBox.build_cargo_visual(rear_cargo_id, true)
	rear_cargo_mount.position = _DragBox.get_cargo_rack_offset(rear_cargo_id)
	rear_cargo_mount.add_child(_rear_cargo_visual)


func _ensure_trunk_size() -> void:
	while _trunk_slots.size() < _trunk_capacity:
		_trunk_slots.append({})
	while _trunk_slots.size() > _trunk_capacity:
		_trunk_slots.pop_back()


func _load_slots_from_array(src: Array) -> void:
	_trunk_slots.clear()
	for v in src:
		if _trunk_slots.size() >= _trunk_capacity:
			break
		if v is Dictionary and not InventoryComp.is_slot_empty(v as Dictionary):
			_trunk_slots.append((v as Dictionary).duplicate(true))
		else:
			_trunk_slots.append({})
	_ensure_trunk_size()


func _sync_trunk_to_backing() -> void:
	var serialized: Array[Dictionary] = []
	for i in range(_trunk_capacity):
		serialized.append(_trunk_slots[i].duplicate(true) if i < _trunk_slots.size() else {})
	if _has_backing_dict:
		_trunk_backing_dict["capacity"] = _trunk_capacity
		_trunk_backing_dict["slots"] = serialized
		_trunk_backing_dict["rear_cargo"] = rear_cargo_id
	elif _has_backing_arr:
		_trunk_backing_arr.clear()
		for s in serialized:
			_trunk_backing_arr.append(s)


func serialize_trunk() -> Dictionary:
	var serialized: Array[Dictionary] = []
	for i in range(_trunk_capacity):
		serialized.append(_trunk_slots[i].duplicate(true) if i < _trunk_slots.size() else {})
	return {
		"capacity": _trunk_capacity,
		"slots": serialized,
		"rear_cargo": rear_cargo_id,
	}
