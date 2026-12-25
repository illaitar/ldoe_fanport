class_name CraftDialogView
extends Control
## 1-to-1 LDOE 1.55.2 Craft Dialog matching APK CraftDialogNew (d3749948bc8f29f7ceaaf623df4d1b72),
## CellCraftPanel 5-column tall named blueprint cards (7ac2fb7123dac9bc512f4b451454d647),
## CraftFilterButton (08f9787c09a26a1e6a1d9e36bd669e1f), and CraftStatResistLabel.

signal closed()

const MAX_CRAFT_AT_ONCE: int = 20

var player: PlayerController = null
var _recipe_grid: GridContainer = null
var _filter_bar: HBoxContainer = null
var _cat_btns: Dictionary = {}
var _cat_icons: Dictionary = {}
var _cat_filter: String = "all"

var _title_lbl: Label = null
var _bp_icon: TextureRect = null
var _params_row: HBoxContainer = null
var _desc_lbl: Label = null
var _ing_slots: Array[Control] = []

var _slider_panel: Control = null
var _slider_val_lbl: Label = null
var _count_slider: HSlider = null
var _btn_minus: Button = null
var _btn_plus: Button = null

var _action_btn: Button = null
var _action_bg_host: Control = null
var _action_lbl: Label = null
var _msg_panel: Control = null
var _msg_lbl: Label = null
var _bp_pts_lbl: Label = null
var _lvl_lbl: Label = null
var _notice_lbl: Label = null
var _notice_tween: Tween = null

var _selected_recipe: Dictionary = {}
var _craft_count: int = 1
var _syncing_slider: bool = false


func _ready() -> void:
	name = "CraftDialogView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false
	_build_authentic_layout()


func open_for(p: PlayerController) -> void:
	player = p
	_craft_count = 1
	visible = true
	InputHub.set_gameplay_blocked(true)
	if _selected_recipe.is_empty() and not ConfigDB.recipes.is_empty():
		_selected_recipe = ConfigDB.recipes[0]
	if _notice_lbl != null:
		_notice_lbl.visible = false
	_rebuild_recipe_grid()
	_refresh_selected()


func close_dialog() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	closed.emit()


func get_stat_count() -> int:
	return _params_row.get_child_count() if _params_row != null else 0


func set_craft_count_for_test(n: int) -> void:
	_craft_count = clampi(n, 1, MAX_CRAFT_AT_ONCE)
	_refresh_selected()


func _build_authentic_layout() -> void:
	# 1. Authentic APK CraftDialogNew olive-to-slate gradient background
	add_child(LootDialogView.make_ldoe_dialog_backdrop())

	var bg_grad := TextureRect.new()
	bg_grad.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	bg_grad.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.apply_sprite(bg_grad, "BG_InventoryGradient"):
		bg_grad.stretch_mode = TextureRect.STRETCH_SCALE
		bg_grad.modulate = Color(1.0, 1.0, 1.0, 0.30)
		add_child(bg_grad)
	else:
		bg_grad.queue_free()

	# 2. TOP-LEFT TitlePanel (APK Icon_Blueprints + ЧЕРТЕЖИ + compact Points badge flush right of RecipesPanel)
	var title_bar := HBoxContainer.new()
	title_bar.name = "TitlePanel"
	title_bar.anchor_left = 0.032; title_bar.anchor_right = 0.568
	title_bar.anchor_top = 0.024; title_bar.anchor_bottom = 0.100
	title_bar.add_theme_constant_override("separation", 10)
	add_child(title_bar)

	var bp_hdr_ic := TextureRect.new()
	bp_hdr_ic.custom_minimum_size = Vector2(36, 36)
	bp_hdr_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	bp_hdr_ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(bp_hdr_ic, "Icon_Blueprints")
	bp_hdr_ic.modulate = Color(1.0, 1.0, 1.0, 0.86)
	title_bar.add_child(bp_hdr_ic)

	var title_main := Label.new()
	title_main.text = AssetRegistry.tr_i2("ui_craft_title", "Чертежи").to_upper()
	title_main.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	title_main.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	title_main.add_theme_font_size_override("font_size", 28)
	title_main.add_theme_color_override("font_color", Color(0.96, 0.95, 0.92))
	if UiSpriteHelper.font_regular() != null:
		title_main.add_theme_font_override("font", UiSpriteHelper.font_regular())
	title_bar.add_child(title_main)

	var pts_pill := PanelContainer.new()
	pts_pill.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	pts_pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.12, 0.12, 0.72), Color(0.24, 0.44, 0.42, 0.65), 1, 2))
	title_bar.add_child(pts_pill)
	var pts_pad := MarginContainer.new()
	pts_pad.add_theme_constant_override("margin_left", 10); pts_pad.add_theme_constant_override("margin_right", 12)
	pts_pad.add_theme_constant_override("margin_top", 5); pts_pad.add_theme_constant_override("margin_bottom", 5)
	pts_pill.add_child(pts_pad)
	var pts_hb := HBoxContainer.new()
	pts_hb.add_theme_constant_override("separation", 10)
	pts_pad.add_child(pts_hb)

	_lvl_lbl = Label.new()
	_lvl_lbl.text = "УР. 1"
	_lvl_lbl.add_theme_font_size_override("font_size", 15)
	_lvl_lbl.add_theme_color_override("font_color", Color(0.84, 0.86, 0.82))
	if UiSpriteHelper.font_bold() != null:
		_lvl_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	pts_hb.add_child(_lvl_lbl)

	var vsep := ColorRect.new()
	vsep.custom_minimum_size = Vector2(1, 18)
	vsep.color = Color(0.45, 0.55, 0.52, 0.45)
	pts_hb.add_child(vsep)

	var pts_cap := Label.new()
	pts_cap.text = AssetRegistry.tr_i2("ui_craft_points_label", "Очки:")
	pts_cap.add_theme_font_size_override("font_size", 15)
	pts_cap.add_theme_color_override("font_color", Color(0.76, 0.80, 0.78))
	pts_hb.add_child(pts_cap)

	_bp_pts_lbl = Label.new()
	_bp_pts_lbl.text = "0"
	_bp_pts_lbl.add_theme_font_size_override("font_size", 16)
	_bp_pts_lbl.add_theme_color_override("font_color", Color(0.19, 0.96, 0.86))
	if UiSpriteHelper.font_bold() != null:
		_bp_pts_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	pts_hb.add_child(_bp_pts_lbl)

	# 3. LEFT RecipesPanel: Exact APK CellCraftPanel 5-column tall named cards (140x160 ratio!) + FilterPanel
	var left_col := VBoxContainer.new()
	left_col.name = "RecipesPanel"
	left_col.anchor_left = 0.032; left_col.anchor_right = 0.568
	left_col.anchor_top = 0.110; left_col.anchor_bottom = 0.956
	left_col.add_theme_constant_override("separation", 8)
	add_child(left_col)

	var sc := ScrollContainer.new()
	sc.name = "Scroll View"
	sc.size_flags_vertical = Control.SIZE_EXPAND_FILL
	sc.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	sc.clip_contents = true
	left_col.add_child(sc)

	_recipe_grid = GridContainer.new()
	_recipe_grid.name = "CellCraftGrid"
	_recipe_grid.columns = 5
	_recipe_grid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_recipe_grid.add_theme_constant_override("h_separation", 5)
	_recipe_grid.add_theme_constant_override("v_separation", 5)
	sc.add_child(_recipe_grid)

	# Native APK FilterPanel with CraftFilterButton StateGroup styling
	_filter_bar = HBoxContainer.new()
	_filter_bar.name = "FilterPanel"
	_filter_bar.custom_minimum_size = Vector2(0, 50)
	_filter_bar.add_theme_constant_override("separation", 6)
	left_col.add_child(_filter_bar)

	for pair in [
		["all", "Все чертежи", "Icon_Craft_All"],
		["tool", "Инструменты и расходники", "Icon_Craft_Tools"],
		["weapon", "Оружие", "Icon_Craft_Wpn"],
		["armor", "Одежда и броня", "Icon_Craft_Clothes"],
		["base", "База и станки", "Icon_Craft_Furniture"],
		["ready", "Доступно сейчас", "Icon_Craft_Special"],
	]:
		var fk: String = pair[0]
		var tip: String = pair[1]
		var sp_nm: String = pair[2]
		var tb := Button.new()
		tb.name = "Filter_" + fk
		tb.text = ""
		tb.tooltip_text = tip
		tb.focus_mode = Control.FOCUS_NONE
		tb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		tb.custom_minimum_size = Vector2(56, 48)
		var tic := TextureRect.new()
		tic.set_anchors_and_offsets_preset(Control.PRESET_CENTER)
		tic.offset_left = -18; tic.offset_right = 18
		tic.offset_top = -18; tic.offset_bottom = 18
		tic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		if not UiSpriteHelper.apply_sprite(tic, sp_nm):
			UiSpriteHelper.apply_sprite(tic, "Icon_Craft_All")
		tb.add_child(tic)
		_cat_btns[fk] = tb
		_cat_icons[fk] = tic
		tb.pressed.connect(func() -> void:
			_cat_filter = fk
			_rebuild_recipe_grid()
		)
		_filter_bar.add_child(tb)

	# 4. RIGHT DescriptionPanel (exact APK CraftDialogNew vertical column!)
	var desc_bg := PanelContainer.new()
	desc_bg.name = "DescriptionPanel"
	desc_bg.anchor_left = 0.585; desc_bg.anchor_right = 0.916
	desc_bg.anchor_top = 0.024; desc_bg.anchor_bottom = 0.960
	desc_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.14, 0.42), Color(0.24, 0.30, 0.29, 0.35), 1, 0))
	add_child(desc_bg)

	var grad_v := TextureRect.new()
	grad_v.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	grad_v.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.apply_sprite(grad_v, "BG_Gradient_Vertical"):
		grad_v.stretch_mode = TextureRect.STRETCH_SCALE
		grad_v.modulate = Color(0.14, 0.16, 0.16, 0.34)
		desc_bg.add_child(grad_v)
	else:
		grad_v.queue_free()

	var dpad := MarginContainer.new()
	dpad.add_theme_constant_override("margin_left", 18); dpad.add_theme_constant_override("margin_right", 18)
	dpad.add_theme_constant_override("margin_top", 12); dpad.add_theme_constant_override("margin_bottom", 14)
	desc_bg.add_child(dpad)

	var dcol := VBoxContainer.new()
	dcol.add_theme_constant_override("separation", 8)
	dpad.add_child(dcol)

	# 4a. Exact APK HeaderBg (332x184 wide BluePrint sheet with Title inside top + 114x114 Icon!)
	var hdr_box := Control.new()
	hdr_box.name = "HeaderBg"
	hdr_box.custom_minimum_size = Vector2(0, 168)
	dcol.add_child(hdr_box)

	var bp_sheet := TextureRect.new()
	bp_sheet.name = "BluePrint"
	bp_sheet.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	bp_sheet.offset_left = 12; bp_sheet.offset_right = -12
	bp_sheet.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if not UiSpriteHelper.apply_sprite(bp_sheet, "Bg_Endgame_Shop_Blueprint"):
		UiSpriteHelper.apply_sprite(bp_sheet, "BlueprintBG")
	bp_sheet.stretch_mode = TextureRect.STRETCH_SCALE
	hdr_box.add_child(bp_sheet)

	var title_bg := Panel.new()
	title_bg.name = "TitleStrip"
	title_bg.anchor_left = 0.12; title_bg.anchor_right = 0.88
	title_bg.anchor_top = 0.0; title_bg.anchor_bottom = 0.0
	title_bg.offset_top = 8; title_bg.offset_bottom = 36
	title_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	title_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.11, 0.14, 0.72), Color(0.28, 0.54, 0.62, 0.45), 1, 3))
	hdr_box.add_child(title_bg)

	_title_lbl = Label.new()
	_title_lbl.name = "Title"
	_title_lbl.text = "Топор"
	_title_lbl.anchor_left = 0.12; _title_lbl.anchor_right = 0.88
	_title_lbl.anchor_top = 0.0; _title_lbl.anchor_bottom = 0.0
	_title_lbl.offset_top = 8; _title_lbl.offset_bottom = 36
	_title_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_title_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_title_lbl.add_theme_font_size_override("font_size", 22)
	_title_lbl.add_theme_color_override("font_color", Color(0.95, 0.94, 0.90))
	_title_lbl.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.75))
	_title_lbl.add_theme_constant_override("shadow_offset_x", 1)
	_title_lbl.add_theme_constant_override("shadow_offset_y", 2)
	if UiSpriteHelper.font_bold() != null:
		_title_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hdr_box.add_child(_title_lbl)

	_bp_icon = TextureRect.new()
	_bp_icon.anchor_left = 0.5; _bp_icon.anchor_right = 0.5
	_bp_icon.anchor_top = 0.0; _bp_icon.anchor_bottom = 0.0
	_bp_icon.offset_left = -56; _bp_icon.offset_right = 56
	_bp_icon.offset_top = 42; _bp_icon.offset_bottom = 154
	_bp_icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hdr_box.add_child(_bp_icon)

	# 4b. Native APK ParametersPanel (CraftStatResistLabel rows)
	var params_wrap := CenterContainer.new()
	params_wrap.custom_minimum_size = Vector2(0, 26)
	dcol.add_child(params_wrap)
	_params_row = HBoxContainer.new()
	_params_row.name = "ParametersPanel"
	_params_row.alignment = BoxContainer.ALIGNMENT_CENTER
	_params_row.add_theme_constant_override("separation", 18)
	params_wrap.add_child(_params_row)

	# 4c. LabelDescription
	_desc_lbl = Label.new()
	_desc_lbl.name = "LabelDescription"
	_desc_lbl.text = ""
	_desc_lbl.custom_minimum_size = Vector2(0, 44)
	_desc_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_desc_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_desc_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_desc_lbl.add_theme_font_size_override("font_size", 15)
	_desc_lbl.add_theme_color_override("font_color", Color(0.80, 0.79, 0.77))
	if UiSpriteHelper.font_regular() != null:
		_desc_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	dcol.add_child(_desc_lbl)

	# 4d. Exact APK 3x2 EmptyCells + Resources grid (with 9-slice CellFrame!)
	var ing_wrap := CenterContainer.new()
	ing_wrap.size_flags_vertical = Control.SIZE_EXPAND_FILL
	dcol.add_child(ing_wrap)
	var ing_grid := GridContainer.new()
	ing_grid.name = "Resources"
	ing_grid.columns = 3
	ing_grid.add_theme_constant_override("h_separation", 6)
	ing_grid.add_theme_constant_override("v_separation", 6)
	ing_wrap.add_child(ing_grid)

	_ing_slots.clear()
	for _i in range(6):
		var slot_box := Control.new()
		slot_box.custom_minimum_size = Vector2(90, 90)
		var empty_bg := Panel.new()
		empty_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		empty_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.14, 0.17, 0.17, 0.56), Color(0.34, 0.40, 0.38, 0.78), 1, 2))
		empty_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		slot_box.add_child(empty_bg)
		var content := Control.new()
		content.name = "SlotContent"
		content.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		slot_box.add_child(content)
		ing_grid.add_child(slot_box)
		_ing_slots.append(content)

	# 4e. Interactive PanelSliderButton (PanelCountCraft + 9-slice ButtonMinus / SliderCount / ButtonPlus)
	_slider_panel = VBoxContainer.new()
	_slider_panel.name = "PanelSliderButton"
	_slider_panel.add_theme_constant_override("separation", 6)
	dcol.add_child(_slider_panel)

	var cnt_row := HBoxContainer.new()
	cnt_row.name = "PanelCountCraft"
	cnt_row.alignment = BoxContainer.ALIGNMENT_CENTER
	cnt_row.add_theme_constant_override("separation", 6)
	_slider_panel.add_child(cnt_row)
	var cnt_prefix := Label.new()
	cnt_prefix.text = AssetRegistry.tr_i2("craft_dialog_count_craft", "Количество:")
	cnt_prefix.add_theme_font_size_override("font_size", 16)
	cnt_prefix.add_theme_color_override("font_color", Color(0.80, 0.79, 0.77))
	cnt_row.add_child(cnt_prefix)
	_slider_val_lbl = Label.new()
	_slider_val_lbl.text = "1/1"
	_slider_val_lbl.add_theme_font_size_override("font_size", 16)
	_slider_val_lbl.add_theme_color_override("font_color", Color(0.19, 0.96, 0.86))
	if UiSpriteHelper.font_bold() != null:
		_slider_val_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	cnt_row.add_child(_slider_val_lbl)

	var srow := HBoxContainer.new()
	srow.alignment = BoxContainer.ALIGNMENT_CENTER
	srow.add_theme_constant_override("separation", 10)
	_slider_panel.add_child(srow)

	_btn_minus = _make_stepper_btn("Icon_Minus_New", "-")
	_btn_minus.pressed.connect(func() -> void:
		_craft_count = maxi(1, _craft_count - 1)
		_refresh_selected()
	)
	srow.add_child(_btn_minus)

	_count_slider = HSlider.new()
	_count_slider.name = "SliderCount"
	_count_slider.min_value = 1
	_count_slider.max_value = MAX_CRAFT_AT_ONCE
	_count_slider.step = 1
	_count_slider.value = 1
	_count_slider.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_count_slider.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	_count_slider.custom_minimum_size = Vector2(150, 26)
	var track_bg := StyleBoxFlat.new()
	track_bg.bg_color = Color(0.24, 0.29, 0.29, 0.92)
	track_bg.border_color = Color(0.42, 0.50, 0.48, 0.75)
	track_bg.set_border_width_all(1)
	track_bg.set_corner_radius_all(3)
	track_bg.content_margin_top = 5; track_bg.content_margin_bottom = 5
	var track_fill := StyleBoxFlat.new()
	track_fill.bg_color = Color(0.192, 0.961, 0.859, 0.95)
	track_fill.set_corner_radius_all(3)
	track_fill.content_margin_top = 5; track_fill.content_margin_bottom = 5
	_count_slider.add_theme_stylebox_override("slider", track_bg)
	_count_slider.add_theme_stylebox_override("grabber_area", track_fill)
	_count_slider.add_theme_stylebox_override("grabber_area_highlight", track_fill)
	_count_slider.value_changed.connect(func(v: float) -> void:
		if _syncing_slider:
			return
		_craft_count = clampi(int(round(v)), 1, MAX_CRAFT_AT_ONCE)
		_refresh_selected()
	)
	srow.add_child(_count_slider)

	_btn_plus = _make_stepper_btn("Icon_Plus_New", "+")
	_btn_plus.pressed.connect(func() -> void:
		_craft_count = mini(_compute_slider_max(), _craft_count + 1)
		_refresh_selected()
	)
	srow.add_child(_btn_plus)

	_notice_lbl = Label.new()
	_notice_lbl.visible = false
	_notice_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_notice_lbl.add_theme_font_size_override("font_size", 14)
	_notice_lbl.add_theme_color_override("font_color", Color(1.0, 0.42, 0.34))
	if UiSpriteHelper.font_bold() != null:
		_notice_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	dcol.add_child(_notice_lbl)

	# 4f. Bottom ButtonsPanel: REAL 9-slice NinePatchRect ButtonOrange / ButtonBlue OR BlockedBG MessagePanel!
	var act_host := Control.new()
	act_host.name = "ButtonsPanel"
	act_host.custom_minimum_size = Vector2(0, 56)
	dcol.add_child(act_host)

	_action_btn = Button.new()
	_action_btn.name = "ButtonCraft"
	_action_btn.text = ""
	_action_btn.focus_mode = Control.FOCUS_NONE
	_action_btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	var empty_sb := StyleBoxEmpty.new()
	_action_btn.add_theme_stylebox_override("normal", empty_sb)
	_action_btn.add_theme_stylebox_override("hover", empty_sb)
	_action_btn.add_theme_stylebox_override("pressed", empty_sb)
	_action_btn.add_theme_stylebox_override("disabled", empty_sb)
	_action_btn.pressed.connect(_on_craft_pressed)
	act_host.add_child(_action_btn)

	_action_bg_host = Control.new()
	_action_bg_host.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_action_bg_host.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_action_btn.add_child(_action_bg_host)

	_action_lbl = Label.new()
	_action_lbl.text = "СОЗДАТЬ"
	_action_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_action_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_action_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_action_lbl.add_theme_font_size_override("font_size", 22)
	_action_lbl.add_theme_color_override("font_color", Color(0.95, 0.72, 0.16))
	_action_lbl.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.80))
	_action_lbl.add_theme_constant_override("shadow_offset_x", 1)
	_action_lbl.add_theme_constant_override("shadow_offset_y", 2)
	if UiSpriteHelper.font_bold() != null:
		_action_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_action_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_action_btn.add_child(_action_lbl)

	_msg_panel = Control.new()
	_msg_panel.name = "MessagePanel"
	_msg_panel.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_msg_panel.visible = false
	act_host.add_child(_msg_panel)

	var blk_bg := UiSpriteHelper.make_nine_patch("BlockedBG", Color(0.784, 0.196, 0.137, 0.34))
	blk_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_msg_panel.add_child(blk_bg)

	_msg_lbl = Label.new()
	_msg_lbl.name = "MessageLvlRequired"
	_msg_lbl.text = "10 УРОВЕНЬ"
	_msg_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_msg_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_msg_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_msg_lbl.add_theme_font_size_override("font_size", 19)
	_msg_lbl.add_theme_color_override("font_color", Color(1.0, 0.34, 0.27))
	if UiSpriteHelper.font_bold() != null:
		_msg_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_msg_panel.add_child(_msg_lbl)

	# 5. Authentic far-right vertical Close strip
	add_child(LootDialogView.make_close_strip(close_dialog))


func _set_action_button_visual(sprite_name: String, tint: Color, fill_col: Color, border_col: Color) -> void:
	for ch in _action_bg_host.get_children():
		_action_bg_host.remove_child(ch)
		ch.queue_free()
	var back_fill := PanelContainer.new()
	back_fill.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	back_fill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	back_fill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(fill_col, border_col, 2, 2))
	_action_bg_host.add_child(back_fill)

	var np := UiSpriteHelper.make_nine_patch(sprite_name, tint)
	if np is NinePatchRect:
		np.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		_action_bg_host.add_child(np)
	else:
		np.queue_free()


func _make_stepper_btn(sprite_name: String, fallback_sym: String) -> Button:
	var b := Button.new()
	b.text = ""
	b.focus_mode = Control.FOCUS_NONE
	b.custom_minimum_size = Vector2(44, 44)
	var np := UiSpriteHelper.make_nine_patch("Button_Blue_New", Color.WHITE)
	if np is NinePatchRect:
		np.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		b.add_child(np)
		var emp := StyleBoxEmpty.new()
		b.add_theme_stylebox_override("normal", emp)
		b.add_theme_stylebox_override("hover", emp)
		b.add_theme_stylebox_override("pressed", emp)
	else:
		np.queue_free()
		b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.09, 0.44, 0.43, 0.94), Color(0.24, 0.84, 0.80, 1.0), 1, 2))
	var ic := TextureRect.new()
	ic.set_anchors_and_offsets_preset(Control.PRESET_CENTER)
	ic.offset_left = -10; ic.offset_right = 10; ic.offset_top = -10; ic.offset_bottom = 10
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.apply_sprite(ic, sprite_name):
		b.add_child(ic)
	else:
		ic.queue_free()
		var fl := Label.new()
		fl.text = fallback_sym
		fl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		fl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		fl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		fl.add_theme_font_size_override("font_size", 22)
		fl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		b.add_child(fl)
	return b


func _compute_max_craftable(recipe: Dictionary) -> int:
	if player == null or recipe.is_empty() or not CraftingSystem.is_unlocked(recipe):
		return 1
	var ings: Array = recipe.get("ingredients", []) as Array
	if ings.is_empty():
		return 1
	var max_n := MAX_CRAFT_AT_ONCE
	for ing_v in ings:
		if not (ing_v is Dictionary):
			continue
		var ing := ing_v as Dictionary
		var need := maxi(1, int(ing.get("count", 1)))
		var have := player.inventory.count_item(str(ing.get("item_id", "")))
		max_n = mini(max_n, have / need)
	return clampi(max_n, 0, MAX_CRAFT_AT_ONCE)


func _compute_slider_max() -> int:
	return maxi(1, _compute_max_craftable(_selected_recipe))


func _rebuild_recipe_grid() -> void:
	if _recipe_grid == null:
		return
	for fk in _cat_btns.keys():
		var tb := _cat_btns[fk] as Button
		var tic := _cat_icons[fk] as TextureRect
		var active := (str(fk) == _cat_filter)
		tb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.0941, 0.4784, 0.4275, 1.0) if active else Color(0.1412, 0.1608, 0.1608, 0.60),
			Color(0.24, 0.86, 0.78, 0.95) if active else Color(0.26, 0.30, 0.29, 0.45),
			2 if active else 1, 0
		))
		tb.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(
			Color(0.12, 0.56, 0.50, 1.0) if active else Color(0.20, 0.24, 0.24, 0.75),
			Color(0.32, 0.92, 0.84, 1.0) if active else Color(0.36, 0.42, 0.40, 0.65),
			1, 0
		))
		if tic != null:
			tic.modulate = Color(0.9608, 0.9529, 0.9216, 1.0) if active else Color(0.9608, 0.9529, 0.9216, 0.42)

	for ch in _recipe_grid.get_children():
		_recipe_grid.remove_child(ch)
		ch.queue_free()

	if _lvl_lbl != null:
		_lvl_lbl.text = "УР. %d" % WorldState.player_level
	if _bp_pts_lbl != null:
		_bp_pts_lbl.text = str(WorldState.blueprint_points)

	var sel_id := str(_selected_recipe.get("id", ""))
	var first_visible: Dictionary = {}
	var sel_still_visible := false

	for r in ConfigDB.recipes:
		var out_id := str(r.get("output_item_id", r.get("id", "")))
		var def := ConfigDB.get_item(out_id)
		var unlocked := CraftingSystem.is_unlocked(r)
		var can := player != null and CraftingSystem.can_craft(r, player.inventory)
		if _cat_filter == "ready":
			if not can and not CraftingSystem.can_unlock(r):
				continue
		elif not _matches_filter(out_id, def, r):
			continue

		if first_visible.is_empty():
			first_visible = r
		var rid := str(r.get("id", ""))
		var is_sel := (rid == sel_id)
		if is_sel:
			sel_still_visible = true

		var req_lvl := int(r.get("required_level", 1))
		var can_learn := (not unlocked) and CraftingSystem.can_unlock(r)
		var lvl_blocked := (not unlocked) and WorldState.player_level < req_lvl

		# Exact APK CellCraft tall named blueprint card (140x160 ratio -> 126x146 px, 5 per row!)
		var cell := Button.new()
		cell.custom_minimum_size = Vector2(124, 144)
		cell.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		cell.focus_mode = Control.FOCUS_NONE
		var emp := StyleBoxEmpty.new()
		cell.add_theme_stylebox_override("normal", emp)
		cell.add_theme_stylebox_override("hover", emp)
		cell.add_theme_stylebox_override("pressed", emp)

		# Exact APK ResearchItemContainer sprites: Active=CellFrameLighted2x2, Inactive=CellFrame, Special/Unlearned=CellFrameBrown!
		var frame_sp := "CellFrameLighted2x2" if is_sel else ("CellFrameBrown" if (not unlocked and not lvl_blocked) else "CellFrame")
		var frame_tint := Color.WHITE if is_sel else (Color(0.95, 0.90, 0.82, 0.95) if (not unlocked and not lvl_blocked) else (Color(0.86, 0.90, 0.88, 0.92) if unlocked else Color(0.60, 0.62, 0.62, 0.65)))
		var fill_bg := PanelContainer.new()
		fill_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		fill_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		var bg_col := Color(0.10, 0.28, 0.27, 0.82) if is_sel else (
			Color(0.10, 0.20, 0.19, 0.72) if can else (
				Color(0.18, 0.15, 0.11, 0.72) if can_learn else Color(0.10, 0.12, 0.12, 0.62)
			)
		)
		var bd_col := Color(0.22, 0.88, 0.82, 1.0) if is_sel else (
			Color(0.24, 0.56, 0.52, 0.70) if can else (
				Color(0.68, 0.50, 0.24, 0.72) if can_learn else Color(0.30, 0.34, 0.33, 0.55)
			)
		)
		fill_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(bg_col, bd_col, 2 if is_sel else 1, 0))
		cell.add_child(fill_bg)

		var np_frame := UiSpriteHelper.make_nine_patch(frame_sp, frame_tint)
		if np_frame is NinePatchRect:
			np_frame.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			cell.add_child(np_frame)
		else:
			np_frame.queue_free()

		# Exact APK CellCraft/ItemIcon (95x108 shifted up above bottom name label!)
		var tr := TextureRect.new()
		tr.anchor_left = 0.0; tr.anchor_right = 1.0
		tr.anchor_top = 0.0; tr.anchor_bottom = 1.0
		tr.offset_left = 14; tr.offset_right = -14
		tr.offset_top = 10; tr.offset_bottom = -42
		tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
		if unlocked:
			tr.modulate = Color.WHITE if can else Color(0.86, 0.88, 0.86, 0.90)
		elif can_learn:
			tr.modulate = Color(0.84, 0.86, 0.86, 0.88)
		else:
			tr.modulate = Color(0.46, 0.48, 0.50, 0.56)
		UiSpriteHelper.apply_item_icon(tr, out_id)
		cell.add_child(tr)

		# Exact APK CellCraft/Text (item name centered at bottom of every single card!)
		var nm_lbl := Label.new()
		nm_lbl.text = str(r.get("name", out_id))
		nm_lbl.anchor_left = 0.0; nm_lbl.anchor_right = 1.0
		nm_lbl.anchor_top = 1.0; nm_lbl.anchor_bottom = 1.0
		nm_lbl.offset_left = 6; nm_lbl.offset_right = -6
		nm_lbl.offset_top = -42; nm_lbl.offset_bottom = -4
		nm_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		nm_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		nm_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
		nm_lbl.clip_text = true
		nm_lbl.add_theme_font_size_override("font_size", 13)
		# Exact APK ResearchItemContainer colors: DefaultTextColor (0.80,0.792,0.769,1.0) vs LockedTextColor (a=0.478)
		nm_lbl.add_theme_color_override("font_color", Color(0.86, 0.85, 0.82, 1.0) if (unlocked or is_sel) else Color(0.80, 0.792, 0.769, 0.56 if can_learn else 0.44))
		if UiSpriteHelper.font_regular() != null:
			nm_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
		nm_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		cell.add_child(nm_lbl)

		# Subtle top corner badge ONLY when locked or learnable (matching LDoE clean readability)
		if not unlocked:
			var top_row := HBoxContainer.new()
			top_row.anchor_left = 0.0; top_row.anchor_right = 1.0
			top_row.anchor_top = 0.0; top_row.anchor_bottom = 0.0
			top_row.offset_left = 7; top_row.offset_right = -7
			top_row.offset_top = 5; top_row.offset_bottom = 22
			top_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
			cell.add_child(top_row)

			var lck := TextureRect.new()
			lck.custom_minimum_size = Vector2(12, 14)
			lck.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			lck.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if UiSpriteHelper.apply_sprite(lck, "Icon_Lock_Small"):
				lck.modulate = Color(0.96, 0.78, 0.30, 0.90) if can_learn else Color(0.88, 0.88, 0.86, 0.42)
				top_row.add_child(lck)
			else:
				lck.queue_free()

			var sp := Control.new()
			sp.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			sp.mouse_filter = Control.MOUSE_FILTER_IGNORE
			top_row.add_child(sp)

			var tag := Label.new()
			tag.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
			tag.add_theme_font_size_override("font_size", 12)
			tag.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.85))
			tag.add_theme_constant_override("shadow_offset_x", 1)
			tag.add_theme_constant_override("shadow_offset_y", 1)
			tag.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if lvl_blocked:
				tag.text = "Ур. %d" % req_lvl
				tag.add_theme_color_override("font_color", Color(0.96, 0.46, 0.40, 0.95))
			else:
				tag.text = "%d оч." % int(r.get("bp_cost", 1))
				tag.add_theme_color_override("font_color", Color(0.98, 0.82, 0.34, 0.96))
			if UiSpriteHelper.font_bold() != null:
				tag.add_theme_font_override("font", UiSpriteHelper.font_bold())
			top_row.add_child(tag)

		var rec_copy := r
		cell.pressed.connect(func() -> void:
			_selected_recipe = rec_copy
			_craft_count = 1
			_rebuild_recipe_grid()
			_refresh_selected()
		)
		_recipe_grid.add_child(cell)

	if not sel_still_visible and not first_visible.is_empty():
		_selected_recipe = first_visible
		_craft_count = 1


func _populate_parameters_panel(out_id: String) -> void:
	if _params_row == null:
		return
	for ch in _params_row.get_children():
		_params_row.remove_child(ch)
		ch.queue_free()
	var def := ConfigDB.get_item(out_id)
	if def.is_empty():
		return
	var stats: Array[Array] = []
	var dmg := float(def.get("damage", 0.0))
	var cd := float(def.get("cooldown", 0.0))
	var arm := float(def.get("armor", 0.0))
	var dur := int(def.get("durability", 0))
	var slots := int(def.get("bonus_slots", 0))
	var heal := int(def.get("heal_amount", 0))
	var cold_r := float(def.get("cold_resist", 0.0))
	var rad_r := float(def.get("rad_resist", 0.0))

	if dmg > 0.0:
		stats.append(["Icon_Attack", str(int(round(dmg)))])
	if dmg > 0.0 and cd > 0.05:
		stats.append(["Icon_speed", "%.1f" % (1.0 / cd)])
	if arm > 0.0:
		stats.append(["Icon_strength", str(int(round(arm)))])
	if slots > 0:
		stats.append(["Icon_Backpack", "+%d" % slots])
	if heal > 0:
		stats.append(["Icon_Heal", "+%d" % heal])
	if cold_r > 0.0:
		stats.append(["Icon_Cold_Resist", "+%d%%" % int(round(cold_r * 100.0))])
	if rad_r > 0.0:
		stats.append(["Icon_strength", "РАД -%d%%" % int(round(rad_r * 100.0))])
	if dur > 0 and stats.size() < 3:
		stats.append(["Icon_Durability", str(dur)])

	for st in stats:
		var item_hb := HBoxContainer.new()
		item_hb.add_theme_constant_override("separation", 4)
		var ic := TextureRect.new()
		ic.custom_minimum_size = Vector2(20, 20)
		ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		if UiSpriteHelper.apply_sprite(ic, str(st[0])):
			ic.modulate = Color(0.80, 0.79, 0.77)
			item_hb.add_child(ic)
		else:
			ic.queue_free()
		var val := Label.new()
		val.text = str(st[1])
		val.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		val.add_theme_font_size_override("font_size", 17)
		val.add_theme_color_override("font_color", Color(0.96, 0.95, 0.92))
		if UiSpriteHelper.font_bold() != null:
			val.add_theme_font_override("font", UiSpriteHelper.font_bold())
		item_hb.add_child(val)
		_params_row.add_child(item_hb)


func _refresh_selected() -> void:
	if _selected_recipe.is_empty():
		return
	var out_id := str(_selected_recipe.get("output_item_id", _selected_recipe.get("id", "")))
	if _title_lbl != null:
		_title_lbl.text = str(_selected_recipe.get("name", out_id))
	if _desc_lbl != null:
		_desc_lbl.text = str(_selected_recipe.get("description", ""))
	if _bp_icon != null:
		UiSpriteHelper.apply_item_icon(_bp_icon, out_id)
	_populate_parameters_panel(out_id)

	var unlocked := CraftingSystem.is_unlocked(_selected_recipe)
	var max_craft := _compute_max_craftable(_selected_recipe)
	var slider_hi := maxi(1, max_craft)
	if not unlocked:
		_craft_count = 1
	else:
		_craft_count = clampi(_craft_count, 1, slider_hi)

	var ings: Array = _selected_recipe.get("ingredients", []) as Array
	for idx in range(_ing_slots.size()):
		var host := _ing_slots[idx]
		for ch in host.get_children():
			host.remove_child(ch)
			ch.queue_free()
		if idx < ings.size():
			host.visible = true
			var ing := ings[idx] as Dictionary
			var iid := str(ing.get("item_id", ""))
			var need := int(ing.get("count", 1)) * _craft_count
			var have := player.inventory.count_item(iid) if player != null else 0

			# Real 9-slice CellFrame around each active ingredient slot!
			var frame := UiSpriteHelper.make_nine_patch("CellFrame", Color(0.92, 0.96, 0.94, 0.92) if have >= need else Color(1.0, 0.45, 0.40, 0.90))
			frame.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			host.add_child(frame)

			var tr := TextureRect.new()
			tr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			tr.offset_left = 8; tr.offset_top = 6; tr.offset_right = -8; tr.offset_bottom = -22
			tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
			UiSpriteHelper.apply_item_icon(tr, iid)
			host.add_child(tr)

			# Exact APK DescriptionResourceCost colors: #F5F3EB when sufficient, #FF6666 when short!
			var l := Label.new()
			l.text = "%d/%d" % [have, need]
			l.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			l.offset_left = 4; l.offset_right = -6; l.offset_bottom = -3
			l.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
			l.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
			l.add_theme_font_size_override("font_size", 15)
			l.add_theme_color_override("font_color", Color(0.961, 0.953, 0.922) if have >= need else Color(1.0, 0.40, 0.40))
			l.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.88))
			l.add_theme_constant_override("shadow_offset_x", 1)
			l.add_theme_constant_override("shadow_offset_y", 1)
			if UiSpriteHelper.font_bold() != null:
				l.add_theme_font_override("font", UiSpriteHelper.font_bold())
			l.mouse_filter = Control.MOUSE_FILTER_IGNORE
			host.add_child(l)
		else:
			host.visible = false

	var req_lvl := int(_selected_recipe.get("required_level", 1))
	var cost_bp := int(_selected_recipe.get("bp_cost", 1))

	if unlocked:
		_slider_panel.visible = true
		_msg_panel.visible = false
		_action_btn.visible = true
		_syncing_slider = true
		_count_slider.max_value = slider_hi
		_count_slider.value = _craft_count
		_count_slider.editable = slider_hi > 1
		_syncing_slider = false
		_btn_minus.disabled = _craft_count <= 1
		_btn_plus.disabled = _craft_count >= slider_hi
		_slider_val_lbl.text = "%d/%d" % [_craft_count, max_craft]
		var can := max_craft >= 1
		_action_btn.disabled = not can
		_set_action_button_visual(
			"ButtonOrange",
			Color(1.0, 1.0, 1.0, 0.92) if can else Color(0.50, 0.50, 0.50, 0.45),
			Color(0.32, 0.24, 0.08, 0.88) if can else Color(0.16, 0.16, 0.16, 0.65),
			Color(0.92, 0.64, 0.08, 0.95) if can else Color(0.36, 0.36, 0.36, 0.60)
		)
		_action_lbl.text = ("СОЗДАТЬ (x%d)" % _craft_count) if _craft_count > 1 else AssetRegistry.tr_i2("ui_craft_craft_button", "Создать").to_upper()
		_action_lbl.add_theme_color_override("font_color", Color(0.98, 0.78, 0.22) if can else Color(0.65, 0.64, 0.60))
	elif WorldState.player_level < req_lvl:
		_slider_panel.visible = false
		_action_btn.visible = false
		_msg_panel.visible = true
		_msg_lbl.text = "%d УРОВЕНЬ" % req_lvl
	else:
		_slider_panel.visible = false
		_msg_panel.visible = false
		_action_btn.visible = true
		var can_l := CraftingSystem.can_unlock(_selected_recipe)
		_action_btn.disabled = not can_l
		_set_action_button_visual(
			"ButtonBlue",
			Color(1.0, 1.0, 1.0, 0.92) if can_l else Color(0.50, 0.50, 0.50, 0.45),
			Color(0.08, 0.28, 0.28, 0.88) if can_l else Color(0.16, 0.16, 0.16, 0.65),
			Color(0.16, 0.78, 0.76, 0.95) if can_l else Color(0.36, 0.36, 0.36, 0.60)
		)
		_action_lbl.text = "%s (%d ОЧ.)" % [AssetRegistry.tr_i2("ui_craft_learn_button", "Изучить").to_upper(), cost_bp]
		_action_lbl.add_theme_color_override("font_color", Color(0.24, 0.94, 0.90) if can_l else Color(0.65, 0.64, 0.60))


func _show_craft_notice(msg: String) -> void:
	if _notice_lbl == null:
		return
	_notice_lbl.text = msg
	_notice_lbl.visible = true
	_notice_lbl.modulate.a = 1.0
	if _notice_tween != null and _notice_tween.is_valid():
		_notice_tween.kill()
	_notice_tween = create_tween()
	_notice_tween.tween_interval(2.2)
	_notice_tween.tween_property(_notice_lbl, "modulate:a", 0.0, 0.4)
	_notice_tween.tween_callback(func() -> void: _notice_lbl.visible = false)


func _on_craft_pressed() -> void:
	if player == null or _selected_recipe.is_empty():
		return
	if not CraftingSystem.is_unlocked(_selected_recipe):
		if not WorldState.unlock_recipe(_selected_recipe):
			_show_craft_notice("Недостаточно очков чертежей!")
	else:
		var made := CraftingSystem.craft_recipe(_selected_recipe, player.inventory, _craft_count)
		if made <= 0:
			_show_craft_notice(AssetRegistry.tr_i2("ui_notify_inventory_is_full", "Ваш инвентарь полон"))
	_rebuild_recipe_grid()
	_refresh_selected()


func _matches_filter(out_id: String, def: Dictionary, rec: Dictionary = {}) -> bool:
	if _cat_filter == "all":
		return true
	var cat := str(def.get("category", def.get("type", "")))
	var acats: Array = rec.get("apk_categories", []) as Array
	match _cat_filter:
		"tool":
			if "tools" in acats:
				return true
			return out_id in ["hatchet", "pickaxe", "iron_hatchet", "iron_pickaxe", "bandage", "medkit", "basic_backpack", "military_backpack", "tactical_backpack", "torch"] or cat in ["consumable", "tool"]
		"weapon":
			if "weapons" in acats:
				return true
			return cat == "weapon" or float(def.get("damage", 0)) > 0
		"armor":
			if "armor" in acats:
				return true
			return cat in ["armor", "backpack"] or float(def.get("armor", 0)) > 0
		"base":
			if "workbenches" in acats or "buildings" in acats or "special" in acats:
				return true
			return cat in ["furniture", "workbench", "resource"]
	return true
