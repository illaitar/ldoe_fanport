class_name BaseAdvancedViews
extends CanvasLayer

const FurnSys = preload("res://src/gameplay/BaseFurnitureSystem.gd")
const ModSys = preload("res://src/gameplay/WeaponModSystem.gd")

signal panel_closed(panel_name: String)

var _active_panel: String = ""
var _furniture_sys: FurnSys = null
var _mod_sys: ModSys = null
var _active_inv: InventoryComp = null
var _active_fid: String = ""

var _furn_root: Control = null
var _furn_inv_list: VBoxContainer = null
var _furn_placed_list: VBoxContainer = null
var _furn_detail_box: VBoxContainer = null
var _furn_grid_lbl: Label = null
var _furn_target_grid: Vector2i = Vector2i(0, 0)
var _furn_rot_step: int = 0
var _furn_selected_fid: String = ""

var _rec_root: Control = null
var _rec_inv_grid: GridContainer = null
var _rec_skills_box: VBoxContainer = null
var _rec_input_host: Control = null
var _rec_preview_box: VBoxContainer = null
var _rec_output_grid: GridContainer = null
var _rec_prog_fill: ColorRect = null
var _rec_prog_lbl: Label = null
var _rec_collect_btn: Button = null

var _gun_root: Control = null
var _gun_weapon_tabs: HBoxContainer = null
var _gun_slot_tabs: HBoxContainer = null
var _gun_mods_list: VBoxContainer = null
var _gun_stats_box: VBoxContainer = null
var _gun_skill_box: PanelContainer = null
var _gun_weapon_id: String = "glock"
var _gun_slot_id: String = "sight"

var _acid_root: Control = null
var _acid_inv_grid: GridContainer = null
var _acid_status_lbl: Label = null
var _acid_acid_lbl: Label = null
var _acid_filter_lbl: Label = null
var _acid_filter_fill: ColorRect = null
var _acid_prog_fill: ColorRect = null
var _acid_prog_lbl: Label = null
var _acid_loot_grid: GridContainer = null
var _acid_add_acid_btn: Button = null
var _acid_add_filter_btn: Button = null
var _acid_insert_box_btn: Button = null
var _acid_collect_btn: Button = null


func _ready() -> void:
	name = "BaseAdvancedViews"
	layer = 25
	_build_furniture_panel()
	_build_recycler_dialog()
	_build_gunsmith_dialog()
	_build_acid_bath_dialog()


func is_any_open() -> bool:
	return not _active_panel.is_empty()


func close_all() -> void:
	var prev := _active_panel
	_active_panel = ""
	if _furn_root != null: _furn_root.visible = false
	if _rec_root != null: _rec_root.visible = false
	if _gun_root != null: _gun_root.visible = false
	if _acid_root != null: _acid_root.visible = false
	InputHub.set_gameplay_blocked(false)
	if not prev.is_empty():
		panel_closed.emit(prev)


func _open_panel(panel_name: String, root_ctrl: Control) -> void:
	if _furn_root != null: _furn_root.visible = false
	if _rec_root != null: _rec_root.visible = false
	if _gun_root != null: _gun_root.visible = false
	if _acid_root != null: _acid_root.visible = false
	_active_panel = panel_name
	if root_ctrl != null:
		root_ctrl.visible = true
	InputHub.set_gameplay_blocked(true)


func _make_header(icon_sprite: String, title_text: String) -> HBoxContainer:
	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(30, 30)
	UiSpriteHelper.apply_sprite(ic, icon_sprite)
	hdr.add_child(ic)
	var bg := PanelContainer.new()
	bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.90), Color(0.24, 0.66, 0.64, 0.80), 1, 0))
	hdr.add_child(bg)
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 12); mg.add_theme_constant_override("margin_right", 12)
	mg.add_theme_constant_override("margin_top", 5); mg.add_theme_constant_override("margin_bottom", 5)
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
	var bg := Color(0.11, 0.42, 0.40, 0.96) if primary else Color(0.19, 0.22, 0.20, 0.92)
	var bd := Color(0.28, 0.86, 0.82, 0.95) if primary else Color(0.42, 0.46, 0.42, 0.80)
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, 2 if primary else 1, 2))
	b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.12), bd.lightened(0.12), 2 if primary else 1, 2))
	b.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.16, 0.18, 0.17, 0.72), Color(0.28, 0.30, 0.29, 0.55), 1, 2))
	b.add_theme_font_size_override("font_size", 14)
	b.add_theme_color_override("font_color", Color(0.94, 0.97, 0.95))
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b


func _make_left_inv_host(parent: Control) -> GridContainer:
	var left := VBoxContainer.new()
	left.anchor_left = 0.035; left.anchor_right = 0.44
	left.anchor_top = 0.045; left.anchor_bottom = 0.945
	left.add_theme_constant_override("separation", 8)
	parent.add_child(left)
	left.add_child(_make_header("Icon_inventory", AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь")))
	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	left.add_child(scroll)
	var grid := GridContainer.new()
	grid.columns = 5
	grid.add_theme_constant_override("h_separation", 5)
	grid.add_theme_constant_override("v_separation", 5)
	scroll.add_child(grid)
	return grid


func _populate_inv_grid(grid: GridContainer, inv: InventoryComp, on_click: Callable = Callable()) -> void:
	if grid == null or inv == null:
		return
	for ch in grid.get_children():
		ch.queue_free()
	for i in range(inv.get_capacity()):
		var slot := inv.get_slot(i)
		var idx := i
		if on_click.is_valid():
			var b := Button.new()
			b.flat = true
			b.custom_minimum_size = Vector2(68, 68)
			var vis := UiSpriteHelper.make_item_slot_visual(slot, Vector2(68, 68), false)
			vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
			b.add_child(vis)
			b.pressed.connect(func() -> void: on_click.call(idx))
			grid.add_child(b)
		else:
			grid.add_child(UiSpriteHelper.make_item_slot_visual(slot, Vector2(68, 68), false))


func _build_furniture_panel() -> void:
	_furn_root = Control.new()
	_furn_root.name = "FurnitureUpgradePanel"
	_furn_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_furn_root.visible = false
	add_child(_furn_root)
	_furn_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	var left := VBoxContainer.new()
	left.anchor_left = 0.035; left.anchor_right = 0.455
	left.anchor_top = 0.045; left.anchor_bottom = 0.945
	left.add_theme_constant_override("separation", 8)
	_furn_root.add_child(left)
	left.add_child(_make_header("Icon_Craft_Furniture", "Мебель и станции базы"))

	var inv_title := Label.new()
	inv_title.text = "РАЗМЕСТИТЬ ИЗ ИНВЕНТАРЯ"
	inv_title.add_theme_font_size_override("font_size", 14)
	inv_title.add_theme_color_override("font_color", Color(0.76, 0.90, 0.84))
	left.add_child(inv_title)

	var inv_scroll := ScrollContainer.new()
	inv_scroll.custom_minimum_size = Vector2(0, 175)
	inv_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	left.add_child(inv_scroll)
	_furn_inv_list = VBoxContainer.new()
	_furn_inv_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_furn_inv_list.add_theme_constant_override("separation", 6)
	inv_scroll.add_child(_furn_inv_list)

	var placed_title := Label.new()
	placed_title.text = "УСТАНОВЛЕНО НА БАЗЕ"
	placed_title.add_theme_font_size_override("font_size", 14)
	placed_title.add_theme_color_override("font_color", Color(0.76, 0.90, 0.84))
	left.add_child(placed_title)

	var pl_scroll := ScrollContainer.new()
	pl_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	pl_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	left.add_child(pl_scroll)
	_furn_placed_list = VBoxContainer.new()
	_furn_placed_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_furn_placed_list.add_theme_constant_override("separation", 6)
	pl_scroll.add_child(_furn_placed_list)

	var right := VBoxContainer.new()
	right.anchor_left = 0.48; right.anchor_right = 0.91
	right.anchor_top = 0.045; right.anchor_bottom = 0.945
	right.add_theme_constant_override("separation", 10)
	_furn_root.add_child(right)
	right.add_child(_make_header("Icon_Build", "Размещение и улучшение сундуков"))

	var grid_card := PanelContainer.new()
	grid_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), Color(0.28, 0.36, 0.34, 0.85), 1, 2))
	right.add_child(grid_card)
	var gmg := MarginContainer.new()
	gmg.add_theme_constant_override("margin_left", 10); gmg.add_theme_constant_override("margin_right", 10)
	gmg.add_theme_constant_override("margin_top", 8); gmg.add_theme_constant_override("margin_bottom", 8)
	grid_card.add_child(gmg)
	var gvb := VBoxContainer.new()
	gvb.add_theme_constant_override("separation", 6)
	gmg.add_child(gvb)

	_furn_grid_lbl = Label.new()
	_furn_grid_lbl.add_theme_font_size_override("font_size", 15)
	_furn_grid_lbl.add_theme_color_override("font_color", Color(0.92, 0.96, 0.94))
	gvb.add_child(_furn_grid_lbl)

	var grow := HBoxContainer.new()
	grow.add_theme_constant_override("separation", 6)
	gvb.add_child(grow)
	grow.add_child(_make_btn("X -1", Vector2(62, 36), false, func() -> void: _step_target_grid(-1, 0)))
	grow.add_child(_make_btn("X +1", Vector2(62, 36), false, func() -> void: _step_target_grid(1, 0)))
	grow.add_child(_make_btn("Z -1", Vector2(62, 36), false, func() -> void: _step_target_grid(0, -1)))
	grow.add_child(_make_btn("Z +1", Vector2(62, 36), false, func() -> void: _step_target_grid(0, 1)))
	grow.add_child(_make_btn("↻ 90°", Vector2(82, 36), true, func() -> void:
		_furn_rot_step = (_furn_rot_step + 1) % 4
		_refresh_furniture_panel()
	))

	var det_scroll := ScrollContainer.new()
	det_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	det_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	right.add_child(det_scroll)
	_furn_detail_box = VBoxContainer.new()
	_furn_detail_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_furn_detail_box.add_theme_constant_override("separation", 10)
	det_scroll.add_child(_furn_detail_box)

	_furn_root.add_child(LootDialogView.make_close_strip(close_all))


func _step_target_grid(dx: int, dz: int) -> void:
	_furn_target_grid = Vector2i(
		clampi(_furn_target_grid.x + dx, FurnSys.GRID_MIN, FurnSys.GRID_MAX),
		clampi(_furn_target_grid.y + dz, FurnSys.GRID_MIN, FurnSys.GRID_MAX)
	)
	_refresh_furniture_panel()


func open_furniture_panel(furniture_sys: FurnSys, inv: InventoryComp, selected_fid: String = "", target_grid: Vector2i = Vector2i.ZERO) -> void:
	_furniture_sys = furniture_sys
	_active_inv = inv
	_furn_selected_fid = selected_fid
	_furn_target_grid = target_grid
	_open_panel("furniture", _furn_root)
	_refresh_furniture_panel()


func _refresh_furniture_panel() -> void:
	if _furniture_sys == null:
		return
	for ch in _furn_inv_list.get_children():
		ch.queue_free()
	for ch in _furn_placed_list.get_children():
		ch.queue_free()
	for ch in _furn_detail_box.get_children():
		ch.queue_free()

	var tiles := WorldState.home_tiles
	var td := tiles.get("%d,%d" % [_furn_target_grid.x, _furn_target_grid.y], {}) as Dictionary
	var flv := int(td.get("floor", 0))
	var occ := _furniture_sys.get_furniture_at(_furn_target_grid.x, _furn_target_grid.y)
	_furn_grid_lbl.text = "Клетка сетки: (%d, %d)  |  Пол: ур.%d  |  Поворот: %d°  |  %s" % [
		_furn_target_grid.x, _furn_target_grid.y, flv, _furn_rot_step * 90,
		"Занято" if not occ.is_empty() else "Свободно",
	]

	var shown_inv := 0
	if _active_inv != null:
		for kind in FurnSys.FURNITURE_CATALOG.keys():
			var item_id := FurnSys.get_item_id_for_kind(str(kind))
			var have := _active_inv.count_item(item_id)
			if have <= 0:
				continue
			shown_inv += 1
			var kstr := str(kind)
			var can_pl := _furniture_sys.can_place_furniture(kstr, _furn_target_grid.x, _furn_target_grid.y, tiles)
			var cfg := FurnSys.FURNITURE_CATALOG[kstr] as Dictionary
			var req_txt := "В помещении (пол ур.1+)" if bool(cfg.get("requires_floor", false)) else "На улице или на полу"
			var card := _make_furniture_row_card(
				str(cfg["sprite"]),
				"%s ×%d" % [FurnSys.get_furniture_display_name(kstr), have],
				req_txt,
				"ПОСТАВИТЬ",
				can_pl,
				func() -> void:
					var fid := _furniture_sys.place_furniture(kstr, _furn_target_grid.x, _furn_target_grid.y, _furn_rot_step, tiles, _active_inv)
					if not fid.is_empty():
						_furn_selected_fid = fid
					_refresh_furniture_panel()
			)
			_furn_inv_list.add_child(card)
	if shown_inv == 0:
		var empty_l := Label.new()
		empty_l.text = "Нет скрафченной мебели в инвентаре."
		empty_l.add_theme_font_size_override("font_size", 13)
		empty_l.add_theme_color_override("font_color", Color(0.68, 0.72, 0.70))
		_furn_inv_list.add_child(empty_l)

	for fid_v in _furniture_sys.furniture.keys():
		var fid := str(fid_v)
		var entry := _furniture_sys.furniture[fid] as Dictionary
		var kind := str(entry["kind"])
		var cfg := FurnSys.FURNITURE_CATALOG.get(kind, {}) as Dictionary
		var sub := "(%d, %d) • %d°" % [int(entry["gx"]), int(entry["gz"]), int(entry.get("rot_step", 0)) * 90]
		if str(cfg.get("role", "")) == "chest":
			sub += " • Ур.%d (%d/%d)" % [int(entry.get("chest_tier", 1)), _furniture_sys.get_chest_items(fid).size(), _furniture_sys.get_chest_capacity(fid)]
		var sel := (fid == _furn_selected_fid)
		var card := _make_furniture_row_card(
			str(cfg.get("sprite", "Icon_Craft_Furniture")),
			FurnSys.get_furniture_display_name(kind),
			sub,
			"ВЫБРАНО" if sel else "ВЫБРАТЬ",
			true,
			func() -> void:
				_furn_selected_fid = fid
				_refresh_furniture_panel()
		)
		_furn_placed_list.add_child(card)

	if _furn_selected_fid.is_empty() or not _furniture_sys.furniture.has(_furn_selected_fid):
		var hint := Label.new()
		hint.text = "Выберите установленную мебель слева для поворота, переноса, упаковки или улучшения сундука."
		hint.autowrap_mode = TextServer.AUTOWRAP_WORD
		hint.add_theme_font_size_override("font_size", 15)
		hint.add_theme_color_override("font_color", Color(0.76, 0.82, 0.80))
		_furn_detail_box.add_child(hint)
		return

	var sel_e := _furniture_sys.furniture[_furn_selected_fid] as Dictionary
	var skind := str(sel_e["kind"])
	var scfg := FurnSys.FURNITURE_CATALOG.get(skind, {}) as Dictionary
	var srole := str(scfg.get("role", ""))

	var act_card := PanelContainer.new()
	act_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), Color(0.28, 0.50, 0.48, 0.85), 1, 2))
	_furn_detail_box.add_child(act_card)
	var amg := MarginContainer.new()
	amg.add_theme_constant_override("margin_left", 12); amg.add_theme_constant_override("margin_right", 12)
	amg.add_theme_constant_override("margin_top", 10); amg.add_theme_constant_override("margin_bottom", 10)
	act_card.add_child(amg)
	var avb := VBoxContainer.new()
	avb.add_theme_constant_override("separation", 8)
	amg.add_child(avb)

	var stitle := Label.new()
	stitle.text = "%s — (%d, %d) • %d°" % [FurnSys.get_furniture_display_name(skind), int(sel_e["gx"]), int(sel_e["gz"]), int(sel_e.get("rot_step", 0)) * 90]
	stitle.add_theme_font_size_override("font_size", 18)
	stitle.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		stitle.add_theme_font_override("font", UiSpriteHelper.font_bold())
	avb.add_child(stitle)

	var arow := HBoxContainer.new()
	arow.add_theme_constant_override("separation", 8)
	avb.add_child(arow)
	var fid_cap := _furn_selected_fid
	arow.add_child(_make_btn("↻ ПОВЕРНУТЬ 90°", Vector2(142, 40), false, func() -> void:
		_furniture_sys.rotate_furniture(fid_cap, 1)
		_refresh_furniture_panel()
	))
	var can_mv := _furniture_sys.can_place_furniture(skind, _furn_target_grid.x, _furn_target_grid.y, tiles, fid_cap)
	arow.add_child(_make_btn("ПЕРЕНЕСТИ В (%d,%d)" % [_furn_target_grid.x, _furn_target_grid.y], Vector2(168, 40), true, func() -> void:
		_furniture_sys.move_furniture(fid_cap, _furn_target_grid.x, _furn_target_grid.y, _furn_rot_step, tiles)
		_refresh_furniture_panel()
	, can_mv))
	var pack_chk := _furniture_sys.can_pack_furniture(fid_cap)
	arow.add_child(_make_btn("УБРАТЬ В РЮКЗАК", Vector2(142, 40), false, func() -> void:
		if _furniture_sys.pack_furniture(fid_cap, _active_inv):
			_furn_selected_fid = ""
		_refresh_furniture_panel()
	, bool(pack_chk["ok"])))

	if not bool(pack_chk["ok"]):
		var warn := Label.new()
		warn.text = str(pack_chk["reason"])
		warn.add_theme_font_size_override("font_size", 13)
		warn.add_theme_color_override("font_color", Color(0.96, 0.56, 0.36))
		avb.add_child(warn)

	if srole == "chest":
		var tier := int(sel_e.get("chest_tier", 1))
		var up_card := PanelContainer.new()
		up_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.16, 0.15, 0.94), Color(0.26, 0.74, 0.70, 0.85), 1, 2))
		_furn_detail_box.add_child(up_card)
		var umg := MarginContainer.new()
		umg.add_theme_constant_override("margin_left", 12); umg.add_theme_constant_override("margin_right", 12)
		umg.add_theme_constant_override("margin_top", 10); umg.add_theme_constant_override("margin_bottom", 10)
		up_card.add_child(umg)
		var uvb := VBoxContainer.new()
		uvb.add_theme_constant_override("separation", 8)
		umg.add_child(uvb)

		var utl := Label.new()
		utl.text = "УЛУЧШЕНИЕ ХРАНИЛИЩА (Ур.%d / 4 — %d ячеек)" % [tier, _furniture_sys.get_chest_capacity(fid_cap)]
		utl.add_theme_font_size_override("font_size", 16)
		utl.add_theme_color_override("font_color", Color(0.62, 0.96, 0.86))
		if UiSpriteHelper.font_bold() != null:
			utl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		uvb.add_child(utl)

		var up_chk := _furniture_sys.can_upgrade_chest(fid_cap, _active_inv)
		if tier < 4:
			var next_cap := FurnSys.get_chest_tier_capacity(tier + 1)
			var next_kind := str((FurnSys.CHEST_TIERS[tier + 1] as Dictionary)["kind"])
			var nlbl := Label.new()
			nlbl.text = "Следующий уровень: %s (%d → %d ячеек, все предметы сохраняются)" % [
				FurnSys.get_furniture_display_name(next_kind),
				_furniture_sys.get_chest_capacity(fid_cap),
				next_cap,
			]
			nlbl.add_theme_font_size_override("font_size", 13)
			nlbl.add_theme_color_override("font_color", Color(0.86, 0.90, 0.88))
			uvb.add_child(nlbl)

			var cost_row := HBoxContainer.new()
			cost_row.add_theme_constant_override("separation", 8)
			uvb.add_child(cost_row)
			for ing_v in (up_chk["cost"] as Array):
				var ing := ing_v as Dictionary
				var iid := str(ing["item_id"])
				var need := int(ing["count"])
				var have := _active_inv.count_item(iid) if _active_inv != null else 0
				var ibox := VBoxContainer.new()
				ibox.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": iid, "count": need, "durability": 0}, Vector2(54, 54), false))
				var cl := Label.new()
				cl.text = "%d/%d" % [have, need]
				cl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				cl.add_theme_font_size_override("font_size", 12)
				cl.add_theme_color_override("font_color", Color(0.42, 0.94, 0.62) if have >= need else Color(0.95, 0.36, 0.32))
				ibox.add_child(cl)
				cost_row.add_child(ibox)

			uvb.add_child(_make_btn("⬆ УЛУЧШИТЬ ХРАНИЛИЩЕ", Vector2(220, 42), true, func() -> void:
				_furniture_sys.upgrade_chest(fid_cap, _active_inv)
				_refresh_furniture_panel()
			, bool(up_chk["ok"])))
		else:
			var max_l := Label.new()
			max_l.text = "Достигнут максимальный уровень (Стеллаж — 75 ячеек)."
			max_l.add_theme_font_size_override("font_size", 14)
			max_l.add_theme_color_override("font_color", Color(0.45, 0.95, 0.72))
			uvb.add_child(max_l)


func _make_furniture_row_card(sprite_name: String, title_txt: String, sub_txt: String, btn_txt: String, enabled: bool, cb: Callable) -> PanelContainer:
	var pc := PanelContainer.new()
	pc.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.90), Color(0.28, 0.36, 0.34, 0.85), 1, 2))
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 8); mg.add_theme_constant_override("margin_right", 8)
	mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
	pc.add_child(mg)
	var hb := HBoxContainer.new()
	hb.add_theme_constant_override("separation", 8)
	mg.add_child(hb)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(42, 42)
	UiSpriteHelper.apply_sprite(ic, sprite_name)
	hb.add_child(ic)
	var mid := VBoxContainer.new()
	mid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	mid.alignment = BoxContainer.ALIGNMENT_CENTER
	hb.add_child(mid)
	var tl := Label.new()
	tl.text = title_txt
	tl.add_theme_font_size_override("font_size", 15)
	tl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		tl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	mid.add_child(tl)
	var sl := Label.new()
	sl.text = sub_txt
	sl.add_theme_font_size_override("font_size", 12)
	sl.add_theme_color_override("font_color", Color(0.74, 0.82, 0.78))
	mid.add_child(sl)
	hb.add_child(_make_btn(btn_txt, Vector2(106, 38), enabled, cb, enabled))
	return pc


func _build_recycler_dialog() -> void:
	_rec_root = Control.new()
	_rec_root.name = "RecyclerDialog"
	_rec_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_rec_root.visible = false
	add_child(_rec_root)
	_rec_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_rec_inv_grid = _make_left_inv_host(_rec_root)

	var right := VBoxContainer.new()
	right.anchor_left = 0.465; right.anchor_right = 0.91
	right.anchor_top = 0.045; right.anchor_bottom = 0.945
	right.add_theme_constant_override("separation", 10)
	_rec_root.add_child(right)
	right.add_child(_make_header("workbench_recycling", AssetRegistry.tr_i2("inventory_stack_view_workbench_recycling_name", "Станок для переработки")))

	var top_row := HBoxContainer.new()
	top_row.add_theme_constant_override("separation", 12)
	right.add_child(top_row)

	var in_col := VBoxContainer.new()
	in_col.add_theme_constant_override("separation", 6)
	top_row.add_child(in_col)
	var in_lbl := Label.new()
	in_lbl.text = "РАЗБОР"
	in_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	in_lbl.add_theme_font_size_override("font_size", 13)
	in_lbl.add_theme_color_override("font_color", Color(0.78, 0.86, 0.82))
	in_col.add_child(in_lbl)
	_rec_input_host = CenterContainer.new()
	_rec_input_host.custom_minimum_size = Vector2(78, 78)
	in_col.add_child(_rec_input_host)

	var prog_col := VBoxContainer.new()
	prog_col.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	prog_col.alignment = BoxContainer.ALIGNMENT_CENTER
	prog_col.add_theme_constant_override("separation", 6)
	top_row.add_child(prog_col)
	_rec_prog_lbl = Label.new()
	_rec_prog_lbl.text = "Нажмите на предмет в инвентаре слева, чтобы разобрать"
	_rec_prog_lbl.add_theme_font_size_override("font_size", 14)
	_rec_prog_lbl.add_theme_color_override("font_color", Color(0.74, 0.94, 0.86))
	prog_col.add_child(_rec_prog_lbl)
	var pbg := ColorRect.new()
	pbg.custom_minimum_size = Vector2(0, 14)
	pbg.color = Color(0.08, 0.10, 0.09, 0.95)
	prog_col.add_child(pbg)
	_rec_prog_fill = ColorRect.new()
	_rec_prog_fill.anchor_left = 0.0; _rec_prog_fill.anchor_top = 0.0; _rec_prog_fill.anchor_bottom = 1.0
	_rec_prog_fill.anchor_right = 0.0
	_rec_prog_fill.color = Color(0.24, 0.86, 0.78, 1.0)
	pbg.add_child(_rec_prog_fill)

	_rec_preview_box = VBoxContainer.new()
	_rec_preview_box.add_theme_constant_override("separation", 4)
	prog_col.add_child(_rec_preview_box)

	var out_hdr := HBoxContainer.new()
	out_hdr.add_theme_constant_override("separation", 10)
	right.add_child(out_hdr)
	var out_l := Label.new()
	out_l.text = "ГОТОВЫЕ РЕСУРСЫ"
	out_l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	out_l.add_theme_font_size_override("font_size", 14)
	out_l.add_theme_color_override("font_color", Color(0.84, 0.90, 0.86))
	out_hdr.add_child(out_l)
	_rec_collect_btn = _make_btn("◄ ЗАБРАТЬ ВСЁ", Vector2(150, 36), true, func() -> void:
		if _furniture_sys != null and _active_inv != null:
			var got := _furniture_sys.recycler_collect_output(_active_fid, _active_inv)
			if got > 0:
				EventBus.toast_requested.emit("Собрано ресурсов: %d" % got)
			_refresh_recycler_ui()
	)
	out_hdr.add_child(_rec_collect_btn)

	_rec_output_grid = GridContainer.new()
	_rec_output_grid.columns = 6
	_rec_output_grid.add_theme_constant_override("h_separation", 6)
	_rec_output_grid.add_theme_constant_override("v_separation", 6)
	right.add_child(_rec_output_grid)

	var sk_lbl := Label.new()
	sk_lbl.text = "НАВЫКИ ПЕРЕРАБОТКИ (Ур. 1–50)"
	sk_lbl.add_theme_font_size_override("font_size", 14)
	sk_lbl.add_theme_color_override("font_color", Color(0.76, 0.88, 0.84))
	right.add_child(sk_lbl)

	var sk_scroll := ScrollContainer.new()
	sk_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	sk_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	right.add_child(sk_scroll)
	_rec_skills_box = VBoxContainer.new()
	_rec_skills_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_rec_skills_box.add_theme_constant_override("separation", 6)
	sk_scroll.add_child(_rec_skills_box)

	_rec_root.add_child(LootDialogView.make_close_strip(close_all))


func open_recycler(furniture_sys: FurnSys, fid: String, inv: InventoryComp) -> void:
	_furniture_sys = furniture_sys
	_active_fid = fid
	_active_inv = inv
	_open_panel("recycler", _rec_root)
	_refresh_recycler_ui()


func _refresh_recycler_ui() -> void:
	if _furniture_sys == null or _active_inv == null:
		return
	_populate_inv_grid(_rec_inv_grid, _active_inv, func(idx: int) -> void:
		if _furniture_sys.recycler_insert_item(_active_fid, _active_inv, idx):
			_refresh_recycler_ui()
	)
	var rs := _furniture_sys.get_recycler_state(_active_fid)
	var cur_in := rs.get("input", {}) as Dictionary

	for ch in _rec_input_host.get_children():
		ch.queue_free()
	var in_btn := Button.new()
	in_btn.flat = true
	in_btn.custom_minimum_size = Vector2(74, 74)
	var vis := UiSpriteHelper.make_item_slot_visual(cur_in, Vector2(74, 74), not InventoryComp.is_slot_empty(cur_in), "workbench_recycling")
	vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
	in_btn.add_child(vis)
	in_btn.pressed.connect(func() -> void:
		if _furniture_sys.recycler_cancel_input(_active_fid, _active_inv):
			_refresh_recycler_ui()
	)
	_rec_input_host.add_child(in_btn)

	for ch in _rec_preview_box.get_children():
		ch.queue_free()
	if not InventoryComp.is_slot_empty(cur_in):
		var prev := _furniture_sys.get_recycler_preview(str(cur_in["item_id"]), int(cur_in.get("durability", -1)))
		var cat := str(prev.get("category", "other"))
		var ccfg := FurnSys.RECYCLER_CATEGORIES.get(cat, {}) as Dictionary
		var cname := AssetRegistry.tr_i2(str(ccfg.get("i2", "")), str(ccfg.get("fallback", cat)))
		var pl := Label.new()
		pl.text = "Категория: %s (Ур.%d)  •  +%d опыта" % [cname, int(prev.get("level", 1)), int(prev.get("xp_gain", 0))]
		pl.add_theme_font_size_override("font_size", 13)
		pl.add_theme_color_override("font_color", Color(0.84, 0.90, 0.86))
		_rec_preview_box.add_child(pl)
		var prow := HBoxContainer.new()
		prow.add_theme_constant_override("separation", 8)
		_rec_preview_box.add_child(prow)
		for o_v in (prev.get("outputs", []) as Array):
			var o := o_v as Dictionary
			var oiid := str(o["item_id"])
			var onm := str(ConfigDB.get_item(oiid).get("name", oiid))
			var ol := Label.new()
			ol.text = "%s: %d%%" % [onm, int(round(float(o["chance"]) * 100.0))]
			ol.add_theme_font_size_override("font_size", 12)
			ol.add_theme_color_override("font_color", Color(0.55, 0.94, 0.78))
			prow.add_child(ol)

	for ch in _rec_output_grid.get_children():
		ch.queue_free()
	var outs: Array = rs.get("outputs", []) as Array
	for j in range(FurnSys.RECYCLER_MAX_OUTPUT_SLOTS):
		var slot := (outs[j] as Dictionary) if (j < outs.size() and outs[j] is Dictionary) else {}
		_rec_output_grid.add_child(UiSpriteHelper.make_item_slot_visual(slot, Vector2(64, 64), false))
	_rec_collect_btn.disabled = outs.is_empty()

	for ch in _rec_skills_box.get_children():
		ch.queue_free()
	for cat_id in ["electronics", "firearms", "clothing", "mechanics", "other"]:
		var sk := _furniture_sys.get_recycler_skill(cat_id)
		var ccfg := FurnSys.RECYCLER_CATEGORIES[cat_id] as Dictionary
		var row := PanelContainer.new()
		row.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.13, 0.88), Color(0.24, 0.34, 0.32, 0.80), 1, 2))
		var rmg := MarginContainer.new()
		rmg.add_theme_constant_override("margin_left", 8); rmg.add_theme_constant_override("margin_right", 8)
		rmg.add_theme_constant_override("margin_top", 4); rmg.add_theme_constant_override("margin_bottom", 4)
		row.add_child(rmg)
		var hb := HBoxContainer.new()
		hb.add_theme_constant_override("separation", 8)
		rmg.add_child(hb)
		var ic := TextureRect.new()
		ic.custom_minimum_size = Vector2(28, 28)
		UiSpriteHelper.apply_sprite(ic, str(ccfg["icon"]))
		hb.add_child(ic)
		var vb := VBoxContainer.new()
		vb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		vb.add_theme_constant_override("separation", 3)
		hb.add_child(vb)
		var lvl := int(sk["level"])
		var xp := int(sk["xp"])
		var xpn := int(sk["xp_next"])
		var cname := AssetRegistry.tr_i2(str(ccfg["i2"]), str(ccfg["fallback"]))
		var lbl := Label.new()
		lbl.text = "%s — Ур. %d / %d (%s)" % [cname, lvl, FurnSys.RECYCLER_MAX_LEVEL, ("МАКС" if xpn <= 0 else ("%d/%d XP" % [xp, xpn]))]
		lbl.add_theme_font_size_override("font_size", 13)
		lbl.add_theme_color_override("font_color", Color.WHITE)
		vb.add_child(lbl)
		var bbg := ColorRect.new()
		bbg.custom_minimum_size = Vector2(0, 7)
		bbg.color = Color(0.07, 0.09, 0.08, 0.95)
		vb.add_child(bbg)
		var bf := ColorRect.new()
		bf.anchor_left = 0.0; bf.anchor_top = 0.0; bf.anchor_bottom = 1.0
		bf.anchor_right = 1.0 if xpn <= 0 else clampf(float(xp) / float(maxi(1, xpn)), 0.0, 1.0)
		bf.color = Color(0.28, 0.86, 0.72, 1.0)
		bbg.add_child(bf)
		_rec_skills_box.add_child(row)

	_update_recycler_progress_bar()


func _update_recycler_progress_bar() -> void:
	if _furniture_sys == null or _rec_prog_fill == null or _rec_prog_lbl == null:
		return
	var rs := _furniture_sys.get_recycler_state(_active_fid)
	var cur_in := rs.get("input", {}) as Dictionary
	if InventoryComp.is_slot_empty(cur_in):
		_rec_prog_fill.anchor_right = 0.0
		_rec_prog_lbl.text = "Нажмите на предмет в инвентаре слева, чтобы разобрать"
	else:
		var dur := maxf(1.0, float(rs.get("duration", 30.0)))
		var prog := clampf(float(rs.get("progress", 0.0)), 0.0, dur)
		_rec_prog_fill.anchor_right = clampf(prog / dur, 0.0, 1.0)
		var nm := str(ConfigDB.get_item(str(cur_in["item_id"])).get("name", cur_in["item_id"]))
		_rec_prog_lbl.text = "Переработка «%s» (×%d): осталось %.1f с" % [nm, int(cur_in.get("count", 1)), maxf(0.0, dur - prog)]


func _build_gunsmith_dialog() -> void:
	_gun_root = Control.new()
	_gun_root.name = "GunsmithModDialog"
	_gun_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_gun_root.visible = false
	add_child(_gun_root)
	_gun_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	var main_vb := VBoxContainer.new()
	main_vb.anchor_left = 0.035; main_vb.anchor_right = 0.91
	main_vb.anchor_top = 0.04; main_vb.anchor_bottom = 0.95
	main_vb.add_theme_constant_override("separation", 10)
	_gun_root.add_child(main_vb)
	main_vb.add_child(_make_header("workbench_gunsmith", AssetRegistry.tr_i2("inventory_stack_view_workbench_gunsmith_name", "Стол оружейника")))

	_gun_weapon_tabs = HBoxContainer.new()
	_gun_weapon_tabs.add_theme_constant_override("separation", 6)
	main_vb.add_child(_gun_weapon_tabs)

	var body := HBoxContainer.new()
	body.size_flags_vertical = Control.SIZE_EXPAND_FILL
	body.add_theme_constant_override("separation", 14)
	main_vb.add_child(body)

	var left_col := VBoxContainer.new()
	left_col.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	left_col.size_flags_stretch_ratio = 1.25
	left_col.add_theme_constant_override("separation", 8)
	body.add_child(left_col)

	_gun_slot_tabs = HBoxContainer.new()
	_gun_slot_tabs.add_theme_constant_override("separation", 6)
	left_col.add_child(_gun_slot_tabs)

	var mod_scroll := ScrollContainer.new()
	mod_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	mod_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	left_col.add_child(mod_scroll)
	_gun_mods_list = VBoxContainer.new()
	_gun_mods_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_gun_mods_list.add_theme_constant_override("separation", 8)
	mod_scroll.add_child(_gun_mods_list)

	var right_col := VBoxContainer.new()
	right_col.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	right_col.size_flags_stretch_ratio = 0.95
	right_col.add_theme_constant_override("separation", 10)
	body.add_child(right_col)

	var st_card := PanelContainer.new()
	st_card.size_flags_vertical = Control.SIZE_EXPAND_FILL
	st_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.13, 0.92), Color(0.28, 0.42, 0.40, 0.85), 1, 2))
	right_col.add_child(st_card)
	var smg := MarginContainer.new()
	smg.add_theme_constant_override("margin_left", 12); smg.add_theme_constant_override("margin_right", 12)
	smg.add_theme_constant_override("margin_top", 10); smg.add_theme_constant_override("margin_bottom", 10)
	st_card.add_child(smg)
	_gun_stats_box = VBoxContainer.new()
	_gun_stats_box.add_theme_constant_override("separation", 8)
	smg.add_child(_gun_stats_box)

	_gun_skill_box = PanelContainer.new()
	_gun_skill_box.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.24, 0.24, 0.94), Color(0.30, 0.84, 0.78, 0.90), 1, 2))
	right_col.add_child(_gun_skill_box)

	_gun_root.add_child(LootDialogView.make_close_strip(close_all))


func open_gunsmith(mod_sys: ModSys, inv: InventoryComp, weapon_id: String = "glock") -> void:
	_mod_sys = mod_sys
	_active_inv = inv
	_gun_weapon_id = weapon_id if weapon_id in ModSys.CORE_WEAPONS else "glock"
	var slots := ModSys.get_slots_for_weapon(_gun_weapon_id)
	_gun_slot_id = str(slots[0]) if not slots.is_empty() else "sight"
	_open_panel("gunsmith", _gun_root)
	_refresh_gunsmith_ui()


func _refresh_gunsmith_ui() -> void:
	if _mod_sys == null:
		return
	for ch in _gun_weapon_tabs.get_children():
		ch.queue_free()
	for wid_v in ModSys.CORE_WEAPONS:
		var wid := str(wid_v)
		var def := ConfigDB.get_item(wid)
		var nm := str(def.get("name", wid))
		var active := (wid == _gun_weapon_id)
		var wcap := wid
		var b := _make_btn(nm, Vector2(118, 40), active, func() -> void:
			_gun_weapon_id = wcap
			var sls := ModSys.get_slots_for_weapon(_gun_weapon_id)
			_gun_slot_id = str(sls[0]) if not sls.is_empty() else "sight"
			_refresh_gunsmith_ui()
		)
		_gun_weapon_tabs.add_child(b)

	for ch in _gun_slot_tabs.get_children():
		ch.queue_free()
	var slots := ModSys.get_slots_for_weapon(_gun_weapon_id)
	var eq_map := _mod_sys.get_equipped_mods(_gun_weapon_id)
	for sid_v in slots:
		var sid := str(sid_v)
		var active := (sid == _gun_slot_id)
		var has_eq := not str(eq_map.get(sid, "")).is_empty()
		var label := ModSys.get_slot_display_name(sid) + (" ✓" if has_eq else "")
		var scap := sid
		_gun_slot_tabs.add_child(_make_btn(label, Vector2(116, 36), active, func() -> void:
			_gun_slot_id = scap
			_refresh_gunsmith_ui()
		))

	for ch in _gun_mods_list.get_children():
		ch.queue_free()
	var mods := ModSys.get_mods_for_weapon_slot(_gun_weapon_id, _gun_slot_id)
	var cur_eq := str(eq_map.get(_gun_slot_id, ""))
	for mid in mods:
		var cfg := ModSys.MOD_CATALOG[mid] as Dictionary
		var unlocked := _mod_sys.is_blueprint_unlocked(mid)
		var assembled := _mod_sys.is_mod_assembled(mid)
		var equipped := (cur_eq == mid)
		var mcap := mid

		var card := PanelContainer.new()
		var bd := Color(0.28, 0.92, 0.80, 1.0) if equipped else Color(0.28, 0.36, 0.34, 0.85)
		card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), bd, 2 if equipped else 1, 2))
		var mg := MarginContainer.new()
		mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
		mg.add_theme_constant_override("margin_top", 8); mg.add_theme_constant_override("margin_bottom", 8)
		card.add_child(mg)
		var hb := HBoxContainer.new()
		hb.add_theme_constant_override("separation", 10)
		mg.add_child(hb)

		var ic := TextureRect.new()
		ic.custom_minimum_size = Vector2(54, 54)
		UiSpriteHelper.apply_sprite(ic, str(cfg.get("icon", "Icon_Weapon_mod")))
		hb.add_child(ic)

		var mid_vb := VBoxContainer.new()
		mid_vb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		mid_vb.add_theme_constant_override("separation", 3)
		hb.add_child(mid_vb)

		var tl := Label.new()
		tl.text = ModSys.get_mod_display_name(mid)
		tl.add_theme_font_size_override("font_size", 16)
		tl.add_theme_color_override("font_color", Color.WHITE)
		if UiSpriteHelper.font_bold() != null:
			tl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		mid_vb.add_child(tl)

		var cost_parts: Array[String] = []
		if not assembled:
			for ing_v in (cfg.get("cost", []) as Array):
				var ing := ing_v as Dictionary
				var iid := str(ing["item_id"])
				var need := int(ing["count"])
				var have := _active_inv.count_item(iid) if _active_inv != null else 0
				cost_parts.append("%s %d/%d" % [str(ConfigDB.get_item(iid).get("name", iid)), have, need])
		var sub := Label.new()
		sub.text = "Установлен" if equipped else ("Собран (готов к установке)" if assembled else ("Требуется чертёж" if not unlocked else ("Сборка: " + ", ".join(cost_parts))))
		sub.autowrap_mode = TextServer.AUTOWRAP_WORD
		sub.add_theme_font_size_override("font_size", 12)
		sub.add_theme_color_override("font_color", Color(0.55, 0.94, 0.78) if (equipped or assembled) else Color(0.78, 0.82, 0.80))
		mid_vb.add_child(sub)

		var sk_id := str(cfg.get("active_skill", ""))
		if not sk_id.is_empty():
			var skl := Label.new()
			skl.text = "★ Активный навык: %s" % ModSys.get_skill_display_name(sk_id)
			skl.add_theme_font_size_override("font_size", 12)
			skl.add_theme_color_override("font_color", Color(0.98, 0.82, 0.34))
			mid_vb.add_child(skl)

		var btn_txt := "СНЯТЬ" if equipped else ("УСТАНОВИТЬ" if assembled else ("СОБРАТЬ" if unlocked else "ИЗУЧИТЬ"))
		var btn_enabled := true
		if unlocked and not assembled:
			btn_enabled = bool(_mod_sys.can_assemble_mod(mid, _active_inv)["ok"])
		hb.add_child(_make_btn(btn_txt, Vector2(124, 42), not equipped, func() -> void:
			if not _mod_sys.is_blueprint_unlocked(mcap):
				_mod_sys.unlock_blueprint(mcap)
			elif not _mod_sys.is_mod_assembled(mcap):
				if _mod_sys.assemble_mod(mcap, _active_inv):
					_mod_sys.equip_mod(_gun_weapon_id, mcap)
			else:
				_mod_sys.toggle_mod(_gun_weapon_id, mcap)
			_refresh_gunsmith_ui()
		, btn_enabled))
		_gun_mods_list.add_child(card)

	for ch in _gun_stats_box.get_children():
		ch.queue_free()
	var base_def := ConfigDB.get_item(_gun_weapon_id)
	var mod_def := _mod_sys.compute_modified_stats(_gun_weapon_id, base_def)
	var st_hdr := Label.new()
	st_hdr.text = "ХАРАКТЕРИСТИКИ: %s (ДО → ПОСЛЕ)" % str(base_def.get("name", _gun_weapon_id)).to_upper()
	st_hdr.add_theme_font_size_override("font_size", 15)
	st_hdr.add_theme_color_override("font_color", Color(0.68, 0.94, 0.86))
	if UiSpriteHelper.font_bold() != null:
		st_hdr.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_gun_stats_box.add_child(st_hdr)

	var base_spd := float(base_def.get("attack_speed", 1.0 / maxf(0.05, float(base_def.get("cooldown", 0.5)))))
	var stat_rows := [
		["Урон", float(base_def.get("damage", 10)), float(mod_def.get("damage", 10)), 100.0, "%.0f"],
		["Шанс крита", float(base_def.get("crit_chance", 0.05)) * 100.0, float(mod_def.get("crit_chance", 0.05)) * 100.0, 50.0, "%.0f%%"],
		["Множ. крита", float(base_def.get("crit_mult", 1.5)), float(mod_def.get("crit_mult", 1.5)), 2.5, "x%.2f"],
		["Скорость", base_spd, float(mod_def.get("attack_speed", base_spd)), 10.0, "%.2f/с"],
		["Дальность", float(base_def.get("range", 1.8)), float(mod_def.get("range", 1.8)), 14.0, "%.1f м"],
		["Прочность", float(base_def.get("durability", 100)), float(mod_def.get("durability", 100)), 200.0, "%.0f"],
		["Стабильность", float(base_def.get("spread_stability", 0.0)) * 100.0, float(mod_def.get("spread_stability", 0.0)) * 100.0, 100.0, "%.0f%%"],
	]
	for sr in stat_rows:
		_gun_stats_box.add_child(_make_stat_compare_row(str(sr[0]), float(sr[1]), float(sr[2]), float(sr[3]), str(sr[4])))

	for ch in _gun_skill_box.get_children():
		ch.queue_free()
	var smg2 := MarginContainer.new()
	smg2.add_theme_constant_override("margin_left", 12); smg2.add_theme_constant_override("margin_right", 12)
	smg2.add_theme_constant_override("margin_top", 8); smg2.add_theme_constant_override("margin_bottom", 8)
	_gun_skill_box.add_child(smg2)
	var svb := VBoxContainer.new()
	svb.add_theme_constant_override("separation", 4)
	smg2.add_child(svb)
	var sk := _mod_sys.get_active_skill_for_weapon(_gun_weapon_id)
	var sk_title := Label.new()
	var sk_desc := Label.new()
	sk_desc.autowrap_mode = TextServer.AUTOWRAP_WORD
	if sk.is_empty():
		sk_title.text = "АКТИВНЫЙ НАВЫК: НЕ УСТАНОВЛЕН"
		sk_title.add_theme_color_override("font_color", Color(0.72, 0.78, 0.76))
		sk_desc.text = "Установите редкую модификацию со значком ★, чтобы открыть активный навык оружия."
		sk_desc.add_theme_color_override("font_color", Color(0.68, 0.74, 0.72))
	else:
		sk_title.text = "★ АКТИВНЫЙ НАВЫК: %s (КД %.0f с)" % [ModSys.get_skill_display_name(str(sk["id"])).to_upper(), float(sk["cooldown"])]
		sk_title.add_theme_color_override("font_color", Color(0.98, 0.86, 0.36))
		sk_desc.text = str(sk["desc"])
		sk_desc.add_theme_color_override("font_color", Color(0.90, 0.96, 0.92))
	sk_title.add_theme_font_size_override("font_size", 14)
	if UiSpriteHelper.font_bold() != null:
		sk_title.add_theme_font_override("font", UiSpriteHelper.font_bold())
	sk_desc.add_theme_font_size_override("font_size", 13)
	svb.add_child(sk_title)
	svb.add_child(sk_desc)


func _make_stat_compare_row(label: String, before_v: float, after_v: float, max_v: float, fmt: String) -> VBoxContainer:
	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 3)
	var top := HBoxContainer.new()
	vb.add_child(top)
	var l := Label.new()
	l.text = label
	l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	l.add_theme_font_size_override("font_size", 13)
	l.add_theme_color_override("font_color", Color(0.84, 0.88, 0.86))
	top.add_child(l)
	var diff := after_v - before_v
	var vl := Label.new()
	vl.text = (fmt % before_v) + " → " + (fmt % after_v)
	vl.add_theme_font_size_override("font_size", 13)
	vl.add_theme_color_override("font_color", Color(0.42, 0.96, 0.66) if diff > 0.001 else (Color(0.95, 0.40, 0.34) if diff < -0.001 else Color(0.84, 0.88, 0.86)))
	if UiSpriteHelper.font_bold() != null:
		vl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	top.add_child(vl)

	var bg := ColorRect.new()
	bg.custom_minimum_size = Vector2(0, 8)
	bg.color = Color(0.07, 0.09, 0.08, 0.95)
	vb.add_child(bg)
	var after_fill := ColorRect.new()
	after_fill.anchor_left = 0.0; after_fill.anchor_top = 0.0; after_fill.anchor_bottom = 1.0
	after_fill.anchor_right = clampf(after_v / maxf(0.01, max_v), 0.0, 1.0)
	after_fill.color = Color(0.28, 0.90, 0.66, 0.95) if diff >= 0.0 else Color(0.92, 0.38, 0.32, 0.95)
	bg.add_child(after_fill)
	var base_fill := ColorRect.new()
	base_fill.anchor_left = 0.0; base_fill.anchor_top = 0.0; base_fill.anchor_bottom = 1.0
	base_fill.anchor_right = clampf(minf(before_v, after_v) / maxf(0.01, max_v), 0.0, 1.0)
	base_fill.color = Color(0.24, 0.56, 0.56, 1.0)
	bg.add_child(base_fill)
	return vb


func _build_acid_bath_dialog() -> void:
	_acid_root = Control.new()
	_acid_root.name = "AcidBathDialog"
	_acid_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_acid_root.visible = false
	add_child(_acid_root)
	_acid_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_acid_inv_grid = _make_left_inv_host(_acid_root)

	var right := VBoxContainer.new()
	right.anchor_left = 0.465; right.anchor_right = 0.91
	right.anchor_top = 0.045; right.anchor_bottom = 0.945
	right.add_theme_constant_override("separation", 10)
	_acid_root.add_child(right)
	right.add_child(_make_header("workbench_bath", AssetRegistry.tr_i2("ui_acid_bath_dialog_caption", "Кислотная ванна")))

	_acid_status_lbl = Label.new()
	_acid_status_lbl.add_theme_font_size_override("font_size", 15)
	_acid_status_lbl.add_theme_color_override("font_color", Color(0.76, 0.94, 0.86))
	right.add_child(_acid_status_lbl)

	var cons_row := HBoxContainer.new()
	cons_row.add_theme_constant_override("separation", 10)
	right.add_child(cons_row)

	var acid_card := PanelContainer.new()
	acid_card.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	acid_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), Color(0.28, 0.44, 0.40, 0.85), 1, 2))
	cons_row.add_child(acid_card)
	var avb := VBoxContainer.new()
	avb.add_theme_constant_override("separation", 6)
	acid_card.add_child(avb)
	_acid_acid_lbl = Label.new()
	_acid_acid_lbl.add_theme_font_size_override("font_size", 14)
	avb.add_child(_acid_acid_lbl)
	_acid_add_acid_btn = _make_btn("+ СЕРНАЯ КИСЛОТА", Vector2(0, 38), true, func() -> void:
		if _furniture_sys != null and _active_inv != null:
			_furniture_sys.acid_bath_add_consumable(_active_fid, _active_inv, "sulphuric_acid", 1)
			_refresh_acid_bath_ui()
	)
	avb.add_child(_acid_add_acid_btn)

	var filt_card := PanelContainer.new()
	filt_card.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	filt_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), Color(0.28, 0.44, 0.40, 0.85), 1, 2))
	cons_row.add_child(filt_card)
	var fvb := VBoxContainer.new()
	fvb.add_theme_constant_override("separation", 6)
	filt_card.add_child(fvb)
	_acid_filter_lbl = Label.new()
	_acid_filter_lbl.add_theme_font_size_override("font_size", 14)
	fvb.add_child(_acid_filter_lbl)
	var fbg := ColorRect.new()
	fbg.custom_minimum_size = Vector2(0, 8)
	fbg.color = Color(0.07, 0.09, 0.08, 0.95)
	fvb.add_child(fbg)
	_acid_filter_fill = ColorRect.new()
	_acid_filter_fill.anchor_left = 0.0; _acid_filter_fill.anchor_top = 0.0; _acid_filter_fill.anchor_bottom = 1.0
	_acid_filter_fill.anchor_right = 0.0
	_acid_filter_fill.color = Color(0.32, 0.84, 0.92, 1.0)
	fbg.add_child(_acid_filter_fill)
	_acid_add_filter_btn = _make_btn("+ ВОЗДУШНЫЙ ФИЛЬТР", Vector2(0, 38), true, func() -> void:
		if _furniture_sys != null and _active_inv != null:
			_furniture_sys.acid_bath_add_consumable(_active_fid, _active_inv, "air_filter", 1)
			_refresh_acid_bath_ui()
	)
	fvb.add_child(_acid_add_filter_btn)

	_acid_insert_box_btn = _make_btn("ПОМЕСТИТЬ ЗАРАЖЁННЫЙ ЯЩИК", Vector2(0, 44), true, func() -> void:
		if _furniture_sys != null and _active_inv != null:
			if _furniture_sys.acid_bath_insert_box_from_inv(_active_fid, _active_inv):
				_refresh_acid_bath_ui()
	)
	right.add_child(_acid_insert_box_btn)

	_acid_prog_lbl = Label.new()
	_acid_prog_lbl.add_theme_font_size_override("font_size", 14)
	_acid_prog_lbl.add_theme_color_override("font_color", Color(0.68, 0.96, 0.78))
	right.add_child(_acid_prog_lbl)
	var abg := ColorRect.new()
	abg.custom_minimum_size = Vector2(0, 14)
	abg.color = Color(0.07, 0.09, 0.08, 0.95)
	right.add_child(abg)
	_acid_prog_fill = ColorRect.new()
	_acid_prog_fill.anchor_left = 0.0; _acid_prog_fill.anchor_top = 0.0; _acid_prog_fill.anchor_bottom = 1.0
	_acid_prog_fill.anchor_right = 0.0
	_acid_prog_fill.color = Color(0.38, 0.92, 0.42, 1.0)
	abg.add_child(_acid_prog_fill)

	var loot_hdr := HBoxContainer.new()
	right.add_child(loot_hdr)
	var ll := Label.new()
	ll.text = "ОЧИЩЕННЫЙ ЭЛИТНЫЙ ЯЩИК"
	ll.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	ll.add_theme_font_size_override("font_size", 14)
	ll.add_theme_color_override("font_color", Color(0.84, 0.90, 0.86))
	loot_hdr.add_child(ll)
	_acid_collect_btn = _make_btn("◄ ЗАБРАТЬ ВСЁ", Vector2(150, 38), true, func() -> void:
		if _furniture_sys != null and _active_inv != null:
			var got := _furniture_sys.acid_bath_collect_loot(_active_fid, _active_inv)
			if got > 0:
				EventBus.toast_requested.emit("Забрано элитных предметов: %d" % got)
			_refresh_acid_bath_ui()
	)
	loot_hdr.add_child(_acid_collect_btn)

	_acid_loot_grid = GridContainer.new()
	_acid_loot_grid.columns = 5
	_acid_loot_grid.add_theme_constant_override("h_separation", 6)
	_acid_loot_grid.add_theme_constant_override("v_separation", 6)
	right.add_child(_acid_loot_grid)

	_acid_root.add_child(LootDialogView.make_close_strip(close_all))


func open_acid_bath(furniture_sys: FurnSys, fid: String, inv: InventoryComp) -> void:
	_furniture_sys = furniture_sys
	_active_fid = fid
	_active_inv = inv
	_open_panel("acid_bath", _acid_root)
	_refresh_acid_bath_ui()


func _refresh_acid_bath_ui() -> void:
	if _furniture_sys == null or _active_inv == null:
		return
	_populate_inv_grid(_acid_inv_grid, _active_inv)
	var ab := _furniture_sys.get_acid_bath_state(_active_fid)
	var acid_n := int(ab.get("acid_count", 0))
	var filt_n := int(ab.get("filter_count", 0))
	var cleaning := bool(ab.get("cleaning", false))
	var ready := bool(ab.get("cleaned_ready", false))
	var has_box := bool(ab.get("has_infected_box", false))

	_acid_acid_lbl.text = "Кислота в ванне: %d  (в рюкзаке: %d)" % [acid_n, _active_inv.count_item("sulphuric_acid")]
	_acid_filter_lbl.text = "Фильтры: %d  (в рюкзаке: %d)" % [filt_n, _active_inv.count_item("air_filter")]
	_acid_add_acid_btn.disabled = _active_inv.count_item("sulphuric_acid") <= 0
	_acid_add_filter_btn.disabled = _active_inv.count_item("air_filter") <= 0
	_acid_insert_box_btn.disabled = cleaning or ready or has_box or _active_inv.count_item("infected_box") <= 0

	if ready:
		_acid_status_lbl.text = AssetRegistry.tr_i2("ui_acid_bath_finished_use", "Заберите всё из очищенного ящика")
	elif cleaning:
		_acid_status_lbl.text = AssetRegistry.tr_i2("ui_acid_bath_box_cleaning", "Зараженный ящик очищается")
	elif has_box:
		_acid_status_lbl.text = "Ящик загружен — добавьте серную кислоту и воздушный фильтр!"
	else:
		_acid_status_lbl.text = AssetRegistry.tr_i2("ui_acid_bath_simple_use", "Требуется зараженный ящик")

	for ch in _acid_loot_grid.get_children():
		ch.queue_free()
	var cleaned: Array = ab.get("cleaned_items", []) as Array
	for i in range(maxi(10, cleaned.size())):
		var slot := (cleaned[i] as Dictionary) if (i < cleaned.size() and cleaned[i] is Dictionary) else {}
		_acid_loot_grid.add_child(UiSpriteHelper.make_item_slot_visual(slot, Vector2(66, 66), false))
	_acid_collect_btn.disabled = not ready or cleaned.is_empty()
	_update_acid_bath_progress()


func _update_acid_bath_progress() -> void:
	if _furniture_sys == null or _acid_prog_fill == null:
		return
	var ab := _furniture_sys.get_acid_bath_state(_active_fid)
	var dur := maxf(1.0, float(ab.get("duration", FurnSys.ACID_BATH_CLEAN_DURATION)))
	var prog := clampf(float(ab.get("progress", 0.0)), 0.0, dur)
	var cleaning := bool(ab.get("cleaning", false))
	var ready := bool(ab.get("cleaned_ready", false))
	_acid_filter_fill.anchor_right = clampf(float(ab.get("filter_charge", 0.0)), 0.0, 1.0)
	if ready:
		_acid_prog_fill.anchor_right = 1.0
		_acid_prog_lbl.text = "Очистка завершена! Откройте и заберите элитный лут."
	elif cleaning:
		_acid_prog_fill.anchor_right = clampf(prog / dur, 0.0, 1.0)
		_acid_prog_lbl.text = "%s: %.1f с" % [AssetRegistry.tr_i2("ui_acid_bath_dialog_label", "До очистки осталось"), maxf(0.0, dur - prog)]
	else:
		_acid_prog_fill.anchor_right = 0.0
		_acid_prog_lbl.text = "Ванна готова к очистке."


func _process(_delta: float) -> void:
	if _active_panel == "recycler":
		_update_recycler_progress_bar()
	elif _active_panel == "acid_bath":
		_update_acid_bath_progress()
