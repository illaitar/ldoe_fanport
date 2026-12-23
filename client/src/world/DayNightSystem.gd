class_name DayNightSystem
extends Node

signal phase_changed(phase_name: String, is_night_now: bool)
signal time_updated(hour: float, clock_text: String)

const DEFAULT_CYCLE_DURATION_SEC: float = 1440.0
const NIGHT_COLD_MAX_BONUS: float = 0.35

const PRESETS := {
	"morning": {
		"sun_rot": Vector3(-24.0, -32.0, 0.0),
		"sun_color": Color(1.00, 0.80, 0.56),
		"sun_energy": 0.92,
		"sun_mult": 0.88,
		"ambient_sky": Vector3(0.32, 0.31, 0.38),
		"ambient_equator": Vector3(0.74, 0.62, 0.52),
		"ambient_ground": Vector3(0.40, 0.34, 0.30),
		"fog_color": Vector3(0.72, 0.50, 0.34),
		"fog_power": 0.08,
		"bg_color": Color(0.36, 0.33, 0.34),
		"cold_bonus": 0.10,
	},
	"day": {
		"sun_rot": Vector3(-50.0, -70.0, 0.0),
		"sun_color": Color(1.00, 0.94, 0.82),
		"sun_energy": 1.00,
		"sun_mult": 0.95,
		"ambient_sky": Vector3(0.26, 0.31, 0.37),
		"ambient_equator": Vector3(0.70, 0.68, 0.62),
		"ambient_ground": Vector3(0.42, 0.38, 0.33),
		"fog_color": Vector3(0.574, 0.412, 0.169),
		"fog_power": 0.0,
		"bg_color": Color(0.28, 0.34, 0.38),
		"cold_bonus": 0.0,
	},
	"evening": {
		"sun_rot": Vector3(-22.0, -135.0, 0.0),
		"sun_color": Color(0.98, 0.62, 0.34),
		"sun_energy": 0.85,
		"sun_mult": 0.82,
		"ambient_sky": Vector3(0.26, 0.24, 0.34),
		"ambient_equator": Vector3(0.72, 0.52, 0.38),
		"ambient_ground": Vector3(0.36, 0.28, 0.24),
		"fog_color": Vector3(0.62, 0.36, 0.22),
		"fog_power": 0.12,
		"bg_color": Color(0.26, 0.22, 0.26),
		"cold_bonus": 0.12,
	},
	"darkest_night": {
		"sun_rot": Vector3(-16.0, -165.0, 0.0),
		"sun_color": Color(0.30, 0.40, 0.62),
		"sun_energy": 0.36,
		"sun_mult": 0.42,
		"ambient_sky": Vector3(0.11, 0.15, 0.24),
		"ambient_equator": Vector3(0.24, 0.30, 0.42),
		"ambient_ground": Vector3(0.14, 0.16, 0.22),
		"fog_color": Vector3(0.08, 0.11, 0.18),
		"fog_power": 0.22,
		"bg_color": Color(0.06, 0.08, 0.13),
		"cold_bonus": 0.35,
	},
	"night": {
		"sun_rot": Vector3(-34.0, 150.0, 0.0),
		"sun_color": Color(0.42, 0.54, 0.78),
		"sun_energy": 0.48,
		"sun_mult": 0.52,
		"ambient_sky": Vector3(0.14, 0.19, 0.30),
		"ambient_equator": Vector3(0.30, 0.38, 0.52),
		"ambient_ground": Vector3(0.18, 0.21, 0.28),
		"fog_color": Vector3(0.11, 0.15, 0.24),
		"fog_power": 0.18,
		"bg_color": Color(0.08, 0.11, 0.18),
		"cold_bonus": 0.30,
	},
}

var cycle_duration_sec: float = DEFAULT_CYCLE_DURATION_SEC
var time_scale: float = 1.0
var running: bool = true
var current_hour: float = 10.5

var _sun: DirectionalLight3D = null
var _world_env: WorldEnvironment = null
var _indoor_override: bool = false
var _last_phase: String = ""
var _last_applied: Dictionary = {}
var _last_emitted_minute: int = -1


func _ready() -> void:
	name = "DayNightSystem"
	_last_phase = get_phase_name()
	if not _indoor_override:
		apply_lighting()


func bind_scene_lights(sun: DirectionalLight3D, world_env: WorldEnvironment) -> void:
	_sun = sun
	_world_env = world_env
	if not _indoor_override:
		apply_lighting()


func set_indoor_override(enabled: bool) -> void:
	_indoor_override = enabled
	if not _indoor_override:
		apply_lighting()


func is_indoor_override() -> bool:
	return _indoor_override


func set_time_of_day_01(t01: float) -> void:
	set_hour(fposmod(t01, 1.0) * 24.0)


func set_hour(hour_0_24: float) -> void:
	current_hour = fposmod(hour_0_24, 24.0)
	_check_phase_and_apply()


func advance_time(delta_sec: float) -> void:
	if delta_sec <= 0.0 or cycle_duration_sec <= 0.01 or time_scale <= 0.0:
		return
	var hours_delta := (delta_sec * time_scale / cycle_duration_sec) * 24.0
	current_hour = fposmod(current_hour + hours_delta, 24.0)
	_check_phase_and_apply()


func _process(delta: float) -> void:
	if not running:
		return
	advance_time(delta)


func get_time_of_day_01() -> float:
	return fposmod(current_hour, 24.0) / 24.0


func get_hour() -> float:
	return current_hour


func is_night() -> bool:
	return current_hour < 6.0 or current_hour >= 18.0


func get_phase_name() -> String:
	if current_hour >= 6.0 and current_hour < 8.0:
		return "dawn"
	if current_hour >= 8.0 and current_hour < 16.0:
		return "day"
	if current_hour >= 16.0 and current_hour < 18.0:
		return "dusk"
	return "night"


func get_clock_string() -> String:
	var total_minutes := int(floor(fposmod(current_hour, 24.0) * 60.0)) % 1440
	var hh := total_minutes / 60
	var mm := total_minutes % 60
	return "%02d:%02d" % [hh, mm]


func get_night_cold_bonus() -> float:
	if _indoor_override:
		return 0.0
	var sample := sample_atmosphere(current_hour)
	return clampf(float(sample.get("cold_bonus", 0.0)), 0.0, NIGHT_COLD_MAX_BONUS)


func get_last_applied_state() -> Dictionary:
	return _last_applied.duplicate(true)


func sample_atmosphere(hour: float) -> Dictionary:
	var h := fposmod(hour, 24.0)
	# Exact SunLightSystem::SetupDayTime (RVA 0x4B87AEC) 8-segment LDoE schedule
	if h < 4.0 or h >= 20.0:
		return _preset_copy("night", h)
	if h < 6.0:
		return _lerp_presets("night", "darkest_night", (h - 4.0) * 0.5, h)
	if h < 7.0:
		return _lerp_presets("darkest_night", "morning", h - 6.0, h)
	if h < 8.0:
		return _lerp_presets("morning", "day", h - 7.0, h)
	if h < 16.0:
		return _preset_copy("day", h)
	if h < 17.0:
		return _lerp_presets("day", "evening", h - 16.0, h)
	if h < 18.0:
		return _lerp_presets("evening", "darkest_night", h - 17.0, h)
	return _lerp_presets("darkest_night", "night", (h - 18.0) * 0.5, h)


func apply_lighting() -> void:
	if _indoor_override:
		return
	var s := sample_atmosphere(current_hour)
	var sun_rot := s["sun_rot"] as Vector3
	var sun_col := s["sun_color"] as Color
	var sun_energy := float(s["sun_energy"])
	var sun_mult := float(s["sun_mult"])
	var amb_sky := s["ambient_sky"] as Vector3
	var amb_eq := s["ambient_equator"] as Vector3
	var amb_gnd := s["ambient_ground"] as Vector3
	var fog_col := s["fog_color"] as Vector3
	var fog_pow := float(s["fog_power"])
	var bg_col := s["bg_color"] as Color

	var sun_basis := Basis.from_euler(Vector3(deg_to_rad(sun_rot.x), deg_to_rad(sun_rot.y), deg_to_rad(sun_rot.z)))
	var sun_dir := (sun_basis.z).normalized()
	if sun_dir.y < 0.08:
		sun_dir.y = 0.08
		sun_dir = sun_dir.normalized()

	var shader_sun_col := Vector3(sun_col.r * 0.95, sun_col.g * 0.90, sun_col.b * 0.83)

	if is_instance_valid(_sun):
		_sun.rotation_degrees = sun_rot
		_sun.light_color = sun_col
		_sun.light_energy = sun_energy
		_sun.shadow_enabled = true

	if is_instance_valid(_world_env) and _world_env.environment != null:
		var env := _world_env.environment
		env.background_color = bg_col
		env.ambient_light_color = Color(amb_sky.x, amb_sky.y, amb_sky.z)
		env.ambient_light_energy = 1.0

	RenderingServer.global_shader_parameter_set("ldoe_sun_dir", sun_dir)
	RenderingServer.global_shader_parameter_set("ldoe_sun_color", shader_sun_col)
	RenderingServer.global_shader_parameter_set("ldoe_sun_mult", sun_mult)
	RenderingServer.global_shader_parameter_set("ldoe_ambient_sky", amb_sky)
	RenderingServer.global_shader_parameter_set("ldoe_ambient_equator", amb_eq)
	RenderingServer.global_shader_parameter_set("ldoe_ambient_ground", amb_gnd)
	RenderingServer.global_shader_parameter_set("ldoe_fog_color", fog_col)
	RenderingServer.global_shader_parameter_set("ldoe_fog_power", fog_pow)

	s["sun_dir"] = sun_dir
	s["shader_sun_color"] = shader_sun_col
	_last_applied = s


func _check_phase_and_apply() -> void:
	var new_phase := get_phase_name()
	if new_phase != _last_phase:
		_last_phase = new_phase
		phase_changed.emit(new_phase, is_night())
	var cur_min := int(floor(current_hour * 60.0))
	if cur_min != _last_emitted_minute:
		_last_emitted_minute = cur_min
		time_updated.emit(current_hour, get_clock_string())
	if not _indoor_override:
		apply_lighting()


func _preset_copy(key: String, h: float) -> Dictionary:
	var p := (PRESETS[key] as Dictionary).duplicate(true)
	if key == "day":
		# Subtle sun arc sweep across daytime hours 08:00..16:00
		var day_t := clampf((h - 8.0) / 8.0, 0.0, 1.0)
		var pitch := -44.0 - sin(day_t * PI) * 16.0
		var yaw := lerpf(-45.0, -115.0, day_t)
		p["sun_rot"] = Vector3(pitch, yaw, 0.0)
	return p


func _lerp_presets(from_key: String, to_key: String, t_raw: float, _h: float) -> Dictionary:
	var t := clampf(t_raw, 0.0, 1.0)
	var a := PRESETS[from_key] as Dictionary
	var b := PRESETS[to_key] as Dictionary
	return {
		"sun_rot": (a["sun_rot"] as Vector3).lerp(b["sun_rot"] as Vector3, t),
		"sun_color": (a["sun_color"] as Color).lerp(b["sun_color"] as Color, t),
		"sun_energy": lerpf(float(a["sun_energy"]), float(b["sun_energy"]), t),
		"sun_mult": lerpf(float(a["sun_mult"]), float(b["sun_mult"]), t),
		"ambient_sky": (a["ambient_sky"] as Vector3).lerp(b["ambient_sky"] as Vector3, t),
		"ambient_equator": (a["ambient_equator"] as Vector3).lerp(b["ambient_equator"] as Vector3, t),
		"ambient_ground": (a["ambient_ground"] as Vector3).lerp(b["ambient_ground"] as Vector3, t),
		"fog_color": (a["fog_color"] as Vector3).lerp(b["fog_color"] as Vector3, t),
		"fog_power": lerpf(float(a["fog_power"]), float(b["fog_power"]), t),
		"bg_color": (a["bg_color"] as Color).lerp(b["bg_color"] as Color, t),
		"cold_bonus": lerpf(float(a["cold_bonus"]), float(b["cold_bonus"]), t),
	}


func to_save_dict() -> Dictionary:
	return {
		"current_hour": current_hour,
		"cycle_duration_sec": cycle_duration_sec,
		"time_scale": time_scale,
	}


func from_save_dict(d: Dictionary) -> void:
	cycle_duration_sec = maxf(60.0, float(d.get("cycle_duration_sec", DEFAULT_CYCLE_DURATION_SEC)))
	time_scale = maxf(0.0, float(d.get("time_scale", 1.0)))
	set_hour(float(d.get("current_hour", 10.5)))
