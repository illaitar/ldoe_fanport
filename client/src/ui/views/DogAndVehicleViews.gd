class_name DogAndVehicleViews
extends CanvasLayer
## 1-to-1 LDoE Dog Kennel (real APK 679e66c280c88e24dc1bbc14942f6315/DogsBreedingDialog)
## and ATV / Motorboat Assembly & Refuel (real APK 32264a37d45d25d4ff35a1a6a5d81297/CollectionPanel).

const KennelSys = preload("res://src/gameplay/DogKennelSystem.gd")
const VehicleSys = preload("res://src/gameplay/EndgameVehiclesSystem.gd")

const DOGS_BREEDING_PREFAB: String = "679e66c280c88e24dc1bbc14942f6315/DogsBreedingDialog"
const COLLECTION_PREFAB: String = "32264a37d45d25d4ff35a1a6a5d81297/CollectionPanel"

signal panel_closed(panel_name: String)

var _active_panel: String = ""
var _kennel: KennelSys = null
var _vehicles: VehicleSys = null
var _active_inv: InventoryComp = null

var _breed_pick_a: String = "" # Selected Male dog id
var _breed_pick_b: String = "" # Selected Female dog id

# Dog Kennel (APK DogsBreedingDialog)
var _dog_root: Control = null
var _dog_built: UnityUiBuilder.BuiltUi = null
var _dog_feed_lbl: Label = null
var _dog_feed_fill: ColorRect = null
var _dog_feed_btns_row: HBoxContainer = null
var _dog_bonus_lbl: Label = null
var _dog_male_list: VBoxContainer = null
var _dog_female_list: VBoxContainer = null
var _dog_male_preview_box: VBoxContainer = null
var _dog_female_preview_box: VBoxContainer = null
var _dog_breed_lbl: Label = null
var _dog_breed_btn: BaseButton = null
var _dog_breed_btn_ctrl: Control = null
var _dog_breed_btn_lbl: Label = null

# ATV & Motorboat (APK CollectionPanel)
var _veh_root: Control = null
var _veh_coll_built: UnityUiBuilder.BuiltUi = null
var _veh_id: String = "atv"
var _veh_inv_grid: GridContainer = null
var _veh_title_lbl: Label = null
var _veh_icon_rect: TextureRect = null
var _veh_bp_rect: TextureRect = null
var _veh_prog_lbl: Label = null
var _veh_prog_fill: ColorRect = null
var _veh_parts_grid: GridContainer = null
var _veh_fuel_lbl: Label = null
var _veh_fuel_fill: ColorRect = null
var _veh_refuel_btn: Button = null
var _veh_fill_all_btn: BaseButton = null
var _veh_fill_all_ctrl: Control = null
var _veh_unlocks_lbl: Label = null


func _ready() -> void:
	name = "DogAndVehicleViews"
	layer = 26
	_build_dog_kennel_panel()
	_build_vehicle_panel()


func is_any_open() -> bool:
	return not _active_panel.is_empty()


func get_active_panel() -> String:
	return _active_panel


func close_all() -> void:
	var prev := _active_panel
	_active_panel = ""
	if _dog_root != null:
		_dog_root.visible = false
	if _veh_root != null:
		_veh_root.visible = false
	InputHub.set_gameplay_blocked(false)
	if not prev.is_empty():
		panel_closed.emit(prev)


func _open_panel(panel_name: String, ctrl: Control) -> void:
	if _dog_root != null:
		_dog_root.visible = false
	if _veh_root != null:
		_veh_root.visible = false
	_active_panel = panel_name
	if ctrl != null:
		ctrl.visible = true
	InputHub.set_gameplay_blocked(true)


func _make_header(icon_sprite: String, title_text: String) -> HBoxContainer:
	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(30, 30)
	ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(ic, icon_sprite)
	hdr.add_child(ic)
	var bg := PanelContainer.new()
	bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.92), Color(0.24, 0.66, 0.64, 0.80), 1, 0))
	hdr.add_child(bg)
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 12); mg.add_theme_constant_override("margin_right", 12)
	mg.add_theme_constant_override("margin_top", 5); mg.add_theme_constant_override("margin_bottom", 5)
	bg.add_child(mg)
	var lbl := Label.new()
	lbl.text = title_text.to_upper()
	lbl.add_theme_font_size_override("font_size", 20)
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
	b.add_theme_font_size_override("font_size", 13)
	b.add_theme_color_override("font_color", Color(0.94, 0.97, 0.95))
	b.add_theme_color_override("font_disabled_color", Color(0.72, 0.78, 0.76, 0.92))
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b


# ==============================================================================
# PANEL A: 1-TO-1 REAL APK DogsBreedingDialog (DOG KENNEL, FEEDER & BREEDING)
# ==============================================================================
func _build_dog_kennel_panel() -> void:
	_dog_built = UnityUiBuilder.build_from_pack(
		DOGS_BREEDING_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _dog_built != null and _dog_built.root != null:
		_dog_root = _dog_built.root
		_dog_root.name = "DogKennelDialog"
		_dog_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		UnityUiBuilder.activate_dialog(_dog_root)
		add_child(_dog_root)

		var r_n := _dog_built.find_first("Root")
		if r_n != null:
			r_n.visible = true
			r_n.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		var bg_n := _dog_built.find_first("Background")
		if bg_n != null:
			bg_n.visible = true
			bg_n.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		for hide_nm in ["Border", "ButtonClose"]:
			var hn := _dog_built.find_first(hide_nm)
			if hn != null:
				hn.visible = false
	else:
		_dog_root = Control.new()
		_dog_root.name = "DogKennelDialog"
		_dog_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		add_child(_dog_root)
		_dog_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_dog_root.visible = false

	# Top Bar: Kennel Title + Feeder Gauge + Feed Buttons + Active Trait Summary
	var top_bar := PanelContainer.new()
	top_bar.anchor_left = 0.025; top_bar.anchor_right = 0.912
	top_bar.anchor_top = 0.022; top_bar.anchor_bottom = 0.022
	top_bar.offset_bottom = 86.0
	top_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.12, 0.11, 0.90), Color(0.26, 0.50, 0.46, 0.84), 1, 2))
	_dog_root.add_child(top_bar)

	var tmg := MarginContainer.new()
	tmg.add_theme_constant_override("margin_left", 12); tmg.add_theme_constant_override("margin_right", 12)
	tmg.add_theme_constant_override("margin_top", 7); tmg.add_theme_constant_override("margin_bottom", 7)
	top_bar.add_child(tmg)

	var tvb := VBoxContainer.new()
	tvb.add_theme_constant_override("separation", 5)
	tmg.add_child(tvb)

	var top_row := HBoxContainer.new()
	top_row.add_theme_constant_override("separation", 12)
	tvb.add_child(top_row)

	var k_ic := TextureRect.new()
	k_ic.custom_minimum_size = Vector2(30, 30)
	k_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	if not UiSpriteHelper.apply_sprite(k_ic, "Icon_DogFood"):
		UiSpriteHelper.apply_sprite(k_ic, "dog_enclosure")
	top_row.add_child(k_ic)

	var feed_col := VBoxContainer.new()
	feed_col.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	feed_col.add_theme_constant_override("separation", 4)
	top_row.add_child(feed_col)

	_dog_feed_lbl = Label.new()
	_dog_feed_lbl.add_theme_font_size_override("font_size", 15)
	_dog_feed_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_dog_feed_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	feed_col.add_child(_dog_feed_lbl)

	var fbg := ColorRect.new()
	fbg.custom_minimum_size = Vector2(0, 10)
	fbg.color = Color(0.06, 0.08, 0.08, 0.95)
	feed_col.add_child(fbg)
	_dog_feed_fill = ColorRect.new()
	_dog_feed_fill.anchor_left = 0.0; _dog_feed_fill.anchor_top = 0.0; _dog_feed_fill.anchor_bottom = 1.0
	_dog_feed_fill.anchor_right = 0.0
	_dog_feed_fill.color = Color(0.30, 0.86, 0.54, 1.0)
	fbg.add_child(_dog_feed_fill)

	_dog_feed_btns_row = HBoxContainer.new()
	_dog_feed_btns_row.add_theme_constant_override("separation", 6)
	top_row.add_child(_dog_feed_btns_row)

	_dog_bonus_lbl = Label.new()
	_dog_bonus_lbl.add_theme_font_size_override("font_size", 12)
	_dog_bonus_lbl.add_theme_color_override("font_color", Color(0.74, 0.92, 0.84))
	_dog_bonus_lbl.text_overrun_behavior = TextServer.OVERRUN_TRIM_ELLIPSIS
	tvb.add_child(_dog_bonus_lbl)

	# Re-anchor real APK Content directly beneath top_bar (preserving real Male / MalePreview / FemalePreview / Female / BreedingPanel!)
	var content_n: Control = _dog_built.find_first("Content") if _dog_built != null else null
	if content_n != null:
		content_n.anchor_left = 0.025; content_n.anchor_right = 0.912
		content_n.anchor_top = 0.160; content_n.anchor_bottom = 0.975
		content_n.offset_left = 0.0; content_n.offset_right = 0.0
		content_n.offset_top = 0.0; content_n.offset_bottom = 0.0

		# Left column: Male header + scrollable male dogs
		var male_hdr := UnityUiBuilder.find_node(content_n, "Male")
		if male_hdr != null:
			male_hdr.anchor_left = 0.0; male_hdr.anchor_right = 0.215
			male_hdr.anchor_top = 0.0; male_hdr.anchor_bottom = 1.0
			male_hdr.offset_left = 0.0; male_hdr.offset_right = 0.0
			male_hdr.offset_top = 0.0; male_hdr.offset_bottom = 0.0
			var m_bg := UnityUiBuilder.find_node(male_hdr, "BG")
			if m_bg != null:
				m_bg.anchor_left = 0.0; m_bg.anchor_right = 1.0; m_bg.anchor_top = 0.0; m_bg.anchor_bottom = 0.0
				m_bg.offset_left = 0.0; m_bg.offset_right = 0.0; m_bg.offset_top = 0.0; m_bg.offset_bottom = 42.0
			var m_ic := UnityUiBuilder.find_node(male_hdr, "Image")
			if m_ic != null:
				m_ic.anchor_left = 0.5; m_ic.anchor_right = 0.5; m_ic.anchor_top = 0.0; m_ic.anchor_bottom = 0.0
				m_ic.offset_left = -14.0; m_ic.offset_right = 14.0; m_ic.offset_top = 7.0; m_ic.offset_bottom = 35.0
		var svm := UnityUiBuilder.find_node(content_n, "ScrollView_Male")
		if svm != null:
			svm.visible = false
		var m_scroll := ScrollContainer.new()
		m_scroll.anchor_left = 0.0; m_scroll.anchor_right = 0.215
		m_scroll.anchor_top = 0.0; m_scroll.anchor_bottom = 1.0
		m_scroll.offset_left = 4.0; m_scroll.offset_right = -4.0
		m_scroll.offset_top = 48.0; m_scroll.offset_bottom = -6.0
		m_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
		content_n.add_child(m_scroll)
		_dog_male_list = VBoxContainer.new()
		_dog_male_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		_dog_male_list.add_theme_constant_override("separation", 6)
		m_scroll.add_child(_dog_male_list)

		# Right column: Female header + scrollable female dogs
		var fem_hdr := UnityUiBuilder.find_node(content_n, "Female")
		if fem_hdr != null:
			fem_hdr.anchor_left = 0.785; fem_hdr.anchor_right = 1.0
			fem_hdr.anchor_top = 0.0; fem_hdr.anchor_bottom = 1.0
			fem_hdr.offset_left = 0.0; fem_hdr.offset_right = 0.0
			fem_hdr.offset_top = 0.0; fem_hdr.offset_bottom = 0.0
			var f_bg := UnityUiBuilder.find_node(fem_hdr, "BG")
			if f_bg != null:
				f_bg.anchor_left = 0.0; f_bg.anchor_right = 1.0; f_bg.anchor_top = 0.0; f_bg.anchor_bottom = 0.0
				f_bg.offset_left = 0.0; f_bg.offset_right = 0.0; f_bg.offset_top = 0.0; f_bg.offset_bottom = 42.0
			var f_ic := UnityUiBuilder.find_node(fem_hdr, "Image")
			if f_ic != null:
				f_ic.anchor_left = 0.5; f_ic.anchor_right = 0.5; f_ic.anchor_top = 0.0; f_ic.anchor_bottom = 0.0
				f_ic.offset_left = -12.0; f_ic.offset_right = 12.0; f_ic.offset_top = 5.0; f_ic.offset_bottom = 37.0
		var svf := UnityUiBuilder.find_node(content_n, "ScrollView_Female")
		if svf != null:
			svf.visible = false
		var f_scroll := ScrollContainer.new()
		f_scroll.anchor_left = 0.785; f_scroll.anchor_right = 1.0
		f_scroll.anchor_top = 0.0; f_scroll.anchor_bottom = 1.0
		f_scroll.offset_left = 4.0; f_scroll.offset_right = -4.0
		f_scroll.offset_top = 48.0; f_scroll.offset_bottom = -6.0
		f_scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
		content_n.add_child(f_scroll)
		_dog_female_list = VBoxContainer.new()
		_dog_female_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		_dog_female_list.add_theme_constant_override("separation", 6)
		f_scroll.add_child(_dog_female_list)

		# Center-Left: Real APK MalePreview card
		var m_prev := UnityUiBuilder.find_node(content_n, "MalePreview")
		if m_prev != null:
			m_prev.anchor_left = 0.230; m_prev.anchor_right = 0.492
			m_prev.anchor_top = 0.0; m_prev.anchor_bottom = 0.765
			m_prev.offset_left = 0.0; m_prev.offset_right = 0.0
			m_prev.offset_top = 0.0; m_prev.offset_bottom = 0.0
			for ch in m_prev.get_children():
				if ch is Control:
					(ch as Control).visible = false
			var bg_p := PanelContainer.new()
			bg_p.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			bg_p.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.13, 0.13, 0.90), Color(0.24, 0.56, 0.68, 0.85), 2, 2))
			m_prev.add_child(bg_p)
			var mg := MarginContainer.new()
			mg.add_theme_constant_override("margin_left", 12); mg.add_theme_constant_override("margin_right", 12)
			mg.add_theme_constant_override("margin_top", 10); mg.add_theme_constant_override("margin_bottom", 10)
			bg_p.add_child(mg)
			_dog_male_preview_box = VBoxContainer.new()
			_dog_male_preview_box.add_theme_constant_override("separation", 7)
			mg.add_child(_dog_male_preview_box)

		# Center-Right: Real APK FemalePreview card
		var f_prev := UnityUiBuilder.find_node(content_n, "FemalePreview")
		if f_prev != null:
			f_prev.anchor_left = 0.508; f_prev.anchor_right = 0.770
			f_prev.anchor_top = 0.0; f_prev.anchor_bottom = 0.765
			f_prev.offset_left = 0.0; f_prev.offset_right = 0.0
			f_prev.offset_top = 0.0; f_prev.offset_bottom = 0.0
			for ch in f_prev.get_children():
				if ch is Control:
					(ch as Control).visible = false
			var bg_p2 := PanelContainer.new()
			bg_p2.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			bg_p2.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.12, 0.13, 0.90), Color(0.68, 0.36, 0.54, 0.85), 2, 2))
			f_prev.add_child(bg_p2)
			var mg2 := MarginContainer.new()
			mg2.add_theme_constant_override("margin_left", 12); mg2.add_theme_constant_override("margin_right", 12)
			mg2.add_theme_constant_override("margin_top", 10); mg2.add_theme_constant_override("margin_bottom", 10)
			bg_p2.add_child(mg2)
			_dog_female_preview_box = VBoxContainer.new()
			_dog_female_preview_box.add_theme_constant_override("separation", 7)
			mg2.add_child(_dog_female_preview_box)

		# Bottom Center: Real APK BreedingPanel with connector brackets & real ButtonBreed!
		var b_panel := UnityUiBuilder.find_node(content_n, "BreedingPanel")
		if b_panel != null:
			b_panel.anchor_left = 0.230; b_panel.anchor_right = 0.770
			b_panel.anchor_top = 0.775; b_panel.anchor_bottom = 1.0
			b_panel.offset_left = 0.0; b_panel.offset_right = 0.0
			b_panel.offset_top = 0.0; b_panel.offset_bottom = 0.0
			var bat := UnityUiBuilder.find_node(b_panel, "ButtonAllTraits")
			if bat != null:
				bat.visible = false
			_dog_breed_btn_ctrl = UnityUiBuilder.find_node(b_panel, "ButtonBreed")
			if _dog_breed_btn_ctrl != null:
				_dog_breed_btn_ctrl.anchor_left = 0.5; _dog_breed_btn_ctrl.anchor_right = 0.5
				_dog_breed_btn_ctrl.anchor_top = 0.0; _dog_breed_btn_ctrl.anchor_bottom = 0.0
				_dog_breed_btn_ctrl.offset_left = -134.0; _dog_breed_btn_ctrl.offset_right = 134.0
				_dog_breed_btn_ctrl.offset_top = 18.0; _dog_breed_btn_ctrl.offset_bottom = 74.0
				_dog_breed_btn_lbl = UnityUiBuilder.find_label(_dog_breed_btn_ctrl)
				if _dog_breed_btn_lbl != null:
					_dog_breed_btn_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					_dog_breed_btn_lbl.text = "СКРЕСТИТЬ"
					_dog_breed_btn_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
					_dog_breed_btn_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
					_dog_breed_btn_lbl.add_theme_font_size_override("font_size", 19)
					_dog_breed_btn_lbl.add_theme_color_override("font_color", Color.WHITE)
					if UiSpriteHelper.font_bold() != null:
						_dog_breed_btn_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
					_dog_breed_btn_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
				_dog_breed_btn = UnityUiBuilder.get_button(_dog_breed_btn_ctrl)
				if _dog_breed_btn != null:
					_dog_breed_btn.pressed.connect(_on_breed_pressed)
			_dog_breed_lbl = UnityUiBuilder.find_node(b_panel, "Notification") as Label
			if _dog_breed_lbl != null:
				_dog_breed_lbl.anchor_left = 0.02; _dog_breed_lbl.anchor_right = 0.98
				_dog_breed_lbl.anchor_top = 1.0; _dog_breed_lbl.anchor_bottom = 1.0
				_dog_breed_lbl.offset_left = 0.0; _dog_breed_lbl.offset_right = 0.0
				_dog_breed_lbl.offset_top = -42.0; _dog_breed_lbl.offset_bottom = -2.0
				_dog_breed_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				_dog_breed_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_dog_breed_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
				_dog_breed_lbl.add_theme_font_size_override("font_size", 13)
				_dog_breed_lbl.add_theme_color_override("font_color", Color(0.84, 0.92, 0.88))

	_dog_root.add_child(LootDialogView.make_close_strip(close_all))


func open_dog_kennel(kennel: KennelSys, inv: InventoryComp) -> void:
	_kennel = kennel
	_active_inv = inv
	_breed_pick_a = ""
	_breed_pick_b = ""
	# Auto-select first male and first female for instant visual showcase (matching original LDoE Kennel)
	if _kennel != null:
		for d in _kennel.get_all_dogs():
			var did := str(d.get("id", ""))
			if str(d.get("gender", "male")) == "male":
				if _breed_pick_a.is_empty():
					_breed_pick_a = did
			else:
				if _breed_pick_b.is_empty():
					_breed_pick_b = did
	_open_panel("dog_kennel", _dog_root)
	_refresh_dog_kennel()


func _on_breed_pressed() -> void:
	if _kennel == null:
		return
	var res := _kennel.breed_dogs(_breed_pick_a, _breed_pick_b)
	if bool(res["ok"]):
		var p := res["puppy"] as Dictionary
		var rk_str := str(KennelSys.RANK_ROMAN.get(int(p.get("rank", 1)), "I"))
		EventBus.toast_requested.emit("Родился щенок «%s» (Ранг %s)!" % [str(p.get("name", "")), rk_str])
		_breed_pick_a = ""
		_breed_pick_b = ""
	else:
		EventBus.toast_requested.emit(str(res.get("reason", "Нельзя скрестить.")))
	_refresh_dog_kennel()


func _refresh_dog_kennel() -> void:
	if _kennel == null:
		return
	var fed := _kennel.is_fed()
	_dog_feed_lbl.text = "КОРМУШКА: %s  (%d ч / %d ч)" % [
		"СЫТЫ — БОНУСЫ АКТИВНЫ" if fed else "ПУСТО — БОНУСЫ ВЫКЛ.",
		int(round(_kennel.get_food_hours())),
		int(KennelSys.MAX_FEEDER_HOURS),
	]
	_dog_feed_lbl.add_theme_color_override("font_color", Color(0.48, 0.95, 0.68) if fed else Color(0.96, 0.46, 0.36))
	_dog_feed_fill.anchor_right = clampf(_kennel.get_food_hours() / KennelSys.MAX_FEEDER_HOURS, 0.0, 1.0)
	_dog_feed_fill.color = Color(0.32, 0.86, 0.54) if fed else Color(0.72, 0.26, 0.22)

	for ch in _dog_feed_btns_row.get_children():
		ch.queue_free()
	for fid_v in ["raw_meat", "raw_turkey", "dry_food"]:
		var fid: String = str(fid_v)
		var cnt := _active_inv.count_item(fid) if _active_inv != null else 0
		var short_lbl := "Мясо" if fid == "raw_meat" else ("Индейка" if fid == "raw_turkey" else "Сух. корм")
		var fid_cap: String = fid
		_dog_feed_btns_row.add_child(_make_btn("%s (%d)" % [short_lbl, cnt], Vector2(102, 34), cnt > 0, func() -> void:
			var fres := _kennel.feed_from_inventory(fid_cap, _active_inv, 1)
			if not bool(fres["ok"]):
				EventBus.toast_requested.emit(str(fres.get("reason", "")))
			_refresh_dog_kennel()
		, cnt > 0))
	var box_cnt := _active_inv.count_item("puppy_box") if _active_inv != null else 0
	if box_cnt > 0:
		_dog_feed_btns_row.add_child(_make_btn("Щенок (%d)" % box_cnt, Vector2(106, 34), true, func() -> void:
			if _active_inv == null or _active_inv.count_item("puppy_box") <= 0:
				return
			_active_inv.remove_item("puppy_box", 1)
			var breeds := ["shepherd", "shepherd", "husky", "corgi"]
			var br: String = breeds[randi() % breeds.size()]
			var g := "male" if (randi() % 2) == 0 else "female"
			var pup := _kennel.adopt_puppy(br, g, 1)
			if not pup.is_empty():
				AudioHub.play_sfx("sounds_puppy_voice1", -3.0)
				EventBus.toast_requested.emit("Выпущен щенок: %s (%s)!" % [str(pup.get("name", "Щенок")), "Самец" if g == "male" else "Самка"])
			_refresh_dog_kennel()
		, true))

	# Compact Active Kennel Bonuses summary line
	var b := _kennel.get_active_trait_bonuses()
	_dog_bonus_lbl.text = "АКТИВНЫЕ СЛОТЫ: %d/%d   •   Лут +%d%%   •   Урон +%d%%   •   Опыт +%d%%   •   Охотник +%d%%   •   Верный друг: %s" % [
		_kennel.active_slot_ids.size(), KennelSys.MAX_ACTIVE_SLOTS,
		int(round(float(b["bloodhound_bonus"]) * 100.0)),
		int(round(float(b["damage_bonus"]) * 100.0)),
		int(round(float(b["xp_bonus"]) * 100.0)),
		int(round(float(b["hunter_bonus"]) * 100.0)),
		"В СТРОЮ" if bool(b["equipped_companion"]) else ("ДОСТУПЕН" if bool(b["true_friend"]) else "НЕТ"),
	]

	# Populate Male & Female side lists
	if _dog_male_list != null:
		for ch in _dog_male_list.get_children(): ch.queue_free()
	if _dog_female_list != null:
		for ch in _dog_female_list.get_children(): ch.queue_free()

	var males: Array[Dictionary] = []
	var females: Array[Dictionary] = []
	for d in _kennel.get_all_dogs():
		if str(d.get("gender", "male")) == "male":
			males.append(d)
		else:
			females.append(d)

	if _dog_male_list != null:
		if males.is_empty():
			_dog_male_list.add_child(_make_empty_hint("Нет самцов"))
		else:
			for d in males:
				_dog_male_list.add_child(_make_dog_side_tile(d, str(d["id"]) == _breed_pick_a, true))
	if _dog_female_list != null:
		if females.is_empty():
			_dog_female_list.add_child(_make_empty_hint("Нет самок"))
		else:
			for d in females:
				_dog_female_list.add_child(_make_dog_side_tile(d, str(d["id"]) == _breed_pick_b, false))

	# Populate Center MalePreview & FemalePreview
	var da := _kennel.get_dog(_breed_pick_a) if not _breed_pick_a.is_empty() else {}
	var db := _kennel.get_dog(_breed_pick_b) if not _breed_pick_b.is_empty() else {}
	_populate_dog_preview(_dog_male_preview_box, da, true)
	_populate_dog_preview(_dog_female_preview_box, db, false)

	# Breeding status & APK ButtonBreed state
	var can_br := false
	if da.is_empty() or db.is_empty():
		if _dog_breed_lbl != null:
			_dog_breed_lbl.text = "Выберите взрослого самца слева и самку справа одного ранга для скрещивания."
	else:
		var chk := _kennel.can_breed(_breed_pick_a, _breed_pick_b)
		if bool(chk["ok"]):
			can_br = true
			if _dog_breed_lbl != null:
				_dog_breed_lbl.text = "Пара готова: %s + %s  •  Шанс повышения ранга: %d%%" % [
					str(da.get("name", "")), str(db.get("name", "")), int(round(float(chk["rank_up_chance"]) * 100.0))
				]
		else:
			if _dog_breed_lbl != null:
				_dog_breed_lbl.text = "%s + %s — %s" % [str(da.get("name", "—")), str(db.get("name", "—")), str(chk["reason"])]

	if _dog_breed_btn != null:
		_dog_breed_btn.disabled = not can_br
	if _dog_breed_btn_ctrl != null:
		var dis_bg := _dog_breed_btn_ctrl.get_node_or_null("_BreedDisabledBg") as Panel
		if dis_bg == null:
			dis_bg = Panel.new()
			dis_bg.name = "_BreedDisabledBg"
			dis_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			dis_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
			dis_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.17, 0.20, 0.19, 0.96), Color(0.34, 0.38, 0.36, 0.85), 1, 3))
			_dog_breed_btn_ctrl.add_child(dis_bg)
			_dog_breed_btn_ctrl.move_child(dis_bg, 0)
		dis_bg.visible = not can_br
		_dog_breed_btn_ctrl.self_modulate = Color.WHITE if can_br else Color(0.0, 0.0, 0.0, 0.0)
		_dog_breed_btn_ctrl.modulate = Color.WHITE
		var br_lbl := UnityUiBuilder.find_label(_dog_breed_btn_ctrl)
		if br_lbl != null:
			br_lbl.add_theme_color_override("font_color", Color.WHITE if can_br else Color(0.68, 0.74, 0.72))


func _make_empty_hint(txt: String) -> Label:
	var l := Label.new()
	l.text = txt
	l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	l.add_theme_font_size_override("font_size", 13)
	l.add_theme_color_override("font_color", Color(0.62, 0.68, 0.65))
	return l


func _make_dog_side_tile(d: Dictionary, selected: bool, is_male: bool) -> Button:
	var did := str(d["id"])
	var adult := bool(d.get("is_adult", false))
	var rk := int(d.get("rank", 1))
	var br := str(d.get("breed", "shepherd"))
	var bdef := KennelSys.BREEDS.get(br, KennelSys.BREEDS["shepherd"]) as Dictionary
	var is_active := _kennel.active_slot_ids.has(did)
	var is_comp := (_kennel.companion_dog_id == did)

	var btn := Button.new()
	btn.text = ""
	btn.custom_minimum_size = Vector2(0, 68)
	var accent := Color(0.28, 0.80, 0.92, 1.0) if is_male else Color(0.92, 0.48, 0.70, 1.0)
	var bd := accent if selected else (Color(0.32, 0.88, 0.68, 0.9) if (is_active or is_comp) else Color(0.28, 0.34, 0.32, 0.82))
	var bg := Color(0.14, 0.24, 0.24, 0.96) if selected else Color(0.11, 0.14, 0.13, 0.92)
	btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, 2 if selected else 1, 2))
	btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.08), accent, 2, 2))
	btn.pressed.connect(func() -> void:
		if is_male:
			_breed_pick_a = did
		else:
			_breed_pick_b = did
		_refresh_dog_kennel()
	)

	var mg := MarginContainer.new()
	mg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mg.add_theme_constant_override("margin_left", 6); mg.add_theme_constant_override("margin_right", 6)
	mg.add_theme_constant_override("margin_top", 5); mg.add_theme_constant_override("margin_bottom", 5)
	mg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	btn.add_child(mg)

	var hb := HBoxContainer.new()
	hb.add_theme_constant_override("separation", 7)
	hb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	mg.add_child(hb)

	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(46, 46)
	ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(ic, str(bdef["adult_sprite"] if adult else bdef["puppy_sprite"]))
	hb.add_child(ic)

	var vb := VBoxContainer.new()
	vb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	vb.alignment = BoxContainer.ALIGNMENT_CENTER
	vb.add_theme_constant_override("separation", 2)
	vb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hb.add_child(vb)

	var nl := Label.new()
	nl.text = str(d.get("name", did))
	nl.text_overrun_behavior = TextServer.OVERRUN_TRIM_ELLIPSIS
	nl.add_theme_font_size_override("font_size", 14)
	nl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		nl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	nl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(nl)

	var sub := Label.new()
	var tag := "В СТРОЮ" if is_comp else ("АКТИВНА" if is_active else ("Щенок %d%%" % int(round(_kennel.get_puppy_growth_ratio(d) * 100.0)) if not adult else "Ранг %s" % str(KennelSys.RANK_ROMAN.get(rk, "I"))))
	sub.text = "Ранг %s • %s" % [str(KennelSys.RANK_ROMAN.get(rk, "I")), tag] if (is_active or is_comp) else tag
	sub.add_theme_font_size_override("font_size", 11)
	sub.add_theme_color_override("font_color", Color(0.42, 0.96, 0.78) if (is_active or is_comp) else Color(0.76, 0.84, 0.80))
	sub.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(sub)
	return btn


func _populate_dog_preview(box: VBoxContainer, d: Dictionary, is_male: bool) -> void:
	if box == null:
		return
	for ch in box.get_children():
		ch.queue_free()

	var hdr := Label.new()
	hdr.text = "САМЕЦ" if is_male else "САМКА"
	hdr.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	hdr.add_theme_font_size_override("font_size", 14)
	hdr.add_theme_color_override("font_color", Color(0.45, 0.86, 0.98) if is_male else Color(0.96, 0.62, 0.78))
	if UiSpriteHelper.font_bold() != null:
		hdr.add_theme_font_override("font", UiSpriteHelper.font_bold())
	box.add_child(hdr)

	if d.is_empty():
		var sp := Control.new()
		sp.size_flags_vertical = Control.SIZE_EXPAND_FILL
		box.add_child(sp)
		var empty_l := Label.new()
		empty_l.text = "Выберите собаку\nиз списка %s" % ("слева" if is_male else "справа")
		empty_l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		empty_l.add_theme_font_size_override("font_size", 15)
		empty_l.add_theme_color_override("font_color", Color(0.62, 0.68, 0.66))
		box.add_child(empty_l)
		var sp2 := Control.new()
		sp2.size_flags_vertical = Control.SIZE_EXPAND_FILL
		box.add_child(sp2)
		return

	var did := str(d["id"])
	var adult := bool(d.get("is_adult", false))
	var rk := int(d.get("rank", 1))
	var br := str(d.get("breed", "shepherd"))
	var bdef := KennelSys.BREEDS.get(br, KennelSys.BREEDS["shepherd"]) as Dictionary
	var is_active := _kennel.active_slot_ids.has(did)
	var is_tf := _kennel.dog_has_trait(d, "true_friend")
	var is_comp := (_kennel.companion_dog_id == did)

	# Large Dog Portrait inside subtle frame with clean 10px margin so paws NEVER touch border!
	var p_frame := PanelContainer.new()
	p_frame.custom_minimum_size = Vector2(130, 130)
	p_frame.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	p_frame.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.07, 0.09, 0.09, 0.92), Color(0.30, 0.42, 0.40, 0.85), 1, 4))
	box.add_child(p_frame)
	var p_mg := MarginContainer.new()
	p_mg.add_theme_constant_override("margin_left", 10); p_mg.add_theme_constant_override("margin_right", 10)
	p_mg.add_theme_constant_override("margin_top", 10); p_mg.add_theme_constant_override("margin_bottom", 10)
	p_frame.add_child(p_mg)
	var pic := TextureRect.new()
	pic.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	pic.size_flags_vertical = Control.SIZE_EXPAND_FILL
	UiSpriteHelper.apply_sprite(pic, str(bdef["adult_sprite"] if adult else bdef["puppy_sprite"]))
	p_mg.add_child(pic)

	var nm_lbl := Label.new()
	nm_lbl.text = "%s  •  Ранг %s" % [str(d.get("name", did)), str(KennelSys.RANK_ROMAN.get(rk, "I"))]
	nm_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	nm_lbl.add_theme_font_size_override("font_size", 18)
	nm_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		nm_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	box.add_child(nm_lbl)

	var breed_lbl := Label.new()
	var adult_word := "Взрослый" if is_male else "Взрослая"
	breed_lbl.text = "%s  •  %s" % [str(bdef["name"]), adult_word if adult else ("Щенок (%d%%)" % int(round(_kennel.get_puppy_growth_ratio(d) * 100.0)))]
	breed_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	breed_lbl.add_theme_font_size_override("font_size", 13)
	breed_lbl.add_theme_color_override("font_color", Color(0.76, 0.86, 0.82))
	box.add_child(breed_lbl)

	# Structured Trait Slots I-IV with crisp icon badges!
	var tr_card := PanelContainer.new()
	tr_card.size_flags_vertical = Control.SIZE_EXPAND_FILL
	tr_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.07, 0.10, 0.09, 0.86), Color(0.24, 0.34, 0.32, 0.78), 1, 2))
	box.add_child(tr_card)
	var tr_mg := MarginContainer.new()
	tr_mg.add_theme_constant_override("margin_left", 10); tr_mg.add_theme_constant_override("margin_right", 10)
	tr_mg.add_theme_constant_override("margin_top", 8); tr_mg.add_theme_constant_override("margin_bottom", 8)
	tr_card.add_child(tr_mg)
	var tr_vb := VBoxContainer.new()
	tr_vb.add_theme_constant_override("separation", 6)
	tr_mg.add_child(tr_vb)
	var tr_hdr := Label.new()
	tr_hdr.text = "НАВЫКИ РАНГОВ I–IV"
	tr_hdr.add_theme_font_size_override("font_size", 12)
	tr_hdr.add_theme_color_override("font_color", Color(0.64, 0.82, 0.76))
	if UiSpriteHelper.font_bold() != null:
		tr_hdr.add_theme_font_override("font", UiSpriteHelper.font_bold())
	tr_vb.add_child(tr_hdr)
	var traits_arr: Array = d.get("traits", []) as Array
	for ti in range(4):
		var trow := HBoxContainer.new()
		trow.add_theme_constant_override("separation", 8)
		tr_vb.add_child(trow)
		var tic := TextureRect.new()
		tic.custom_minimum_size = Vector2(18, 18)
		tic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		var tlbl := Label.new()
		tlbl.add_theme_font_size_override("font_size", 12)
		if ti < traits_arr.size():
			var td := traits_arr[ti] as Dictionary
			var tid := str(td.get("id", ""))
			var tdef := KennelSys.TRAIT_DEFS.get(tid, {}) as Dictionary
			var ic_sp := str(tdef.get("icon", "Icon_Star"))
			UiSpriteHelper.apply_sprite(tic, ic_sp if not ic_sp.is_empty() else "Icon_Star")
			tic.modulate = Color(0.98, 0.84, 0.32) if tid == "true_friend" else Color(0.42, 0.94, 0.76)
			var vpct := float(td.get("value_pct", 0.0))
			var suffix := "" if (tid == "true_friend" or vpct <= 0.0) else (" +%d%%" % int(round(vpct)))
			tlbl.text = "%s: %s%s" % [str(KennelSys.RANK_ROMAN.get(ti + 1, "I")), str(tdef.get("name", tid)), suffix]
			tlbl.add_theme_color_override("font_color", Color(0.92, 0.96, 0.94))
		else:
			UiSpriteHelper.apply_sprite(tic, "Icon_Star")
			tic.modulate = Color(0.35, 0.40, 0.38, 0.45)
			tlbl.text = "%s: Заблокировано" % str(KennelSys.RANK_ROMAN.get(ti + 1, "I"))
			tlbl.add_theme_color_override("font_color", Color(0.50, 0.56, 0.54))
		trow.add_child(tic)
		trow.add_child(tlbl)

	if adult:
		var acts := HBoxContainer.new()
		acts.alignment = BoxContainer.ALIGNMENT_CENTER
		acts.add_theme_constant_override("separation", 8)
		box.add_child(acts)
		acts.add_child(_make_btn("СНЯТЬ" if is_active else "В СЛОТ", Vector2(114, 34), not is_active, func() -> void:
			var r := _kennel.set_dog_active(did, not is_active)
			if not bool(r["ok"]):
				EventBus.toast_requested.emit(str(r["reason"]))
			_refresh_dog_kennel()
		))
		if is_tf:
			acts.add_child(_make_btn("ДОМОЙ" if is_comp else "С СОБОЙ", Vector2(114, 34), not is_comp, func() -> void:
				_kennel.set_true_friend_companion("" if is_comp else did)
				_refresh_dog_kennel()
			))


# ==============================================================================
# PANEL B & C: 1-TO-1 REAL APK CollectionPanel FOR ATV & MOTORBOAT
# ==============================================================================
func _build_vehicle_panel() -> void:
	_veh_root = Control.new()
	_veh_root.name = "EndgameVehicleDialog"
	_veh_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_veh_root.visible = false
	add_child(_veh_root)
	_veh_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	# Left: Inventory grid
	var left := VBoxContainer.new()
	left.anchor_left = 0.035; left.anchor_right = 0.435
	left.anchor_top = 0.045; left.anchor_bottom = 0.945
	left.add_theme_constant_override("separation", 8)
	_veh_root.add_child(left)
	left.add_child(_make_header("Icon_inventory", AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь")))
	var iscroll := ScrollContainer.new()
	iscroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	left.add_child(iscroll)
	_veh_inv_grid = GridContainer.new()
	_veh_inv_grid.columns = 5
	_veh_inv_grid.add_theme_constant_override("h_separation", 5)
	_veh_inv_grid.add_theme_constant_override("v_separation", 5)
	iscroll.add_child(_veh_inv_grid)

	# Right: REAL APK 32264a37d45d25d4ff35a1a6a5d81297/CollectionPanel Blueprint Assembly + Fuel!
	var right_host := Control.new()
	right_host.anchor_left = 0.460; right_host.anchor_right = 0.915
	right_host.anchor_top = 0.030; right_host.anchor_bottom = 0.965
	_veh_root.add_child(right_host)

	_veh_coll_built = UnityUiBuilder.build_from_pack(
		COLLECTION_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		false,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _veh_coll_built != null and _veh_coll_built.root != null:
		_veh_coll_built.root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		right_host.add_child(_veh_coll_built.root)
		# Hide ALL raw CollectionPanel child overlays (ButtonFill, BlueprintPanel/Coreners, CellsPanel, etc.) so ZERO stray cyan buttons or brackets bleed through!
		for ch in _veh_coll_built.root.get_children():
			if ch is Control:
				(ch as Control).visible = false

	var rvb := VBoxContainer.new()
	rvb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	rvb.offset_left = 10; rvb.offset_right = -10; rvb.offset_top = 6; rvb.offset_bottom = -6
	rvb.add_theme_constant_override("separation", 8)
	right_host.add_child(rvb)

	# Authentic Teal Collection Header
	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	rvb.add_child(hdr)
	_veh_icon_rect = TextureRect.new()
	_veh_icon_rect.custom_minimum_size = Vector2(36, 36)
	_veh_icon_rect.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	hdr.add_child(_veh_icon_rect)
	var hbg := PanelContainer.new()
	hbg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	hbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.92), Color(0.24, 0.68, 0.66, 0.85), 1, 0))
	hdr.add_child(hbg)
	var hmg := MarginContainer.new()
	hmg.add_theme_constant_override("margin_left", 12); hmg.add_theme_constant_override("margin_right", 12)
	hmg.add_theme_constant_override("margin_top", 6); hmg.add_theme_constant_override("margin_bottom", 6)
	hbg.add_child(hmg)
	_veh_title_lbl = Label.new()
	_veh_title_lbl.add_theme_font_size_override("font_size", 20)
	_veh_title_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_veh_title_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hmg.add_child(_veh_title_lbl)

	# Blueprint Showcase Panel (APK Image_BlueprintATV / buildingsite_speedboat)
	var bp_panel := PanelContainer.new()
	bp_panel.custom_minimum_size = Vector2(0, 152)
	bp_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.14, 0.14, 0.82), Color(0.22, 0.44, 0.42, 0.72), 1, 2))
	rvb.add_child(bp_panel)
	var bp_box := Control.new()
	bp_box.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	bp_panel.add_child(bp_box)
	_veh_bp_rect = TextureRect.new()
	_veh_bp_rect.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_veh_bp_rect.offset_left = 18; _veh_bp_rect.offset_right = -18
	_veh_bp_rect.offset_top = 8; _veh_bp_rect.offset_bottom = -28
	bp_box.add_child(_veh_bp_rect)

	_veh_prog_lbl = Label.new()
	_veh_prog_lbl.anchor_left = 0.0; _veh_prog_lbl.anchor_right = 1.0
	_veh_prog_lbl.anchor_top = 1.0; _veh_prog_lbl.anchor_bottom = 1.0
	_veh_prog_lbl.offset_left = 10; _veh_prog_lbl.offset_right = -10
	_veh_prog_lbl.offset_top = -26; _veh_prog_lbl.offset_bottom = -6
	_veh_prog_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_veh_prog_lbl.add_theme_font_size_override("font_size", 14)
	_veh_prog_lbl.add_theme_color_override("font_color", Color(0.74, 0.96, 0.88))
	if UiSpriteHelper.font_bold() != null:
		_veh_prog_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	bp_box.add_child(_veh_prog_lbl)

	var pbg := ColorRect.new()
	pbg.anchor_left = 0.0; pbg.anchor_right = 1.0; pbg.anchor_top = 1.0; pbg.anchor_bottom = 1.0
	pbg.offset_top = -5; pbg.offset_bottom = 0
	pbg.color = Color(0.06, 0.08, 0.08, 0.95)
	bp_box.add_child(pbg)
	_veh_prog_fill = ColorRect.new()
	_veh_prog_fill.anchor_left = 0.0; _veh_prog_fill.anchor_top = 0.0; _veh_prog_fill.anchor_bottom = 1.0
	_veh_prog_fill.anchor_right = 0.0
	_veh_prog_fill.color = Color(0.24, 0.86, 0.78)
	pbg.add_child(_veh_prog_fill)

	# Centered Collection Parts Grid (authentic APK blueprint slots!)
	var pscroll := ScrollContainer.new()
	pscroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	pscroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	rvb.add_child(pscroll)
	var pcenter := CenterContainer.new()
	pcenter.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	pscroll.add_child(pcenter)
	_veh_parts_grid = GridContainer.new()
	_veh_parts_grid.columns = 4
	_veh_parts_grid.add_theme_constant_override("h_separation", 12)
	_veh_parts_grid.add_theme_constant_override("v_separation", 10)
	pcenter.add_child(_veh_parts_grid)

	# Fuel & Unlocks Card
	var fuel_card := PanelContainer.new()
	fuel_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.14, 0.13, 0.92), Color(0.30, 0.48, 0.44, 0.86), 1, 2))
	rvb.add_child(fuel_card)
	var fmg := MarginContainer.new()
	fmg.add_theme_constant_override("margin_left", 10); fmg.add_theme_constant_override("margin_right", 10)
	fmg.add_theme_constant_override("margin_top", 7); fmg.add_theme_constant_override("margin_bottom", 7)
	fuel_card.add_child(fmg)
	var fhb := HBoxContainer.new()
	fhb.add_theme_constant_override("separation", 10)
	fmg.add_child(fhb)
	var fic := TextureRect.new()
	fic.custom_minimum_size = Vector2(30, 30)
	fic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(fic, "Icon_MapFuel")
	fic.modulate = Color(0.96, 0.76, 0.28)
	fhb.add_child(fic)
	var fvb := VBoxContainer.new()
	fvb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	fvb.add_theme_constant_override("separation", 4)
	fhb.add_child(fvb)
	_veh_fuel_lbl = Label.new()
	_veh_fuel_lbl.add_theme_font_size_override("font_size", 14)
	_veh_fuel_lbl.add_theme_color_override("font_color", Color.WHITE)
	fvb.add_child(_veh_fuel_lbl)
	var flbg := ColorRect.new()
	flbg.custom_minimum_size = Vector2(0, 10)
	flbg.color = Color(0.06, 0.08, 0.08, 0.95)
	fvb.add_child(flbg)
	_veh_fuel_fill = ColorRect.new()
	_veh_fuel_fill.anchor_left = 0.0; _veh_fuel_fill.anchor_top = 0.0; _veh_fuel_fill.anchor_bottom = 1.0
	_veh_fuel_fill.anchor_right = 0.0
	_veh_fuel_fill.color = Color(0.94, 0.68, 0.20)
	flbg.add_child(_veh_fuel_fill)
	_veh_unlocks_lbl = Label.new()
	_veh_unlocks_lbl.add_theme_font_size_override("font_size", 12)
	_veh_unlocks_lbl.add_theme_color_override("font_color", Color(0.70, 0.90, 0.80))
	fvb.add_child(_veh_unlocks_lbl)

	# Bottom Flush Action Bar: ЗАПОЛНИТЬ ВСЁ + ЗАПРАВИТЬ (+25)
	var bot_row := HBoxContainer.new()
	bot_row.add_theme_constant_override("separation", 10)
	rvb.add_child(bot_row)
	var fill_all := _make_btn("ЗАПОЛНИТЬ ВСЁ", Vector2(0, 44), true, _on_vehicle_fill_all)
	fill_all.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_veh_fill_all_btn = fill_all
	_veh_fill_all_ctrl = fill_all
	bot_row.add_child(fill_all)

	_veh_refuel_btn = _make_btn("ЗАПРАВИТЬ (+25)", Vector2(0, 44), false, func() -> void:
		if _vehicles != null:
			var r := _vehicles.refuel_vehicle(_veh_id, _active_inv)
			if not bool(r["ok"]):
				EventBus.toast_requested.emit(str(r.get("reason", "")))
			_refresh_vehicle_ui()
	)
	_veh_refuel_btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bot_row.add_child(_veh_refuel_btn)

	_veh_root.add_child(LootDialogView.make_close_strip(close_all))


func _on_vehicle_fill_all() -> void:
	if _vehicles == null or _active_inv == null:
		return
	var req := _vehicles.get_required_parts(_veh_id)
	var cur := _vehicles.get_installed_parts(_veh_id)
	var installed_any := false
	for iid_v in req.keys():
		var iid := str(iid_v)
		var need := int(req[iid])
		var inst := int(cur.get(iid, 0))
		var rem := need - inst
		if rem <= 0:
			continue
		var have := _active_inv.count_item(iid)
		if have > 0:
			var to_put := mini(rem, have)
			_vehicles.install_part(_veh_id, iid, _active_inv, to_put)
			installed_any = true
	if installed_any:
		AudioHub.play_sfx("sounds_character_craft_success", -2.0)
	else:
		EventBus.toast_requested.emit("В инвентаре нет подходящих деталей.")
	_refresh_vehicle_ui()


func open_atv(vehicles: VehicleSys, inv: InventoryComp) -> void:
	_vehicles = vehicles
	_active_inv = inv
	_veh_id = "atv"
	_open_panel("atv", _veh_root)
	_refresh_vehicle_ui()


func open_boat(vehicles: VehicleSys, inv: InventoryComp) -> void:
	_vehicles = vehicles
	_active_inv = inv
	_veh_id = "boat"
	_open_panel("boat", _veh_root)
	_refresh_vehicle_ui()


func _refresh_vehicle_ui() -> void:
	if _vehicles == null:
		return
	var is_atv := (_veh_id == "atv")
	if is_atv:
		if not UiSpriteHelper.apply_sprite(_veh_icon_rect, "Icon_CollectionATV"):
			UiSpriteHelper.apply_sprite(_veh_icon_rect, "buildingsite_atv")
		UiSpriteHelper.apply_sprite(_veh_bp_rect, "buildingsite_atv")
	else:
		if not UiSpriteHelper.apply_sprite(_veh_icon_rect, "Icon_Boat"):
			UiSpriteHelper.apply_sprite(_veh_icon_rect, "buildingsite_speedboat")
		UiSpriteHelper.apply_sprite(_veh_bp_rect, "buildingsite_speedboat")

	_veh_title_lbl.text = "СБОРКА ВЕЗДЕХОДА" if is_atv else "СБОРКА КАТЕРА"

	for ch in _veh_inv_grid.get_children():
		ch.queue_free()
	if _active_inv != null:
		var cap := _active_inv.get_capacity()
		for i in range(maxi(25, cap)):
			var locked := i >= cap
			var cell_v := UiSpriteHelper.make_item_slot_visual({} if locked else _active_inv.get_slot(i), Vector2(66, 66), false)
			if locked:
				cell_v.modulate = Color(0.55, 0.58, 0.54, 0.42)
			_veh_inv_grid.add_child(cell_v)

	var prog := _vehicles.get_assembly_progress(_veh_id)
	var built := bool(prog["is_built"])
	_veh_prog_lbl.text = "СОБРАН И ГОТОВ К ВЫЕЗДУ" if built else "ПРОГРЕСС СБОРКИ: %d / %d ДЕТАЛЕЙ (%d%%)" % [
		int(prog["installed_total"]), int(prog["required_total"]), int(round(float(prog["fraction"]) * 100.0)),
	]
	_veh_prog_fill.anchor_right = float(prog["fraction"])

	for ch in _veh_parts_grid.get_children():
		ch.queue_free()
	var req := _vehicles.get_required_parts(_veh_id)
	var cur := _vehicles.get_installed_parts(_veh_id)
	var any_can_put := false
	for iid_v in req.keys():
		var iid := str(iid_v)
		var need := int(req[iid])
		var inst := int(cur.get(iid, 0))
		var have := _active_inv.count_item(iid) if _active_inv != null else 0
		var idef := ConfigDB.get_item(iid)
		var nm := str(idef.get("name", iid))
		var done := inst >= need
		var can_put := (not built) and (not done) and have > 0
		if can_put:
			any_can_put = true

		var col := VBoxContainer.new()
		col.custom_minimum_size = Vector2(114, 114)
		col.alignment = BoxContainer.ALIGNMENT_CENTER
		col.add_theme_constant_override("separation", 4)

		var cell_btn := Button.new()
		cell_btn.text = ""
		cell_btn.custom_minimum_size = Vector2(82, 82)
		cell_btn.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
		cell_btn.disabled = not can_put
		var bd := Color(0.32, 0.94, 0.56, 1.0) if done else (Color(0.28, 0.88, 0.86, 1.0) if can_put else Color(0.30, 0.36, 0.34, 0.88))
		var bg := Color(0.11, 0.24, 0.16, 0.94) if done else (Color(0.11, 0.22, 0.22, 0.94) if can_put else Color(0.11, 0.13, 0.12, 0.92))
		cell_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, 2 if (done or can_put) else 1, 3))
		cell_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.10), Color.WHITE, 2, 3))
		cell_btn.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(bg, bd, 2 if done else 1, 3))
		var iid_cap := iid
		cell_btn.pressed.connect(func() -> void:
			_vehicles.install_part(_veh_id, iid_cap, _active_inv, 1)
			_refresh_vehicle_ui()
		)

		var ic := TextureRect.new()
		ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		ic.offset_left = 10; ic.offset_right = -10; ic.offset_top = 8; ic.offset_bottom = -20
		ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_item_icon(ic, iid)
		ic.modulate = Color.WHITE if (done or have > 0) else Color(0.84, 0.88, 0.86, 0.92)
		cell_btn.add_child(ic)

		var cnt_lbl := Label.new()
		cnt_lbl.text = "%d/%d" % [inst, need]
		cnt_lbl.anchor_left = 0.0; cnt_lbl.anchor_right = 1.0; cnt_lbl.anchor_top = 1.0; cnt_lbl.anchor_bottom = 1.0
		cnt_lbl.offset_top = -22; cnt_lbl.offset_bottom = -2
		cnt_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		cnt_lbl.add_theme_font_size_override("font_size", 14)
		cnt_lbl.add_theme_color_override("font_color", Color(0.45, 0.98, 0.62) if done else (Color(0.50, 0.96, 0.94) if can_put else Color(0.84, 0.86, 0.84)))
		cnt_lbl.add_theme_color_override("font_outline_color", Color.BLACK)
		cnt_lbl.add_theme_constant_override("outline_size", 3)
		if UiSpriteHelper.font_bold() != null:
			cnt_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		cnt_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		cell_btn.add_child(cnt_lbl)
		col.add_child(cell_btn)

		var cap := Label.new()
		cap.text = nm
		cap.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		cap.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
		cap.custom_minimum_size = Vector2(110, 28)
		cap.add_theme_font_size_override("font_size", 11)
		cap.add_theme_color_override("font_color", Color(0.88, 0.92, 0.90))
		col.add_child(cap)
		_veh_parts_grid.add_child(col)

	if _veh_fill_all_btn != null:
		_veh_fill_all_btn.disabled = built or (not any_can_put)

	var fuel := _vehicles.get_fuel(_veh_id)
	var max_f := _vehicles.get_max_fuel(_veh_id)
	var gas_cnt := _active_inv.count_item("gasoline") if _active_inv != null else 0
	var can_refuel := (built and gas_cnt > 0 and fuel < max_f - 0.01)
	_veh_fuel_lbl.text = "ТОПЛИВО: %d / %d (Бензин в рюкзаке: %d)" % [int(fuel), int(max_f), gas_cnt]
	_veh_fuel_fill.anchor_right = clampf(fuel / maxf(1.0, max_f), 0.0, 1.0)
	_veh_refuel_btn.text = "ЗАПРАВИТЬ (+25)" if built else "ЗАПРАВКА ПОСЛЕ СБОРКИ"
	_veh_refuel_btn.disabled = not can_refuel
	_veh_refuel_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
		Color(0.11, 0.42, 0.40, 0.96) if can_refuel else Color(0.16, 0.19, 0.18, 0.88),
		Color(0.28, 0.86, 0.82, 0.95) if can_refuel else Color(0.32, 0.36, 0.35, 0.78),
		2 if can_refuel else 1, 2
	))

	var zone_names := "Болота, Ясеневая роща" if is_atv else "Песчаный карьер, Мёртвый остров"
	_veh_unlocks_lbl.text = ("Открытые локации: " if built else "Разблокирует локации: ") + zone_names
