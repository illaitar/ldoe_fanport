class_name IsoCamera
extends Camera3D
## Faithful LDOE CameraSystemController isometric camera (exact CameraParams, 120Hz jitter-free).
## Disables physics_interpolation_mode so _process() smoothly tracks target's interpolated origin
## with zero 60Hz snapback jitter on 120Hz ProMotion Metal displays.

const DEFAULT_YAW_DEG: float = 45.0
const DEFAULT_PITCH_DEG: float = -55.0
const DEFAULT_FOV: float = 15.0
# Balanced LDoE SceneCameraSystem distance (31.0m between Norm=25m & SyncMax=35m; mouse wheel zooms 22..50m!)
const DEFAULT_DISTANCE: float = 31.0
const MIN_DISTANCE: float = 22.0
const MAX_DISTANCE: float = 50.0
const TARGET_Y_OFFSET: float = 0.75

@export var target: Node3D = null
@export var follow_speed: float = 18.0
@export var follow_distance: float = DEFAULT_DISTANCE:
	set(value):
		follow_distance = maxf(4.0, value)
		_recompute_offset()

var yaw_deg: float = DEFAULT_YAW_DEG
var pitch_deg: float = DEFAULT_PITCH_DEG
var offset: Vector3 = Vector3.ZERO
var _shake_trauma: float = 0.0
var _cinematic_focus: Variant = null
var _rng := RandomNumberGenerator.new()


func set_cinematic_focus(world_pos: Vector3) -> void:
	_cinematic_focus = world_pos


func clear_cinematic_focus() -> void:
	_cinematic_focus = null


func _init() -> void:
	physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	fov = DEFAULT_FOV
	_recompute_offset()


func _ready() -> void:
	physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	fov = DEFAULT_FOV
	_recompute_offset()
	snap_to_target()


func set_camera_params(new_fov: float, new_pitch: float, new_yaw: float, new_dist: float) -> void:
	fov = new_fov
	pitch_deg = new_pitch
	yaw_deg = new_yaw
	follow_distance = new_dist
	_recompute_offset()
	snap_to_target()


func snap_to_target() -> void:
	if target != null and is_instance_valid(target):
		if target.is_inside_tree():
			target.reset_physics_interpolation()
		global_position = target.global_position + Vector3(0.0, TARGET_Y_OFFSET, 0.0) + offset
		if is_inside_tree():
			reset_physics_interpolation()


func add_shake(amount: float) -> void:
	_shake_trauma = clampf(_shake_trauma + amount, 0.0, 1.0)


func screen_to_world_move(stick: Vector2) -> Vector3:
	var fwd := -global_transform.basis.z
	fwd.y = 0.0
	fwd = fwd.normalized()
	var right := global_transform.basis.x
	right.y = 0.0
	right = right.normalized()
	return right * stick.x + fwd * (-stick.y)


func _unhandled_input(event: InputEvent) -> void:
	if not current or InputHub.is_gameplay_blocked():
		return
	if event is InputEventMouseButton and (event as InputEventMouseButton).pressed:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_WHEEL_UP:
			follow_distance = clampf(follow_distance - 2.5, MIN_DISTANCE, MAX_DISTANCE)
		elif mb.button_index == MOUSE_BUTTON_WHEEL_DOWN:
			follow_distance = clampf(follow_distance + 2.5, MIN_DISTANCE, MAX_DISTANCE)


func _process(delta: float) -> void:
	if target == null or not is_instance_valid(target):
		if _cinematic_focus == null:
			return
	var origin := Vector3.ZERO
	if _cinematic_focus is Vector3:
		origin = (_cinematic_focus as Vector3) + Vector3(0.0, TARGET_Y_OFFSET, 0.0)
	elif target != null and is_instance_valid(target):
		origin = (target.get_global_transform_interpolated().origin if target.is_inside_tree() else target.global_position) + Vector3(0.0, TARGET_Y_OFFSET, 0.0)
	var desired := origin + offset
	var spd := 4.5 if _cinematic_focus is Vector3 else follow_speed
	var alpha := 1.0 - exp(-spd * maxf(delta, 0.0))
	global_position = global_position.lerp(desired, alpha)
	if _shake_trauma > 0.001:
		var mag := _shake_trauma * _shake_trauma * 0.40
		h_offset = _rng.randf_range(-mag, mag)
		v_offset = _rng.randf_range(-mag, mag)
		_shake_trauma = maxf(0.0, _shake_trauma - delta * 2.8)
	else:
		h_offset = 0.0
		v_offset = 0.0


func _recompute_offset() -> void:
	rotation_degrees = Vector3(pitch_deg, yaw_deg, 0.0)
	var cam_basis := Basis.from_euler(Vector3(deg_to_rad(pitch_deg), deg_to_rad(yaw_deg), 0.0))
	offset = cam_basis.z * follow_distance
