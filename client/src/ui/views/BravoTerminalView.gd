class_name BravoTerminalView
extends CanvasLayer
## Bunker Bravo Lobby Terminal & Floor Lift selection UI (5 terminal buffs with 2-buff energy cap,
## terminal slot repair, Floor 2-4 descent) + persistent live Radiation HUD meter.

signal floor_selected(target_floor: int)
signal terminal_buffs_changed(active_buffs: Array[String])
signal antirad_requested(item_id: String)
signal closed()

const BravoZoneScript = preload("res://src/world/BunkerBravoZone.gd")

var _current_floor: int = 1
var _player_ref: PlayerController = null
var _zone_ref: Node = null

var _dialog_root: Control = null
var _energy_lbl: Label = null
var _energy_bulbs: Array[ColorRect] = []
var _status_lbl: Label = null
var _buff_rows: Dictionary = {}
var _floor_btns: Dictionary = {}

# Live Radiation HUD overlay (visible during Floors 2-4 even when terminal dialog is closed)
var _rad_hud: PanelContainer = null
var _rad_pct_lbl: Label = null
var _rad_hp_lbl: Label = null
var _rad_fill: ColorRect = null
var _rad_blocked_bar: ColorRect = null
var _rad_antirad_btn: Button = null


func _ready() -> void:
	name = "BravoTerminalView"
	layer = 20
	_build_radiation_hud()
	_build_terminal_dialog()
	_dialog_root.visible = false
	_rad_hud.visible = false


func bind_zone(zone: Node, player: PlayerController) -> void:
	_zone_ref = zone
	_player_ref = player
	if is_instance_valid(_zone_ref):
		if not _zone_ref.is_connected("radiation_changed", update_radiation_hud):
			_zone_ref.connect("radiation_changed", update_radiation_hud)
		if not _zone_ref.is_connected("terminal_state_changed", _on_terminal_state_changed):
			_zone_ref.connect("terminal_state_changed", _on_terminal_state_changed)
		var snap: Dictionary = _zone_ref.call("get_radiation_snapshot") as Dictionary
		update_radiation_hud(
			float(snap["radiation_level"]),
			int(snap["effective_max_hp"]),
			int(snap["base_max_hp"]),
			float(snap["rad_rate"])
		)
	refresh_ui()


func open_terminal(cur_floor: int = 1, player: PlayerController = null) -> void:
	_current_floor = cur_floor
	if player != null:
		_player_ref = player
	_dialog_root.visible = true
	if InputHub != null:
		InputHub.set_gameplay_blocked(true)
	refresh_ui()


func close_dialog() -> void:
	if _dialog_root != null:
		_dialog_root.visible = false
	if InputHub != null:
		InputHub.set_gameplay_blocked(false)
	closed.emit()


func set_radiation_hud_visible(show_hud: bool) -> void:
	if _rad_hud != null:
		_rad_hud.visible = show_hud


func update_radiation_hud(rad_level: float, effective_max_hp: int, base_max_hp: int, rad_rate: float) -> void:
	if _rad_hud == null:
		return
	var show_meter := (is_instance_valid(_zone_ref) and int(_zone_ref.get("floor_idx")) >= 2) or rad_level > 0.5
	_rad_hud.visible = show_meter
	var pct := clampf(rad_level, 0.0, 100.0)
	if _rad_pct_lbl != null:
		var rate_s := ("+%.1f/с" % rad_rate) if rad_rate > 0.01 else "БЕЗОПАСНО"
		_rad_pct_lbl.text = "РАДИАЦИЯ: %d%% (%s)" % [int(round(pct)), rate_s]
		_rad_pct_lbl.add_theme_color_override(
			"font_color",
			Color(1.0, 0.28, 0.22) if pct >= 60.0 else (Color(0.96, 0.84, 0.24) if pct >= 25.0 else Color(0.56, 0.96, 0.44))
		)
	if _rad_hp_lbl != null:
		var resist_pct := int(round(float(BravoZoneScript.compute_player_rad_resist(_player_ref)) * 100.0))
		_rad_hp_lbl.text = "Макс. HP: %d / %d  |  Защита: %d%%" % [effective_max_hp, base_max_hp, resist_pct]
	if _rad_fill != null:
		_rad_fill.anchor_right = clampf(pct / 100.0, 0.0, 1.0)
		_rad_fill.color = Color(0.95, 0.22, 0.18) if pct >= 60.0 else (Color(0.92, 0.78, 0.16) if pct >= 25.0 else Color(0.42, 0.92, 0.28))
	if _rad_blocked_bar != null:
		var blocked_frac := clampf(1.0 - float(effective_max_hp) / float(maxi(1, base_max_hp)), 0.0, 0.90)
		_rad_blocked_bar.anchor_left = 1.0 - blocked_frac
		_rad_blocked_bar.anchor_right = 1.0


func refresh_ui() -> void:
	var active_cnt: int = int(BravoZoneScript.get_active_buff_count())
	var max_cnt: int = int(BravoZoneScript.MAX_ACTIVE_BUFFS)
	if _energy_lbl != null:
		_energy_lbl.text = "ЭНЕРГИЯ ТЕРМИНАЛА: %d / %d СИСТЕМ АКТИВНО" % [active_cnt, max_cnt]
		_energy_lbl.add_theme_color_override(
			"font_color",
			Color(1.0, 0.45, 0.25) if active_cnt >= max_cnt else Color(0.58, 0.96, 0.48)
		)
	for i in range(_energy_bulbs.size()):
		var used := i < active_cnt
		_energy_bulbs[i].color = Color(0.32, 0.96, 0.42) if used else Color(0.20, 0.24, 0.21)

	for buff_id in BravoZoneScript.TERMINAL_BUFF_IDS:
		if not _buff_rows.has(buff_id):
			continue
		var row: Dictionary = _buff_rows[buff_id] as Dictionary
		var repaired: bool = bool(BravoZoneScript.is_terminal_repaired(buff_id))
		var active: bool = bool(BravoZoneScript.is_buff_active(buff_id))
		var action_btn := row["btn"] as Button
		var state_lbl := row["state"] as Label
		var panel := row["panel"] as PanelContainer
		if not repaired:
			action_btn.text = "ПОЧИНИТЬ"
			action_btn.disabled = false
			state_lbl.text = "НЕИСПРАВЕН"
			state_lbl.add_theme_color_override("font_color", Color(0.92, 0.56, 0.24))
			panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.14, 0.12, 0.11, 0.95), Color(0.52, 0.34, 0.20, 0.9), 1, 4))
		elif active:
			action_btn.text = "ВЫКЛ"
			action_btn.disabled = false
			state_lbl.text = "АКТИВНА"
			state_lbl.add_theme_color_override("font_color", Color(0.42, 0.98, 0.46))
			panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.20, 0.13, 0.96), Color(0.34, 0.90, 0.42, 0.98), 2, 4))
		else:
			action_btn.text = "ВКЛ"
			action_btn.disabled = (active_cnt >= max_cnt)
			state_lbl.text = "ГОТОВА"
			state_lbl.add_theme_color_override("font_color", Color(0.70, 0.78, 0.72))
			panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.13, 0.12, 0.94), Color(0.30, 0.36, 0.32, 0.9), 1, 4))

	for f_idx in _floor_btns.keys():
		var fb := _floor_btns[f_idx] as Button
		var is_cur := (int(f_idx) == _current_floor)
		fb.disabled = is_cur
		fb.modulate = Color(0.55, 0.96, 0.60) if is_cur else Color.WHITE

	if _status_lbl != null:
		if active_cnt >= max_cnt:
			_status_lbl.text = "Лимит энергии достигнут (2/2). Выберите этаж для спуска."
		else:
			_status_lbl.text = "Выберите до 2 систем усиления перед спуском на этажи 2–4."


func _build_radiation_hud() -> void:
	_rad_hud = PanelContainer.new()
	_rad_hud.name = "RadiationHudPanel"
	_rad_hud.anchor_left = 0.5
	_rad_hud.anchor_right = 0.5
	_rad_hud.anchor_top = 0.0
	_rad_hud.anchor_bottom = 0.0
	_rad_hud.offset_left = -205
	_rad_hud.offset_right = 205
	_rad_hud.offset_top = 12
	_rad_hud.offset_bottom = 76
	_rad_hud.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.07, 0.09, 0.08, 0.86), Color(0.32, 0.44, 0.36, 0.82), 1, 4))
	add_child(_rad_hud)

	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 8)
	mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
	_rad_hud.add_child(mg)

	var hbox := HBoxContainer.new()
	hbox.add_theme_constant_override("separation", 10)
	mg.add_child(hbox)

	var icon := TextureRect.new()
	icon.custom_minimum_size = Vector2(36, 36)
	icon.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(icon, "Icon_Radiation")
	icon.modulate = Color(0.94, 0.82, 0.24)
	hbox.add_child(icon)

	var vbox := VBoxContainer.new()
	vbox.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	vbox.alignment = BoxContainer.ALIGNMENT_CENTER
	vbox.add_theme_constant_override("separation", 4)
	hbox.add_child(vbox)

	_rad_pct_lbl = _make_label("РАДИАЦИЯ: 0%", 14, Color(0.84, 0.94, 0.72), true)
	vbox.add_child(_rad_pct_lbl)

	var bar_bg := ColorRect.new()
	bar_bg.custom_minimum_size = Vector2(180, 8)
	bar_bg.color = Color(0.14, 0.17, 0.15, 0.95)
	vbox.add_child(bar_bg)

	_rad_fill = ColorRect.new()
	_rad_fill.anchor_left = 0.0
	_rad_fill.anchor_right = 0.0
	_rad_fill.anchor_top = 0.0
	_rad_fill.anchor_bottom = 1.0
	_rad_fill.color = Color(0.42, 0.92, 0.28)
	bar_bg.add_child(_rad_fill)

	_rad_blocked_bar = ColorRect.new()
	_rad_blocked_bar.anchor_left = 1.0
	_rad_blocked_bar.anchor_right = 1.0
	_rad_blocked_bar.anchor_top = 0.0
	_rad_blocked_bar.anchor_bottom = 1.0
	_rad_blocked_bar.color = Color(0.88, 0.18, 0.18, 0.55)
	bar_bg.add_child(_rad_blocked_bar)

	_rad_hp_lbl = _make_label("Макс. HP: 100 / 100  |  Защита: 0%", 12, Color(0.76, 0.82, 0.78), false)
	vbox.add_child(_rad_hp_lbl)

	_rad_antirad_btn = Button.new()
	_rad_antirad_btn.text = "АНТИРАД"
	_rad_antirad_btn.custom_minimum_size = Vector2(84, 34)
	_rad_antirad_btn.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	_rad_antirad_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.38, 0.36, 0.94), Color(0.28, 0.84, 0.78, 0.92), 1, 3))
	_rad_antirad_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.15, 0.48, 0.45, 0.98), Color(0.42, 0.96, 0.90, 1.0), 1, 3))
	_rad_antirad_btn.add_theme_font_size_override("font_size", 13)
	_rad_antirad_btn.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_rad_antirad_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_rad_antirad_btn.pressed.connect(func() -> void:
		if is_instance_valid(_zone_ref) and is_instance_valid(_player_ref):
			if not bool(_zone_ref.call("use_antirad_item", _player_ref, "antirad_ampoule", true)):
				_zone_ref.call("use_antirad_item", _player_ref, "antirad_pills", true)
		antirad_requested.emit("antirad_pills")
	)
	hbox.add_child(_rad_antirad_btn)


func _build_terminal_dialog() -> void:
	_dialog_root = Control.new()
	_dialog_root.name = "BravoTerminalDialogRoot"
	_dialog_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(_dialog_root)

	var dimmer := ColorRect.new()
	dimmer.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	dimmer.color = Color(0.02, 0.04, 0.03, 0.72)
	_dialog_root.add_child(dimmer)

	var frame := PanelContainer.new()
	frame.anchor_left = 0.5
	frame.anchor_right = 0.5
	frame.anchor_top = 0.5
	frame.anchor_bottom = 0.5
	frame.offset_left = -430
	frame.offset_right = 430
	frame.offset_top = -295
	frame.offset_bottom = 295
	frame.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.97), Color(0.32, 0.76, 0.38, 0.95), 2, 8))
	_dialog_root.add_child(frame)

	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left", 18)
	margin.add_theme_constant_override("margin_right", 18)
	margin.add_theme_constant_override("margin_top", 14)
	margin.add_theme_constant_override("margin_bottom", 14)
	frame.add_child(margin)

	var main_vb := VBoxContainer.new()
	main_vb.add_theme_constant_override("separation", 10)
	margin.add_child(main_vb)

	# Header bar
	var header_hb := HBoxContainer.new()
	main_vb.add_child(header_hb)

	var hdr_icon := TextureRect.new()
	hdr_icon.custom_minimum_size = Vector2(34, 34)
	UiSpriteHelper.apply_sprite(hdr_icon, "Icon_Bunker")
	header_hb.add_child(hdr_icon)

	var title := _make_label("ТЕРМИНАЛ БУНКЕРА «БРАВО» — УПРАВЛЕНИЕ СИСТЕМАМИ И ЛИФТОМ", 20, Color(0.76, 1.0, 0.72), true)
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	header_hb.add_child(title)

	var close_btn := Button.new()
	close_btn.text = "ЗАКРЫТЬ"
	close_btn.custom_minimum_size = Vector2(96, 34)
	close_btn.pressed.connect(close_dialog)
	header_hb.add_child(close_btn)

	# Energy budget bar (2 bulbs matching BravoTerminalDialog::DrawUseEnergy)
	var energy_hb := HBoxContainer.new()
	energy_hb.add_theme_constant_override("separation", 10)
	main_vb.add_child(energy_hb)

	_energy_lbl = _make_label("ЭНЕРГИЯ ТЕРМИНАЛА: 0 / 2 СИСТЕМ АКТИВНО", 16, Color(0.58, 0.96, 0.48), true)
	energy_hb.add_child(_energy_lbl)

	_energy_bulbs.clear()
	for _bi in range(int(BravoZoneScript.MAX_ACTIVE_BUFFS)):
		var bulb := ColorRect.new()
		bulb.custom_minimum_size = Vector2(26, 16)
		bulb.color = Color(0.20, 0.24, 0.21)
		energy_hb.add_child(bulb)
		_energy_bulbs.append(bulb)

	# Two-column body: Left = 5 Terminal Buffs, Right = Floor Lift Descent (0..4)
	var body_hb := HBoxContainer.new()
	body_hb.size_flags_vertical = Control.SIZE_EXPAND_FILL
	body_hb.add_theme_constant_override("separation", 14)
	main_vb.add_child(body_hb)

	var left_vb := VBoxContainer.new()
	left_vb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	left_vb.size_flags_stretch_ratio = 1.55
	left_vb.add_theme_constant_override("separation", 6)
	body_hb.add_child(left_vb)

	left_vb.add_child(_make_label("СИСТЕМЫ ПОДДЕРЖКИ (МАКС. 2 АКТИВНЫХ ЗА ЗАБЕГ)", 14, Color(0.68, 0.80, 0.70), true))
	for buff_id in BravoZoneScript.TERMINAL_BUFF_IDS:
		var bspec: Dictionary = BravoZoneScript.TERMINAL_BUFF_SPECS[buff_id] as Dictionary
		var row_panel := PanelContainer.new()
		row_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.13, 0.12, 0.94), Color(0.30, 0.36, 0.32, 0.9), 1, 4))
		left_vb.add_child(row_panel)

		var rhb := HBoxContainer.new()
		rhb.add_theme_constant_override("separation", 8)
		row_panel.add_child(rhb)

		var bicon := TextureRect.new()
		bicon.custom_minimum_size = Vector2(36, 36)
		UiSpriteHelper.apply_sprite(bicon, str(bspec.get("icon_sprite", "Icon_RadiationDefence")))
		rhb.add_child(bicon)

		var txt_vb := VBoxContainer.new()
		txt_vb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		rhb.add_child(txt_vb)
		txt_vb.add_child(_make_label(str(bspec.get("name", buff_id)), 15, Color.WHITE, true))
		var d_lbl := _make_label(str(bspec.get("desc", "")), 12, Color(0.74, 0.80, 0.75), false)
		d_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
		txt_vb.add_child(d_lbl)

		var state_lbl := _make_label("ГОТОВА", 12, Color(0.70, 0.78, 0.72), true)
		state_lbl.custom_minimum_size = Vector2(88, 0)
		state_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		rhb.add_child(state_lbl)

		var btn := Button.new()
		btn.text = "ВКЛ"
		btn.custom_minimum_size = Vector2(96, 34)
		var bid := buff_id
		btn.pressed.connect(func() -> void: _on_buff_button_pressed(bid))
		rhb.add_child(btn)

		_buff_rows[buff_id] = {"panel": row_panel, "state": state_lbl, "btn": btn}

	# Right column: Floor Lift selector
	var right_panel := PanelContainer.new()
	right_panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	right_panel.size_flags_stretch_ratio = 0.95
	right_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.12, 0.11, 0.95), Color(0.28, 0.44, 0.34, 0.9), 1, 6))
	body_hb.add_child(right_panel)

	var right_vb := VBoxContainer.new()
	right_vb.add_theme_constant_override("separation", 8)
	right_panel.add_child(right_vb)

	right_vb.add_child(_make_label("ЛИФТ БУНКЕРА «БРАВО»", 15, Color(0.76, 1.0, 0.72), true))
	var floor_entries := [
		[0, "Поверхность", "Выход на глобальную карту"],
		[1, "Этаж 1 — Лобби", "Терминалы, ремонт, безопасная зона"],
		[2, "Этаж 2 — Лаборатория", "Босс: Ликвидатор (1000 HP) | Карбон"],
		[3, "Этаж 3 — Реактор", "Босс: Доктор Дредд (1500 HP) | Аккумуляторы"],
		[4, "Этаж 4 — Охлаждение", "Босс: Кокон (2000 HP) | Газ и ATV"],
	]
	for fe in floor_entries:
		var f_id: int = int(fe[0])
		var fbtn := Button.new()
		fbtn.text = "%s\n%s" % [str(fe[1]), str(fe[2])]
		fbtn.custom_minimum_size = Vector2(220, 62)
		fbtn.alignment = HORIZONTAL_ALIGNMENT_LEFT
		fbtn.pressed.connect(func() -> void:
			AudioHub.play_sfx("sounds_bunker_bravo_elevator2", -2.0)
			close_dialog()
			floor_selected.emit(f_id)
		)
		right_vb.add_child(fbtn)
		_floor_btns[f_id] = fbtn

	_status_lbl = _make_label("Выберите до 2 систем усиления перед спуском на этажи 2–4.", 14, Color(0.76, 0.88, 0.78), false)
	_status_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	main_vb.add_child(_status_lbl)


func _on_buff_button_pressed(buff_id: String) -> void:
	if not bool(BravoZoneScript.is_terminal_repaired(buff_id)):
		var inv: InventoryComp = _player_ref.inventory if is_instance_valid(_player_ref) else null
		BravoZoneScript.repair_terminal(buff_id, inv, inv == null)
	else:
		BravoZoneScript.toggle_terminal_buff(buff_id)
	refresh_ui()
	terminal_buffs_changed.emit(BravoZoneScript.active_terminal_buffs.duplicate())


func _on_terminal_state_changed(_active: Array[String], _repaired: Dictionary) -> void:
	refresh_ui()


func _make_label(txt: String, font_sz: int, col: Color, bold: bool) -> Label:
	var lbl := Label.new()
	lbl.text = txt
	lbl.add_theme_font_size_override("font_size", font_sz)
	lbl.add_theme_color_override("font_color", col)
	var fnt := UiSpriteHelper.font_bold() if bold else UiSpriteHelper.font_regular()
	if fnt != null:
		lbl.add_theme_font_override("font", fnt)
	return lbl
