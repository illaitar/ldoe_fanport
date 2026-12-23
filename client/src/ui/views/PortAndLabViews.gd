class_name PortAndLabViews
extends CanvasLayer

const EndgameZone = preload("res://src/world/EndgameLocationZone.gd")
## LDoE olive-slate UI panels for:
##  (a) Port Delivery Station (pack crates, route selection, insurance, reputation Lv.1-50 bar, claim Sunken Key)
##  (b) Genesis Laboratory Terminal (fuel Bioreactor, pick 1 positive perk + 1 negative threat, enter Sector A1/A2)

signal panel_closed(panel_name: String)
signal delivery_dispatched(result: Dictionary)
signal lab_sector_entered(sector_id: String)

var _active_panel: String = ""
var _inv: InventoryComp = null
var _zone: EndgameZone = null

var _del_root: Control = null
var _del_rep_lbl: Label = null
var _del_rep_fill: ColorRect = null
var _del_packed_lbl: Label = null
var _del_log_lbl: Label = null
var _del_claim_btn: Button = null
var _del_dispatch_btn: Button = null
var _del_selected_route: String = "local_pier"
var _del_insured: bool = false
var _del_route_btns: Dictionary = {}
var _del_insure_btn: Button = null

var _lab_root: Control = null
var _lab_bio_lbl: Label = null
var _lab_bio_fill: ColorRect = null
var _lab_status_lbl: Label = null
var _lab_selected_perk: String = "perk_agility"
var _lab_selected_threat: String = "threat_iron_skin"
var _lab_perk_btns: Dictionary = {}
var _lab_threat_btns: Dictionary = {}
var _lab_enter_a1_btn: Button = null
var _lab_enter_a2_btn: Button = null


func _ready() -> void:
	name = "PortAndLabViews"
	layer = 26
	_build_port_delivery_panel()
	_build_lab_terminal_panel()


func is_any_open() -> bool:
	return not _active_panel.is_empty()


func close_all() -> void:
	var prev := _active_panel
	_active_panel = ""
	if _del_root != null:
		_del_root.visible = false
	if _lab_root != null:
		_lab_root.visible = false
	InputHub.set_gameplay_blocked(false)
	if not prev.is_empty():
		panel_closed.emit(prev)


func open_port_delivery(inv: InventoryComp, zone: EndgameZone = null) -> void:
	EndgameZone.register_endgame_configs()
	_inv = inv
	_zone = zone
	if _lab_root != null:
		_lab_root.visible = false
	_active_panel = "port_delivery"
	if _del_root != null:
		_del_root.visible = true
	InputHub.set_gameplay_blocked(true)
	refresh_port_delivery()


func open_lab_terminal(inv: InventoryComp, zone: EndgameZone = null) -> void:
	EndgameZone.register_endgame_configs()
	_inv = inv
	_zone = zone
	if _del_root != null:
		_del_root.visible = false
	var cur_p := str(EndgameZone.state.get("lab_selected_perk", ""))
	if not cur_p.is_empty():
		_lab_selected_perk = cur_p
	var cur_t := str(EndgameZone.state.get("lab_selected_threat", ""))
	if not cur_t.is_empty():
		_lab_selected_threat = cur_t
	_active_panel = "lab_terminal"
	if _lab_root != null:
		_lab_root.visible = true
	InputHub.set_gameplay_blocked(true)
	refresh_lab_terminal()


func _make_backdrop(node_name: String) -> PanelContainer:
	var root := Control.new()
	root.name = node_name
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root.visible = false
	add_child(root)

	var dim := ColorRect.new()
	dim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	dim.color = Color(0.04, 0.05, 0.05, 0.72)
	root.add_child(dim)

	var card := PanelContainer.new()
	card.anchor_left = 0.08; card.anchor_right = 0.92
	card.anchor_top = 0.06; card.anchor_bottom = 0.94
	card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.13, 0.12, 0.97), Color(0.32, 0.42, 0.37, 0.95), 2, 4))
	root.add_child(card)
	return card


func _make_header(icon_sprite: String, title_text: String, close_cb: Callable) -> HBoxContainer:
	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(32, 32)
	UiSpriteHelper.apply_sprite(ic, icon_sprite)
	hdr.add_child(ic)

	var bg := PanelContainer.new()
	bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.14, 0.24, 0.21, 0.94), Color(0.30, 0.54, 0.46, 0.90), 1, 2))
	hdr.add_child(bg)
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 12); mg.add_theme_constant_override("margin_right", 12)
	mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
	bg.add_child(mg)
	var lbl := Label.new()
	lbl.text = title_text.to_upper()
	lbl.add_theme_font_size_override("font_size", 20)
	lbl.add_theme_color_override("font_color", Color(0.93, 0.97, 0.94))
	if UiSpriteHelper.font_bold() != null:
		lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	mg.add_child(lbl)

	hdr.add_child(_make_btn("ЗАКРЫТЬ", Vector2(104, 38), false, close_cb))
	return hdr


func _make_btn(txt: String, sz: Vector2, primary: bool, cb: Callable, enabled: bool = true) -> Button:
	var b := Button.new()
	b.text = txt
	b.custom_minimum_size = sz
	b.disabled = not enabled
	var bg := Color(0.14, 0.38, 0.33, 0.96) if primary else Color(0.18, 0.21, 0.19, 0.94)
	var bd := Color(0.34, 0.80, 0.68, 0.95) if primary else Color(0.40, 0.46, 0.42, 0.85)
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, 2 if primary else 1, 3))
	b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.10), bd.lightened(0.12), 2 if primary else 1, 3))
	b.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.14, 0.16, 0.15, 0.72), Color(0.26, 0.28, 0.27, 0.55), 1, 3))
	b.add_theme_font_size_override("font_size", 14)
	b.add_theme_color_override("font_color", Color(0.94, 0.97, 0.95))
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b


func _make_section_label(txt: String) -> Label:
	var l := Label.new()
	l.text = txt
	l.add_theme_font_size_override("font_size", 15)
	l.add_theme_color_override("font_color", Color(0.76, 0.88, 0.82))
	if UiSpriteHelper.font_bold() != null:
		l.add_theme_font_override("font", UiSpriteHelper.font_bold())
	return l


# ==============================================================================
# (a) PORT DELIVERY STATION PANEL
# ==============================================================================

func _build_port_delivery_panel() -> void:
	var card := _make_backdrop("PortDeliveryPanel")
	_del_root = card.get_parent() as Control

	var pad := MarginContainer.new()
	pad.add_theme_constant_override("margin_left", 18); pad.add_theme_constant_override("margin_right", 18)
	pad.add_theme_constant_override("margin_top", 14); pad.add_theme_constant_override("margin_bottom", 14)
	card.add_child(pad)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 10)
	pad.add_child(vbox)

	vbox.add_child(_make_header("Icon_Delivery_Currency", "Станция доставки порта «Генезис»", close_all))

	# Reputation Lv.1-50 Progress Bar + Claim Sunken Key
	var rep_row := HBoxContainer.new()
	rep_row.add_theme_constant_override("separation", 12)
	vbox.add_child(rep_row)

	var rep_col := VBoxContainer.new()
	rep_col.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	rep_col.add_theme_constant_override("separation", 4)
	rep_row.add_child(rep_col)

	_del_rep_lbl = _make_section_label("Репутация порта: Ур. 1 / 50 (0 / 100)")
	rep_col.add_child(_del_rep_lbl)

	var bar_bg := ColorRect.new()
	bar_bg.custom_minimum_size = Vector2(0, 16)
	bar_bg.color = Color(0.07, 0.09, 0.08, 0.95)
	rep_col.add_child(bar_bg)

	_del_rep_fill = ColorRect.new()
	_del_rep_fill.color = Color(0.24, 0.78, 0.62, 1.0)
	_del_rep_fill.anchor_left = 0.0; _del_rep_fill.anchor_top = 0.0; _del_rep_fill.anchor_bottom = 1.0
	_del_rep_fill.anchor_right = 0.0
	bar_bg.add_child(_del_rep_fill)

	_del_claim_btn = _make_btn("Забрать ключ крана (0)", Vector2(210, 42), true, func() -> void:
		EndgameZone.claim_sunken_keys(_inv)
		refresh_port_delivery()
	)
	rep_row.add_child(_del_claim_btn)

	# Columns: Left = Pack Crates | Right = Route Selection & Dispatch
	var cols := HBoxContainer.new()
	cols.size_flags_vertical = Control.SIZE_EXPAND_FILL
	cols.add_theme_constant_override("separation", 14)
	vbox.add_child(cols)

	var left := VBoxContainer.new()
	left.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	left.add_theme_constant_override("separation", 8)
	cols.add_child(left)
	left.add_child(_make_section_label("1. Упаковать грузы из ресурсов:"))

	for cid in EndgameZone.DELIVERY_CRATES.keys():
		var cfg: Dictionary = EndgameZone.DELIVERY_CRATES[cid] as Dictionary
		var row := PanelContainer.new()
		row.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.15, 0.18, 0.16, 0.92), Color(0.28, 0.34, 0.30, 0.9), 1, 3))
		left.add_child(row)
		var hb := HBoxContainer.new()
		hb.add_theme_constant_override("separation", 10)
		row.add_child(hb)

		var ic := TextureRect.new()
		ic.custom_minimum_size = Vector2(44, 44)
		UiSpriteHelper.apply_sprite(ic, str(cfg["icon_sprite"]))
		hb.add_child(ic)

		var info := VBoxContainer.new()
		info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		hb.add_child(info)
		var nl := Label.new()
		nl.text = "%s (+%d реп.)" % [str(cfg["name"]), int(cfg["rep_xp"])]
		nl.add_theme_font_size_override("font_size", 14)
		nl.add_theme_color_override("font_color", Color(0.95, 0.98, 0.95))
		info.add_child(nl)
		var cost_parts: Array[String] = []
		var cost: Dictionary = cfg["cost"] as Dictionary
		for rk in cost.keys():
			cost_parts.append("%s x%d" % [str(rk), int(cost[rk])])
		var cl := Label.new()
		cl.text = "Ресурсы: " + ", ".join(cost_parts)
		cl.add_theme_font_size_override("font_size", 12)
		cl.add_theme_color_override("font_color", Color(0.70, 0.78, 0.74))
		info.add_child(cl)

		var cid_s := str(cid)
		hb.add_child(_make_btn("Упаковать", Vector2(108, 38), false, func() -> void:
			var res := EndgameZone.pack_delivery_crate(cid_s, _inv)
			if not bool(res.get("ok", false)):
				EventBus.toast_requested.emit(str(res.get("reason", "")))
			refresh_port_delivery()
		))

	_del_packed_lbl = _make_section_label("На погрузке ящиков: 0")
	left.add_child(_del_packed_lbl)

	var right := VBoxContainer.new()
	right.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	right.add_theme_constant_override("separation", 8)
	cols.add_child(right)
	right.add_child(_make_section_label("2. Выбрать маршрут доставки:"))

	for rid in EndgameZone.DELIVERY_ROUTES.keys():
		var rcfg: Dictionary = EndgameZone.DELIVERY_ROUTES[rid] as Dictionary
		var rid_s := str(rid)
		var rb := _make_btn(
			"%s | Риск %d%% | x%.2f реп." % [str(rcfg["name"]), int(rcfg["risk_pct"]), float(rcfg["rep_mult"])],
			Vector2(0, 44),
			false,
			func() -> void:
				_del_selected_route = rid_s
				refresh_port_delivery()
		)
		right.add_child(rb)
		_del_route_btns[rid_s] = rb

	_del_insure_btn = _make_btn("Страховка груза: ВЫКЛ", Vector2(0, 38), false, func() -> void:
		_del_insured = not _del_insured
		refresh_port_delivery()
	)
	right.add_child(_del_insure_btn)

	_del_dispatch_btn = _make_btn("ОТПРАВИТЬ ДОСТАВКУ", Vector2(0, 48), true, func() -> void:
		var res := EndgameZone.dispatch_delivery(_del_selected_route, _inv, _del_insured)
		if bool(res.get("ok", false)):
			delivery_dispatched.emit(res)
		else:
			EventBus.toast_requested.emit(str(res.get("reason", "")))
		refresh_port_delivery()
	)
	right.add_child(_del_dispatch_btn)

	_del_log_lbl = Label.new()
	_del_log_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_del_log_lbl.add_theme_font_size_override("font_size", 13)
	_del_log_lbl.add_theme_color_override("font_color", Color(0.84, 0.92, 0.80))
	vbox.add_child(_del_log_lbl)


func refresh_port_delivery() -> void:
	var lvl := int(EndgameZone.state.get("port_rep_level", 1))
	var xp := int(EndgameZone.state.get("port_rep_xp", 0))
	var packed: Array = EndgameZone.state.get("port_packed_crates", []) as Array
	var keys_ready := EndgameZone.get_claimable_sunken_keys_count()

	if _del_rep_lbl != null:
		_del_rep_lbl.text = "Репутация порта: Ур. %d / %d (%d / %d XP) | Выполнено: %d" % [
			lvl, EndgameZone.MAX_PORT_REP_LEVEL, xp, EndgameZone.PORT_REP_XP_PER_LEVEL,
			int(EndgameZone.state.get("port_deliveries_completed", 0))
		]
	if _del_rep_fill != null:
		_del_rep_fill.anchor_right = clampf(float(xp) / float(EndgameZone.PORT_REP_XP_PER_LEVEL), 0.0, 1.0)
	if _del_packed_lbl != null:
		_del_packed_lbl.text = "На погрузке ящиков: %d" % packed.size()
	if _del_claim_btn != null:
		_del_claim_btn.text = "Забрать ключ крана (%d)" % keys_ready
		_del_claim_btn.disabled = keys_ready <= 0
	if _del_dispatch_btn != null:
		_del_dispatch_btn.disabled = packed.is_empty()
	if _del_insure_btn != null:
		_del_insure_btn.text = "Страховка груза: ВКЛ (защита от потерь)" if _del_insured else "Страховка груза: ВЫКЛ"
	for rid in _del_route_btns.keys():
		var rb := _del_route_btns[rid] as Button
		var sel := (str(rid) == _del_selected_route)
		rb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.14, 0.38, 0.32, 0.96) if sel else Color(0.17, 0.20, 0.19, 0.92),
			Color(0.36, 0.86, 0.72, 1.0) if sel else Color(0.36, 0.42, 0.39, 0.8),
			2 if sel else 1, 3
		))
	if _del_log_lbl != null:
		var last_log := str(EndgameZone.state.get("port_last_delivery_log", ""))
		_del_log_lbl.text = last_log if not last_log.is_empty() else "Упакуйте ящики и отправьте груз, чтобы повысить репутацию и получить Ключи крана."


# ==============================================================================
# (b) GENESIS LABORATORY TERMINAL & BIOREACTOR PANEL
# ==============================================================================

func _build_lab_terminal_panel() -> void:
	var card := _make_backdrop("GenesisLabTerminalPanel")
	_lab_root = card.get_parent() as Control

	var pad := MarginContainer.new()
	pad.add_theme_constant_override("margin_left", 18); pad.add_theme_constant_override("margin_right", 18)
	pad.add_theme_constant_override("margin_top", 14); pad.add_theme_constant_override("margin_bottom", 14)
	card.add_child(pad)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 10)
	pad.add_child(vbox)

	vbox.add_child(_make_header("Icon_GenesisLab", "Терминал Лаборатории «Генезис» и Биореактор", close_all))

	# Bioreactor Fuel Section
	var bio_box := VBoxContainer.new()
	bio_box.add_theme_constant_override("separation", 6)
	vbox.add_child(bio_box)
	_lab_bio_lbl = _make_section_label("Биореактор: 0% (Сектор A1 >= 40%, Сектор A2 >= 80%)")
	bio_box.add_child(_lab_bio_lbl)

	var bbg := ColorRect.new()
	bbg.custom_minimum_size = Vector2(0, 16)
	bbg.color = Color(0.07, 0.09, 0.08, 0.95)
	bio_box.add_child(bbg)
	_lab_bio_fill = ColorRect.new()
	_lab_bio_fill.color = Color(0.32, 0.84, 0.42, 1.0)
	_lab_bio_fill.anchor_left = 0.0; _lab_bio_fill.anchor_top = 0.0; _lab_bio_fill.anchor_bottom = 1.0
	_lab_bio_fill.anchor_right = 0.0
	bbg.add_child(_lab_bio_fill)

	var fuel_row := HBoxContainer.new()
	fuel_row.add_theme_constant_override("separation", 8)
	bio_box.add_child(fuel_row)
	for fid in ["spore_sample", "seaweed", "berries", "wood_log"]:
		var fval := int(EndgameZone.BIOREACTOR_FUEL_VALUES[fid])
		var fname := str(EndgameZone.NEW_ITEMS_SNIPPET.get(fid, {}).get("name", fid))
		if fid == "berries":
			fname = "Ягоды"
		elif fid == "wood_log":
			fname = "Дерево"
		var fid_s := str(fid)
		fuel_row.add_child(_make_btn("Загрузить %s (+%d%%)" % [fname, fval], Vector2(165, 36), false, func() -> void:
			var res := EndgameZone.fuel_bioreactor(_inv, fid_s, 1)
			if not bool(res.get("ok", false)):
				EventBus.toast_requested.emit(str(res.get("reason", "")))
			refresh_lab_terminal()
		))

	# Two columns: Perks (Positive) vs Threats (Negative)
	var cols := HBoxContainer.new()
	cols.size_flags_vertical = Control.SIZE_EXPAND_FILL
	cols.add_theme_constant_override("separation", 14)
	vbox.add_child(cols)

	var pcol := VBoxContainer.new()
	pcol.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	pcol.add_theme_constant_override("separation", 6)
	cols.add_child(pcol)
	pcol.add_child(_make_section_label("1. Выберите 1 позитивный перк:"))
	for pid in EndgameZone.LAB_PERKS.keys():
		var pcfg: Dictionary = EndgameZone.LAB_PERKS[pid] as Dictionary
		var pid_s := str(pid)
		var pb := _make_btn("%s — %s" % [str(pcfg["name"]), str(pcfg["desc"])], Vector2(0, 40), false, func() -> void:
			_lab_selected_perk = pid_s
			refresh_lab_terminal()
		)
		pcol.add_child(pb)
		_lab_perk_btns[pid_s] = pb

	var tcol := VBoxContainer.new()
	tcol.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	tcol.add_theme_constant_override("separation", 6)
	cols.add_child(tcol)
	tcol.add_child(_make_section_label("2. Выберите 1 негативную угрозу:"))
	for tid in EndgameZone.LAB_THREATS.keys():
		var tcfg: Dictionary = EndgameZone.LAB_THREATS[tid] as Dictionary
		var tid_s := str(tid)
		var tb := _make_btn("%s — %s" % [str(tcfg["name"]), str(tcfg["desc"])], Vector2(0, 40), false, func() -> void:
			_lab_selected_threat = tid_s
			refresh_lab_terminal()
		)
		tcol.add_child(tb)
		_lab_threat_btns[tid_s] = tb

	# Bottom Actions: Apply Modifiers & Enter Sector A1 / A2
	var act_row := HBoxContainer.new()
	act_row.add_theme_constant_override("separation", 10)
	vbox.add_child(act_row)

	act_row.add_child(_make_btn("Применить перк и угрозу", Vector2(220, 44), true, func() -> void:
		if _zone != null:
			_zone.select_lab_modifiers(_lab_selected_perk, _lab_selected_threat)
		else:
			EndgameZone.state["lab_selected_perk"] = _lab_selected_perk
			EndgameZone.state["lab_selected_threat"] = _lab_selected_threat
		refresh_lab_terminal()
	))

	_lab_enter_a1_btn = _make_btn("Войти в Сектор A1 (Некро-Гибрид)", Vector2(250, 44), true, func() -> void:
		_enter_sector_from_ui("A1")
	)
	act_row.add_child(_lab_enter_a1_btn)

	_lab_enter_a2_btn = _make_btn("Войти в Сектор A2 (Каррион Mk VII)", Vector2(260, 44), true, func() -> void:
		_enter_sector_from_ui("A2")
	)
	act_row.add_child(_lab_enter_a2_btn)

	_lab_status_lbl = Label.new()
	_lab_status_lbl.add_theme_font_size_override("font_size", 13)
	_lab_status_lbl.add_theme_color_override("font_color", Color(0.84, 0.92, 0.80))
	vbox.add_child(_lab_status_lbl)


func _enter_sector_from_ui(sector_id: String) -> void:
	if _zone != null:
		_zone.select_lab_modifiers(_lab_selected_perk, _lab_selected_threat)
		var res := _zone.enter_lab_sector(sector_id)
		if bool(res.get("ok", false)):
			lab_sector_entered.emit(sector_id)
			close_all()
		else:
			EventBus.toast_requested.emit(str(res.get("reason", "")))
	refresh_lab_terminal()


func refresh_lab_terminal() -> void:
	var charge := int(EndgameZone.state.get("lab_bioreactor_charge", 0))
	var a1_ok := bool(EndgameZone.state.get("lab_a1_powered", false))
	var a2_ok := bool(EndgameZone.state.get("lab_a2_powered", false))

	if _lab_bio_lbl != null:
		_lab_bio_lbl.text = "Биореактор: %d%% | Сектор A1: %s | Сектор A2: %s" % [
			charge, "АКТИВЕН" if a1_ok else "нет питания", "АКТИВЕН" if a2_ok else "нет питания"
		]
	if _lab_bio_fill != null:
		_lab_bio_fill.anchor_right = clampf(float(charge) / 100.0, 0.0, 1.0)
	if _lab_enter_a1_btn != null:
		_lab_enter_a1_btn.disabled = not a1_ok
	if _lab_enter_a2_btn != null:
		_lab_enter_a2_btn.disabled = not a2_ok

	for pid in _lab_perk_btns.keys():
		var pb := _lab_perk_btns[pid] as Button
		var sel := (str(pid) == _lab_selected_perk)
		pb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.14, 0.38, 0.30, 0.96) if sel else Color(0.17, 0.20, 0.18, 0.92),
			Color(0.32, 0.88, 0.62, 1.0) if sel else Color(0.36, 0.42, 0.39, 0.8),
			2 if sel else 1, 3
		))
	for tid in _lab_threat_btns.keys():
		var tb := _lab_threat_btns[tid] as Button
		var sel := (str(tid) == _lab_selected_threat)
		tb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.38, 0.16, 0.16, 0.96) if sel else Color(0.19, 0.17, 0.17, 0.92),
			Color(0.92, 0.38, 0.34, 1.0) if sel else Color(0.42, 0.34, 0.34, 0.8),
			2 if sel else 1, 3
		))
	if _lab_status_lbl != null:
		var pname := str(EndgameZone.LAB_PERKS.get(_lab_selected_perk, {}).get("name", _lab_selected_perk))
		var tname := str(EndgameZone.LAB_THREATS.get(_lab_selected_threat, {}).get("name", _lab_selected_threat))
		_lab_status_lbl.text = "Выбрано: Перк «%s» | Угроза «%s» | Активный сектор: %s" % [
			pname, tname, str(EndgameZone.state.get("lab_active_sector", "lobby")).to_upper()
		]
