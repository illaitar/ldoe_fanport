class_name BaseAdvancedViews
extends CanvasLayer

const FurnSys = preload("res://src/gameplay/BaseFurnitureSystem.gd")
const ModSys = preload("res://src/gameplay/WeaponModSystem.gd")
const RECYCLER_PREFAB: String = "d3aad6e15bb748a2fc1110c34f1d9b1b/RecyclingPanel"
const ACID_BATH_PREFAB: String = "24dff0d232a49b9f09d79c7eb78473c1/AcidBathPanel"
const WEAPON_TABLE_PREFAB: String = "86a0cd85109d5cddfc573e36df2539d0/WeaponTableDialog"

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
var _rec_built: UnityUiBuilder.BuiltUi = null
var _rec_list_panel: Control = null
var _rec_skip_lbl: Label = null

var _gun_root: Control = null
var _gun_built: UnityUiBuilder.BuiltUi = null
var _gun_weapon_tabs: HBoxContainer = null
var _gun_slot_tabs: HBoxContainer = null
var _gun_mods_list: VBoxContainer = null
var _gun_stats_box: VBoxContainer = null
var _gun_showcase_icon: TextureRect = null
var _gun_showcase_title: Label = null
var _gun_showcase_dps: Label = null
var _gun_skill_box: PanelContainer = null
var _gun_weapon_id: String = "glock"
var _gun_slot_id: String = "sight"

var _acid_root: Control = null
var _acid_inv_grid: GridContainer = null
var _acid_built: UnityUiBuilder.BuiltUi = null
var _acid_skip_lbl: Label = null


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
	b.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.16, 0.19, 0.18, 0.88), Color(0.32, 0.36, 0.35, 0.76), 1, 2))
	b.add_theme_font_size_override("font_size", 14)
	b.add_theme_color_override("font_color", Color(0.94, 0.97, 0.95))
	b.add_theme_color_override("font_disabled_color", Color(0.72, 0.78, 0.76, 0.92))
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b


func _make_left_inv_host(parent: Control) -> GridContainer:
	var left := VBoxContainer.new()
	left.anchor_left = 0.035; left.anchor_right = 0.035
	left.offset_left = 0.0; left.offset_right = 360.0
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
	var cap := inv.get_capacity()
	for i in range(maxi(25, cap)):
		if i < cap:
			var slot := inv.get_slot(i)
			var cell := StationInvDragSlot.new()
			cell.setup(i, slot, on_click)
			grid.add_child(cell)
		else:
			var locked := UiSpriteHelper.make_item_slot_visual({}, Vector2(68, 68), false)
			locked.modulate = Color(0.55, 0.58, 0.54, 0.42)
			grid.add_child(locked)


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
	inv_scroll.name = "FurnInvScroll"
	inv_scroll.custom_minimum_size = Vector2(0, 62)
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
	grow.add_child(_make_arrow_btn("left", func() -> void: _step_target_grid(-1, 0)))
	grow.add_child(_make_arrow_btn("right", func() -> void: _step_target_grid(1, 0)))
	grow.add_child(_make_arrow_btn("up", func() -> void: _step_target_grid(0, -1)))
	grow.add_child(_make_arrow_btn("down", func() -> void: _step_target_grid(0, 1)))
	grow.add_child(_make_btn("ПОВЕРНУТЬ 90°", Vector2(146, 36), true, func() -> void:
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
	_furn_grid_lbl.text = "Клетка базы: %d, %d  •  Пол: Ур. %d  •  Поворот: %d°  •  %s" % [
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
		empty_l.text = "Нет созданной мебели в инвентаре."
		empty_l.add_theme_font_size_override("font_size", 13)
		empty_l.add_theme_color_override("font_color", Color(0.68, 0.72, 0.70))
		_furn_inv_list.add_child(empty_l)

	for fid_v in _furniture_sys.furniture.keys():
		var fid := str(fid_v)
		var entry := _furniture_sys.furniture[fid] as Dictionary
		var kind := str(entry["kind"])
		var cfg := FurnSys.FURNITURE_CATALOG.get(kind, {}) as Dictionary
		var sub := "Клетка %d, %d • %d°" % [int(entry["gx"]), int(entry["gz"]), int(entry.get("rot_step", 0)) * 90]
		if str(cfg.get("role", "")) == "chest":
			sub += " • Ур. %d (%d/%d)" % [int(entry.get("chest_tier", 1)), _furniture_sys.get_chest_items(fid).size(), _furniture_sys.get_chest_capacity(fid)]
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
	arow.add_child(_make_btn("ПЕРЕНЕСТИ В (%d, %d)" % [_furn_target_grid.x, _furn_target_grid.y], Vector2(174, 40), true, func() -> void:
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
		var up_chk := _furniture_sys.can_upgrade_chest(fid_cap, _active_inv)
		var up_card := PanelContainer.new()
		up_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.16, 0.15, 0.94), Color(0.26, 0.74, 0.70, 0.85) if bool(up_chk["ok"]) else Color(0.30, 0.36, 0.34, 0.85), 1, 2))
		_furn_detail_box.add_child(up_card)
		var umg := MarginContainer.new()
		umg.add_theme_constant_override("margin_left", 12); umg.add_theme_constant_override("margin_right", 12)
		umg.add_theme_constant_override("margin_top", 10); umg.add_theme_constant_override("margin_bottom", 10)
		up_card.add_child(umg)
		var uvb := VBoxContainer.new()
		uvb.add_theme_constant_override("separation", 8)
		umg.add_child(uvb)

		var utl := Label.new()
		utl.text = "УЛУЧШЕНИЕ ХРАНИЛИЩА (Ур. %d / 4 — %d ячеек)" % [tier, _furniture_sys.get_chest_capacity(fid_cap)]
		utl.add_theme_font_size_override("font_size", 16)
		utl.add_theme_color_override("font_color", Color(0.62, 0.96, 0.86))
		if UiSpriteHelper.font_bold() != null:
			utl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		uvb.add_child(utl)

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
	_rec_root.name = "ApkRecyclerDialog"
	_rec_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_rec_root.visible = false
	add_child(_rec_root)
	_rec_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_rec_inv_grid = _make_left_inv_host(_rec_root)

	var right_host := Control.new()
	right_host.anchor_left = 0.47; right_host.anchor_right = 0.915
	right_host.anchor_top = 0.02; right_host.anchor_bottom = 0.98
	_rec_root.add_child(right_host)

	_rec_built = UnityUiBuilder.build_from_pack(
		RECYCLER_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _rec_built != null and _rec_built.root != null:
		UnityUiBuilder.activate_dialog(_rec_built.root)
		right_host.add_child(_rec_built.root)
		for hide_nm in ["UpgradeButton", "AdsButton", "LabelNotify", "ListPanel", "Tip"]:
			var hn := _rec_built.find_first(hide_nm)
			if hn != null:
				hn.visible = false
		var rec_tp := _rec_built.find_first("TitlePanel")
		if rec_tp != null:
			var r_tic := rec_tp.get_node_or_null("Icon") as Control
			if r_tic != null:
				r_tic.offset_left += 16.0; r_tic.offset_right += 16.0
		var rec_hdr := _rec_built.find_first("Header")
		if rec_hdr != null:
			rec_hdr.offset_left += 16.0
			rec_hdr.offset_right = rec_hdr.offset_left + 452.0
			var rec_tl := UnityUiBuilder.find_label(rec_hdr)
			if rec_tl != null:
				rec_tl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				rec_tl.offset_left = 12.0
				rec_tl.offset_right = -12.0
				rec_tl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
				rec_tl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		# Hide stray vertical grey bar behind 00:00 timer!
		var rec_timer_p := _rec_built.find_first("TimerPanel")
		if rec_timer_p != null:
			rec_timer_p.self_modulate = Color(0.0, 0.0, 0.0, 0.0)
			for ch_t in rec_timer_p.get_children():
				if ch_t is Control and not (ch_t is Label) and ch_t.name != "Timer":
					(ch_t as Control).visible = false
		_rec_list_panel = _rec_built.find_first("ListPanel")
		var list_btn := UnityUiBuilder.get_button(_rec_built.find_first("ListButton"))
		if list_btn != null:
			list_btn.pressed.connect(func() -> void:
				if _rec_list_panel != null:
					_rec_list_panel.visible = not _rec_list_panel.visible
			)
		var mat_cell := _rec_built.find_first("MaterialCell")
		if mat_cell != null:
			_add_station_slot_frame(mat_cell, 999)
			var mat_tip := UnityUiBuilder.find_label(mat_cell)
			if mat_tip != null:
				mat_tip.add_theme_color_override("font_color", Color(0.78, 0.84, 0.82))
			var drop := StationDropOverlay.new()
			drop.setup(
				func(inv_idx: int) -> void:
					if _furniture_sys != null and _active_inv != null and _furniture_sys.recycler_insert_item(_active_fid, _active_inv, inv_idx):
						_refresh_recycler_ui(),
				func() -> void:
					if _furniture_sys != null and _active_inv != null and _furniture_sys.recycler_cancel_input(_active_fid, _active_inv):
						_refresh_recycler_ui()
			)
			mat_cell.add_child(drop)
		var out_p := _rec_built.find_first("Output")
		if out_p != null:
			for cnm in ["Cell", "Cell (1)", "Cell (2)", "Cell (3)"]:
				var oc := UnityUiBuilder.find_node(out_p, cnm)
				if oc != null:
					_add_station_slot_frame(oc, 3)
					var ob := Button.new()
					ob.flat = true
					ob.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					ob.pressed.connect(_collect_recycler_outputs)
					oc.add_child(ob)
		var skip_ctrl := _rec_built.find_first("SkipButton")
		if skip_ctrl != null:
			# ButtonsPanel holds AdsButton (hidden) + SkipButton: center SkipButton directly across ButtonsPanel!
			var bp_rec := skip_ctrl.get_parent() as Control
			if bp_rec != null:
				bp_rec.anchor_left = 0.0; bp_rec.anchor_right = 1.0
				bp_rec.offset_left = 0.0; bp_rec.offset_right = 0.0
			skip_ctrl.anchor_left = 0.5; skip_ctrl.anchor_right = 0.5
			skip_ctrl.offset_left = -124.0; skip_ctrl.offset_right = 124.0
			var pr := UnityUiBuilder.find_node(skip_ctrl, "Price")
			if pr != null: pr.visible = false
			_rec_skip_lbl = UnityUiBuilder.find_node(skip_ctrl, "Text") as Label
			if _rec_skip_lbl != null:
				_rec_skip_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_rec_skip_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				_rec_skip_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_rec_skip_lbl.add_theme_color_override("font_color", Color(0.90, 0.98, 0.96))
				if UiSpriteHelper.font_bold() != null:
					_rec_skip_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
			var sb := UnityUiBuilder.get_button(skip_ctrl)
			if sb != null:
				sb.pressed.connect(_on_recycler_action_btn)

	_rec_root.add_child(LootDialogView.make_close_strip(close_all))


func _collect_recycler_outputs() -> void:
	if _furniture_sys == null or _active_inv == null:
		return
	var got := _furniture_sys.recycler_collect_output(_active_fid, _active_inv)
	if got > 0:
		EventBus.toast_requested.emit("Собрано ресурсов: %d" % got)
	_refresh_recycler_ui()


func _on_recycler_action_btn() -> void:
	if _furniture_sys == null or _active_inv == null:
		return
	var rs := _furniture_sys.get_recycler_state(_active_fid)
	var outs: Array = rs.get("outputs", []) as Array
	if not outs.is_empty():
		_collect_recycler_outputs()
		return
	var cur_in := rs.get("input", {}) as Dictionary
	if not InventoryComp.is_slot_empty(cur_in):
		_furniture_sys.recycler_tick(_active_fid, 9999.0)
		_refresh_recycler_ui()


func open_recycler(furniture_sys: FurnSys, fid: String, inv: InventoryComp) -> void:
	_furniture_sys = furniture_sys
	_active_fid = fid
	_active_inv = inv
	_open_panel("recycler", _rec_root)
	_refresh_recycler_ui()


func _refresh_recycler_ui() -> void:
	if _furniture_sys == null or _active_inv == null or _rec_built == null:
		return
	_populate_inv_grid(_rec_inv_grid, _active_inv, func(idx: int) -> void:
		if _furniture_sys.recycler_insert_item(_active_fid, _active_inv, idx):
			_refresh_recycler_ui()
	)
	var rs := _furniture_sys.get_recycler_state(_active_fid)
	var cur_in := rs.get("input", {}) as Dictionary
	var has_in := not InventoryComp.is_slot_empty(cur_in)

	var mat_cell := _rec_built.find_first("MaterialCell")
	if mat_cell != null:
		var ic := UnityUiBuilder.find_node(mat_cell, "Icon") as TextureRect
		var amt := UnityUiBuilder.find_node(mat_cell, "Amount") as Label
		var tip := UnityUiBuilder.find_node(mat_cell, "Tip")
		var rec_anim := UnityUiBuilder.find_node(mat_cell, "Recycling")
		if ic != null:
			ic.visible = has_in
			if has_in: UiSpriteHelper.apply_item_icon(ic, str(cur_in["item_id"]))
		if amt != null:
			amt.visible = has_in
			amt.text = str(int(cur_in.get("count", 1)))
		if tip != null: tip.visible = not has_in
		if rec_anim != null: rec_anim.visible = has_in

	var prev := _furniture_sys.get_recycler_preview(str(cur_in.get("item_id", "")), int(cur_in.get("durability", -1))) if has_in else {}
	var prev_outs: Array = prev.get("outputs", []) as Array
	var outs: Array = rs.get("outputs", []) as Array
	var out_p := _rec_built.find_first("Output")
	if out_p != null:
		var cnames := ["Cell", "Cell (1)", "Cell (2)", "Cell (3)"]
		for i in range(4):
			var oc := UnityUiBuilder.find_node(out_p, cnames[i])
			if oc == null: continue
			var ic := UnityUiBuilder.find_node(oc, "ItemIcon") as TextureRect
			var cnt := UnityUiBuilder.find_node(oc, "Count") as Label
			var ch_l := UnityUiBuilder.find_node(oc, "Chance") as Label
			if i < outs.size() and outs[i] is Dictionary and not InventoryComp.is_slot_empty(outs[i] as Dictionary):
				var sl := outs[i] as Dictionary
				if ic != null: ic.visible = true; UiSpriteHelper.apply_item_icon(ic, str(sl["item_id"]))
				if cnt != null: cnt.visible = true; cnt.text = str(int(sl.get("count", 1)))
				if ch_l != null: ch_l.visible = true; ch_l.text = "ГОТОВО"
			elif i < prev_outs.size():
				var po := prev_outs[i] as Dictionary
				if ic != null: ic.visible = true; UiSpriteHelper.apply_item_icon(ic, str(po["item_id"]))
				if cnt != null: cnt.visible = false
				if ch_l != null: ch_l.visible = true; ch_l.text = "%d%%" % int(round(float(po["chance"]) * 100.0))
			else:
				if ic != null: ic.visible = false
				if cnt != null: cnt.visible = false
				if ch_l != null: ch_l.visible = false

	# Active category scale bar
	var act_cat := str(prev.get("category", "electronics"))
	var sk := _furniture_sys.get_recycler_skill(act_cat)
	var ccfg := FurnSys.RECYCLER_CATEGORIES.get(act_cat, FurnSys.RECYCLER_CATEGORIES["electronics"]) as Dictionary
	var sc_panel := _rec_built.find_first("ScalePanel")
	if sc_panel != null:
		var sc_root := UnityUiBuilder.find_node(sc_panel, "Scale")
		if sc_root != null:
			var nm_l := sc_root.get_node_or_null("Name") as Label
			if nm_l == null: nm_l = UnityUiBuilder.find_node(sc_root, "Name") as Label
			var lv_l := sc_root.get_node_or_null("Level") as Label
			var ic_s := sc_root.get_node_or_null("Icon") as TextureRect
			if ic_s == null: ic_s = UnityUiBuilder.find_node(sc_root, "Icon") as TextureRect
			var bar := sc_root.get_node_or_null("Bar") as Control
			if bar == null: bar = UnityUiBuilder.find_node(sc_root, "Bar")
			if nm_l != null:
				nm_l.text = AssetRegistry.tr_i2(str(ccfg["i2"]), str(ccfg["fallback"]))
				nm_l.add_theme_color_override("font_color", Color(0.92, 0.96, 0.94))
			if lv_l != null:
				lv_l.text = "Ур. %d" % maxi(1, int(sk["level"]))
				lv_l.add_theme_color_override("font_color", Color(0.46, 0.96, 0.86))
			if ic_s != null: UiSpriteHelper.apply_sprite(ic_s, str(ccfg["icon"]))
			if bar != null:
				var blvl := UnityUiBuilder.find_node(bar, "Level")
				var xpn := int(sk["xp_next"])
				var xp_frac := 1.0 if xpn <= 0 else clampf(float(sk["xp"]) / float(maxi(1, xpn)), 0.0, 1.0)
				UnityUiBuilder.set_image_fill(blvl, xp_frac)
				var binc := UnityUiBuilder.find_node(bar, "Increase")
				if binc != null:
					UnityUiBuilder.set_image_fill(binc, xp_frac)
					binc.visible = (xp_frac > 0.001)

	# All 5 category skill rows inside APK ListPanel
	if _rec_list_panel != null:
		var cats := ["electronics", "firearms", "clothing", "mechanics", "other"]
		for si in range(6):
			var snm := "Scale" if si == 0 else ("Scale (%d)" % si)
			var sr := UnityUiBuilder.find_node(_rec_list_panel, snm)
			if sr == null: continue
			if si < cats.size():
				sr.visible = true
				var cid: String = str(cats[si])
				var csk := _furniture_sys.get_recycler_skill(cid)
				var cc := FurnSys.RECYCLER_CATEGORIES[cid] as Dictionary
				var nl := UnityUiBuilder.find_node(sr, "Name") as Label
				var ll := UnityUiBuilder.find_node(sr, "Level") as Label
				var ic2 := UnityUiBuilder.find_node(sr, "Icon") as TextureRect
				if nl != null: nl.text = AssetRegistry.tr_i2(str(cc["i2"]), str(cc["fallback"]))
				if ll != null: ll.text = str(int(csk["level"]))
				if ic2 != null: UiSpriteHelper.apply_sprite(ic2, str(cc["icon"]))
			else:
				sr.visible = false

	var skip_c_r := _rec_built.find_first("SkipButton")
	var can_act_r := has_in or (not outs.is_empty())
	if _rec_skip_lbl != null:
		_rec_skip_lbl.text = "ЗАБРАТЬ ВСЁ" if not outs.is_empty() else ("УСКОРИТЬ" if has_in else "РАЗОБРАТЬ")
		_rec_skip_lbl.add_theme_color_override("font_color", Color.WHITE if can_act_r else Color(0.68, 0.74, 0.72))
	if skip_c_r != null:
		_apply_station_disabled_bg(skip_c_r, not can_act_r)
		var rsb := UnityUiBuilder.get_button(skip_c_r)
		if rsb != null:
			rsb.disabled = not can_act_r
	_update_recycler_progress_bar()


func _update_recycler_progress_bar() -> void:
	if _furniture_sys == null or _rec_built == null:
		return
	var rs := _furniture_sys.get_recycler_state(_active_fid)
	var cur_in := rs.get("input", {}) as Dictionary
	var t_lbl := _rec_built.find_first("Timer") as Label
	if t_lbl != null:
		if InventoryComp.is_slot_empty(cur_in):
			t_lbl.text = "00:00"
		else:
			var dur := maxf(1.0, float(rs.get("duration", 30.0)))
			var prog := clampf(float(rs.get("progress", 0.0)), 0.0, dur)
			t_lbl.text = "%d с" % int(ceilf(maxf(0.0, dur - prog)))


func _build_gunsmith_dialog() -> void:
	_gun_built = UnityUiBuilder.build_from_pack(
		WEAPON_TABLE_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _gun_built != null and _gun_built.root != null:
		_gun_root = _gun_built.root
		_gun_root.name = "GunsmithModDialog"
		_gun_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		UnityUiBuilder.activate_dialog(_gun_root)
		add_child(_gun_root)
		var rn := _gun_built.find_first("Root")
		if rn != null:
			rn.visible = true
			rn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		for hide_nm in ["MenuContainer", "WeaponCustomozationContainer", "WeaponModsDialog", "Border", "ButtonBack", "ButtonClose"]:
			var hn := _gun_built.find_first(hide_nm)
			if hn != null:
				hn.visible = false
	else:
		_gun_root = Control.new()
		_gun_root.name = "GunsmithModDialog"
		_gun_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		add_child(_gun_root)
		_gun_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_gun_root.visible = false

	var main_vb := VBoxContainer.new()
	main_vb.anchor_left = 0.032; main_vb.anchor_right = 0.912
	main_vb.anchor_top = 0.036; main_vb.anchor_bottom = 0.955
	main_vb.add_theme_constant_override("separation", 10)
	_gun_root.add_child(main_vb)
	main_vb.add_child(_make_header("Icon_Weapon_mod", AssetRegistry.tr_i2("inventory_stack_view_workbench_gunsmith_name", "Стол оружейника")))

	var body := HBoxContainer.new()
	body.size_flags_vertical = Control.SIZE_EXPAND_FILL
	body.add_theme_constant_override("separation", 14)
	main_vb.add_child(body)

	# Left column: Slot selector tabs + Mod blueprint cards (mirrors WeaponCustomozationContainer ModesCategory + ModesItems)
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

	# Right column: Weapon Showcase + DPS badge + Stats Panel + Active Skill Card
	var right_col := VBoxContainer.new()
	right_col.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	right_col.size_flags_stretch_ratio = 0.98
	right_col.add_theme_constant_override("separation", 8)
	body.add_child(right_col)

	var showcase_card := PanelContainer.new()
	showcase_card.custom_minimum_size = Vector2(0, 128)
	showcase_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.13, 0.13, 0.90), Color(0.26, 0.56, 0.54, 0.84), 1, 2))
	right_col.add_child(showcase_card)
	var sc_mg := MarginContainer.new()
	sc_mg.add_theme_constant_override("margin_left", 14); sc_mg.add_theme_constant_override("margin_right", 14)
	sc_mg.add_theme_constant_override("margin_top", 8); sc_mg.add_theme_constant_override("margin_bottom", 8)
	showcase_card.add_child(sc_mg)
	var sc_hb := HBoxContainer.new()
	sc_hb.add_theme_constant_override("separation", 14)
	sc_mg.add_child(sc_hb)
	_gun_showcase_icon = TextureRect.new()
	_gun_showcase_icon.custom_minimum_size = Vector2(96, 96)
	_gun_showcase_icon.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	sc_hb.add_child(_gun_showcase_icon)
	var sc_vb := VBoxContainer.new()
	sc_vb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	sc_vb.alignment = BoxContainer.ALIGNMENT_CENTER
	sc_vb.add_theme_constant_override("separation", 4)
	sc_hb.add_child(sc_vb)
	_gun_showcase_title = Label.new()
	_gun_showcase_title.add_theme_font_size_override("font_size", 21)
	_gun_showcase_title.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_gun_showcase_title.add_theme_font_override("font", UiSpriteHelper.font_bold())
	sc_vb.add_child(_gun_showcase_title)
	_gun_showcase_dps = Label.new()
	_gun_showcase_dps.add_theme_font_size_override("font_size", 15)
	_gun_showcase_dps.add_theme_color_override("font_color", Color(0.36, 0.96, 0.84))
	if UiSpriteHelper.font_bold() != null:
		_gun_showcase_dps.add_theme_font_override("font", UiSpriteHelper.font_bold())
	sc_vb.add_child(_gun_showcase_dps)

	var st_card := PanelContainer.new()
	st_card.size_flags_vertical = Control.SIZE_EXPAND_FILL
	st_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.13, 0.13, 0.90), Color(0.26, 0.40, 0.38, 0.84), 1, 2))
	right_col.add_child(st_card)
	var smg := MarginContainer.new()
	smg.add_theme_constant_override("margin_left", 12); smg.add_theme_constant_override("margin_right", 12)
	smg.add_theme_constant_override("margin_top", 8); smg.add_theme_constant_override("margin_bottom", 8)
	st_card.add_child(smg)
	_gun_stats_box = VBoxContainer.new()
	_gun_stats_box.add_theme_constant_override("separation", 6)
	smg.add_child(_gun_stats_box)

	_gun_skill_box = PanelContainer.new()
	_gun_skill_box.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.22, 0.22, 0.94), Color(0.30, 0.84, 0.78, 0.90), 1, 2))
	right_col.add_child(_gun_skill_box)

	# Bottom Available Weapons carousel bar (1-to-1 with APK WeaponTableDialog AvailableWeapons!)
	var w_strip := PanelContainer.new()
	w_strip.custom_minimum_size = Vector2(0, 74)
	w_strip.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.11, 0.11, 0.92), Color(0.26, 0.42, 0.40, 0.82), 1, 2))
	main_vb.add_child(w_strip)
	var w_scroll := ScrollContainer.new()
	w_scroll.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	w_scroll.vertical_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	w_strip.add_child(w_scroll)
	var w_mg := MarginContainer.new()
	w_mg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	w_mg.add_theme_constant_override("margin_left", 8); w_mg.add_theme_constant_override("margin_right", 8)
	w_mg.add_theme_constant_override("margin_top", 6); w_mg.add_theme_constant_override("margin_bottom", 6)
	w_scroll.add_child(w_mg)
	_gun_weapon_tabs = HBoxContainer.new()
	_gun_weapon_tabs.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_gun_weapon_tabs.add_theme_constant_override("separation", 8)
	w_mg.add_child(_gun_weapon_tabs)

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
		var wb := Button.new()
		wb.text = ""
		wb.custom_minimum_size = Vector2(138, 56)
		wb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		var bg_c := Color(0.11, 0.42, 0.40, 0.96) if active else Color(0.14, 0.17, 0.16, 0.92)
		var bd_c := Color(0.30, 0.92, 0.86, 1.0) if active else Color(0.32, 0.38, 0.36, 0.80)
		wb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg_c, bd_c, 2 if active else 1, 2))
		wb.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg_c.lightened(0.10), Color(0.42, 0.96, 0.90, 1.0), 2, 2))
		wb.pressed.connect(func() -> void:
			_gun_weapon_id = wcap
			var sls := ModSys.get_slots_for_weapon(_gun_weapon_id)
			_gun_slot_id = str(sls[0]) if not sls.is_empty() else "sight"
			_refresh_gunsmith_ui()
		)
		var whb := HBoxContainer.new()
		whb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		whb.offset_left = 8; whb.offset_right = -8
		whb.add_theme_constant_override("separation", 8)
		whb.mouse_filter = Control.MOUSE_FILTER_IGNORE
		wb.add_child(whb)
		var wic := TextureRect.new()
		wic.custom_minimum_size = Vector2(40, 40)
		wic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		wic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_item_icon(wic, wid)
		whb.add_child(wic)
		var wlbl := Label.new()
		wlbl.text = nm
		wlbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		wlbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		wlbl.text_overrun_behavior = TextServer.OVERRUN_TRIM_ELLIPSIS
		wlbl.add_theme_font_size_override("font_size", 13)
		wlbl.add_theme_color_override("font_color", Color.WHITE)
		if UiSpriteHelper.font_bold() != null:
			wlbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		wlbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		whb.add_child(wlbl)
		_gun_weapon_tabs.add_child(wb)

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
		var stab := _make_btn(label, Vector2(106, 36), active, func() -> void:
			_gun_slot_id = scap
			_refresh_gunsmith_ui()
		)
		stab.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		_gun_slot_tabs.add_child(stab)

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

		if unlocked and not assembled:
			var cost_bb: Array[String] = []
			for ing_v in (cfg.get("cost", []) as Array):
				var ing := ing_v as Dictionary
				var iid := str(ing["item_id"])
				var need := int(ing["count"])
				var have := _active_inv.count_item(iid) if _active_inv != null else 0
				var col_hex := "#6EE8A0" if have >= need else "#F07060"
				cost_bb.append("[color=%s]%s %d/%d[/color]" % [col_hex, str(ConfigDB.get_item(iid).get("name", iid)), have, need])
			var sub_rt := RichTextLabel.new()
			sub_rt.bbcode_enabled = true
			sub_rt.fit_content = true
			sub_rt.scroll_active = false
			sub_rt.mouse_filter = Control.MOUSE_FILTER_IGNORE
			sub_rt.text = "[color=#C8D2CE]Сборка: [/color]" + ", ".join(cost_bb)
			sub_rt.add_theme_font_size_override("normal_font_size", 12)
			if UiSpriteHelper.font_regular() != null:
				sub_rt.add_theme_font_override("normal_font", UiSpriteHelper.font_regular())
			mid_vb.add_child(sub_rt)
		else:
			var sub := Label.new()
			sub.text = "Установлен" if equipped else ("Собран (готов к установке)" if assembled else "Требуется чертёж")
			sub.autowrap_mode = TextServer.AUTOWRAP_WORD
			sub.add_theme_font_size_override("font_size", 12)
			sub.add_theme_color_override("font_color", Color(0.55, 0.94, 0.78) if (equipped or assembled) else Color(0.76, 0.80, 0.78))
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
		var btn_primary := (not equipped) and assembled
		var mod_btn := _make_btn(btn_txt, Vector2(124, 42), btn_primary, func() -> void:
			if not _mod_sys.is_blueprint_unlocked(mcap):
				_mod_sys.unlock_blueprint(mcap)
			elif not _mod_sys.is_mod_assembled(mcap):
				if _mod_sys.assemble_mod(mcap, _active_inv):
					_mod_sys.equip_mod(_gun_weapon_id, mcap)
			else:
				_mod_sys.toggle_mod(_gun_weapon_id, mcap)
			_refresh_gunsmith_ui()
		, btn_enabled)
		if not unlocked:
			mod_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.16, 0.19, 0.18, 0.90), Color(0.32, 0.37, 0.35, 0.78), 1, 2))
			mod_btn.add_theme_color_override("font_color", Color(0.72, 0.80, 0.78))
		hb.add_child(mod_btn)
		_gun_mods_list.add_child(card)

	for ch in _gun_stats_box.get_children():
		ch.queue_free()
	var base_def := ConfigDB.get_item(_gun_weapon_id)
	var mod_def := _mod_sys.compute_modified_stats(_gun_weapon_id, base_def)
	var base_spd := float(base_def.get("attack_speed", 1.0 / maxf(0.05, float(base_def.get("cooldown", 0.5)))))
	var mod_spd := float(mod_def.get("attack_speed", base_spd))
	var mod_dps := float(mod_def.get("damage", 10)) * mod_spd
	if _gun_showcase_icon != null:
		UiSpriteHelper.apply_item_icon(_gun_showcase_icon, _gun_weapon_id)
	if _gun_showcase_title != null:
		_gun_showcase_title.text = str(base_def.get("name", _gun_weapon_id)).to_upper()
	if _gun_showcase_dps != null:
		_gun_showcase_dps.text = "УВС: %.1f   •   Урон: %.0f   •   Установлено модов: %d/%d" % [mod_dps, float(mod_def.get("damage", 10)), eq_map.size(), slots.size()]
	var st_hdr := Label.new()
	st_hdr.text = "ХАРАКТЕРИСТИКИ ОРУЖИЯ"
	st_hdr.add_theme_font_size_override("font_size", 14)
	st_hdr.add_theme_color_override("font_color", Color(0.68, 0.94, 0.86))
	if UiSpriteHelper.font_bold() != null:
		st_hdr.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_gun_stats_box.add_child(st_hdr)

	var base_stab := float(base_def.get("spread_stability", 0.55 if float(base_def.get("range", 1.8)) > 3.0 else 0.80)) * 100.0
	var mod_stab := float(mod_def.get("spread_stability", base_stab / 100.0)) * 100.0
	var base_dur_v := maxf(1.0, float(base_def.get("durability", 100)))
	var mod_dur_v := float(mod_def.get("durability", base_dur_v))
	var stat_rows := [
		["Урон", float(base_def.get("damage", 10)), float(mod_def.get("damage", 10)), 100.0, "%.0f"],
		["Шанс крита", float(base_def.get("crit_chance", 0.05)) * 100.0, float(mod_def.get("crit_chance", 0.05)) * 100.0, 100.0, "%.0f%%"],
		["Множ. крита", float(base_def.get("crit_mult", 1.5)), float(mod_def.get("crit_mult", 1.5)), 2.5, "×%.2f"],
		["Скорость", base_spd, mod_spd, 10.0, "%.2f/с"],
		["Дальность", float(base_def.get("range", 1.8)), float(mod_def.get("range", 1.8)), 14.0, "%.1f м"],
		["Прочность", base_dur_v, mod_dur_v, maxf(base_dur_v, mod_dur_v), "%.0f"],
		["Стабильность", base_stab, mod_stab, 100.0, "%.0f%%"],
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
	var sk_row := HBoxContainer.new()
	sk_row.add_theme_constant_override("separation", 6)
	svb.add_child(sk_row)
	var sk_ic := TextureRect.new()
	sk_ic.custom_minimum_size = Vector2(18, 18)
	sk_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(sk_ic, "Icon_Star")
	sk_ic.modulate = Color(0.98, 0.86, 0.36) if not sk.is_empty() else Color(0.62, 0.70, 0.68)
	sk_row.add_child(sk_ic)
	var sk_title := Label.new()
	var sk_desc := Label.new()
	sk_desc.autowrap_mode = TextServer.AUTOWRAP_WORD
	if sk.is_empty():
		sk_title.text = "АКТИВНЫЙ НАВЫК: НЕ УСТАНОВЛЕН"
		sk_title.add_theme_color_override("font_color", Color(0.76, 0.84, 0.82))
		sk_desc.text = "Установите редкую модификацию с особой меткой, чтобы открыть активный навык оружия."
		sk_desc.add_theme_color_override("font_color", Color(0.70, 0.78, 0.76))
	else:
		sk_title.text = "АКТИВНЫЙ НАВЫК: %s (КД %.0f с)" % [ModSys.get_skill_display_name(str(sk["id"])).to_upper(), float(sk["cooldown"])]
		sk_title.add_theme_color_override("font_color", Color(0.98, 0.86, 0.36))
		sk_desc.text = str(sk["desc"])
		sk_desc.add_theme_color_override("font_color", Color(0.90, 0.96, 0.92))
	sk_title.add_theme_font_size_override("font_size", 14)
	if UiSpriteHelper.font_bold() != null:
		sk_title.add_theme_font_override("font", UiSpriteHelper.font_bold())
	sk_desc.add_theme_font_size_override("font_size", 13)
	sk_row.add_child(sk_title)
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
	vl.text = (fmt % before_v) if absf(diff) < 0.001 else ((fmt % before_v) + " → " + (fmt % after_v))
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
	_acid_root.name = "ApkAcidBathDialog"
	_acid_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_acid_root.visible = false
	add_child(_acid_root)
	_acid_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_acid_inv_grid = _make_left_inv_host(_acid_root)

	var right_host := Control.new()
	right_host.anchor_left = 0.47; right_host.anchor_right = 0.915
	right_host.anchor_top = 0.02; right_host.anchor_bottom = 0.98
	_acid_root.add_child(right_host)

	_acid_built = UnityUiBuilder.build_from_pack(
		ACID_BATH_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _acid_built != null and _acid_built.root != null:
		UnityUiBuilder.activate_dialog(_acid_built.root)
		right_host.add_child(_acid_built.root)
		for hide_nm in ["AdsButton", "LabelNotify", "TipPanel"]:
			var hn := _acid_built.find_first(hide_nm)
			if hn != null: hn.visible = false

		# Authentic Biohazard icon + flush header width inside right panel!
		var acid_tp := _acid_built.find_first("TitlePanel")
		if acid_tp != null:
			var a_tic := acid_tp.get_node_or_null("Icon") as TextureRect
			if a_tic != null:
				a_tic.offset_left += 16.0; a_tic.offset_right += 16.0
				if not UiSpriteHelper.apply_sprite(a_tic, "Icon_Biohazard"):
					UiSpriteHelper.apply_sprite(a_tic, "Icon_Poison")
				a_tic.modulate = Color(0.54, 0.96, 0.62)
		var acid_hdr := _acid_built.find_first("Header")
		if acid_hdr != null:
			acid_hdr.offset_left += 16.0
			acid_hdr.offset_right = acid_hdr.offset_left + 452.0
			var acid_tl := UnityUiBuilder.find_label(acid_hdr)
			if acid_tl != null:
				acid_tl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				acid_tl.offset_left = 12.0; acid_tl.offset_right = -12.0
				acid_tl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
				acid_tl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				acid_tl.add_theme_color_override("font_color", Color.WHITE)

		var box_c := _acid_built.find_first("BoxCell")
		if box_c != null:
			_add_station_slot_frame(box_c, 999)
			var bdrop := StationDropOverlay.new()
			bdrop.setup(
				func(_idx: int) -> void: _acid_try_insert_or_collect(),
				func() -> void: _acid_try_insert_or_collect()
			)
			box_c.add_child(bdrop)
		var acid_c := _acid_built.find_first("AcidCell")
		if acid_c != null:
			_add_station_slot_frame(acid_c, 3)
			# Replace placeholder "Spirit" bottle with authentic green Sulphuric Acid flask!
			var a_ic := UnityUiBuilder.find_node(acid_c, "Icon") as TextureRect
			if a_ic != null:
				UiSpriteHelper.apply_sprite(a_ic, "res_sulphuric_acid")
			var al_init := UnityUiBuilder.find_node(acid_c, "Count") as Label
			if al_init != null:
				al_init.offset_right -= 6.0; al_init.offset_bottom -= 4.0
				al_init.add_theme_color_override("font_outline_color", Color.BLACK)
				al_init.add_theme_constant_override("outline_size", 3)
			var adrop := StationDropOverlay.new()
			adrop.setup(
				func(_idx: int) -> void: _acid_add_item("sulphuric_acid"),
				func() -> void: _acid_add_item("sulphuric_acid")
			)
			acid_c.add_child(adrop)
		var filt_c := _acid_built.find_first("FilterCell")
		if filt_c != null:
			_add_station_slot_frame(filt_c, 3)
			var fl_init := UnityUiBuilder.find_node(filt_c, "Count") as Label
			if fl_init != null:
				fl_init.offset_right -= 6.0; fl_init.offset_bottom -= 4.0
				fl_init.add_theme_color_override("font_outline_color", Color.BLACK)
				fl_init.add_theme_constant_override("outline_size", 3)
			var fdrop := StationDropOverlay.new()
			fdrop.setup(
				func(_idx: int) -> void: _acid_add_item("air_filter"),
				func() -> void: _acid_add_item("air_filter")
			)
			filt_c.add_child(fdrop)

		var skip_c := _acid_built.find_first("SkipButton")
		if skip_c != null:
			skip_c.anchor_left = 0.5; skip_c.anchor_right = 0.5
			skip_c.offset_left = -124.0; skip_c.offset_right = 124.0
			var pr := UnityUiBuilder.find_node(skip_c, "Price")
			if pr != null: pr.visible = false
			_acid_skip_lbl = UnityUiBuilder.find_node(skip_c, "Text") as Label
			if _acid_skip_lbl != null:
				_acid_skip_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_acid_skip_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				_acid_skip_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_acid_skip_lbl.add_theme_font_size_override("font_size", 19)
				_acid_skip_lbl.add_theme_color_override("font_color", Color.WHITE)
				if UiSpriteHelper.font_bold() != null:
					_acid_skip_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
			var sb := UnityUiBuilder.get_button(skip_c)
			if sb != null:
				sb.pressed.connect(_on_acid_action_btn)

	_acid_root.add_child(LootDialogView.make_close_strip(close_all))


func _acid_add_item(iid: String) -> void:
	if _furniture_sys != null and _active_inv != null:
		_furniture_sys.acid_bath_add_consumable(_active_fid, _active_inv, iid, 1)
		_refresh_acid_bath_ui()


func _acid_try_insert_or_collect() -> void:
	if _furniture_sys == null or _active_inv == null:
		return
	var ab := _furniture_sys.get_acid_bath_state(_active_fid)
	if bool(ab.get("cleaned_ready", false)):
		var got := _furniture_sys.acid_bath_collect_loot(_active_fid, _active_inv)
		if got > 0:
			EventBus.toast_requested.emit("Забрано элитных предметов из кислотной ванны: %d" % got)
		_refresh_acid_bath_ui()
	else:
		if _furniture_sys.acid_bath_insert_box_from_inv(_active_fid, _active_inv):
			_refresh_acid_bath_ui()


func _on_acid_action_btn() -> void:
	if _furniture_sys == null or _active_inv == null:
		return
	var ab := _furniture_sys.get_acid_bath_state(_active_fid)
	if bool(ab.get("cleaned_ready", false)):
		_acid_try_insert_or_collect()
	elif bool(ab.get("cleaning", false)):
		_furniture_sys.acid_bath_tick(_active_fid, 9999.0)
		_refresh_acid_bath_ui()
	else:
		_acid_try_insert_or_collect()


func open_acid_bath(furniture_sys: FurnSys, fid: String, inv: InventoryComp) -> void:
	_furniture_sys = furniture_sys
	_active_fid = fid
	_active_inv = inv
	_open_panel("acid_bath", _acid_root)
	_refresh_acid_bath_ui()


func _refresh_acid_bath_ui() -> void:
	if _furniture_sys == null or _active_inv == null or _acid_built == null:
		return
	_populate_inv_grid(_acid_inv_grid, _active_inv, func(idx: int) -> void:
		var sl := _active_inv.get_slot(idx)
		var iid := str(sl.get("item_id", ""))
		if iid in ["sulphuric_acid", "air_filter"]:
			_acid_add_item(iid)
		elif iid == "infected_box":
			_acid_try_insert_or_collect()
	)
	var ab := _furniture_sys.get_acid_bath_state(_active_fid)
	var acid_n := int(ab.get("acid_count", 0))
	var filt_n := int(ab.get("filter_count", 0))
	var cleaning := bool(ab.get("cleaning", false))
	var ready := bool(ab.get("cleaned_ready", false))
	var has_box := bool(ab.get("has_infected_box", false))

	var box_c := _acid_built.find_first("BoxCell")
	if box_c != null:
		var bl := UnityUiBuilder.find_node(box_c, "Label") as Label
		if bl != null:
			bl.text = "ГОТОВО!" if ready else ("ОЧИСТКА" if cleaning else ("ЯЩИК" if has_box else "Пусто"))
			bl.add_theme_color_override("font_color", Color(0.86, 0.92, 0.88))
	var acid_c := _acid_built.find_first("AcidCell")
	if acid_c != null:
		var al := UnityUiBuilder.find_node(acid_c, "Count") as Label
		if al != null: al.text = "%d/1" % acid_n
	var filt_c := _acid_built.find_first("FilterCell")
	if filt_c != null:
		var fl := UnityUiBuilder.find_node(filt_c, "Count") as Label
		if fl != null: fl.text = "%d/1" % filt_n
		# Hide stuck 30% durability bar when FilterCell is empty (0/1)!
		var fpb := UnityUiBuilder.find_node(filt_c, "ProgressBar")
		if fpb != null:
			fpb.visible = (filt_n > 0)
	var can_act_a := ready or cleaning or (_active_inv.count_item("infected_box") > 0)
	var skip_ca := _acid_built.find_first("SkipButton")
	if _acid_skip_lbl != null:
		_acid_skip_lbl.text = "ЗАБРАТЬ ДОБЫЧУ" if ready else ("УСКОРИТЬ" if cleaning else "ЗАГРУЗИТЬ")
		_acid_skip_lbl.add_theme_color_override("font_color", Color.WHITE if can_act_a else Color(0.68, 0.74, 0.72))
	if skip_ca != null:
		_apply_station_disabled_bg(skip_ca, not can_act_a)
		var asb := UnityUiBuilder.get_button(skip_ca)
		if asb != null:
			asb.disabled = not can_act_a
	_update_acid_bath_progress()


func _update_acid_bath_progress() -> void:
	if _furniture_sys == null or _acid_built == null:
		return
	var ab := _furniture_sys.get_acid_bath_state(_active_fid)
	var dur := maxf(1.0, float(ab.get("duration", FurnSys.ACID_BATH_CLEAN_DURATION)))
	var prog := clampf(float(ab.get("progress", 0.0)), 0.0, dur)
	var cleaning := bool(ab.get("cleaning", false))
	var ready := bool(ab.get("cleaned_ready", false))
	var tp := _acid_built.find_first("TimerPanel")
	if tp != null:
		var tl := UnityUiBuilder.find_node(tp, "Timer") as Label
		if tl != null:
			tl.text = "ГОТОВО" if ready else (("%d с" % int(ceilf(maxf(0.0, dur - prog)))) if cleaning else "00:00")


func _make_arrow_btn(dir: String, cb: Callable) -> Button:
	var b := _make_btn("", Vector2(54, 36), false, cb)
	var ic := MoveArrowIcon.new()
	ic.dir = dir
	ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	b.add_child(ic)
	return b


class MoveArrowIcon extends Control:
	var dir: String = "right"

	func _draw() -> void:
		var cx := size.x * 0.5
		var cy := size.y * 0.5
		var r := 6.5
		var pts := PackedVector2Array()
		if dir == "left":
			pts = PackedVector2Array([Vector2(cx - r, cy), Vector2(cx + r * 0.75, cy - r), Vector2(cx + r * 0.75, cy + r)])
		elif dir == "right":
			pts = PackedVector2Array([Vector2(cx + r, cy), Vector2(cx - r * 0.75, cy - r), Vector2(cx - r * 0.75, cy + r)])
		elif dir == "up":
			pts = PackedVector2Array([Vector2(cx, cy - r), Vector2(cx - r, cy + r * 0.75), Vector2(cx + r, cy + r * 0.75)])
		else:
			pts = PackedVector2Array([Vector2(cx, cy + r), Vector2(cx - r, cy - r * 0.75), Vector2(cx + r, cy - r * 0.75)])
		draw_colored_polygon(pts, Color(0.92, 0.96, 0.94, 0.96))


func _apply_station_disabled_bg(btn_ctrl: Control, is_disabled: bool) -> void:
	if btn_ctrl == null:
		return
	var dbg := btn_ctrl.get_node_or_null("_StationDisBg") as Panel
	if dbg == null:
		dbg = Panel.new()
		dbg.name = "_StationDisBg"
		dbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		dbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		dbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.17, 0.20, 0.19, 0.94), Color(0.32, 0.36, 0.35, 0.80), 1, 3))
		btn_ctrl.add_child(dbg)
		btn_ctrl.move_child(dbg, 0)
	dbg.visible = is_disabled
	btn_ctrl.self_modulate = Color(0.0, 0.0, 0.0, 0.0) if is_disabled else Color.WHITE
	btn_ctrl.modulate = Color.WHITE


func _add_station_slot_frame(cell: Control, radius: int = 3) -> void:
	if cell == null or cell.get_node_or_null("_StationSlotFrame") != null:
		return
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0.0, 0.0, 0.0, 0.0)
	sb.border_color = Color(0.34, 0.44, 0.42, 0.92)
	sb.set_border_width_all(2)
	sb.set_corner_radius_all(radius)
	var fr := Panel.new()
	fr.name = "_StationSlotFrame"
	fr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	fr.mouse_filter = Control.MOUSE_FILTER_IGNORE
	fr.add_theme_stylebox_override("panel", sb)
	cell.add_child(fr)


func _process(_delta: float) -> void:
	if _active_panel == "recycler":
		_update_recycler_progress_bar()
	elif _active_panel == "acid_bath":
		_update_acid_bath_progress()


class StationInvDragSlot extends Control:
	var _idx: int = -1
	var _data: Dictionary = {}
	var _on_click: Callable = Callable()
	var _press_pos: Vector2 = Vector2.ZERO

	func setup(idx: int, data: Dictionary, on_click: Callable) -> void:
		_idx = idx; _data = data; _on_click = on_click
		mouse_filter = Control.MOUSE_FILTER_STOP
		custom_minimum_size = Vector2(68, 68)
		var vis := UiSpriteHelper.make_item_slot_visual(data, Vector2(68, 68), false)
		vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
		add_child(vis)

	func _gui_input(event: InputEvent) -> void:
		if event is InputEventMouseButton:
			var mb := event as InputEventMouseButton
			if mb.button_index == MOUSE_BUTTON_LEFT:
				if mb.pressed:
					_press_pos = mb.position
				elif mb.position.distance_to(_press_pos) < 10.0 and _on_click.is_valid():
					_on_click.call(_idx)

	func _get_drag_data(_at_pos: Vector2) -> Variant:
		if InventoryComp.is_slot_empty(_data):
			return null
		var prev := UiSpriteHelper.make_item_slot_visual(_data, Vector2(58, 58), true)
		prev.mouse_filter = Control.MOUSE_FILTER_IGNORE
		set_drag_preview(prev)
		return {"station_inv_idx": _idx, "item_id": str(_data.get("item_id", ""))}


class StationDropOverlay extends Control:
	var _on_drop: Callable = Callable()
	var _on_click: Callable = Callable()

	func setup(on_drop: Callable, on_click: Callable = Callable()) -> void:
		_on_drop = on_drop; _on_click = on_click
		set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		mouse_filter = Control.MOUSE_FILTER_STOP

	func _gui_input(event: InputEvent) -> void:
		if event is InputEventMouseButton:
			var mb := event as InputEventMouseButton
			if mb.button_index == MOUSE_BUTTON_LEFT and not mb.pressed and _on_click.is_valid():
				_on_click.call()

	func _can_drop_data(_at_pos: Vector2, data: Variant) -> bool:
		return data is Dictionary and data.has("station_inv_idx")

	func _drop_data(_at_pos: Vector2, data: Variant) -> void:
		if _on_drop.is_valid():
			_on_drop.call(int((data as Dictionary).get("station_inv_idx", -1)))
