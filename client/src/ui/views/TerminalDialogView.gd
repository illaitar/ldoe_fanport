class_name TerminalDialogView
extends Control
## 1-to-1 Bunker Alfa Keypad Terminal bound to APK d4925a3cb931c4678ee5c304be408cb0/TerminalDialog
## and Hard Mode Security Terminal (18a1e217e895242d0a4efca518a41329/HardModeTerminalDialog).

signal code_accepted()
signal code_rejected()
signal hardmode_activated()
signal closed()

const KEYPAD_PREFAB: String = "d4925a3cb931c4678ee5c304be408cb0/TerminalDialog"
const HARDMODE_PREFAB: String = "18a1e217e895242d0a4efca518a41329/HardModeTerminalDialog"

var _apk_root: Control = null
var _hardmode_root: Control = null
var _input_lbl: Label = null
var _denied_lbl: Label = null
var _hint_lbl: Label = null
var _cursor: Control = null
var _cursor_base_left: float = 0.0
var _cursor_w: float = 18.0
var _confirm_ctrl: Control = null
var _confirm_lbl: Label = null
var _entered: String = ""
var _blink_t: float = 0.0


func _ready() -> void:
	name = "TerminalDialogView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false
	_build_keypad()
	_build_hardmode()


func open_keypad() -> void:
	visible = true
	if _hardmode_root != null:
		_hardmode_root.visible = false
	if _apk_root != null:
		_apk_root.visible = true
	_entered = ""
	if _denied_lbl != null:
		_denied_lbl.visible = false
	_refresh_input()
	if _hint_lbl != null:
		_hint_lbl.text = "Записанный код с радио: %s" % WorldState.bunker_code if WorldState.bunker_code_known else "Узнайте дневной код доступа по радио на базе"
	InputHub.set_gameplay_blocked(true)


var _hm_activating: bool = false
var _hm_progress_bar: Control = null
var _hm_progress_level: Control = null
var _hm_status_panel: Control = null
var _hm_status_lbl: Label = null
var _hm_confirm_btn: Button = null
var _hm_header_lbl: Label = null
var _hm_desc_lbl: Label = null


func open_hardmode() -> void:
	visible = true
	_hm_activating = false
	if _apk_root != null:
		_apk_root.visible = false
	if _hardmode_root != null:
		_hardmode_root.visible = true
		if _hm_header_lbl != null:
			_hm_header_lbl.text = AssetRegistry.tr_i2("ui_hard_mode_dialog_caption", "Внимание!").to_upper()
		if _hm_desc_lbl != null:
			_hm_desc_lbl.text = AssetRegistry.tr_i2("ui_hard_mode_dialog_description", "Активация протокола защиты приведёт к мобилизации дополнительного персонала бункера.\n\nЭто действие уже невозможно будет отменить.")
		if _hm_progress_bar != null:
			_hm_progress_bar.visible = false
		if _hm_confirm_btn != null:
			_hm_confirm_btn.visible = not WorldState.bunker_hard_mode
		if _hm_status_panel != null:
			_hm_status_panel.visible = WorldState.bunker_hard_mode
			if _hm_status_lbl != null:
				_hm_status_lbl.text = AssetRegistry.tr_i2("ui_hard_mode_dialog_activate_label", "Протокол активирован").to_upper()
	InputHub.set_gameplay_blocked(true)


func close_dialog() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	closed.emit()


func _build_keypad() -> void:
	_apk_root = UnityUiBuilder.build_prefab(KEYPAD_PREFAB)
	if _apk_root == null:
		return
	UnityUiBuilder.activate_dialog(_apk_root)
	add_child(_apk_root)

	_input_lbl = _find_node(_apk_root, "InputText") as Label
	_denied_lbl = _find_node(_apk_root, "DeniedText") as Label
	_cursor = _find_node(_apk_root, "InputCursor")
	if _cursor != null:
		_cursor_base_left = _cursor.offset_left
		_cursor_w = maxf(16.0, _cursor.offset_right - _cursor.offset_left)
	if _denied_lbl != null:
		_denied_lbl.visible = false

	var apk_close := _find_node(_apk_root, "ButtonClose")
	if apk_close != null:
		apk_close.visible = false
	var exit_b := UnityUiBuilder.get_button(_find_node(_apk_root, "ButtonExit"))
	if exit_b != null:
		exit_b.pressed.connect(close_dialog)
	var ads_b := _find_node(_apk_root, "AdsButton Variant")
	if ads_b != null:
		ads_b.visible = false

	# Frame the 5-digit code input cleanly matching keypad width, with clear vertical gap below "Введите пароль:"
	if _input_lbl != null and _input_lbl.get_parent() is Control:
		var k1 := _find_node(_apk_root, "Key_1")
		var k7 := _find_node(_apk_root, "Key_7")
		_input_lbl.offset_top += 8.0
		_input_lbl.offset_bottom += 12.0
		if k1 != null and k7 != null:
			_input_lbl.offset_left = k1.offset_left + 10.0
			_input_lbl.offset_right = k7.offset_right - 10.0
		_input_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		var inp_box := Panel.new()
		inp_box.name = "CodeSlotBox"
		inp_box.anchor_left = _input_lbl.anchor_left; inp_box.anchor_right = _input_lbl.anchor_right
		inp_box.anchor_top = _input_lbl.anchor_top; inp_box.anchor_bottom = _input_lbl.anchor_bottom
		inp_box.offset_left = (k1.offset_left if k1 != null else (_input_lbl.offset_left - 10.0))
		inp_box.offset_right = (k7.offset_right if k7 != null else (_input_lbl.offset_right + 10.0))
		inp_box.offset_top = _input_lbl.offset_top - 4.0; inp_box.offset_bottom = _input_lbl.offset_bottom + 4.0
		inp_box.mouse_filter = Control.MOUSE_FILTER_IGNORE
		inp_box.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.11, 0.07, 0.85), Color(0.32, 0.68, 0.36, 0.85), 2, 4))
		_input_lbl.get_parent().add_child(inp_box)
		_input_lbl.get_parent().move_child(inp_box, _input_lbl.get_index())
	if _cursor != null:
		_cursor.visible = false

	_confirm_ctrl = _find_node(_apk_root, "ButtonConfirm")
	var confirm_b := UnityUiBuilder.get_button(_confirm_ctrl)
	if confirm_b != null:
		confirm_b.pressed.connect(_submit_code)
	if _confirm_ctrl != null:
		# Hide Unity's raw square white 1px border image behind our rounded ConfirmPhosphorBg!
		_confirm_ctrl.self_modulate = Color(0.0, 0.0, 0.0, 0.0)
		for ch in _confirm_ctrl.get_children():
			if ch is Label or (ch is Control and not (ch is BaseButton)):
				(ch as Control).visible = false
		var cbg := Panel.new()
		cbg.name = "ConfirmPhosphorBg"
		cbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		cbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		_confirm_ctrl.add_child(cbg)
		_confirm_lbl = Label.new()
		_confirm_lbl.text = "ПРИНЯТЬ"
		_confirm_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		_confirm_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		_confirm_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		_confirm_lbl.add_theme_font_size_override("font_size", 21)
		if UiSpriteHelper.font_bold() != null:
			_confirm_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		_confirm_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		cbg.add_child(_confirm_lbl)
		_update_confirm_visual()

	# Bind & style all 13 real APK keypad keys cleanly (standard C / * / ← keys, zero overlap!)
	var key_map := [
		["Key_1", "1"], ["Key_2", "2"], ["Key_3", "3"], ["Key_4", "4"],
		["Key_5", "5"], ["Key_6", "6"], ["Key_7", "7"], ["Key_8", "8"],
		["Key_9", "9"], ["Key_0", "0"], ["Key_Space", "C"], ["Key_Sharp", "*"], ["Key_Backspace", "←"],
	]
	for pair in key_map:
		var kn: String = pair[0]
		var ch: String = pair[1]
		var kctrl := _find_node(_apk_root, kn)
		if kctrl != null:
			for old_ch in kctrl.get_children():
				if old_ch is Label or (old_ch is Control and not (old_ch is BaseButton)):
					(old_ch as Control).visible = false
			kctrl.self_modulate = Color(0.13, 0.20, 0.14, 1.0)
			var kbg := Panel.new()
			kbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			kbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.17, 0.12, 0.96), Color(0.36, 0.64, 0.40, 0.95), 2, 4))
			kbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
			kctrl.add_child(kbg)
			var lbl := Label.new()
			lbl.text = ch
			lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			lbl.add_theme_font_size_override("font_size", 28)
			lbl.add_theme_color_override("font_color", Color(0.76, 1.0, 0.72))
			if UiSpriteHelper.font_bold() != null:
				lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
			lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			kbg.add_child(lbl)
			var kb := UnityUiBuilder.get_button(kctrl)
			if kb != null:
				kb.pressed.connect(func() -> void: _on_key_press(ch))

	_apk_root.add_child(LootDialogView.make_close_strip(close_dialog))

	_hint_lbl = Label.new()
	_hint_lbl.anchor_left = 0.464; _hint_lbl.anchor_right = 0.464
	_hint_lbl.anchor_top = 0.88; _hint_lbl.anchor_bottom = 0.88
	_hint_lbl.offset_left = -240; _hint_lbl.offset_right = 240; _hint_lbl.offset_top = -16; _hint_lbl.offset_bottom = 16
	_hint_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_hint_lbl.add_theme_font_size_override("font_size", 17)
	_hint_lbl.add_theme_color_override("font_color", Color(0.58, 0.94, 0.62))
	if UiSpriteHelper.font_bold() != null:
		_hint_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_apk_root.add_child(_hint_lbl)


func _build_hardmode() -> void:
	_hardmode_root = Control.new()
	_hardmode_root.name = "HardModeTerminalRoot"
	_hardmode_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_hardmode_root.visible = false
	add_child(_hardmode_root)

	_hardmode_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	var card := PanelContainer.new()
	card.name = "SecurityProtocolCard"
	card.anchor_left = 0.464; card.anchor_right = 0.464
	card.anchor_top = 0.50; card.anchor_bottom = 0.50
	card.offset_left = -335.0; card.offset_right = 335.0
	card.offset_top = -205.0; card.offset_bottom = 205.0
	card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.10, 0.96), Color(0.74, 0.22, 0.18, 0.88), 2, 6))
	_hardmode_root.add_child(card)

	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left", 36)
	margin.add_theme_constant_override("margin_right", 36)
	margin.add_theme_constant_override("margin_top", 28)
	margin.add_theme_constant_override("margin_bottom", 28)
	card.add_child(margin)

	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", 18)
	v.alignment = BoxContainer.ALIGNMENT_CENTER
	margin.add_child(v)

	var hdr_bar := PanelContainer.new()
	hdr_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.32, 0.08, 0.07, 0.88), Color(0.92, 0.28, 0.22, 0.90), 1, 4))
	v.add_child(hdr_bar)
	var hpad := MarginContainer.new()
	hpad.add_theme_constant_override("margin_left", 16); hpad.add_theme_constant_override("margin_right", 16)
	hpad.add_theme_constant_override("margin_top", 10); hpad.add_theme_constant_override("margin_bottom", 10)
	hdr_bar.add_child(hpad)
	var hrow := HBoxContainer.new()
	hrow.alignment = BoxContainer.ALIGNMENT_CENTER
	hrow.add_theme_constant_override("separation", 12)
	hpad.add_child(hrow)
	var warn_ic := TextureRect.new()
	warn_ic.custom_minimum_size = Vector2(28, 28)
	warn_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	if not UiSpriteHelper.apply_sprite(warn_ic, "Icon_Attention"):
		UiSpriteHelper.apply_sprite(warn_ic, "Icon_Alarm")
	warn_ic.modulate = Color(1.0, 0.42, 0.34)
	hrow.add_child(warn_ic)
	_hm_header_lbl = Label.new()
	_hm_header_lbl.text = "ВНИМАНИЕ!"
	_hm_header_lbl.add_theme_font_size_override("font_size", 26)
	_hm_header_lbl.add_theme_color_override("font_color", Color(1.0, 0.88, 0.84))
	if UiSpriteHelper.font_bold() != null:
		_hm_header_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hrow.add_child(_hm_header_lbl)

	var sub_lbl := Label.new()
	sub_lbl.text = "ПРОТОКОЛ БЕЗОПАСНОСТИ БУНКЕРА «АЛЬФА»"
	sub_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	sub_lbl.add_theme_font_size_override("font_size", 13)
	sub_lbl.add_theme_color_override("font_color", Color(0.86, 0.56, 0.48))
	if UiSpriteHelper.font_bold() != null:
		sub_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	v.add_child(sub_lbl)

	_hm_desc_lbl = Label.new()
	_hm_desc_lbl.text = AssetRegistry.tr_i2("ui_hard_mode_dialog_description", "Активация протокола защиты приведёт к мобилизации дополнительного персонала бункера.\n\nЭто действие уже невозможно будет отменить.")
	_hm_desc_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_hm_desc_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_hm_desc_lbl.size_flags_vertical = Control.SIZE_EXPAND_FILL
	_hm_desc_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_hm_desc_lbl.add_theme_font_size_override("font_size", 18)
	_hm_desc_lbl.add_theme_color_override("font_color", Color(0.90, 0.92, 0.90))
	if UiSpriteHelper.font_regular() != null:
		_hm_desc_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	v.add_child(_hm_desc_lbl)

	_hm_progress_bar = Panel.new()
	_hm_progress_bar.name = "ProgressBar"
	_hm_progress_bar.custom_minimum_size = Vector2(0.0, 26.0)
	_hm_progress_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.07, 0.08, 0.95), Color(0.75, 0.24, 0.20, 0.85), 2, 4))
	_hm_progress_bar.visible = false
	v.add_child(_hm_progress_bar)
	_hm_progress_level = ColorRect.new()
	_hm_progress_level.name = "Level"
	_hm_progress_level.color = Color(0.92, 0.22, 0.16, 0.95)
	_hm_progress_level.anchor_left = 0.0; _hm_progress_level.anchor_right = 0.0
	_hm_progress_level.anchor_top = 0.0; _hm_progress_level.anchor_bottom = 1.0
	_hm_progress_level.offset_left = 3.0; _hm_progress_level.offset_right = -3.0
	_hm_progress_level.offset_top = 3.0; _hm_progress_level.offset_bottom = -3.0
	_hm_progress_bar.add_child(_hm_progress_level)

	_hm_confirm_btn = Button.new()
	_hm_confirm_btn.name = "ButtonConfirm"
	_hm_confirm_btn.text = AssetRegistry.tr_i2("ui_hard_mode_dialog_activate_button", "Запуск").to_upper()
	_hm_confirm_btn.custom_minimum_size = Vector2(360.0, 56.0)
	_hm_confirm_btn.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	_hm_confirm_btn.focus_mode = Control.FOCUS_NONE
	_hm_confirm_btn.add_theme_font_size_override("font_size", 22)
	_hm_confirm_btn.add_theme_color_override("font_color", Color(1.0, 0.97, 0.95))
	_hm_confirm_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.78, 0.17, 0.14, 0.96), Color(1.0, 0.42, 0.34, 0.95), 2, 5))
	_hm_confirm_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.90, 0.22, 0.18, 0.98), Color(1.0, 0.56, 0.46, 1.0), 2, 5))
	_hm_confirm_btn.add_theme_stylebox_override("pressed", UiSpriteHelper.make_panel_style(Color(0.62, 0.12, 0.10, 0.98), Color(0.95, 0.34, 0.28, 0.95), 2, 5))
	if UiSpriteHelper.font_bold() != null:
		_hm_confirm_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_hm_confirm_btn.pressed.connect(_start_hardmode_activation)
	v.add_child(_hm_confirm_btn)

	_hm_status_panel = PanelContainer.new()
	_hm_status_panel.name = "StatusPanel"
	_hm_status_panel.custom_minimum_size = Vector2(380.0, 48.0)
	_hm_status_panel.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	_hm_status_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.36, 0.08, 0.07, 0.92), Color(0.96, 0.32, 0.24, 0.95), 2, 4))
	_hm_status_panel.visible = false
	v.add_child(_hm_status_panel)
	_hm_status_lbl = Label.new()
	_hm_status_lbl.text = AssetRegistry.tr_i2("ui_hard_mode_dialog_activate_label", "Протокол активирован").to_upper()
	_hm_status_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_hm_status_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_hm_status_lbl.add_theme_font_size_override("font_size", 18)
	_hm_status_lbl.add_theme_color_override("font_color", Color(1.0, 0.88, 0.84))
	if UiSpriteHelper.font_bold() != null:
		_hm_status_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_hm_status_panel.add_child(_hm_status_lbl)

	_hardmode_root.add_child(LootDialogView.make_close_strip(close_dialog))


func _start_hardmode_activation() -> void:
	if _hm_activating or WorldState.bunker_hard_mode:
		return
	_hm_activating = true
	AudioHub.play_sfx("audio_sounds_terminal_click", -5.0)
	if _hm_confirm_btn != null:
		_hm_confirm_btn.visible = false
	if _hm_progress_bar != null:
		_hm_progress_bar.visible = true
	if _hm_progress_level != null:
		_hm_progress_level.anchor_right = 0.0
		var tw := create_tween()
		tw.tween_property(_hm_progress_level, "anchor_right", 1.0, 0.95).set_trans(Tween.TRANS_SINE)
		tw.tween_callback(_finish_hardmode_activation)
	else:
		_finish_hardmode_activation()


func _finish_hardmode_activation() -> void:
	_hm_activating = false
	WorldState.activate_bunker_hard_mode()
	AudioHub.play_sfx("sounds_bunker_hard_mode_alarm", -2.0)
	if _hm_progress_bar != null:
		_hm_progress_bar.visible = false
	if _hm_status_panel != null:
		_hm_status_panel.visible = true
		if _hm_status_lbl != null:
			_hm_status_lbl.text = AssetRegistry.tr_i2("ui_hard_mode_dialog_activate_label", "Протокол активирован").to_upper()
	EventBus.toast_requested.emit("Протокол безопасности активирован! Этажи 2–4 сброшены в сложный режим.")
	hardmode_activated.emit()
	var tw := create_tween()
	tw.tween_interval(0.55)
	tw.tween_callback(close_dialog)


func _on_key_press(ch: String) -> void:
	if _denied_lbl != null:
		_denied_lbl.visible = false
	if ch == "C":
		_entered = ""
	elif ch == "←":
		if _entered.length() > 0:
			_entered = _entered.substr(0, _entered.length() - 1)
	elif ch != "*" and _entered.length() < 8:
		_entered += ch
	AudioHub.play_sfx("audio_sounds_terminal_click", -8.0)
	_blink_t = 0.0
	_refresh_input()


func _refresh_input() -> void:
	if _input_lbl != null:
		if _entered.is_empty():
			_input_lbl.text = "• • • • •"
			_input_lbl.add_theme_color_override("font_color", Color(0.46, 0.78, 0.50, 0.82))
		else:
			_input_lbl.text = _entered
			_input_lbl.add_theme_color_override("font_color", Color(0.78, 1.0, 0.74, 1.0))
	if _cursor != null:
		_cursor.offset_left = _cursor_base_left + float(_entered.length()) * _cursor_w
		_cursor.offset_right = _cursor.offset_left + _cursor_w
	_update_confirm_visual()


func _update_confirm_visual() -> void:
	if _confirm_ctrl == null:
		return
	var n := _entered.length()
	var cbg := _confirm_ctrl.get_node_or_null("ConfirmPhosphorBg") as Panel
	if cbg != null:
		if n >= 5:
			cbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.16, 0.48, 0.20, 0.98), Color(0.48, 1.0, 0.46, 1.0), 2, 4))
		elif n > 0:
			cbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.30, 0.16, 0.96), Color(0.36, 0.78, 0.40, 0.95), 2, 4))
		else:
			cbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.18, 0.12, 0.95), Color(0.32, 0.60, 0.36, 0.92), 2, 4))
	_confirm_ctrl.self_modulate = Color(0.16, 0.96, 0.24, 0.0) if n >= 5 else (Color(0.12, 0.45, 0.16, 0.0) if n > 0 else Color(0.10, 0.18, 0.12, 0.0))
	if _confirm_lbl != null:
		_confirm_lbl.add_theme_color_override("font_color", Color.WHITE if n >= 5 else Color(0.76, 0.98, 0.74))


func _submit_code() -> void:
	if _entered == WorldState.bunker_code:
		WorldState.unlock_bunker_cycle()
		close_dialog()
		code_accepted.emit()
	else:
		if _denied_lbl != null:
			_denied_lbl.visible = true
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -3.0)
		code_rejected.emit()
		_entered = ""
		_refresh_input()


func _input(event: InputEvent) -> void:
	if not visible or _apk_root == null or not _apk_root.visible:
		return
	if event is InputEventKey and (event as InputEventKey).pressed and not (event as InputEventKey).echo:
		var kc := (event as InputEventKey).keycode
		if kc >= KEY_0 and kc <= KEY_9:
			_on_key_press(str(kc - KEY_0))
			get_viewport().set_input_as_handled()
		elif kc == KEY_BACKSPACE:
			_on_key_press("←")
			get_viewport().set_input_as_handled()
		elif kc == KEY_ENTER or kc == KEY_KP_ENTER:
			_submit_code()
			get_viewport().set_input_as_handled()
		elif kc == KEY_ESCAPE:
			close_dialog()
			get_viewport().set_input_as_handled()


func _process(delta: float) -> void:
	if visible and _cursor != null:
		_blink_t += delta
		_cursor.visible = fmod(_blink_t, 0.9) < 0.48


func _find_label(root: Node) -> Label:
	if root is Label:
		return root as Label
	for ch in root.get_children():
		var hit := _find_label(ch)
		if hit != null:
			return hit
	return null


func _find_node(root: Node, target: String) -> Control:
	if root.name == target and root is Control:
		return root as Control
	for ch in root.get_children():
		var hit := _find_node(ch, target)
		if hit != null:
			return hit
	return null
