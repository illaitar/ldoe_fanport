class_name LootDialogView
extends Control
## Exact 1-to-1 LDOE 1.55.2 Container / Zombie Corpse Split-Screen Loot Dialog
## matching live APK 13_apk_loot_open.png with contextual in-container full-inventory
## and full-container feedback (never hidden by gameplay-blocked global toasts).

signal closed()

const DEFAULT_CONTAINER_CAPACITY: int = 25

var player: PlayerController = null
var _target_obj: Node = null
var _title_lbl: Label = null
var _title_bg: PanelContainer = null
var _inv_header_bg: PanelContainer = null
var _inv_cap_lbl: Label = null
var _loot_cap_lbl: Label = null
var _notice_bar: Control = null
var _notice_lbl: Label = null
var _notice_tween: Tween = null
var _pockets_grid: GridContainer = null
var _bag_grid: GridContainer = null
var _loot_grid: GridContainer = null
var _selected_inv_idx: int = -1
var _use_btn: Button = null
var _split_btn: Button = null
var _del_btn: Button = null
var last_notice_text: String = ""


func _ready() -> void:
	name = "LootDialogView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false
	_build_layout()


func open_for(p: PlayerController, target: Node, title_text: String) -> void:
	player = p
	_target_obj = target
	_selected_inv_idx = -1
	_title_lbl.text = title_text.to_upper()
	_clear_notice()
	visible = true
	InputHub.set_gameplay_blocked(true)
	_refresh()


func close_dialog() -> void:
	visible = false
	_target_obj = null
	_selected_inv_idx = -1
	_clear_notice()
	InputHub.set_gameplay_blocked(false)
	closed.emit()


static func make_ldoe_dialog_backdrop() -> TextureRect:
	var grad := Gradient.new()
	grad.offsets = PackedFloat32Array([0.0, 0.52, 1.0])
	grad.colors = PackedColorArray([
		Color(0.24, 0.25, 0.20, 0.992),
		Color(0.18, 0.21, 0.19, 0.994),
		Color(0.13, 0.19, 0.18, 0.996),
	])
	var gt := GradientTexture2D.new()
	gt.gradient = grad
	gt.width = 64
	gt.height = 16
	gt.fill = GradientTexture2D.FILL_LINEAR
	gt.fill_from = Vector2(0.0, 0.35)
	gt.fill_to = Vector2(1.0, 0.65)
	var tr := TextureRect.new()
	tr.texture = gt
	tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	tr.stretch_mode = TextureRect.STRETCH_SCALE
	tr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	return tr


static func make_vertical_section_label(txt: String) -> Control:
	var host := Control.new()
	host.custom_minimum_size = Vector2(20, 128)
	host.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var lbl := Label.new()
	lbl.text = txt.to_upper()
	lbl.position = Vector2(0, 120)
	lbl.rotation_degrees = -90.0
	lbl.add_theme_font_size_override("font_size", 13)
	lbl.add_theme_color_override("font_color", Color(0.76, 0.78, 0.74, 0.85))
	if UiSpriteHelper.font_regular() != null:
		lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	host.add_child(lbl)
	return host


static func make_close_strip(cb: Callable) -> Button:
	var close_btn := Button.new()
	close_btn.text = ""
	close_btn.anchor_left = 0.928; close_btn.anchor_right = 1.0
	close_btn.anchor_top = 0.0; close_btn.anchor_bottom = 1.0
	close_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.14, 0.78), Color(0.28, 0.36, 0.34, 0.50), 1, 0))
	close_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.16, 0.22, 0.21, 0.88), Color(0.36, 0.48, 0.45, 0.72), 1, 0))
	close_btn.pressed.connect(cb)
	var cx := TextureRect.new()
	cx.anchor_left = 0.5; cx.anchor_right = 0.5
	cx.anchor_top = 0.0; cx.anchor_bottom = 0.0
	cx.offset_left = -15; cx.offset_right = 15
	cx.offset_top = 24; cx.offset_bottom = 54
	cx.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if not UiSpriteHelper.apply_sprite(cx, "Icon_Close"):
		var fb_x := Label.new()
		fb_x.text = "X"
		fb_x.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		fb_x.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		fb_x.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		fb_x.add_theme_font_size_override("font_size", 24)
		cx.add_child(fb_x)
	else:
		cx.modulate = Color(0.88, 0.90, 0.88, 0.95)
	close_btn.add_child(cx)
	var cvl := Label.new()
	cvl.text = AssetRegistry.tr_i2("ui_close_button", "Закрыть").to_upper()
	cvl.position = Vector2(30, 178)
	cvl.rotation_degrees = -90.0
	cvl.add_theme_font_size_override("font_size", 19)
	cvl.add_theme_color_override("font_color", Color(0.84, 0.86, 0.84))
	if UiSpriteHelper.font_regular() != null:
		cvl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	cvl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	close_btn.add_child(cvl)
	return close_btn


func _build_layout() -> void:
	add_child(make_ldoe_dialog_backdrop())

	# LEFT PANEL: Authentic APK BackpackPanel centered symmetrically inside 0..92.8% viewport width
	var left := VBoxContainer.new()
	left.anchor_left = 0.085; left.anchor_right = 0.085
	left.offset_left = 0.0; left.offset_right = 416.0
	left.anchor_top = 0.065; left.anchor_bottom = 0.94
	left.add_theme_constant_override("separation", 8)
	add_child(left)

	_inv_header_bg = PanelContainer.new()
	_inv_header_bg.add_theme_stylebox_override("panel", _make_inv_header_style(false))
	left.add_child(_inv_header_bg)
	var lpad := MarginContainer.new()
	lpad.add_theme_constant_override("margin_left", 6); lpad.add_theme_constant_override("margin_right", 10)
	lpad.add_theme_constant_override("margin_top", 3); lpad.add_theme_constant_override("margin_bottom", 3)
	_inv_header_bg.add_child(lpad)
	var lhdr := HBoxContainer.new()
	lhdr.add_theme_constant_override("separation", 10)
	lpad.add_child(lhdr)
	var bic := TextureRect.new()
	bic.custom_minimum_size = Vector2(28, 28)
	bic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(bic, "Icon_inventory")
	lhdr.add_child(bic)
	var llbl := Label.new()
	llbl.text = AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь").to_upper()
	llbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	llbl.add_theme_font_size_override("font_size", 22)
	llbl.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94))
	if UiSpriteHelper.font_regular() != null:
		llbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	lhdr.add_child(llbl)
	_inv_cap_lbl = Label.new()
	_inv_cap_lbl.text = "0/15"
	_inv_cap_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_inv_cap_lbl.add_theme_font_size_override("font_size", 16)
	_inv_cap_lbl.add_theme_color_override("font_color", Color(0.76, 0.80, 0.76))
	if UiSpriteHelper.font_bold() != null:
		_inv_cap_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	lhdr.add_child(_inv_cap_lbl)

	var p_row := HBoxContainer.new()
	p_row.add_theme_constant_override("separation", 6)
	left.add_child(p_row)
	p_row.add_child(make_vertical_section_label(AssetRegistry.tr_i2("ui_inventory_pockets_label", "Карманы")))
	_pockets_grid = GridContainer.new()
	_pockets_grid.columns = 5
	_pockets_grid.add_theme_constant_override("h_separation", 5)
	_pockets_grid.add_theme_constant_override("v_separation", 5)
	p_row.add_child(_pockets_grid)

	var sep := ColorRect.new()
	sep.custom_minimum_size = Vector2(0, 2)
	sep.color = Color(0.14, 0.16, 0.14, 0.72)
	left.add_child(sep)

	var b_row := HBoxContainer.new()
	b_row.size_flags_vertical = Control.SIZE_EXPAND_FILL
	b_row.add_theme_constant_override("separation", 6)
	left.add_child(b_row)
	b_row.add_child(make_vertical_section_label(AssetRegistry.tr_i2("ui_inventory_backpack_label", "Рюкзак")))
	var bag_scroll := ScrollContainer.new()
	bag_scroll.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bag_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	b_row.add_child(bag_scroll)
	_bag_grid = GridContainer.new()
	_bag_grid.columns = 5
	_bag_grid.add_theme_constant_override("h_separation", 5)
	_bag_grid.add_theme_constant_override("v_separation", 5)
	bag_scroll.add_child(_bag_grid)

	var lact := HBoxContainer.new()
	lact.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	lact.add_theme_constant_override("separation", 8)
	left.add_child(lact)
	_use_btn = _make_flat_btn(AssetRegistry.tr_i2("ui_inventory_use_button", "Применить").to_upper(), Vector2(138, 44), Color(0.20, 0.22, 0.20, 0.85), Color(0.45, 0.48, 0.44, 0.75), _on_use_selected)
	_use_btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_split_btn = _make_flat_btn(AssetRegistry.tr_i2("ui_inventory_split_button", "Разделить").to_upper(), Vector2(138, 44), Color(0.20, 0.22, 0.20, 0.85), Color(0.45, 0.48, 0.44, 0.75), _on_split_selected)
	_split_btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var sort_inv := _make_icon_btn("Icon_Combine", Vector2(54, 44), Color(0.20, 0.22, 0.20, 0.85), Color(0.45, 0.48, 0.44, 0.75), Color(0.90, 0.94, 0.92, 0.95), _on_sort_inventory)
	_del_btn = _make_icon_btn("Icon_Delete", Vector2(54, 44), Color(0.20, 0.22, 0.20, 0.85), Color(0.45, 0.48, 0.44, 0.75), Color(0.86, 0.88, 0.86, 0.85), _on_delete_selected)
	lact.add_child(_use_btn)
	lact.add_child(_split_btn)
	lact.add_child(sort_inv)
	lact.add_child(_del_btn)

	# RIGHT PANEL: Authentic APK LootPanelDragBox chrome — aligned symmetrically beside left panel!
	var right := VBoxContainer.new()
	right.anchor_left = 0.535; right.anchor_right = 0.535
	right.offset_left = 0.0; right.offset_right = 390.0
	right.anchor_top = 0.065; right.anchor_bottom = 0.94
	right.add_theme_constant_override("separation", 10)
	add_child(right)

	_title_bg = PanelContainer.new()
	_title_bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_title_bg.add_theme_stylebox_override("panel", _make_loot_header_style(false))
	right.add_child(_title_bg)
	var tpad := MarginContainer.new()
	tpad.add_theme_constant_override("margin_left", 8); tpad.add_theme_constant_override("margin_right", 10)
	tpad.add_theme_constant_override("margin_top", 3); tpad.add_theme_constant_override("margin_bottom", 3)
	_title_bg.add_child(tpad)
	var thb := HBoxContainer.new()
	thb.add_theme_constant_override("separation", 8)
	tpad.add_child(thb)
	var cic := TextureRect.new()
	cic.custom_minimum_size = Vector2(26, 26)
	cic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	if not UiSpriteHelper.apply_sprite(cic, "Icon_loot"):
		UiSpriteHelper.apply_sprite(cic, "Icon_Craft_Furniture")
	thb.add_child(cic)
	_title_lbl = Label.new()
	_title_lbl.text = "ЯЩИК"
	_title_lbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_title_lbl.clip_text = true
	_title_lbl.add_theme_font_size_override("font_size", 20)
	_title_lbl.add_theme_color_override("font_color", Color(0.95, 0.97, 0.96))
	if UiSpriteHelper.font_bold() != null:
		_title_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	thb.add_child(_title_lbl)
	_loot_cap_lbl = Label.new()
	_loot_cap_lbl.text = "0/25"
	_loot_cap_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_loot_cap_lbl.add_theme_font_size_override("font_size", 15)
	_loot_cap_lbl.add_theme_color_override("font_color", Color(0.76, 0.94, 0.92))
	if UiSpriteHelper.font_bold() != null:
		_loot_cap_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	thb.add_child(_loot_cap_lbl)

	var lscroll := ScrollContainer.new()
	lscroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	right.add_child(lscroll)
	_loot_grid = GridContainer.new()
	_loot_grid.columns = 5
	_loot_grid.add_theme_constant_override("h_separation", 5)
	_loot_grid.add_theme_constant_override("v_separation", 5)
	lscroll.add_child(_loot_grid)

	var ract := HBoxContainer.new()
	ract.add_theme_constant_override("separation", 8)
	right.add_child(ract)
	var take_all := _make_flat_btn(AssetRegistry.tr_i2("ui_inventory_take_all_button", "Взять всё").to_upper(), Vector2(150, 46), Color(0.10, 0.42, 0.42, 0.96), Color(0.26, 0.84, 0.82, 1.0), _take_all)
	take_all.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var sort_loot := _make_icon_btn("Icon_Combine", Vector2(52, 46), Color(0.20, 0.22, 0.20, 0.88), Color(0.45, 0.48, 0.44, 0.78), Color(0.90, 0.94, 0.92, 0.95), _on_sort_loot)
	var put_all := _make_flat_btn(AssetRegistry.tr_i2("ui_inventory_put_all_button", "Положить всё").to_upper(), Vector2(168, 46), Color(0.20, 0.22, 0.20, 0.88), Color(0.45, 0.48, 0.44, 0.78), _put_all)
	put_all.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	ract.add_child(take_all)
	ract.add_child(sort_loot)
	ract.add_child(put_all)

	# Dedicated in-dialog UiNotifyHud bar pinned cleanly in the top band (y=6..40, NEVER overlapping item grids!)
	_notice_bar = Control.new()
	_notice_bar.name = "InDialogNoticeBar"
	_notice_bar.anchor_left = 0.08; _notice_bar.anchor_right = 0.86
	_notice_bar.anchor_top = 0.0; _notice_bar.anchor_bottom = 0.0
	_notice_bar.offset_top = 6; _notice_bar.offset_bottom = 42
	_notice_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_notice_bar.visible = false
	add_child(_notice_bar)

	var nbg := TextureRect.new()
	nbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	nbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.apply_sprite(nbg, "Gradient_TwoWays"):
		nbg.stretch_mode = TextureRect.STRETCH_SCALE
		nbg.modulate = Color(0.28, 0.09, 0.08, 0.94)
		_notice_bar.add_child(nbg)
	else:
		nbg.queue_free()
		var nfb := ColorRect.new()
		nfb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		nfb.color = Color(0.28, 0.09, 0.08, 0.90)
		nfb.mouse_filter = Control.MOUSE_FILTER_IGNORE
		_notice_bar.add_child(nfb)

	var nhb := HBoxContainer.new()
	nhb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	nhb.alignment = BoxContainer.ALIGNMENT_CENTER
	nhb.add_theme_constant_override("separation", 8)
	nhb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_notice_bar.add_child(nhb)

	var nicon := TextureRect.new()
	nicon.custom_minimum_size = Vector2(20, 20)
	nicon.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	nicon.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.apply_sprite(nicon, "Icon_Info"):
		nicon.modulate = Color(1.0, 0.48, 0.38)
		nhb.add_child(nicon)
	else:
		nicon.queue_free()

	_notice_lbl = Label.new()
	_notice_lbl.text = ""
	_notice_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_notice_lbl.add_theme_font_size_override("font_size", 17)
	_notice_lbl.add_theme_color_override("font_color", Color(1.0, 0.88, 0.82))
	_notice_lbl.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.85))
	_notice_lbl.add_theme_constant_override("shadow_offset_x", 1)
	_notice_lbl.add_theme_constant_override("shadow_offset_y", 2)
	if UiSpriteHelper.font_bold() != null:
		_notice_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_notice_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	nhb.add_child(_notice_lbl)

	add_child(make_close_strip(close_dialog))


func _make_inv_header_style(alert: bool) -> StyleBoxFlat:
	if alert:
		return UiSpriteHelper.make_panel_style(Color(0.38, 0.11, 0.10, 0.90), Color(0.95, 0.34, 0.28, 0.95), 2, 0)
	return UiSpriteHelper.make_panel_style(Color(0.14, 0.16, 0.15, 0.45), Color(0.32, 0.36, 0.33, 0.45), 1, 0)


func _make_loot_header_style(alert: bool) -> StyleBoxFlat:
	if alert:
		return UiSpriteHelper.make_panel_style(Color(0.42, 0.12, 0.10, 0.92), Color(0.96, 0.36, 0.28, 0.96), 2, 0)
	return UiSpriteHelper.make_panel_style(Color(0.12, 0.36, 0.35, 0.90), Color(0.24, 0.68, 0.66, 0.75), 1, 0)


func _clear_notice() -> void:
	last_notice_text = ""
	if _notice_tween != null and _notice_tween.is_valid():
		_notice_tween.kill()
	if _notice_bar != null:
		_notice_bar.visible = false
		_notice_bar.modulate.a = 1.0


func show_in_dialog_notice(msg: String, highlight_side: String = "inv") -> void:
	last_notice_text = msg
	if _notice_bar == null or _notice_lbl == null:
		return
	_notice_lbl.text = msg
	_notice_bar.visible = true
	_notice_bar.modulate.a = 1.0
	if _notice_tween != null and _notice_tween.is_valid():
		_notice_tween.kill()
	if highlight_side == "inv" and _inv_header_bg != null:
		_inv_header_bg.add_theme_stylebox_override("panel", _make_inv_header_style(true))
	elif highlight_side == "loot" and _title_bg != null:
		_title_bg.add_theme_stylebox_override("panel", _make_loot_header_style(true))
	AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -10.0)
	_notice_tween = create_tween()
	_notice_tween.tween_interval(2.6)
	_notice_tween.tween_property(_notice_bar, "modulate:a", 0.0, 0.45)
	_notice_tween.tween_callback(func() -> void:
		_notice_bar.visible = false
		_update_capacity_badges()
	)


func _get_container_capacity() -> int:
	if is_instance_valid(_target_obj) and _target_obj.has_method("get_capacity"):
		return maxi(5, int(_target_obj.call("get_capacity")))
	return DEFAULT_CONTAINER_CAPACITY


func _count_used_inv_slots() -> int:
	if player == null:
		return 0
	var used := 0
	var cap := player.inventory.get_capacity()
	for i in range(cap):
		if not InventoryComp.is_slot_empty(player.inventory.get_slot(i)):
			used += 1
	return used


func _count_used_loot_slots(items: Array[Dictionary]) -> int:
	var used := 0
	for it in items:
		if not InventoryComp.is_slot_empty(it):
			used += 1
	return used


func _update_capacity_badges() -> void:
	if player == null or not is_instance_valid(_target_obj):
		return
	var inv_cap := player.inventory.get_capacity()
	var inv_used := _count_used_inv_slots()
	var inv_full := inv_used >= inv_cap
	if _inv_cap_lbl != null:
		_inv_cap_lbl.text = "%d/%d" % [inv_used, inv_cap]
		_inv_cap_lbl.add_theme_color_override("font_color", Color(1.0, 0.42, 0.36) if inv_full else Color(0.76, 0.80, 0.76))
	if _inv_header_bg != null and (_notice_bar == null or not _notice_bar.visible):
		_inv_header_bg.add_theme_stylebox_override("panel", _make_inv_header_style(false))

	var items: Array[Dictionary] = _target_obj.call("get_loot_items")
	var lcap := _get_container_capacity()
	var lused := _count_used_loot_slots(items)
	var lfull := lused >= lcap
	if _loot_cap_lbl != null:
		_loot_cap_lbl.text = "%d/%d" % [lused, lcap]
		_loot_cap_lbl.add_theme_color_override("font_color", Color(1.0, 0.46, 0.38) if lfull else Color(0.76, 0.94, 0.92))
	if _title_bg != null and (_notice_bar == null or not _notice_bar.visible):
		_title_bg.add_theme_stylebox_override("panel", _make_loot_header_style(false))


func _make_icon_btn(sprite_name: String, sz: Vector2, bg: Color, border: Color, icon_tint: Color, cb: Callable) -> Button:
	var b := _make_flat_btn("", sz, bg, border, cb)
	var ic := TextureRect.new()
	ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	ic.offset_left = 11; ic.offset_top = 8; ic.offset_right = -11; ic.offset_bottom = -8
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(ic, sprite_name)
	ic.modulate = icon_tint
	b.add_child(ic)
	return b


func _make_flat_btn(txt: String, sz: Vector2, bg: Color, border: Color, cb: Callable) -> Button:
	var b := Button.new()
	b.text = txt
	b.custom_minimum_size = sz
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, border, 2, 0))
	b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.12), border.lightened(0.15), 2, 0))
	b.add_theme_stylebox_override("pressed", UiSpriteHelper.make_panel_style(bg.darkened(0.10), border, 2, 0))
	b.add_theme_font_size_override("font_size", 16)
	b.add_theme_color_override("font_color", Color(0.92, 0.95, 0.94))
	if UiSpriteHelper.font_regular() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_regular())
	b.pressed.connect(cb)
	return b


func _refresh() -> void:
	if player == null or not is_instance_valid(_target_obj):
		return
	for ch in _pockets_grid.get_children():
		ch.queue_free()
	for ch in _bag_grid.get_children():
		ch.queue_free()
	for ch in _loot_grid.get_children():
		ch.queue_free()

	var cap := player.inventory.get_capacity()
	for i in range(10):
		var slot := player.inventory.get_slot(i)
		var cell := LootDragSlotControl.new()
		cell.setup("inv", i, slot, i == _selected_inv_idx, false, self)
		_pockets_grid.add_child(cell)
	for i in range(10, maxi(25, cap)):
		var locked := i >= cap
		var slot := {} if locked else player.inventory.get_slot(i)
		var cell := LootDragSlotControl.new()
		cell.setup("inv", i, slot, (not locked) and i == _selected_inv_idx, locked, self)
		_bag_grid.add_child(cell)

	var items: Array[Dictionary] = _target_obj.call("get_loot_items")
	var slots_n := maxi(_get_container_capacity(), items.size())
	for j in range(slots_n):
		var slot := items[j] if j < items.size() else {}
		var cell := LootDragSlotControl.new()
		cell.setup("loot", j, slot, false, false, self)
		_loot_grid.add_child(cell)

	_update_capacity_badges()


func on_loot_slot_clicked(kind: String, idx: int, double_click: bool) -> void:
	if kind == "inv":
		if double_click:
			_deposit_from_inv(idx)
			_selected_inv_idx = -1
		else:
			_on_inv_cell_clicked(idx)
	elif kind == "loot":
		_take_from_loot(idx)


func on_loot_slot_dropped(src: Dictionary, dst_kind: String, dst_idx: int) -> void:
	if player == null or not is_instance_valid(_target_obj):
		return
	var skind := str(src.get("kind", ""))
	var sidx := int(src.get("idx", -1))
	if skind == dst_kind and sidx == dst_idx:
		return
	if skind == "inv" and dst_kind == "inv":
		player.inventory.move_or_merge(sidx, dst_idx)
		_selected_inv_idx = dst_idx
		_refresh()
	elif skind == "inv" and dst_kind == "loot":
		_deposit_from_inv(sidx)
		_selected_inv_idx = -1
	elif skind == "loot" and dst_kind == "inv":
		var items: Array[Dictionary] = _target_obj.call("get_loot_items")
		if sidx < 0 or sidx >= items.size() or InventoryComp.is_slot_empty(items[sidx]):
			return
		var it := items[sidx]
		var dst_slot := player.inventory.get_slot(dst_idx)
		if InventoryComp.is_slot_empty(dst_slot):
			player.inventory.set_slot(dst_idx, it.duplicate(true))
			items.remove_at(sidx)
			_target_obj.call("set_loot_items", items)
			_refresh()
		else:
			_take_from_loot(sidx)
	elif skind == "loot" and dst_kind == "loot":
		var items: Array[Dictionary] = _target_obj.call("get_loot_items")
		if sidx < 0 or sidx >= items.size():
			return
		if dst_idx >= 0 and dst_idx < items.size():
			var tmp := items[sidx]
			items[sidx] = items[dst_idx]
			items[dst_idx] = tmp
			_target_obj.call("set_loot_items", items)
			_refresh()


class LootDragSlotControl extends Control:
	var _kind: String = "inv"
	var _idx: int = -1
	var _data: Dictionary = {}
	var _locked: bool = false
	var _owner_view: LootDialogView = null
	var _press_pos: Vector2 = Vector2.ZERO
	var _is_pressed: bool = false
	var _drag_started: bool = false

	func setup(kind: String, idx: int, data: Dictionary, selected: bool, locked: bool, owner_v: LootDialogView) -> void:
		_kind = kind; _idx = idx; _data = data; _locked = locked; _owner_view = owner_v
		mouse_filter = Control.MOUSE_FILTER_STOP
		var csz := Vector2(74, 74)
		custom_minimum_size = csz
		var vis := UiSpriteHelper.make_item_slot_visual(data, csz, selected)
		vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
		if locked:
			vis.modulate = Color(0.55, 0.58, 0.54, 0.50)
		add_child(vis)

	func _gui_input(ev: InputEvent) -> void:
		if _locked:
			return
		if ev is InputEventMouseButton and (ev as InputEventMouseButton).button_index == MOUSE_BUTTON_LEFT:
			var mb := ev as InputEventMouseButton
			if mb.pressed:
				_press_pos = mb.position
				_is_pressed = true
				_drag_started = false
				if mb.double_click:
					_is_pressed = false
					_owner_view.on_loot_slot_clicked(_kind, _idx, true)
			else:
				var was_click := _is_pressed and not _drag_started and _press_pos.distance_to(mb.position) < 10.0
				_is_pressed = false
				_drag_started = false
				if was_click:
					_owner_view.on_loot_slot_clicked(_kind, _idx, false)

	func _get_drag_data(_at_pos: Vector2) -> Variant:
		if _locked or InventoryComp.is_slot_empty(_data):
			return null
		_drag_started = true
		_is_pressed = false
		var prev := UiSpriteHelper.make_item_slot_visual(_data, Vector2(60, 60), true)
		prev.mouse_filter = Control.MOUSE_FILTER_IGNORE
		set_drag_preview(prev)
		return {"kind": _kind, "idx": _idx}

	func _can_drop_data(_at_pos: Vector2, data: Variant) -> bool:
		return not _locked and data is Dictionary and data.has("kind")

	func _drop_data(_at_pos: Vector2, data: Variant) -> void:
		_owner_view.on_loot_slot_dropped(data as Dictionary, _kind, _idx)


func _on_inv_cell_clicked(idx: int) -> void:
	if _selected_inv_idx == idx:
		_deposit_from_inv(idx)
		_selected_inv_idx = -1
	else:
		_selected_inv_idx = idx
		_refresh()


func _on_use_selected() -> void:
	if player == null or _selected_inv_idx < 0:
		return
	var s := player.inventory.get_slot(_selected_inv_idx)
	if InventoryComp.is_slot_empty(s):
		return
	var def := ConfigDB.get_item(str(s["item_id"]))
	var cat := str(def.get("cat", def.get("category", "")))
	if cat in ["food", "med", "consumable"]:
		if player.consume_slot(_selected_inv_idx):
			_refresh()
	else:
		_deposit_from_inv(_selected_inv_idx)
		_selected_inv_idx = -1


func _on_split_selected() -> void:
	if player != null and _selected_inv_idx >= 0:
		var ok := player.inventory.split_slot(_selected_inv_idx)
		if not ok and _count_used_inv_slots() >= player.inventory.get_capacity():
			var full_msg := AssetRegistry.tr_i2("ui_notify_inventory_is_full", "Ваш инвентарь полон")
			show_in_dialog_notice("%s — нет свободной ячейки для разделения" % full_msg, "inv")
		_refresh()


func _on_delete_selected() -> void:
	if player != null and _selected_inv_idx >= 0:
		player.inventory.set_slot(_selected_inv_idx, {})
		_selected_inv_idx = -1
		_refresh()


func _on_sort_inventory() -> void:
	if player == null:
		return
	var cap := player.inventory.get_capacity()
	var items: Array[Dictionary] = []
	for i in range(cap):
		var s := player.inventory.get_slot(i)
		if not InventoryComp.is_slot_empty(s):
			items.append(s.duplicate(true))
		player.inventory.set_slot(i, {})
	items.sort_custom(func(a: Dictionary, b: Dictionary) -> bool: return str(a["item_id"]) < str(b["item_id"]))
	for it in items:
		player.inventory.add_item(str(it["item_id"]), int(it["count"]), int(it.get("durability", -1)))
	_selected_inv_idx = -1
	_refresh()


func _on_sort_loot() -> void:
	if not is_instance_valid(_target_obj):
		return
	var items: Array[Dictionary] = _target_obj.call("get_loot_items")
	items.sort_custom(func(a: Dictionary, b: Dictionary) -> bool: return str(a.get("item_id", "")) < str(b.get("item_id", "")))
	_target_obj.call("set_loot_items", items)
	_refresh()


func _try_insert_into_loot(items: Array[Dictionary], slot: Dictionary, max_cap: int) -> int:
	## Inserts as many units as fit into container (merging existing stacks first, then empty slots up to max_cap).
	## Returns count actually moved into container.
	var iid := str(slot.get("item_id", ""))
	var cnt := int(slot.get("count", 0))
	var dur := int(slot.get("durability", -1))
	if iid.is_empty() or cnt <= 0:
		return 0
	var def := ConfigDB.get_item(iid)
	var max_stack := maxi(1, int(def.get("max_stack", 1)))
	var left := cnt
	if max_stack > 1 and dur < 0:
		for existing in items:
			if left <= 0:
				break
			if str(existing.get("item_id", "")) == iid and int(existing.get("durability", -1)) < 0:
				var cur := int(existing.get("count", 0))
				var room := max_stack - cur
				if room > 0:
					var add_n := mini(room, left)
					existing["count"] = cur + add_n
					left -= add_n
	while left > 0 and items.size() < max_cap:
		var put_n := mini(max_stack, left)
		var entry := {"item_id": iid, "count": put_n}
		if dur >= 0:
			entry["durability"] = dur
		items.append(entry)
		left -= put_n
	return cnt - left


func _take_from_loot(idx: int) -> void:
	if not is_instance_valid(_target_obj) or player == null:
		return
	var items: Array[Dictionary] = _target_obj.call("get_loot_items")
	if idx < 0 or idx >= items.size() or InventoryComp.is_slot_empty(items[idx]):
		return
	var it := items[idx]
	var iid := str(it["item_id"])
	var cnt := int(it["count"])
	var added := player.inventory.add_item(iid, cnt, int(it.get("durability", -1)))
	if added <= 0:
		var iname := str(ConfigDB.get_item(iid).get("name", iid))
		var full_hdr := AssetRegistry.tr_i2("ui_notify_inventory_is_full", "Ваш инвентарь полон")
		show_in_dialog_notice("%s — недостаточно места для «%s»" % [full_hdr, iname], "inv")
		return
	var rem := cnt - added
	if rem <= 0:
		items.remove_at(idx)
	else:
		items[idx]["count"] = rem
		var iname2 := str(ConfigDB.get_item(iid).get("name", iid))
		show_in_dialog_notice("Забрано %d шт., нет места для остальных «%s»" % [added, iname2], "inv")
	_target_obj.call("set_loot_items", items)
	_refresh()


func _deposit_from_inv(idx: int) -> void:
	if not is_instance_valid(_target_obj) or player == null:
		return
	var slot := player.inventory.get_slot(idx)
	if InventoryComp.is_slot_empty(slot):
		return
	var items: Array[Dictionary] = _target_obj.call("get_loot_items")
	var lcap := _get_container_capacity()
	var moved := _try_insert_into_loot(items, slot, lcap)
	if moved <= 0:
		var box_full := AssetRegistry.tr_i2("ui_notify_full_box", "Ящик переполнен")
		show_in_dialog_notice("%s (%d/%d) — освободите ячейку в контейнере" % [box_full, items.size(), lcap], "loot")
		return
	var rem := int(slot["count"]) - moved
	if rem <= 0:
		player.inventory.set_slot(idx, {})
	else:
		var updated := slot.duplicate(true)
		updated["count"] = rem
		player.inventory.set_slot(idx, updated)
		var box_full2 := AssetRegistry.tr_i2("ui_notify_full_box", "Ящик переполнен")
		show_in_dialog_notice("%s — перенесено только %d шт." % [box_full2, moved], "loot")
	_target_obj.call("set_loot_items", items)
	_refresh()


func _put_all() -> void:
	if not is_instance_valid(_target_obj) or player == null:
		return
	var items: Array[Dictionary] = _target_obj.call("get_loot_items")
	var lcap := _get_container_capacity()
	var cap := player.inventory.get_capacity()
	var moved_any := false
	var blocked_any := false
	for i in range(cap):
		var s := player.inventory.get_slot(i)
		if InventoryComp.is_slot_empty(s):
			continue
		var moved := _try_insert_into_loot(items, s, lcap)
		if moved > 0:
			moved_any = true
		var rem := int(s["count"]) - moved
		if rem <= 0:
			player.inventory.set_slot(i, {})
		else:
			blocked_any = true
			if moved > 0:
				var updated := s.duplicate(true)
				updated["count"] = rem
				player.inventory.set_slot(i, updated)
	_target_obj.call("set_loot_items", items)
	if blocked_any:
		var box_full := AssetRegistry.tr_i2("ui_notify_full_box", "Ящик переполнен")
		if moved_any:
			show_in_dialog_notice("%s — часть предметов осталась в инвентаре" % box_full, "loot")
		else:
			show_in_dialog_notice("%s (%d/%d) — в контейнере нет свободного места" % [box_full, items.size(), lcap], "loot")
	_refresh()


func _take_all() -> void:
	if not is_instance_valid(_target_obj) or player == null:
		return
	var items: Array[Dictionary] = _target_obj.call("get_loot_items")
	var leftovers: Array[Dictionary] = []
	var moved_any := false
	for it in items:
		if InventoryComp.is_slot_empty(it):
			continue
		var added := player.inventory.add_item(str(it["item_id"]), int(it["count"]), int(it.get("durability", -1)))
		if added > 0:
			moved_any = true
		var rem := int(it["count"]) - added
		if rem > 0:
			var cp := it.duplicate(true)
			cp["count"] = rem
			leftovers.append(cp)
	_target_obj.call("set_loot_items", leftovers)
	if leftovers.is_empty():
		close_dialog()
	else:
		var full_hdr := AssetRegistry.tr_i2("ui_notify_inventory_is_full", "Ваш инвентарь полон")
		if moved_any:
			show_in_dialog_notice("%s — часть предметов осталась в контейнере" % full_hdr, "inv")
		else:
			show_in_dialog_notice("%s — освободите ячейки, чтобы забрать лут" % full_hdr, "inv")
		_refresh()
