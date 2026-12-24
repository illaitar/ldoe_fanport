class_name BravoTerminalView
extends CanvasLayer
## 1-to-1 Bunker Bravo Lobby Terminal (real APK ca6ffbd24d055e86a442b369d3cf4473/TerminalBravoDialog)
## + phosphor-green Floor Lift Descent panel + persistent live Radiation HUD meter.

signal floor_selected(target_floor: int)
signal terminal_buffs_changed(active_buffs: Array[String])
signal antirad_requested(item_id: String)
signal closed()

const BravoZoneScript = preload("res://src/world/BunkerBravoZone.gd")
const TERMINAL_PREFAB: String = "ca6ffbd24d055e86a442b369d3cf4473/TerminalBravoDialog"

const COL_PHOSPHOR := Color(0.41, 1.0, 0.24, 1.0)
const COL_PHOSPHOR_DIM := Color(0.28, 0.62, 0.24, 0.85)
const COL_AMBER := Color(0.98, 0.66, 0.24, 1.0)
const COL_DANGER := Color(1.0, 0.34, 0.24, 1.0)

var _current_floor: int = 1
var _selected_buff_id: String = ""
var _player_ref: PlayerController = null
var _zone_ref: Node = null

var _dialog_root: Control = null
var _terminal_built: UnityUiBuilder.BuiltUi = null
var _header_lbl: Label = null
var _energy_lbl: Label = null
var _energy_bulbs: Array[Control] = []
var _notify_lbl: Label = null
var _desc_lbl: Label = null
var _activate_ctrl: Control = null
var _activate_btn: BaseButton = null
var _activate_lbl: Label = null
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
	if not BravoZoneScript.TERMINAL_BUFF_IDS.is_empty():
		_selected_buff_id = str(BravoZoneScript.TERMINAL_BUFF_IDS[0])
	_build_radiation_hud()
	_build_terminal_dialog()
	if _dialog_root != null:
		_dialog_root.visible = false
	if _rad_hud != null:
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
	if _dialog_root != null:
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
	if _header_lbl != null:
		if active_cnt >= max_cnt:
			_header_lbl.text = "ВНИМАНИЕ! ЛИМИТ ЭНЕРГИИ (%d/%d)" % [active_cnt, max_cnt]
			_header_lbl.add_theme_color_override("font_color", COL_AMBER)
		else:
			_header_lbl.text = "ТЕРМИНАЛ БУНКЕРА «БРАВО»"
			_header_lbl.add_theme_color_override("font_color", Color(0.76, 1.0, 0.68))

	if _energy_lbl != null:
		_energy_lbl.text = "АКТИВНО СИСТЕМ: %d / %d" % [active_cnt, max_cnt]
		_energy_lbl.add_theme_color_override("font_color", COL_AMBER if active_cnt >= max_cnt else COL_PHOSPHOR)

	for i in range(_energy_bulbs.size()):
		var used := i < active_cnt
		var bulb := _energy_bulbs[i]
		if bulb is ColorRect:
			(bulb as ColorRect).color = COL_PHOSPHOR if used else Color(0.20, 0.26, 0.21, 0.9)
		else:
			bulb.self_modulate = COL_PHOSPHOR if used else Color(0.24, 0.30, 0.25, 0.65)

	for buff_id in BravoZoneScript.TERMINAL_BUFF_IDS:
		if not _buff_rows.has(buff_id):
			continue
		var row: Dictionary = _buff_rows[buff_id] as Dictionary
		var repaired: bool = bool(BravoZoneScript.is_terminal_repaired(buff_id))
		var active: bool = bool(BravoZoneScript.is_buff_active(buff_id))
		var is_sel: bool = (buff_id == _selected_buff_id)
		var border_ctrl := row.get("border", null) as Control
		var bg_ctrl := row.get("bg", null) as Control
		var icon_ctrl := row.get("icon", null) as Control
		var title_lbl := row.get("title", null) as Label
		var state_lbl := row.get("state", null) as Label
		var sel_ring := row.get("sel_ring", null) as Panel

		if not repaired:
			if state_lbl != null:
				state_lbl.text = "НЕИСПРАВНА"
				state_lbl.add_theme_color_override("font_color", COL_AMBER)
			if border_ctrl != null:
				border_ctrl.self_modulate = Color(0.88, 0.56, 0.22, 0.92)
			if bg_ctrl != null:
				bg_ctrl.self_modulate = Color(0.42, 0.24, 0.08, 0.32 if is_sel else 0.18)
			if icon_ctrl != null:
				icon_ctrl.modulate = Color(0.95, 0.72, 0.42, 0.92)
			if title_lbl != null:
				title_lbl.add_theme_color_override("font_color", Color(0.95, 0.86, 0.72))
		elif active:
			if state_lbl != null:
				state_lbl.text = "АКТИВНА"
				state_lbl.add_theme_color_override("font_color", COL_PHOSPHOR)
			if border_ctrl != null:
				border_ctrl.self_modulate = COL_PHOSPHOR
			if bg_ctrl != null:
				bg_ctrl.self_modulate = Color(0.32, 0.96, 0.24, 0.34 if is_sel else 0.24)
			if icon_ctrl != null:
				icon_ctrl.modulate = Color(0.76, 1.0, 0.70, 1.0)
			if title_lbl != null:
				title_lbl.add_theme_color_override("font_color", Color.WHITE)
		else:
			if state_lbl != null:
				state_lbl.text = "ГОТОВА"
				state_lbl.add_theme_color_override("font_color", Color(0.68, 0.80, 0.68))
			if border_ctrl != null:
				border_ctrl.self_modulate = Color(0.36, 0.76, 0.36, 0.92) if is_sel else Color(0.28, 0.52, 0.30, 0.78)
			if bg_ctrl != null:
				bg_ctrl.self_modulate = Color(0.18, 0.44, 0.18, 0.28 if is_sel else 0.12)
			if icon_ctrl != null:
				icon_ctrl.modulate = Color(0.84, 0.92, 0.84, 0.90)
			if title_lbl != null:
				title_lbl.add_theme_color_override("font_color", Color(0.88, 0.94, 0.88))

		if sel_ring != null:
			sel_ring.visible = is_sel

	# Selected system description + primary APK ButtonActivate
	var sel_spec: Dictionary = BravoZoneScript.TERMINAL_BUFF_SPECS.get(_selected_buff_id, {}) as Dictionary
	var sel_repaired: bool = bool(BravoZoneScript.is_terminal_repaired(_selected_buff_id))
	var sel_active: bool = bool(BravoZoneScript.is_buff_active(_selected_buff_id))
	var can_activate := sel_repaired and (sel_active or active_cnt < max_cnt)

	if _desc_lbl != null:
		var dtxt := str(sel_spec.get("desc", ""))
		if not dtxt.is_empty():
			dtxt = dtxt.substr(0, 1).to_lower() + dtxt.substr(1)
		_desc_lbl.text = "%s — %s" % [str(sel_spec.get("name", _selected_buff_id)), dtxt]

	if _activate_lbl != null:
		if not sel_repaired:
			_activate_lbl.text = "ПОЧИНИТЬ СИСТЕМУ"
		elif sel_active:
			_activate_lbl.text = "ОТКЛЮЧИТЬ СИСТЕМУ"
		else:
			_activate_lbl.text = "АКТИВИРОВАТЬ СИСТЕМУ"

	if _activate_btn != null:
		_activate_btn.disabled = (sel_repaired and not can_activate)
	if _activate_ctrl != null:
		var abg := _activate_ctrl.get_node_or_null("BG") as Control
		if not sel_repaired:
			_activate_ctrl.self_modulate = COL_AMBER
			if abg != null: abg.self_modulate = Color(0.45, 0.28, 0.08, 0.78)
			_activate_ctrl.modulate = Color.WHITE
		elif sel_active:
			_activate_ctrl.self_modulate = Color(0.95, 0.48, 0.24, 1.0)
			if abg != null: abg.self_modulate = Color(0.44, 0.16, 0.10, 0.80)
			_activate_ctrl.modulate = Color.WHITE
		elif can_activate:
			_activate_ctrl.self_modulate = COL_PHOSPHOR
			if abg != null: abg.self_modulate = Color(0.14, 0.46, 0.16, 0.88)
			_activate_ctrl.modulate = Color.WHITE
		else:
			_activate_ctrl.self_modulate = Color(0.45, 0.50, 0.45, 0.72)
			if abg != null: abg.self_modulate = Color(0.12, 0.16, 0.12, 0.70)
			_activate_ctrl.modulate = Color(0.68, 0.72, 0.68, 0.78)

	if _notify_lbl != null:
		if not sel_repaired:
			_notify_lbl.text = "Терминал повреждён. Нажмите «ПОЧИНИТЬ СИСТЕМУ» или кликните ещё раз."
			_notify_lbl.add_theme_color_override("font_color", COL_AMBER)
		elif active_cnt >= max_cnt and not sel_active:
			_notify_lbl.text = "Недостаточно энергии (2/2)! Отключите одну из активных систем."
			_notify_lbl.add_theme_color_override("font_color", COL_DANGER)
		elif active_cnt >= max_cnt:
			_notify_lbl.text = "Питание заполнено (2/2). Выберите этаж лифта для спуска."
			_notify_lbl.add_theme_color_override("font_color", Color(0.68, 0.98, 0.62))
		else:
			_notify_lbl.text = "Выберите до 2 систем усиления перед спуском на этажи 2–4."
			_notify_lbl.add_theme_color_override("font_color", Color(0.66, 0.90, 0.64))

	for f_idx in _floor_btns.keys():
		var fb := _floor_btns[f_idx] as Button
		var is_cur := (int(f_idx) == _current_floor)
		fb.disabled = is_cur
		fb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.11, 0.26, 0.13, 0.96) if is_cur else Color(0.08, 0.12, 0.09, 0.92),
			COL_PHOSPHOR if is_cur else Color(0.26, 0.50, 0.28, 0.82),
			2 if is_cur else 1, 2
		))
		fb.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(
			Color(0.13, 0.28, 0.15, 0.96), COL_PHOSPHOR, 2, 2
		))
		fb.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(
			Color(0.10, 0.26, 0.12, 0.96), COL_PHOSPHOR, 2, 2
		))


func _build_radiation_hud() -> void:
	_rad_hud = PanelContainer.new()
	_rad_hud.name = "RadiationHudPanel"
	_rad_hud.anchor_left = 0.5
	_rad_hud.anchor_right = 0.5
	_rad_hud.anchor_top = 0.0
	_rad_hud.anchor_bottom = 0.0
	_rad_hud.offset_left = -212
	_rad_hud.offset_right = 212
	_rad_hud.offset_top = 12
	_rad_hud.offset_bottom = 78
	_rad_hud.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.07, 0.09, 0.08, 0.88), Color(0.32, 0.56, 0.34, 0.88), 1, 4))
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
	_rad_antirad_btn.custom_minimum_size = Vector2(86, 34)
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
	_terminal_built = UnityUiBuilder.build_from_pack(
		TERMINAL_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _terminal_built == null or _terminal_built.root == null:
		_dialog_root = Control.new()
		_dialog_root.name = "BravoTerminalDialogFallback"
		_dialog_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		add_child(_dialog_root)
		return

	_dialog_root = _terminal_built.root
	_dialog_root.name = "BravoTerminalDialogRoot"
	_dialog_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	UnityUiBuilder.activate_dialog(_dialog_root)
	add_child(_dialog_root)

	# Ensure Root covers full viewport cleanly and replace narrow APK Border/ButtonClose with clean full-height Close strip
	var root_n := _terminal_built.find_first("Root")
	if root_n != null:
		root_n.visible = true
		root_n.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	var bg_n := _terminal_built.find_first("Background")
	if bg_n != null:
		bg_n.visible = true
		bg_n.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	var border_n := _terminal_built.find_first("Border")
	if border_n != null:
		border_n.visible = false
	var apk_close := _terminal_built.find_first("ButtonClose")
	if apk_close != null:
		apk_close.visible = false

	# Position real APK RootContent cleanly on the left 60% so the matching Floor Lift column fits beside it without overlap!
	var content_n := _terminal_built.find_first("RootContent")
	if content_n != null:
		content_n.anchor_left = 0.045; content_n.anchor_right = 0.585
		content_n.anchor_top = 0.055; content_n.anchor_bottom = 0.945
		content_n.offset_left = 0.0; content_n.offset_right = 0.0
		content_n.offset_top = 0.0; content_n.offset_bottom = 0.0

		var hdr_panel := UnityUiBuilder.find_node(content_n, "HeaderPanel")
		if hdr_panel != null:
			hdr_panel.anchor_left = 0.0; hdr_panel.anchor_right = 1.0
			hdr_panel.anchor_top = 0.0; hdr_panel.anchor_bottom = 0.0
			hdr_panel.offset_left = 0.0; hdr_panel.offset_right = 0.0
			hdr_panel.offset_top = 0.0; hdr_panel.offset_bottom = 48.0
			_header_lbl = UnityUiBuilder.find_label(hdr_panel)
			if _header_lbl != null:
				_header_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_header_lbl.offset_left = 14.0; _header_lbl.offset_right = -14.0
				_header_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
				_header_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_header_lbl.add_theme_font_size_override("font_size", 21)
				if UiSpriteHelper.font_bold() != null:
					_header_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())

		# Energy status row: label on left, real APK EnergyContainer (lightning + 2 active bulbs) on right
		var energy_n := UnityUiBuilder.find_node(content_n, "EnergyContainer")
		_energy_lbl = _make_label("ЭНЕРГИЯ: 0 / 2", 16, COL_PHOSPHOR, true)
		_energy_lbl.anchor_left = 0.0; _energy_lbl.anchor_right = 0.56
		_energy_lbl.anchor_top = 0.0; _energy_lbl.anchor_bottom = 0.0
		_energy_lbl.offset_left = 4.0; _energy_lbl.offset_right = 0.0
		_energy_lbl.offset_top = 56.0; _energy_lbl.offset_bottom = 94.0
		_energy_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		content_n.add_child(_energy_lbl)

		_energy_bulbs.clear()
		if energy_n != null:
			energy_n.anchor_left = 0.58; energy_n.anchor_right = 1.0
			energy_n.anchor_top = 0.0; energy_n.anchor_bottom = 0.0
			energy_n.offset_left = 0.0; energy_n.offset_right = 0.0
			energy_n.offset_top = 54.0; energy_n.offset_bottom = 96.0
			var bolt_ic := UnityUiBuilder.find_node(energy_n, "Image")
			if bolt_ic != null:
				bolt_ic.anchor_left = 1.0; bolt_ic.anchor_right = 1.0
				bolt_ic.anchor_top = 0.5; bolt_ic.anchor_bottom = 0.5
				bolt_ic.offset_left = -124.0; bolt_ic.offset_right = -100.0
				bolt_ic.offset_top = -17.0; bolt_ic.offset_bottom = 17.0
				bolt_ic.self_modulate = COL_PHOSPHOR
			var bulb_names := ["Bulb", "Bulb (1)", "Bulb (2)", "Bulb (3)"]
			for bi in range(bulb_names.size()):
				var bn := UnityUiBuilder.find_node(energy_n, bulb_names[bi])
				if bn == null:
					continue
				if bi < int(BravoZoneScript.MAX_ACTIVE_BUFFS):
					bn.visible = true
					bn.anchor_left = 1.0; bn.anchor_right = 1.0
					bn.anchor_top = 0.5; bn.anchor_bottom = 0.5
					var x0 := -84.0 + float(bi) * 38.0
					bn.offset_left = x0; bn.offset_right = x0 + 28.0
					bn.offset_top = -14.0; bn.offset_bottom = 14.0
					_energy_bulbs.append(bn)
				else:
					bn.visible = false

		# Real APK 3x2 ButtonsContainer with BravoActivateButton tiles!
		var btns_c := UnityUiBuilder.find_node(content_n, "ButtonsContainer")
		if btns_c != null:
			btns_c.anchor_left = 0.0; btns_c.anchor_right = 1.0
			btns_c.anchor_top = 0.0; btns_c.anchor_bottom = 0.0
			btns_c.offset_left = 0.0; btns_c.offset_right = 0.0
			btns_c.offset_top = 104.0; btns_c.offset_bottom = 398.0

			var apk_tiles: Array[Control] = []
			for ch in btns_c.get_children():
				if ch is Control:
					apk_tiles.append(ch as Control)

			var buff_ids: Array = BravoZoneScript.TERMINAL_BUFF_IDS
			var cols := 3
			var gap := 12.0
			for ti in range(apk_tiles.size()):
				var tile := apk_tiles[ti]
				var col_i := ti % cols
				var row_i := ti / cols
				tile.anchor_left = float(col_i) / float(cols)
				tile.anchor_right = float(col_i + 1) / float(cols)
				tile.anchor_top = float(row_i) * 0.5
				tile.anchor_bottom = float(row_i + 1) * 0.5
				tile.offset_left = 0.0 if col_i == 0 else gap * 0.5
				tile.offset_right = 0.0 if col_i == cols - 1 else -gap * 0.5
				tile.offset_top = 0.0 if row_i == 0 else gap * 0.5
				tile.offset_bottom = 0.0 if row_i == 1 else -gap * 0.5

				var inner_btn_ctrl := UnityUiBuilder.find_node(tile, "Button")
				var bg_img := UnityUiBuilder.find_node(tile, "BG")
				var ic_img := UnityUiBuilder.find_node(tile, "Image") as TextureRect
				var old_txt := UnityUiBuilder.find_node(tile, "Text") as Label
				if inner_btn_ctrl != null:
					inner_btn_ctrl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				if bg_img != null:
					bg_img.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					bg_img.mouse_filter = Control.MOUSE_FILTER_IGNORE

				if ti < buff_ids.size():
					var buff_id := str(buff_ids[ti])
					var bspec: Dictionary = BravoZoneScript.TERMINAL_BUFF_SPECS[buff_id] as Dictionary
					if ic_img != null:
						ic_img.anchor_left = 0.5; ic_img.anchor_right = 0.5
						ic_img.anchor_top = 0.0; ic_img.anchor_bottom = 0.0
						ic_img.offset_left = -22.0; ic_img.offset_right = 22.0
						ic_img.offset_top = 14.0; ic_img.offset_bottom = 58.0
						ic_img.mouse_filter = Control.MOUSE_FILTER_IGNORE
						UiSpriteHelper.apply_sprite(ic_img, str(bspec.get("icon_sprite", "Icon_RadiationDefence")))

					if old_txt != null:
						old_txt.anchor_left = 0.0; old_txt.anchor_right = 1.0
						old_txt.anchor_top = 0.0; old_txt.anchor_bottom = 0.0
						old_txt.offset_left = 8.0; old_txt.offset_right = -8.0
						old_txt.offset_top = 62.0; old_txt.offset_bottom = 104.0
						old_txt.text = str(bspec.get("name", buff_id))
						old_txt.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
						old_txt.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
						old_txt.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
						old_txt.add_theme_font_size_override("font_size", 14)
						if UiSpriteHelper.font_bold() != null:
							old_txt.add_theme_font_override("font", UiSpriteHelper.font_bold())
						old_txt.mouse_filter = Control.MOUSE_FILTER_IGNORE

					var state_lbl := _make_label("ГОТОВА", 11, Color(0.68, 0.82, 0.68), true)
					state_lbl.anchor_left = 0.0; state_lbl.anchor_right = 1.0
					state_lbl.anchor_top = 1.0; state_lbl.anchor_bottom = 1.0
					state_lbl.offset_left = 6.0; state_lbl.offset_right = -6.0
					state_lbl.offset_top = -24.0; state_lbl.offset_bottom = -6.0
					state_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
					state_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
					tile.add_child(state_lbl)

					var sel_ring := Panel.new()
					sel_ring.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					sel_ring.mouse_filter = Control.MOUSE_FILTER_IGNORE
					sel_ring.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0, 0, 0, 0), Color(0.75, 1.0, 0.65, 0.96), 2, 2))
					sel_ring.visible = false
					tile.add_child(sel_ring)

					var click_btn := UnityUiBuilder.get_button(inner_btn_ctrl)
					if click_btn == null:
						click_btn = Button.new()
						(click_btn as Button).flat = true
						click_btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
						tile.add_child(click_btn)
					var bid := buff_id
					click_btn.pressed.connect(func() -> void:
						if _selected_buff_id == bid:
							_on_buff_button_pressed(bid)
						else:
							_selected_buff_id = bid
							refresh_ui()
					)

					_buff_rows[buff_id] = {
						"tile": tile,
						"border": inner_btn_ctrl,
						"bg": bg_img,
						"icon": ic_img,
						"title": old_txt,
						"state": state_lbl,
						"sel_ring": sel_ring,
						"btn": click_btn,
					}
				else:
					# 6th slot in APK 3x2 grid: Reset All Systems utility tile
					if ic_img != null:
						ic_img.anchor_left = 0.5; ic_img.anchor_right = 0.5
						ic_img.anchor_top = 0.0; ic_img.anchor_bottom = 0.0
						ic_img.offset_left = -20.0; ic_img.offset_right = 20.0
						ic_img.offset_top = 18.0; ic_img.offset_bottom = 58.0
						ic_img.mouse_filter = Control.MOUSE_FILTER_IGNORE
						UiSpriteHelper.apply_sprite(ic_img, "Icon_Energy")
						ic_img.modulate = Color(0.68, 0.92, 0.72, 0.85)
					if old_txt != null:
						old_txt.anchor_left = 0.0; old_txt.anchor_right = 1.0
						old_txt.anchor_top = 0.0; old_txt.anchor_bottom = 0.0
						old_txt.offset_left = 8.0; old_txt.offset_right = -8.0
						old_txt.offset_top = 62.0; old_txt.offset_bottom = 104.0
						old_txt.text = "Сброс питания"
						old_txt.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
						old_txt.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
						old_txt.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
						old_txt.add_theme_font_size_override("font_size", 14)
						old_txt.add_theme_color_override("font_color", Color(0.90, 0.96, 0.90))
						if UiSpriteHelper.font_bold() != null:
							old_txt.add_theme_font_override("font", UiSpriteHelper.font_bold())
						old_txt.mouse_filter = Control.MOUSE_FILTER_IGNORE
					if inner_btn_ctrl != null:
						inner_btn_ctrl.self_modulate = Color(0.32, 0.56, 0.36, 0.85)
					if bg_img != null:
						bg_img.self_modulate = Color(0.14, 0.24, 0.16, 0.18)
					var rbtn := UnityUiBuilder.get_button(inner_btn_ctrl)
					if rbtn != null:
						rbtn.pressed.connect(func() -> void:
							var act_copy: Array = BravoZoneScript.active_terminal_buffs.duplicate()
							for ab in act_copy:
								BravoZoneScript.toggle_terminal_buff(str(ab))
							refresh_ui()
							terminal_buffs_changed.emit(BravoZoneScript.active_terminal_buffs.duplicate())
						)

		# Notification line
		var notif_n := UnityUiBuilder.find_node(content_n, "Notification") as Label
		if notif_n != null:
			notif_n.anchor_left = 0.0; notif_n.anchor_right = 1.0
			notif_n.anchor_top = 0.0; notif_n.anchor_bottom = 0.0
			notif_n.offset_left = 4.0; notif_n.offset_right = -4.0
			notif_n.offset_top = 408.0; notif_n.offset_bottom = 448.0
			notif_n.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			notif_n.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			notif_n.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
			notif_n.add_theme_font_size_override("font_size", 14)
			_notify_lbl = notif_n
			_status_lbl = notif_n

		# Description box (above ButtonActivate for crisp reading)
		var desc_n := UnityUiBuilder.find_node(content_n, "Description") as Label
		if desc_n != null:
			desc_n.anchor_left = 0.0; desc_n.anchor_right = 1.0
			desc_n.anchor_top = 0.0; desc_n.anchor_bottom = 0.0
			desc_n.offset_left = 8.0; desc_n.offset_right = -8.0
			desc_n.offset_top = 452.0; desc_n.offset_bottom = 528.0
			desc_n.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			desc_n.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			desc_n.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
			desc_n.add_theme_font_size_override("font_size", 15)
			desc_n.add_theme_color_override("font_color", Color(0.86, 0.96, 0.84))
			_desc_lbl = desc_n

		# Primary APK ButtonActivate
		_activate_ctrl = UnityUiBuilder.find_node(content_n, "ButtonActivate")
		if _activate_ctrl != null:
			_activate_ctrl.anchor_left = 0.0; _activate_ctrl.anchor_right = 1.0
			_activate_ctrl.anchor_top = 1.0; _activate_ctrl.anchor_bottom = 1.0
			_activate_ctrl.offset_left = 0.0; _activate_ctrl.offset_right = 0.0
			_activate_ctrl.offset_top = -62.0; _activate_ctrl.offset_bottom = -4.0
			_activate_lbl = UnityUiBuilder.find_label(_activate_ctrl)
			if _activate_lbl != null:
				_activate_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_activate_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				_activate_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_activate_lbl.add_theme_font_size_override("font_size", 19)
				_activate_lbl.add_theme_color_override("font_color", Color.WHITE)
				if UiSpriteHelper.font_bold() != null:
					_activate_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
				_activate_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			_activate_btn = UnityUiBuilder.get_button(_activate_ctrl)
			if _activate_btn != null:
				_activate_btn.pressed.connect(func() -> void:
					if not _selected_buff_id.is_empty():
						_on_buff_button_pressed(_selected_buff_id)
				)

	# Right column: matching phosphor-green Bunker Bravo Lift Control Panel (Floors 0..4)
	var lift_panel := PanelContainer.new()
	lift_panel.name = "BravoLiftPanel"
	lift_panel.anchor_left = 0.610; lift_panel.anchor_right = 0.910
	lift_panel.anchor_top = 0.055; lift_panel.anchor_bottom = 0.945
	lift_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.05, 0.08, 0.06, 0.88), Color(0.26, 0.58, 0.28, 0.86), 2, 2))
	_dialog_root.add_child(lift_panel)

	var lmg := MarginContainer.new()
	lmg.add_theme_constant_override("margin_left", 14); lmg.add_theme_constant_override("margin_right", 14)
	lmg.add_theme_constant_override("margin_top", 12); lmg.add_theme_constant_override("margin_bottom", 14)
	lift_panel.add_child(lmg)

	var lvb := VBoxContainer.new()
	lvb.add_theme_constant_override("separation", 10)
	lmg.add_child(lvb)

	var lhdr := HBoxContainer.new()
	lhdr.add_theme_constant_override("separation", 8)
	lvb.add_child(lhdr)
	var lic := TextureRect.new()
	lic.custom_minimum_size = Vector2(28, 28)
	lic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(lic, "Icon_Bunker")
	lic.modulate = COL_PHOSPHOR
	lhdr.add_child(lic)
	var ltitle := _make_label("ЛИФТ БУНКЕРА «БРАВО»", 18, Color(0.76, 1.0, 0.68), true)
	ltitle.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	lhdr.add_child(ltitle)

	var lsep := ColorRect.new()
	lsep.custom_minimum_size = Vector2(0, 1)
	lsep.color = Color(0.32, 0.72, 0.30, 0.55)
	lvb.add_child(lsep)

	var floor_entries := [
		[0, "ПОВЕРХНОСТЬ", "Выход на глобальную карту"],
		[1, "ЭТАЖ 1 — ЛОББИ", "Терминалы, ремонт, безопасная зона"],
		[2, "ЭТАЖ 2 — ЛАБОРАТОРИЯ", "Босс: Ликвидатор (1000 ОЗ) • Карбон"],
		[3, "ЭТАЖ 3 — РЕАКТОР", "Босс: Доктор Дредд (1500 ОЗ) • Аккумуляторы"],
		[4, "ЭТАЖ 4 — ОХЛАЖДЕНИЕ", "Босс: Кокон (2000 ОЗ) • Детали вездехода"],
	]
	_floor_btns.clear()
	for fe in floor_entries:
		var f_id: int = int(fe[0])
		var fbtn := Button.new()
		fbtn.text = ""
		fbtn.size_flags_vertical = Control.SIZE_EXPAND_FILL
		fbtn.custom_minimum_size = Vector2(0, 74)
		fbtn.pressed.connect(func() -> void:
			AudioHub.play_sfx("sounds_bunker_bravo_elevator2", -2.0)
			close_dialog()
			floor_selected.emit(f_id)
		)
		var fmg := MarginContainer.new()
		fmg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		fmg.add_theme_constant_override("margin_left", 12); fmg.add_theme_constant_override("margin_right", 10)
		fmg.add_theme_constant_override("margin_top", 6); fmg.add_theme_constant_override("margin_bottom", 6)
		fmg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		fbtn.add_child(fmg)
		var fvb := VBoxContainer.new()
		fvb.alignment = BoxContainer.ALIGNMENT_CENTER
		fvb.add_theme_constant_override("separation", 3)
		fvb.mouse_filter = Control.MOUSE_FILTER_IGNORE
		fmg.add_child(fvb)
		var ft := _make_label(str(fe[1]), 15, Color(0.88, 1.0, 0.84), true)
		ft.mouse_filter = Control.MOUSE_FILTER_IGNORE
		fvb.add_child(ft)
		var fs := _make_label(str(fe[2]), 12, Color(0.66, 0.80, 0.66), false)
		fs.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
		fs.mouse_filter = Control.MOUSE_FILTER_IGNORE
		fvb.add_child(fs)
		lvb.add_child(fbtn)
		_floor_btns[f_id] = fbtn

	_dialog_root.add_child(LootDialogView.make_close_strip(close_dialog))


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
