class_name BunkerCouponView
extends Control
## 1-to-1 Bunker Alfa Coupon Terminal bound to APK 85f3a04ccc107ecf89fdfc6deeadf50f/BunkerPanel
## mounted in authentic LDOE split-screen (Inventory left + BunkerPanel right) with exact coupon deduction info.

signal redeem_confirmed(tier_id: String)
signal closed()

const PANEL_PREFAB: String = "85f3a04ccc107ecf89fdfc6deeadf50f/BunkerPanel"

var _panel_root: Control = null
var _inv_grid: GridContainer = null
var _title_lbl: Label = null
var _granted_lbl: Label = null
var _denied_lbl: Label = null
var _cell_icon: TextureRect = null
var _cell_cnt_lbl: Label = null
var _deduct_lbl: Label = null
var _open_btn: BaseButton = null
var _lights: Array[Control] = []

var _tier_id: String = "green"
var _inv_ref: InventoryComp = null


func _ready() -> void:
	name = "BunkerCouponView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false

	# Warm olive-slate LDOE dialog backdrop (1-to-1 with live APK 1.55.2 Inventory/Loot dialogs!)
	add_child(LootDialogView.make_ldoe_dialog_backdrop())

	# Left half: Player Inventory summary grid
	var left_wrap := VBoxContainer.new()
	left_wrap.anchor_left = 0.04; left_wrap.anchor_right = 0.455
	left_wrap.anchor_top = 0.06; left_wrap.anchor_bottom = 0.92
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
	_inv_grid = GridContainer.new()
	_inv_grid.columns = 5
	_inv_grid.add_theme_constant_override("h_separation", 6)
	_inv_grid.add_theme_constant_override("v_separation", 6)
	left_wrap.add_child(_inv_grid)

	# Right half: Clean structured LDOE Coupon Terminal Panel
	var right_wrap := PanelContainer.new()
	right_wrap.anchor_left = 0.485; right_wrap.anchor_right = 0.905
	right_wrap.anchor_top = 0.08; right_wrap.anchor_bottom = 0.90
	right_wrap.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.13, 0.62), Color(0.28, 0.38, 0.36, 0.72), 1, 2))
	add_child(right_wrap)

	var rv := VBoxContainer.new()
	rv.add_theme_constant_override("separation", 18)
	rv.alignment = BoxContainer.ALIGNMENT_CENTER
	right_wrap.add_child(rv)

	_title_lbl = Label.new()
	_title_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_title_lbl.add_theme_font_size_override("font_size", 24)
	_title_lbl.add_theme_color_override("font_color", Color(0.88, 0.96, 0.92))
	if UiSpriteHelper.font_bold() != null:
		_title_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	rv.add_child(_title_lbl)

	# 3 Terminal Status LEDs
	var led_row := HBoxContainer.new()
	led_row.alignment = BoxContainer.ALIGNMENT_CENTER
	led_row.add_theme_constant_override("separation", 14)
	rv.add_child(led_row)
	for _i in range(3):
		var led := Panel.new()
		led.custom_minimum_size = Vector2(22, 22)
		led.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.32, 0.96, 0.42), Color(0.1, 0.15, 0.12), 2, 11))
		led_row.add_child(led)
		_lights.append(led)

	_granted_lbl = Label.new()
	_granted_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_granted_lbl.add_theme_font_size_override("font_size", 22)
	_granted_lbl.add_theme_color_override("font_color", Color(0.36, 0.95, 0.45))
	if UiSpriteHelper.font_bold() != null:
		_granted_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	rv.add_child(_granted_lbl)

	_denied_lbl = Label.new()
	_denied_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_denied_lbl.add_theme_font_size_override("font_size", 22)
	_denied_lbl.add_theme_color_override("font_color", Color(0.96, 0.32, 0.28))
	if UiSpriteHelper.font_bold() != null:
		_denied_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	rv.add_child(_denied_lbl)

	# Centered Coupon Slot Cell
	var slot_center := CenterContainer.new()
	rv.add_child(slot_center)
	var cell_box := PanelContainer.new()
	cell_box.custom_minimum_size = Vector2(118, 118)
	cell_box.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.15, 0.18, 0.17, 0.96), Color(0.32, 0.85, 0.72, 0.95), 2, 6))
	slot_center.add_child(cell_box)
	var cb_in := VBoxContainer.new()
	cb_in.alignment = BoxContainer.ALIGNMENT_CENTER
	cell_box.add_child(cb_in)
	_cell_icon = TextureRect.new()
	_cell_icon.custom_minimum_size = Vector2(76, 76)
	cb_in.add_child(_cell_icon)
	_cell_cnt_lbl = Label.new()
	_cell_cnt_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_cell_cnt_lbl.add_theme_font_size_override("font_size", 22)
	if UiSpriteHelper.font_bold() != null:
		_cell_cnt_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	cb_in.add_child(_cell_cnt_lbl)

	_deduct_lbl = Label.new()
	_deduct_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_deduct_lbl.add_theme_font_size_override("font_size", 18)
	_deduct_lbl.add_theme_color_override("font_color", Color(0.98, 0.86, 0.42))
	if UiSpriteHelper.font_bold() != null:
		_deduct_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	rv.add_child(_deduct_lbl)

	var btn_center := CenterContainer.new()
	rv.add_child(btn_center)
	var ob := Button.new()
	ob.text = "ОТКРЫТЬ"
	ob.custom_minimum_size = Vector2(220, 56)
	ob.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.84, 0.56, 0.14), Color(1.0, 0.82, 0.36), 2, 6))
	ob.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.92, 0.64, 0.18), Color(1.0, 0.88, 0.45), 2, 6))
	ob.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.24, 0.26, 0.25), Color(0.38, 0.40, 0.39), 1, 6))
	ob.add_theme_font_size_override("font_size", 22)
	ob.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		ob.add_theme_font_override("font", UiSpriteHelper.font_bold())
	ob.pressed.connect(func() -> void:
		var tid := _tier_id
		close_dialog()
		redeem_confirmed.emit(tid)
	)
	btn_center.add_child(ob)
	_open_btn = ob

	# Far-right vertical Close strip with rotated -90° "ЗАКРЫТЬ" (1-to-1 with live APK 1.55.2!)
	add_child(LootDialogView.make_close_strip(close_dialog))


func _wire_apk_panel() -> void:
	var hdr := _find_node(_panel_root, "Header")
	if hdr != null:
		_title_lbl = _find_label(hdr)
	_granted_lbl = _find_node(_panel_root, "LabelGranted") as Label
	_denied_lbl = _find_node(_panel_root, "LabelDenied") as Label
	var cell := _find_node(_panel_root, "Cell")
	if cell != null:
		_cell_icon = TextureRect.new()
		_cell_icon.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		_cell_icon.offset_left = 10; _cell_icon.offset_top = 10; _cell_icon.offset_right = -10; _cell_icon.offset_bottom = -22
		_cell_icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
		cell.add_child(_cell_icon)
		_cell_cnt_lbl = _find_label(cell)
		if _cell_cnt_lbl != null:
			_cell_cnt_lbl.add_theme_font_size_override("font_size", 22)
	var lp := _find_node(_panel_root, "LightsPanel")
	if lp != null:
		for ch in lp.get_children():
			if ch is Control:
				_lights.append(ch as Control)

	_open_btn = _find_node(_panel_root, "ButtonOpen") as BaseButton
	if _open_btn != null:
		_open_btn.pressed.connect(func() -> void:
			var tid := _tier_id
			close_dialog()
			redeem_confirmed.emit(tid)
		)

	_deduct_lbl = Label.new()
	_deduct_lbl.anchor_left = 0.08; _deduct_lbl.anchor_right = 0.92
	_deduct_lbl.anchor_top = 0.66; _deduct_lbl.anchor_bottom = 0.74
	_deduct_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_deduct_lbl.add_theme_font_size_override("font_size", 17)
	_deduct_lbl.add_theme_color_override("font_color", Color(0.96, 0.86, 0.45))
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
	if _cell_icon != null:
		UiSpriteHelper.apply_item_icon(_cell_icon, cid)
	if _cell_cnt_lbl != null:
		_cell_cnt_lbl.text = "%d / %d" % [have, cost]
		_cell_cnt_lbl.add_theme_color_override("font_color", Color(0.45, 0.96, 0.55) if ok else Color(0.98, 0.36, 0.32))
	if _deduct_lbl != null:
		var cname := str(ConfigDB.get_item(cid).get("name", "талон"))
		_deduct_lbl.text = "Списание при выдаче: -%d «%s»" % [cost, cname]
	for li in _lights:
		(li as Panel).add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.32, 0.96, 0.42) if ok else Color(0.92, 0.24, 0.20), Color(0.1, 0.15, 0.12), 2, 11))
	if _open_btn != null:
		_open_btn.disabled = not ok

	for ch in _inv_grid.get_children():
		ch.queue_free()
	if _inv_ref != null:
		for i in range(_inv_ref.get_capacity()):
			var slot := _inv_ref.get_slot(i)
			var is_hl := str(slot.get("item_id", "")) == cid
			_inv_grid.add_child(UiSpriteHelper.make_item_slot_visual(slot, Vector2(64, 64), is_hl))


func _find_node(root: Node, target: String) -> Control:
	if root.name == target and root is Control:
		return root as Control
	for ch in root.get_children():
		var hit := _find_node(ch, target)
		if hit != null:
			return hit
	return null


func _find_label(root: Node) -> Label:
	if root is Label:
		return root as Label
	for ch in root.get_children():
		var hit := _find_label(ch)
		if hit != null:
			return hit
	return null
