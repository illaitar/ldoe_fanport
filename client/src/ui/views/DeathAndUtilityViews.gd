class_name DeathAndUtilityViews
extends Control
## Houses REAL APK UI prefabs for all utility & secondary screens:
##   - 7bfadce90f7a6819b099790dd46a8331/DeathDialog
##   - 93ba9b3bbf9cfaf9bb3f03976f79ef1f/UI_BuilderMenu + be294776db2c4a0e72b051698d15b26d/BuilderButtons (Home Base Build Mode)
##   - ba9c7c790f12a45a0186ecaa3edf3d40/ExchangeTraderPanel (Trader Joe split-screen)
##   - LDOE Split-Screen Workbenches & Bunker Specialist (Inventory left + structured LDOE card panel right + vertical ЗАКРЫТЬ)
##   - LoadingOverlay

signal respawn_requested()
signal build_piece_requested(tool_id: String)
signal build_closed()

const DEATH_PREFAB: String = "7bfadce90f7a6819b099790dd46a8331/DeathDialog"
const BUILDER_MENU_PREFAB: String = "93ba9b3bbf9cfaf9bb3f03976f79ef1f/UI_BuilderMenu"
const BUILDER_BTNS_PREFAB: String = "be294776db2c4a0e72b051698d15b26d/BuilderButtons"
const TRADER_PREFAB: String = "ba9c7c790f12a45a0186ecaa3edf3d40/ExchangeTraderPanel"

const BENCH_CATALOG := {
	"campfire":       {"title": "КОСТЁР",           "recipes": [{"in_id": "carrot", "in_cnt": 2, "out_id": "carrot_stew", "out_cnt": 1, "dur": 5.0}, {"in_id": "wood_log", "in_cnt": 2, "out_id": "charcoal", "out_cnt": 2, "dur": 6.0}]},
	"wood_workbench": {"title": "СТОЛЯРНЫЙ СТАНОК", "recipes": [{"in_id": "wood_log", "in_cnt": 1, "out_id": "pine_plank", "out_cnt": 1, "dur": 4.0}]},
	"smeltery":       {"title": "ПЛАВИЛЬНЯ",        "recipes": [{"in_id": "iron_ore", "in_cnt": 2, "out_id": "iron_bar", "out_cnt": 1, "dur": 6.0}, {"in_id": "scrap_metal", "in_cnt": 3, "out_id": "iron_bar", "out_cnt": 1, "dur": 5.0}]},
	"sewing_table":   {"title": "ШВЕЙНЫЙ СТОЛ",     "recipes": [{"in_id": "plant_fiber", "in_cnt": 2, "out_id": "cloth", "out_cnt": 1, "dur": 4.0}, {"in_id": "raw_hide", "in_cnt": 2, "out_id": "leather", "out_cnt": 1, "dur": 5.0}]},
	"rain_catcher":   {"title": "ВОДОСБОРНИК",      "recipes": [{"in_id": "empty_bottle", "in_cnt": 1, "out_id": "water_bottle", "out_cnt": 1, "dur": 5.0}]},
	"garden_bed":     {"title": "ГРЯДКА",           "recipes": [{"in_id": "carrot_seed", "in_cnt": 1, "out_id": "carrot", "out_cnt": 2, "dur": 6.0}]},
}

const TRADER_DEALS := [
	{"in_id": "wood_log", "in_cnt": 10, "out_id": "glock", "out_cnt": 1},
	{"in_id": "stone",    "in_cnt": 10, "out_id": "medkit", "out_cnt": 3},
	{"in_id": "iron_ore", "in_cnt": 8,  "out_id": "coupon_red", "out_cnt": 5},
]

const BUILD_PIECES := [
	{"id": "floor",    "name": "Пол",      "cost": "1 бревно",   "icon": "Icon_Wood_Floor"},
	{"id": "wall",     "name": "Стена",    "cost": "2 бревна",   "icon": "Icon_Wood_Wall"},
	{"id": "window",   "name": "Окно",     "cost": "2 бревна",   "icon": "Icon_Wood_Window"},
	{"id": "door",     "name": "Дверь",    "cost": "2 бревна",   "icon": "Icon_Wood_Door"},
	{"id": "upgrade",  "name": "Улучшить", "cost": "доски/кам.", "icon": "Icon_Craft_Furniture"},
	{"id": "demolish", "name": "Снести",   "cost": "возврат",    "icon": "Icon_Destroy"},
]

# DeathDialog
var _death_root: Control = null

# Split-screen Workbench / Specialist Dialog
var _split_root: Control = null
var _split_inv_grid: GridContainer = null
var _split_title: Label = null
var _split_sub: Label = null
var _split_body: VBoxContainer = null
var _active_bench: String = ""
var _active_inv: InventoryComp = null
var _bench_status_lbl: Label = null
var _bench_prog_fill: ColorRect = null

# Real APK ExchangeTraderPanel Split-Screen Dialog
var _trader_root: Control = null
var _trader_inv_grid: GridContainer = null
var _trader_built: UnityUiBuilder.BuiltUi = null
var _trader_pay_box: Control = null
var _trader_prod_box: Control = null
var _trader_desc_lbl: Label = null
var _trader_trade_btn: BaseButton = null
var _trader_trade_ctrl: Control = null
var _trader_sel_idx: int = 0

# Real APK UI_BuilderMenu + BuilderButtons
var _builder_wrap: Control = null
var _builder_tip_lbl: Label = null
var _build_tool: String = "floor"
var _build_tile_btns: Dictionary = {}

# Loading Overlay
var _loading_bg: ColorRect = null
var _loading_lbl: Label = null


func _ready() -> void:
	name = "DeathAndUtilityViews"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	_build_death_dialog()
	_build_split_util_dialog()
	_build_trader_dialog()
	_build_apk_builder_ui()
	_build_loading()


func _build_death_dialog() -> void:
	_death_root = UnityUiBuilder.build_prefab(DEATH_PREFAB)
	if _death_root != null:
		UnityUiBuilder.activate_dialog(_death_root)
		_death_root.visible = false
		add_child(_death_root)
		var rb := Button.new()
		rb.text = "ВОЗРОДИТЬСЯ ДОМА"
		rb.anchor_left = 0.5; rb.anchor_right = 0.5; rb.anchor_top = 0.78; rb.anchor_bottom = 0.78
		rb.offset_left = -150; rb.offset_right = 150; rb.offset_top = -28; rb.offset_bottom = 28
		rb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.14, 0.48, 0.34), Color(0.45, 0.94, 0.72), 2, 4))
		rb.add_theme_font_size_override("font_size", 22)
		if UiSpriteHelper.font_bold() != null:
			rb.add_theme_font_override("font", UiSpriteHelper.font_bold())
		rb.pressed.connect(func() -> void:
			_death_root.visible = false
			InputHub.set_gameplay_blocked(false)
			respawn_requested.emit()
		)
		_death_root.add_child(rb)


func show_death() -> void:
	if _death_root != null:
		_death_root.visible = true
		InputHub.set_gameplay_blocked(true)


# ==============================================================================
# REAL APK UI_BuilderMenu + BuilderButtons (Home Base Build Mode)
# ==============================================================================
func _build_apk_builder_ui() -> void:
	_builder_wrap = Control.new()
	_builder_wrap.name = "ApkBuilderModeOverlay"
	_builder_wrap.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_builder_wrap.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_builder_wrap.visible = false
	add_child(_builder_wrap)

	var menu_built := UnityUiBuilder.build_from_pack(
		BUILDER_MENU_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if menu_built != null and menu_built.root != null:
		var mroot := menu_built.root
		_set_subtree_mouse_ignore(mroot)
		_builder_wrap.add_child(mroot)

		for hide_nm in ["ShopItemRibbon", "HeaderPanel", "ResourceAmountPanel", "ButtonRoof", "Notifications", "Placeholder"]:
			var hn := menu_built.find_first(hide_nm)
			if hn != null:
				hn.visible = false

		var tip_p := menu_built.find_first("TipPanel")
		if tip_p != null:
			_builder_tip_lbl = UnityUiBuilder.find_label(tip_p)
			if _builder_tip_lbl != null:
				_builder_tip_lbl.text = "Выберите элемент и нажмите ✔ чтобы построить у персонажа"

		var bc := menu_built.find_first("ButtonClose")
		if bc != null:
			var close_inner := UnityUiBuilder.find_node(bc, "Content")
			var cb := UnityUiBuilder.get_button(close_inner if close_inner != null else bc)
			if cb != null:
				cb.mouse_filter = Control.MOUSE_FILTER_STOP
				cb.pressed.connect(func() -> void:
					set_build_toolbar_visible(false)
					build_closed.emit()
				)

		# Mount authentic clickable LDOE build tiles inside Categories -> InfinityScrollView -> Viewport -> Content
		var cats := menu_built.find_first("Categories")
		var host: Control = UnityUiBuilder.find_node(cats, "Content") if cats != null else null
		if host == null:
			host = cats
		if host != null:
			var row := HBoxContainer.new()
			row.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			row.offset_left = 18; row.offset_right = -18; row.offset_top = 8; row.offset_bottom = -8
			row.alignment = BoxContainer.ALIGNMENT_CENTER
			row.add_theme_constant_override("separation", 10)
			host.add_child(row)
			for p_v in BUILD_PIECES:
				var p := p_v as Dictionary
				var tid := str(p["id"])
				var tile := Button.new()
				tile.custom_minimum_size = Vector2(110, 82)
				tile.pressed.connect(func() -> void:
					_build_tool = tid
					_refresh_build_bar()
				)
				var vb := VBoxContainer.new()
				vb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				vb.offset_left = 4; vb.offset_right = -4; vb.offset_top = 4; vb.offset_bottom = -4
				vb.alignment = BoxContainer.ALIGNMENT_CENTER
				vb.mouse_filter = Control.MOUSE_FILTER_IGNORE
				tile.add_child(vb)
				var ic := TextureRect.new()
				ic.custom_minimum_size = Vector2(38, 38)
				ic.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
				ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
				if not UiSpriteHelper.apply_sprite(ic, str(p["icon"])):
					UiSpriteHelper.apply_sprite(ic, "Icon_Build")
				vb.add_child(ic)
				var nl := Label.new()
				nl.text = str(p["name"]).to_upper()
				nl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				nl.add_theme_font_size_override("font_size", 13)
				nl.add_theme_color_override("font_color", Color.WHITE)
				if UiSpriteHelper.font_bold() != null:
					nl.add_theme_font_override("font", UiSpriteHelper.font_bold())
				nl.mouse_filter = Control.MOUSE_FILTER_IGNORE
				vb.add_child(nl)
				var cl := Label.new()
				cl.text = str(p["cost"])
				cl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				cl.add_theme_font_size_override("font_size", 11)
				cl.add_theme_color_override("font_color", Color(0.76, 0.88, 0.80))
				cl.mouse_filter = Control.MOUSE_FILTER_IGNORE
				vb.add_child(cl)
				row.add_child(tile)
				_build_tile_btns[tid] = tile

	# Mount REAL APK BuilderButtons (Confirm ✔ / Upgrade ⬆ / Destroy 🧱 / Cancel ✕) cleanly on right column!
	var btns_host := Control.new()
	btns_host.anchor_left = 1.0; btns_host.anchor_right = 1.0
	btns_host.anchor_top = 0.0; btns_host.anchor_bottom = 1.0
	btns_host.offset_left = -106; btns_host.offset_right = -20
	btns_host.offset_top = 192; btns_host.offset_bottom = -168
	btns_host.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_builder_wrap.add_child(btns_host)

	var btns_built := UnityUiBuilder.build_from_pack(
		BUILDER_BTNS_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		false,
		UnityUiBuilder.LDOE_REF_RES
	)
	if btns_built != null and btns_built.root != null:
		_set_subtree_mouse_ignore(btns_built.root)
		btns_host.add_child(btns_built.root)
		var btn_specs := [
			["ButtonOk", 0.0, func() -> void: build_piece_requested.emit(_build_tool)],
			["ButtonUpgradeNewBase", 78.0, func() -> void: build_piece_requested.emit("upgrade")],
			["ButtonDestroy", 156.0, func() -> void: build_piece_requested.emit("demolish")],
			["ButtonCancel", 234.0, func() -> void: set_build_toolbar_visible(false); build_closed.emit()],
		]
		var btns_parent := btns_built.find_first("Buttons")
		if btns_parent != null:
			btns_parent.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		for sp in btn_specs:
			var bn: Control = btns_built.find_first(str(sp[0]))
			if bn != null:
				bn.visible = true
				bn.anchor_left = 0.5; bn.anchor_right = 0.5
				bn.anchor_top = 0.0; bn.anchor_bottom = 0.0
				var y0 := float(sp[1])
				bn.offset_left = -36.0; bn.offset_right = 36.0
				bn.offset_top = y0; bn.offset_bottom = y0 + 72.0
				if str(sp[0]) == "ButtonUpgradeNewBase":
					for cost_nm in ["CostPanel_1", "CostPanel_2", "CostPanel_3", "CostPanel_4", "ResourceUpgradePanel"]:
						var cp := UnityUiBuilder.find_node(bn, cost_nm)
						if cp != null:
							cp.visible = false
					var bg := UnityUiBuilder.find_node(bn, "BG")
					var b := UnityUiBuilder.get_button(bg if bg != null else bn)
					if b != null:
						b.mouse_filter = Control.MOUSE_FILTER_STOP
						b.pressed.connect(sp[2] as Callable)
				else:
					var b := UnityUiBuilder.get_button(bn)
					if b != null:
						b.mouse_filter = Control.MOUSE_FILTER_STOP
						b.pressed.connect(sp[2] as Callable)

	_refresh_build_bar()


func set_build_toolbar_visible(v: bool) -> void:
	if _builder_wrap != null:
		_builder_wrap.visible = v
	if v:
		_refresh_build_bar()


func _refresh_build_bar() -> void:
	var active_name := "Пол"
	for p_v in BUILD_PIECES:
		var p := p_v as Dictionary
		if str(p["id"]) == _build_tool:
			active_name = "%s (%s)" % [str(p["name"]), str(p["cost"])]
	if _builder_tip_lbl != null:
		_builder_tip_lbl.text = "Выбрано: %s — нажмите ✔ справа чтобы применить" % active_name
	for tid in _build_tile_btns.keys():
		var b := _build_tile_btns[tid] as Button
		var active := (str(tid) == _build_tool)
		b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.11, 0.44, 0.42, 0.96) if active else Color(0.13, 0.16, 0.15, 0.90),
			Color(0.32, 0.94, 0.86, 1.0) if active else Color(0.34, 0.38, 0.36, 0.80), 2 if active else 1, 3))
		b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(
			Color(0.15, 0.50, 0.48, 0.98), Color(0.45, 0.98, 0.90, 1.0), 2, 3))


# ==============================================================================
# REAL APK ExchangeTraderPanel Split-Screen (Trader Joe)
# ==============================================================================
func _build_trader_dialog() -> void:
	_trader_root = Control.new()
	_trader_root.name = "TraderSplitDialog"
	_trader_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_trader_root.visible = false
	add_child(_trader_root)

	_trader_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	# Left half: Inventory grid
	_trader_inv_grid = _add_left_inventory_panel(_trader_root)

	# Right half: REAL APK ba9c7c790f12a45a0186ecaa3edf3d40/ExchangeTraderPanel
	var right_host := Control.new()
	right_host.anchor_left = 0.475; right_host.anchor_right = 0.915
	right_host.anchor_top = 0.0; right_host.anchor_bottom = 1.0
	_trader_root.add_child(right_host)

	_trader_built = UnityUiBuilder.build_from_pack(
		TRADER_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _trader_built != null and _trader_built.root != null:
		right_host.add_child(_trader_built.root)
		var ltitle := _trader_built.find_first("LabelTitle") as Label
		if ltitle != null:
			ltitle.text = "ТОРГОВЕЦ ДЖО"
		var lmsg := _trader_built.find_first("LabelMassage") as Label
		if lmsg != null:
			lmsg.text = "Принеси мне ресурсы, и я отдам редкое снаряжение."
			lmsg.autowrap_mode = TextServer.AUTOWRAP_WORD
		var bbuy := _trader_built.find_first("ButtonBuy")
		if bbuy != null:
			bbuy.visible = false
		var notify := _trader_built.find_first("Notify")
		if notify != null:
			notify.visible = false
		var timer_n := _trader_built.find_first("Timer")
		if timer_n != null:
			timer_n.visible = false

		_trader_pay_box = _trader_built.find_first("PayCells")
		_trader_prod_box = _trader_built.find_first("ProductCells")
		var desc_host := _trader_built.find_first("Description")
		if desc_host != null:
			_trader_desc_lbl = UnityUiBuilder.find_label(desc_host)
		_trader_trade_ctrl = _trader_built.find_first("ButtonTrade")
		_trader_trade_btn = UnityUiBuilder.get_button(_trader_trade_ctrl)
		if _trader_trade_btn != null:
			_trader_trade_btn.pressed.connect(_execute_trader_deal)

	_trader_root.add_child(LootDialogView.make_close_strip(close_utility))


func open_trader(inv: InventoryComp) -> void:
	_active_bench = ""
	_active_inv = inv
	_trader_sel_idx = 0
	if _split_root != null:
		_split_root.visible = false
	_trader_root.visible = true
	InputHub.set_gameplay_blocked(true)
	_refresh_trader_ui()


func _refresh_trader_ui() -> void:
	if _active_inv == null:
		return
	_populate_inv_grid(_trader_inv_grid, _active_inv)
	if _trader_pay_box == null or _trader_prod_box == null:
		return
	for ch in _trader_pay_box.get_children():
		ch.queue_free()
	for ch in _trader_prod_box.get_children():
		ch.queue_free()

	var pay_row := HBoxContainer.new()
	pay_row.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	pay_row.alignment = BoxContainer.ALIGNMENT_CENTER
	pay_row.add_theme_constant_override("separation", 14)
	_trader_pay_box.add_child(pay_row)

	var prod_row := HBoxContainer.new()
	prod_row.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	prod_row.alignment = BoxContainer.ALIGNMENT_CENTER
	prod_row.add_theme_constant_override("separation", 14)
	_trader_prod_box.add_child(prod_row)

	for i in range(TRADER_DEALS.size()):
		var d := TRADER_DEALS[i] as Dictionary
		var idx := i
		var sel := (idx == _trader_sel_idx)
		var in_slot := {"item_id": str(d["in_id"]), "count": int(d["in_cnt"]), "durability": 0}
		var out_id := str(d["out_id"])
		if ConfigDB.get_item(out_id).is_empty():
			out_id = "bandage"
		var out_slot := {"item_id": out_id, "count": int(d["out_cnt"]), "durability": int(ConfigDB.get_item(out_id).get("durability", 0))}

		pay_row.add_child(_make_clickable_slot(in_slot, sel, func() -> void: _trader_sel_idx = idx; _refresh_trader_ui()))
		prod_row.add_child(_make_clickable_slot(out_slot, sel, func() -> void: _trader_sel_idx = idx; _refresh_trader_ui()))

	var cur := TRADER_DEALS[_trader_sel_idx] as Dictionary
	var need_id := str(cur["in_id"])
	var need_cnt := int(cur["in_cnt"])
	var out_id2 := str(cur["out_id"])
	var have := _active_inv.count_item(need_id)
	var can_trade := have >= need_cnt
	if _trader_desc_lbl != null:
		_trader_desc_lbl.text = "%d × %s (есть %d)  →  %d × %s" % [
			need_cnt, str(ConfigDB.get_item(need_id).get("name", need_id)), have,
			int(cur["out_cnt"]), str(ConfigDB.get_item(out_id2).get("name", out_id2)),
		]
	if _trader_trade_btn != null:
		_trader_trade_btn.disabled = not can_trade
	if _trader_trade_ctrl != null:
		_trader_trade_ctrl.modulate = Color.WHITE if can_trade else Color(0.55, 0.55, 0.55, 0.72)


func _execute_trader_deal() -> void:
	if _active_inv == null:
		return
	var d := TRADER_DEALS[_trader_sel_idx] as Dictionary
	var in_id := str(d["in_id"])
	var in_cnt := int(d["in_cnt"])
	var out_id := str(d["out_id"])
	if _active_inv.count_item(in_id) < in_cnt:
		EventBus.toast_requested.emit("Недостаточно ресурсов для обмена!")
		return
	_active_inv.remove_item(in_id, in_cnt)
	_active_inv.add_item(out_id, int(d["out_cnt"]))
	EventBus.toast_requested.emit("Обмен с Торговцем Джо выполнен!")
	_refresh_trader_ui()


# ==============================================================================
# AUTHENTIC LDOE SPLIT-SCREEN: Workbenches & Bunker Specialist
# ==============================================================================
func _build_split_util_dialog() -> void:
	_split_root = Control.new()
	_split_root.name = "LdoeSplitUtilityDialog"
	_split_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_split_root.visible = false
	add_child(_split_root)

	_split_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())
	_split_inv_grid = _add_left_inventory_panel(_split_root)

	var right := VBoxContainer.new()
	right.anchor_left = 0.485; right.anchor_right = 0.905
	right.anchor_top = 0.05; right.anchor_bottom = 0.94
	right.add_theme_constant_override("separation", 12)
	_split_root.add_child(right)

	var title_bg := PanelContainer.new()
	title_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.90), Color(0.24, 0.66, 0.64, 0.80), 1, 0))
	right.add_child(title_bg)
	var tpad := MarginContainer.new()
	tpad.add_theme_constant_override("margin_left", 14); tpad.add_theme_constant_override("margin_right", 14)
	tpad.add_theme_constant_override("margin_top", 8); tpad.add_theme_constant_override("margin_bottom", 8)
	title_bg.add_child(tpad)
	_split_title = Label.new()
	_split_title.add_theme_font_size_override("font_size", 22)
	_split_title.add_theme_color_override("font_color", Color(0.96, 0.98, 0.96))
	if UiSpriteHelper.font_bold() != null:
		_split_title.add_theme_font_override("font", UiSpriteHelper.font_bold())
	tpad.add_child(_split_title)

	_split_sub = Label.new()
	_split_sub.add_theme_font_size_override("font_size", 15)
	_split_sub.add_theme_color_override("font_color", Color(0.74, 0.90, 0.84))
	right.add_child(_split_sub)

	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	right.add_child(scroll)
	_split_body = VBoxContainer.new()
	_split_body.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_split_body.add_theme_constant_override("separation", 10)
	scroll.add_child(_split_body)

	_split_root.add_child(LootDialogView.make_close_strip(close_utility))


func open_specialist(inv: InventoryComp) -> void:
	_active_bench = ""
	_active_inv = inv
	if _trader_root != null:
		_trader_root.visible = false
	_split_title.text = "СПЕЦИАЛИСТ БУНКЕРА «АЛЬФА»"
	_rebuild_specialist_ui(inv)
	_split_root.visible = true
	InputHub.set_gameplay_blocked(true)


func _rebuild_specialist_ui(inv: InventoryComp) -> void:
	_populate_inv_grid(_split_inv_grid, inv)
	for ch in _split_body.get_children():
		ch.queue_free()
	var rep := WorldState.bunker_specialist_rep
	var lv := rep / 100
	var prog := rep % 100
	_split_sub.text = "Уровень репутации: %d  |  До «Дискеты с координатами»: %d / 100" % [lv + 1, prog]

	# Reputation progress bar
	var pbg := ColorRect.new()
	pbg.custom_minimum_size = Vector2(0, 14)
	pbg.color = Color(0.08, 0.11, 0.10, 0.92)
	_split_body.add_child(pbg)
	var pfill := ColorRect.new()
	pfill.anchor_left = 0.0; pfill.anchor_top = 0.0; pfill.anchor_bottom = 1.0
	pfill.anchor_right = clampf(float(prog) / 100.0, 0.0, 1.0)
	pfill.color = Color(0.24, 0.86, 0.78, 1.0)
	pbg.add_child(pfill)

	for pair in [
		{"id": "dog_tag", "pts": 15, "name": "Сдать Армейский жетон (+15 реп.)"},
		{"id": "bunker_notebook", "pts": 35, "name": "Сдать Записную книжку (+35 реп.)"},
	]:
		var iid: String = pair["id"]
		var pts: int = pair["pts"]
		var have := inv.count_item(iid)
		var card := _make_recipe_card(iid, 1, "floppy_disk", 1, str(pair["name"]), "В наличии: %d" % have, "СДАТЬ", have > 0, func() -> void:
			if inv.count_item(iid) <= 0:
				return
			inv.remove_item(iid, 1)
			var old_tier := WorldState.bunker_specialist_rep / 100
			WorldState.bunker_specialist_rep += pts
			var new_tier := WorldState.bunker_specialist_rep / 100
			if new_tier > old_tier:
				inv.add_item("floppy_disk", 1)
				EventBus.toast_requested.emit("Награда Специалиста: получена «Дискета с координатами»!")
			else:
				EventBus.toast_requested.emit("Репутация Специалиста +%d (%d/100)" % [pts, WorldState.bunker_specialist_rep % 100])
			_rebuild_specialist_ui(inv)
		)
		_split_body.add_child(card)


func open_workbench(bench_kind: String, inv: InventoryComp) -> void:
	_active_bench = bench_kind
	_active_inv = inv
	if _trader_root != null:
		_trader_root.visible = false
	_rebuild_workbench_ui()
	_split_root.visible = true
	InputHub.set_gameplay_blocked(true)


func _rebuild_workbench_ui() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	_populate_inv_grid(_split_inv_grid, _active_inv)
	var cfg: Dictionary = BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])
	_split_title.text = str(cfg["title"])
	var wb: Dictionary = WorldState.home_workbenches.get(_active_bench, {}) as Dictionary
	var q_cnt := int(wb.get("queued", 0))
	var r_cnt := int(wb.get("ready", 0))
	var out_id := str(wb.get("out_id", ""))
	_split_sub.text = "В очереди: %d  |  Готово к выдаче: %d" % [q_cnt, r_cnt]
	for ch in _split_body.get_children():
		ch.queue_free()

	# Production progress card
	var pcard := PanelContainer.new()
	pcard.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.13, 0.85), Color(0.26, 0.42, 0.40, 0.75), 1, 2))
	_split_body.add_child(pcard)
	var pvb := VBoxContainer.new()
	pvb.add_theme_constant_override("separation", 6)
	pcard.add_child(pvb)
	_bench_status_lbl = Label.new()
	_bench_status_lbl.add_theme_font_size_override("font_size", 15)
	_bench_status_lbl.add_theme_color_override("font_color", Color(0.62, 0.96, 0.78))
	pvb.add_child(_bench_status_lbl)
	var pbg := ColorRect.new()
	pbg.custom_minimum_size = Vector2(0, 10)
	pbg.color = Color(0.07, 0.09, 0.08, 0.95)
	pvb.add_child(pbg)
	_bench_prog_fill = ColorRect.new()
	_bench_prog_fill.anchor_left = 0.0; _bench_prog_fill.anchor_top = 0.0; _bench_prog_fill.anchor_bottom = 1.0
	_bench_prog_fill.anchor_right = 0.0
	_bench_prog_fill.color = Color(0.24, 0.86, 0.76, 1.0)
	pbg.add_child(_bench_prog_fill)

	if r_cnt > 0 and not out_id.is_empty():
		var take_b := Button.new()
		take_b.text = "◄  ЗАБРАТЬ ГОТОВОЕ: %d × %s" % [r_cnt, str(ConfigDB.get_item(out_id).get("name", out_id))]
		take_b.custom_minimum_size = Vector2(0, 50)
		take_b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.10, 0.44, 0.40, 0.96), Color(0.28, 0.90, 0.82, 1.0), 2, 2))
		take_b.add_theme_font_size_override("font_size", 16)
		if UiSpriteHelper.font_bold() != null:
			take_b.add_theme_font_override("font", UiSpriteHelper.font_bold())
		take_b.pressed.connect(func() -> void:
			_active_inv.add_item(out_id, r_cnt)
			wb["ready"] = 0
			WorldState.home_workbenches[_active_bench] = wb
			EventBus.toast_requested.emit("Получено %d × %s" % [r_cnt, str(ConfigDB.get_item(out_id).get("name", out_id))])
			_rebuild_workbench_ui()
		)
		_split_body.add_child(take_b)

	for r_v in (cfg["recipes"] as Array):
		var r := r_v as Dictionary
		var in_id := str(r["in_id"])
		var in_cnt := int(r["in_cnt"])
		var o_id := str(r["out_id"])
		var o_cnt := int(r["out_cnt"])
		var dur := float(r["dur"])
		var have := _active_inv.count_item(in_id)
		var card := _make_recipe_card(
			in_id, in_cnt, o_id, o_cnt,
			"%s → %s" % [str(ConfigDB.get_item(in_id).get("name", in_id)), str(ConfigDB.get_item(o_id).get("name", o_id))],
			"Время: %.0f с  |  В наличии: %d / %d" % [dur, have, in_cnt],
			"ЗАПУСТИТЬ",
			have >= in_cnt,
			func() -> void:
				if _active_inv.count_item(in_id) < in_cnt:
					EventBus.toast_requested.emit("Недостаточно ресурсов!")
					return
				_active_inv.remove_item(in_id, in_cnt)
				var cur: Dictionary = (WorldState.home_workbenches.get(_active_bench, {}) as Dictionary).duplicate(true)
				cur["out_id"] = o_id
				cur["out_per"] = o_cnt
				cur["dur"] = dur
				cur["queued"] = int(cur.get("queued", 0)) + 1
				WorldState.home_workbenches[_active_bench] = cur
				EventBus.toast_requested.emit("Запущено производство на верстаке!")
				_rebuild_workbench_ui()
		)
		_split_body.add_child(card)


func _process(_delta: float) -> void:
	if _split_root != null and _split_root.visible and not _active_bench.is_empty() and _bench_status_lbl != null:
		var wb: Dictionary = WorldState.home_workbenches.get(_active_bench, {}) as Dictionary
		var q_cnt := int(wb.get("queued", 0))
		var r_cnt := int(wb.get("ready", 0))
		if q_cnt > 0:
			var dur := maxf(1.0, float(wb.get("dur", 6.0)))
			var prog := clampf(float(wb.get("progress", 0.0)), 0.0, dur)
			var rem := maxf(0.0, dur - prog)
			_bench_status_lbl.text = "В работе... осталось %.1f с (в очереди: %d, готово: %d)" % [rem, q_cnt, r_cnt]
			if _bench_prog_fill != null:
				_bench_prog_fill.anchor_right = clampf(prog / dur, 0.0, 1.0)
		else:
			_bench_status_lbl.text = "Очередь пуста (готово к выдаче: %d)" % r_cnt
			if _bench_prog_fill != null:
				_bench_prog_fill.anchor_right = 0.0
		if r_cnt > 0 and _split_body.get_child_count() <= (BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])["recipes"] as Array).size() + 1:
			_rebuild_workbench_ui()


func close_utility() -> void:
	_active_bench = ""
	if _split_root != null:
		_split_root.visible = false
	if _trader_root != null:
		_trader_root.visible = false
	InputHub.set_gameplay_blocked(false)


# ==============================================================================
# Shared LDOE Split-Screen Helpers & Loading Overlay
# ==============================================================================
func _add_left_inventory_panel(parent: Control) -> GridContainer:
	var left := VBoxContainer.new()
	left.anchor_left = 0.04; left.anchor_right = 0.455
	left.anchor_top = 0.05; left.anchor_bottom = 0.94
	left.add_theme_constant_override("separation", 10)
	parent.add_child(left)
	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	left.add_child(hdr)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(28, 28)
	UiSpriteHelper.apply_sprite(ic, "Icon_inventory")
	hdr.add_child(ic)
	var lbl := Label.new()
	lbl.text = AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь").to_upper()
	lbl.add_theme_font_size_override("font_size", 24)
	lbl.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94))
	if UiSpriteHelper.font_regular() != null:
		lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	hdr.add_child(lbl)
	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	left.add_child(scroll)
	var grid := GridContainer.new()
	grid.columns = 5
	grid.add_theme_constant_override("h_separation", 6)
	grid.add_theme_constant_override("v_separation", 6)
	scroll.add_child(grid)
	return grid


func _populate_inv_grid(grid: GridContainer, inv: InventoryComp) -> void:
	if grid == null or inv == null:
		return
	for ch in grid.get_children():
		ch.queue_free()
	for i in range(inv.get_capacity()):
		grid.add_child(UiSpriteHelper.make_item_slot_visual(inv.get_slot(i), Vector2(68, 68), false))


func _make_clickable_slot(slot: Dictionary, selected: bool, cb: Callable) -> Button:
	var b := Button.new()
	b.flat = true
	b.custom_minimum_size = Vector2(74, 74)
	var vis := UiSpriteHelper.make_item_slot_visual(slot, Vector2(74, 74), selected)
	vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
	b.add_child(vis)
	b.pressed.connect(cb)
	return b


func _make_recipe_card(
	in_id: String, in_cnt: int, out_id: String, out_cnt: int,
	title_txt: String, sub_txt: String, btn_txt: String, enabled: bool, cb: Callable
) -> PanelContainer:
	var pc := PanelContainer.new()
	pc.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.90), Color(0.28, 0.36, 0.34, 0.85), 1, 2))
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
	mg.add_theme_constant_override("margin_top", 8); mg.add_theme_constant_override("margin_bottom", 8)
	pc.add_child(mg)
	var hb := HBoxContainer.new()
	hb.add_theme_constant_override("separation", 10)
	mg.add_child(hb)

	hb.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": in_id, "count": in_cnt, "durability": 0}, Vector2(58, 58), false))
	var arr := Label.new()
	arr.text = "→"
	arr.add_theme_font_size_override("font_size", 22)
	arr.add_theme_color_override("font_color", Color(0.32, 0.88, 0.80))
	hb.add_child(arr)
	hb.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": out_id, "count": out_cnt, "durability": 0}, Vector2(58, 58), false))

	var mid := VBoxContainer.new()
	mid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	mid.alignment = BoxContainer.ALIGNMENT_CENTER
	hb.add_child(mid)
	var tl := Label.new()
	tl.text = title_txt
	tl.add_theme_font_size_override("font_size", 16)
	tl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		tl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	mid.add_child(tl)
	var sl := Label.new()
	sl.text = sub_txt
	sl.add_theme_font_size_override("font_size", 13)
	sl.add_theme_color_override("font_color", Color(0.76, 0.84, 0.80))
	mid.add_child(sl)

	var btn := Button.new()
	btn.text = btn_txt
	btn.disabled = not enabled
	btn.custom_minimum_size = Vector2(114, 46)
	btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.42, 0.40, 0.96), Color(0.28, 0.86, 0.82, 0.95), 2, 2))
	btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.15, 0.50, 0.48, 1.0), Color.WHITE, 2, 2))
	btn.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.20, 0.22, 0.21, 0.72), Color(0.32, 0.36, 0.34, 0.6), 1, 2))
	btn.add_theme_font_size_override("font_size", 14)
	if UiSpriteHelper.font_bold() != null:
		btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	btn.pressed.connect(cb)
	hb.add_child(btn)
	return pc


func _set_subtree_mouse_ignore(node: Node) -> void:
	if node is Control:
		(node as Control).mouse_filter = Control.MOUSE_FILTER_IGNORE
	for ch in node.get_children():
		_set_subtree_mouse_ignore(ch)


func _build_loading() -> void:
	_loading_bg = ColorRect.new()
	_loading_bg.color = Color(0.05, 0.06, 0.06, 0.96)
	_loading_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_loading_bg.visible = false
	add_child(_loading_bg)
	_loading_lbl = Label.new()
	_loading_lbl.text = "ЗАГРУЗКА..."
	_loading_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_loading_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_loading_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_loading_lbl.add_theme_font_size_override("font_size", 28)
	if UiSpriteHelper.font_bold() != null:
		_loading_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_loading_bg.add_child(_loading_lbl)


func flash_loading(label: String) -> void:
	_loading_lbl.text = label
	_loading_bg.visible = true
	_loading_bg.modulate.a = 1.0
	var tw := create_tween()
	tw.tween_interval(0.18)
	tw.tween_property(_loading_bg, "modulate:a", 0.0, 0.25)
	tw.tween_callback(func() -> void: _loading_bg.visible = false)
