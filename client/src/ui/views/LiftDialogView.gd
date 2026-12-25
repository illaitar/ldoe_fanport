class_name LiftDialogView
extends Control
## 1-to-1 Bunker Alfa Radial Lift Control Wheel rebuilt from APK fef644acfddf0325fdc1526a07598562/UI_LiftPanel
## and LiftDialog.cs ARM64 disassembly (_from=+75 deg, _to=-75 deg, 6 curved LiftSlot wedges, animated LiftSlot_Current).

signal floor_selected(target_floor: int)
signal closed()
signal cancelled()

const COL_CURRENT := Color(0.090, 0.816, 0.812, 1.0)
const COL_AVAILABLE := Color(0.078, 0.471, 0.467, 1.0)
const COL_LOCKED := Color(0.333, 0.333, 0.333, 1.0)
const COL_HOVER := Color(0.140, 0.680, 0.675, 1.0)
const SLOT_ANGLES_DEG := [-75.0, -45.0, -15.0, 15.0, 45.0, 75.0]
const SLOT_FLOOR_MAP := [1, 2, 3, 4, 5, 6]
const ARC_RADIUS: float = 165.0

var _current_floor: int = 1
var _current_slot: int = 0
var _switching: bool = false
var _wheel_root: Control = null
var _current_pivot: Control = null
var _slot_imgs: Array[TextureRect] = []
var _slot_lbls: Array[Label] = []
var _slot_btns: Array[Button] = []
var _slot_locks: Array[TextureRect] = []
var _floor_lbl: Label = null
var _timer_lbl: Label = null
var _hardmode_badge: PanelContainer = null
var _anim_tween: Tween = null


func _ready() -> void:
	name = "LiftDialogView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false
	_build_radial_ui()


func _build_radial_ui() -> void:
	var click_out := Button.new()
	click_out.name = "OutsideDismiss"
	click_out.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	click_out.flat = true
	click_out.focus_mode = Control.FOCUS_NONE
	click_out.pressed.connect(func() -> void:
		if not _switching:
			_cancel_and_close()
	)
	add_child(click_out)

	_wheel_root = Control.new()
	_wheel_root.name = "UI_LiftPanelRoot"
	_wheel_root.anchor_left = 0.5; _wheel_root.anchor_right = 0.5
	_wheel_root.anchor_top = 0.5; _wheel_root.anchor_bottom = 0.5
	_wheel_root.offset_left = 0.0; _wheel_root.offset_right = 0.0
	_wheel_root.offset_top = 8.0; _wheel_root.offset_bottom = 8.0
	_wheel_root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_wheel_root)

	_slot_imgs.clear()
	_slot_lbls.clear()
	_slot_btns.clear()
	_slot_locks.clear()

	for i in range(6):
		var pivot := Control.new()
		pivot.name = "Slot_%d" % i
		pivot.position = Vector2.ZERO
		pivot.rotation_degrees = float(SLOT_ANGLES_DEG[i])
		pivot.mouse_filter = Control.MOUSE_FILTER_IGNORE
		_wheel_root.add_child(pivot)

		var wedge := TextureRect.new()
		wedge.name = "LiftSlotTex"
		wedge.position = Vector2(-56.0, -ARC_RADIUS - 55.0)
		wedge.size = Vector2(112.0, 110.0)
		wedge.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		wedge.stretch_mode = TextureRect.STRETCH_SCALE
		wedge.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_sprite(wedge, "LiftSlot")
		pivot.add_child(wedge)
		_slot_imgs.append(wedge)

		var num := Label.new()
		num.name = "Number"
		num.text = str(SLOT_FLOOR_MAP[i])
		num.position = Vector2(-29.0, -ARC_RADIUS - 28.0)
		num.size = Vector2(58.0, 50.0)
		num.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		num.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		num.add_theme_font_size_override("font_size", 42)
		num.add_theme_color_override("font_color", Color.WHITE)
		num.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.72))
		num.add_theme_constant_override("shadow_offset_x", 1)
		num.add_theme_constant_override("shadow_offset_y", 2)
		if UiSpriteHelper.font_bold() != null:
			num.add_theme_font_override("font", UiSpriteHelper.font_bold())
		num.mouse_filter = Control.MOUSE_FILTER_IGNORE
		pivot.add_child(num)
		_slot_lbls.append(num)

		var lock_ic := TextureRect.new()
		lock_ic.name = "LockIcon"
		lock_ic.position = Vector2(-10.0, -ARC_RADIUS + 13.0)
		lock_ic.size = Vector2(20.0, 20.0)
		lock_ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		if not UiSpriteHelper.apply_sprite(lock_ic, "Icon_Lock_Small"):
			UiSpriteHelper.apply_sprite(lock_ic, "Icon_Lock")
		lock_ic.modulate = Color(0.88, 0.84, 0.62, 0.92)
		lock_ic.visible = (i >= 4)
		pivot.add_child(lock_ic)
		_slot_locks.append(lock_ic)

		var btn := Button.new()
		btn.name = "Button%d" % i
		btn.position = Vector2(-46.0, -ARC_RADIUS - 46.0)
		btn.size = Vector2(92.0, 92.0)
		btn.flat = true
		btn.focus_mode = Control.FOCUS_NONE
		var idx := i
		btn.mouse_entered.connect(func() -> void: _on_slot_hover(idx, true))
		btn.mouse_exited.connect(func() -> void: _on_slot_hover(idx, false))
		btn.pressed.connect(func() -> void: _on_slot_pressed(idx))
		pivot.add_child(btn)
		_slot_btns.append(btn)

	_current_pivot = Control.new()
	_current_pivot.name = "CurrentPivot"
	_current_pivot.position = Vector2.ZERO
	_current_pivot.rotation_degrees = float(SLOT_ANGLES_DEG[0])
	_current_pivot.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_wheel_root.add_child(_current_pivot)

	var cur_tex := TextureRect.new()
	cur_tex.name = "LiftSlotCurrentTex"
	cur_tex.position = Vector2(-56.0, -ARC_RADIUS - 55.0)
	cur_tex.size = Vector2(112.0, 110.0)
	cur_tex.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	cur_tex.stretch_mode = TextureRect.STRETCH_SCALE
	cur_tex.modulate = COL_CURRENT
	cur_tex.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(cur_tex, "LiftSlot_Current")
	_current_pivot.add_child(cur_tex)

	var bottom_bar := VBoxContainer.new()
	bottom_bar.name = "LiftBottomBar"
	bottom_bar.anchor_left = 0.5; bottom_bar.anchor_right = 0.5
	bottom_bar.anchor_top = 0.855; bottom_bar.anchor_bottom = 0.855
	bottom_bar.offset_left = -260.0; bottom_bar.offset_right = 260.0
	bottom_bar.offset_top = -36.0; bottom_bar.offset_bottom = 52.0
	bottom_bar.alignment = BoxContainer.ALIGNMENT_CENTER
	bottom_bar.add_theme_constant_override("separation", 6)
	bottom_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(bottom_bar)

	var pill_row := HBoxContainer.new()
	pill_row.alignment = BoxContainer.ALIGNMENT_CENTER
	pill_row.add_theme_constant_override("separation", 10)
	pill_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	bottom_bar.add_child(pill_row)

	var info_pill := PanelContainer.new()
	info_pill.name = "LiftStatusPill"
	info_pill.custom_minimum_size = Vector2(400.0, 56.0)
	info_pill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	info_pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.05, 0.08, 0.09, 0.88), Color(0.14, 0.56, 0.56, 0.82), 2, 6))
	pill_row.add_child(info_pill)

	var v := VBoxContainer.new()
	v.alignment = BoxContainer.ALIGNMENT_CENTER
	v.add_theme_constant_override("separation", 2)
	v.mouse_filter = Control.MOUSE_FILTER_IGNORE
	info_pill.add_child(v)

	_floor_lbl = Label.new()
	_floor_lbl.text = "ЛИФТ БУНКЕРА «АЛЬФА» • ЭТАЖ 1 (ЛОББИ)"
	_floor_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_floor_lbl.add_theme_font_size_override("font_size", 15)
	_floor_lbl.add_theme_color_override("font_color", Color(0.84, 0.98, 0.96))
	if UiSpriteHelper.font_bold() != null:
		_floor_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	v.add_child(_floor_lbl)

	_timer_lbl = Label.new()
	_timer_lbl.text = ""
	_timer_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_timer_lbl.add_theme_font_size_override("font_size", 13)
	_timer_lbl.add_theme_color_override("font_color", Color(0.76, 0.86, 0.84))
	v.add_child(_timer_lbl)

	var close_btn := Button.new()
	close_btn.name = "LiftCancelBtn"
	close_btn.text = "ВЫЙТИ"
	close_btn.custom_minimum_size = Vector2(96.0, 56.0)
	close_btn.focus_mode = Control.FOCUS_NONE
	close_btn.add_theme_font_size_override("font_size", 14)
	close_btn.add_theme_color_override("font_color", Color(0.92, 0.95, 0.94))
	close_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.10, 0.13, 0.14, 0.90), Color(0.34, 0.44, 0.44, 0.85), 2, 6))
	close_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.16, 0.22, 0.23, 0.95), Color(0.45, 0.65, 0.65, 0.95), 2, 6))
	if UiSpriteHelper.font_bold() != null:
		close_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	close_btn.pressed.connect(func() -> void:
		if not _switching:
			_cancel_and_close()
	)
	pill_row.add_child(close_btn)

	_hardmode_badge = PanelContainer.new()
	_hardmode_badge.name = "HardModeBadge"
	_hardmode_badge.custom_minimum_size = Vector2(310.0, 26.0)
	_hardmode_badge.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	_hardmode_badge.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_hardmode_badge.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.42, 0.08, 0.07, 0.94), Color(0.95, 0.26, 0.20, 0.95), 1, 4))
	_hardmode_badge.visible = false
	bottom_bar.add_child(_hardmode_badge)
	var hml := Label.new()
	hml.text = "ПРОТОКОЛ БЕЗОПАСНОСТИ АКТИВЕН"
	hml.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	hml.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	hml.add_theme_font_size_override("font_size", 12)
	hml.add_theme_color_override("font_color", Color(1.0, 0.86, 0.82))
	if UiSpriteHelper.font_bold() != null:
		hml.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_hardmode_badge.add_child(hml)


func open_for_floor(cur_floor: int) -> void:
	_current_floor = clampi(cur_floor, 1, 4)
	_current_slot = clampi(_current_floor - 1, 0, 5)
	_switching = false
	if _anim_tween != null and _anim_tween.is_valid():
		_anim_tween.kill()
	visible = true
	InputHub.set_gameplay_blocked(true)
	_refresh_slots()
	if _current_pivot != null:
		_current_pivot.rotation_degrees = float(SLOT_ANGLES_DEG[_current_slot])
	_wheel_root.scale = Vector2(0.88, 0.88)
	_wheel_root.modulate.a = 0.0
	var tw := create_tween().set_parallel(true)
	tw.tween_property(_wheel_root, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
	tw.tween_property(_wheel_root, "modulate:a", 1.0, 0.14)


func close_dialog() -> void:
	visible = false
	_switching = false
	InputHub.set_gameplay_blocked(false)
	closed.emit()


func _cancel_and_close() -> void:
	visible = false
	_switching = false
	InputHub.set_gameplay_blocked(false)
	cancelled.emit()
	closed.emit()


func get_slot_count() -> int:
	return _slot_btns.size()


func get_current_slot_angle() -> float:
	return _current_pivot.rotation_degrees if _current_pivot != null else 0.0


func _refresh_slots() -> void:
	for i in range(6):
		var locked := (i >= 4)
		var is_cur := (i == _current_slot)
		_slot_imgs[i].modulate = COL_CURRENT if is_cur else (COL_LOCKED if locked else COL_AVAILABLE)
		_slot_lbls[i].add_theme_color_override("font_color", Color(0.86, 0.88, 0.88, 0.58) if locked else Color.WHITE)
		_slot_locks[i].visible = locked
	var fl_names := {1: "ЭТАЖ 1 (ЛОББИ)", 2: "ЭТАЖ 2", 3: "ЭТАЖ 3", 4: "ЭТАЖ 4"}
	if _floor_lbl != null:
		_floor_lbl.text = "ЛИФТ «АЛЬФА» • %s" % str(fl_names.get(_current_floor, "ЭТАЖ %d" % _current_floor))
	if _hardmode_badge != null:
		_hardmode_badge.visible = WorldState.bunker_hard_mode


func _on_slot_hover(idx: int, hovered: bool) -> void:
	if _switching or idx < 0 or idx >= _slot_imgs.size():
		return
	if idx >= 4 or idx == _current_slot:
		return
	_slot_imgs[idx].modulate = COL_HOVER if hovered else COL_AVAILABLE


func _on_slot_pressed(idx: int) -> void:
	if _switching:
		return
	if idx >= 4:
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -5.0)
		EventBus.toast_requested.emit("Этаж %d заблокирован — требуется ключ-карта!" % SLOT_FLOOR_MAP[idx])
		return
	var target_floor: int = SLOT_FLOOR_MAP[idx]
	if target_floor == _current_floor:
		_cancel_and_close()
		return
	_switching = true
	AudioHub.play_sfx("audio_sounds_terminal_click", -5.0)
	_slot_imgs[_current_slot].modulate = COL_AVAILABLE
	_slot_imgs[idx].modulate = COL_CURRENT
	# Exact LiftDialog::ProcessSwitchLevel rotation timing: 0.22..0.60s + 0.22s settle
	var step_frac := absf(float(idx - _current_slot)) / 5.0
	var dur := clampf(0.22 + step_frac * 0.38, 0.22, 0.60)
	if _anim_tween != null and _anim_tween.is_valid():
		_anim_tween.kill()
	_anim_tween = create_tween()
	_anim_tween.tween_property(_current_pivot, "rotation_degrees", float(SLOT_ANGLES_DEG[idx]), dur).set_trans(Tween.TRANS_SINE).set_ease(Tween.EASE_IN_OUT)
	_anim_tween.tween_interval(0.22)
	_anim_tween.tween_callback(func() -> void:
		AudioHub.play_sfx("sounds_bunker_bravo_elevator2", -2.0)
		visible = false
		_switching = false
		floor_selected.emit(target_floor)
	)


func _input(event: InputEvent) -> void:
	if not visible or _switching:
		return
	if event is InputEventKey and (event as InputEventKey).pressed and not (event as InputEventKey).echo:
		var kc := (event as InputEventKey).keycode
		if kc == KEY_ESCAPE or kc in [KEY_W, KEY_A, KEY_S, KEY_D, KEY_UP, KEY_DOWN, KEY_LEFT, KEY_RIGHT]:
			_cancel_and_close()
			get_viewport().set_input_as_handled()
		elif kc >= KEY_1 and kc <= KEY_6:
			_on_slot_pressed(kc - KEY_1)
			get_viewport().set_input_as_handled()


func _process(_delta: float) -> void:
	if visible and _timer_lbl != null:
		var rem_s := WorldState.get_bunker_reset_remaining_str()
		if rem_s == "Закрыт" or not WorldState.bunker_unlocked:
			_timer_lbl.text = "Бункер закрыт — введите код доступа на поверхности"
		else:
			_timer_lbl.text = "Обновление бункера через: %s" % rem_s
