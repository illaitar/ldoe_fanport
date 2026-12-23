class_name SettingsDialogView
extends Control
## 1-to-1 LDOE SettingsDialog bound directly to APK cd18a82685e0a7dcd72c6d599dc8f7cf/SettingsDialog.
## Controls Sound, Music, Mobile/PC HUD toggle, 60/120 FPS toggle, and manual Save Game.

signal closed()
signal save_requested()

const PREFAB_KEY: String = "cd18a82685e0a7dcd72c6d599dc8f7cf/SettingsDialog"

var _built: UnityUiBuilder.BuiltUi = null
var _apk_root: Control = null
var _sound_ctrl: Control = null
var _music_ctrl: Control = null
var _kb_check: ColorRect = null
var _fps_check: ColorRect = null
var _fps_lbl: Label = null
var _kb_lbl: Label = null


func _ready() -> void:
	name = "SettingsDialogView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false
	_build_from_apk()


func open_dialog() -> void:
	visible = true
	InputHub.set_gameplay_blocked(true)
	_refresh_visuals()


func close_dialog() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	closed.emit()


func _build_from_apk() -> void:
	_built = UnityUiBuilder.build_from_pack(
		PREFAB_KEY,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _built == null or _built.root == null:
		return
	_apk_root = _built.root
	add_child(_apk_root)

	# Hide online/social/store/SDK clutter buttons not applicable to local standalone build
	for hide_nm in [
		"ButtonNotifications", "DevBlogButton", "SupportButton", "DiscordButton",
		"VkButton", "FBButton", "ButtonNews", "ButtonGameCenter", "ButtonGooglePlay",
		"ButtonKefirId", "ButtonKefirIdLogout", "HyaweiButton", "PrivacyButton",
		"RulesButton", "StickerButton", "BikeControlsPanel", "RecordingPanel",
		"SettingsSaved", "FpsToggleShowButton", "TermsPrivacyButton", "ButtonGUID", "GUID",
	]:
		var n := _built.find_first(hide_nm)
		if n != null:
			n.visible = false

	# Wire Close button (vertical ✕ ЗАКРЫТЬ strip)
	var close_btn := UnityUiBuilder.get_button(_built.find_first("ButtonClose"))
	if close_btn != null:
		close_btn.pressed.connect(close_dialog)

	# Wire Sound & Music toggles
	_sound_ctrl = _built.find_first("SoundButton")
	var sound_btn := UnityUiBuilder.get_button(_sound_ctrl)
	if sound_btn != null:
		sound_btn.pressed.connect(func() -> void:
			WorldState.sound_enabled = not WorldState.sound_enabled
			apply_runtime_settings()
			_refresh_visuals()
			EventBus.toast_requested.emit("Звук: %s" % ("ВКЛ" if WorldState.sound_enabled else "ВЫКЛ"))
		)

	_music_ctrl = _built.find_first("MusicButton")
	var music_btn := UnityUiBuilder.get_button(_music_ctrl)
	if music_btn != null:
		music_btn.pressed.connect(func() -> void:
			WorldState.music_enabled = not WorldState.music_enabled
			apply_runtime_settings()
			_refresh_visuals()
			EventBus.toast_requested.emit("Музыка: %s" % ("ВКЛ" if WorldState.music_enabled else "ВЫКЛ"))
		)

	# Populate Language & Graphics info labels cleanly
	var lang_p := _built.find_first("LanguagePanel")
	if lang_p != null:
		var ll := UnityUiBuilder.find_label(lang_p)
		if ll != null:
			ll.text = "Язык: Русский (LDoE 1.55.2)"
	var gfx_p := _built.find_first("GraphicsPanel")
	if gfx_p != null:
		var gl := Label.new()
		gl.text = "Metal 4.0 Forward+ (Максимальное)"
		gl.anchor_left = 0.0; gl.anchor_right = 1.0; gl.anchor_top = 0.42; gl.anchor_bottom = 1.0
		gl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		gl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		gl.add_theme_font_size_override("font_size", 16)
		gl.add_theme_color_override("font_color", Color(0.95, 0.98, 0.96))
		if UiSpriteHelper.font_bold() != null:
			gl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		gl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		gfx_p.add_child(gl)

	# Wire BottomPanel Keyboard/Mobile HUD Toggle & FPS Toggle cleanly INSIDE the dark bar!
	var kb_panel := _built.find_first("KeyboardControlPanel")
	if kb_panel != null:
		kb_panel.anchor_left = 0.0; kb_panel.anchor_right = 0.0
		kb_panel.anchor_top = 0.0; kb_panel.anchor_bottom = 0.0
		kb_panel.offset_left = 28.0; kb_panel.offset_right = 340.0
		kb_panel.offset_top = 14.0; kb_panel.offset_bottom = 54.0
		var tk := _built.find_first("ToggleKeyboard")
		if tk != null:
			for ch in tk.get_children():
				if ch is Control:
					(ch as Control).visible = false
			tk.anchor_left = 0.0; tk.anchor_right = 0.0; tk.anchor_top = 0.5; tk.anchor_bottom = 0.5
			tk.offset_left = 0.0; tk.offset_right = 32.0; tk.offset_top = -16.0; tk.offset_bottom = 16.0
			_kb_check = _make_toggle_box(tk, func() -> void:
				WorldState.mobile_hud_enabled = not WorldState.mobile_hud_enabled
				apply_runtime_settings()
				_refresh_visuals()
				EventBus.toast_requested.emit("Режим HUD: %s" % ("Сенсорный (1:1)" if WorldState.mobile_hud_enabled else "Клавиатура (ПК)"))
			)
		_kb_lbl = kb_panel.get_node_or_null("Label") as Label
		if _kb_lbl != null:
			_kb_lbl.anchor_left = 0.0; _kb_lbl.anchor_right = 1.0; _kb_lbl.anchor_top = 0.0; _kb_lbl.anchor_bottom = 1.0
			_kb_lbl.offset_left = 46.0; _kb_lbl.offset_right = 0.0; _kb_lbl.offset_top = 0.0; _kb_lbl.offset_bottom = 0.0
			_kb_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
			_kb_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			_kb_lbl.add_theme_color_override("font_color", Color(0.92, 0.96, 0.94))

	var fps_panel := _built.find_first("FpsPanel")
	if fps_panel != null:
		fps_panel.anchor_left = 0.0; fps_panel.anchor_right = 0.0
		fps_panel.anchor_top = 0.0; fps_panel.anchor_bottom = 0.0
		fps_panel.offset_left = 370.0; fps_panel.offset_right = 660.0
		fps_panel.offset_top = 14.0; fps_panel.offset_bottom = 54.0
		var tf := _built.find_first("ToggleFps")
		if tf != null:
			for ch in tf.get_children():
				if ch is Control:
					(ch as Control).visible = false
			tf.anchor_left = 0.0; tf.anchor_right = 0.0; tf.anchor_top = 0.5; tf.anchor_bottom = 0.5
			tf.offset_left = 0.0; tf.offset_right = 32.0; tf.offset_top = -16.0; tf.offset_bottom = 16.0
			_fps_check = _make_toggle_box(tf, func() -> void:
				WorldState.target_fps = 120 if WorldState.target_fps <= 60 else 60
				apply_runtime_settings()
				_refresh_visuals()
				EventBus.toast_requested.emit("Частота кадров: %d FPS" % WorldState.target_fps)
			)
		_fps_lbl = fps_panel.get_node_or_null("Label") as Label
		if _fps_lbl != null:
			_fps_lbl.anchor_left = 0.0; _fps_lbl.anchor_right = 1.0; _fps_lbl.anchor_top = 0.0; _fps_lbl.anchor_bottom = 1.0
			_fps_lbl.offset_left = 46.0; _fps_lbl.offset_right = 0.0; _fps_lbl.offset_top = 0.0; _fps_lbl.offset_bottom = 0.0
			_fps_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
			_fps_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			_fps_lbl.add_theme_color_override("font_color", Color(0.92, 0.96, 0.94))

	# Add crisp "СОХРАНИТЬ ИГРУ" button in the right column of MainSettingsPanel (authentic LDoE teal button style)
	var msp := _built.find_first("MainSettingsPanel")
	if msp != null:
		var save_btn := Button.new()
		save_btn.text = "СОХРАНИТЬ ИГРУ"
		save_btn.anchor_left = 0.5; save_btn.anchor_right = 0.5
		save_btn.anchor_top = 0.5; save_btn.anchor_bottom = 0.5
		save_btn.offset_left = 20; save_btn.offset_right = 370
		save_btn.offset_top = -60; save_btn.offset_bottom = -4
		save_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.40, 0.39, 0.94), Color(0.26, 0.84, 0.80, 0.95), 2, 2))
		save_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.14, 0.48, 0.46, 0.98), Color(0.36, 0.94, 0.90, 1.0), 2, 2))
		save_btn.add_theme_font_size_override("font_size", 18)
		save_btn.add_theme_color_override("font_color", Color(0.95, 0.98, 0.96))
		if UiSpriteHelper.font_bold() != null:
			save_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
		save_btn.pressed.connect(func() -> void:
			save_requested.emit()
			EventBus.toast_requested.emit("Прогресс сохранён!")
		)
		msp.add_child(save_btn)

		var hint_lbl := Label.new()
		hint_lbl.text = "Управление ПК:\nWASD — движение | Space — атака | E — действие\nC / Shift — стелс | Q / R — быстрые слоты\nTab — инвентарь | K — крафт | M — карта | B — стройка\nF2 — переключить сенсорный джойстик"
		hint_lbl.anchor_left = 0.5; hint_lbl.anchor_right = 0.5
		hint_lbl.anchor_top = 0.5; hint_lbl.anchor_bottom = 0.5
		hint_lbl.offset_left = 20; hint_lbl.offset_right = 385
		hint_lbl.offset_top = 12; hint_lbl.offset_bottom = 132
		hint_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD
		hint_lbl.add_theme_font_size_override("font_size", 14)
		hint_lbl.add_theme_color_override("font_color", Color(0.84, 0.88, 0.84, 0.92))
		if UiSpriteHelper.font_regular() != null:
			hint_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
		msp.add_child(hint_lbl)

	var srv := _built.find_first("ServerLabel") as Label
	if srv != null:
		srv.text = "LDoE 1.55.2 — Локальный сервер (Metal 4.0)"

	_refresh_visuals()


func _make_toggle_box(host: Control, cb: Callable) -> ColorRect:
	var box := Panel.new()
	box.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	box.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.16, 0.15, 0.92), Color(0.32, 0.82, 0.78, 0.92), 2, 3))
	box.mouse_filter = Control.MOUSE_FILTER_IGNORE
	host.add_child(box)
	var fill := ColorRect.new()
	fill.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	fill.offset_left = 5; fill.offset_top = 5; fill.offset_right = -5; fill.offset_bottom = -5
	fill.color = Color(0.24, 0.88, 0.80, 1.0)
	fill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	box.add_child(fill)
	var btn := Button.new()
	btn.flat = true
	btn.focus_mode = Control.FOCUS_NONE
	btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	btn.add_theme_stylebox_override("normal", StyleBoxEmpty.new())
	btn.add_theme_stylebox_override("hover", StyleBoxEmpty.new())
	btn.add_theme_stylebox_override("pressed", StyleBoxEmpty.new())
	btn.pressed.connect(cb)
	host.add_child(btn)
	return fill


func _refresh_visuals() -> void:
	if _sound_ctrl != null:
		_sound_ctrl.modulate = Color(1.0, 1.0, 1.0, 1.0) if WorldState.sound_enabled else Color(0.50, 0.50, 0.50, 0.65)
	if _music_ctrl != null:
		_music_ctrl.modulate = Color(1.0, 1.0, 1.0, 1.0) if WorldState.music_enabled else Color(0.50, 0.50, 0.50, 0.65)
	if _kb_check != null:
		_kb_check.visible = not WorldState.mobile_hud_enabled
	if _kb_lbl != null:
		_kb_lbl.text = "Клавиатура (ПК)" if not WorldState.mobile_hud_enabled else "Сенсор (телефон)"
	if _fps_check != null:
		_fps_check.visible = WorldState.target_fps > 60
	if _fps_lbl != null:
		_fps_lbl.text = "%d FPS" % WorldState.target_fps


static func apply_runtime_settings() -> void:
	AudioServer.set_bus_mute(0, not WorldState.sound_enabled)
	Engine.max_fps = 0 if WorldState.target_fps > 60 else 60
	EventBus.settings_changed.emit()
