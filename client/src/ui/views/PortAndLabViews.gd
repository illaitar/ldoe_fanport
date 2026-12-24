class_name PortAndLabViews
extends CanvasLayer
## 1-to-1 LDoE Port Delivery Station (real APK db24f4955c23b0ab00fea27f213c5048/MarketDialogDelivery)
## and Genesis Laboratory Terminal (real APK c31b156302d95b61ec36a8ce95248084/LaboratoryTerminalPerksDialog).

const EndgameZone = preload("res://src/world/EndgameLocationZone.gd")
const DELIVERY_PREFAB: String = "db24f4955c23b0ab00fea27f213c5048/MarketDialogDelivery"
const LAB_PREFAB: String = "c31b156302d95b61ec36a8ce95248084/LaboratoryTerminalPerksDialog"

signal panel_closed(panel_name: String)
signal delivery_dispatched(result: Dictionary)
signal lab_sector_entered(sector_id: String)

var _active_panel: String = ""
var _inv: InventoryComp = null
var _zone: EndgameZone = null

var _del_root: Control = null
var _del_built: UnityUiBuilder.BuiltUi = null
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
var _del_crates_box: VBoxContainer = null

var _lab_root: Control = null
var _lab_built: UnityUiBuilder.BuiltUi = null
var _lab_bio_lbl: Label = null
var _lab_bio_fill: ColorRect = null
var _lab_fuel_row: HBoxContainer = null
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


func _make_header(icon_sprite: String, title_text: String) -> HBoxContainer:
	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(34, 34)
	ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(ic, icon_sprite)
	hdr.add_child(ic)

	var bg := PanelContainer.new()
	bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.92), Color(0.26, 0.70, 0.68, 0.86), 1, 0))
	hdr.add_child(bg)
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 14); mg.add_theme_constant_override("margin_right", 14)
	mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
	bg.add_child(mg)
	var lbl := Label.new()
	lbl.text = title_text.to_upper()
	lbl.add_theme_font_size_override("font_size", 21)
	lbl.add_theme_color_override("font_color", Color(0.95, 0.98, 0.96))
	if UiSpriteHelper.font_bold() != null:
		lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	mg.add_child(lbl)
	return hdr


func _make_btn(txt: String, sz: Vector2, primary: bool, cb: Callable, enabled: bool = true) -> Button:
	var b := Button.new()
	b.text = txt
	b.custom_minimum_size = sz
	b.disabled = not enabled
	var bg := Color(0.11, 0.42, 0.40, 0.96) if primary else Color(0.18, 0.21, 0.20, 0.94)
	var bd := Color(0.28, 0.86, 0.82, 0.95) if primary else Color(0.40, 0.46, 0.43, 0.84)
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, 2 if primary else 1, 2))
	b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.10), bd.lightened(0.12), 2 if primary else 1, 2))
	b.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.16, 0.19, 0.18, 0.88), Color(0.32, 0.36, 0.35, 0.76), 1, 2))
	b.add_theme_font_size_override("font_size", 14)
	b.add_theme_color_override("font_color", Color(0.94, 0.97, 0.95))
	b.add_theme_color_override("font_disabled_color", Color(0.72, 0.78, 0.76, 0.92))
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b


func _make_section_label(txt: String) -> Label:
	var l := Label.new()
	l.text = txt
	l.add_theme_font_size_override("font_size", 14)
	l.add_theme_color_override("font_color", Color(0.72, 0.92, 0.84))
	if UiSpriteHelper.font_bold() != null:
		l.add_theme_font_override("font", UiSpriteHelper.font_bold())
	return l


# ==============================================================================
# (a) 1-TO-1 REAL APK MarketDialogDelivery (PORT DELIVERY STATION)
# ==============================================================================
func _build_port_delivery_panel() -> void:
	_del_built = UnityUiBuilder.build_from_pack(
		DELIVERY_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _del_built != null and _del_built.root != null:
		_del_root = _del_built.root
		_del_root.name = "PortDeliveryPanel"
		_del_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		UnityUiBuilder.activate_dialog(_del_root)
		add_child(_del_root)
		var rn := _del_built.find_first("Root")
		if rn != null:
			rn.visible = true
			rn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		var bgn := _del_built.find_first("Background")
		if bgn != null:
			bgn.visible = true
			bgn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		for hide_nm in ["ButtonClose", "Content"]:
			var hn := _del_built.find_first(hide_nm)
			if hn != null:
				hn.visible = false
	else:
		_del_root = Control.new()
		_del_root.name = "PortDeliveryPanel"
		_del_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		add_child(_del_root)
		_del_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_del_root.visible = false

	# Framed Delivery Warehouse Board inside real APK MarketDialogDelivery backdrop
	var frame := PanelContainer.new()
	frame.anchor_left = 0.038; frame.anchor_right = 0.910
	frame.anchor_top = 0.042; frame.anchor_bottom = 0.955
	frame.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.11, 0.10, 0.90), Color(0.26, 0.52, 0.48, 0.85), 2, 2))
	_del_root.add_child(frame)

	var pad := MarginContainer.new()
	pad.add_theme_constant_override("margin_left", 16); pad.add_theme_constant_override("margin_right", 16)
	pad.add_theme_constant_override("margin_top", 12); pad.add_theme_constant_override("margin_bottom", 12)
	frame.add_child(pad)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 10)
	pad.add_child(vbox)

	vbox.add_child(_make_header("Icon_Delivery_Currency", "Станция доставки порта «Генезис»"))

	# Reputation Lv.1-50 Progress Bar + Claim Sunken Key
	var rep_card := PanelContainer.new()
	rep_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.14, 0.13, 0.92), Color(0.24, 0.44, 0.40, 0.82), 1, 2))
	vbox.add_child(rep_card)
	var rmg := MarginContainer.new()
	rmg.add_theme_constant_override("margin_left", 12); rmg.add_theme_constant_override("margin_right", 12)
	rmg.add_theme_constant_override("margin_top", 8); rmg.add_theme_constant_override("margin_bottom", 8)
	rep_card.add_child(rmg)

	var rep_row := HBoxContainer.new()
	rep_row.add_theme_constant_override("separation", 12)
	rmg.add_child(rep_row)

	var rep_ic := TextureRect.new()
	rep_ic.custom_minimum_size = Vector2(32, 32)
	rep_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(rep_ic, "Icon_Star")
	rep_ic.modulate = Color(0.98, 0.86, 0.34)
	rep_row.add_child(rep_ic)

	var rep_col := VBoxContainer.new()
	rep_col.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	rep_col.alignment = BoxContainer.ALIGNMENT_CENTER
	rep_col.add_theme_constant_override("separation", 5)
	rep_row.add_child(rep_col)

	_del_rep_lbl = _make_section_label("Репутация порта: Ур. 1 / 50 (0 / 100 опыта)")
	rep_col.add_child(_del_rep_lbl)

	var bar_bg := ColorRect.new()
	bar_bg.custom_minimum_size = Vector2(0, 12)
	bar_bg.color = Color(0.06, 0.08, 0.08, 0.95)
	rep_col.add_child(bar_bg)

	_del_rep_fill = ColorRect.new()
	_del_rep_fill.color = Color(0.24, 0.86, 0.72, 1.0)
	_del_rep_fill.anchor_left = 0.0; _del_rep_fill.anchor_top = 0.0; _del_rep_fill.anchor_bottom = 1.0
	_del_rep_fill.anchor_right = 0.0
	bar_bg.add_child(_del_rep_fill)

	_del_claim_btn = _make_btn("ЗАБРАТЬ КЛЮЧ КРАНА (0)", Vector2(228, 42), true, func() -> void:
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
	left.size_flags_stretch_ratio = 1.15
	left.add_theme_constant_override("separation", 8)
	cols.add_child(left)
	left.add_child(_make_section_label("1. УПАКОВКА ГРУЗОВ НА ПОГРУЗКУ"))

	var cscroll := ScrollContainer.new()
	cscroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	cscroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	left.add_child(cscroll)
	_del_crates_box = VBoxContainer.new()
	_del_crates_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_del_crates_box.add_theme_constant_override("separation", 7)
	cscroll.add_child(_del_crates_box)

	var pack_pill := PanelContainer.new()
	pack_pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.22, 0.21, 0.92), Color(0.26, 0.64, 0.60, 0.84), 1, 2))
	left.add_child(pack_pill)
	var pmg := MarginContainer.new()
	pmg.add_theme_constant_override("margin_left", 10); pmg.add_theme_constant_override("margin_right", 10)
	pmg.add_theme_constant_override("margin_top", 6); pmg.add_theme_constant_override("margin_bottom", 6)
	pack_pill.add_child(pmg)
	_del_packed_lbl = _make_section_label("На погрузке ящиков: 0")
	pmg.add_child(_del_packed_lbl)

	var right := VBoxContainer.new()
	right.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	right.size_flags_stretch_ratio = 0.95
	right.add_theme_constant_override("separation", 8)
	cols.add_child(right)
	right.add_child(_make_section_label("2. ВЫБОР МАРШРУТА ДОСТАВКИ"))

	for rid in EndgameZone.DELIVERY_ROUTES.keys():
		var rcfg: Dictionary = EndgameZone.DELIVERY_ROUTES[rid] as Dictionary
		var rid_s := str(rid)
		var rb := _make_btn(
			"%s  •  Риск %d%%  •  ×%.2f реп." % [str(rcfg["name"]), int(rcfg["risk_pct"]), float(rcfg["rep_mult"])],
			Vector2(0, 48),
			false,
			func() -> void:
				_del_selected_route = rid_s
				refresh_port_delivery()
		)
		right.add_child(rb)
		_del_route_btns[rid_s] = rb

	var sp_r := Control.new()
	sp_r.size_flags_vertical = Control.SIZE_EXPAND_FILL
	right.add_child(sp_r)

	_del_insure_btn = _make_btn("СТРАХОВКА ГРУЗА: ВЫКЛ (5 монет)", Vector2(0, 42), false, func() -> void:
		_del_insured = not _del_insured
		refresh_port_delivery()
	)
	right.add_child(_del_insure_btn)

	_del_dispatch_btn = _make_btn("ОТПРАВИТЬ ДОСТАВКУ", Vector2(0, 50), true, func() -> void:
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
	_del_log_lbl.add_theme_color_override("font_color", Color(0.84, 0.94, 0.86))
	vbox.add_child(_del_log_lbl)

	_del_root.add_child(LootDialogView.make_close_strip(close_all))


func refresh_port_delivery() -> void:
	var lvl := int(EndgameZone.state.get("port_rep_level", 1))
	var xp := int(EndgameZone.state.get("port_rep_xp", 0))
	var packed: Array = EndgameZone.state.get("port_packed_crates", []) as Array
	var keys_ready := EndgameZone.get_claimable_sunken_keys_count()

	if _del_rep_lbl != null:
		_del_rep_lbl.text = "Репутация порта: Ур. %d / %d (%d / %d опыта) • Выполнено доставок: %d" % [
			lvl, EndgameZone.MAX_PORT_REP_LEVEL, xp, EndgameZone.PORT_REP_XP_PER_LEVEL,
			int(EndgameZone.state.get("port_deliveries_completed", 0))
		]
	if _del_rep_fill != null:
		_del_rep_fill.anchor_right = clampf(float(xp) / float(EndgameZone.PORT_REP_XP_PER_LEVEL), 0.0, 1.0)
	if _del_packed_lbl != null:
		_del_packed_lbl.text = "На погрузке ящиков: %d" % packed.size()
	if _del_claim_btn != null:
		_del_claim_btn.text = "ЗАБРАТЬ КЛЮЧ КРАНА (%d)" % keys_ready
		_del_claim_btn.disabled = keys_ready <= 0
	if _del_dispatch_btn != null:
		_del_dispatch_btn.disabled = packed.is_empty()
	if _del_insure_btn != null:
		_del_insure_btn.text = "СТРАХОВКА ГРУЗА: ВКЛ (5 монет • защита)" if _del_insured else "СТРАХОВКА ГРУЗА: ВЫКЛ (5 монет)"

	# Rebuild crate cards with localized Russian resource names & live inventory counts
	if _del_crates_box != null:
		for ch in _del_crates_box.get_children():
			ch.queue_free()
		for cid in EndgameZone.DELIVERY_CRATES.keys():
			var cfg: Dictionary = EndgameZone.DELIVERY_CRATES[cid] as Dictionary
			var cost: Dictionary = cfg["cost"] as Dictionary
			var can_pack := true
			var cost_bb: Array[String] = []
			for rk in cost.keys():
				var rk_s := str(rk)
				var need := int(cost[rk])
				var have := _inv.count_item(rk_s) if _inv != null else 0
				if have < need:
					can_pack = false
				var rname := str(ConfigDB.get_item(rk_s).get("name", rk_s))
				var hex := "#6EE8A0" if have >= need else "#F27462"
				cost_bb.append("[color=%s]%s %d/%d[/color]" % [hex, rname, have, need])

			var row := PanelContainer.new()
			row.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.13, 0.92), Color(0.28, 0.44, 0.40, 0.85) if can_pack else Color(0.26, 0.30, 0.28, 0.82), 1, 2))
			_del_crates_box.add_child(row)
			var cmg := MarginContainer.new()
			cmg.add_theme_constant_override("margin_left", 10); cmg.add_theme_constant_override("margin_right", 10)
			cmg.add_theme_constant_override("margin_top", 7); cmg.add_theme_constant_override("margin_bottom", 7)
			row.add_child(cmg)
			var hb := HBoxContainer.new()
			hb.add_theme_constant_override("separation", 10)
			cmg.add_child(hb)

			var ic_box := PanelContainer.new()
			ic_box.custom_minimum_size = Vector2(54, 54)
			ic_box.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.92), Color(0.28, 0.34, 0.32, 0.85), 1, 2))
			hb.add_child(ic_box)
			var ic_mg := MarginContainer.new()
			ic_mg.add_theme_constant_override("margin_left", 6); ic_mg.add_theme_constant_override("margin_right", 6)
			ic_mg.add_theme_constant_override("margin_top", 6); ic_mg.add_theme_constant_override("margin_bottom", 6)
			ic_box.add_child(ic_mg)
			var ic := TextureRect.new()
			ic.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			ic.size_flags_vertical = Control.SIZE_EXPAND_FILL
			if str(cid) == "delivery_box_wood":
				if not UiSpriteHelper.apply_sprite(ic, "furniture_chest_4"):
					UiSpriteHelper.apply_item_icon(ic, "wood_log")
			elif str(cid) == "delivery_box_med":
				UiSpriteHelper.apply_item_icon(ic, "medkit")
			else:
				if not UiSpriteHelper.apply_sprite(ic, "sunken_box"):
					UiSpriteHelper.apply_item_icon(ic, "ak47")
			ic_mg.add_child(ic)

			var info := VBoxContainer.new()
			info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			info.alignment = BoxContainer.ALIGNMENT_CENTER
			info.add_theme_constant_override("separation", 3)
			hb.add_child(info)
			var nl := Label.new()
			nl.text = "%s (+%d реп.)" % [str(cfg["name"]), int(cfg["rep_xp"])]
			nl.add_theme_font_size_override("font_size", 15)
			nl.add_theme_color_override("font_color", Color.WHITE)
			if UiSpriteHelper.font_bold() != null:
				nl.add_theme_font_override("font", UiSpriteHelper.font_bold())
			info.add_child(nl)
			var cl := RichTextLabel.new()
			cl.bbcode_enabled = true
			cl.fit_content = true
			cl.scroll_active = false
			cl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			cl.text = "[color=#C8D2CE]Нужно: [/color]" + ", ".join(cost_bb)
			cl.add_theme_font_size_override("normal_font_size", 12)
			if UiSpriteHelper.font_regular() != null:
				cl.add_theme_font_override("normal_font", UiSpriteHelper.font_regular())
			info.add_child(cl)

			var cid_s := str(cid)
			hb.add_child(_make_btn("УПАКОВАТЬ", Vector2(118, 40), can_pack, func() -> void:
				var res := EndgameZone.pack_delivery_crate(cid_s, _inv)
				if not bool(res.get("ok", false)):
					EventBus.toast_requested.emit(str(res.get("reason", "")))
				refresh_port_delivery()
			, can_pack))

	for rid in _del_route_btns.keys():
		var rb := _del_route_btns[rid] as Button
		var sel := (str(rid) == _del_selected_route)
		rb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.11, 0.40, 0.38, 0.96) if sel else Color(0.14, 0.18, 0.17, 0.92),
			Color(0.32, 0.90, 0.84, 1.0) if sel else Color(0.32, 0.38, 0.36, 0.82),
			2 if sel else 1, 2
		))
	if _del_log_lbl != null:
		var last_log := str(EndgameZone.state.get("port_last_delivery_log", ""))
		_del_log_lbl.text = last_log if not last_log.is_empty() else "Упакуйте ящики из ресурсов и отправьте груз, чтобы повысить репутацию порта и получить Ключи крана."


# ==============================================================================
# (b) 1-TO-1 REAL APK LaboratoryTerminalPerksDialog (GENESIS LAB & BIOREACTOR)
# ==============================================================================
func _build_lab_terminal_panel() -> void:
	_lab_built = UnityUiBuilder.build_from_pack(
		LAB_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _lab_built != null and _lab_built.root != null:
		_lab_root = _lab_built.root
		_lab_root.name = "GenesisLabTerminalPanel"
		_lab_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		UnityUiBuilder.activate_dialog(_lab_root)
		add_child(_lab_root)
		var rn := _lab_built.find_first("Root")
		if rn != null:
			rn.visible = true
			rn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		var bgn := _lab_built.find_first("BG")
		if bgn != null:
			bgn.visible = true
			bgn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		for hide_nm in ["ButtonClose", "ContentContainer", "Threat_window", "ConfirmDialog"]:
			var hn := _lab_built.find_first(hide_nm)
			if hn != null:
				hn.visible = false
	else:
		_lab_root = Control.new()
		_lab_root.name = "GenesisLabTerminalPanel"
		_lab_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		add_child(_lab_root)
		_lab_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_lab_root.visible = false

	# Genesis Lab Terminal Console Frame over real APK LaboratoryTerminalPerksDialog backdrop
	var frame := PanelContainer.new()
	frame.anchor_left = 0.038; frame.anchor_right = 0.910
	frame.anchor_top = 0.042; frame.anchor_bottom = 0.955
	frame.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.10, 0.10, 0.90), Color(0.24, 0.64, 0.62, 0.88), 2, 2))
	_lab_root.add_child(frame)

	var pad := MarginContainer.new()
	pad.add_theme_constant_override("margin_left", 16); pad.add_theme_constant_override("margin_right", 16)
	pad.add_theme_constant_override("margin_top", 12); pad.add_theme_constant_override("margin_bottom", 12)
	frame.add_child(pad)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 10)
	pad.add_child(vbox)

	vbox.add_child(_make_header("Icon_GenesisLab", "Терминал Лаборатории «Генезис» и Биореактор"))

	# Bioreactor Charge Card
	var bio_card := PanelContainer.new()
	bio_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.13, 0.12, 0.92), Color(0.24, 0.50, 0.44, 0.85), 1, 2))
	vbox.add_child(bio_card)
	var bmg := MarginContainer.new()
	bmg.add_theme_constant_override("margin_left", 12); bmg.add_theme_constant_override("margin_right", 12)
	bmg.add_theme_constant_override("margin_top", 8); bmg.add_theme_constant_override("margin_bottom", 8)
	bio_card.add_child(bmg)

	var bio_box := VBoxContainer.new()
	bio_box.add_theme_constant_override("separation", 7)
	bmg.add_child(bio_box)
	_lab_bio_lbl = _make_section_label("Биореактор: 0% (Сектор A1 ≥ 40%, Сектор A2 ≥ 80%)")
	bio_box.add_child(_lab_bio_lbl)

	var bbg := ColorRect.new()
	bbg.custom_minimum_size = Vector2(0, 14)
	bbg.color = Color(0.05, 0.08, 0.07, 0.95)
	bio_box.add_child(bbg)
	_lab_bio_fill = ColorRect.new()
	_lab_bio_fill.color = Color(0.30, 0.88, 0.46, 1.0)
	_lab_bio_fill.anchor_left = 0.0; _lab_bio_fill.anchor_top = 0.0; _lab_bio_fill.anchor_bottom = 1.0
	_lab_bio_fill.anchor_right = 0.0
	bbg.add_child(_lab_bio_fill)
	for thr in [0.40, 0.80]:
		var tk := ColorRect.new()
		tk.anchor_left = thr; tk.anchor_right = thr; tk.anchor_top = 0.0; tk.anchor_bottom = 1.0
		tk.offset_left = -1; tk.offset_right = 1
		tk.color = Color(0.95, 0.95, 0.95, 0.65)
		bbg.add_child(tk)

	_lab_fuel_row = HBoxContainer.new()
	_lab_fuel_row.add_theme_constant_override("separation", 8)
	bio_box.add_child(_lab_fuel_row)

	# Two columns: Perks (Positive) vs Threats (Negative) with distinct APK thematic icons!
	var cols := HBoxContainer.new()
	cols.size_flags_vertical = Control.SIZE_EXPAND_FILL
	cols.add_theme_constant_override("separation", 14)
	vbox.add_child(cols)

	var pcol := VBoxContainer.new()
	pcol.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	pcol.add_theme_constant_override("separation", 7)
	cols.add_child(pcol)
	pcol.add_child(_make_section_label("1. ПОЗИТИВНЫЙ ПЕРК СЕКТОРА (ВЫБЕРИТЕ 1)"))
	var perk_icon_map := {
		"perk_agility": "Icon_Symbol_Speed_Attack",
		"perk_pass": "Icon_Unlock",
		"perk_jagged_wounds": "Icon_Skill_Sniper",
		"perk_new_rules": "Icon_Star",
		"perk_clean_slate": "Icon_Biohazard",
	}
	for pid in EndgameZone.LAB_PERKS.keys():
		var pcfg: Dictionary = EndgameZone.LAB_PERKS[pid] as Dictionary
		var pid_s := str(pid)
		var p_sp := str(perk_icon_map.get(pid_s, str(pcfg.get("icon_sprite", "Icon_Star"))))
		var pb := _make_lab_mod_card(str(pcfg["name"]), str(pcfg["desc"]), false, p_sp, func() -> void:
			_lab_selected_perk = pid_s
			refresh_lab_terminal()
		)
		pcol.add_child(pb)
		_lab_perk_btns[pid_s] = pb

	var tcol := VBoxContainer.new()
	tcol.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	tcol.add_theme_constant_override("separation", 7)
	cols.add_child(tcol)
	var tl_hdr := _make_section_label("2. НЕГАТИВНАЯ УГРОЗА СЕКТОРА (ВЫБЕРИТЕ 1)")
	tl_hdr.add_theme_color_override("font_color", Color(0.96, 0.62, 0.56))
	tcol.add_child(tl_hdr)
	var threat_icon_map := {
		"threat_iron_skin": "Icon_Health",
		"threat_bloodlust": "Icon_Symbol_Damage",
		"threat_thorns": "Icon_Symbol_Armor",
		"threat_explosive": "Icon_Skill_Grenade",
		"threat_boss_enrage": "Icon_Threat_Boss_Damage_And_Hp",
	}
	for tid in EndgameZone.LAB_THREATS.keys():
		var tcfg: Dictionary = EndgameZone.LAB_THREATS[tid] as Dictionary
		var tid_s := str(tid)
		var t_sp := str(threat_icon_map.get(tid_s, str(tcfg.get("icon_sprite", "Icon_Radiation"))))
		var tb := _make_lab_mod_card(str(tcfg["name"]), str(tcfg["desc"]), true, t_sp, func() -> void:
			_lab_selected_threat = tid_s
			refresh_lab_terminal()
		)
		tcol.add_child(tb)
		_lab_threat_btns[tid_s] = tb

	# Bottom Actions: Apply Modifiers (Primary) & Enter Sector A1 / A2
	var act_row := HBoxContainer.new()
	act_row.add_theme_constant_override("separation", 10)
	vbox.add_child(act_row)

	var apply_btn := _make_btn("ПРИМЕНИТЬ ПЕРК И УГРОЗУ", Vector2(0, 46), true, func() -> void:
		if _zone != null:
			_zone.select_lab_modifiers(_lab_selected_perk, _lab_selected_threat)
		else:
			EndgameZone.state["lab_selected_perk"] = _lab_selected_perk
			EndgameZone.state["lab_selected_threat"] = _lab_selected_threat
		refresh_lab_terminal()
	)
	apply_btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	act_row.add_child(apply_btn)

	_lab_enter_a1_btn = _make_btn("СЕКТОР A1 (НЕКРО-ГИБРИД)", Vector2(0, 46), true, func() -> void:
		_enter_sector_from_ui("A1")
	)
	_lab_enter_a1_btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	act_row.add_child(_lab_enter_a1_btn)

	_lab_enter_a2_btn = _make_btn("СЕКТОР A2 (КАРРИОН MK VII)", Vector2(0, 46), true, func() -> void:
		_enter_sector_from_ui("A2")
	)
	_lab_enter_a2_btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	act_row.add_child(_lab_enter_a2_btn)

	_lab_status_lbl = Label.new()
	_lab_status_lbl.add_theme_font_size_override("font_size", 13)
	_lab_status_lbl.add_theme_color_override("font_color", Color(0.82, 0.94, 0.88))
	vbox.add_child(_lab_status_lbl)

	_lab_root.add_child(LootDialogView.make_close_strip(close_all))


func _make_lab_mod_card(title_txt: String, desc_txt: String, is_threat: bool, icon_sprite: String, cb: Callable) -> Button:
	var btn := Button.new()
	btn.text = ""
	btn.custom_minimum_size = Vector2(0, 62)
	btn.pressed.connect(cb)
	var mg := MarginContainer.new()
	mg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
	mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
	mg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	btn.add_child(mg)
	var hb := HBoxContainer.new()
	hb.add_theme_constant_override("separation", 10)
	hb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	mg.add_child(hb)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(28, 28)
	ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if not UiSpriteHelper.apply_sprite(ic, icon_sprite):
		UiSpriteHelper.apply_sprite(ic, "Icon_Radiation" if is_threat else "Icon_Star")
	ic.modulate = Color(0.98, 0.42, 0.36) if is_threat else Color(0.38, 0.96, 0.78)
	hb.add_child(ic)
	var vb := VBoxContainer.new()
	vb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	vb.alignment = BoxContainer.ALIGNMENT_CENTER
	vb.add_theme_constant_override("separation", 2)
	vb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hb.add_child(vb)
	var tl := Label.new()
	tl.text = title_txt
	tl.add_theme_font_size_override("font_size", 15)
	tl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		tl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	tl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(tl)
	var dl := Label.new()
	dl.text = desc_txt
	dl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	dl.add_theme_font_size_override("font_size", 12)
	dl.add_theme_color_override("font_color", Color(0.78, 0.86, 0.84))
	dl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(dl)
	return btn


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
		_lab_bio_lbl.text = "Биореактор: %d%%   •   Сектор A1 (≥40%%): %s   •   Сектор A2 (≥80%%): %s" % [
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
			Color(0.11, 0.36, 0.30, 0.96) if sel else Color(0.11, 0.15, 0.14, 0.92),
			Color(0.32, 0.94, 0.72, 1.0) if sel else Color(0.28, 0.36, 0.34, 0.82),
			2 if sel else 1, 2
		))
		pb.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(
			Color(0.14, 0.42, 0.36, 0.98), Color(0.42, 0.98, 0.80, 1.0), 2, 2
		))
	for tid in _lab_threat_btns.keys():
		var tb := _lab_threat_btns[tid] as Button
		var sel := (str(tid) == _lab_selected_threat)
		tb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.36, 0.13, 0.14, 0.96) if sel else Color(0.15, 0.12, 0.12, 0.92),
			Color(0.96, 0.38, 0.34, 1.0) if sel else Color(0.38, 0.28, 0.28, 0.82),
			2 if sel else 1, 2
		))
		tb.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(
			Color(0.44, 0.16, 0.17, 0.98), Color(1.0, 0.48, 0.44, 1.0), 2, 2
		))
	if _lab_fuel_row != null:
		for ch in _lab_fuel_row.get_children():
			ch.queue_free()
		for fid in ["spore_sample", "seaweed", "berries", "wood_log"]:
			var fval := int(EndgameZone.BIOREACTOR_FUEL_VALUES[fid])
			var fname := str(EndgameZone.NEW_ITEMS_SNIPPET.get(fid, {}).get("name", fid))
			if fid == "berries": fname = "Ягоды"
			elif fid == "wood_log": fname = "Дерево"
			var cnt := _inv.count_item(str(fid)) if _inv != null else 0
			var fid_s := str(fid)
			var fbtn := _make_btn("%s (%d) +%d%%" % [fname, cnt, fval], Vector2(0, 36), cnt > 0, func() -> void:
				var res := EndgameZone.fuel_bioreactor(_inv, fid_s, 1)
				if not bool(res.get("ok", false)):
					EventBus.toast_requested.emit(str(res.get("reason", "")))
				refresh_lab_terminal()
			, cnt > 0)
			fbtn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			_lab_fuel_row.add_child(fbtn)
	if _lab_status_lbl != null:
		var pname := str(EndgameZone.LAB_PERKS.get(_lab_selected_perk, {}).get("name", _lab_selected_perk))
		var tname := str(EndgameZone.LAB_THREATS.get(_lab_selected_threat, {}).get("name", _lab_selected_threat))
		var raw_sec := str(EndgameZone.state.get("lab_active_sector", "lobby")).to_lower()
		var sec_ru := "ЛОББИ" if raw_sec == "lobby" else ("СЕКТОР " + raw_sec.to_upper())
		_lab_status_lbl.text = "Выбрано: Перк «%s»   •   Угроза «%s»   •   Текущий сектор: %s" % [pname, tname, sec_ru]
