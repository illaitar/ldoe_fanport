@tool
class_name UnityWidgetControls
extends RefCounted
## Attaches interactive Unity ScrollRect, Slider, Toggle, and AspectRatioFitter behaviors
## directly onto ported UnityCanvas subtrees using resolved APK node references.


class UnityScrollBehavior:
	extends Node
	var scroll_root: Control = null
	var viewport_ctrl: Control = null
	var content_ctrl: Control = null
	var horizontal: bool = false
	var vertical: bool = true
	var scroll_pos: Vector2 = Vector2.ZERO
	var _dragging: bool = false
	var _drag_last: Vector2 = Vector2.ZERO

	func setup(root_c: Control, vp_c: Control, cnt_c: Control, h: bool, v: bool) -> void:
		scroll_root = root_c
		viewport_ctrl = vp_c if vp_c != null else root_c
		content_ctrl = cnt_c
		horizontal = h
		vertical = v
		if viewport_ctrl != null:
			viewport_ctrl.clip_contents = true
		if scroll_root != null:
			scroll_root.gui_input.connect(_on_gui_input)

	func set_scroll(pos: Vector2) -> void:
		scroll_pos = _clamp_scroll(pos)
		if content_ctrl != null:
			if horizontal:
				content_ctrl.position.x = -scroll_pos.x
			if vertical:
				content_ctrl.position.y = -scroll_pos.y

	func _clamp_scroll(pos: Vector2) -> Vector2:
		if viewport_ctrl == null or content_ctrl == null:
			return Vector2.ZERO
		var max_x := maxf(0.0, content_ctrl.size.x - viewport_ctrl.size.x)
		var max_y := maxf(0.0, content_ctrl.size.y - viewport_ctrl.size.y)
		return Vector2(clampf(pos.x, 0.0, max_x), clampf(pos.y, 0.0, max_y))

	func _on_gui_input(ev: InputEvent) -> void:
		if ev is InputEventMouseButton:
			var mb := ev as InputEventMouseButton
			if mb.pressed and mb.button_index == MOUSE_BUTTON_WHEEL_UP:
				set_scroll(scroll_pos + Vector2(-48.0 if horizontal and not vertical else 0.0, -48.0 if vertical else 0.0))
			elif mb.pressed and mb.button_index == MOUSE_BUTTON_WHEEL_DOWN:
				set_scroll(scroll_pos + Vector2(48.0 if horizontal and not vertical else 0.0, 48.0 if vertical else 0.0))
			elif mb.button_index == MOUSE_BUTTON_LEFT:
				_dragging = mb.pressed
				_drag_last = mb.position
		elif ev is InputEventMouseMotion and _dragging:
			var mm := ev as InputEventMouseMotion
			var delta := mm.position - _drag_last
			_drag_last = mm.position
			set_scroll(scroll_pos - Vector2(delta.x if horizontal else 0.0, delta.y if vertical else 0.0))


class UnitySliderBehavior:
	extends Node
	signal value_changed(new_val: float)
	var slider_root: Control = null
	var fill_ctrl: Control = null
	var handle_ctrl: Control = null
	var min_val: float = 0.0
	var max_val: float = 1.0
	var cur_val: float = 0.0
	var whole_numbers: bool = false
	var direction: int = 0 # 0=LeftToRight, 1=RightToLeft, 2=BottomToTop, 3=TopToBottom
	var _dragging: bool = false

	func setup(root_c: Control, fill_c: Control, handle_c: Control, spec: Dictionary) -> void:
		slider_root = root_c
		fill_ctrl = fill_c
		handle_ctrl = handle_c
		min_val = float(spec.get("min", 0.0))
		max_val = float(spec.get("max", 1.0))
		whole_numbers = bool(spec.get("whole", false))
		direction = int(spec.get("direction", 0))
		set_value(float(spec.get("value", min_val)), false)
		if slider_root != null:
			slider_root.mouse_filter = Control.MOUSE_FILTER_STOP
			slider_root.gui_input.connect(_on_gui_input)

	func set_value(v: float, emit_sig: bool = true) -> void:
		var nv := clampf(v, min_val, max_val)
		if whole_numbers:
			nv = roundf(nv)
		var changed := not is_equal_approx(nv, cur_val)
		cur_val = nv
		var norm := 0.0 if absf(max_val - min_val) < 0.0001 else clampf((cur_val - min_val) / (max_val - min_val), 0.0, 1.0)
		if fill_ctrl != null:
			if direction == 0:
				fill_ctrl.anchor_left = 0.0; fill_ctrl.anchor_right = norm
			elif direction == 1:
				fill_ctrl.anchor_left = 1.0 - norm; fill_ctrl.anchor_right = 1.0
			elif direction == 2:
				fill_ctrl.anchor_top = 1.0 - norm; fill_ctrl.anchor_bottom = 1.0
			else:
				fill_ctrl.anchor_top = 0.0; fill_ctrl.anchor_bottom = norm
		if handle_ctrl != null:
			if direction <= 1:
				var ax := norm if direction == 0 else (1.0 - norm)
				handle_ctrl.anchor_left = ax; handle_ctrl.anchor_right = ax
			else:
				var ay := (1.0 - norm) if direction == 2 else norm
				handle_ctrl.anchor_top = ay; handle_ctrl.anchor_bottom = ay
		if changed and emit_sig:
			value_changed.emit(cur_val)

	func _update_from_local_pos(lp: Vector2) -> void:
		if slider_root == null or slider_root.size.x < 1.0 or slider_root.size.y < 1.0:
			return
		var t := 0.0
		if direction == 0:
			t = lp.x / slider_root.size.x
		elif direction == 1:
			t = 1.0 - (lp.x / slider_root.size.x)
		elif direction == 2:
			t = 1.0 - (lp.y / slider_root.size.y)
		else:
			t = lp.y / slider_root.size.y
		set_value(lerpf(min_val, max_val, clampf(t, 0.0, 1.0)), true)

	func _on_gui_input(ev: InputEvent) -> void:
		if ev is InputEventMouseButton and (ev as InputEventMouseButton).button_index == MOUSE_BUTTON_LEFT:
			_dragging = (ev as InputEventMouseButton).pressed
			if _dragging:
				_update_from_local_pos((ev as InputEventMouseButton).position)
		elif ev is InputEventMouseMotion and _dragging:
			_update_from_local_pos((ev as InputEventMouseMotion).position)


static func attach_all(canvas: UnityCanvas, tree: Dictionary) -> void:
	if canvas == null or tree.is_empty():
		return
	_walk_attach(canvas, tree, "")


static func _walk_attach(canvas: UnityCanvas, spec: Dictionary, parent_path: String) -> void:
	var nm := str(spec.get("name", "Node"))
	var path := nm if parent_path.is_empty() else (parent_path + "/" + nm)
	var ctrl := canvas.find_by_path(path)
	if ctrl != null:
		if spec.has("scroll_rect"):
			var sr: Dictionary = spec["scroll_rect"] as Dictionary
			var vp := canvas.find_by_path(str(sr.get("viewport", "")))
			var cnt := canvas.find_by_path(str(sr.get("content", "")))
			var sb := UnityScrollBehavior.new()
			sb.name = "_UnityScrollBehavior"
			ctrl.add_child(sb)
			sb.setup(ctrl, vp, cnt, bool(sr.get("horizontal", false)), bool(sr.get("vertical", true)))
			ctrl.set_meta("unity_scroll", sb)
		if spec.has("slider"):
			var sl: Dictionary = spec["slider"] as Dictionary
			var fc := canvas.find_by_path(str(sl.get("fill_rect", "")))
			var hc := canvas.find_by_path(str(sl.get("handle_rect", "")))
			var sb2 := UnitySliderBehavior.new()
			sb2.name = "_UnitySliderBehavior"
			ctrl.add_child(sb2)
			sb2.setup(ctrl, fc, hc, sl)
			ctrl.set_meta("unity_slider", sb2)
		if spec.has("toggle"):
			var tg: Dictionary = spec["toggle"] as Dictionary
			var gc := canvas.find_by_path(str(tg.get("graphic", "")))
			var is_on := bool(tg.get("is_on", false))
			ctrl.set_meta("unity_toggle_on", is_on)
			if gc != null:
				gc.visible = is_on
				ctrl.set_meta("unity_toggle_graphic", gc)
		if spec.has("aspect_fitter"):
			var af: Dictionary = spec["aspect_fitter"] as Dictionary
			var mode := int(af.get("mode", 0))
			var ratio := maxf(0.05, float(af.get("ratio", 1.0)))
			ctrl.resized.connect(func() -> void:
				if mode == 1 and ctrl.size.x > 1.0:
					ctrl.custom_minimum_size.y = ctrl.size.x / ratio
				elif mode == 2 and ctrl.size.y > 1.0:
					ctrl.custom_minimum_size.x = ctrl.size.y * ratio
			)
	for ch_v in (spec.get("children", []) as Array):
		if ch_v is Dictionary:
			_walk_attach(canvas, ch_v as Dictionary, path)
