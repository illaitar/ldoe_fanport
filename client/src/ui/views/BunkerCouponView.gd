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

	# Left half: Player Inventory summary grid
	var left_wrap := VBoxContainer.new()
	left_wrap.anchor_left = 0.04; left_wrap.anchor_right = 0.455
	left_wrap.anchor_top = 0.05; left_wrap.anchor_bottom = 0.94
	left_wrap.add_theme_constant_override("separation", 10)
	add_child(left_wrap)

	var lhdr_row := HBoxContainer.new()
	lhdr_row.add_theme_constant_override("separation", 10)
	left_wrap.add_child(lhdr_row)
	var bag_ic := TextureRect.new()
	bag_ic.custom_minimum_size = Vector2(28, 28)
	UiSpriteHelper.apply_sprite(bag_ic, "Icon_inventory")
	lhdr_row.add_child(bag_ic)
	var lhdr := Label.new()
	lhdr.text = AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь").to_upper()
	lhdr.add_theme_font_size_override("font_size", 24)
	lhdr.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94))
	if UiSpriteHelper.font_regular() != null:
		lhdr.add_theme_font_override("font", UiSpriteHelper.font_regular())
	lhdr_row.add_child(lhdr)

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
		right_host.add_child(_panel_root)
		_wire_apk_panel()

	# Far-right vertical Close strip with rotated -90° "ЗАКРЫТЬ"
	add_child(LootDialogView.make_close_strip(close_dialog))


func _wire_apk_panel() -> void:
	var hdr := _built.find_first("Header")
	if hdr != null:
		hdr.offset_right += 140.0
		_title_lbl = UnityUiBuilder.find_label(hdr)
		if _title_lbl != null:
			_title_lbl.add_theme_font_size_override("font_size", 21)
	_granted_lbl = _built.find_first("LabelGranted") as Label
	_denied_lbl = _built.find_first("LabelDenied") as Label

	var cell := _built.find_first("Cell")
	if cell != null:
		_cell_hl = UnityUiBuilder.find_node(cell, "Highlight")
		var existing_ic := UnityUiBuilder.find_node(cell, "Icon")
		if existing_ic is TextureRect:
			_cell_icon = existing_ic as TextureRect
		else:
			_cell_icon = TextureRect.new()
			_cell_icon.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			_cell_icon.offset_left = 10; _cell_icon.offset_top = 10; _cell_icon.offset_right = -10; _cell_icon.offset_bottom = -20
			_cell_icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
			cell.add_child(_cell_icon)
		_cell_cnt_lbl = UnityUiBuilder.find_node(cell, "Text") as Label
		if _cell_cnt_lbl != null:
			_cell_cnt_lbl.add_theme_font_size_override("font_size", 20)
			_cell_cnt_lbl.add_theme_color_override("font_outline_color", Color.BLACK)
			_cell_cnt_lbl.add_theme_constant_override("outline_size", 3)
			if UiSpriteHelper.font_bold() != null:
				_cell_cnt_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())

	var lp := _built.find_first("LightsPanel")
	if lp != null:
		for ch in lp.get_children():
			if ch is Control:
				_lights.append(ch as Control)

	_open_btn_ctrl = _built.find_first("ButtonOpen")
	_open_btn = UnityUiBuilder.get_button(_open_btn_ctrl)
	if _open_btn_ctrl != null:
		var olbl := UnityUiBuilder.find_label(_open_btn_ctrl)
		if olbl != null:
			olbl.text = "ОТКРЫТЬ"
	if _open_btn != null:
		_open_btn.pressed.connect(func() -> void:
			var tid := _tier_id
			close_dialog()
			redeem_confirmed.emit(tid)
		)

	# Coupon deduction confirmation caption cleanly between ContentPanel and ButtonOpen (zero overlap!)
	_deduct_lbl = Label.new()
	_deduct_lbl.anchor_left = 0.04; _deduct_lbl.anchor_right = 0.96
	_deduct_lbl.anchor_top = 0.805; _deduct_lbl.anchor_bottom = 0.855
	_deduct_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_deduct_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_deduct_lbl.add_theme_font_size_override("font_size", 16)
	_deduct_lbl.add_theme_color_override("font_color", Color(0.98, 0.86, 0.44))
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
		_deduct_lbl.text = "Списание при выдаче: -%d «%s»" % [cost, cname]
	for li in _lights:
		li.self_modulate = Color(0.24, 1.0, 0.40, 1.0) if ok else Color(1.0, 0.24, 0.20, 1.0)
		li.modulate = Color(1.35, 1.35, 1.35, 1.0)
	if _open_btn != null:
		_open_btn.disabled = not ok
	if _open_btn_ctrl != null:
		_open_btn_ctrl.modulate = Color.WHITE if ok else Color(0.52, 0.52, 0.52, 0.72)

	for ch in _inv_grid.get_children():
		ch.queue_free()
	if _inv_ref != null:
		for i in range(_inv_ref.get_capacity()):
			var slot := _inv_ref.get_slot(i)
			var is_hl := str(slot.get("item_id", "")) == cid
			_inv_grid.add_child(UiSpriteHelper.make_item_slot_visual(slot, Vector2(68, 68), is_hl))
