class_name BunkerCouponView
extends Control
## 1-to-1 Bunker Alfa Coupon Terminal bound directly to APK 85f3a04ccc107ecf89fdfc6deeadf50f/BunkerPanel
## mounted in authentic LDOE split-screen (Inventory left + real APK BunkerPanel right).

signal redeem_confirmed(tier_id: String)
signal closed()

const PANEL_PREFAB: String = "85f3a04ccc107ecf89fdfc6deeadf50f/BunkerPanel"

var _built: UnityUiBuilder.BuiltUi = null
var _panel_root: Control = null
var _inv_grid: GridContainer = null
var _title_lbl: Label = null
var _granted_lbl: Label = null
var _denied_lbl: Label = null
var _cell_icon: TextureRect = null
var _cell_cnt_lbl: Label = null
var _cell_hl: Control = null
var _deduct_lbl: Label = null
var _open_btn: BaseButton = null
var _open_btn_ctrl: Control = null
var _lights: Array[Control] = []

var _tier_id: String = "green"
var _inv_ref: InventoryComp = null


func _ready() -> void:
	name = "BunkerCouponView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false

	# Warm olive-slate LDOE dialog backdrop (1-to-1 with live APK 1.55.2!)
	add_child(LootDialogView.make_ldoe_dialog_backdrop())

	# Left half: Player Inventory summary grid (exact 368px width matching 5x68 grid — ZERO header overhang!)
	var left_wrap := VBoxContainer.new()
	left_wrap.anchor_left = 0.04; left_wrap.anchor_right = 0.04
	left_wrap.offset_left = 0.0; left_wrap.offset_right = 364.0
	left_wrap.anchor_top = 0.05; left_wrap.anchor_bottom = 0.94
	left_wrap.add_theme_constant_override("separation", 10)
	add_child(left_wrap)

	var lhdr_row := HBoxContainer.new()
	lhdr_row.add_theme_constant_override("separation", 10)
	left_wrap.add_child(lhdr_row)
	var bag_ic := TextureRect.new()
	bag_ic.custom_minimum_size = Vector2(30, 30)
	bag_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(bag_ic, "Icon_inventory")
	lhdr_row.add_child(bag_ic)
	var lhdr_bg := PanelContainer.new()
	lhdr_bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	lhdr_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.92), Color(0.26, 0.70, 0.68, 0.82), 1, 0))
	lhdr_row.add_child(lhdr_bg)
	var lpad := MarginContainer.new()
	lpad.add_theme_constant_override("margin_left", 12); lpad.add_theme_constant_override("margin_top", 5); lpad.add_theme_constant_override("margin_bottom", 5)
	lhdr_bg.add_child(lpad)
	var lhdr := Label.new()
	lhdr.text = AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь").to_upper()
	lhdr.add_theme_font_size_override("font_size", 21)
	lhdr.add_theme_color_override("font_color", Color(0.96, 0.98, 0.96))
	if UiSpriteHelper.font_bold() != null:
		lhdr.add_theme_font_override("font", UiSpriteHelper.font_bold())
	lpad.add_child(lhdr)

	var inv_scroll := ScrollContainer.new()
	inv_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	left_wrap.add_child(inv_scroll)
	_inv_grid = GridContainer.new()
	_inv_grid.columns = 5
	_inv_grid.add_theme_constant_override("h_separation", 6)
	_inv_grid.add_theme_constant_override("v_separation", 6)
	inv_scroll.add_child(_inv_grid)

	# Right half: REAL APK 85f3a04ccc107ecf89fdfc6deeadf50f/BunkerPanel (580x750 native at 1334x750!)
	var right_host := Control.new()
	right_host.name = "BunkerPanelHost"
	right_host.anchor_left = 0.475; right_host.anchor_right = 0.915
	right_host.anchor_top = 0.0; right_host.anchor_bottom = 1.0
	add_child(right_host)

	_built = UnityUiBuilder.build_from_pack(
		PANEL_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _built != null and _built.root != null:
		_panel_root = _built.root
		_panel_root.visible = true
		_panel_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		right_host.add_child(_panel_root)
		_wire_apk_panel()

	# Far-right vertical Close strip with rotated -90° "ЗАКРЫТЬ"
	add_child(LootDialogView.make_close_strip(close_dialog))


func _wire_apk_panel() -> void:
	# Re-anchor TitlePanel, ContentPanel & ButtonOpen cleanly inside right_host (eliminating Unity apos=[890,-375] vertical drop!)
	var tp := _built.find_first("TitlePanel")
	if tp != null:
		tp.anchor_left = 0.02; tp.anchor_right = 0.98
		tp.anchor_top = 0.05; tp.anchor_bottom = 0.05
		tp.offset_left = 0.0; tp.offset_right = 0.0
		tp.offset_top = 0.0; tp.offset_bottom = 48.0
		var cont := tp.get_node_or_null("Container") as Control
		if cont != null:
			cont.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		var tic := UnityUiBuilder.find_node(tp, "Icon")
		if tic != null:
			tic.anchor_left = 0.0; tic.anchor_right = 0.0; tic.anchor_top = 0.5; tic.anchor_bottom = 0.5
			tic.offset_left = 0.0; tic.offset_right = 38.0; tic.offset_top = -19.0; tic.offset_bottom = 19.0
		var hdr := UnityUiBuilder.find_node(tp, "Header")
		if hdr != null:
			hdr.anchor_left = 0.0; hdr.anchor_right = 1.0; hdr.anchor_top = 0.0; hdr.anchor_bottom = 1.0
			hdr.offset_left = 48.0; hdr.offset_right = 0.0; hdr.offset_top = 4.0; hdr.offset_bottom = -4.0
			_title_lbl = UnityUiBuilder.find_label(hdr)
			if _title_lbl != null:
				_title_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_title_lbl.offset_left = 12.0; _title_lbl.offset_right = -10.0
				_title_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
				_title_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_title_lbl.add_theme_font_size_override("font_size", 20)
				_title_lbl.add_theme_color_override("font_color", Color.WHITE)

	var cp := _built.find_first("ContentPanel")
	if cp != null:
		cp.anchor_left = 0.02; cp.anchor_right = 0.98
		cp.anchor_top = 0.14; cp.anchor_bottom = 0.77
		cp.offset_left = 0.0; cp.offset_right = 0.0; cp.offset_top = 0.0; cp.offset_bottom = 0.0
		for hide_c in ["ProgressBar", "GradientBg", "LabelNotify", "Tip", "BottomLine"]:
			var hc := UnityUiBuilder.find_node(cp, hide_c)
			if hc != null:
				hc.visible = false

	_granted_lbl = _built.find_first("LabelGranted") as Label
	_denied_lbl = _built.find_first("LabelDenied") as Label
	for st_lbl in [_granted_lbl, _denied_lbl]:
		if st_lbl != null:
			st_lbl.anchor_left = 0.04; st_lbl.anchor_right = 0.96
			st_lbl.anchor_top = 0.06; st_lbl.anchor_bottom = 0.18
			st_lbl.offset_left = 0.0; st_lbl.offset_right = 0.0; st_lbl.offset_top = 0.0; st_lbl.offset_bottom = 0.0
			st_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			st_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER

	var lp := _built.find_first("LightsPanel")
	if lp != null:
		lp.anchor_left = 0.5; lp.anchor_right = 0.5
		lp.anchor_top = 0.24; lp.anchor_bottom = 0.30
		lp.offset_left = -80.0; lp.offset_right = 80.0; lp.offset_top = 0.0; lp.offset_bottom = 0.0
		for ch in lp.get_children():
			if ch is Control:
				_lights.append(ch as Control)

	var cell := _built.find_first("Cell")
	if cell != null:
		cell.anchor_left = 0.5; cell.anchor_right = 0.5
		cell.anchor_top = 0.42; cell.anchor_bottom = 0.42
		cell.offset_left = -64.0; cell.offset_right = 64.0; cell.offset_top = 0.0; cell.offset_bottom = 128.0
		# Fix opaque white sprite behind green ticket: darken cell background cleanly!
		cell.self_modulate = Color(0.11, 0.14, 0.13, 0.95)
		_cell_hl = UnityUiBuilder.find_node(cell, "Highlight")
		var old_ic := UnityUiBuilder.find_node(cell, "Icon")
		if old_ic != null:
			old_ic.visible = false
		_cell_icon = TextureRect.new()
		_cell_icon.name = "CleanCouponIcon"
		_cell_icon.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		_cell_icon.offset_left = 14; _cell_icon.offset_top = 12; _cell_icon.offset_right = -14; _cell_icon.offset_bottom = -32
		_cell_icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
		cell.add_child(_cell_icon)
		_cell_cnt_lbl = UnityUiBuilder.find_node(cell, "Text") as Label
		if _cell_cnt_lbl != null:
			_cell_cnt_lbl.anchor_left = 0.0; _cell_cnt_lbl.anchor_right = 1.0
			_cell_cnt_lbl.anchor_top = 1.0; _cell_cnt_lbl.anchor_bottom = 1.0
			_cell_cnt_lbl.offset_left = 4.0; _cell_cnt_lbl.offset_right = -4.0
			_cell_cnt_lbl.offset_top = -34.0; _cell_cnt_lbl.offset_bottom = -8.0
			_cell_cnt_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			_cell_cnt_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			_cell_cnt_lbl.add_theme_font_size_override("font_size", 19)
			_cell_cnt_lbl.add_theme_color_override("font_outline_color", Color.BLACK)
			_cell_cnt_lbl.add_theme_constant_override("outline_size", 3)
			if UiSpriteHelper.font_bold() != null:
				_cell_cnt_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())

	_open_btn_ctrl = _built.find_first("ButtonOpen")
	_open_btn = UnityUiBuilder.get_button(_open_btn_ctrl)
	if _open_btn_ctrl != null:
		_open_btn_ctrl.anchor_left = 0.20; _open_btn_ctrl.anchor_right = 0.80
		_open_btn_ctrl.anchor_top = 0.86; _open_btn_ctrl.anchor_bottom = 0.945
		_open_btn_ctrl.offset_left = 0.0; _open_btn_ctrl.offset_right = 0.0; _open_btn_ctrl.offset_top = 0.0; _open_btn_ctrl.offset_bottom = 0.0
		var olbl := UnityUiBuilder.find_label(_open_btn_ctrl)
		if olbl != null:
			olbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			olbl.text = "ОТКРЫТЬ"
			olbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			olbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			olbl.add_theme_font_size_override("font_size", 21)
			olbl.add_theme_color_override("font_color", Color.WHITE)
			if UiSpriteHelper.font_bold() != null:
				olbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	if _open_btn != null:
		_open_btn.pressed.connect(func() -> void:
			var tid := _tier_id
			close_dialog()
			redeem_confirmed.emit(tid)
		)

	_deduct_lbl = Label.new()
	_deduct_lbl.anchor_left = 0.04; _deduct_lbl.anchor_right = 0.96
	_deduct_lbl.anchor_top = 0.79; _deduct_lbl.anchor_bottom = 0.845
	_deduct_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_deduct_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_deduct_lbl.add_theme_font_size_override("font_size", 16)
	_deduct_lbl.add_theme_color_override("font_color", Color(0.98, 0.88, 0.52))
	_deduct_lbl.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
	_deduct_lbl.add_theme_constant_override("outline_size", 2)
	if UiSpriteHelper.font_bold() != null:
		_deduct_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_panel_root.add_child(_deduct_lbl)


func open_for_tier(tier_id: String, inv: InventoryComp) -> void:
	_tier_id = tier_id
	_inv_ref = inv
	visible = true
	InputHub.set_gameplay_blocked(true)
	_refresh()


func close_dialog() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	closed.emit()


func _refresh() -> void:
	var cfg := BunkerConveyors.TIERS[0]
	for t in BunkerConveyors.TIERS:
		if str(t["id"]) == _tier_id:
			cfg = t
			break
	var cid := str(cfg["coupon"])
	var cost := int(cfg["cost"])
	var have := _inv_ref.count_item(cid) if _inv_ref != null else 0
	var already := WorldState.bunker_opened_conveyors.has(_tier_id)
	var ok := (have >= cost) and not already

	if _title_lbl != null:
		_title_lbl.text = str(cfg["name"]).to_upper()
	if _granted_lbl != null:
		_granted_lbl.visible = ok
		_granted_lbl.text = "ДОСТУП РАЗРЕШЁН"
	if _denied_lbl != null:
		_denied_lbl.visible = not ok
		_denied_lbl.text = "ЯЩИК УЖЕ ВЫДАН" if already else "ДОСТУП ЗАПРЕЩЁН"
	if _cell_hl != null:
		_cell_hl.visible = ok
	if _cell_icon != null:
		UiSpriteHelper.apply_item_icon(_cell_icon, cid)
	if _cell_cnt_lbl != null:
		_cell_cnt_lbl.text = "%d / %d" % [have, cost]
		_cell_cnt_lbl.add_theme_color_override("font_color", Color(0.45, 0.96, 0.55) if ok else Color(0.98, 0.36, 0.32))
	if _deduct_lbl != null:
		var cname := str(ConfigDB.get_item(cid).get("name", "талон"))
		_deduct_lbl.text = "Требуется: %d × %s" % [cost, cname]
	for li in _lights:
		li.self_modulate = Color(0.24, 1.0, 0.40, 1.0) if ok else Color(1.0, 0.24, 0.20, 1.0)
		li.modulate = Color(1.35, 1.35, 1.35, 1.0)
	if _open_btn != null:
		_open_btn.disabled = not ok
	if _open_btn_ctrl != null:
		_open_btn_ctrl.modulate = Color.WHITE if ok else Color(0.72, 0.72, 0.72, 0.78)

	for ch in _inv_grid.get_children():
		ch.queue_free()
	if _inv_ref != null:
		var cap := _inv_ref.get_capacity()
		for i in range(maxi(25, cap)):
			var locked := i >= cap
			var slot := {} if locked else _inv_ref.get_slot(i)
			var is_hl := (not locked) and str(slot.get("item_id", "")) == cid
			var cell_v := UiSpriteHelper.make_item_slot_visual(slot, Vector2(68, 68), is_hl)
			if locked:
				cell_v.modulate = Color(0.55, 0.58, 0.54, 0.42)
			_inv_grid.add_child(cell_v)
