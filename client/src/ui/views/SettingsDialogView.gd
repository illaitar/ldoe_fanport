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
var _sound_badge: Label = null
var _music_badge: Label = null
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

	# Replace APK ButtonClose with uniform full-game vertical Close strip
	var apk_close := _built.find_first("ButtonClose")
	if apk_close != null:
		apk_close.visible = false
	add_child(LootDialogView.make_close_strip(close_dialog))

	# Wire Sound & Music toggles with crisp ВКЛ / ВЫКЛ badges
	_sound_ctrl = _built.find_first("SoundButton")
	var sound_btn := UnityUiBuilder.get_button(_sound_ctrl)
	if sound_btn != null:
		sound_btn.pressed.connect(func() -> void:
			WorldState.sound_enabled = not WorldState.sound_enabled
			apply_runtime_settings()
			_refresh_visuals()
			EventBus.toast_requested.emit("Звук: %s" % ("ВКЛ" if WorldState.sound_enabled else "ВЫКЛ"))
		)
	if _sound_ctrl != null:
		_sound_ctrl.offset_top += 18.0
		_sound_ctrl.offset_bottom += 18.0
		_sound_badge = _attach_state_badge(_sound_ctrl, "ЗВУК: ВКЛ")

	_music_ctrl = _built.find_first("MusicButton")
	var music_btn := UnityUiBuilder.get_button(_music_ctrl)
	if music_btn != null:
		music_btn.pressed.connect(func() -> void:
			WorldState.music_enabled = not WorldState.music_enabled
			apply_runtime_settings()
			_refresh_visuals()
			EventBus.toast_requested.emit("Музыка: %s" % ("ВКЛ" if WorldState.music_enabled else "ВЫКЛ"))
		)
	if _music_ctrl != null:
		_music_ctrl.offset_top += 18.0
		_music_ctrl.offset_bottom += 18.0
		_music_badge = _attach_state_badge(_music_ctrl, "МУЗЫКА: ВКЛ")

	# Populate Language & Graphics info labels cleanly with symmetric header & spacing!
	var lang_p := _built.find_first("LanguagePanel")
	if lang_p != null:
		var lang_cap := Label.new()
		lang_cap.text = "ЯЗЫК"
		lang_cap.anchor_left = 0.0; lang_cap.anchor_right = 1.0
		lang_cap.anchor_top = 0.0; lang_cap.anchor_bottom = 0.0
		lang_cap.offset_left = 0.0; lang_cap.offset_right = 0.0
		lang_cap.offset_top = -28.0; lang_cap.offset_bottom = -4.0
		lang_cap.add_theme_font_size_override("font_size", 16)
		lang_cap.add_theme_color_override("font_color", Color(0.84, 0.90, 0.88))
		if UiSpriteHelper.font_regular() != null:
			lang_cap.add_theme_font_override("font", UiSpriteHelper.font_regular())
		lang_p.add_child(lang_cap)
		var ll := UnityUiBuilder.find_label(lang_p)
		if ll != null:
			ll.text = "  Русский"
			ll.offset_left += 10.0
	var gfx_p := _built.find_first("GraphicsPanel")
	if gfx_p != null:
		gfx_p.offset_top += 18.0
		gfx_p.offset_bottom += 18.0
		var gl := Label.new()
		gl.text = "УЛЬТРА"
		gl.anchor_left = 0.0; gl.anchor_right = 1.0; gl.anchor_top = 0.42; gl.anchor_bottom = 1.0
		gl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		gl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		gl.add_theme_font_size_override("font_size", 17)
		gl.add_theme_color_override("font_color", Color.WHITE)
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

	# Top screen title banner ("НАСТРОЙКИ") + aligned right column + matching BottomPanel width!
	var bot_p := _built.find_first("BottomPanel")
	if bot_p != null:
		bot_p.anchor_left = 0.5; bot_p.anchor_right = 0.5
		bot_p.offset_left = -394.0; bot_p.offset_right = 370.0
		var prof_btn := Button.new()
		prof_btn.name = "ProfilerToggleBtn"
		prof_btn.text = "ПРОФАЙЛЕР (F3)"
		prof_btn.anchor_left = 1.0; prof_btn.anchor_right = 1.0
		prof_btn.anchor_top = 0.0; prof_btn.anchor_bottom = 0.0
		prof_btn.offset_left = -172.0; prof_btn.offset_right = -14.0
		prof_btn.offset_top = 14.0; prof_btn.offset_bottom = 52.0
		prof_btn.focus_mode = Control.FOCUS_NONE
		prof_btn.add_theme_font_size_override("font_size", 13)
		prof_btn.add_theme_color_override("font_color", Color(0.84, 0.98, 0.94))
		prof_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.08, 0.24, 0.24, 0.94), Color(0.24, 0.78, 0.74, 0.88), 1, 3))
		prof_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.12, 0.34, 0.34, 0.98), Color(0.36, 0.92, 0.88, 0.96), 1, 3))
		if UiSpriteHelper.font_bold() != null:
			prof_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
		prof_btn.pressed.connect(func() -> void:
			if DebugProfiler != null:
				DebugProfiler.toggle_overlay()
				EventBus.toast_requested.emit("Профайлер: %s (логи: debug_logs/)" % ("ВКЛ" if DebugProfiler.overlay_visible else "ВЫКЛ"))
		)
		bot_p.add_child(prof_btn)

	var msp := _built.find_first("MainSettingsPanel")
	if msp != null:
		# Mount screen title banner directly on _apk_root at the TOP of the screen (ZERO overlap with MainSettingsPanel!)
		var hdr_row := HBoxContainer.new()
		hdr_row.anchor_left = 0.5; hdr_row.anchor_right = 0.5
		hdr_row.anchor_top = 0.0; hdr_row.anchor_bottom = 0.0
		hdr_row.offset_left = -394.0; hdr_row.offset_right = 370.0
		hdr_row.offset_top = 28.0; hdr_row.offset_bottom = 72.0
		hdr_row.add_theme_constant_override("separation", 10)
		_apk_root.add_child(hdr_row)
		var sic := TextureRect.new()
		sic.custom_minimum_size = Vector2(34, 34)
		sic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		UiSpriteHelper.apply_sprite(sic, "Icon_settings")
		hdr_row.add_child(sic)
		var hdr_bg := PanelContainer.new()
		hdr_bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		hdr_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.42, 0.41, 0.94), Color(0.24, 0.78, 0.76, 0.88), 1, 0))
		hdr_row.add_child(hdr_bg)
		var hpad := MarginContainer.new()
		hpad.add_theme_constant_override("margin_left", 14); hpad.add_theme_constant_override("margin_top", 6); hpad.add_theme_constant_override("margin_bottom", 6)
		hdr_bg.add_child(hpad)
		var htl := Label.new()
		htl.text = "НАСТРОЙКИ"
		htl.add_theme_font_size_override("font_size", 22)
		htl.add_theme_color_override("font_color", Color.WHITE)
		if UiSpriteHelper.font_bold() != null:
			htl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		hpad.add_child(htl)

		var save_cap := Label.new()
		save_cap.text = "ПРОГРЕСС И УПРАВЛЕНИЕ"
		save_cap.anchor_left = 0.5; save_cap.anchor_right = 0.5
		save_cap.anchor_top = 0.5; save_cap.anchor_bottom = 0.5
		save_cap.offset_left = 20; save_cap.offset_right = 370
		save_cap.offset_top = -184; save_cap.offset_bottom = -160
		save_cap.add_theme_font_size_override("font_size", 16)
		save_cap.add_theme_color_override("font_color", Color(0.84, 0.90, 0.88))
		msp.add_child(save_cap)

		var save_btn := Button.new()
		save_btn.text = "СОХРАНИТЬ ИГРУ"
		save_btn.anchor_left = 0.5; save_btn.anchor_right = 0.5
		save_btn.anchor_top = 0.5; save_btn.anchor_bottom = 0.5
		save_btn.offset_left = 20; save_btn.offset_right = 370
		save_btn.offset_top = -156; save_btn.offset_bottom = -114
		save_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.03, 0.50, 0.48, 0.98), Color(0.24, 0.88, 0.84, 1.0), 2, 2))
		save_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.06, 0.58, 0.56, 1.0), Color(0.38, 0.96, 0.92, 1.0), 2, 2))
		save_btn.add_theme_font_size_override("font_size", 17)
		save_btn.add_theme_color_override("font_color", Color.WHITE)
		if UiSpriteHelper.font_bold() != null:
			save_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
		save_btn.pressed.connect(func() -> void:
			save_requested.emit()
			EventBus.toast_requested.emit("Прогресс сохранён!")
		)
		msp.add_child(save_btn)

		var hint_card := PanelContainer.new()
		hint_card.anchor_left = 0.5; hint_card.anchor_right = 0.5
		hint_card.anchor_top = 0.5; hint_card.anchor_bottom = 0.5
		hint_card.offset_left = 20; hint_card.offset_right = 370
		hint_card.offset_top = -94; hint_card.offset_bottom = 42
		hint_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.11, 0.10, 0.86), Color(0.24, 0.36, 0.34, 0.78), 1, 3))
		msp.add_child(hint_card)
		var hmg := MarginContainer.new()
		hmg.add_theme_constant_override("margin_left", 14); hmg.add_theme_constant_override("margin_right", 14)
		hmg.add_theme_constant_override("margin_top", 10); hmg.add_theme_constant_override("margin_bottom", 10)
		hint_card.add_child(hmg)
		var hint_lbl := Label.new()
		hint_lbl.text = "Управление ПК:\nWASD — движение • Пробел — атака • E — действие\nC / Shift — стелс • Q / R — быстрые слоты\nTab — инвентарь • K — крафт • M — карта • B — стройка"
		hint_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD
		hint_lbl.add_theme_font_size_override("font_size", 14)
		hint_lbl.add_theme_color_override("font_color", Color(0.90, 0.95, 0.92, 0.96))
		if UiSpriteHelper.font_regular() != null:
			hint_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
		hmg.add_child(hint_lbl)

	var srv := _built.find_first("ServerLabel") as Label
	if srv != null:
		srv.text = "Версия 1.55.2"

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


func _attach_state_badge(host: Control, init_txt: String) -> Label:
	var l := Label.new()
	l.text = init_txt
	l.anchor_left = 0.0; l.anchor_right = 1.0
	l.anchor_top = 1.0; l.anchor_bottom = 1.0
	l.offset_left = -8.0; l.offset_right = 8.0
	l.offset_top = 4.0; l.offset_bottom = 22.0
	l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	l.add_theme_font_size_override("font_size", 12)
	l.add_theme_color_override("font_color", Color(0.82, 0.92, 0.88))
	l.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.font_bold() != null:
		l.add_theme_font_override("font", UiSpriteHelper.font_bold())
	host.add_child(l)
	return l


func _refresh_visuals() -> void:
	if _sound_ctrl != null:
		_sound_ctrl.modulate = Color(1.0, 1.0, 1.0, 1.0) if WorldState.sound_enabled else Color(0.55, 0.58, 0.56, 0.72)
	if _sound_badge != null:
		_sound_badge.text = "ЗВУК: ВКЛ" if WorldState.sound_enabled else "ЗВУК: ВЫКЛ"
		_sound_badge.add_theme_color_override("font_color", Color(0.52, 0.96, 0.84) if WorldState.sound_enabled else Color(0.76, 0.52, 0.48))
	if _music_ctrl != null:
		_music_ctrl.modulate = Color(1.0, 1.0, 1.0, 1.0) if WorldState.music_enabled else Color(0.55, 0.58, 0.56, 0.72)
	if _music_badge != null:
		_music_badge.text = "МУЗЫКА: ВКЛ" if WorldState.music_enabled else "МУЗЫКА: ВЫКЛ"
		_music_badge.add_theme_color_override("font_color", Color(0.52, 0.96, 0.84) if WorldState.music_enabled else Color(0.76, 0.52, 0.48))
	if _kb_check != null:
		_kb_check.visible = not WorldState.mobile_hud_enabled
	if _kb_lbl != null:
		_kb_lbl.text = "Клавиатура (ПК)" if not WorldState.mobile_hud_enabled else "Сенсор (телефон)"
	if _fps_check != null:
		_fps_check.visible = WorldState.target_fps > 60
	if _fps_lbl != null:
		_fps_lbl.text = "%d FPS" % WorldState.target_fps


static func apply_runtime_settings() -> void:
	AudioHub.apply_audio_settings(WorldState.sound_enabled, WorldState.music_enabled)
	Engine.max_fps = 0 if WorldState.target_fps > 60 else 60
	EventBus.settings_changed.emit()
