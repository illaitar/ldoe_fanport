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
const CONVERSION_PREFAB: String = "af86d024115d0ab624eaee85c052ccae/ConversionPanel"
const RADIO_PREFAB: String = "9081337cd0d81cb3f9db131a9dd0f319/RadioDialog"
const SHOWER_PREFAB: String = "3e833cb121189d8c694a927fd67cff2e/ShowerDialog"
const TRANSPORT_PREFAB: String = "a56ab6c21e4219bcdeeb76d0603f9bd2/TransportPanel"
const COLLECTION_PREFAB: String = "32264a37d45d25d4ff35a1a6a5d81297/CollectionPanel"
const REPUTATION_PANEL_PREFAB: String = "b6c8b93373f31ae3132c4a23470ebed6/GeneralInventoryRightPanelReputation"

const BENCH_CATALOG := {
	"campfire":       {"title": "КОСТЁР",              "needs_fuel": true,  "recipes": [{"in_id": "raw_meat", "in_cnt": 1, "out_id": "steak", "out_cnt": 1, "dur": 4.5}, {"in_id": "carrot", "in_cnt": 2, "out_id": "carrot_stew", "out_cnt": 1, "dur": 5.0}, {"in_id": "wood_log", "in_cnt": 2, "out_id": "charcoal", "out_cnt": 2, "dur": 6.0}]},
	"wood_workbench": {"title": "СТОЛЯРНЫЙ СТАНОК",    "needs_fuel": false, "recipes": [{"in_id": "wood_log", "in_cnt": 1, "out_id": "pine_plank", "out_cnt": 1, "dur": 4.0}, {"in_id": "oak_log", "in_cnt": 2, "out_id": "oak_plank", "out_cnt": 1, "dur": 6.0}, {"in_id": "ash_log", "in_cnt": 2, "out_id": "ash_plank", "out_cnt": 1, "dur": 7.0}]},
	"smeltery":       {"title": "ПЛАВИЛЬНЯ",           "needs_fuel": true,  "recipes": [{"in_id": "iron_ore", "in_cnt": 2, "out_id": "iron_bar", "out_cnt": 1, "dur": 6.0}, {"in_id": "scrap_metal", "in_cnt": 3, "out_id": "iron_bar", "out_cnt": 1, "dur": 5.0}, {"in_id": "copper_ore", "in_cnt": 2, "out_id": "copper_bar", "out_cnt": 1, "dur": 7.0}, {"in_id": "iron_bar", "in_cnt": 2, "out_id": "iron_plate", "out_cnt": 1, "dur": 6.0}, {"in_id": "iron_bar", "in_cnt": 3, "out_id": "steel_bar", "out_cnt": 1, "dur": 8.0}]},
	"sewing_table":   {"title": "ШВЕЙНЫЙ СТОЛ",        "needs_fuel": false, "recipes": [{"in_id": "plant_fiber", "in_cnt": 2, "out_id": "cloth", "out_cnt": 1, "dur": 4.0}, {"in_id": "cloth", "in_cnt": 2, "out_id": "thick_cloth", "out_cnt": 1, "dur": 5.0}, {"in_id": "raw_hide", "in_cnt": 2, "out_id": "leather", "out_cnt": 1, "dur": 5.0}]},
	"stone_cutter":   {"title": "КАМНЕРЕЗНЫЙ СТАНОК",  "needs_fuel": false, "recipes": [{"in_id": "stone", "in_cnt": 2, "out_id": "stone_block", "out_cnt": 1, "dur": 4.0}]},
	"tanning_rack":   {"title": "ДУБИЛЬНЯ",            "needs_fuel": false, "recipes": [{"in_id": "raw_hide", "in_cnt": 1, "out_id": "leather", "out_cnt": 1, "dur": 5.0}]},
	"meat_dryer":     {"title": "СУШИЛКА ДЛЯ МЯСА",    "needs_fuel": false, "recipes": [{"in_id": "raw_meat", "in_cnt": 1, "out_id": "jerky", "out_cnt": 1, "dur": 5.0}]},
	"rain_catcher":   {"title": "ВОДОСБОРНИК",         "needs_fuel": false, "recipes": [{"in_id": "empty_bottle", "in_cnt": 1, "out_id": "water_bottle", "out_cnt": 1, "dur": 5.0}]},
	"garden_bed":     {"title": "ГРЯДКА",              "needs_fuel": false, "recipes": [{"in_id": "carrot_seed", "in_cnt": 1, "out_id": "carrot", "out_cnt": 2, "dur": 6.0}]},
}

const FUEL_OPTIONS := [
	{"id": "wood_log", "sec": 20.0, "label": "+Бревно (20с)"},
	{"id": "pine_plank", "sec": 35.0, "label": "+Доска (35с)"},
	{"id": "charcoal", "sec": 60.0, "label": "+Уголь (60с)"},
]

const TRADER_DEALS := [
	{"in_id": "wood_log", "in_cnt": 10, "out_id": "glock", "out_cnt": 1},
	{"in_id": "stone",    "in_cnt": 10, "out_id": "medkit", "out_cnt": 3},
	{"in_id": "iron_ore", "in_cnt": 8,  "out_id": "coupon_red", "out_cnt": 5},
]

const BUILD_PIECES := [
	{"id": "floor",    "name": "Пол",      "cost": "1 бревно",     "icon": "Icon_Builder_Floor"},
	{"id": "wall",     "name": "Стена",    "cost": "2 бревна",     "icon": "Icon_Builder_Walls"},
	{"id": "window",   "name": "Окно",     "cost": "2 бревна",     "icon": "Icon_Builder_Rooms"},
	{"id": "door",     "name": "Дверь",    "cost": "2 бревна",     "icon": "Icon_Bunker_door"},
	{"id": "upgrade",  "name": "Улучшить", "cost": "доски/камень", "icon": "Icon_Upgrade_new"},
	{"id": "demolish", "name": "Снести",   "cost": "возврат",      "icon": "Icon_Destroy"},
]

# DeathDialog (1-to-1 APK prefab)
var _death_root: Control = null
var _death_built: UnityUiBuilder.BuiltUi = null
var _death_info_lbl: Label = null
var _death_time_lbl: Label = null

# Real APK ConversionPanel Split-Screen Workbench Dialog (1-to-1 with ConversionPanel + RecipesDialog!)
var _conv_root: Control = null
var _conv_pockets_grid: GridContainer = null
var _conv_pack_grid: GridContainer = null
var _conv_inv_grid: GridContainer = null
var _conv_sel_inv_idx: int = -1
var _conv_btn_load: Button = null
var _conv_btn_split: Button = null
var _conv_btn_del: Button = null
var _conv_built: UnityUiBuilder.BuiltUi = null
var _conv_title_lbl: Label = null
var _conv_raw_box: VBoxContainer = null
var _conv_mat_cell: Control = null
var _conv_mat_icon: TextureRect = null
var _conv_mat_cnt: Label = null
var _conv_fuel_cell: Control = null
var _conv_fuel_icon: TextureRect = null
var _conv_fuel_cnt: Label = null
var _conv_fuel_bar_fill: ColorRect = null
var _conv_fuel_flame: TextureRect = null
var _conv_arrow_tr: TextureRect = null
var _conv_res_cell: Control = null
var _conv_res_icon: TextureRect = null
var _conv_res_ghost: TextureRect = null
var _conv_res_cnt: Label = null
var _conv_prog_bar: Control = null
var _conv_prog_fill: ColorRect = null
var _conv_prog_lbl: Label = null
var _conv_skip_btn: Button = null
var _conv_skip_lbl: Label = null
var _conv_recipes_arrow: TextureRect = null
var _conv_recipes_modal: Control = null
var _conv_recipes_box: VBoxContainer = null
var _conv_recipes_tip: Label = null
var _conv_recipes_apply_btn: Button = null
var _conv_recipes_sel_idx: int = 0
var _conv_recipes_popup: Control = null

# Real APK TransportPanel / CollectionPanel Split-Screen Chopper Dialog
var _chop_root: Control = null
var _chop_inv_grid: GridContainer = null
var _chop_trans_built: UnityUiBuilder.BuiltUi = null
var _chop_coll_built: UnityUiBuilder.BuiltUi = null
var _chop_trans_host: Control = null
var _chop_coll_host: Control = null

# Real APK RadioDialog (fullscreen) & ShowerDialog (modal)
var _radio_root: Control = null
var _radio_built: UnityUiBuilder.BuiltUi = null
var _radio_channel_idx: int = 0
var _shower_root: Control = null
var _shower_built: UnityUiBuilder.BuiltUi = null
var _shower_player: PlayerController = null

# Split-screen Utility Dialog (Specialist / Police Terminal — upgraded with APK ReputationPanel & header icon)
var _split_root: Control = null
var _split_inv_grid: GridContainer = null
var _split_icon: TextureRect = null
var _split_title: Label = null
var _split_sub: Label = null
var _split_rep_host: Control = null
var _split_rep_built: UnityUiBuilder.BuiltUi = null
var _split_rep_lvl: Label = null
var _split_rep_desc: Label = null
var _split_rep_cnt: Label = null
var _split_rep_bar: Control = null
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
	_build_apk_conversion_dialog()
	_build_apk_chopper_dialog()
	_build_apk_radio_dialog()
	_build_apk_shower_dialog()
	_build_split_util_dialog()
	_build_trader_dialog()
	_build_apk_builder_ui()
	_build_loading()


func _build_death_dialog() -> void:
	_death_built = UnityUiBuilder.build_from_pack(
		DEATH_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _death_built == null or _death_built.root == null:
		return
	_death_root = _death_built.root
	UnityUiBuilder.activate_dialog(_death_root)
	_death_root.visible = false
	add_child(_death_root)

	# Hide IAP/Ad/placeholder overlays & raw I2 keys cleanly so ONLY authentic LDoE Death screen shows!
	for hide_nm in ["CurrencyGroup", "AdsReviveButton", "CurrencyReviveButton", "FreeReviveButton", "TipGroup", "InventoryItemsScrollRect", "ReanimatorGroup", "TipGroupButton"]:
		var hn := _death_built.find_first(hide_nm)
		if hn != null:
			hn.visible = false

	# Fix Unity HorizontalLayoutGroup zero-width collapse on TimeAliveGroup ("Вы прожили: 0ч 12м")
	var tag := _death_built.find_first("TimeAliveGroup")
	if tag != null:
		tag.anchor_left = 0.5; tag.anchor_right = 0.5
		tag.offset_left = -160.0; tag.offset_right = 160.0
		var t_lbl := UnityUiBuilder.find_node(tag, "TimeAliveText") as Label
		var tg := UnityUiBuilder.find_node(tag, "TimerGroup")
		if t_lbl != null:
			t_lbl.anchor_left = 0.0; t_lbl.anchor_right = 0.55; t_lbl.anchor_top = 0.0; t_lbl.anchor_bottom = 1.0
			t_lbl.offset_left = 0.0; t_lbl.offset_right = -6.0; t_lbl.offset_top = 0.0; t_lbl.offset_bottom = 0.0
			t_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
			t_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		if tg != null:
			tg.anchor_left = 0.55; tg.anchor_right = 1.0; tg.anchor_top = 0.0; tg.anchor_bottom = 1.0
			tg.offset_left = 6.0; tg.offset_right = 0.0; tg.offset_top = 0.0; tg.offset_bottom = 0.0
			var ti := UnityUiBuilder.find_node(tg, "TimerIcon")
			if ti != null:
				ti.anchor_left = 0.0; ti.anchor_right = 0.0; ti.anchor_top = 0.5; ti.anchor_bottom = 0.5
				ti.offset_left = 0.0; ti.offset_right = 18.0; ti.offset_top = -9.0; ti.offset_bottom = 9.0
			_death_time_lbl = UnityUiBuilder.find_node(tg, "TimeText") as Label
			if _death_time_lbl != null:
				_death_time_lbl.anchor_left = 0.0; _death_time_lbl.anchor_right = 1.0; _death_time_lbl.anchor_top = 0.0; _death_time_lbl.anchor_bottom = 1.0
				_death_time_lbl.offset_left = 24.0; _death_time_lbl.offset_right = 0.0; _death_time_lbl.offset_top = 0.0; _death_time_lbl.offset_bottom = 0.0
				_death_time_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
				_death_time_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER

	# Center & wire the REAL APK ReviveButton ("ВОСКРЕСНУТЬ") — zero custom overlapping button!
	var rev_ctrl := _death_built.find_first("ReviveButton")
	if rev_ctrl != null:
		rev_ctrl.visible = true
		rev_ctrl.anchor_left = 0.5; rev_ctrl.anchor_right = 0.5
		rev_ctrl.anchor_top = 0.5; rev_ctrl.anchor_bottom = 0.5
		rev_ctrl.offset_left = -140.0; rev_ctrl.offset_right = 140.0
		rev_ctrl.offset_top = -34.0; rev_ctrl.offset_bottom = 34.0
		var rtg := UnityUiBuilder.find_node(rev_ctrl, "TextGroup")
		if rtg != null:
			rtg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			rtg.mouse_filter = Control.MOUSE_FILTER_IGNORE
			var rtxt := UnityUiBuilder.find_node(rtg, "Text") as Label
			if rtxt != null:
				rtxt.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				rtxt.text = "ВОСКРЕСНУТЬ"
				rtxt.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				rtxt.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				rtxt.add_theme_font_size_override("font_size", 22)
				rtxt.add_theme_color_override("font_color", Color.WHITE)
				rtxt.mouse_filter = Control.MOUSE_FILTER_IGNORE
		var rbtn := UnityUiBuilder.get_button(rev_ctrl)
		if rbtn != null:
			rbtn.pressed.connect(func() -> void:
				_death_root.visible = false
				InputHub.set_gameplay_blocked(false)
				respawn_requested.emit()
			)

	_death_info_lbl = Label.new()
	_death_info_lbl.anchor_left = 0.5; _death_info_lbl.anchor_right = 0.5
	_death_info_lbl.anchor_top = 0.72; _death_info_lbl.anchor_bottom = 0.72
	_death_info_lbl.offset_left = -360; _death_info_lbl.offset_right = 360
	_death_info_lbl.offset_top = -24; _death_info_lbl.offset_bottom = 24
	_death_info_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_death_info_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD
	_death_info_lbl.add_theme_font_size_override("font_size", 17)
	_death_info_lbl.add_theme_color_override("font_color", Color(0.96, 0.90, 0.84))
	_death_info_lbl.add_theme_color_override("font_shadow_color", Color(0, 0, 0, 0.85))
	if UiSpriteHelper.font_regular() != null:
		_death_info_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	_death_root.add_child(_death_info_lbl)


func show_death() -> void:
	if _death_time_lbl != null:
		var mins := maxi(1, int(Time.get_ticks_msec() / 60000))
		_death_time_lbl.text = "%d ч %d м" % [mins / 60, mins % 60] if mins >= 60 else "%d мин" % mins
	if _death_info_lbl != null:
		var loc_disp := WorldState.last_death_loc_name
		if not ("«" in loc_disp):
			loc_disp = "«%s»" % loc_disp
		if WorldState.last_death_had_corpse:
			_death_info_lbl.text = "Ваши вещи остались на вашем теле в локации %s. Вернитесь, чтобы забрать их." % loc_disp
		else:
			_death_info_lbl.text = "Вы погибли во временной локации %s — снаряжение утеряно." % loc_disp
	if _death_root != null:
		_death_root.visible = true
		InputHub.set_gameplay_blocked(true)


# ==============================================================================
# 1-TO-1 REAL APK ConversionPanel + ConversionRecipesDialog (Sawmill, Campfire, Smeltery, Sewing, etc.)
# Layout mirrors APK ConversionPanel (af86d024115d0ab624eaee85c052ccae) & 13_apk_loot_open.png split inventory.
# ==============================================================================
func _build_apk_conversion_dialog() -> void:
	_conv_root = Control.new()
	_conv_root.name = "ApkConversionWorkbenchDialog"
	_conv_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_conv_root.visible = false
	add_child(_conv_root)
	_conv_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	# 1. LEFT SIDE: Exact APK Split Inventory (Pockets 2x5 + Backpack 3x5 + bottom Use/Load/Split/Sort/Delete strip)
	var left_col := VBoxContainer.new()
	left_col.name = "LeftInventoryPanel"
	left_col.anchor_left = 0.042; left_col.anchor_right = 0.042
	left_col.offset_left = 0.0; left_col.offset_right = 392.0
	left_col.anchor_top = 0.045; left_col.anchor_bottom = 0.945
	left_col.add_theme_constant_override("separation", 10)
	_conv_root.add_child(left_col)

	var lhdr := HBoxContainer.new()
	lhdr.add_theme_constant_override("separation", 10)
	left_col.add_child(lhdr)
	var lic := TextureRect.new()
	lic.custom_minimum_size = Vector2(30, 30)
	lic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(lic, "Icon_inventory")
	lhdr.add_child(lic)
	var llbl := Label.new()
	llbl.text = AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь").to_upper()
	llbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	llbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	llbl.add_theme_font_size_override("font_size", 24)
	llbl.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94))
	if UiSpriteHelper.font_regular() != null:
		llbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	lhdr.add_child(llbl)

	# Pockets section (2x5) with vertical label like 13_apk_loot_open.png
	var pk_row := HBoxContainer.new()
	pk_row.add_theme_constant_override("separation", 6)
	left_col.add_child(pk_row)
	pk_row.add_child(_make_vertical_tag(AssetRegistry.tr_i2("ui_inventory_pockets", "КАРМАНЫ").to_upper(), 144.0))
	_conv_pockets_grid = GridContainer.new()
	_conv_pockets_grid.columns = 5
	_conv_pockets_grid.add_theme_constant_override("h_separation", 6)
	_conv_pockets_grid.add_theme_constant_override("v_separation", 6)
	pk_row.add_child(_conv_pockets_grid)
	_conv_inv_grid = _conv_pockets_grid

	var div_line := ColorRect.new()
	div_line.custom_minimum_size = Vector2(0.0, 2.0)
	div_line.color = Color(0.68, 0.72, 0.68, 0.22)
	left_col.add_child(div_line)

	# Backpack section (3x5) with vertical label
	var bp_row := HBoxContainer.new()
	bp_row.size_flags_vertical = Control.SIZE_EXPAND_FILL
	bp_row.add_theme_constant_override("separation", 6)
	left_col.add_child(bp_row)
	bp_row.add_child(_make_vertical_tag(AssetRegistry.tr_i2("ui_inventory_backpack", "РЮКЗАК").to_upper(), 218.0))
	var bp_scroll := ScrollContainer.new()
	bp_scroll.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bp_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	bp_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	bp_row.add_child(bp_scroll)
	_conv_pack_grid = GridContainer.new()
	_conv_pack_grid.columns = 5
	_conv_pack_grid.add_theme_constant_override("h_separation", 6)
	_conv_pack_grid.add_theme_constant_override("v_separation", 6)
	bp_scroll.add_child(_conv_pack_grid)

	# Bottom Inventory Action Bar matching 13_apk_loot_open.png (В СТАНОК | РАЗДЕЛИТЬ | СОРТИРОВАТЬ | УДАЛИТЬ)
	var inv_bar := HBoxContainer.new()
	inv_bar.custom_minimum_size = Vector2(0.0, 44.0)
	inv_bar.add_theme_constant_override("separation", 8)
	left_col.add_child(inv_bar)
	_conv_btn_load = _make_conv_bar_btn("В СТАНОК", 122.0, true, _on_conv_load_selected)
	inv_bar.add_child(_conv_btn_load)
	_conv_btn_split = _make_conv_bar_btn(AssetRegistry.tr_i2("ui_inventory_split", "РАЗДЕЛИТЬ").to_upper(), 116.0, false, _on_conv_split_selected)
	inv_bar.add_child(_conv_btn_split)
	var btn_sort := _make_conv_bar_btn("СОРТ.", 76.0, false, func() -> void:
		if _active_inv != null:
			_active_inv.sort_items()
			_conv_sel_inv_idx = -1
			_rebuild_workbench_ui()
	)
	inv_bar.add_child(btn_sort)
	_conv_btn_del = _make_conv_bar_btn("✕", 48.0, false, _on_conv_delete_selected)
	inv_bar.add_child(_conv_btn_del)

	# 2. RIGHT SIDE: Exact 1-to-1 APK ConversionPanel (TitlePanel + RecipesPanel + ProcessPanel + ButtonsPanel)
	var right_col := VBoxContainer.new()
	right_col.name = "ConversionPanel"
	right_col.anchor_left = 0.492; right_col.anchor_right = 0.905
	right_col.anchor_top = 0.045; right_col.anchor_bottom = 0.945
	right_col.add_theme_constant_override("separation", 12)
	_conv_root.add_child(right_col)

	# 2a. TitlePanel (Icon_Use + teal Back bar matching APK ConversionPanel/TitlePanel)
	var thdr := HBoxContainer.new()
	thdr.custom_minimum_size = Vector2(0.0, 44.0)
	thdr.add_theme_constant_override("separation", 10)
	right_col.add_child(thdr)
	var tic := TextureRect.new()
	tic.custom_minimum_size = Vector2(36, 36)
	tic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	tic.modulate = Color(1.0, 1.0, 1.0, 0.85)
	UiSpriteHelper.apply_sprite(tic, "Icon_Use")
	thdr.add_child(tic)
	var tbg := PanelContainer.new()
	tbg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	tbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.106, 0.46, 0.45, 0.86), Color(0.24, 0.72, 0.70, 0.78), 1, 0))
	thdr.add_child(tbg)
	var tmg := MarginContainer.new()
	tmg.add_theme_constant_override("margin_left", 14); tmg.add_theme_constant_override("margin_right", 14)
	tmg.add_theme_constant_override("margin_top", 4); tmg.add_theme_constant_override("margin_bottom", 4)
	tbg.add_child(tmg)
	_conv_title_lbl = Label.new()
	_conv_title_lbl.text = "СТОЛЯРНЫЙ СТАНОК"
	_conv_title_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_conv_title_lbl.add_theme_font_size_override("font_size", 22)
	_conv_title_lbl.add_theme_color_override("font_color", Color(0.96, 0.97, 0.95))
	if UiSpriteHelper.font_bold() != null:
		_conv_title_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	tmg.add_child(_conv_title_lbl)

	# 2b. RecipesPanel (exact APK yellow Icon_Recipes + "Рецепты" + right dark BgArrow with yellow ArrowUp)
	var rec_btn := Button.new()
	rec_btn.name = "RecipesPanel"
	rec_btn.custom_minimum_size = Vector2(0.0, 56.0)
	rec_btn.focus_mode = Control.FOCUS_NONE
	rec_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.16, 0.19, 0.18, 0.94), Color(0.34, 0.39, 0.36, 0.85), 1, 2))
	rec_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.20, 0.24, 0.23, 0.98), Color(0.96, 0.80, 0.16, 0.88), 1, 2))
	rec_btn.pressed.connect(func() -> void: _toggle_conv_recipes_modal(true))
	right_col.add_child(rec_btn)
	var rhb := HBoxContainer.new()
	rhb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	rhb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	rhb.add_theme_constant_override("separation", 0)
	rec_btn.add_child(rhb)
	var rpad := MarginContainer.new()
	rpad.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	rpad.mouse_filter = Control.MOUSE_FILTER_IGNORE
	rpad.add_theme_constant_override("margin_left", 16); rpad.add_theme_constant_override("margin_right", 12)
	rhb.add_child(rpad)
	var rinner := HBoxContainer.new()
	rinner.mouse_filter = Control.MOUSE_FILTER_IGNORE
	rinner.add_theme_constant_override("separation", 12)
	rpad.add_child(rinner)
	var ric := TextureRect.new()
	ric.custom_minimum_size = Vector2(28, 28)
	ric.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	ric.mouse_filter = Control.MOUSE_FILTER_IGNORE
	ric.modulate = Color(1.0, 0.804, 0.106, 1.0)
	UiSpriteHelper.apply_sprite(ric, "Icon_Recipes")
	rinner.add_child(ric)
	var rlbl := Label.new()
	rlbl.text = AssetRegistry.tr_i2("ui_conversion_recipes", "Рецепты")
	rlbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	rlbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	rlbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	rlbl.add_theme_font_size_override("font_size", 19)
	rlbl.add_theme_color_override("font_color", Color(0.96, 0.93, 0.78))
	if UiSpriteHelper.font_bold() != null:
		rlbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	rinner.add_child(rlbl)
	var r_arr_box := PanelContainer.new()
	r_arr_box.custom_minimum_size = Vector2(56.0, 56.0)
	r_arr_box.mouse_filter = Control.MOUSE_FILTER_IGNORE
	r_arr_box.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.13, 0.13, 0.96), Color(0.28, 0.32, 0.30, 0.70), 1, 0))
	rhb.add_child(r_arr_box)
	_conv_recipes_arrow = TextureRect.new()
	_conv_recipes_arrow.custom_minimum_size = Vector2(20, 20)
	_conv_recipes_arrow.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	_conv_recipes_arrow.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	_conv_recipes_arrow.flip_v = true
	_conv_recipes_arrow.modulate = Color(1.0, 0.804, 0.106, 1.0)
	_conv_recipes_arrow.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(_conv_recipes_arrow, "ArrowUp")
	r_arr_box.add_child(_conv_recipes_arrow)

	# 2c. ProcessPanel (exact APK CellFrame dark card: RawPanel -> Arrow -> ResultCell + ResultInfo/ProgressBar)
	var proc_panel := PanelContainer.new()
	proc_panel.name = "ProcessPanel"
	proc_panel.size_flags_vertical = Control.SIZE_EXPAND_FILL
	proc_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.135, 0.160, 0.155, 0.92), Color(0.30, 0.36, 0.34, 0.84), 1, 2))
	right_col.add_child(proc_panel)

	var proc_center := CenterContainer.new()
	proc_center.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	proc_panel.add_child(proc_center)

	var proc_hb := HBoxContainer.new()
	proc_hb.alignment = BoxContainer.ALIGNMENT_CENTER
	proc_hb.add_theme_constant_override("separation", 34)
	proc_center.add_child(proc_hb)

	# RawPanel (VBoxContainer centered vertically so non-fuel wood_workbench centers MaterialCell cleanly!)
	_conv_raw_box = VBoxContainer.new()
	_conv_raw_box.name = "RawPanel"
	_conv_raw_box.alignment = BoxContainer.ALIGNMENT_CENTER
	_conv_raw_box.add_theme_constant_override("separation", 18)
	proc_hb.add_child(_conv_raw_box)

	# MaterialCell (136x136 CellFrameDark, drag-drop target + click to withdraw/load!)
	_conv_mat_cell = _make_conv_slot_box(Vector2(136, 136), false)
	_conv_mat_cell.name = "MaterialCell"
	_conv_raw_box.add_child(_conv_mat_cell)
	_conv_mat_icon = _conv_mat_cell.get_node("Icon") as TextureRect
	_conv_mat_cnt = _conv_mat_cell.get_node("Count") as Label
	var mdrop := ApkCellDropOverlay.new()
	mdrop.setup("input", self, _on_conv_mat_cell_clicked)
	_conv_mat_cell.add_child(mdrop)

	# FuelCell (136x136, hidden on wood_workbench / sewing_table / rain_catcher / garden_bed!)
	_conv_fuel_cell = _make_conv_slot_box(Vector2(136, 136), true)
	_conv_fuel_cell.name = "FuelCell"
	_conv_raw_box.add_child(_conv_fuel_cell)
	_conv_fuel_icon = _conv_fuel_cell.get_node("Icon") as TextureRect
	_conv_fuel_cnt = _conv_fuel_cell.get_node("Count") as Label
	_conv_fuel_flame = _conv_fuel_cell.get_node("Flame") as TextureRect
	_conv_fuel_bar_fill = _conv_fuel_cell.get_node("BurnTrack/BurnFill") as ColorRect
	var fdrop := ApkCellDropOverlay.new()
	fdrop.setup("fuel", self, _on_conv_fuel_cell_clicked)
	_conv_fuel_cell.add_child(fdrop)

	# Arrow (PointerStore flipped horizontally so it points RIGHT -> from MaterialCell to ResultCell!)
	_conv_arrow_tr = TextureRect.new()
	_conv_arrow_tr.name = "Arrow"
	_conv_arrow_tr.custom_minimum_size = Vector2(26, 48)
	_conv_arrow_tr.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	_conv_arrow_tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	_conv_arrow_tr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
	_conv_arrow_tr.flip_h = true
	_conv_arrow_tr.modulate = Color(0.45, 0.54, 0.52, 0.90)
	_conv_arrow_tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(_conv_arrow_tr, "PointerStore")
	proc_hb.add_child(_conv_arrow_tr)

	# Result Slot (identical 136x136 size, vertically aligned 1:1 with MaterialCell & Arrow; ProgressBar hangs cleanly below!)
	var res_anchor := Control.new()
	res_anchor.custom_minimum_size = Vector2(136.0, 136.0)
	res_anchor.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	proc_hb.add_child(res_anchor)

	_conv_res_cell = _make_conv_slot_box(Vector2(136, 136), false)
	_conv_res_cell.name = "ResultCell"
	_conv_res_cell.position = Vector2.ZERO
	_conv_res_cell.size = Vector2(136.0, 136.0)
	res_anchor.add_child(_conv_res_cell)
	_conv_res_ghost = TextureRect.new()
	_conv_res_ghost.name = "GhostPreview"
	_conv_res_ghost.anchor_left = 0.0; _conv_res_ghost.anchor_right = 1.0
	_conv_res_ghost.anchor_top = 0.0; _conv_res_ghost.anchor_bottom = 1.0
	_conv_res_ghost.offset_left = 18.0; _conv_res_ghost.offset_right = -18.0
	_conv_res_ghost.offset_top = 18.0; _conv_res_ghost.offset_bottom = -18.0
	_conv_res_ghost.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	_conv_res_ghost.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
	_conv_res_ghost.modulate = Color(1.0, 1.0, 1.0, 0.42)
	_conv_res_ghost.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_conv_res_ghost.visible = false
	_conv_res_cell.add_child(_conv_res_ghost)
	_conv_res_icon = _conv_res_cell.get_node("Icon") as TextureRect
	_conv_res_cnt = _conv_res_cell.get_node("Count") as Label
	var rclick := Button.new()
	rclick.flat = true
	rclick.focus_mode = Control.FOCUS_NONE
	rclick.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	rclick.pressed.connect(_collect_bench_output)
	_conv_res_cell.add_child(rclick)

	# ProgressBar + Time Label anchored cleanly below ResultCell (zero vertical shift of ResultCell!)
	var pwrap := VBoxContainer.new()
	pwrap.position = Vector2(0.0, 146.0)
	pwrap.size = Vector2(136.0, 36.0)
	pwrap.add_theme_constant_override("separation", 4)
	res_anchor.add_child(pwrap)
	_conv_prog_bar = Panel.new()
	_conv_prog_bar.custom_minimum_size = Vector2(136.0, 10.0)
	_conv_prog_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.10, 0.95), Color(0.24, 0.30, 0.29, 0.85), 1, 2))
	pwrap.add_child(_conv_prog_bar)
	_conv_prog_fill = ColorRect.new()
	_conv_prog_fill.anchor_left = 0.0; _conv_prog_fill.anchor_right = 0.0
	_conv_prog_fill.anchor_top = 0.0; _conv_prog_fill.anchor_bottom = 1.0
	_conv_prog_fill.offset_left = 1.0; _conv_prog_fill.offset_top = 1.0; _conv_prog_fill.offset_bottom = -1.0
	_conv_prog_fill.color = Color(0.14, 0.85, 0.80, 1.0)
	_conv_prog_bar.add_child(_conv_prog_fill)
	_conv_prog_lbl = Label.new()
	_conv_prog_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_conv_prog_lbl.add_theme_font_size_override("font_size", 14)
	_conv_prog_lbl.add_theme_color_override("font_color", Color(0.86, 0.90, 0.88))
	if UiSpriteHelper.font_bold() != null:
		_conv_prog_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	pwrap.add_child(_conv_prog_lbl)

	# 2d. ButtonsPanel (Centered APK SkipButton / Collect button directly under ProcessPanel)
	var bcenter := CenterContainer.new()
	bcenter.custom_minimum_size = Vector2(0.0, 56.0)
	right_col.add_child(bcenter)
	_conv_skip_btn = Button.new()
	_conv_skip_btn.name = "SkipButton"
	_conv_skip_btn.custom_minimum_size = Vector2(264.0, 54.0)
	_conv_skip_btn.focus_mode = Control.FOCUS_NONE
	_conv_skip_btn.pressed.connect(_on_conv_action_btn)
	bcenter.add_child(_conv_skip_btn)
	_conv_skip_lbl = Label.new()
	_conv_skip_lbl.text = "УСКОРИТЬ"
	_conv_skip_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_conv_skip_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_conv_skip_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_conv_skip_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_conv_skip_lbl.add_theme_font_size_override("font_size", 18)
	_conv_skip_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_conv_skip_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_conv_skip_btn.add_child(_conv_skip_lbl)

	# 3. Vertical Close Strip matching all APK split-screen dialogs
	_conv_root.add_child(LootDialogView.make_close_strip(close_utility))

	# 4. REAL APK ConversionRecipesDialog Modal (3d34193ff01a88f164032ceb3e2ebe2c/RecipesDialog + RecipeItem!)
	_build_conv_recipes_modal()


func _build_conv_recipes_modal() -> void:
	_conv_recipes_modal = Control.new()
	_conv_recipes_modal.name = "ConversionRecipesDialog"
	_conv_recipes_modal.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_conv_recipes_modal.visible = false
	_conv_root.add_child(_conv_recipes_modal)
	_conv_recipes_popup = _conv_recipes_modal

	var dim := ColorRect.new()
	dim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	dim.color = Color(0.04, 0.05, 0.05, 0.78)
	dim.mouse_filter = Control.MOUSE_FILTER_STOP
	_conv_recipes_modal.add_child(dim)

	var win := PanelContainer.new()
	win.anchor_left = 0.5; win.anchor_right = 0.5
	win.anchor_top = 0.5; win.anchor_bottom = 0.5
	win.offset_left = -380.0; win.offset_right = 380.0
	win.offset_top = -255.0; win.offset_bottom = 255.0
	win.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.15, 0.17, 0.16, 0.98), Color(0.32, 0.42, 0.40, 0.95), 2, 3))
	_conv_recipes_modal.add_child(win)

	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 22); mg.add_theme_constant_override("margin_right", 22)
	mg.add_theme_constant_override("margin_top", 18); mg.add_theme_constant_override("margin_bottom", 18)
	win.add_child(mg)
	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 14)
	mg.add_child(vb)

	# Modal Header ("ВСЕ РЕЦЕПТЫ" + × close button)
	var hrow := HBoxContainer.new()
	hrow.add_theme_constant_override("separation", 10)
	vb.add_child(hrow)
	var hic := TextureRect.new()
	hic.custom_minimum_size = Vector2(28, 28)
	hic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	hic.modulate = Color(1.0, 0.804, 0.106, 1.0)
	UiSpriteHelper.apply_sprite(hic, "Icon_Recipes")
	hrow.add_child(hic)
	var hlbl := Label.new()
	hlbl.text = AssetRegistry.tr_i2("ui_conversion_all_recipes", "Все рецепты").to_upper()
	hlbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	hlbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	hlbl.add_theme_font_size_override("font_size", 22)
	hlbl.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94))
	if UiSpriteHelper.font_bold() != null:
		hlbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hrow.add_child(hlbl)
	var xbtn := Button.new()
	xbtn.text = "✕"
	xbtn.custom_minimum_size = Vector2(40, 40)
	xbtn.focus_mode = Control.FOCUS_NONE
	xbtn.add_theme_font_size_override("font_size", 20)
	xbtn.add_theme_color_override("font_color", Color(0.88, 0.90, 0.88))
	xbtn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.20, 0.23, 0.22, 0.90), Color(0.40, 0.44, 0.42, 0.80), 1, 3))
	xbtn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.32, 0.22, 0.22, 0.95), Color(0.90, 0.40, 0.40, 0.90), 1, 3))
	xbtn.pressed.connect(func() -> void: _toggle_conv_recipes_modal(false))
	hrow.add_child(xbtn)

	var rsc := ScrollContainer.new()
	rsc.size_flags_vertical = Control.SIZE_EXPAND_FILL
	rsc.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	vb.add_child(rsc)
	_conv_recipes_box = VBoxContainer.new()
	_conv_recipes_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_conv_recipes_box.add_theme_constant_override("separation", 8)
	rsc.add_child(_conv_recipes_box)

	# BottomGroup (gold RecipesTips on left + cyan ChooseRecipeButton on right)
	var btm := HBoxContainer.new()
	btm.custom_minimum_size = Vector2(0.0, 52.0)
	btm.add_theme_constant_override("separation", 14)
	vb.add_child(btm)
	_conv_recipes_tip = Label.new()
	_conv_recipes_tip.text = "Выберите рецепт или перетащите сырьё из инвентаря"
	_conv_recipes_tip.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_conv_recipes_tip.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_conv_recipes_tip.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_conv_recipes_tip.add_theme_font_size_override("font_size", 14)
	_conv_recipes_tip.add_theme_color_override("font_color", Color(1.0, 0.776, 0.161))
	btm.add_child(_conv_recipes_tip)

	_conv_recipes_apply_btn = Button.new()
	_conv_recipes_apply_btn.text = "ВЫБРАТЬ РЕЦЕПТ"
	_conv_recipes_apply_btn.custom_minimum_size = Vector2(238.0, 50.0)
	_conv_recipes_apply_btn.focus_mode = Control.FOCUS_NONE
	_conv_recipes_apply_btn.add_theme_font_size_override("font_size", 16)
	_conv_recipes_apply_btn.add_theme_color_override("font_color", Color.WHITE)
	_conv_recipes_apply_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.08, 0.44, 0.43, 0.96), Color(0.20, 0.90, 0.85, 0.96), 2, 3))
	_conv_recipes_apply_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.11, 0.54, 0.52, 1.0), Color(0.32, 0.98, 0.94, 1.0), 2, 3))
	_conv_recipes_apply_btn.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.18, 0.20, 0.20, 0.82), Color(0.34, 0.38, 0.36, 0.55), 1, 3))
	if UiSpriteHelper.font_bold() != null:
		_conv_recipes_apply_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_conv_recipes_apply_btn.pressed.connect(_on_conv_apply_selected_recipe)
	btm.add_child(_conv_recipes_apply_btn)


func _make_vertical_tag(txt: String, h: float) -> Control:
	var holder := Control.new()
	holder.custom_minimum_size = Vector2(20.0, h)
	holder.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var lbl := Label.new()
	lbl.text = txt
	lbl.rotation_degrees = -90.0
	lbl.position = Vector2(0.0, h - 8.0)
	lbl.size = Vector2(h - 12.0, 20.0)
	lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	lbl.add_theme_font_size_override("font_size", 12)
	lbl.add_theme_color_override("font_color", Color(0.84, 0.87, 0.83, 0.86))
	if UiSpriteHelper.font_regular() != null:
		lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	holder.add_child(lbl)
	return holder


func _make_conv_bar_btn(txt: String, w: float, accent: bool, cb: Callable) -> Button:
	var b := Button.new()
	b.text = txt
	b.custom_minimum_size = Vector2(w, 42.0)
	b.focus_mode = Control.FOCUS_NONE
	b.add_theme_font_size_override("font_size", 13)
	b.add_theme_color_override("font_color", Color(0.95, 0.97, 0.95))
	b.add_theme_color_override("font_disabled_color", Color(0.72, 0.76, 0.74, 0.82))
	var bg := Color(0.09, 0.42, 0.40, 0.94) if accent else Color(0.18, 0.21, 0.20, 0.92)
	var bd := Color(0.24, 0.86, 0.82, 0.92) if accent else Color(0.36, 0.40, 0.38, 0.82)
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, 2 if accent else 1, 2))
	b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.10), bd.lightened(0.10), 2 if accent else 1, 2))
	b.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.14, 0.16, 0.16, 0.70), Color(0.28, 0.31, 0.30, 0.50), 1, 2))
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b


func _make_conv_slot_box(sz: Vector2, is_fuel: bool) -> Panel:
	var p := Panel.new()
	p.custom_minimum_size = sz
	p.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.095, 0.118, 0.114, 0.95), Color(0.34, 0.42, 0.40, 0.90), 2, 4))
	if is_fuel:
		var fl := TextureRect.new()
		fl.name = "Flame"
		fl.anchor_left = 0.24; fl.anchor_right = 0.76
		fl.anchor_top = 0.20; fl.anchor_bottom = 0.72
		fl.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		fl.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		fl.modulate = Color(0.95, 0.56, 0.16, 0.40)
		fl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_sprite(fl, "Icon_Fuel")
		p.add_child(fl)
		var bt := ColorRect.new()
		bt.name = "BurnTrack"
		bt.anchor_left = 0.07; bt.anchor_right = 0.93
		bt.anchor_top = 0.91; bt.anchor_bottom = 0.96
		bt.color = Color(0.06, 0.07, 0.07, 0.92)
		bt.mouse_filter = Control.MOUSE_FILTER_IGNORE
		p.add_child(bt)
		var bf := ColorRect.new()
		bf.name = "BurnFill"
		bf.anchor_left = 0.0; bf.anchor_right = 0.0
		bf.anchor_top = 0.0; bf.anchor_bottom = 1.0
		bf.color = Color(0.96, 0.54, 0.14, 0.95)
		bf.mouse_filter = Control.MOUSE_FILTER_IGNORE
		bt.add_child(bf)
	var ic := TextureRect.new()
	ic.name = "Icon"
	ic.anchor_left = 0.0; ic.anchor_right = 1.0
	ic.anchor_top = 0.0; ic.anchor_bottom = 1.0
	ic.offset_left = 14.0; ic.offset_right = -14.0
	ic.offset_top = 10.0; ic.offset_bottom = -28.0 if is_fuel else -18.0
	ic.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	ic.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	ic.visible = false
	p.add_child(ic)
	var cnt := Label.new()
	cnt.name = "Count"
	cnt.anchor_left = 0.0; cnt.anchor_right = 1.0
	cnt.anchor_top = 1.0; cnt.anchor_bottom = 1.0
	cnt.offset_left = 6.0; cnt.offset_right = -8.0
	cnt.offset_top = -36.0 if is_fuel else -28.0
	cnt.offset_bottom = -14.0 if is_fuel else -4.0
	cnt.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	cnt.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
	cnt.add_theme_font_size_override("font_size", 16)
	cnt.add_theme_color_override("font_color", Color.WHITE)
	cnt.add_theme_color_override("font_outline_color", Color.BLACK)
	cnt.add_theme_constant_override("outline_size", 3)
	cnt.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.font_bold() != null:
		cnt.add_theme_font_override("font", UiSpriteHelper.font_bold())
	p.add_child(cnt)
	return p


func _toggle_conv_recipes_modal(open_flag: bool) -> void:
	if _conv_recipes_modal == null:
		return
	_conv_recipes_modal.visible = open_flag
	if _conv_recipes_arrow != null:
		_conv_recipes_arrow.flip_v = not open_flag
	if open_flag:
		_refresh_conv_recipes_modal()


func _on_conv_mat_cell_clicked() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	var wb: Dictionary = (WorldState.home_workbenches.get(_active_bench, {}) as Dictionary).duplicate(true)
	var q_cnt := int(wb.get("queued", 0))
	var in_id := str(wb.get("in_id", ""))
	if q_cnt > 0 and not in_id.is_empty():
		var in_per := maxi(1, int(wb.get("in_per", 1)))
		var ret_n := q_cnt * in_per
		var added := _active_inv.add_item(in_id, ret_n)
		if added > 0:
			var ret_batches := int(added / in_per)
			wb["queued"] = maxi(0, q_cnt - maxi(1, ret_batches))
			if int(wb["queued"]) <= 0:
				wb["progress"] = 0.0
			WorldState.home_workbenches[_active_bench] = wb
			AudioHub.play_sfx("sounds_loot_stone_wood_open", -4.0)
			EventBus.toast_requested.emit("Возвращено в инвентарь: %d × %s" % [added, str(ConfigDB.get_item(in_id).get("name", in_id))])
			_rebuild_workbench_ui()
		else:
			EventBus.toast_requested.emit("Инвентарь полон!")
	else:
		_quick_load_bench_input()


func _on_conv_fuel_cell_clicked() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	var wb: Dictionary = (WorldState.home_workbenches.get(_active_bench, {}) as Dictionary).duplicate(true)
	var f_stack := int(wb.get("fuel_stack_count", 0))
	var f_id := str(wb.get("fuel_stack_id", "wood_log"))
	if f_stack > 0 and not f_id.is_empty():
		var added := _active_inv.add_item(f_id, f_stack)
		if added > 0:
			wb["fuel_stack_count"] = maxi(0, f_stack - added)
			WorldState.home_workbenches[_active_bench] = wb
			AudioHub.play_sfx("sounds_loot_stone_wood_open", -4.0)
			_rebuild_workbench_ui()
		else:
			EventBus.toast_requested.emit("Инвентарь полон!")
	else:
		_quick_load_bench_fuel()


func _on_conv_load_selected() -> void:
	if _active_inv == null or _conv_sel_inv_idx < 0:
		_quick_load_bench_input()
		return
	on_bench_item_clicked_auto(_conv_sel_inv_idx)


func _on_conv_split_selected() -> void:
	if _active_inv == null or _conv_sel_inv_idx < 0:
		return
	if _active_inv.split_stack(_conv_sel_inv_idx) >= 0:
		_rebuild_workbench_ui()


func _on_conv_delete_selected() -> void:
	if _active_inv == null or _conv_sel_inv_idx < 0:
		return
	_active_inv.clear_slot(_conv_sel_inv_idx)
	_conv_sel_inv_idx = -1
	_rebuild_workbench_ui()


func on_bench_slot_clicked(inv_idx: int, is_double: bool) -> void:
	if _active_inv == null:
		return
	if is_double:
		on_bench_item_clicked_auto(inv_idx)
		return
	_conv_sel_inv_idx = -1 if (_conv_sel_inv_idx == inv_idx) else inv_idx
	_rebuild_workbench_ui()


func on_bench_item_clicked_auto(inv_idx: int) -> void:
	if _active_inv == null or _active_bench.is_empty():
		return
	var slot := _active_inv.get_slot(inv_idx)
	if InventoryComp.is_slot_empty(slot):
		return
	var iid := str(slot["item_id"])
	var cfg: Dictionary = BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])
	for r_v in (cfg["recipes"] as Array):
		if str((r_v as Dictionary)["in_id"]) == iid:
			on_bench_item_dropped(inv_idx, "input")
			return
	if bool(cfg.get("needs_fuel", false)):
		for fo_v in FUEL_OPTIONS:
			if str((fo_v as Dictionary)["id"]) == iid:
				on_bench_item_dropped(inv_idx, "fuel")
				return
	EventBus.toast_requested.emit("Этот предмет не подходит для «%s»!" % str(cfg["title"]))


func _set_apk_cell_visual(cell: Control, item_id: String, count_txt: String, show_burn: bool = false) -> void:
	if cell == null:
		return
	var raw_ic: Control = cell.get_node_or_null("ItemIcon") as Control
	if raw_ic == null:
		raw_ic = cell.get_node_or_null("Image") as Control
	if raw_ic == null:
		raw_ic = cell.get_node_or_null("Icon") as Control
	if raw_ic == null:
		raw_ic = UnityUiBuilder.find_node(cell, "ItemIcon")
	var ic: TextureRect = raw_ic as TextureRect
	if ic == null and raw_ic != null:
		raw_ic.visible = false
		ic = cell.get_node_or_null("_ItemIconTR") as TextureRect
		if ic == null:
			ic = TextureRect.new()
			ic.name = "_ItemIconTR"
			ic.anchor_left = raw_ic.anchor_left; ic.anchor_right = raw_ic.anchor_right
			ic.anchor_top = raw_ic.anchor_top; ic.anchor_bottom = raw_ic.anchor_bottom
			ic.offset_left = raw_ic.offset_left; ic.offset_right = raw_ic.offset_right
			ic.offset_top = raw_ic.offset_top; ic.offset_bottom = raw_ic.offset_bottom
			ic.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
			ic.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
			ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
			cell.add_child(ic)
	if ic != null:
		if not ic.has_meta("_orig_tex"):
			ic.set_meta("_orig_tex", ic.texture)
			ic.set_meta("_orig_mat", ic.material)
			ic.set_meta("_orig_mod", ic.self_modulate)
		if item_id.is_empty():
			var orig_tex: Variant = ic.get_meta("_orig_tex", null)
			if orig_tex is Texture2D and cell.get_node_or_null("Burning") != null:
				ic.texture = orig_tex as Texture2D
				ic.material = ic.get_meta("_orig_mat", null) as Material
				ic.self_modulate = ic.get_meta("_orig_mod", Color(1, 1, 1, 0.47)) as Color
				ic.visible = true
			else:
				ic.texture = null
				ic.material = null
				ic.visible = false
		else:
			ic.self_modulate = Color.WHITE
			ic.visible = true
			UiSpriteHelper.apply_item_icon(ic, item_id)
	var cnt: Label = cell.get_node_or_null("Count") as Label
	if cnt == null:
		cnt = UnityUiBuilder.find_node(cell, "Count") as Label
	if cnt != null:
		cnt.text = count_txt
		cnt.visible = not count_txt.is_empty()
		cnt.add_theme_color_override("font_color", Color.WHITE)
		cnt.add_theme_color_override("font_outline_color", Color.BLACK)
		cnt.add_theme_constant_override("outline_size", 3)
	var burn := cell.get_node_or_null("Burning") as Control
	if burn == null:
		burn = UnityUiBuilder.find_node(cell, "Burning")
	if burn != null:
		burn.visible = show_burn


func _quick_load_bench_input() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	var cfg: Dictionary = BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])
	for r_v in (cfg["recipes"] as Array):
		var r := r_v as Dictionary
		var iid := str(r["in_id"])
		if _active_inv.count_item(iid) >= int(r["in_cnt"]):
			for idx in range(_active_inv.get_capacity()):
				var sl := _active_inv.get_slot(idx)
				if str(sl.get("item_id", "")) == iid:
					on_bench_item_dropped(idx, "input")
					return
	EventBus.toast_requested.emit("Перетащите подходящее сырьё из инвентаря слева в эту ячейку!")


func _quick_load_bench_fuel() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	for fo_v in FUEL_OPTIONS:
		var fid := str((fo_v as Dictionary)["id"])
		for idx in range(_active_inv.get_capacity()):
			var sl := _active_inv.get_slot(idx)
			if str(sl.get("item_id", "")) == fid:
				on_bench_item_dropped(idx, "fuel")
				return
	EventBus.toast_requested.emit("Нет топлива (брёвна, доски или уголь) в инвентаре!")


func _collect_bench_output() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	var wb: Dictionary = (WorldState.home_workbenches.get(_active_bench, {}) as Dictionary).duplicate(true)
	var r_cnt := int(wb.get("ready", 0))
	var out_id := str(wb.get("out_id", ""))
	if r_cnt <= 0 or out_id.is_empty():
		return
	var added := _active_inv.add_item(out_id, r_cnt)
	wb["ready"] = maxi(0, r_cnt - added)
	WorldState.home_workbenches[_active_bench] = wb
	if added > 0:
		AudioHub.play_sfx("sounds_loot_stone_wood_open", -4.0)
		EventBus.toast_requested.emit("Получено %d × %s" % [added, str(ConfigDB.get_item(out_id).get("name", out_id))])
	else:
		EventBus.toast_requested.emit("Инвентарь полон!")
	_rebuild_workbench_ui()


func _on_conv_action_btn() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	var wb: Dictionary = (WorldState.home_workbenches.get(_active_bench, {}) as Dictionary).duplicate(true)
	if int(wb.get("ready", 0)) > 0:
		_collect_bench_output()
		return
	if int(wb.get("queued", 0)) > 0:
		# Instant finish current batch
		var out_per := maxi(1, int(wb.get("out_per", 1)))
		wb["queued"] = maxi(0, int(wb.get("queued", 0)) - 1)
		wb["ready"] = int(wb.get("ready", 0)) + out_per
		wb["progress"] = 0.0
		WorldState.home_workbenches[_active_bench] = wb
		AudioHub.play_sfx("sounds_character_craft_success", -4.0)
		_rebuild_workbench_ui()
		return
	_quick_load_bench_input()


# ==============================================================================
# 1-TO-1 REAL APK TransportPanel & CollectionPanel (Chopper)
# ==============================================================================
func _build_apk_chopper_dialog() -> void:
	_chop_root = Control.new()
	_chop_root.name = "ApkChopperDialog"
	_chop_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_chop_root.visible = false
	add_child(_chop_root)
	_chop_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_chop_inv_grid = _add_left_inventory_panel(_chop_root)

	_chop_trans_host = Control.new()
	_chop_trans_host.anchor_left = 0.475; _chop_trans_host.anchor_right = 0.915
	_chop_trans_host.anchor_top = 0.02; _chop_trans_host.anchor_bottom = 0.98
	_chop_root.add_child(_chop_trans_host)
	_chop_trans_built = UnityUiBuilder.build_from_pack(
		TRANSPORT_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _chop_trans_built != null and _chop_trans_built.root != null:
		_chop_trans_host.add_child(_chop_trans_built.root)
		# Prevent BikeLevelBar/ExpBar green strip from intersecting CagroPanel ("ЯЩИК ДЛЯ РУДЫ")
		var ch_hdr := _chop_trans_built.find_first("Header")
		if ch_hdr != null:
			ch_hdr.offset_top -= 8.0
			ch_hdr.offset_bottom -= 12.0
		var ch_exp := _chop_trans_built.find_first("ExpBar")
		if ch_exp != null:
			ch_exp.offset_top -= 4.0
			ch_exp.offset_bottom -= 4.0
		var ch_cargo := _chop_trans_built.find_first("CagroPanel")
		if ch_cargo != null:
			ch_cargo.offset_top += 14.0
			ch_cargo.offset_bottom += 14.0
		var bp_plus := UnityUiBuilder.get_button(_chop_trans_built.find_first("ButtonPlus"))
		if bp_plus != null:
			bp_plus.pressed.connect(func() -> void:
				if _active_inv != null and WorldState.refuel_chopper(_active_inv):
					_refresh_apk_chopper_ui()
			)
		var bp_minus := UnityUiBuilder.get_button(_chop_trans_built.find_first("ButtonMinus"))
		if bp_minus != null:
			bp_minus.pressed.connect(func() -> void:
				if _active_inv != null and WorldState.chopper_fuel >= 25.0 and _active_inv.count_item("empty_bottle") > 0:
					_active_inv.remove_item("empty_bottle", 1)
					WorldState.chopper_fuel = maxf(0.0, WorldState.chopper_fuel - 25.0)
					_active_inv.add_item("gasoline", 1)
					_refresh_apk_chopper_ui()
			)
		var fc := _chop_trans_built.find_first("FuelCell")
		if fc != null:
			_add_slot_border_frame(fc, 3)
			var fdrop := ApkCellDropOverlay.new()
			fdrop.setup("chopper_fuel", self, func() -> void:
				if _active_inv != null and WorldState.refuel_chopper(_active_inv):
					_refresh_apk_chopper_ui()
			)
			fc.add_child(fdrop)
		var bcells_init := _chop_trans_built.find_first("Cells")
		if bcells_init != null:
			for ch_bc in bcells_init.get_children():
				if ch_bc is Control:
					_add_slot_border_frame(ch_bc as Control, 3)
		var cp_init := _chop_trans_built.find_first("CagroPanel")
		if cp_init != null:
			var cargo_cell := UnityUiBuilder.find_node(cp_init, "Icon")
			if cargo_cell != null and cargo_cell.get_parent() is Control and cargo_cell.get_parent() != cp_init:
				_add_slot_border_frame(cargo_cell.get_parent() as Control, 3)
		var bpanel := _chop_trans_built.find_first("ButtonsPanel")
		if bpanel != null:
			bpanel.visible = true
			bpanel.offset_left += 24.0
			bpanel.offset_right -= 24.0
			bpanel.offset_top += 6.0
			bpanel.offset_bottom += 6.0
			var bta_c := UnityUiBuilder.find_node(bpanel, "ButtonTakeAll")
			if bta_c != null:
				bta_c.self_modulate = Color(0.0, 0.0, 0.0, 0.0)
				var p1 := Panel.new()
				p1.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				p1.offset_left = 10.0; p1.offset_right = -4.0
				p1.mouse_filter = Control.MOUSE_FILTER_IGNORE
				p1.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.42, 0.41, 0.96), Color(0.28, 0.86, 0.82, 0.96), 2, 2))
				bta_c.add_child(p1)
				bta_c.move_child(p1, 0)
			var bta_l := UnityUiBuilder.find_label(bta_c)
			if bta_l != null:
				bta_l.add_theme_color_override("font_color", Color.WHITE)
				bta_l.add_theme_font_size_override("font_size", 16)
			var bta := UnityUiBuilder.get_button(bta_c)
			if bta != null:
				bta.pressed.connect(_chopper_take_all)
			var baa_c := UnityUiBuilder.find_node(bpanel, "ButtonAddUpAll")
			if baa_c != null:
				baa_c.self_modulate = Color(0.0, 0.0, 0.0, 0.0)
				var p2 := Panel.new()
				p2.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				p2.offset_left = 4.0; p2.offset_right = -10.0
				p2.mouse_filter = Control.MOUSE_FILTER_IGNORE
				p2.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.42, 0.41, 0.96), Color(0.28, 0.86, 0.82, 0.96), 2, 2))
				baa_c.add_child(p2)
				baa_c.move_child(p2, 0)
			var baa_l := UnityUiBuilder.find_label(baa_c)
			if baa_l != null:
				baa_l.add_theme_color_override("font_color", Color.WHITE)
				baa_l.add_theme_font_size_override("font_size", 15)
			var baa := UnityUiBuilder.get_button(baa_c)
			if baa != null:
				baa.pressed.connect(close_utility)

	_chop_coll_host = Control.new()
	_chop_coll_host.anchor_left = 0.475; _chop_coll_host.anchor_right = 0.915
	_chop_coll_host.anchor_top = 0.02; _chop_coll_host.anchor_bottom = 0.98
	_chop_coll_host.visible = false
	_chop_root.add_child(_chop_coll_host)
	_chop_coll_built = UnityUiBuilder.build_from_pack(
		COLLECTION_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _chop_coll_built != null and _chop_coll_built.root != null:
		var croot := _chop_coll_built.root
		# CRITICAL: APK CollectionPanel root has apos=[890,-375] for full 1334x750 canvas; fill _chop_coll_host instead!
		croot.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		_chop_coll_host.add_child(croot)

		# 1. TitlePanel: unified authentic LDoE teal header bar with Icon_CollectionChopper inside left margin
		var tp := _chop_coll_built.find_first("TitlePanel")
		if tp != null:
			tp.anchor_left = 0.0; tp.anchor_right = 1.0
			tp.anchor_top = 0.0; tp.anchor_bottom = 0.0
			tp.offset_left = 10.0; tp.offset_right = -10.0
			tp.offset_top = 10.0; tp.offset_bottom = 58.0
			var tc := UnityUiBuilder.find_node(tp, "Container")
			if tc != null:
				tc.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				var thdr := UnityUiBuilder.find_node(tc, "Header")
				if thdr != null:
					thdr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					thdr.offset_top = 2.0; thdr.offset_bottom = -2.0
					var ttxt := UnityUiBuilder.find_label(thdr)
					if ttxt != null:
						ttxt.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
						ttxt.offset_left = 54.0; ttxt.offset_right = -12.0
						ttxt.text = "СБОРКА ЧОППЕРА"
						ttxt.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
						ttxt.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
						ttxt.add_theme_font_size_override("font_size", 22)
						ttxt.add_theme_color_override("font_color", Color(0.96, 0.99, 0.97, 1.0))
						if UiSpriteHelper.font_bold() != null:
							ttxt.add_theme_font_override("font", UiSpriteHelper.font_bold())
				var tic := UnityUiBuilder.find_node(tc, "Icon") as TextureRect
				if tic != null:
					tic.anchor_left = 0.0; tic.anchor_right = 0.0
					tic.anchor_top = 0.5; tic.anchor_bottom = 0.5
					tic.offset_left = 10.0; tic.offset_right = 46.0
					tic.offset_top = -18.0; tic.offset_bottom = 18.0
					UiSpriteHelper.apply_sprite(tic, "Icon_CollectionChopper")
					tic.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
					tc.move_child(tic, tc.get_child_count() - 1)

		# 2. BlueprintPanel: authentic Image_BlueprintChopper cleanly centered inside blueprint frame
		var bp_panel := _chop_coll_built.find_first("BlueprintPanel")
		if bp_panel != null:
			bp_panel.anchor_left = 0.0; bp_panel.anchor_right = 1.0
			bp_panel.anchor_top = 0.0; bp_panel.anchor_bottom = 0.0
			bp_panel.offset_left = 10.0; bp_panel.offset_right = -10.0
			bp_panel.offset_top = 68.0; bp_panel.offset_bottom = 296.0
			var bp_inner := UnityUiBuilder.find_node(bp_panel, "Blueprint")
			if bp_inner != null:
				bp_inner.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				bp_inner.offset_left = 18.0; bp_inner.offset_right = -18.0
				bp_inner.offset_top = 12.0; bp_inner.offset_bottom = -12.0
				var bp_img := bp_inner.get_node_or_null("Image") as TextureRect
				if bp_img != null:
					bp_img.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					bp_img.offset_left = 14.0; bp_img.offset_right = -14.0
					bp_img.offset_top = 6.0; bp_img.offset_bottom = -6.0
					UiSpriteHelper.apply_sprite(bp_img, "Image_BlueprintChopper")
					bp_img.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED

		# 3. CellsPanel: clean centered 1x4 assembly row (replaces APK 2-col GridContainer to avoid 2x2 cramping & overlap!)
		var cpanel := _chop_coll_built.find_first("CellsPanel")
		if cpanel != null:
			cpanel.anchor_left = 0.0; cpanel.anchor_right = 1.0
			cpanel.anchor_top = 0.0; cpanel.anchor_bottom = 0.0
			cpanel.offset_left = 10.0; cpanel.offset_right = -10.0
			cpanel.offset_top = 306.0; cpanel.offset_bottom = 528.0
			var lkp := UnityUiBuilder.find_node(cpanel, "LockedPanel")
			if lkp != null:
				lkp.visible = false
			var cells_wrap := UnityUiBuilder.find_node(cpanel, "Cells")
			if cells_wrap != null:
				cells_wrap.visible = false
			# Build a clean centered HBoxContainer holding the 4 real APK Cell nodes in 1 crisp row!
			var row_host := HBoxContainer.new()
			row_host.name = "ChopperPartsRow"
			row_host.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			row_host.offset_left = 12.0; row_host.offset_right = -12.0
			row_host.offset_top = 18.0; row_host.offset_bottom = -18.0
			row_host.alignment = BoxContainer.ALIGNMENT_CENTER
			row_host.add_theme_constant_override("separation", 14)
			cpanel.add_child(row_host)

			var part_ids := ["chopper_wheel", "chopper_fork", "chopper_gastank", "engine_parts"]
			var part_labels := ["Колесо", "Вилка", "Бензобак", "Двигатель"]
			for pi in range(10):
				var cnm := "Cell" if pi == 0 else ("Cell (%d)" % pi)
				var cell := _chop_coll_built.find_first(cnm)
				if cell == null:
					continue
				if pi >= part_ids.size():
					cell.visible = false
					continue
				var col_vb := VBoxContainer.new()
				col_vb.alignment = BoxContainer.ALIGNMENT_CENTER
				col_vb.add_theme_constant_override("separation", 8)
				row_host.add_child(col_vb)

				cell.reparent(col_vb, false)
				cell.visible = true
				cell.custom_minimum_size = Vector2(114.0, 114.0)
				cell.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
				cell.size_flags_vertical = Control.SIZE_SHRINK_CENTER
				# Subtle permanent slot frame border so even empty 0/1 slots (like Gastank) have crisp boundaries!
				var slot_frame := Panel.new()
				slot_frame.name = "SlotBaseFrame"
				slot_frame.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				slot_frame.mouse_filter = Control.MOUSE_FILTER_IGNORE
				slot_frame.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.13, 0.12, 0.92), Color(0.32, 0.38, 0.36, 0.90), 2, 3))
				cell.add_child(slot_frame)
				cell.move_child(slot_frame, 0)

				for bgn in ["BG", "Background", "Highlight"]:
					var bn := cell.get_node_or_null(bgn) as Control
					if bn != null:
						bn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
						bn.mouse_filter = Control.MOUSE_FILTER_IGNORE
				var icn := cell.get_node_or_null("ItemIcon") as Control
				if icn != null:
					icn.scale = Vector2.ONE
					icn.anchor_left = 0.12; icn.anchor_right = 0.88
					icn.anchor_top = 0.08; icn.anchor_bottom = 0.74
					icn.offset_left = 0; icn.offset_right = 0; icn.offset_top = 0; icn.offset_bottom = 0
					icn.mouse_filter = Control.MOUSE_FILTER_IGNORE
				var cnt_p := cell.get_node_or_null("CountPanel") as Control
				if cnt_p != null:
					cnt_p.anchor_left = 0.0; cnt_p.anchor_right = 1.0
					cnt_p.anchor_top = 0.72; cnt_p.anchor_bottom = 1.0
					cnt_p.offset_left = 4.0; cnt_p.offset_right = -4.0
					cnt_p.offset_top = 0.0; cnt_p.offset_bottom = -3.0
					cnt_p.mouse_filter = Control.MOUSE_FILTER_IGNORE
					var cnt_l := UnityUiBuilder.find_label(cnt_p)
					if cnt_l != null:
						cnt_l.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
						cnt_l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
						cnt_l.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
						cnt_l.add_theme_font_size_override("font_size", 16)
						cnt_l.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.92))
						cnt_l.add_theme_constant_override("outline_size", 3)
						if UiSpriteHelper.font_bold() != null:
							cnt_l.add_theme_font_override("font", UiSpriteHelper.font_bold())
				var plbl := Label.new()
				plbl.name = "PartCaption"
				plbl.text = part_labels[pi]
				plbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				plbl.add_theme_font_size_override("font_size", 14)
				plbl.add_theme_color_override("font_color", Color(0.88, 0.93, 0.89, 1.0))
				plbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
				if UiSpriteHelper.font_regular() != null:
					plbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
				col_vb.add_child(plbl)
				var part_key: String = part_ids[pi]
				var pdrop := ApkCellDropOverlay.new()
				pdrop.setup("chopper_part:" + part_key, self, func() -> void:
					if _active_inv != null and WorldState.add_chopper_part(part_key, _active_inv):
						_refresh_apk_chopper_ui()
				)
				cell.add_child(pdrop)

		# 4. LabelNotify: crisp visible status bar between CellsPanel and bottom buttons
		var lbl_n := _chop_coll_built.find_first("LabelNotify")
		if lbl_n != null:
			lbl_n.visible = true
			lbl_n.anchor_left = 0.0; lbl_n.anchor_right = 1.0
			lbl_n.anchor_top = 0.0; lbl_n.anchor_bottom = 0.0
			lbl_n.offset_left = 10.0; lbl_n.offset_right = -10.0
			lbl_n.offset_top = 540.0; lbl_n.offset_bottom = 582.0
			var nbg := lbl_n.get_node_or_null("GradientBg") as Control
			if nbg != null:
				nbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				nbg.offset_top = 0.0; nbg.offset_bottom = 0.0
			var ntxt := UnityUiBuilder.find_label(lbl_n)
			if ntxt != null:
				ntxt.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				ntxt.offset_left = 12.0; ntxt.offset_right = -12.0
				ntxt.offset_top = 0.0; ntxt.offset_bottom = 0.0
				ntxt.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				ntxt.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				ntxt.add_theme_font_size_override("font_size", 15)
				ntxt.add_theme_color_override("font_color", Color(0.86, 0.92, 0.88, 1.0))

		# 5. ButtonFill ("Заполнить") & ButtonFinalize ("Завершить"): flush-aligned with panels above!
		var bfill_ctrl := _chop_coll_built.find_first("ButtonFill")
		if bfill_ctrl != null:
			bfill_ctrl.anchor_left = 0.0; bfill_ctrl.anchor_right = 0.5
			bfill_ctrl.anchor_top = 1.0; bfill_ctrl.anchor_bottom = 1.0
			bfill_ctrl.offset_left = 10.0; bfill_ctrl.offset_right = -8.0
			bfill_ctrl.offset_top = -78.0; bfill_ctrl.offset_bottom = -14.0
			var ft := bfill_ctrl.get_node_or_null("Text") as Control
			var fi := bfill_ctrl.get_node_or_null("Icon") as TextureRect
			var f_tex: Texture2D = fi.texture if fi != null else null
			var f_mat: Material = fi.material if fi != null else null
			if ft != null: ft.visible = false
			if fi != null: fi.visible = false
			var fhb := HBoxContainer.new()
			fhb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			fhb.alignment = BoxContainer.ALIGNMENT_CENTER
			fhb.add_theme_constant_override("separation", 8)
			fhb.mouse_filter = Control.MOUSE_FILTER_IGNORE
			bfill_ctrl.add_child(fhb)
			var flbl := Label.new()
			flbl.text = "ЗАПОЛНИТЬ"
			flbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			flbl.add_theme_font_size_override("font_size", 21)
			flbl.add_theme_color_override("font_color", Color.WHITE)
			flbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if UiSpriteHelper.font_bold() != null:
				flbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
			fhb.add_child(flbl)
			if f_tex != null:
				var ftr := TextureRect.new()
				ftr.custom_minimum_size = Vector2(22, 22)
				ftr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
				ftr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
				ftr.self_modulate = Color.WHITE
				ftr.texture = f_tex
				if f_mat != null: ftr.material = f_mat
				ftr.mouse_filter = Control.MOUSE_FILTER_IGNORE
				fhb.add_child(ftr)
			var bfill := UnityUiBuilder.get_button(bfill_ctrl)
			if bfill == null:
				var nb := Button.new()
				nb.flat = true
				nb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				bfill_ctrl.add_child(nb)
				bfill = nb
			bfill.pressed.connect(func() -> void:
				if _active_inv == null: return
				var added_any := false
				for pid in ["chopper_wheel", "chopper_fork", "chopper_gastank", "engine_parts"]:
					while _active_inv.count_item(pid) > 0 and int(WorldState.chopper_parts.get(pid, 0)) < int(WorldState.CHOPPER_REQUIRED_PARTS[pid]):
						if WorldState.add_chopper_part(pid, _active_inv):
							added_any = true
						else:
							break
				if not added_any and not WorldState.chopper_built:
					EventBus.toast_requested.emit("В инвентаре нет подходящих деталей чоппера.")
				_refresh_apk_chopper_ui()
			)

		var bfin_ctrl := _chop_coll_built.find_first("ButtonFinalize")
		if bfin_ctrl != null:
			bfin_ctrl.anchor_left = 0.5; bfin_ctrl.anchor_right = 1.0
			bfin_ctrl.anchor_top = 1.0; bfin_ctrl.anchor_bottom = 1.0
			bfin_ctrl.offset_left = 8.0; bfin_ctrl.offset_right = -10.0
			bfin_ctrl.offset_top = -78.0; bfin_ctrl.offset_bottom = -14.0
			var fint := bfin_ctrl.get_node_or_null("Text") as Label
			if fint != null:
				fint.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				fint.text = "ЗАВЕРШИТЬ"
				fint.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				fint.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				fint.add_theme_font_size_override("font_size", 21)
				fint.add_theme_color_override("font_color", Color(1.0, 0.94, 0.72, 1.0))
				fint.mouse_filter = Control.MOUSE_FILTER_IGNORE
				if UiSpriteHelper.font_bold() != null:
					fint.add_theme_font_override("font", UiSpriteHelper.font_bold())
			var bfin := UnityUiBuilder.get_button(bfin_ctrl)
			if bfin == null:
				var nb2 := Button.new()
				nb2.flat = true
				nb2.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				bfin_ctrl.add_child(nb2)
				bfin = nb2
			bfin.pressed.connect(func() -> void:
				if WorldState.chopper_built:
					_refresh_apk_chopper_ui()
				else:
					EventBus.toast_requested.emit("Соберите все необходимые детали для завершения чоппера!")
			)

	_chop_root.add_child(LootDialogView.make_close_strip(close_utility))


func _chopper_take_all() -> void:
	if _active_inv == null:
		return
	var slots: Array = WorldState.chopper_trunk.get("slots", []) as Array
	var rem: Array = []
	var moved := 0
	for sl_v in slots:
		if sl_v is Dictionary and not InventoryComp.is_slot_empty(sl_v as Dictionary):
			var sl := sl_v as Dictionary
			var got := _active_inv.add_item(str(sl["item_id"]), int(sl.get("count", 1)), int(sl.get("durability", -1)))
			moved += got
			var left := int(sl.get("count", 1)) - got
			if left > 0:
				var cp := sl.duplicate(true); cp["count"] = left; rem.append(cp)
	WorldState.chopper_trunk["slots"] = rem
	if moved > 0:
		EventBus.toast_requested.emit("Забрано предметов из багажника чоппера: %d" % moved)
	_refresh_apk_chopper_ui()


func _refresh_apk_chopper_ui() -> void:
	if _active_inv == null:
		return
	_populate_inv_grid(_chop_inv_grid, _active_inv)
	var built := WorldState.chopper_built
	_chop_trans_host.visible = built
	_chop_coll_host.visible = not built
	if built and _chop_trans_built != null:
		var t_title := _chop_trans_built.find_first("TxtTitle") as Label
		if t_title != null: t_title.text = "Чоппер"
		var t_lvl := _chop_trans_built.find_first("TxtLevel") as Label
		if t_lvl != null: t_lvl.text = "40"
		var t_exp := _chop_trans_built.find_first("TxtExpCount") as Label
		if t_exp != null: t_exp.text = "МАКС"
		var exp_bar_node := _chop_trans_built.find_first("ExpBar")
		if exp_bar_node != null:
			var exp_fill := UnityUiBuilder.find_node(exp_bar_node, "Bar")
			UnityUiBuilder.set_image_fill(exp_fill, 1.0)
		var t_fuel := _chop_trans_built.find_first("TxtCount") as Label
		if t_fuel != null:
			t_fuel.text = "%d/%d" % [int(WorldState.chopper_fuel), int(WorldState.MAX_CHOPPER_FUEL)]
		var fbar := _chop_trans_built.find_first("FuelBar")
		if fbar != null:
			var flvl := UnityUiBuilder.find_node(fbar, "Level")
			UnityUiBuilder.set_image_fill(flvl, clampf(WorldState.chopper_fuel / maxf(1.0, WorldState.MAX_CHOPPER_FUEL), 0.0, 1.0))
			if flvl != null:
				var fmark := flvl.get_node_or_null("Image") as Control
				if fmark != null:
					fmark.visible = (WorldState.chopper_fuel < 40.0)
		var fcell := _chop_trans_built.find_first("FuelCell")
		var gas_n := _active_inv.count_item("gasoline")
		_set_apk_cell_visual(fcell, "gasoline" if gas_n > 0 else "", str(gas_n) if gas_n > 0 else "")
		var cargo := str(WorldState.chopper_trunk.get("rear_cargo", ""))
		var c_panel := _chop_trans_built.find_first("CagroPanel")
		var c_lbl := UnityUiBuilder.find_node(c_panel, "Label") as Label
		if c_lbl != null:
			c_lbl.text = "Пусто" if cargo.is_empty() else str(ConfigDB.get_item(cargo).get("name", cargo))
			c_lbl.add_theme_color_override("font_color", Color(0.78, 0.84, 0.82) if cargo.is_empty() else Color.WHITE)
		if c_panel != null:
			var drop_ctrl := UnityUiBuilder.find_node(c_panel, "ButtonDrop")
			if drop_ctrl == null:
				drop_ctrl = UnityUiBuilder.find_node(c_panel, "ButtonUnload")
			if drop_ctrl == null:
				for ch_c in c_panel.get_children():
					if ch_c is Control and UnityUiBuilder.get_button(ch_c as Control) != null:
						drop_ctrl = ch_c as Control
						break
			if drop_ctrl != null:
				var d_bg := drop_ctrl.get_node_or_null("_DropDisBg") as Panel
				if d_bg == null:
					d_bg = Panel.new()
					d_bg.name = "_DropDisBg"
					d_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					d_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
					d_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.17, 0.20, 0.19, 0.94), Color(0.32, 0.36, 0.35, 0.80), 1, 2))
					drop_ctrl.add_child(d_bg)
					drop_ctrl.move_child(d_bg, 0)
				d_bg.visible = cargo.is_empty()
				drop_ctrl.self_modulate = Color(0.0, 0.0, 0.0, 0.0) if cargo.is_empty() else Color.WHITE
				drop_ctrl.modulate = Color.WHITE
				var dlbl := UnityUiBuilder.find_label(drop_ctrl)
				if dlbl != null:
					dlbl.add_theme_color_override("font_color", Color(0.70, 0.76, 0.74) if cargo.is_empty() else Color.WHITE)
				var db := UnityUiBuilder.get_button(drop_ctrl)
				if db != null:
					db.disabled = cargo.is_empty()
		var bcells := _chop_trans_built.find_first("Cells")
		var cap := maxi(8, int(WorldState.chopper_trunk.get("capacity", 8)))
		var slots: Array = WorldState.chopper_trunk.get("slots", []) as Array
		if bcells != null:
			var idx := 0
			for ch in bcells.get_children():
				if not (ch is Control): continue
				var c := ch as Control
				var locked := idx >= cap
				var ic_cross := UnityUiBuilder.find_node(c, "IcCross")
				if ic_cross != null:
					ic_cross.visible = locked
					ic_cross.self_modulate = Color(0.68, 0.74, 0.72, 0.78)
				var sl: Dictionary = (slots[idx] as Dictionary) if (idx < slots.size() and slots[idx] is Dictionary) else {}
				if not locked and not InventoryComp.is_slot_empty(sl):
					_set_apk_cell_visual(c, str(sl["item_id"]), str(int(sl.get("count", 1))))
				else:
					_set_apk_cell_visual(c, "", "")
				idx += 1
	elif not built and _chop_coll_built != null:
		var part_ids := ["chopper_wheel", "chopper_fork", "chopper_gastank", "engine_parts"]
		var total_cur := 0
		var total_need := 0
		var can_fill_any := false
		for pi in range(10):
			var cnm := "Cell" if pi == 0 else ("Cell (%d)" % pi)
			var cell := _chop_coll_built.find_first(cnm)
			if cell == null: continue
			if pi < part_ids.size():
				cell.visible = true
				var pid: String = str(part_ids[pi])
				var cur := int(WorldState.chopper_parts.get(pid, 0))
				var need := int(WorldState.CHOPPER_REQUIRED_PARTS[pid])
				total_cur += cur
				total_need += need
				var done_p := cur >= need
				if not done_p and _active_inv.count_item(pid) > 0:
					can_fill_any = true
				_set_apk_cell_visual(cell, pid, "%d/%d" % [cur, need])
				var hl := cell.get_node_or_null("Highlight") as Control
				if hl != null:
					hl.visible = done_p or (_active_inv.count_item(pid) > 0)
					hl.self_modulate = Color(0.24, 0.88, 0.42, 0.85) if done_p else Color(0.16, 0.84, 0.82, 0.70)
				var cnt_l := UnityUiBuilder.find_label(cell.get_node_or_null("CountPanel"))
				if cnt_l != null:
					var has_part := _active_inv.count_item(pid) > 0
					cnt_l.add_theme_color_override("font_color", Color(0.36, 0.96, 0.52) if done_p else (Color(0.46, 0.96, 0.92) if has_part else Color(0.98, 0.72, 0.44)))
			else:
				cell.visible = false
		var lbl_n := _chop_coll_built.find_first("LabelNotify")
		if lbl_n != null:
			lbl_n.visible = true
			var ntxt := UnityUiBuilder.find_label(lbl_n)
			if ntxt != null:
				ntxt.text = "Установлено деталей: %d / %d  —  перетащите детали или нажмите «Заполнить»" % [total_cur, total_need]
				ntxt.add_theme_color_override("font_color", Color(0.54, 0.92, 0.72) if can_fill_any else Color(0.84, 0.88, 0.84))
		var bfill_c := _chop_coll_built.find_first("ButtonFill")
		if bfill_c != null:
			bfill_c.modulate = Color(1.0, 1.0, 1.0, 1.0 if can_fill_any else 0.55)
		var bfin_c := _chop_coll_built.find_first("ButtonFinalize")
		if bfin_c != null:
			bfin_c.modulate = Color(1.0, 1.0, 1.0, 1.0 if total_cur >= total_need else 0.45)


# ==============================================================================
# 1-TO-1 REAL APK RadioDialog (9081337cd0d81cb3f9db131a9dd0f319/RadioDialog)
# ==============================================================================
func _build_apk_radio_dialog() -> void:
	_radio_built = UnityUiBuilder.build_from_pack(
		RADIO_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _radio_built == null or _radio_built.root == null:
		return
	_radio_root = _radio_built.root
	UnityUiBuilder.activate_dialog(_radio_root)
	_radio_root.visible = false
	add_child(_radio_root)

	var diff_p := _radio_built.find_first("DifficultyPanel")
	if diff_p != null:
		diff_p.visible = false
	var cb := UnityUiBuilder.get_button(_radio_built.find_first("ButtonClose"))
	if cb != null:
		cb.pressed.connect(close_utility)
	var ab := UnityUiBuilder.get_button(_radio_built.find_first("ButtonAccept"))
	if ab != null:
		ab.pressed.connect(func() -> void:
			if _radio_channel_idx == 2:
				close_utility()
				InputHub.emit_action("toggle_raiders")
			elif _radio_channel_idx == 1:
				close_utility()
				EventBus.toast_requested.emit("Торговец Джо отметил точку обмена на глобальной карте!")
			else:
				WorldState.bunker_code_known = true
				EventBus.toast_requested.emit("Код Бункера «Альфа» сохранён: %s" % WorldState.bunker_code)
				close_utility()
		)

	# Mount live radio oscilloscope wave inside APK RadioDialog/InfoPanel/SignalPanel
	var spanel := _radio_built.find_first("SignalPanel")
	if spanel != null:
		var wave := RadioSignalWave.new()
		wave.name = "LiveSignalWave"
		wave.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		wave.mouse_filter = Control.MOUSE_FILTER_IGNORE
		spanel.add_child(wave)

	var abtn_ctrl := _radio_built.find_first("ButtonAccept")
	if abtn_ctrl != null:
		abtn_ctrl.offset_left -= 24.0
		abtn_ctrl.offset_right -= 24.0
		var al0 := UnityUiBuilder.find_label(abtn_ctrl)
		if al0 != null:
			al0.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			al0.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			al0.vertical_alignment = VERTICAL_ALIGNMENT_CENTER

	# Add authentic military CB radio speaker grille, status LEDs & frequency readout aligned flush with RADIO & ButtonAccept!
	var rpanel := _radio_built.find_first("RadioPanel")
	if rpanel != null and rpanel.get_parent() is Control:
		var rpar := rpanel.get_parent() as Control
		var spk := PanelContainer.new()
		spk.name = "RadioSpeakerBezel"
		spk.anchor_left = rpanel.anchor_left; spk.anchor_right = rpanel.anchor_right
		spk.offset_left = rpanel.offset_left + 18.0; spk.offset_right = rpanel.offset_right - 18.0
		spk.anchor_top = 0.495; spk.anchor_bottom = 0.978
		spk.offset_top = 0.0; spk.offset_bottom = 0.0
		spk.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.13, 0.12, 0.94), Color(0.24, 0.30, 0.28, 0.88), 1, 4))
		rpar.add_child(spk)
		var smg := MarginContainer.new()
		smg.add_theme_constant_override("margin_left", 16); smg.add_theme_constant_override("margin_right", 16)
		smg.add_theme_constant_override("margin_top", 12); smg.add_theme_constant_override("margin_bottom", 12)
		spk.add_child(smg)
		var svb := VBoxContainer.new()
		svb.add_theme_constant_override("separation", 8)
		smg.add_child(svb)
		var shdr := Label.new()
		shdr.text = "СВ-РАДИОСТАНЦИЯ  •  ДИНАМИК И СТАТУС"
		shdr.add_theme_font_size_override("font_size", 13)
		shdr.add_theme_color_override("font_color", Color(0.56, 0.78, 0.72))
		if UiSpriteHelper.font_bold() != null:
			shdr.add_theme_font_override("font", UiSpriteHelper.font_bold())
		svb.add_child(shdr)
		for _sl in range(6):
			var slit := ColorRect.new()
			slit.custom_minimum_size = Vector2(0, 10)
			slit.color = Color(0.05, 0.06, 0.06, 0.96)
			svb.add_child(slit)
		var sp_div := ColorRect.new()
		sp_div.custom_minimum_size = Vector2(0, 1)
		sp_div.color = Color(0.25, 0.34, 0.32, 0.65)
		svb.add_child(sp_div)
		var led_row := HBoxContainer.new()
		led_row.add_theme_constant_override("separation", 18)
		svb.add_child(led_row)
		for lpair in [["● ПИТАНИЕ", Color(0.32, 0.92, 0.46)], ["● ПРИЁМ", Color(0.28, 0.88, 0.80)], ["● ШИФР ВКЛ", Color(0.96, 0.76, 0.24)]]:
			var ll := Label.new()
			ll.text = str(lpair[0])
			ll.add_theme_font_size_override("font_size", 12)
			ll.add_theme_color_override("font_color", lpair[1] as Color)
			if UiSpriteHelper.font_bold() != null:
				ll.add_theme_font_override("font", UiSpriteHelper.font_bold())
			led_row.add_child(ll)
		var info_strip := PanelContainer.new()
		info_strip.size_flags_vertical = Control.SIZE_EXPAND_FILL
		info_strip.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.07, 0.09, 0.09, 0.92), Color(0.20, 0.28, 0.26, 0.80), 1, 3))
		svb.add_child(info_strip)
		var im := MarginContainer.new()
		im.add_theme_constant_override("margin_left", 10); im.add_theme_constant_override("margin_right", 10)
		im.add_theme_constant_override("margin_top", 6); im.add_theme_constant_override("margin_bottom", 6)
		info_strip.add_child(im)
		var istat := Label.new()
		istat.text = "Уровень сигнала: стабильный (94%)   •   Режим: автоматическая дешифровка\nПереключайте частоты выше для связи с Бункером, Торговцем или Рейдерами."
		istat.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
		istat.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		istat.add_theme_font_size_override("font_size", 12)
		istat.add_theme_color_override("font_color", Color(0.72, 0.80, 0.76))
		im.add_child(istat)

	# Mount 3 clickable frequency presets along APK RadioPanel/MarkersPanel with clean gap below orange tuner!
	var mp := _radio_built.find_first("MarkersPanel")
	if mp != null:
		mp.offset_left -= 10.0
		mp.offset_right += 10.0
		mp.offset_top += 4.0
		mp.offset_bottom -= 2.0
		var row := HBoxContainer.new()
		row.name = "FreqRow"
		row.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		row.alignment = BoxContainer.ALIGNMENT_CENTER
		row.add_theme_constant_override("separation", 8)
		mp.add_child(row)
		var chans := ["88.4  Альфа", "96.2  Торговец", "104.8  Рейдеры"]
		for ci in range(chans.size()):
			var ch_i := ci
			var b := Button.new()
			b.text = chans[ci]
			b.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			b.clip_text = true
			b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.34, 0.92), Color(0.28, 0.86, 0.78, 0.90), 1, 3))
			b.add_theme_font_size_override("font_size", 14)
			b.add_theme_color_override("font_color", Color.WHITE)
			if UiSpriteHelper.font_bold() != null:
				b.add_theme_font_override("font", UiSpriteHelper.font_bold())
			b.pressed.connect(func() -> void:
				_radio_channel_idx = ch_i
				_refresh_apk_radio_ui()
			)
			row.add_child(b)


func open_radio() -> void:
	close_utility()
	_radio_channel_idx = 0
	WorldState.bunker_code_known = true
	if _radio_root != null:
		_refresh_apk_radio_ui()
		_radio_root.visible = true
		InputHub.set_gameplay_blocked(true)


func _refresh_apk_radio_ui() -> void:
	if _radio_built == null:
		return
	var marker := _radio_built.find_first("Marker")
	if marker != null:
		var frac := 0.18 if _radio_channel_idx == 0 else (0.50 if _radio_channel_idx == 1 else 0.82)
		marker.anchor_left = frac; marker.anchor_right = frac
	var msg_table: Array = [
		["Военная частота:", "Внимание! Дневной код доступа в Бункер «Альфа»: %s" % WorldState.bunker_code, "Повторяю код: %s. Смена через 24 часа." % WorldState.bunker_code],
		["Торговец Джо:", "Есть свежее оружие и аптечки на обмен.", "Приходи на точку «Торговец» на глобальной карте."],
		["Рейдеры:", "Хочешь навестить базу соседа и забрать его лут?", "Нажми «Ответить», чтобы получить задания рейдеров!"],
	]
	var msgs: Array = msg_table[clampi(_radio_channel_idx, 0, msg_table.size() - 1)] as Array
	var cc := _radio_built.find_first("ChatContainer")
	if cc != null:
		for ch in cc.get_children():
			ch.queue_free()
		var vb := VBoxContainer.new()
		vb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		vb.offset_left = 12; vb.offset_right = -12; vb.offset_top = 12; vb.offset_bottom = -12
		vb.add_theme_constant_override("separation", 10)
		cc.add_child(vb)
		var sender := Label.new()
		sender.text = msgs[0]
		sender.add_theme_font_size_override("font_size", 18)
		sender.add_theme_color_override("font_color", Color(0.32, 0.92, 0.82))
		if UiSpriteHelper.font_bold() != null: sender.add_theme_font_override("font", UiSpriteHelper.font_bold())
		vb.add_child(sender)
		for mi in [1, 2]:
			var ml := Label.new()
			ml.text = msgs[mi]
			ml.autowrap_mode = TextServer.AUTOWRAP_WORD
			ml.add_theme_font_size_override("font_size", 16)
			ml.add_theme_color_override("font_color", Color(0.92, 0.95, 0.92))
			vb.add_child(ml)
	var spanel := _radio_built.find_first("SignalPanel")
	if spanel != null:
		var wv := spanel.get_node_or_null("LiveSignalWave") as RadioSignalWave
		if wv != null:
			var freqs := ["88.4 МГц — ВОЕННЫЙ КАНАЛ", "96.2 МГц — ТОРГОВЕЦ ДЖО", "104.8 МГц — РЕЙДЕРЫ"]
			wv.freq_label = freqs[clampi(_radio_channel_idx, 0, freqs.size() - 1)]
			wv.channel_idx = _radio_channel_idx
			wv.queue_redraw()
	var mp := _radio_built.find_first("MarkersPanel")
	if mp != null:
		var frow := mp.get_node_or_null("FreqRow")
		if frow != null:
			for ci in range(frow.get_child_count()):
				var fb := frow.get_child(ci) as Button
				if fb != null:
					var act := (ci == _radio_channel_idx)
					fb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
						Color(0.11, 0.44, 0.42, 0.96) if act else Color(0.14, 0.19, 0.18, 0.92),
						Color(0.32, 0.94, 0.86, 1.0) if act else Color(0.34, 0.42, 0.40, 0.82), 2 if act else 1, 3))
	var tip := _radio_built.find_first("Tip") as Label
	if tip != null:
		tip.visible = false
	var abtn := _radio_built.find_first("ButtonAccept")
	if abtn != null:
		var al := UnityUiBuilder.find_label(abtn)
		if al != null:
			al.text = "ЗАПИСАТЬ КОД" if _radio_channel_idx == 0 else ("ПРИНЯТЬ" if _radio_channel_idx == 1 else "ОТВЕТИТЬ РЕЙДЕРАМ")
			al.add_theme_color_override("font_color", Color.WHITE)


# ==============================================================================
# 1-TO-1 REAL APK ShowerDialog (3e833cb121189d8c694a927fd67cff2e/ShowerDialog)
# ==============================================================================
func _build_apk_shower_dialog() -> void:
	_shower_built = UnityUiBuilder.build_from_pack(
		SHOWER_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _shower_built == null or _shower_built.root == null:
		return
	_shower_root = Control.new()
	_shower_root.name = "ShowerModalRoot"
	_shower_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_shower_root.visible = false
	add_child(_shower_root)

	var sdim := ColorRect.new()
	sdim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	sdim.color = Color(0.02, 0.03, 0.03, 0.72)
	_shower_root.add_child(sdim)

	UnityUiBuilder.activate_dialog(_shower_built.root)
	_shower_root.add_child(_shower_built.root)

	# Center ButtonsPanel cleanly under ShowerDialog/Root & brighten body text!
	var s_body := _shower_built.find_first("Root")
	if s_body != null:
		var s_desc := s_body.get_node_or_null("Text") as Label
		if s_desc != null:
			s_desc.text = "Чтобы помыться, вам нужно потратить бутылки с водой."
			s_desc.add_theme_color_override("font_color", Color(0.92, 0.96, 0.94))
	var bp_sh := _shower_built.find_first("ButtonsPanel")
	if bp_sh != null:
		bp_sh.anchor_left = 0.0; bp_sh.anchor_right = 1.0
		bp_sh.anchor_top = 1.0; bp_sh.anchor_bottom = 1.0
		bp_sh.offset_left = 0.0; bp_sh.offset_right = 0.0
		bp_sh.offset_top = 20.0; bp_sh.offset_bottom = 72.0
	var bc_ctrl := _shower_built.find_first("ButtonCancel")
	var bo_ctrl := _shower_built.find_first("ButtonOk")
	if bc_ctrl != null:
		bc_ctrl.anchor_left = 0.06; bc_ctrl.anchor_right = 0.47
		bc_ctrl.anchor_top = 0.0; bc_ctrl.anchor_bottom = 1.0
		bc_ctrl.offset_left = 0.0; bc_ctrl.offset_right = 0.0
		bc_ctrl.offset_top = 0.0; bc_ctrl.offset_bottom = 0.0
		# Secondary neutral slate style for ОТМЕНА so it doesn't overpower the primary action!
		bc_ctrl.self_modulate = Color(0.0, 0.0, 0.0, 0.0)
		var bc_bg := Panel.new()
		bc_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		bc_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		bc_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.18, 0.21, 0.20, 0.96), Color(0.42, 0.46, 0.44, 0.88), 1, 3))
		bc_ctrl.add_child(bc_bg)
		bc_ctrl.move_child(bc_bg, 0)
		var bcl := UnityUiBuilder.find_label(bc_ctrl)
		if bcl != null:
			bcl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			bcl.text = "ОТМЕНА"
			bcl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			bcl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			bcl.add_theme_font_size_override("font_size", 18)
			bcl.add_theme_color_override("font_color", Color(0.92, 0.96, 0.94))
			if UiSpriteHelper.font_bold() != null:
				bcl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	if bo_ctrl != null:
		bo_ctrl.anchor_left = 0.53; bo_ctrl.anchor_right = 0.94
		bo_ctrl.anchor_top = 0.0; bo_ctrl.anchor_bottom = 1.0
		bo_ctrl.offset_left = 0.0; bo_ctrl.offset_right = 0.0
		bo_ctrl.offset_top = 0.0; bo_ctrl.offset_bottom = 0.0
		var bol := UnityUiBuilder.find_label(bo_ctrl)
		if bol != null:
			bol.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			bol.text = "ПРИНЯТЬ ДУШ"
			bol.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			bol.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			bol.add_theme_font_size_override("font_size", 18)
			bol.add_theme_color_override("font_color", Color.WHITE)
			if UiSpriteHelper.font_bold() != null:
				bol.add_theme_font_override("font", UiSpriteHelper.font_bold())

	var bc := UnityUiBuilder.get_button(bc_ctrl)
	if bc != null:
		bc.pressed.connect(close_utility)
	var bo := UnityUiBuilder.get_button(bo_ctrl)
	if bo != null:
		bo.pressed.connect(func() -> void:
			if _shower_player == null:
				close_utility()
				return
			if _shower_player.inventory.count_item("water_bottle") < 2:
				EventBus.toast_requested.emit("Для душа нужно 2 бутылки воды!")
				return
			_shower_player.inventory.remove_item("water_bottle", 2)
			_shower_player.inventory.add_item("empty_bottle", 2)
			if _shower_player.status != null:
				_shower_player.status.wash_clean()
			AudioHub.play_sfx("audio_sounds_port_water_pump", -4.0)
			EventBus.toast_requested.emit("Вы помылись (-2 воды, +2 пустых бутылки). Запах смыт!")
			close_utility()
		)


func open_shower(p: PlayerController) -> void:
	close_utility()
	_shower_player = p
	if _shower_built != null and _shower_root != null:
		var have := p.inventory.count_item("water_bottle") if p != null else 0
		var ic := UnityUiBuilder.find_node(_shower_built.find_first("IconBG"), "Image") as TextureRect
		if ic != null:
			UiSpriteHelper.apply_item_icon(ic, "water_bottle")
		var cnt := _shower_built.find_first("Count") as Label
		if cnt != null:
			cnt.text = "%d/2" % have
			cnt.add_theme_color_override("font_color", Color(0.55, 0.96, 0.58) if have >= 2 else Color(0.96, 0.36, 0.32))
		var bo_ctrl := _shower_built.find_first("ButtonOk")
		var bo := UnityUiBuilder.get_button(bo_ctrl)
		if bo != null:
			bo.disabled = have < 2
		if bo_ctrl != null:
			var bo_dis := bo_ctrl.get_node_or_null("_ShowerDisBg") as Panel
			if bo_dis == null:
				bo_dis = Panel.new()
				bo_dis.name = "_ShowerDisBg"
				bo_dis.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				bo_dis.mouse_filter = Control.MOUSE_FILTER_IGNORE
				bo_dis.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.16, 0.19, 0.18, 0.94), Color(0.32, 0.36, 0.35, 0.80), 1, 3))
				bo_ctrl.add_child(bo_dis)
				bo_ctrl.move_child(bo_dis, 0)
			bo_dis.visible = have < 2
			bo_ctrl.self_modulate = Color.WHITE if have >= 2 else Color(0.0, 0.0, 0.0, 0.0)
			bo_ctrl.modulate = Color.WHITE
			var bol2 := UnityUiBuilder.find_label(bo_ctrl)
			if bol2 != null:
				bol2.add_theme_color_override("font_color", Color.WHITE if have >= 2 else Color(0.68, 0.74, 0.72))
		_shower_root.visible = true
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
			tip_p.visible = true
			_builder_tip_lbl = UnityUiBuilder.find_label(tip_p)
			if _builder_tip_lbl == null:
				_builder_tip_lbl = Label.new()
				_builder_tip_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_builder_tip_lbl.offset_left = 24.0; _builder_tip_lbl.offset_right = -24.0
				_builder_tip_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_builder_tip_lbl.add_theme_font_size_override("font_size", 15)
				_builder_tip_lbl.add_theme_color_override("font_color", Color(0.92, 0.96, 0.94))
				tip_p.add_child(_builder_tip_lbl)
			_builder_tip_lbl.visible = true
			_builder_tip_lbl.text = "Режим строительства: выберите элемент внизу и нажмите ✔ справа"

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
				if tid in ["wall", "window", "door"]:
					var vic := BuildPieceIcon.new()
					vic.kind = tid
					vic.custom_minimum_size = Vector2(38, 38)
					vic.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
					vic.mouse_filter = Control.MOUSE_FILTER_IGNORE
					vb.add_child(vic)
				else:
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

	# Mount REAL APK BuilderButtons (Confirm ✔ / Upgrade ⬆) cleanly above ЗАКРЫТЬ X — ZERO collision or duplicate X!
	var btns_host := Control.new()
	btns_host.anchor_left = 1.0; btns_host.anchor_right = 1.0
	btns_host.anchor_top = 0.0; btns_host.anchor_bottom = 1.0
	btns_host.offset_left = -106; btns_host.offset_right = -20
	btns_host.offset_top = 148; btns_host.offset_bottom = -280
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
		for hide_b in ["ButtonCancel", "ButtonDestroy", "ButtonUpgradeNewBase"]:
			var hb_n := btns_built.find_first(hide_b)
			if hb_n != null:
				hb_n.visible = false
		var btn_specs := [
			["ButtonOk", 40.0, "ПОСТРОИТЬ", func() -> void: build_piece_requested.emit(_build_tool)],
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
				var cap_pill := PanelContainer.new()
				cap_pill.anchor_left = 0.5; cap_pill.anchor_right = 0.5
				cap_pill.anchor_top = 1.0; cap_pill.anchor_bottom = 1.0
				cap_pill.offset_left = -46.0; cap_pill.offset_right = 46.0
				cap_pill.offset_top = 2.0; cap_pill.offset_bottom = 22.0
				cap_pill.mouse_filter = Control.MOUSE_FILTER_IGNORE
				cap_pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.09, 0.08, 0.86), Color(0.28, 0.72, 0.66, 0.78), 1, 3))
				bn.add_child(cap_pill)
				var cap_l := Label.new()
				cap_l.text = str(sp[2])
				cap_l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				cap_l.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				cap_l.add_theme_font_size_override("font_size", 11)
				cap_l.add_theme_color_override("font_color", Color.WHITE)
				cap_l.mouse_filter = Control.MOUSE_FILTER_IGNORE
				if UiSpriteHelper.font_bold() != null:
					cap_l.add_theme_font_override("font", UiSpriteHelper.font_bold())
				cap_pill.add_child(cap_l)
				if str(sp[0]) == "ButtonUpgradeNewBase":
					for cost_nm in ["CostPanel_1", "CostPanel_2", "CostPanel_3", "CostPanel_4", "ResourceUpgradePanel"]:
						var cp := UnityUiBuilder.find_node(bn, cost_nm)
						if cp != null:
							cp.visible = false
					var bg := UnityUiBuilder.find_node(bn, "BG")
					var b := UnityUiBuilder.get_button(bg if bg != null else bn)
					if b != null:
						b.mouse_filter = Control.MOUSE_FILTER_STOP
						b.pressed.connect(sp[3] as Callable)
				else:
					var b := UnityUiBuilder.get_button(bn)
					if b != null:
						b.mouse_filter = Control.MOUSE_FILTER_STOP
						b.pressed.connect(sp[3] as Callable)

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
		var mat_s := ""
		if _active_inv != null:
			mat_s = "  •  Брёвна: %d  •  Доски: %d  •  Камень: %d" % [_active_inv.count_item("wood_log"), _active_inv.count_item("pine_plank"), _active_inv.count_item("stone")]
		_builder_tip_lbl.text = "Выбрано: %s%s" % [active_name, mat_s]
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
		# Hide grey Gradient seam under Joe portrait + crisp dark ink on bright parchment MessagePanel!
		var npc_grad := _trader_built.find_first("Gradient")
		if npc_grad != null:
			npc_grad.visible = false
		var msg_p := _trader_built.find_first("MessagePanel")
		if msg_p != null:
			msg_p.self_modulate = Color(0.92, 0.89, 0.80, 1.0)
		var ltitle := _trader_built.find_first("LabelTitle") as Label
		if ltitle != null:
			ltitle.text = "ТОРГОВЕЦ ДЖО"
			ltitle.add_theme_color_override("font_color", Color(0.08, 0.10, 0.09))
		var lmsg := _trader_built.find_first("LabelMassage") as Label
		if lmsg != null:
			lmsg.text = "Принеси мне ресурсы, и я отдам редкое снаряжение."
			lmsg.autowrap_mode = TextServer.AUTOWRAP_WORD
			lmsg.add_theme_color_override("font_color", Color(0.14, 0.16, 0.15))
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
		if _trader_trade_ctrl != null:
			# ButtonTrade lives inside ButtonsContainer (~70px tall): fill its height cleanly (fixes 6px squash!)
			_trader_trade_ctrl.anchor_left = 0.06; _trader_trade_ctrl.anchor_right = 0.94
			_trader_trade_ctrl.anchor_top = 0.08; _trader_trade_ctrl.anchor_bottom = 0.92
			_trader_trade_ctrl.offset_left = 0.0; _trader_trade_ctrl.offset_right = 0.0
			_trader_trade_ctrl.offset_top = 0.0; _trader_trade_ctrl.offset_bottom = 0.0
			var tlbl := UnityUiBuilder.find_label(_trader_trade_ctrl)
			if tlbl != null:
				tlbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				tlbl.text = "ОБМЕНЯТЬ"
				tlbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				tlbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				tlbl.add_theme_font_size_override("font_size", 21)
				tlbl.add_theme_color_override("font_color", Color.WHITE)
				if UiSpriteHelper.font_bold() != null:
					tlbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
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

	var deals := _get_active_trader_deals()
	_trader_sel_idx = clampi(_trader_sel_idx, 0, maxi(0, deals.size() - 1))
	for i in range(deals.size()):
		var d := deals[i] as Dictionary
		var idx := i
		var sel := (idx == _trader_sel_idx)
		var in_slot := {"item_id": str(d["in_id"]), "count": int(d["in_cnt"]), "durability": 0}
		var out_id := str(d["out_id"])
		if ConfigDB.get_item(out_id).is_empty():
			out_id = "bandage"
		var out_slot := {"item_id": out_id, "count": int(d["out_cnt"]), "durability": int(ConfigDB.get_item(out_id).get("durability", 0))}

		var p_col := VBoxContainer.new()
		p_col.alignment = BoxContainer.ALIGNMENT_CENTER
		p_col.add_theme_constant_override("separation", 2)
		p_col.add_child(_make_clickable_slot(in_slot, sel, func() -> void: _trader_sel_idx = idx; _refresh_trader_ui()))
		var dn_arr := Label.new()
		dn_arr.text = "▼"
		dn_arr.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		dn_arr.add_theme_font_size_override("font_size", 15)
		dn_arr.add_theme_color_override("font_color", Color(0.32, 0.94, 0.86) if sel else Color(0.55, 0.62, 0.58))
		p_col.add_child(dn_arr)
		pay_row.add_child(p_col)
		prod_row.add_child(_make_clickable_slot(out_slot, sel, func() -> void: _trader_sel_idx = idx; _refresh_trader_ui()))

	var cur := deals[_trader_sel_idx] as Dictionary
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


func _get_active_trader_deals() -> Array[Dictionary]:
	var deals: Array[Dictionary] = []
	if WorldState.event_director != null and WorldState.event_director.is_event_active("trader"):
		var tev := WorldState.event_director.get_event("trader")
		var offer: Variant = tev.get("trade_offer", null)
		if offer is Dictionary:
			var give_arr: Array = (offer as Dictionary).get("give", []) as Array
			var rec: Dictionary = (offer as Dictionary).get("receive", {}) as Dictionary
			if not give_arr.is_empty() and not rec.is_empty():
				var g0 := give_arr[0] as Dictionary
				deals.append({
					"in_id": str(g0.get("item_id", "pine_plank")),
					"in_cnt": int(g0.get("count", 10)),
					"out_id": str(rec.get("item_id", "glock")),
					"out_cnt": int(rec.get("count", 1)),
				})
	for td in TRADER_DEALS:
		deals.append((td as Dictionary).duplicate())
	return deals


func _execute_trader_deal() -> void:
	if _active_inv == null:
		return
	var deals := _get_active_trader_deals()
	if deals.is_empty():
		return
	var d := deals[clampi(_trader_sel_idx, 0, deals.size() - 1)] as Dictionary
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

	var hdr_row := HBoxContainer.new()
	hdr_row.add_theme_constant_override("separation", 10)
	right.add_child(hdr_row)
	_split_icon = TextureRect.new()
	_split_icon.custom_minimum_size = Vector2(34, 34)
	_split_icon.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(_split_icon, "Icon_Genesis")
	hdr_row.add_child(_split_icon)

	var title_bg := PanelContainer.new()
	title_bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	title_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.92), Color(0.26, 0.70, 0.68, 0.82), 1, 0))
	hdr_row.add_child(title_bg)
	var tpad := MarginContainer.new()
	tpad.add_theme_constant_override("margin_left", 14); tpad.add_theme_constant_override("margin_right", 14)
	tpad.add_theme_constant_override("margin_top", 7); tpad.add_theme_constant_override("margin_bottom", 7)
	title_bg.add_child(tpad)
	_split_title = Label.new()
	_split_title.add_theme_font_size_override("font_size", 21)
	_split_title.add_theme_color_override("font_color", Color(0.96, 0.98, 0.96))
	if UiSpriteHelper.font_bold() != null:
		_split_title.add_theme_font_override("font", UiSpriteHelper.font_bold())
	tpad.add_child(_split_title)

	# Real APK GeneralInventoryRightPanelReputation header bar (strictly clipped inside right 48.5%..90.5%!)
	_split_rep_host = Control.new()
	_split_rep_host.custom_minimum_size = Vector2(0, 72)
	_split_rep_host.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_split_rep_host.clip_contents = true
	_split_rep_host.visible = false
	right.add_child(_split_rep_host)
	_split_rep_built = UnityUiBuilder.build_from_pack(
		REPUTATION_PANEL_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		false,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _split_rep_built != null and _split_rep_built.root != null:
		_split_rep_built.root.custom_minimum_size = Vector2.ZERO
		_split_rep_built.root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		_split_rep_host.add_child(_split_rep_built.root)
		var btn_info := _split_rep_built.find_first("BtnInfo")
		if btn_info != null:
			btn_info.visible = false
		var rbg := _split_rep_built.find_first("Bg")
		if rbg != null:
			rbg.self_modulate = Color(0.10, 0.14, 0.13, 0.92)
		var rprog := _split_rep_built.find_first("ReputationProgress")
		if rprog != null:
			rprog.visible = false
		# Mount crisp exact-width reputation bar directly on _split_rep_host (guaranteed pixel-exact ratio!)
		var rep_track := ColorRect.new()
		rep_track.name = "ExactRepTrack"
		rep_track.anchor_left = 0.03; rep_track.anchor_right = 0.97
		rep_track.anchor_top = 0.68; rep_track.anchor_bottom = 0.83
		rep_track.color = Color(0.06, 0.08, 0.08, 0.95)
		_split_rep_host.add_child(rep_track)
		var rep_fill := ColorRect.new()
		rep_fill.name = "ExactRepFill"
		rep_fill.anchor_left = 0.0; rep_fill.anchor_right = 0.0
		rep_fill.anchor_top = 0.0; rep_fill.anchor_bottom = 1.0
		rep_fill.color = Color(0.24, 0.86, 0.78, 1.0)
		rep_track.add_child(rep_fill)
		_split_rep_bar = rep_fill
		var rgrp := _split_rep_built.find_first("ReputationTxtGroup")
		if rgrp != null:
			rgrp.anchor_left = 0.03; rgrp.anchor_right = 0.76
			rgrp.anchor_top = 0.10; rgrp.anchor_bottom = 0.60
			rgrp.offset_left = 0; rgrp.offset_right = 0; rgrp.offset_top = 0; rgrp.offset_bottom = 0
			_split_rep_lvl = UnityUiBuilder.find_node(rgrp, "TxtLevel") as Label
			_split_rep_desc = UnityUiBuilder.find_node(rgrp, "TxtLevelDescription") as Label
			if _split_rep_lvl != null:
				_split_rep_lvl.anchor_left = 0.0; _split_rep_lvl.anchor_right = 0.24
				_split_rep_lvl.anchor_top = 0.0; _split_rep_lvl.anchor_bottom = 1.0
				_split_rep_lvl.offset_left = 0; _split_rep_lvl.offset_right = 0; _split_rep_lvl.offset_top = 0; _split_rep_lvl.offset_bottom = 0
				_split_rep_lvl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_split_rep_lvl.add_theme_font_size_override("font_size", 18)
				_split_rep_lvl.add_theme_color_override("font_color", Color(0.32, 0.94, 0.84))
			if _split_rep_desc != null:
				_split_rep_desc.anchor_left = 0.25; _split_rep_desc.anchor_right = 1.0
				_split_rep_desc.anchor_top = 0.0; _split_rep_desc.anchor_bottom = 1.0
				_split_rep_desc.offset_left = 0; _split_rep_desc.offset_right = 0; _split_rep_desc.offset_top = 0; _split_rep_desc.offset_bottom = 0
				_split_rep_desc.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_split_rep_desc.add_theme_font_size_override("font_size", 15)
				_split_rep_desc.add_theme_color_override("font_color", Color(0.92, 0.95, 0.93))
		_split_rep_cnt = _split_rep_built.find_first("TxtReputationCount") as Label
		if _split_rep_cnt != null:
			_split_rep_cnt.anchor_left = 0.76; _split_rep_cnt.anchor_right = 0.97
			_split_rep_cnt.anchor_top = 0.10; _split_rep_cnt.anchor_bottom = 0.60
			_split_rep_cnt.offset_left = 0; _split_rep_cnt.offset_right = 0; _split_rep_cnt.offset_top = 0; _split_rep_cnt.offset_bottom = 0
			_split_rep_cnt.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
			_split_rep_cnt.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			_split_rep_cnt.add_theme_font_size_override("font_size", 16)
			_split_rep_cnt.add_theme_color_override("font_color", Color(0.96, 0.92, 0.56))

	_split_sub = Label.new()
	_split_sub.add_theme_font_size_override("font_size", 14)
	_split_sub.add_theme_color_override("font_color", Color(0.76, 0.88, 0.84))
	_split_sub.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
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
	if _split_icon != null:
		UiSpriteHelper.apply_sprite(_split_icon, "Icon_Genesis")
	var rep := WorldState.bunker_specialist_rep
	var lv := rep / 100
	var prog := rep % 100
	if _split_rep_host != null:
		_split_rep_host.visible = true
	if _split_rep_lvl != null:
		_split_rep_lvl.text = "Ур. %d" % (lv + 1)
	if _split_rep_desc != null:
		_split_rep_desc.text = "Репутация специалиста"
	if _split_rep_cnt != null:
		_split_rep_cnt.text = "%d / 100" % prog
	if _split_rep_bar != null:
		_split_rep_bar.anchor_right = clampf(float(prog) / 100.0, 0.0, 1.0)
	_split_sub.text = "Сдавайте шевроны, жетоны и блокноты для получения «Дискеты с координатами»."

	for pair in [
		{"id": "bunker_chevron", "pts": 5, "name": "Шеврон бойца (+5 репутации)"},
		{"id": "dog_tag", "pts": 15, "name": "Жетон бойца (+15 репутации)"},
		{"id": "bunker_notebook", "pts": 35, "name": "Блокнот специалиста (+35 репутации)"},
	]:
		var iid: String = pair["id"]
		var pts: int = pair["pts"]
		var have := inv.count_item(iid)
		var card := _make_single_turnin_card(iid, 1, str(pair["name"]), "В наличии: %d шт." % have, "СДАТЬ", have > 0, func() -> void:
			if inv.count_item(iid) <= 0:
				return
			inv.remove_item(iid, 1)
			var old_tier := WorldState.bunker_specialist_rep / 100
			WorldState.bunker_specialist_rep += pts
			var new_tier := WorldState.bunker_specialist_rep / 100
			if new_tier > old_tier:
				inv.add_item("floppy_disk", 1)
				AudioHub.play_sfx("sounds_character_level_up", -2.0)
				EventBus.toast_requested.emit("Награда Специалиста (Ур.%d): получена «Дискета с координатами»!" % (new_tier + 1))
			else:
				EventBus.toast_requested.emit("Репутация Специалиста +%d (%d/100)" % [pts, WorldState.bunker_specialist_rep % 100])
			_rebuild_specialist_ui(inv)
		)
		_split_body.add_child(card)

	var have_floppy := inv.count_item("floppy_disk")
	var floppy_card := _make_single_turnin_card(
		"floppy_disk", 1,
		"Расшифровать «Дискету с координатами»",
		"В наличии: %d шт. • Открывает «Схрон по дискете»" % have_floppy,
		"ВВОД",
		have_floppy > 0,
		func() -> void:
			if inv.count_item("floppy_disk") <= 0:
				return
			inv.remove_item("floppy_disk", 1)
			WorldState.floppy_unlocked = true
			AudioHub.play_sfx("sounds_character_craft_success", -2.0)
			EventBus.toast_requested.emit("Координаты расшифрованы! На глобальной карте открыт «Схрон по дискете»!")
			EventBus.world_state_changed.emit()
			_rebuild_specialist_ui(inv)
	)
	_split_body.add_child(floppy_card)


func open_chopper(inv: InventoryComp) -> void:
	close_utility()
	_active_bench = ""
	_active_inv = inv
	if _chop_root != null:
		_refresh_apk_chopper_ui()
		_chop_root.visible = true
		InputHub.set_gameplay_blocked(true)


func open_workbench(bench_kind: String, inv: InventoryComp) -> void:
	close_utility()
	_active_bench = bench_kind
	_active_inv = inv
	_conv_sel_inv_idx = -1
	_conv_recipes_sel_idx = 0
	if _conv_recipes_modal != null:
		_conv_recipes_modal.visible = false
	if _conv_recipes_arrow != null:
		_conv_recipes_arrow.flip_v = true
	_rebuild_workbench_ui()
	if _conv_root != null:
		_conv_root.visible = true
	InputHub.set_gameplay_blocked(true)


func _populate_conv_split_inventory() -> void:
	if _active_inv == null or _conv_pockets_grid == null or _conv_pack_grid == null:
		return
	for ch in _conv_pockets_grid.get_children():
		ch.queue_free()
	for ch in _conv_pack_grid.get_children():
		ch.queue_free()
	var cap := _active_inv.get_capacity()
	for i in range(10):
		if i < cap:
			var cell := BenchDragSlotControl.new()
			cell.setup(i, _active_inv.get_slot(i), self, i == _conv_sel_inv_idx, true)
			_conv_pockets_grid.add_child(cell)
		else:
			var locked := UiSpriteHelper.make_item_slot_visual({}, Vector2(68, 68), false)
			locked.modulate = Color(0.55, 0.58, 0.54, 0.42)
			_conv_pockets_grid.add_child(locked)
	var pack_slots := maxi(15, cap - 10)
	for j in range(pack_slots):
		var idx := 10 + j
		if idx < cap:
			var cell2 := BenchDragSlotControl.new()
			cell2.setup(idx, _active_inv.get_slot(idx), self, idx == _conv_sel_inv_idx, true)
			_conv_pack_grid.add_child(cell2)
		else:
			var locked2 := UiSpriteHelper.make_item_slot_visual({}, Vector2(68, 68), false)
			locked2.modulate = Color(0.55, 0.58, 0.54, 0.36)
			_conv_pack_grid.add_child(locked2)
	var has_sel := _conv_sel_inv_idx >= 0 and _conv_sel_inv_idx < cap and not InventoryComp.is_slot_empty(_active_inv.get_slot(_conv_sel_inv_idx))
	if _conv_btn_split != null:
		var can_sp := has_sel and int(_active_inv.get_slot(_conv_sel_inv_idx).get("count", 1)) > 1
		_conv_btn_split.disabled = not can_sp
	if _conv_btn_del != null:
		_conv_btn_del.disabled = not has_sel


func _rebuild_workbench_ui() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	_populate_conv_split_inventory()
	var cfg: Dictionary = BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])
	var needs_fuel := bool(cfg.get("needs_fuel", false))
	if _conv_title_lbl != null:
		_conv_title_lbl.text = str(cfg["title"])
	var wb: Dictionary = WorldState.home_workbenches.get(_active_bench, {}) as Dictionary
	var q_cnt := int(wb.get("queued", 0))
	var r_cnt := int(wb.get("ready", 0))
	var fuel_sec := float(wb.get("fuel_sec", 0.0))
	var out_id := str(wb.get("out_id", ""))
	var in_id := str(wb.get("in_id", ""))
	var in_per := maxi(1, int(wb.get("in_per", 1)))
	if in_id.is_empty() and q_cnt > 0:
		for r_v in (cfg["recipes"] as Array):
			if str((r_v as Dictionary)["out_id"]) == out_id:
				in_id = str((r_v as Dictionary)["in_id"])
				in_per = maxi(1, int((r_v as Dictionary).get("in_cnt", 1)))
				break

	# MaterialCell visual
	if _conv_mat_icon != null and _conv_mat_cnt != null:
		if q_cnt > 0 and not in_id.is_empty():
			UiSpriteHelper.apply_item_icon(_conv_mat_icon, in_id)
			_conv_mat_icon.visible = true
			_conv_mat_cnt.text = str(q_cnt * in_per)
			_conv_mat_cnt.visible = true
		else:
			_conv_mat_icon.visible = false
			_conv_mat_cnt.visible = false

	# FuelCell visual (strictly hidden for wood_workbench / sewing_table / rain_catcher / garden_bed!)
	var has_fuel_now := true
	if _conv_fuel_cell != null:
		_conv_fuel_cell.visible = needs_fuel
		if needs_fuel:
			var f_stack := int(wb.get("fuel_stack_count", 0))
			var f_id := str(wb.get("fuel_stack_id", "wood_log"))
			var f_unit := maxf(1.0, float(wb.get("fuel_unit_sec", 20.0)))
			var total_fuel_s := fuel_sec + float(f_stack) * f_unit
			has_fuel_now = (total_fuel_s > 0.0)
			if _conv_fuel_icon != null and _conv_fuel_cnt != null:
				if f_stack > 0:
					UiSpriteHelper.apply_item_icon(_conv_fuel_icon, f_id)
					_conv_fuel_icon.visible = true
					_conv_fuel_cnt.text = "%d • %d с" % [f_stack, int(total_fuel_s)]
					_conv_fuel_cnt.visible = true
				elif fuel_sec > 0.0:
					UiSpriteHelper.apply_item_icon(_conv_fuel_icon, f_id)
					_conv_fuel_icon.visible = true
					_conv_fuel_cnt.text = "%d с" % int(fuel_sec)
					_conv_fuel_cnt.visible = true
				else:
					_conv_fuel_icon.visible = false
					_conv_fuel_cnt.visible = false
			if _conv_fuel_flame != null:
				_conv_fuel_flame.visible = not has_fuel_now
				_conv_fuel_flame.modulate = Color(0.95, 0.56, 0.16, 0.42)
			if _conv_fuel_bar_fill != null:
				_conv_fuel_bar_fill.anchor_right = clampf(fuel_sec / f_unit, 0.0, 1.0) if fuel_sec > 0.0 else 0.0

	# ResultCell + Ghost Preview while actively crafting (1-to-1 with APK ResultInfo/Icon!)
	if _conv_res_icon != null and _conv_res_cnt != null:
		if r_cnt > 0 and not out_id.is_empty():
			UiSpriteHelper.apply_item_icon(_conv_res_icon, out_id)
			_conv_res_icon.visible = true
			_conv_res_cnt.text = str(r_cnt)
			_conv_res_cnt.visible = true
			if _conv_res_ghost != null:
				_conv_res_ghost.visible = false
		elif q_cnt > 0 and not out_id.is_empty():
			_conv_res_icon.visible = false
			_conv_res_cnt.visible = false
			if _conv_res_ghost != null:
				UiSpriteHelper.apply_item_icon(_conv_res_ghost, out_id)
				_conv_res_ghost.visible = true
		else:
			_conv_res_icon.visible = false
			_conv_res_cnt.visible = false
			if _conv_res_ghost != null:
				_conv_res_ghost.visible = false

	# Center Arrow glow while active
	var is_running := (q_cnt > 0 and (not needs_fuel or has_fuel_now) and r_cnt < 20)
	if _conv_arrow_tr != null:
		_conv_arrow_tr.modulate = Color(0.18, 0.88, 0.82, 1.0) if is_running else Color(0.45, 0.52, 0.50, 0.82)

	# Centered Bottom Skip/Collect Button (matches ConversionBehaviourBase.IsSkipButtonInteractable!)
	if _conv_skip_btn != null and _conv_skip_lbl != null:
		if r_cnt > 0 and not is_running:
			_conv_skip_btn.disabled = false
			_conv_skip_lbl.text = "ЗАБРАТЬ (%d)" % r_cnt
			_conv_skip_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.08, 0.46, 0.44, 0.96), Color(0.22, 0.92, 0.86, 0.98), 2, 3))
			_conv_skip_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.12, 0.56, 0.54, 1.0), Color(0.36, 1.0, 0.94, 1.0), 2, 3))
			_conv_skip_lbl.add_theme_color_override("font_color", Color.WHITE)
		elif is_running:
			_conv_skip_btn.disabled = false
			_conv_skip_lbl.text = AssetRegistry.tr_i2("ui_conversion_skip", "Ускорить").to_upper()
			_conv_skip_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.08, 0.44, 0.43, 0.96), Color(0.20, 0.90, 0.85, 0.96), 2, 3))
			_conv_skip_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.12, 0.54, 0.52, 1.0), Color(0.32, 0.98, 0.92, 1.0), 2, 3))
			_conv_skip_lbl.add_theme_color_override("font_color", Color.WHITE)
		else:
			_conv_skip_btn.disabled = true
			_conv_skip_lbl.text = AssetRegistry.tr_i2("ui_conversion_skip", "Ускорить").to_upper()
			_conv_skip_btn.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.16, 0.19, 0.18, 0.78), Color(0.30, 0.34, 0.33, 0.55), 1, 3))
			_conv_skip_lbl.add_theme_color_override("font_color", Color(0.56, 0.60, 0.58, 0.75))

	if _conv_recipes_modal != null and _conv_recipes_modal.visible:
		_refresh_conv_recipes_modal()
	_update_conv_progress()


func _refresh_conv_recipes_modal() -> void:
	if _conv_recipes_box == null or _active_bench.is_empty() or _active_inv == null:
		return
	for ch in _conv_recipes_box.get_children():
		ch.queue_free()
	var cfg: Dictionary = BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])
	var recs: Array = cfg.get("recipes", []) as Array
	if recs.is_empty():
		return
	_conv_recipes_sel_idx = clampi(_conv_recipes_sel_idx, 0, recs.size() - 1)
	for ri in range(recs.size()):
		var r := recs[ri] as Dictionary
		var r_in := str(r["in_id"])
		var r_in_c := int(r["in_cnt"])
		var r_out := str(r["out_id"])
		var r_out_c := int(r["out_cnt"])
		var dur := float(r["dur"])
		var have := _active_inv.count_item(r_in)
		var can_make := have >= r_in_c
		var is_sel := (ri == _conv_recipes_sel_idx)

		# Exact APK RecipeItem row: [Input Slot (have/need)] -> ArrowThin -> [Output Slot] + Name + Duration
		var row_btn := Button.new()
		row_btn.custom_minimum_size = Vector2(0.0, 78.0)
		row_btn.focus_mode = Control.FOCUS_NONE
		var rbg := Color(0.11, 0.28, 0.27, 0.96) if is_sel else Color(0.12, 0.15, 0.14, 0.90)
		var rbd := Color(0.22, 0.90, 0.85, 0.98) if is_sel else (Color(0.32, 0.44, 0.40, 0.80) if can_make else Color(0.26, 0.28, 0.28, 0.60))
		row_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(rbg, rbd, 2 if is_sel else 1, 3))
		row_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(rbg.lightened(0.08), rbd.lightened(0.10), 2 if is_sel else 1, 3))
		var pick_idx := ri
		row_btn.pressed.connect(func() -> void:
			_conv_recipes_sel_idx = pick_idx
			_refresh_conv_recipes_modal()
		)
		_conv_recipes_box.add_child(row_btn)

		var mg := MarginContainer.new()
		mg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		mg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		mg.add_theme_constant_override("margin_left", 14); mg.add_theme_constant_override("margin_right", 16)
		mg.add_theme_constant_override("margin_top", 8); mg.add_theme_constant_override("margin_bottom", 8)
		row_btn.add_child(mg)

		var hb := HBoxContainer.new()
		hb.mouse_filter = Control.MOUSE_FILTER_IGNORE
		hb.add_theme_constant_override("separation", 14)
		mg.add_child(hb)

		var in_slot := UiSpriteHelper.make_item_slot_visual({"item_id": r_in, "count": r_in_c, "durability": 0}, Vector2(60, 60), false, "", false)
		in_slot.mouse_filter = Control.MOUSE_FILTER_IGNORE
		hb.add_child(in_slot)

		var arr := TextureRect.new()
		arr.custom_minimum_size = Vector2(30, 16)
		arr.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		arr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		arr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		arr.modulate = Color(0.26, 0.90, 0.84) if can_make else Color(0.55, 0.60, 0.58)
		arr.mouse_filter = Control.MOUSE_FILTER_IGNORE
		if not UiSpriteHelper.apply_sprite(arr, "ArrowThin"):
			UiSpriteHelper.apply_sprite(arr, "PointerStore")
		hb.add_child(arr)

		var out_slot := UiSpriteHelper.make_item_slot_visual({"item_id": r_out, "count": r_out_c, "durability": 0}, Vector2(60, 60), false, "", false)
		out_slot.mouse_filter = Control.MOUSE_FILTER_IGNORE
		hb.add_child(out_slot)

		var mid := VBoxContainer.new()
		mid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		mid.alignment = BoxContainer.ALIGNMENT_CENTER
		mid.mouse_filter = Control.MOUSE_FILTER_IGNORE
		mid.add_theme_constant_override("separation", 3)
		hb.add_child(mid)
		var tl := Label.new()
		tl.text = "%s → %s" % [str(ConfigDB.get_item(r_in).get("name", r_in)), str(ConfigDB.get_item(r_out).get("name", r_out))]
		tl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		tl.add_theme_font_size_override("font_size", 16)
		tl.add_theme_color_override("font_color", Color.WHITE if can_make else Color(0.68, 0.72, 0.70))
		if UiSpriteHelper.font_bold() != null:
			tl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		mid.add_child(tl)
		var sl := Label.new()
		sl.text = "В инвентаре: %d / %d" % [have, r_in_c]
		sl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		sl.add_theme_font_size_override("font_size", 13)
		sl.add_theme_color_override("font_color", Color(0.36, 0.88, 0.46) if can_make else Color(0.95, 0.44, 0.38))
		mid.add_child(sl)

		var t_lbl := Label.new()
		t_lbl.text = "%.0f с" % dur
		t_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		t_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		t_lbl.add_theme_font_size_override("font_size", 15)
		t_lbl.add_theme_color_override("font_color", Color(0.84, 0.88, 0.86))
		if UiSpriteHelper.font_bold() != null:
			t_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		hb.add_child(t_lbl)

	# Update BottomGroup Tip & ChooseRecipeButton
	var sel_r := recs[_conv_recipes_sel_idx] as Dictionary
	var sel_in := str(sel_r["in_id"])
	var sel_in_c := int(sel_r["in_cnt"])
	var sel_have := _active_inv.count_item(sel_in)
	var sel_batches := mini(20, int(sel_have / maxi(1, sel_in_c)))
	if _conv_recipes_apply_btn != null:
		_conv_recipes_apply_btn.disabled = (sel_batches <= 0)
	if _conv_recipes_tip != null:
		if sel_batches > 0:
			_conv_recipes_tip.text = "Будет загружено: %d × %s" % [sel_batches * sel_in_c, str(ConfigDB.get_item(sel_in).get("name", sel_in))]
			_conv_recipes_tip.add_theme_color_override("font_color", Color(0.38, 0.92, 0.72))
		else:
			_conv_recipes_tip.text = "Недостаточно сырья (%s: %d / %d)" % [str(ConfigDB.get_item(sel_in).get("name", sel_in)), sel_have, sel_in_c]
			_conv_recipes_tip.add_theme_color_override("font_color", Color(1.0, 0.776, 0.161))


func _on_conv_apply_selected_recipe() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	var cfg: Dictionary = BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])
	var recs: Array = cfg.get("recipes", []) as Array
	if _conv_recipes_sel_idx < 0 or _conv_recipes_sel_idx >= recs.size():
		return
	var r := recs[_conv_recipes_sel_idx] as Dictionary
	var r_in := str(r["in_id"])
	for idx in range(_active_inv.get_capacity()):
		if str(_active_inv.get_slot(idx).get("item_id", "")) == r_in:
			on_bench_item_dropped(idx, "input")
			_toggle_conv_recipes_modal(false)
			return


func _update_conv_progress() -> void:
	if _active_bench.is_empty() or _conv_prog_bar == null:
		return
	var wb: Dictionary = WorldState.home_workbenches.get(_active_bench, {}) as Dictionary
	var q_cnt := int(wb.get("queued", 0))
	var r_cnt := int(wb.get("ready", 0))
	var nf := bool(wb.get("needs_fuel", false))
	var fsec := float(wb.get("fuel_sec", 0.0))
	var fstack := int(wb.get("fuel_stack_count", 0))
	if q_cnt > 0 and nf and fsec <= 0.0 and fstack <= 0:
		_conv_prog_bar.visible = true
		if _conv_prog_fill != null: _conv_prog_fill.anchor_right = 0.0
		if _conv_prog_lbl != null:
			_conv_prog_lbl.text = "Нет топлива!"
			_conv_prog_lbl.add_theme_color_override("font_color", Color(0.98, 0.62, 0.24))
			_conv_prog_lbl.visible = true
	elif q_cnt > 0 and r_cnt < 20:
		_conv_prog_bar.visible = true
		var dur := maxf(1.0, float(wb.get("dur", 6.0)))
		var prog := clampf(float(wb.get("progress", 0.0)), 0.0, dur)
		if _conv_prog_fill != null: _conv_prog_fill.anchor_right = clampf(prog / dur, 0.0, 1.0)
		if _conv_prog_lbl != null:
			_conv_prog_lbl.text = "%.0f с" % maxf(0.0, dur - prog)
			_conv_prog_lbl.add_theme_color_override("font_color", Color(0.86, 0.92, 0.90))
			_conv_prog_lbl.visible = true
	elif r_cnt > 0:
		_conv_prog_bar.visible = false
		if _conv_prog_lbl != null:
			_conv_prog_lbl.text = "Готово: %d" % r_cnt
			_conv_prog_lbl.add_theme_color_override("font_color", Color(0.36, 0.92, 0.68))
			_conv_prog_lbl.visible = true
	else:
		_conv_prog_bar.visible = false
		if _conv_prog_lbl != null:
			_conv_prog_lbl.visible = false


func _process(_delta: float) -> void:
	if _conv_root != null and _conv_root.visible and not _active_bench.is_empty():
		_update_conv_progress()


func close_utility() -> void:
	_active_bench = ""
	if _split_root != null: _split_root.visible = false
	if _conv_root != null: _conv_root.visible = false
	if _chop_root != null: _chop_root.visible = false
	if _radio_root != null: _radio_root.visible = false
	if _shower_root != null: _shower_root.visible = false
	if _trader_root != null: _trader_root.visible = false
	InputHub.set_gameplay_blocked(false)


# ==============================================================================
# Shared LDOE Split-Screen Helpers & Loading Overlay
# ==============================================================================
func _add_left_inventory_panel(parent: Control) -> GridContainer:
	var left := VBoxContainer.new()
	left.anchor_left = 0.04; left.anchor_right = 0.04
	left.offset_left = 0.0; left.offset_right = 364.0
	left.anchor_top = 0.05; left.anchor_bottom = 0.94
	left.add_theme_constant_override("separation", 10)
	parent.add_child(left)
	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	left.add_child(hdr)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(30, 30)
	ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(ic, "Icon_inventory")
	hdr.add_child(ic)
	var hdr_bg := PanelContainer.new()
	hdr_bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	hdr_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.92), Color(0.26, 0.70, 0.68, 0.82), 1, 0))
	hdr.add_child(hdr_bg)
	var hpad := MarginContainer.new()
	hpad.add_theme_constant_override("margin_left", 12); hpad.add_theme_constant_override("margin_top", 5); hpad.add_theme_constant_override("margin_bottom", 5)
	hdr_bg.add_child(hpad)
	var lbl := Label.new()
	lbl.text = AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь").to_upper()
	lbl.add_theme_font_size_override("font_size", 21)
	lbl.add_theme_color_override("font_color", Color(0.96, 0.98, 0.96))
	if UiSpriteHelper.font_bold() != null:
		lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hpad.add_child(lbl)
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
	var cap := inv.get_capacity()
	for i in range(maxi(25, cap)):
		if i < cap:
			var cell := BenchDragSlotControl.new()
			cell.setup(i, inv.get_slot(i), self)
			grid.add_child(cell)
		else:
			var locked := UiSpriteHelper.make_item_slot_visual({}, Vector2(68, 68), false)
			locked.modulate = Color(0.55, 0.58, 0.54, 0.42)
			grid.add_child(locked)


func _make_single_turnin_card(
	in_id: String, in_cnt: int, title_txt: String, sub_txt: String, btn_txt: String, enabled: bool, cb: Callable
) -> PanelContainer:
	var pc := PanelContainer.new()
	pc.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), Color(0.28, 0.38, 0.36, 0.85), 1, 2))
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
	mg.add_theme_constant_override("margin_top", 8); mg.add_theme_constant_override("margin_bottom", 8)
	pc.add_child(mg)
	var hb := HBoxContainer.new()
	hb.add_theme_constant_override("separation", 10)
	mg.add_child(hb)
	hb.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": in_id, "count": in_cnt, "durability": 0}, Vector2(56, 56), false))
	var mid := VBoxContainer.new()
	mid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	mid.alignment = BoxContainer.ALIGNMENT_CENTER
	hb.add_child(mid)
	var tl := Label.new()
	tl.text = title_txt
	tl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	tl.add_theme_font_size_override("font_size", 15)
	tl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		tl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	mid.add_child(tl)
	var sl := Label.new()
	sl.text = sub_txt
	sl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	sl.add_theme_font_size_override("font_size", 12)
	sl.add_theme_color_override("font_color", Color(0.76, 0.86, 0.82))
	mid.add_child(sl)
	var btn := Button.new()
	btn.text = btn_txt
	btn.disabled = not enabled
	btn.custom_minimum_size = Vector2(96, 44)
	btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.42, 0.40, 0.96), Color(0.28, 0.86, 0.82, 0.95), 2, 2))
	btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.15, 0.50, 0.48, 1.0), Color.WHITE, 2, 2))
	btn.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.20, 0.22, 0.21, 0.72), Color(0.32, 0.36, 0.34, 0.6), 1, 2))
	btn.add_theme_font_size_override("font_size", 14)
	btn.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	btn.pressed.connect(cb)
	hb.add_child(btn)
	return pc


func on_bench_item_dropped(inv_idx: int, target_kind: String) -> void:
	if _active_inv == null:
		return
	var slot := _active_inv.get_slot(inv_idx)
	if InventoryComp.is_slot_empty(slot):
		return
	var iid := str(slot["item_id"])
	if target_kind == "chopper_fuel":
		if iid == "gasoline":
			WorldState.refuel_chopper(_active_inv)
			_refresh_apk_chopper_ui()
		else:
			EventBus.toast_requested.emit("Перетащите канистру бензина для заправки чоппера!")
		return
	if target_kind.begins_with("chopper_part:"):
		var want_pid := target_kind.substr(13)
		if iid == want_pid or WorldState.CHOPPER_REQUIRED_PARTS.has(iid):
			if WorldState.add_chopper_part(iid, _active_inv):
				_refresh_apk_chopper_ui()
		else:
			EventBus.toast_requested.emit("Эта деталь не подходит для сборки чоппера!")
		return
	if _active_bench.is_empty():
		return
	var cfg: Dictionary = BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])
	var needs_fuel := bool(cfg.get("needs_fuel", false))
	if target_kind == "fuel":
		if not needs_fuel:
			EventBus.toast_requested.emit("Этому станку не требуется топливо.")
			return
		for fo_v in FUEL_OPTIONS:
			var fo := fo_v as Dictionary
			if str(fo["id"]) == iid:
				var cnt := int(slot.get("count", 1))
				var cur_wb: Dictionary = (WorldState.home_workbenches.get(_active_bench, {}) as Dictionary).duplicate(true)
				var existing_fc := int(cur_wb.get("fuel_stack_count", 0))
				var existing_fid := str(cur_wb.get("fuel_stack_id", ""))
				if existing_fc > 0 and not existing_fid.is_empty() and existing_fid != iid:
					_active_inv.add_item(existing_fid, existing_fc)
					existing_fc = 0
				var use_n := mini(cnt, maxi(0, 20 - existing_fc))
				if use_n <= 0:
					EventBus.toast_requested.emit("Слот топлива заполнен (20/20)!")
					return
				_active_inv.remove_item(iid, use_n)
				cur_wb["needs_fuel"] = true
				cur_wb["fuel_stack_id"] = iid
				cur_wb["fuel_unit_sec"] = float(fo["sec"])
				cur_wb["fuel_stack_count"] = existing_fc + use_n
				WorldState.home_workbenches[_active_bench] = cur_wb
				AudioHub.play_sfx("audio_sounds_loot_wood", -4.0)
				EventBus.toast_requested.emit("Загружено топливо: %d × %s" % [use_n, str(ConfigDB.get_item(iid).get("name", iid))])
				_rebuild_workbench_ui()
				return
		EventBus.toast_requested.emit("Этот предмет нельзя использовать как топливо!")
		return
	# target_kind == "input": match recipe by item_id and load up to full stack (20 items), preserving existing safely!
	for r_v in (cfg["recipes"] as Array):
		var r := r_v as Dictionary
		if str(r["in_id"]) == iid:
			var in_cnt := maxi(1, int(r["in_cnt"]))
			var have := _active_inv.count_item(iid)
			if have < in_cnt:
				EventBus.toast_requested.emit("Нужно минимум %d × %s!" % [in_cnt, str(ConfigDB.get_item(iid).get("name", iid))])
				return
			var cur: Dictionary = (WorldState.home_workbenches.get(_active_bench, {}) as Dictionary).duplicate(true)
			var old_q := int(cur.get("queued", 0))
			var old_in := str(cur.get("in_id", ""))
			var old_in_per := maxi(1, int(cur.get("in_per", 1)))
			if old_q > 0 and not old_in.is_empty() and old_in != iid:
				_active_inv.add_item(old_in, old_q * old_in_per)
				old_q = 0
				cur["progress"] = 0.0
			var max_batches := maxi(1, int(20 / in_cnt))
			var free_batches := maxi(0, max_batches - old_q)
			var batches := mini(free_batches, int(have / in_cnt))
			if batches <= 0:
				EventBus.toast_requested.emit("Слот сырья заполнен!")
				return
			_active_inv.remove_item(iid, batches * in_cnt)
			cur["in_id"] = iid
			cur["in_per"] = in_cnt
			cur["out_id"] = str(r["out_id"])
			cur["out_per"] = int(r["out_cnt"])
			cur["dur"] = float(r["dur"])
			cur["needs_fuel"] = needs_fuel
			cur["queued"] = old_q + batches
			WorldState.home_workbenches[_active_bench] = cur
			AudioHub.play_sfx("audio_sounds_loot_wood", -4.0)
			EventBus.toast_requested.emit("Загружено в станок: %d × %s" % [batches * in_cnt, str(ConfigDB.get_item(iid).get("name", iid))])
			_rebuild_workbench_ui()
			return
	EventBus.toast_requested.emit("Этот предмет не подходит для данного станка!")


func open_police_terminal(inv: InventoryComp) -> void:
	close_utility()
	_active_bench = ""
	_active_inv = inv
	_split_title.text = "ПОЛИЦЕЙСКИЙ УЧАСТОК — ТЕРМИНАЛ КАРТ"
	_rebuild_police_ui(inv)
	_split_root.visible = true
	InputHub.set_gameplay_blocked(true)


func _rebuild_police_ui(inv: InventoryComp) -> void:
	_populate_inv_grid(_split_inv_grid, inv)
	for ch in _split_body.get_children():
		ch.queue_free()
	if _split_icon != null:
		UiSpriteHelper.apply_sprite(_split_icon, "Icon_Location_Police")
	if _split_rep_host != null:
		_split_rep_host.visible = false
	_split_sub.text = "Рекорд волн Арены: %d • Обмен карт ПУ на ящики или повышение ранга" % WorldState.police_wave_best
	for pair in [
		{"in_id": "police_badge_brown", "in_cnt": 1, "table": "police_chest_brown", "icon": "crowbar", "title": "Коричневый ящик ПУ (1 карта)"},
		{"in_id": "police_badge_green", "in_cnt": 1, "table": "police_chest_green", "icon": "glock", "title": "Зелёный ящик ПУ (1 карта)"},
		{"in_id": "police_badge_blue",  "in_cnt": 1, "table": "police_chest_blue",  "icon": "ak47", "title": "Синий элитный ящик ПУ (1 карта)"},
	]:
		var bid := str(pair["in_id"])
		var have := inv.count_item(bid)
		var tbl := str(pair["table"])
		var card := _make_recipe_card(
			bid, 1, str(pair["icon"]), 1,
			str(pair["title"]),
			"В наличии: %s" % _ru_cards(have),
			"ОТКРЫТЬ",
			have >= 1,
			func() -> void:
				if inv.count_item(bid) <= 0: return
				inv.remove_item(bid, 1)
				var rolled := ConfigDB.roll_loot(tbl)
				var got := 0
				for it in rolled:
					got += inv.add_item(str(it["item_id"]), int(it["count"]))
				AudioHub.play_sfx("sounds_loot_metal_open", -2.0)
				WorldState.notify_progression_event("exchange_badge", bid, 1)
				EventBus.toast_requested.emit("Ящик ПУ открыт! Получено предметов: %d" % got)
				_rebuild_police_ui(inv)
		)
		_split_body.add_child(card)
	for up in [
		{"from": "police_badge_brown", "to": "police_badge_green", "title": "10 коричневых → 1 зелёная"},
		{"from": "police_badge_green", "to": "police_badge_blue",  "title": "10 зелёных → 1 синяя"},
	]:
		var fid := str(up["from"])
		var tid := str(up["to"])
		var fhave := inv.count_item(fid)
		var ucard := _make_recipe_card(
			fid, 10, tid, 1,
			str(up["title"]),
			"В наличии: %d / 10" % fhave,
			"ОБМЕН",
			fhave >= 10,
			func() -> void:
				if inv.count_item(fid) < 10: return
				inv.remove_item(fid, 10)
				inv.add_item(tid, 1)
				AudioHub.play_sfx("sounds_character_craft_success", -2.0)
				EventBus.toast_requested.emit("Карта ПУ повышена!")
				_rebuild_police_ui(inv)
		)
		_split_body.add_child(ucard)


class ApkCellDropOverlay extends Control:
	var _target_kind: String = "input"
	var _owner_v: DeathAndUtilityViews = null
	var _on_click: Callable = Callable()

	func setup(kind: String, owner_v: DeathAndUtilityViews, on_click: Callable = Callable()) -> void:
		_target_kind = kind; _owner_v = owner_v; _on_click = on_click
		set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		mouse_filter = Control.MOUSE_FILTER_STOP

	func _gui_input(event: InputEvent) -> void:
		if event is InputEventMouseButton:
			var mb := event as InputEventMouseButton
			if mb.button_index == MOUSE_BUTTON_LEFT and not mb.pressed and _on_click.is_valid():
				_on_click.call()

	func _can_drop_data(_at_pos: Vector2, data: Variant) -> bool:
		return data is Dictionary and data.has("bench_inv_idx")

	func _drop_data(_at_pos: Vector2, data: Variant) -> void:
		if _owner_v != null:
			_owner_v.on_bench_item_dropped(int((data as Dictionary).get("bench_inv_idx", -1)), _target_kind)


class BenchDragSlotControl extends Control:
	var _idx: int = -1
	var _data: Dictionary = {}
	var _owner_v: DeathAndUtilityViews = null
	var _enable_click: bool = false

	func setup(idx: int, data: Dictionary, owner_v: DeathAndUtilityViews, selected: bool = false, enable_click: bool = false) -> void:
		_idx = idx; _data = data; _owner_v = owner_v; _enable_click = enable_click
		mouse_filter = Control.MOUSE_FILTER_STOP
		custom_minimum_size = Vector2(68, 68)
		var vis := UiSpriteHelper.make_item_slot_visual(data, Vector2(68, 68), selected)
		vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
		add_child(vis)

	func _gui_input(event: InputEvent) -> void:
		if not _enable_click or _owner_v == null or InventoryComp.is_slot_empty(_data):
			return
		if event is InputEventMouseButton:
			var mb := event as InputEventMouseButton
			if mb.pressed and mb.button_index == MOUSE_BUTTON_RIGHT:
				_owner_v.on_bench_item_clicked_auto(_idx)
				accept_event()
			elif mb.pressed and mb.button_index == MOUSE_BUTTON_LEFT:
				_owner_v.on_bench_slot_clicked(_idx, mb.double_click)

	func _get_drag_data(_at_pos: Vector2) -> Variant:
		if InventoryComp.is_slot_empty(_data):
			return null
		var prev := UiSpriteHelper.make_item_slot_visual(_data, Vector2(58, 58), true)
		prev.mouse_filter = Control.MOUSE_FILTER_IGNORE
		set_drag_preview(prev)
		return {"bench_inv_idx": _idx, "item_id": str(_data.get("item_id", ""))}

	func _can_drop_data(_at_pos: Vector2, data: Variant) -> bool:
		return data is Dictionary and data.has("bench_inv_idx")

	func _drop_data(_at_pos: Vector2, data: Variant) -> void:
		var src_idx := int((data as Dictionary).get("bench_inv_idx", -1))
		if src_idx >= 0 and src_idx != _idx and _owner_v != null and _owner_v._active_inv != null:
			_owner_v._active_inv.move_or_merge(src_idx, _idx)
			if _owner_v._conv_root != null and _owner_v._conv_root.visible:
				_owner_v._rebuild_workbench_ui()
			elif _owner_v._chop_root != null and _owner_v._chop_root.visible:
				_owner_v._populate_inv_grid(_owner_v._chop_inv_grid, _owner_v._active_inv)
			elif _owner_v._trader_root != null and _owner_v._trader_root.visible:
				_owner_v._populate_inv_grid(_owner_v._trader_inv_grid, _owner_v._active_inv)
			else:
				_owner_v._populate_inv_grid(_owner_v._split_inv_grid, _owner_v._active_inv)


class BenchDropTargetControl extends PanelContainer:
	var _target_kind: String = "input"
	var _owner_v: DeathAndUtilityViews = null

	func setup(kind: String, label_txt: String, owner_v: DeathAndUtilityViews) -> void:
		_target_kind = kind; _owner_v = owner_v
		mouse_filter = Control.MOUSE_FILTER_STOP
		size_flags_horizontal = Control.SIZE_EXPAND_FILL
		custom_minimum_size = Vector2(0, 56)
		var border := Color(0.95, 0.62, 0.22, 0.90) if kind == "fuel" else Color(0.28, 0.86, 0.78, 0.90)
		add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.14, 0.13, 0.92), border, 2, 4))
		var lbl := Label.new()
		lbl.text = "⬇  " + label_txt
		lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		lbl.add_theme_font_size_override("font_size", 14)
		lbl.add_theme_color_override("font_color", Color(0.96, 0.90, 0.78) if kind == "fuel" else Color(0.82, 0.98, 0.92))
		lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		add_child(lbl)

	func _can_drop_data(_at_pos: Vector2, data: Variant) -> bool:
		return data is Dictionary and data.has("bench_inv_idx")

	func _drop_data(_at_pos: Vector2, data: Variant) -> void:
		if _owner_v != null:
			_owner_v.on_bench_item_dropped(int((data as Dictionary).get("bench_inv_idx", -1)), _target_kind)


func _make_clickable_slot(slot: Dictionary, selected: bool, cb: Callable) -> Button:
	var b := Button.new()
	b.flat = true
	b.custom_minimum_size = Vector2(74, 74)
	var vis := UiSpriteHelper.make_item_slot_visual(slot, Vector2(74, 74), selected, "", false)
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

	hb.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": in_id, "count": in_cnt, "durability": 0}, Vector2(58, 58), false, "", false))
	var arr := Label.new()
	arr.text = "→"
	arr.add_theme_font_size_override("font_size", 22)
	arr.add_theme_color_override("font_color", Color(0.32, 0.88, 0.80))
	hb.add_child(arr)
	hb.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": out_id, "count": out_cnt, "durability": 0}, Vector2(58, 58), false, "", false))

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


func _add_slot_border_frame(cell: Control, radius: int = 3, arch_top: bool = false) -> void:
	if cell == null or cell.get_node_or_null("_CrispSlotBorder") != null:
		return
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0.09, 0.12, 0.11, 0.88)
	sb.border_color = Color(0.32, 0.42, 0.39, 0.90)
	sb.set_border_width_all(2)
	if arch_top:
		sb.corner_radius_top_left = 34
		sb.corner_radius_top_right = 34
		sb.corner_radius_bottom_left = radius
		sb.corner_radius_bottom_right = radius
	else:
		sb.set_corner_radius_all(radius)
	var fr := Panel.new()
	fr.name = "_CrispSlotBorder"
	fr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	fr.mouse_filter = Control.MOUSE_FILTER_IGNORE
	fr.add_theme_stylebox_override("panel", sb)
	cell.add_child(fr)
	cell.move_child(fr, 0)


static func _ru_cards(n: int) -> String:
	var m100 := n % 100
	var m10 := n % 10
	if m100 >= 11 and m100 <= 14:
		return "%d карт" % n
	if m10 == 1:
		return "%d карта" % n
	if m10 >= 2 and m10 <= 4:
		return "%d карты" % n
	return "%d карт" % n


class BuildPieceIcon extends Control:
	var kind: String = "wall"

	func _draw() -> void:
		var s := size
		var c := Color(0.95, 0.97, 0.96, 0.95)
		if kind == "wall":
			# Crisp solid brick wall silhouette (3 staggered courses)
			var w := s.x * 0.78
			var h := s.y * 0.62
			var x0 := (s.x - w) * 0.5
			var y0 := (s.y - h) * 0.5
			var rh := (h - 4.0) / 3.0
			draw_rect(Rect2(x0, y0, w * 0.48, rh), c, true)
			draw_rect(Rect2(x0 + w * 0.52, y0, w * 0.48, rh), c, true)
			draw_rect(Rect2(x0, y0 + rh + 2.0, w * 0.28, rh), c, true)
			draw_rect(Rect2(x0 + w * 0.32, y0 + rh + 2.0, w * 0.36, rh), c, true)
			draw_rect(Rect2(x0 + w * 0.72, y0 + rh + 2.0, w * 0.28, rh), c, true)
			draw_rect(Rect2(x0, y0 + (rh + 2.0) * 2.0, w * 0.48, rh), c, true)
			draw_rect(Rect2(x0 + w * 0.52, y0 + (rh + 2.0) * 2.0, w * 0.48, rh), c, true)
		elif kind == "window":
			# Crisp symmetric 4-pane architectural window with outer frame & sill
			var w := s.x * 0.72
			var h := s.y * 0.72
			var x0 := (s.x - w) * 0.5
			var y0 := (s.y - h) * 0.5 - 1.0
			draw_rect(Rect2(x0, y0, w, h), c, false, 2.8)
			draw_line(Vector2(x0 + w * 0.5, y0), Vector2(x0 + w * 0.5, y0 + h), c, 2.4)
			draw_line(Vector2(x0, y0 + h * 0.5), Vector2(x0 + w, y0 + h * 0.5), c, 2.4)
			draw_rect(Rect2(x0 - 3.0, y0 + h, w + 6.0, 3.0), c, true)
		elif kind == "door":
			# Crisp framed door with recessed panel & door handle
			var w := s.x * 0.54
			var h := s.y * 0.80
			var x0 := (s.x - w) * 0.5
			var y0 := (s.y - h) * 0.5
			draw_rect(Rect2(x0, y0, w, h), c, false, 2.8)
			draw_rect(Rect2(x0 + 4.0, y0 + 4.0, w - 8.0, h * 0.36), Color(0.95, 0.97, 0.96, 0.45), true)
			draw_circle(Vector2(x0 + w - 5.5, y0 + h * 0.56), 2.4, c)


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


class RadioSignalWave extends Control:
	var freq_label: String = "88.4 MHz — ВОЕННЫЙ КАНАЛ"
	var channel_idx: int = 0
	var _phase: float = 0.0

	func _process(delta: float) -> void:
		if is_visible_in_tree():
			_phase += delta * 4.5
			queue_redraw()

	func _draw() -> void:
		var sz := size
		if sz.x < 20.0 or sz.y < 20.0:
			return
		var mid_y := sz.y * 0.56
		var freq := 0.042 + float(channel_idx) * 0.014
		var amp := sz.y * 0.24
		var pts := PackedVector2Array()
		var steps := 72
		for i in range(steps + 1):
			var t := float(i) / float(steps)
			var x := 10.0 + t * (sz.x - 20.0)
			var env := sin(t * PI)
			var y := mid_y + sin(x * freq + _phase) * amp * env * (0.72 + 0.28 * cos(x * freq * 2.3 - _phase * 1.4))
			pts.append(Vector2(x, y))
		draw_polyline(pts, Color(0.24, 0.92, 0.78, 0.92), 2.0, true)
		var fnt := UiSpriteHelper.font_bold() if UiSpriteHelper.font_bold() != null else ThemeDB.fallback_font
		draw_string(fnt, Vector2(14.0, 22.0), freq_label, HORIZONTAL_ALIGNMENT_LEFT, sz.x - 28.0, 14, Color(0.42, 0.95, 0.85, 0.95))
