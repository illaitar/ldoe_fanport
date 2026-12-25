extends Node
## Lightweight in-game runtime profiler & hitch telemetry logger.
## Toggle live overlay with F3 (or Settings button). Always logs hitches (>25ms),
## zone loads, and 10s performance heartbeats to user://debug_logs/.

const LOG_DIR := "user://debug_logs"
const HITCH_THRESHOLD_MS: float = 25.0
const HEARTBEAT_INTERVAL_SEC: float = 10.0
const RING_SIZE: int = 120

var overlay_visible: bool = false
var enabled_logging: bool = true

var _session_id: String = ""
var _log_path: String = ""
var _summary_path: String = ""
var _log_file: FileAccess = null
var _frame_ms_ring: PackedFloat32Array = PackedFloat32Array()
var _ring_idx: int = 0
var _ring_count: int = 0
var _total_frames: int = 0
var _total_hitches: int = 0
var _max_hitch_ms: float = 0.0
var _heartbeat_accum: float = 0.0
var _ui_accum: float = 0.0
var _boot_msec: int = 0

var _scope_starts_usec: Dictionary = {}
var _scope_frame_ms: Dictionary = {}
var _scope_ema_ms: Dictionary = {}
var _scope_peak_ms: Dictionary = {}
var _recent_hitches: Array[String] = []
var _recent_events: Array[String] = []

var _canvas: CanvasLayer = null
var _panel: PanelContainer = null
var _lbl: Label = null


func _ready() -> void:
	name = "DebugProfiler"
	process_mode = Node.PROCESS_MODE_ALWAYS
	_boot_msec = Time.get_ticks_msec()
	_frame_ms_ring.resize(RING_SIZE)
	_frame_ms_ring.fill(0.0)
	if not DisplayServer.get_name().to_lower().contains("headless"):
		_init_log_files()
		_build_overlay()
	else:
		enabled_logging = false


func _exit_tree() -> void:
	if enabled_logging:
		_write_summary()
		if _log_file != null:
			_log_file.flush()
			_log_file.close()
			_log_file = null


func _init_log_files() -> void:
	var abs_dir := ProjectSettings.globalize_path(LOG_DIR)
	DirAccess.make_dir_recursive_absolute(abs_dir)
	var dt := Time.get_datetime_dict_from_system(false)
	_session_id = "%04d%02d%02d_%02d%02d%02d" % [
		int(dt["year"]), int(dt["month"]), int(dt["day"]),
		int(dt["hour"]), int(dt["minute"]), int(dt["second"]),
	]
	_log_path = abs_dir.path_join("session_%s.jsonl" % _session_id)
	_summary_path = abs_dir.path_join("latest_summary.txt")
	_log_file = FileAccess.open(_log_path, FileAccess.WRITE)
	_log_json({
		"type": "session_start",
		"session": _session_id,
		"os": OS.get_name(),
		"gpu": RenderingServer.get_video_adapter_name(),
		"driver": DisplayServer.get_name(),
		"screen_hz": DisplayServer.screen_get_refresh_rate(),
		"window": str(DisplayServer.window_get_size()),
	})
	_write_summary()


func _build_overlay() -> void:
	_canvas = CanvasLayer.new()
	_canvas.name = "DebugProfilerOverlay"
	_canvas.layer = 120
	add_child(_canvas)

	_panel = PanelContainer.new()
	_panel.name = "ProfilerPanel"
	_panel.anchor_left = 0.0; _panel.anchor_right = 0.0
	_panel.anchor_top = 0.0; _panel.anchor_bottom = 0.0
	_panel.offset_left = 10.0; _panel.offset_top = 166.0
	_panel.offset_right = 360.0; _panel.offset_bottom = 390.0
	_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0.03, 0.05, 0.05, 0.84)
	sb.border_color = Color(0.20, 0.82, 0.76, 0.85)
	sb.set_border_width_all(1)
	sb.set_corner_radius_all(4)
	sb.set_content_margin_all(8)
	_panel.add_theme_stylebox_override("panel", sb)
	_panel.visible = overlay_visible
	_canvas.add_child(_panel)

	_lbl = Label.new()
	_lbl.add_theme_font_size_override("font_size", 12)
	_lbl.add_theme_color_override("font_color", Color(0.84, 0.98, 0.92))
	_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_panel.add_child(_lbl)


func toggle_overlay() -> void:
	set_overlay_visible(not overlay_visible)


func set_overlay_visible(vis: bool) -> void:
	overlay_visible = vis
	if _panel != null:
		_panel.visible = overlay_visible


func begin_scope(scope_name: String) -> void:
	_scope_starts_usec[scope_name] = Time.get_ticks_usec()


func end_scope(scope_name: String) -> void:
	if not _scope_starts_usec.has(scope_name):
		return
	var dt_ms := float(Time.get_ticks_usec() - int(_scope_starts_usec[scope_name])) * 0.001
	_scope_starts_usec.erase(scope_name)
	_scope_frame_ms[scope_name] = float(_scope_frame_ms.get(scope_name, 0.0)) + dt_ms


func log_event(event_type: String, detail: Dictionary = {}) -> void:
	var sec := float(Time.get_ticks_msec() - _boot_msec) * 0.001
	var entry := detail.duplicate()
	entry["type"] = event_type
	entry["t_sec"] = snappedf(sec, 0.01)
	entry["loc"] = WorldState.current_location_id
	entry["floor"] = WorldState.bunker_floor
	_log_json(entry)
	var line := "[%.1fs] %s %s" % [sec, event_type, JSON.stringify(detail)]
	_recent_events.append(line)
	if _recent_events.size() > 25:
		_recent_events.pop_front()
	if event_type in ["zone_load", "save_io", "manual_mark"]:
		_write_summary()


func _input(event: InputEvent) -> void:
	if event is InputEventKey and (event as InputEventKey).pressed and not (event as InputEventKey).echo:
		var kc := (event as InputEventKey).keycode
		if kc == KEY_F3:
			toggle_overlay()
		elif kc == KEY_F4:
			log_event("manual_mark", {"fps": Engine.get_frames_per_second(), "note": "user_hitch_mark"})
			EventBus.toast_requested.emit("Метка профайлера записана в debug_logs/")


func _process(delta: float) -> void:
	var frame_ms := delta * 1000.0
	_total_frames += 1
	_frame_ms_ring[_ring_idx] = frame_ms
	_ring_idx = (_ring_idx + 1) % RING_SIZE
	if _ring_count < RING_SIZE:
		_ring_count += 1

	for sk in _scope_frame_ms.keys():
		var v := float(_scope_frame_ms[sk])
		_scope_ema_ms[sk] = lerpf(float(_scope_ema_ms.get(sk, v)), v, 0.12)
		if v > float(_scope_peak_ms.get(sk, 0.0)):
			_scope_peak_ms[sk] = v

	if enabled_logging and _total_frames > 20 and frame_ms >= HITCH_THRESHOLD_MS:
		_total_hitches += 1
		if frame_ms > _max_hitch_ms:
			_max_hitch_ms = frame_ms
		var sec := float(Time.get_ticks_msec() - _boot_msec) * 0.001
		var scopes_snap: Dictionary = {}
		for sk in _scope_frame_ms.keys():
			var sv := float(_scope_frame_ms[sk])
			if sv >= 0.3:
				scopes_snap[sk] = snappedf(sv, 0.05)
		var dc := int(Performance.get_monitor(Performance.RENDER_TOTAL_DRAW_CALLS_IN_FRAME))
		var prims := int(Performance.get_monitor(Performance.RENDER_TOTAL_PRIMITIVES_IN_FRAME))
		var phys_ms := snappedf(Performance.get_monitor(Performance.TIME_PHYSICS_PROCESS) * 1000.0, 0.05)
		var enemies := get_tree().get_nodes_in_group("enemies").size() if get_tree() != null else 0
		_log_json({
			"type": "hitch",
			"t_sec": snappedf(sec, 0.01),
			"frame_ms": snappedf(frame_ms, 0.1),
			"phys_ms": phys_ms,
			"draw_calls": dc,
			"prims": prims,
			"enemies": enemies,
			"loc": WorldState.current_location_id,
			"floor": WorldState.bunker_floor,
			"scopes_ms": scopes_snap,
		})
		var hline := "[%.1fs] %.1fms (phys=%.1f dc=%d en=%d %s:f%d) %s" % [
			sec, frame_ms, phys_ms, dc, enemies,
			WorldState.current_location_id, WorldState.bunker_floor,
			JSON.stringify(scopes_snap),
		]
		_recent_hitches.append(hline)
		if _recent_hitches.size() > 20:
			_recent_hitches.pop_front()

	_scope_frame_ms.clear()

	_heartbeat_accum += delta
	if enabled_logging and _heartbeat_accum >= HEARTBEAT_INTERVAL_SEC:
		_heartbeat_accum = 0.0
		_emit_heartbeat()

	if overlay_visible and _lbl != null:
		_ui_accum += delta
		if _ui_accum >= 0.16:
			_ui_accum = 0.0
			_refresh_overlay_text()


func _compute_stats() -> Dictionary:
	if _ring_count == 0:
		return {"avg": 0.0, "p95": 0.0, "max": 0.0}
	var arr: Array[float] = []
	arr.resize(_ring_count)
	var s := 0.0
	for i in range(_ring_count):
		var v := _frame_ms_ring[i]
		arr[i] = v
		s += v
	arr.sort()
	var p95_i := mini(_ring_count - 1, int(floor(float(_ring_count) * 0.95)))
	return {
		"avg": s / float(_ring_count),
		"p95": arr[p95_i],
		"max": arr[_ring_count - 1],
	}


func _refresh_overlay_text() -> void:
	var st := _compute_stats()
	var fps := int(Engine.get_frames_per_second())
	var phys_ms := Performance.get_monitor(Performance.TIME_PHYSICS_PROCESS) * 1000.0
	var dc := int(Performance.get_monitor(Performance.RENDER_TOTAL_DRAW_CALLS_IN_FRAME))
	var prims_k := Performance.get_monitor(Performance.RENDER_TOTAL_PRIMITIVES_IN_FRAME) / 1000.0
	var nodes := int(Performance.get_monitor(Performance.OBJECT_NODE_COUNT))
	var vram_mb := Performance.get_monitor(Performance.RENDER_VIDEO_MEM_USED) / (1024.0 * 1024.0)
	var enemies := get_tree().get_nodes_in_group("enemies").size() if get_tree() != null else 0

	var lines: Array[String] = [
		"LDOE PROFILER [F3:hide | F4:mark]",
		"FPS: %d | avg %.1fms | p95 %.1fms | max %.1fms" % [fps, float(st["avg"]), float(st["p95"]), float(st["max"])],
		"Zone: %s (f%d) | Hitches(>25ms): %d (peak %.0fms)" % [WorldState.current_location_id, WorldState.bunker_floor, _total_hitches, _max_hitch_ms],
		"Phys: %.2fms | DC: %d | Tris: %.0fk | Nodes: %d | En: %d" % [phys_ms, dc, prims_k, nodes, enemies],
		"VRAM: %.0f MB | Log: debug_logs/latest_summary.txt" % vram_mb,
	]
	if not _scope_ema_ms.is_empty():
		var sks := _scope_ema_ms.keys()
		sks.sort_custom(func(a: Variant, b: Variant) -> bool: return float(_scope_ema_ms[a]) > float(_scope_ema_ms[b]))
		var parts: Array[String] = []
		for i in range(mini(5, sks.size())):
			var k := str(sks[i])
			parts.append("%s:%.2f(pk %.1f)" % [k, float(_scope_ema_ms[k]), float(_scope_peak_ms.get(k, 0.0))])
		lines.append("Scopes(ms): " + " | ".join(parts))
	if not _recent_hitches.is_empty():
		lines.append("Last hitch: " + _recent_hitches[_recent_hitches.size() - 1].substr(0, 64))
	_lbl.text = "\n".join(lines)


func _emit_heartbeat() -> void:
	var st := _compute_stats()
	var scopes_ema: Dictionary = {}
	for sk in _scope_ema_ms.keys():
		scopes_ema[sk] = snappedf(float(_scope_ema_ms[sk]), 0.05)
	_log_json({
		"type": "heartbeat",
		"t_sec": snappedf(float(Time.get_ticks_msec() - _boot_msec) * 0.001, 0.1),
		"fps": Engine.get_frames_per_second(),
		"avg_ms": snappedf(float(st["avg"]), 0.1),
		"p95_ms": snappedf(float(st["p95"]), 0.1),
		"max_ms": snappedf(float(st["max"]), 0.1),
		"phys_ms": snappedf(Performance.get_monitor(Performance.TIME_PHYSICS_PROCESS) * 1000.0, 0.05),
		"draw_calls": int(Performance.get_monitor(Performance.RENDER_TOTAL_DRAW_CALLS_IN_FRAME)),
		"nodes": int(Performance.get_monitor(Performance.OBJECT_NODE_COUNT)),
		"vram_mb": snappedf(Performance.get_monitor(Performance.RENDER_VIDEO_MEM_USED) / (1024.0 * 1024.0), 1.0),
		"loc": WorldState.current_location_id,
		"floor": WorldState.bunker_floor,
		"hitches_total": _total_hitches,
		"scopes_ema_ms": scopes_ema,
	})
	_write_summary()


func _log_json(payload: Dictionary) -> void:
	if not enabled_logging or _log_file == null:
		return
	_log_file.store_line(JSON.stringify(payload))


func _write_summary() -> void:
	if not enabled_logging or _summary_path.is_empty():
		return
	var st := _compute_stats()
	var txt: Array[String] = [
		"LDOE v2 Debug Profiler Summary (session %s)" % _session_id,
		"JSONL log: %s" % _log_path,
		"GPU: %s | Screen Hz: %.0f" % [RenderingServer.get_video_adapter_name(), DisplayServer.screen_get_refresh_rate()],
		"Current zone: %s (floor %d) | Total frames: %d | Hitches >25ms: %d (peak %.1fms)" % [
			WorldState.current_location_id, WorldState.bunker_floor, _total_frames, _total_hitches, _max_hitch_ms,
		],
		"Recent 120f: avg=%.2fms p95=%.2fms max=%.2fms | DrawCalls=%d | Nodes=%d | VRAM=%.0fMB" % [
			float(st["avg"]), float(st["p95"]), float(st["max"]),
			int(Performance.get_monitor(Performance.RENDER_TOTAL_DRAW_CALLS_IN_FRAME)),
			int(Performance.get_monitor(Performance.OBJECT_NODE_COUNT)),
			Performance.get_monitor(Performance.RENDER_VIDEO_MEM_USED) / (1024.0 * 1024.0),
		],
		"",
		"--- Subsystem EMA / Peak (ms) ---",
	]
	for sk in _scope_ema_ms.keys():
		txt.append("  %-18s avg=%.2f ms  peak=%.2f ms" % [str(sk), float(_scope_ema_ms[sk]), float(_scope_peak_ms.get(sk, 0.0))])
	txt.append("")
	txt.append("--- Recent Hitches (>25ms, newest last) ---")
	if _recent_hitches.is_empty():
		txt.append("  (none)")
	else:
		for hl in _recent_hitches:
			txt.append("  " + hl)
	txt.append("")
	txt.append("--- Recent Events ---")
	for ev in _recent_events:
		txt.append("  " + ev)
	var f := FileAccess.open(_summary_path, FileAccess.WRITE)
	if f != null:
		f.store_string("\n".join(txt) + "\n")
		f.close()
	if _log_file != null:
		_log_file.flush()
