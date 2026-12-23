class_name CraftDialogView
extends Control
## 1-to-1 LDOE Craft Dialog bound directly to APK d3749948bc8f29f7ceaaf623df4d1b72/CraftDialogNew.

signal closed()

const PREFAB_KEY: String = "d3749948bc8f29f7ceaaf623df4d1b72/CraftDialogNew"

var player: PlayerController = null
var _apk_root: Control = null
var _recipe_grid: GridContainer = null
var _title_lbl: Label = null
var _desc_lbl: Label = null
var _bp_icon: TextureRect = null
var _craft_btn: BaseButton = null
var _ing_slots: Array[Control] = []
var _selected_recipe: Dictionary = {}
var _craft_count: int = 1
var _count_lbl: Label = null
var _cat_filter: String = "all"
var _cat_btns: Dictionary = {}
var _slider_count_lbl: Label = null
var _bp_pts_lbl: Label = null


func _ready() -> void:
	name = "CraftDialogView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false
	_apk_root = UnityUiBuilder.build_prefab(PREFAB_KEY)
	if _apk_root != null:
		UnityUiBuilder.activate_dialog(_apk_root)
		add_child(_apk_root)
		_wire_apk()


func open_for(p: PlayerController) -> void:
	player = p
	_craft_count = 1
	visible = true
	InputHub.set_gameplay_blocked(true)
	if _selected_recipe.is_empty() and not ConfigDB.recipes.is_empty():
		_selected_recipe = ConfigDB.recipes[0]
	_rebuild_recipe_grid()
	_refresh_selected()


func close_dialog() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	closed.emit()


func _wire_apk() -> void:
	var close_ctrl := _find_node(_apk_root, "ButtonClose")
	if close_ctrl != null:
		var cbg := ColorRect.new()
		cbg.name = "CloseStripBg"
		cbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		cbg.color = Color(0.08, 0.11, 0.11, 0.78)
		cbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		close_ctrl.add_child(cbg)
		close_ctrl.move_child(cbg, 0)
	var cb := UnityUiBuilder.get_button(close_ctrl)
	if cb != null:
		cb.pressed.connect(close_dialog)
	var buy_b := _find_node(_apk_root, "ButtonBuy")
	if buy_b != null:
		buy_b.visible = false
	var blk := _find_node(_apk_root, "BlockedBackground")
	if blk != null:
		blk.visible = false
	var msg_l := _find_node(_apk_root, "MessageLvlRequired")
	if msg_l != null:
		msg_l.visible = false
	var lcb := _find_node(_apk_root, "LabelCountBuild")
	if lcb != null:
		lcb.visible = false
	var pbar := _find_node(_apk_root, "ProgressBar")
	if pbar != null:
		pbar.visible = false

	_title_lbl = _find_node(_apk_root, "Title") as Label
	_desc_lbl = _find_node(_apk_root, "LabelDescription") as Label
	# Show live Blueprint Points badge top-center of Craft dialog (matching LDoE PointsCounter)
	_bp_pts_lbl = Label.new()
	_bp_pts_lbl.text = "Очки чертежей: 15"
	_bp_pts_lbl.anchor_left = 0.04; _bp_pts_lbl.anchor_right = 0.54
	_bp_pts_lbl.anchor_top = 0.0; _bp_pts_lbl.anchor_bottom = 0.0
	_bp_pts_lbl.offset_top = 26; _bp_pts_lbl.offset_bottom = 52
	_bp_pts_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	_bp_pts_lbl.add_theme_font_size_override("font_size", 17)
	_bp_pts_lbl.add_theme_color_override("font_color", Color(0.45, 0.94, 0.86))
	if UiSpriteHelper.font_bold() != null:
		_bp_pts_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_apk_root.add_child(_bp_pts_lbl)
	var bp := _find_node(_apk_root, "BluePrint")
	if bp != null:
		# Hide APK placeholder BluePrint/Icon so default hammer badge never peeks behind our item icon!
		var existing_ic := _find_node(bp, "Icon")
		if existing_ic != null:
			existing_ic.visible = false
		_bp_icon = TextureRect.new()
		_bp_icon.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		_bp_icon.offset_left = 10; _bp_icon.offset_top = 10; _bp_icon.offset_right = -10; _bp_icon.offset_bottom = -10
		_bp_icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
		bp.add_child(_bp_icon)

	# Replace crowded APK PanelCountCraft with clean centered "Количество: N" label above SliderCount
	var pcc := _find_node(_apk_root, "PanelCountCraft")
	if pcc != null:
		pcc.visible = false
	var psb := _find_node(_apk_root, "PanelSliderButton")
	if psb != null:
		_slider_count_lbl = Label.new()
		_slider_count_lbl.text = "Количество: 1"
		_slider_count_lbl.anchor_left = 0.0; _slider_count_lbl.anchor_right = 1.0
		_slider_count_lbl.offset_top = -30; _slider_count_lbl.offset_bottom = -8
		_slider_count_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		_slider_count_lbl.add_theme_font_size_override("font_size", 15)
		_slider_count_lbl.add_theme_color_override("font_color", Color(0.86, 0.90, 0.86))
		if UiSpriteHelper.font_bold() != null:
			_slider_count_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		psb.add_child(_slider_count_lbl)
	var bpanel := _find_node(_apk_root, "ButtonsPanel")
	if bpanel != null:
		bpanel.offset_top += 20.0
		bpanel.offset_bottom += 20.0

	# Align APK RecipesPanel flush-left under TitlePanel & fix ScrollView/Viewport/HeaderBg internal offsets!
	var rp := _find_node(_apk_root, "RecipesPanel")
	if rp != null:
		rp.anchor_left = 0.035; rp.anchor_right = 0.505
		rp.anchor_top = 0.12; rp.anchor_bottom = 0.94
		rp.offset_left = 0; rp.offset_right = 0; rp.offset_top = 0; rp.offset_bottom = 0
	var sv := _find_node(_apk_root, "Scroll View")
	if sv != null:
		sv.anchor_left = 0.0; sv.anchor_right = 1.0
		sv.anchor_top = 0.0; sv.anchor_bottom = 1.0
		sv.offset_left = 0; sv.offset_right = 0; sv.offset_top = 0; sv.offset_bottom = 0
	var dp := _find_node(_apk_root, "DescriptionPanel")
	if dp != null:
		dp.anchor_left = 0.57; dp.anchor_right = 0.905
		dp.anchor_top = 0.12; dp.anchor_bottom = 0.94
		dp.offset_left = 0; dp.offset_right = 0; dp.offset_top = 0; dp.offset_bottom = 0
	if _title_lbl != null:
		_title_lbl.anchor_left = 0.05; _title_lbl.anchor_right = 0.95
		_title_lbl.anchor_top = 0.0; _title_lbl.anchor_bottom = 0.0
		_title_lbl.offset_left = 0; _title_lbl.offset_right = 0; _title_lbl.offset_top = 6; _title_lbl.offset_bottom = 36
		_title_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		_title_lbl.add_theme_font_size_override("font_size", 22)
		if UiSpriteHelper.font_bold() != null:
			_title_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	if bp != null:
		bp.anchor_left = 0.5; bp.anchor_right = 0.5
		bp.anchor_top = 0.0; bp.anchor_bottom = 0.0
		bp.offset_left = -56; bp.offset_right = 56; bp.offset_top = 42; bp.offset_bottom = 154

	# Mount clean ScrollContainer + 5-column recipe grid inside APK RecipesPanel/Viewport
	var vp := _find_node(_apk_root, "Viewport")
	if vp != null:
		vp.anchor_left = 0.0; vp.anchor_right = 1.0; vp.anchor_top = 0.0; vp.anchor_bottom = 1.0
		vp.offset_left = 0; vp.offset_right = 0; vp.offset_top = 0; vp.offset_bottom = 0
		var sc := ScrollContainer.new()
		sc.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		sc.offset_left = 8; sc.offset_top = 8; sc.offset_right = -8; sc.offset_bottom = -52
		sc.clip_contents = true
		vp.add_child(sc)
		_recipe_grid = GridContainer.new()
		_recipe_grid.columns = 5
		_recipe_grid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		_recipe_grid.add_theme_constant_override("h_separation", 8)
		_recipe_grid.add_theme_constant_override("v_separation", 6)
		sc.add_child(_recipe_grid)

		# Category tabs with official APK icons along bottom of RecipesPanel (clean centered 20x20 icons, zero clipping!)
		var tabs := HBoxContainer.new()
		tabs.anchor_left = 0.0; tabs.anchor_right = 1.0; tabs.anchor_top = 1.0; tabs.anchor_bottom = 1.0
		tabs.offset_left = 8; tabs.offset_right = -8; tabs.offset_top = -44; tabs.offset_bottom = -4
		tabs.add_theme_constant_override("separation", 6)
		vp.add_child(tabs)
		for pair in [
			["all", "Все", "Icon_Craft_All"],
			["tool", "Инструм.", "Icon_Craft_Tools"],
			["weapon", "Оружие", "Icon_Craft_Wpn"],
			["armor", "Одежда", "Icon_Craft_Clothes"],
			["base", "База", "Icon_Craft_Furniture"],
		]:
			var tb := Button.new()
			tb.text = ""
			tb.clip_contents = true
			tb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			tb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.18, 0.22, 0.21, 0.92), Color(0.32, 0.42, 0.40, 0.9), 1, 4))
			var hb := HBoxContainer.new()
			hb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			hb.offset_left = 6; hb.offset_right = -6; hb.offset_top = 2; hb.offset_bottom = -2
			hb.alignment = BoxContainer.ALIGNMENT_CENTER
			hb.add_theme_constant_override("separation", 5)
			hb.mouse_filter = Control.MOUSE_FILTER_IGNORE
			tb.add_child(hb)
			var tic := TextureRect.new()
			tic.custom_minimum_size = Vector2(20, 20)
			tic.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
			tic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			tic.mouse_filter = Control.MOUSE_FILTER_IGNORE
			UiSpriteHelper.apply_sprite(tic, pair[2])
			hb.add_child(tic)
			var tlbl := Label.new()
			tlbl.text = pair[1]
			tlbl.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			tlbl.add_theme_font_size_override("font_size", 12)
			tlbl.add_theme_color_override("font_color", Color(0.92, 0.95, 0.92))
			tlbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			hb.add_child(tlbl)
			var fk: String = pair[0]
			_cat_btns[fk] = tb
			tb.pressed.connect(func() -> void:
				_cat_filter = fk
				_rebuild_recipe_grid()
			)
			tabs.add_child(tb)

	for rc_nm in ["ResourceCost", "ResourceCost (1)", "ResourceCost (2)", "ResourceCost (3)", "ResourceCost (4)", "ResourceCost (5)"]:
		var rc := _find_node(_apk_root, rc_nm)
		if rc != null:
			_ing_slots.append(rc)
	for grp_nm in ["EmptyCells", "Resources", "RecipeHighlightContainer"]:
		var gnode := _find_node(_apk_root, grp_nm)
		if gnode != null:
			gnode.offset_top -= 22.0
			gnode.offset_bottom -= 22.0

	var bp_plus := UnityUiBuilder.get_button(_find_node(_apk_root, "ButtonPlus"))
	if bp_plus != null:
		bp_plus.pressed.connect(func() -> void:
			_craft_count = mini(20, _craft_count + 1) # Exact MaxCraftCountAtOnce = 20 (RVA 0x5217C90)
			_refresh_selected()
		)
	var bp_minus := UnityUiBuilder.get_button(_find_node(_apk_root, "ButtonMinus"))
	if bp_minus != null:
		bp_minus.pressed.connect(func() -> void:
			_craft_count = maxi(1, _craft_count - 1)
			_refresh_selected()
		)

	var craft_ctrl := _find_node(_apk_root, "ButtonCraft")
	_craft_btn = UnityUiBuilder.get_button(craft_ctrl)
	if craft_ctrl != null:
		_count_lbl = Label.new()
		_count_lbl.text = "СОЗДАТЬ"
		_count_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		_count_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		_count_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		_count_lbl.add_theme_font_size_override("font_size", 19)
		_count_lbl.add_theme_color_override("font_color", Color.WHITE)
		_count_lbl.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.8))
		_count_lbl.add_theme_constant_override("outline_size", 3)
		if UiSpriteHelper.font_bold() != null:
			_count_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		_count_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		craft_ctrl.add_child(_count_lbl)
	if _craft_btn != null:
		_craft_btn.pressed.connect(_on_craft_pressed)


func _rebuild_recipe_grid() -> void:
	if _recipe_grid == null:
		return
	for fk in _cat_btns.keys():
		var tb := _cat_btns[fk] as Button
		var active := (str(fk) == _cat_filter)
		tb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.11, 0.45, 0.44, 0.96) if active else Color(0.18, 0.22, 0.21, 0.92),
			Color(0.28, 0.88, 0.80, 1.0) if active else Color(0.32, 0.42, 0.40, 0.9), 2 if active else 1, 4))
	for ch in _recipe_grid.get_children():
		ch.queue_free()
	if _bp_pts_lbl != null:
		_bp_pts_lbl.text = "Ур. %d  |  Очки чертежей: %d" % [WorldState.player_level, WorldState.blueprint_points]
	var sel_id := str(_selected_recipe.get("id", ""))
	for r in ConfigDB.recipes:
		var out_id := str(r.get("output_item_id", r.get("id", "")))
		var def := ConfigDB.get_item(out_id)
		if not _matches_filter(out_id, def):
			continue
		var unlocked := CraftingSystem.is_unlocked(r)
		var can := player != null and CraftingSystem.can_craft(r, player.inventory)
		var btn := Button.new()
		btn.custom_minimum_size = Vector2(96, 80)
		btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		var is_sel := (str(r.get("id", "")) == sel_id)
		var bg_c := Color(0.14, 0.16, 0.15, 0.94) if unlocked else Color(0.10, 0.12, 0.14, 0.92)
		var border := Color(0.28, 0.88, 0.72) if is_sel else (Color(0.42, 0.72, 0.45) if can else (Color(0.76, 0.56, 0.22) if not unlocked else Color(0.28, 0.30, 0.30)))
		btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg_c, border, 2 if is_sel else 1, 4))
		var tr := TextureRect.new()
		tr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		tr.offset_left = 6; tr.offset_top = 6; tr.offset_right = -6; tr.offset_bottom = -6
		tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
		tr.modulate = Color.WHITE if unlocked else Color(0.55, 0.60, 0.65, 0.80)
		UiSpriteHelper.apply_item_icon(tr, out_id)
		btn.add_child(tr)
		if not unlocked:
			var req_lvl := int(r.get("required_level", 1))
			var can_learn := WorldState.player_level >= req_lvl
			var pill := PanelContainer.new()
			pill.anchor_left = 1.0; pill.anchor_right = 1.0
			pill.anchor_top = 1.0; pill.anchor_bottom = 1.0
			pill.offset_left = -46; pill.offset_right = -3
			pill.offset_top = -19; pill.offset_bottom = -3
			pill.mouse_filter = Control.MOUSE_FILTER_IGNORE
			pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.05, 0.07, 0.08, 0.88), Color(0.86, 0.66, 0.24, 0.75) if can_learn else Color(0.85, 0.26, 0.22, 0.75), 1, 2))
			var lock_lbl := Label.new()
			lock_lbl.text = "Изуч." if can_learn else ("Ур.%d" % req_lvl)
			lock_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			lock_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			lock_lbl.add_theme_font_size_override("font_size", 10)
			lock_lbl.add_theme_color_override("font_color", Color(0.98, 0.82, 0.36) if can_learn else Color(0.98, 0.42, 0.36))
			lock_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			pill.add_child(lock_lbl)
			btn.add_child(pill)
		var rec_copy := r
		btn.pressed.connect(func() -> void:
			_selected_recipe = rec_copy
			_craft_count = 1
			_rebuild_recipe_grid()
			_refresh_selected()
		)
		_recipe_grid.add_child(btn)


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

	var ings: Array = _selected_recipe.get("ingredients", []) as Array
	for idx in range(_ing_slots.size()):
		var host := _ing_slots[idx]
		for ch in host.get_children():
			ch.queue_free()
		if idx < ings.size():
			host.visible = true
			var ing := ings[idx] as Dictionary
			var iid := str(ing.get("item_id", ""))
			var need := int(ing.get("count", 1)) * _craft_count
			var have := player.inventory.count_item(iid) if player != null else 0
			var tr := TextureRect.new()
			tr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			tr.offset_left = 6; tr.offset_top = 4; tr.offset_right = -6; tr.offset_bottom = -20
			tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
			UiSpriteHelper.apply_item_icon(tr, iid)
			host.add_child(tr)
			var l := Label.new()
			l.text = "%d/%d" % [have, need]
			l.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			l.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
			l.add_theme_font_size_override("font_size", 14)
			l.add_theme_color_override("font_color", Color(0.55, 0.96, 0.58) if have >= need else Color(0.98, 0.36, 0.32))
			l.mouse_filter = Control.MOUSE_FILTER_IGNORE
			host.add_child(l)
		else:
			host.visible = false

	var unlocked := CraftingSystem.is_unlocked(_selected_recipe)
	var ok := false
	if unlocked:
		ok = player != null and CraftingSystem.can_craft(_selected_recipe, player.inventory)
	else:
		ok = CraftingSystem.can_unlock(_selected_recipe)
	if _craft_btn != null:
		_craft_btn.disabled = not ok
	if _slider_count_lbl != null:
		if unlocked:
			_slider_count_lbl.text = "Количество: %d" % _craft_count
		else:
			var req_l := int(_selected_recipe.get("required_level", 1))
			var cost_bp := int(_selected_recipe.get("bp_cost", 1))
			_slider_count_lbl.text = "Нужен Ур. %d  |  Стоимость: %d очк." % [req_l, cost_bp]
	if _count_lbl != null:
		if unlocked:
			_count_lbl.text = "СОЗДАТЬ (x%d)" % _craft_count if _craft_count > 1 else "СОЗДАТЬ"
		else:
			var req_l2 := int(_selected_recipe.get("required_level", 1))
			if WorldState.player_level < req_l2:
				_count_lbl.text = "НУЖЕН УР. %d" % req_l2
			else:
				_count_lbl.text = "ИЗУЧИТЬ (%d ОЧК.)" % int(_selected_recipe.get("bp_cost", 1))


func _on_craft_pressed() -> void:
	if player == null or _selected_recipe.is_empty():
		return
	if not CraftingSystem.is_unlocked(_selected_recipe):
		WorldState.unlock_recipe(_selected_recipe)
	else:
		CraftingSystem.craft_recipe(_selected_recipe, player.inventory, _craft_count)
	_rebuild_recipe_grid()
	_refresh_selected()


func _matches_filter(out_id: String, def: Dictionary) -> bool:
	if _cat_filter == "all":
		return true
	var cat := str(def.get("category", def.get("type", "")))
	match _cat_filter:
		"tool": return out_id in ["hatchet", "pickaxe", "iron_hatchet", "iron_pickaxe", "bandage", "basic_backpack", "military_backpack"]
		"weapon": return cat == "weapon" or float(def.get("damage", 0)) > 0
		"armor": return cat == "armor" or float(def.get("armor", 0)) > 0
		"base": return cat in ["furniture", "workbench", "resource"]
	return true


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
