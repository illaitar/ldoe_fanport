class_name GlobalMapView
extends Control
## 1-to-1 LDOE 2D Global Map HUD overlay matching prefab_Map_UI:
## Top-left Energy bar (with Icon_Energy + regen timer + Horde timer), circular location map pins,
## Bottom full-width panoramic preview bar (no card covering pins!) with Walk / Run / Cancel / Enter.

signal enter_location(loc_id: String)

var map_world: GlobalMapWorld = null
var _energy_lbl: Label = null
var _energy_bar_fill: ColorRect = null
var _energy_timer_lbl: Label = null
var _pins_layer: Control = null
var _pins: Dictionary = {} # loc_id -> Control
var _card_img: TextureRect = null
var _card_title: Label = null
var _card_desc: Label = null
var _danger_row: HBoxContainer = null
var _walk_btn: Button = null
var _run_btn: Button = null
var _cancel_btn: Button = null
var _enter_btn: Button = null
var _travel_pill: PanelContainer = null
var _travel_lbl: Label = null
var _selected_loc: String = ""


func _ready() -> void:
	name = "GlobalMapView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	visible = false
	_build_ui()


func bind_map(world: GlobalMapWorld) -> void:
	map_world = world
	visible = (world != null)
	if world != null:
		_rebuild_pins()
		select_location(WorldState.last_playable_location_id)


func _build_ui() -> void:
	_pins_layer = Control.new()
	_pins_layer.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_pins_layer.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_pins_layer)

	# 1. Top-left Panel_Energy (1-to-1 with LDOE prefab_Map_UI/Root/Panel_Energy!)
	var e_root := Control.new()
	e_root.position = Vector2(22, 16)
	e_root.size = Vector2(280, 68)
	e_root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(e_root)

	var e_ic := TextureRect.new()
	e_ic.position = Vector2(0, 2); e_ic.size = Vector2(26, 26)
	UiSpriteHelper.apply_sprite(e_ic, "Icon_Energy")
	e_root.add_child(e_ic)

	_energy_lbl = Label.new()
	_energy_lbl.text = "180 / 200"
	_energy_lbl.position = Vector2(30, 0); _energy_lbl.size = Vector2(180, 30)
	_energy_lbl.add_theme_font_size_override("font_size", 22)
	_energy_lbl.add_theme_color_override("font_color", Color(0.98, 0.96, 0.90))
	_energy_lbl.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
	_energy_lbl.add_theme_constant_override("outline_size", 3)
	if UiSpriteHelper.font_bold() != null:
		_energy_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	e_root.add_child(_energy_lbl)

	var eb_bg := ColorRect.new()
	eb_bg.position = Vector2(0, 32); eb_bg.size = Vector2(260, 9)
	eb_bg.color = Color(0.08, 0.09, 0.08, 0.80)
	e_root.add_child(eb_bg)
	_energy_bar_fill = ColorRect.new()
	_energy_bar_fill.position = Vector2(1, 1); _energy_bar_fill.size = Vector2(258, 7)
	_energy_bar_fill.color = Color(0.96, 0.76, 0.16, 1.0)
	eb_bg.add_child(_energy_bar_fill)

	_energy_timer_lbl = Label.new()
	_energy_timer_lbl.position = Vector2(0, 46); _energy_timer_lbl.size = Vector2(260, 20)
	_energy_timer_lbl.add_theme_font_size_override("font_size", 13)
	_energy_timer_lbl.add_theme_color_override("font_color", Color(0.94, 0.92, 0.84, 0.92))
	_energy_timer_lbl.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
	_energy_timer_lbl.add_theme_constant_override("outline_size", 2)
	e_root.add_child(_energy_timer_lbl)

	# 2. Top-center Travel Countdown Pill
	_travel_pill = PanelContainer.new()
	_travel_pill.anchor_left = 0.5; _travel_pill.anchor_right = 0.5
	_travel_pill.offset_left = -180; _travel_pill.offset_right = 180
	_travel_pill.offset_top = 18; _travel_pill.offset_bottom = 58
	_travel_pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.16, 0.14, 0.92), Color(0.28, 0.88, 0.72), 2, 18))
	_travel_pill.visible = false
	add_child(_travel_pill)
	_travel_lbl = Label.new()
	_travel_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_travel_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_travel_lbl.add_theme_font_size_override("font_size", 18)
	if UiSpriteHelper.font_bold() != null:
		_travel_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_travel_pill.add_child(_travel_lbl)

	# 3. Bottom full-width Panel_Bottom matching prefab_Map_UI (NEVER overlaps map pins!)
	var bot_bg := ColorRect.new()
	bot_bg.anchor_left = 0.0; bot_bg.anchor_right = 1.0
	bot_bg.anchor_top = 1.0; bot_bg.anchor_bottom = 1.0
	bot_bg.offset_top = -124.0; bot_bg.offset_bottom = 0.0
	bot_bg.color = Color(0.09, 0.11, 0.10, 0.90)
	add_child(bot_bg)

	var bot_line := ColorRect.new()
	bot_line.anchor_left = 0.0; bot_line.anchor_right = 1.0
	bot_line.anchor_top = 1.0; bot_line.anchor_bottom = 1.0
	bot_line.offset_top = -126.0; bot_line.offset_bottom = -124.0
	bot_line.color = Color(0.84, 0.78, 0.60, 0.35)
	bot_line.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(bot_line)

	var hbox := HBoxContainer.new()
	hbox.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	hbox.offset_left = 20; hbox.offset_right = -20; hbox.offset_top = 12; hbox.offset_bottom = -12
	hbox.add_theme_constant_override("separation", 18)
	bot_bg.add_child(hbox)

	# Panoramic preview image
	var img_frame := PanelContainer.new()
	img_frame.custom_minimum_size = Vector2(236, 98)
	img_frame.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.08, 0.07), Color(0.45, 0.50, 0.44, 0.8), 1, 4))
	hbox.add_child(img_frame)
	_card_img = TextureRect.new()
	_card_img.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	img_frame.add_child(_card_img)

	# Center text: Title + colored danger skulls + description
	var info := VBoxContainer.new()
	info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	info.alignment = BoxContainer.ALIGNMENT_CENTER
	info.add_theme_constant_override("separation", 4)
	hbox.add_child(info)

	var trow := HBoxContainer.new()
	trow.add_theme_constant_override("separation", 10)
	info.add_child(trow)
	_card_title = Label.new()
	_card_title.add_theme_font_size_override("font_size", 24)
	_card_title.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_card_title.add_theme_font_override("font", UiSpriteHelper.font_bold())
	trow.add_child(_card_title)
	_danger_row = HBoxContainer.new()
	_danger_row.add_theme_constant_override("separation", 4)
	trow.add_child(_danger_row)

	_card_desc = Label.new()
	_card_desc.autowrap_mode = TextServer.AUTOWRAP_WORD
	_card_desc.add_theme_font_size_override("font_size", 15)
	_card_desc.add_theme_color_override("font_color", Color(0.82, 0.86, 0.82))
	info.add_child(_card_desc)

	# Right action buttons: WALK / RUN / CANCEL / ENTER
	var btns := HBoxContainer.new()
	btns.alignment = BoxContainer.ALIGNMENT_END
	btns.add_theme_constant_override("separation", 10)
	hbox.add_child(btns)
	_walk_btn = _make_btn("ИДТИ", Color(0.20, 0.48, 0.36), func() -> void: _start_travel(false))
	_run_btn = _make_btn("БЕЖАТЬ", Color(0.78, 0.50, 0.14), func() -> void: _start_travel(true))
	_cancel_btn = _make_btn("ОТМЕНА", Color(0.62, 0.24, 0.20), func() -> void: WorldState.cancel_travel(); select_location(_selected_loc))
	_enter_btn = _make_btn("ВОЙТИ", Color(0.16, 0.58, 0.46), func() -> void: enter_location.emit(_selected_loc))
	btns.add_child(_walk_btn)
	btns.add_child(_run_btn)
	btns.add_child(_cancel_btn)
	btns.add_child(_enter_btn)


func _rebuild_pins() -> void:
	for ch in _pins_layer.get_children():
		ch.queue_free()
	_pins.clear()
	for lid in ConfigDB.locations.keys():
		var ld := ConfigDB.get_location(str(lid))
		var danger := int(ld.get("danger", 0))
		var col := Color(0.22, 0.66, 0.42) if danger <= 1 else (Color(0.84, 0.64, 0.16) if danger == 2 else Color(0.86, 0.24, 0.20))
		var icon_nm := "Map_IconHome" if str(lid) == "home_base" else ("Map_IconEvent" if str(lid) in ["airdrop", "trader"] else "Map_IconZombie")

		var wrap := VBoxContainer.new()
		wrap.alignment = BoxContainer.ALIGNMENT_CENTER
		wrap.add_theme_constant_override("separation", 2)
		wrap.mouse_filter = Control.MOUSE_FILTER_IGNORE

		var circle := Button.new()
		circle.custom_minimum_size = Vector2(36, 36)
		circle.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
		circle.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.13, 0.90), col, 2, 18))
		circle.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(col.darkened(0.35), col.lightened(0.2), 2, 18))
		var cic := TextureRect.new()
		cic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		cic.offset_left = 6; cic.offset_top = 6; cic.offset_right = -6; cic.offset_bottom = -6
		cic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_sprite(cic, icon_nm)
		circle.add_child(cic)
		wrap.add_child(circle)

		var lbl_btn := Button.new()
		lbl_btn.text = str(ld.get("name", lid))
		lbl_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.84), col, 1, 8))
		lbl_btn.add_theme_font_size_override("font_size", 13)
		if UiSpriteHelper.font_bold() != null:
			lbl_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
		wrap.add_child(lbl_btn)

		var loc_key := str(lid)
		circle.pressed.connect(func() -> void: select_location(loc_key))
		lbl_btn.pressed.connect(func() -> void: select_location(loc_key))
		_pins_layer.add_child(wrap)
		_pins[loc_key] = wrap


func select_location(loc_id: String) -> void:
	_selected_loc = loc_id
	var ld := ConfigDB.get_location(loc_id)
	if ld.is_empty():
		return
	_card_title.text = str(ld.get("name", loc_id))
	_card_desc.text = str(ld.get("desc", ""))
	UiSpriteHelper.apply_sprite(_card_img, str(ld.get("preview_sprite", "")))

	for ch in _danger_row.get_children():
		ch.queue_free()
	var danger := int(ld.get("danger", 0))
	var dcol := Color(0.32, 0.84, 0.44) if danger <= 1 else (Color(0.95, 0.76, 0.18) if danger == 2 else Color(0.95, 0.28, 0.22))
	for _s in range(danger):
		var sk := TextureRect.new()
		sk.custom_minimum_size = Vector2(22, 22)
		if not UiSpriteHelper.apply_sprite(sk, "Image_Danger"):
			UiSpriteHelper.apply_sprite(sk, "Map_IconZombie")
		sk.modulate = dcol
		_danger_row.add_child(sk)

	var cur_loc := WorldState.last_playable_location_id
	var here := (loc_id == cur_loc) and not WorldState.travel_active
	_enter_btn.visible = here
	_cancel_btn.visible = WorldState.travel_active
	_walk_btn.visible = (not here) and (not WorldState.travel_active)
	_run_btn.visible = (not here) and (not WorldState.travel_active)
	if not here and map_world != null:
		var dist := map_world.get_distance_between(cur_loc, loc_id)
		var st := WorldState.calc_travel_stats(dist)
		_walk_btn.text = "%s (%dс)" % [AssetRegistry.tr_i2("ui_globalmap_walk_btn", "ИДТИ").to_upper(), int(st["walk_sec"])]
		_run_btn.text = "%s (%d ⚡)" % [AssetRegistry.tr_i2("ui_globalmap_run_btn", "БЕЖАТЬ").to_upper(), int(st["energy_cost"])]
		map_world.set_route_preview(cur_loc, loc_id)


func _start_travel(run_mode: bool) -> void:
	if map_world == null or _selected_loc.is_empty():
		return
	var dist := map_world.get_distance_between(WorldState.last_playable_location_id, _selected_loc)
	WorldState.current_location_id = WorldState.last_playable_location_id
	WorldState.start_travel(_selected_loc, run_mode, dist)
	select_location(_selected_loc)


func _process(_delta: float) -> void:
	if not visible or map_world == null or map_world.map_camera == null:
		return
	_energy_lbl.text = "%d / %d" % [int(WorldState.energy), WorldState.MAX_ENERGY]
	_energy_bar_fill.size.x = 258.0 * clampf(WorldState.energy / float(WorldState.MAX_ENERGY), 0.0, 1.0)
	_energy_timer_lbl.text = "Бункер «Альфа»: %s" % WorldState.get_bunker_reset_remaining_str()
	_travel_pill.visible = WorldState.travel_active
	if WorldState.travel_active:
		var dest_name := str(ConfigDB.get_location(WorldState.travel_to).get("name", WorldState.travel_to))
		_travel_lbl.text = "В пути к «%s»: %.1f с" % [dest_name, WorldState.travel_remaining]
	elif _selected_loc == WorldState.last_playable_location_id and not _enter_btn.visible:
		select_location(_selected_loc)

	var cam := map_world.map_camera
	var vp_h := get_viewport_rect().size.y
	for lid in _pins.keys():
		var w := _pins[lid] as Control
		var wp := map_world.get_location_pos(str(lid)) + Vector3(0.0, 1.3, 0.0)
		if not cam.is_position_behind(wp):
			var sp := cam.unproject_position(wp)
			# Hide pins that would collide with bottom panoramic bar
			w.visible = (sp.y < vp_h - 134.0 and sp.y > 42.0)
			w.position = sp - Vector2(w.size.x * 0.5, w.size.y)
		else:
			w.visible = false


func _make_btn(txt: String, col: Color, cb: Callable) -> Button:
	var b := Button.new()
	b.text = txt
	b.custom_minimum_size = Vector2(142, 54)
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(col, col.lightened(0.25), 2, 6))
	b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(col.lightened(0.12), Color.WHITE, 2, 6))
	b.add_theme_font_size_override("font_size", 17)
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b
