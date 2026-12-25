class_name GlobalMapView
extends Control
## 1-to-1 LDOE 1.55.2 Global Map UI built directly from real APK prefabs:
##   - dd0ea0037a5a5d52f72be0d7a6ccca68/Map_UI (Vignette, Panel_Energy, Panel_Bottom, TopPanel, CurrencyPanel)
##   - d5cabb074c03e75ddcb7f8b2c3e639b6/GoToDialogNew (Location preview, Danger skulls, ButtonGoIn, ButtonWalk, ButtonRun)
## Plus clickable 3D-projected location pins & live Travel Progress / Boost / Cancel bar!

signal enter_location(loc_id: String)

const MAP_UI_PREFAB: String = "dd0ea0037a5a5d52f72be0d7a6ccca68/Map_UI"
const GOTO_PREFAB: String = "d5cabb074c03e75ddcb7f8b2c3e639b6/GoToDialogNew"

var map_world: GlobalMapWorld = null
var _pins_layer: Control = null
var _pins: Dictionary = {} # loc_id -> Control
var _hover_tip: PanelContainer = null
var _hover_lbl: Label = null
var _hovered_loc: String = ""

# Map_UI bound widgets
var _map_ui_built: UnityUiBuilder.BuiltUi = null
var _energy_bar: Control = null
var _energy_bar_max_w: float = 200.0
var _energy_txt: Label = null
var _energy_timer: Label = null
var _fuel_panel: Control = null
var _fuel_txt: Label = null
var _fuel_bar: Control = null
var _coins_txt: Label = null
var _loc_status_lbl: Label = null
var _loc_name_lbl: Label = null

# Active Travel floating bar (Walk -> Boost to Run / Cancel)
var _travel_bar: PanelContainer = null
var _travel_lbl: Label = null
var _boost_btn: Button = null
var _cancel_btn: Button = null

# GoToDialogNew bound widgets
var _goto_built: UnityUiBuilder.BuiltUi = null
var _goto_root: Control = null
var _goto_energy_bar: Control = null
var _goto_energy_txt: Label = null
var _goto_energy_timer: Label = null
var _goto_coins_txt: Label = null
var _goto_art: TextureRect = null
var _goto_title: Label = null
var _goto_skulls: Array[Control] = []
var _goto_desc: Label = null
var _goto_fulldrop: Control = null
var _goto_loot_container: Control = null
var _goto_notify: Control = null
var _goto_notify_lbl: Label = null
var _goto_btn_enter: Control = null
var _goto_btns_panel: Control = null
var _goto_btn_ride: Control = null
var _goto_btn_run: Control = null
var _goto_btn_walk: Control = null
var _goto_ride_cost_lbl: Label = null
var _goto_ride_time_lbl: Label = null
var _goto_run_cost_lbl: Label = null
var _goto_run_time_lbl: Label = null
var _goto_walk_time_lbl: Label = null
var _goto_fuel_panel: Control = null
var _goto_fuel_txt: Label = null
var _goto_fuel_bar: Control = null
var _goto_loot_grid: HBoxContainer = null
var _goto_loot_hdr: Label = null
var _goto_info_card: PanelContainer = null
var _goto_info_lbl: Label = null
var _goto_prep_card: PanelContainer = null
var _goto_prep_lbl: Label = null

var _selected_loc: String = ""
var _dialog_open: bool = false


func _ready() -> void:
	name = "GlobalMapView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	visible = false
	_build_pins_layer()
	_build_map_ui()
	_build_travel_bar()
	_build_goto_dialog()
	EventBus.travel_arrived.connect(_on_travel_arrived)


func bind_map(world: GlobalMapWorld) -> void:
	map_world = world
	visible = (world != null)
	close_location_dialog()
	if world != null:
		_rebuild_pins()
		_selected_loc = WorldState.last_playable_location_id
		world.set_route_preview("", "")
		_update_hud_labels()


func open_location_dialog(loc_id: String) -> void:
	var ld := ConfigDB.get_location(loc_id)
	if ld.is_empty():
		return
	_selected_loc = loc_id
	_dialog_open = true
	if map_world != null:
		map_world.focus_on_location(loc_id, true, true)
		if loc_id != WorldState.last_playable_location_id:
			map_world.set_route_preview(WorldState.last_playable_location_id, loc_id)
		else:
			map_world.set_route_preview("", "")
	if _map_ui_built != null and _map_ui_built.root != null:
		_map_ui_built.root.visible = false
	if _goto_root != null:
		_goto_root.visible = true
	InputHub.set_gameplay_blocked(true)
	_refresh_goto_dialog()


func close_location_dialog() -> void:
	_dialog_open = false
	if _goto_root != null:
		_goto_root.visible = false
	if _map_ui_built != null and _map_ui_built.root != null:
		_map_ui_built.root.visible = true
	if visible:
		InputHub.set_gameplay_blocked(false)
	if map_world != null:
		map_world.focus_on_location(WorldState.last_playable_location_id, false, false)
		if not WorldState.travel_active:
			map_world.set_route_preview("", "")


func is_location_dialog_open() -> bool:
	return _dialog_open and _goto_root != null and _goto_root.visible


func _build_pins_layer() -> void:
	_pins_layer = Control.new()
	_pins_layer.name = "PinsLayer"
	_pins_layer.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_pins_layer.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_pins_layer)

	_hover_tip = PanelContainer.new()
	_hover_tip.name = "PinHoverTooltip"
	_hover_tip.visible = false
	_hover_tip.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_hover_tip.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.11, 0.11, 0.90), Color(0.75, 0.80, 0.78, 0.45), 1, 4))
	var hm := MarginContainer.new()
	hm.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hm.add_theme_constant_override("margin_left", 10); hm.add_theme_constant_override("margin_right", 10)
	hm.add_theme_constant_override("margin_top", 4); hm.add_theme_constant_override("margin_bottom", 4)
	_hover_tip.add_child(hm)
	_hover_lbl = Label.new()
	_hover_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_hover_lbl.add_theme_font_size_override("font_size", 14)
	_hover_lbl.add_theme_color_override("font_color", Color(0.96, 0.98, 0.95))
	if UiSpriteHelper.font_bold() != null:
		_hover_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hm.add_child(_hover_lbl)
	add_child(_hover_tip)


func _build_map_ui() -> void:
	_map_ui_built = UnityUiBuilder.build_from_pack(
		MAP_UI_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		false,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _map_ui_built == null or _map_ui_built.root == null:
		return
	var root := _map_ui_built.root
	root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(root)

	# Keep Vignette and passive layers non-blocking so 3D map drag & pin clicks work everywhere!
	_set_subtree_mouse_ignore(root)

	# Hide unused live-service / social / monetization clutter & stale badge counters from Map_UI
	for hide_nm in [
		"ButtonSubscription", "Danger", "MoneyEvents", "Button_Offer", "Button_GrowthFund",
		"Button_DailyLogin", "ImgSeparator", "Button_Tournament(Unused)", "Button_Event(Unused)",
		"GoToSquad", "ImageConteiner", "Button_Chat", "Button_Social", "Danger_GrowthFundTest",
		"ImgSeparator (2)", "Events", "ImgSeparator (1)", "Button_EndGameShop", "Button_Season",
		"Button_Calendar", "Button_Acts", "Button_Store", "Button_Inbox", "ButtonSwitchCharacters",
		"GroupAndQuestsContainer", "ButtonStore", "Notification", "ShortcutTip",
	]:
		var arr: Variant = _map_ui_built.by_name.get(hide_nm, [])
		if arr is Array:
			for n_v in (arr as Array):
				if n_v is Control:
					(n_v as Control).visible = false

	# Keep TopPanel Gear icon cleanly inside right margin with subtle dark circular backdrop for readability on grass!
	var top_p := _map_ui_built.find_first("TopPanel")
	if top_p != null:
		top_p.offset_right -= 22.0
		top_p.offset_left -= 22.0
	var set_ctrl0 := _map_ui_built.find_first("Button_Settings")
	if set_ctrl0 != null:
		var sbg := Panel.new()
		sbg.name = "SettingsScrim"
		sbg.anchor_left = 0.5; sbg.anchor_right = 0.5
		sbg.anchor_top = 0.5; sbg.anchor_bottom = 0.5
		sbg.offset_left = -24.0; sbg.offset_right = 24.0
		sbg.offset_top = -24.0; sbg.offset_bottom = 24.0
		sbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		var ssb := StyleBoxFlat.new()
		ssb.bg_color = Color(0.06, 0.08, 0.08, 0.62)
		ssb.set_corner_radius_all(24)
		sbg.add_theme_stylebox_override("panel", ssb)
		set_ctrl0.add_child(sbg)
		set_ctrl0.move_child(sbg, 0)

	# Bind Panel_Energy (with subtle dark translucent pill backdrop so "Энергия / 200" never clashes with islands/water!)
	var pe := _map_ui_built.find_first("Panel_Energy")
	if pe != null:
		_add_energy_scrim(pe)
		_energy_bar = UnityUiBuilder.find_node(pe, "Energy_Bar")
		if _energy_bar != null:
			_energy_bar_max_w = maxf(120.0, _energy_bar.offset_right - _energy_bar.offset_left)
		var img_wrap := UnityUiBuilder.find_node(pe, "Image")
		if img_wrap != null:
			_energy_txt = UnityUiBuilder.find_label(img_wrap)
		_energy_timer = UnityUiBuilder.find_node(pe, "Timer") as Label
		if _energy_timer != null:
			_energy_timer.anchor_left = 0.0; _energy_timer.anchor_right = 1.0
			_energy_timer.offset_left = 0.0; _energy_timer.offset_right = 140.0
			_energy_timer.offset_top += 6.0; _energy_timer.offset_bottom += 6.0
			_energy_timer.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
			_style_map_outline_label(_energy_timer)
		var elbl := UnityUiBuilder.find_node(pe, "Label") as Label
		if elbl != null:
			elbl.text = AssetRegistry.tr_i2("ui_globalmap_energy", "Энергия")
			_style_map_outline_label(elbl)
		_style_map_outline_label(_energy_txt)

	# Bind Panel_Fuel (shown when Chopper is built!)
	_fuel_panel = _map_ui_built.find_first("Panel_Fuel")
	if _fuel_panel != null:
		_fuel_bar = UnityUiBuilder.find_node(_fuel_panel, "Fuel_Bar")
		var fimg := UnityUiBuilder.find_node(_fuel_panel, "Image")
		if fimg != null:
			_fuel_txt = UnityUiBuilder.find_label(fimg)
		if _fuel_txt == null:
			_fuel_txt = UnityUiBuilder.find_label(_fuel_panel)
		_fuel_panel.visible = WorldState.chopper_built

	# Bind CurrencyPanel (hide faint decorative BG line inside Content underneath coins!)
	var cp := _map_ui_built.find_first("CurrencyPanel")
	if cp != null:
		cp.offset_top += 6.0
		cp.offset_bottom += 6.0
		_coins_txt = UnityUiBuilder.find_node(cp, "Count") as Label
		_style_map_outline_label(_coins_txt)
		var cp_bg := UnityUiBuilder.find_node(cp, "BG")
		if cp_bg != null:
			cp_bg.visible = false

	# Bind TopPanel -> Button_Settings
	var set_ctrl := _map_ui_built.find_first("Button_Settings")
	var set_btn := _enable_interactive_button(set_ctrl)
	if set_btn != null:
		set_btn.pressed.connect(func() -> void: InputHub.emit_action("toggle_settings"))

	# Bind Panel_Bottom -> Panel_Location, Button_Craft, Button_Backpack
	var ploc := _map_ui_built.find_first("Panel_Location")
	if ploc != null:
		_loc_status_lbl = UnityUiBuilder.find_node(ploc, "LabelLocation") as Label
		var ldest := UnityUiBuilder.find_node(ploc, "LabelDestination")
		if ldest != null:
			ldest.visible = false
		_loc_name_lbl = UnityUiBuilder.find_node(ploc, "Location") as Label
		var ploc_btn := _enable_interactive_button(ploc)
		if ploc_btn != null:
			ploc_btn.pressed.connect(func() -> void:
				var target := WorldState.travel_to if WorldState.travel_active else WorldState.last_playable_location_id
				open_location_dialog(target)
			)

	# Reposition Panel_Bottom/Content/Buttons snug to right edge & vertically centered!
	var pb_btns := _map_ui_built.find_first("Buttons")
	if pb_btns != null:
		pb_btns.anchor_left = 1.0; pb_btns.anchor_right = 1.0
		pb_btns.anchor_top = 0.5; pb_btns.anchor_bottom = 0.5
		pb_btns.offset_left = -168.0; pb_btns.offset_right = -24.0
		pb_btns.offset_top = -28.0; pb_btns.offset_bottom = 28.0
		if pb_btns is HBoxContainer:
			(pb_btns as HBoxContainer).alignment = BoxContainer.ALIGNMENT_END
			(pb_btns as HBoxContainer).add_theme_constant_override("separation", 18)

	var craft_ctrl := _map_ui_built.find_first("Button_Craft")
	if craft_ctrl != null:
		craft_ctrl.custom_minimum_size = Vector2(56.0, 56.0)
	var craft_btn := _enable_interactive_button(craft_ctrl)
	if craft_btn != null:
		craft_btn.pressed.connect(func() -> void: InputHub.emit_action("toggle_craft"))

	var bag_ctrl := _map_ui_built.find_first("Button_Backpack")
	if bag_ctrl != null:
		bag_ctrl.custom_minimum_size = Vector2(56.0, 56.0)
	var bag_btn := _enable_interactive_button(bag_ctrl)
	if bag_btn != null:
		bag_btn.pressed.connect(func() -> void: InputHub.emit_action("toggle_inventory"))


func _build_travel_bar() -> void:
	_travel_bar = PanelContainer.new()
	_travel_bar.name = "ActiveTravelBar"
	_travel_bar.anchor_left = 0.5; _travel_bar.anchor_right = 0.5
	_travel_bar.offset_left = -290; _travel_bar.offset_right = 290
	_travel_bar.offset_top = 16; _travel_bar.offset_bottom = 66
	_travel_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.13, 0.12, 0.94), Color(0.28, 0.86, 0.78, 0.92), 2, 4))
	_travel_bar.visible = false
	add_child(_travel_bar)

	var hb := HBoxContainer.new()
	hb.alignment = BoxContainer.ALIGNMENT_CENTER
	hb.add_theme_constant_override("separation", 12)
	_travel_bar.add_child(hb)

	_travel_lbl = Label.new()
	_travel_lbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_travel_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_travel_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_travel_lbl.add_theme_font_size_override("font_size", 17)
	_travel_lbl.add_theme_color_override("font_color", Color(0.96, 0.98, 0.94))
	if UiSpriteHelper.font_bold() != null:
		_travel_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hb.add_child(_travel_lbl)

	_boost_btn = Button.new()
	_boost_btn.text = "БЕЖАТЬ (⚡10)"
	_boost_btn.custom_minimum_size = Vector2(146, 38)
	_boost_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.84, 0.52, 0.12, 0.96), Color(1.0, 0.82, 0.36), 2, 3))
	_boost_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.94, 0.60, 0.16, 1.0), Color.WHITE, 2, 3))
	_boost_btn.add_theme_font_size_override("font_size", 15)
	if UiSpriteHelper.font_bold() != null:
		_boost_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_boost_btn.pressed.connect(func() -> void:
		if WorldState.boost_active_travel():
			AudioHub.play_sfx("audio_sounds_terminal_click", -4.0)
			_update_hud_labels()
	)
	hb.add_child(_boost_btn)

	_cancel_btn = Button.new()
	_cancel_btn.text = "ОТМЕНА"
	_cancel_btn.custom_minimum_size = Vector2(96, 38)
	_cancel_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.58, 0.20, 0.18, 0.95), Color(0.92, 0.42, 0.36), 1, 3))
	_cancel_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.72, 0.24, 0.22, 1.0), Color.WHITE, 1, 3))
	_cancel_btn.add_theme_font_size_override("font_size", 15)
	if UiSpriteHelper.font_bold() != null:
		_cancel_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_cancel_btn.pressed.connect(func() -> void:
		WorldState.cancel_travel()
		if map_world != null:
			map_world.set_route_preview("", "")
		_update_hud_labels()
	)
	hb.add_child(_cancel_btn)


func _build_goto_dialog() -> void:
	_goto_built = UnityUiBuilder.build_from_pack(
		GOTO_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _goto_built == null or _goto_built.root == null:
		return
	_goto_root = _goto_built.root
	# CRITICAL: GoToDialogNew/Root has active=False in APK prefab; activate_dialog makes Root visible!
	UnityUiBuilder.activate_dialog(_goto_root)
	_goto_root.visible = false
	add_child(_goto_root)

	# Hide unused panels in GoToDialogNew (keep Panel_Fuel & ButtonRide bound for Chopper!)
	for hide_nm in [
		"LockedPanel", "ButtonSkip", "DefencePanel",
		"WeatherPanel", "AutoPassingButtons", "Buttons", "BossPanel", "QuestPanel",
		"RewardsPanel", "GuaranteedTitle", "GuaranteedRewards", "OptionalTitle", "OptionalRewards",
		"ButtonStore",
	]:
		var n := _goto_built.find_first(hide_nm)
		if n != null:
			n.visible = false

	# Click background or X button to close GoToDialogNew
	var bg_btn := UnityUiBuilder.get_button(_goto_built.find_first("Background"))
	if bg_btn != null:
		bg_btn.pressed.connect(close_location_dialog)
	var close_ctrl := _goto_built.find_first("ButtonCloseSmall")
	if close_ctrl != null:
		var cbg := Panel.new()
		cbg.name = "CloseBgPill"
		cbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		cbg.offset_left = 6; cbg.offset_top = 6; cbg.offset_right = -6; cbg.offset_bottom = -6
		cbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		cbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.78), Color(0.42, 0.48, 0.45, 0.55), 1, 4))
		close_ctrl.add_child(cbg)
		close_ctrl.move_child(cbg, 0)
	var close_btn := UnityUiBuilder.get_button(close_ctrl)
	if close_btn != null:
		close_btn.pressed.connect(close_location_dialog)

	# Mirror top-left ParametersContainer energy + coins (with dark translucent scrim for crisp readability!)
	var pc := _goto_built.find_first("ParametersContainer")
	if pc != null:
		var pe := UnityUiBuilder.find_node(pc, "Panel_Energy")
		if pe != null:
			_add_energy_scrim(pe)
			_goto_energy_bar = UnityUiBuilder.find_node(pe, "Energy_Bar")
			var im := UnityUiBuilder.find_node(pe, "Image")
			if im != null:
				_goto_energy_txt = UnityUiBuilder.find_label(im)
			_goto_energy_timer = UnityUiBuilder.find_node(pe, "Timer") as Label
			if _goto_energy_timer != null:
				_goto_energy_timer.anchor_left = 0.0; _goto_energy_timer.anchor_right = 1.0
				_goto_energy_timer.offset_left = 0.0; _goto_energy_timer.offset_right = 140.0
				_goto_energy_timer.offset_top += 6.0; _goto_energy_timer.offset_bottom += 6.0
				_goto_energy_timer.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
		var cp := UnityUiBuilder.find_node(pc, "CurrencyPanel")
		if cp != null:
			cp.offset_top += 6.0
			cp.offset_bottom += 6.0
			_goto_coins_txt = UnityUiBuilder.find_node(cp, "Count") as Label
			_style_map_outline_label(_goto_coins_txt)
			var cp_bg2 := UnityUiBuilder.find_node(cp, "BG")
			if cp_bg2 != null:
				cp_bg2.visible = false
		_goto_fuel_panel = UnityUiBuilder.find_node(pc, "Panel_Fuel")
		if _goto_fuel_panel != null:
			_goto_fuel_bar = UnityUiBuilder.find_node(_goto_fuel_panel, "Fuel_Bar")
			var fim := UnityUiBuilder.find_node(_goto_fuel_panel, "Image")
			if fim != null:
				_goto_fuel_txt = UnityUiBuilder.find_label(fim)
			if _goto_fuel_txt == null:
				_goto_fuel_txt = UnityUiBuilder.find_label(_goto_fuel_panel)
			_goto_fuel_panel.visible = WorldState.chopper_built

	# InfoPanel nodes (opaque authentic LDOE dark olive-slate panel + possible loot preview!)
	var ip := _goto_built.find_first("InfoPanel")
	if ip != null:
		ip.self_modulate = Color(0.14, 0.17, 0.15, 1.0)
		var ip_bg := ColorRect.new()
		ip_bg.name = "SolidInfoBg"
		ip_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		ip_bg.color = Color(0.11, 0.14, 0.12, 0.98)
		ip_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
		ip.add_child(ip_bg)
		ip.move_child(ip_bg, 0)
		var art_c := UnityUiBuilder.find_node(ip, "ArtContainer")
		if art_c != null:
			_goto_art = UnityUiBuilder.find_node(art_c, "Image") as TextureRect
			var art_grad := UnityUiBuilder.find_node(art_c, "Gradient")
			if art_grad != null:
				art_grad.visible = false
			var scrim := ColorRect.new()
			scrim.anchor_left = 0.0; scrim.anchor_right = 1.0; scrim.anchor_top = 0.0; scrim.anchor_bottom = 0.42
			scrim.color = Color(0.06, 0.08, 0.07, 0.52)
			scrim.mouse_filter = Control.MOUSE_FILTER_IGNORE
			art_c.add_child(scrim)
		_goto_title = UnityUiBuilder.find_node(ip, "LocationName") as Label
		if _goto_title != null:
			_goto_title.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
			_goto_title.add_theme_constant_override("outline_size", 3)
		var tp := UnityUiBuilder.find_node(ip, "ThreatPanel")
		if tp != null:
			for ch in tp.get_children():
				if ch is Control:
					_goto_skulls.append(ch as Control)
		_goto_fulldrop = UnityUiBuilder.find_node(ip, "PanelFullDrop")
		if _goto_fulldrop != null:
			_goto_fulldrop.anchor_left = 0.0; _goto_fulldrop.anchor_right = 1.0
			_goto_fulldrop.anchor_top = 0.240; _goto_fulldrop.anchor_bottom = 0.296
			_goto_fulldrop.offset_left = 0.0; _goto_fulldrop.offset_right = 0.0
			_goto_fulldrop.offset_top = 0.0; _goto_fulldrop.offset_bottom = 0.0
			_goto_fulldrop.self_modulate = Color(0.50, 0.14, 0.12, 0.94)
			var fdl := UnityUiBuilder.find_label(_goto_fulldrop)
			if fdl != null:
				fdl.text = "При смерти здесь вещи будут утеряны!"
				fdl.autowrap_mode = TextServer.AUTOWRAP_WORD
				fdl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				fdl.add_theme_font_size_override("font_size", 14)
				fdl.add_theme_color_override("font_color", Color(1.0, 0.88, 0.82))
		var lc := UnityUiBuilder.find_node(ip, "LootContainer")
		_goto_loot_container = lc
		if lc != null:
			lc.anchor_left = 0.0; lc.anchor_right = 1.0
			lc.anchor_top = 0.245; lc.anchor_bottom = 1.0
			lc.offset_left = 0.0; lc.offset_right = 0.0
			lc.offset_top = 0.0; lc.offset_bottom = 0.0
			var gr := UnityUiBuilder.find_node(lc, "GradientRewards")
			if gr != null:
				gr.visible = false
			var lcont := UnityUiBuilder.find_node(lc, "Content")
			if lcont != null:
				lcont.anchor_left = 0.0; lcont.anchor_right = 1.0
				lcont.anchor_top = 0.0; lcont.anchor_bottom = 1.0
				lcont.offset_left = 22.0; lcont.offset_right = -22.0
				lcont.offset_top = 14.0; lcont.offset_bottom = -18.0
			_goto_desc = UnityUiBuilder.find_node(lc, "Description") as Label
			var loot_parent: Control = lcont if lcont != null else lc
			var info_vb := VBoxContainer.new()
			info_vb.name = "StructuredInfoCol"
			info_vb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			info_vb.add_theme_constant_override("separation", 12)
			loot_parent.add_child(info_vb)
			if _goto_desc != null:
				_goto_desc.reparent(info_vb, false)
				_goto_desc.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
				_goto_desc.size_flags_horizontal = Control.SIZE_EXPAND_FILL
				_goto_desc.add_theme_font_size_override("font_size", 16)
				_goto_desc.add_theme_color_override("font_color", Color(0.92, 0.95, 0.91))
			_goto_loot_hdr = Label.new()
			_goto_loot_hdr.text = "ВОЗМОЖНАЯ ДОБЫЧА"
			_goto_loot_hdr.add_theme_font_size_override("font_size", 13)
			_goto_loot_hdr.add_theme_color_override("font_color", Color(0.56, 0.80, 0.74))
			if UiSpriteHelper.font_bold() != null:
				_goto_loot_hdr.add_theme_font_override("font", UiSpriteHelper.font_bold())
			info_vb.add_child(_goto_loot_hdr)
			_goto_loot_grid = HBoxContainer.new()
			_goto_loot_grid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			_goto_loot_grid.alignment = BoxContainer.ALIGNMENT_BEGIN
			_goto_loot_grid.add_theme_constant_override("separation", 8)
			info_vb.add_child(_goto_loot_grid)

			_goto_info_card = PanelContainer.new()
			_goto_info_card.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			_goto_info_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.92), Color(0.24, 0.34, 0.30, 0.88), 1, 4))
			info_vb.add_child(_goto_info_card)
			var img_c := MarginContainer.new()
			img_c.add_theme_constant_override("margin_left", 14); img_c.add_theme_constant_override("margin_right", 14)
			img_c.add_theme_constant_override("margin_top", 12); img_c.add_theme_constant_override("margin_bottom", 12)
			_goto_info_card.add_child(img_c)
			_goto_info_lbl = Label.new()
			_goto_info_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
			_goto_info_lbl.add_theme_font_size_override("font_size", 14)
			_goto_info_lbl.add_theme_color_override("font_color", Color(0.84, 0.89, 0.85))
			if UiSpriteHelper.font_regular() != null:
				_goto_info_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
			img_c.add_child(_goto_info_lbl)

			_goto_prep_card = PanelContainer.new()
			_goto_prep_card.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			_goto_prep_card.size_flags_vertical = Control.SIZE_EXPAND_FILL
			_goto_prep_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.07, 0.09, 0.09, 0.86), Color(0.20, 0.30, 0.28, 0.82), 1, 4))
			info_vb.add_child(_goto_prep_card)
			var pm_c := MarginContainer.new()
			pm_c.add_theme_constant_override("margin_left", 14); pm_c.add_theme_constant_override("margin_right", 14)
			pm_c.add_theme_constant_override("margin_top", 12); pm_c.add_theme_constant_override("margin_bottom", 12)
			_goto_prep_card.add_child(pm_c)
			_goto_prep_lbl = Label.new()
			_goto_prep_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
			_goto_prep_lbl.add_theme_font_size_override("font_size", 14)
			_goto_prep_lbl.add_theme_color_override("font_color", Color(0.76, 0.84, 0.80))
			if UiSpriteHelper.font_regular() != null:
				_goto_prep_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
			pm_c.add_child(_goto_prep_lbl)

	# MapPanel action buttons: ButtonGoIn, ButtonRun, ButtonWalk
	var mp := _goto_built.find_first("MapPanel")
	if mp != null:
		_goto_notify = UnityUiBuilder.find_node(mp, "NotifyPanel")
		if _goto_notify != null:
			_goto_notify_lbl = UnityUiBuilder.find_label(_goto_notify)
			_goto_notify.visible = false

		_goto_btn_enter = UnityUiBuilder.find_node(mp, "ButtonGoIn")
		if _goto_btn_enter != null:
			# Align ButtonBodyImage & Label cleanly inside ButtonGoIn corner frame (zero bracket overhang!)
			var eroot0 := _goto_btn_enter.get_node_or_null("Root") as Control
			if eroot0 != null:
				eroot0.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				var ebody := eroot0.get_node_or_null("ButtonBodyImage") as Control
				if ebody != null:
					ebody.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					ebody.offset_left = 10.0; ebody.offset_right = -10.0
					ebody.offset_top = 8.0; ebody.offset_bottom = -8.0
			var elbl := UnityUiBuilder.find_node(_goto_btn_enter, "Label") as Label
			if elbl != null:
				elbl.text = AssetRegistry.tr_i2("ui_globalmap_enter", "ВОЙТИ").to_upper()
				elbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				elbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				elbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			_wire_goto_button(_goto_btn_enter, func() -> void:
				var target := _selected_loc
				close_location_dialog()
				enter_location.emit(target)
			)

		_goto_btns_panel = UnityUiBuilder.find_node(mp, "ButtonsPanel")
		if _goto_btns_panel != null:
			_goto_btn_ride = UnityUiBuilder.find_node(_goto_btns_panel, "ButtonRide")
			if _goto_btn_ride != null:
				var pr_r := UnityUiBuilder.find_node(_goto_btn_ride, "PriceRoot")
				if pr_r != null:
					_goto_ride_cost_lbl = UnityUiBuilder.find_node(pr_r, "Count") as Label
					var pic_r := UnityUiBuilder.find_node(pr_r, "Icon")
					if _goto_ride_cost_lbl != null:
						_goto_ride_cost_lbl.anchor_left = 0.0; _goto_ride_cost_lbl.anchor_right = 0.62
						_goto_ride_cost_lbl.anchor_top = 0.0; _goto_ride_cost_lbl.anchor_bottom = 1.0
						_goto_ride_cost_lbl.offset_left = 0; _goto_ride_cost_lbl.offset_right = 0; _goto_ride_cost_lbl.offset_top = 0; _goto_ride_cost_lbl.offset_bottom = 0
						_goto_ride_cost_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
						_goto_ride_cost_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
					if pic_r != null:
						pic_r.anchor_left = 0.66; pic_r.anchor_right = 0.96
						pic_r.anchor_top = 0.05; pic_r.anchor_bottom = 0.95
						pic_r.offset_left = 0; pic_r.offset_right = 0; pic_r.offset_top = 0; pic_r.offset_bottom = 0
				_goto_ride_time_lbl = UnityUiBuilder.find_node(_goto_btn_ride, "TimeDrive") as Label
				if _goto_ride_time_lbl == null:
					_goto_ride_time_lbl = UnityUiBuilder.find_node(_goto_btn_ride, "TimeRide") as Label
				var rtxt0 := UnityUiBuilder.find_node(_goto_btn_ride, "Text") as Label
				if rtxt0 != null:
					rtxt0.text = "Ехать"
					_style_map_outline_label(rtxt0)
				_style_map_outline_label(_goto_ride_time_lbl, true)
				_style_map_outline_label(_goto_ride_cost_lbl)
				_add_goto_btn_label_pill(_goto_btn_ride)
				_wire_goto_button(_goto_btn_ride, func() -> void: _start_travel(false, true))
				_goto_btn_ride.visible = WorldState.chopper_built

			var brun := UnityUiBuilder.find_node(_goto_btns_panel, "ButtonRun")
			_goto_btn_run = brun
			if brun != null:
				# Authentic LDoE amber-orange Run button (clearly distinct from teal Walk button!)
				var brun_bg := brun.get_node_or_null("BG") as Control
				if brun_bg != null:
					brun_bg.self_modulate = Color(1.0, 0.66, 0.14, 1.0)
				brun.anchor_left = 0.5; brun.anchor_right = 0.5
				brun.offset_left = -142.0; brun.offset_right = -12.0
				var pr := UnityUiBuilder.find_node(brun, "PriceRoot")
				if pr != null:
					_goto_run_cost_lbl = UnityUiBuilder.find_node(pr, "Count") as Label
					var pic := UnityUiBuilder.find_node(pr, "Icon")
					if _goto_run_cost_lbl != null:
						_goto_run_cost_lbl.anchor_left = 0.0; _goto_run_cost_lbl.anchor_right = 0.62
						_goto_run_cost_lbl.anchor_top = 0.0; _goto_run_cost_lbl.anchor_bottom = 1.0
						_goto_run_cost_lbl.offset_left = 0; _goto_run_cost_lbl.offset_right = 0; _goto_run_cost_lbl.offset_top = 0; _goto_run_cost_lbl.offset_bottom = 0
						_goto_run_cost_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
						_goto_run_cost_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
					if pic != null:
						pic.anchor_left = 0.66; pic.anchor_right = 0.96
						pic.anchor_top = 0.05; pic.anchor_bottom = 0.95
						pic.offset_left = 0; pic.offset_right = 0; pic.offset_top = 0; pic.offset_bottom = 0
				_goto_run_time_lbl = UnityUiBuilder.find_node(brun, "TimeRun") as Label
				var rtxt := UnityUiBuilder.find_node(brun, "Text") as Label
				if rtxt != null:
					rtxt.text = "Бежать"
					rtxt.add_theme_color_override("font_color", Color(1.0, 0.86, 0.34, 1.0))
					_style_map_outline_label(rtxt)
				_style_map_outline_label(_goto_run_time_lbl, true)
				_style_map_outline_label(_goto_run_cost_lbl)
				_add_goto_btn_label_pill(brun)
				_wire_goto_button(brun, func() -> void: _start_travel(true, false))

			var bwalk := UnityUiBuilder.find_node(_goto_btns_panel, "ButtonWalk")
			_goto_btn_walk = bwalk
			if bwalk != null:
				bwalk.anchor_left = 0.5; bwalk.anchor_right = 0.5
				bwalk.offset_left = 12.0; bwalk.offset_right = 142.0
				var iwalk := UnityUiBuilder.find_node(bwalk, "IconWalk")
				if iwalk != null:
					# APK sets scale=(-1, 1) with pivot (0.5, 0.5); reset Godot scale to (1, 1) and flip_h so it stays dead-center!
					iwalk.scale = Vector2.ONE
					if iwalk is TextureRect:
						(iwalk as TextureRect).flip_h = true
					iwalk.anchor_left = 0.5; iwalk.anchor_right = 0.5
					iwalk.anchor_top = 0.5; iwalk.anchor_bottom = 0.5
					iwalk.offset_left = -20.0; iwalk.offset_right = 20.0
					iwalk.offset_top = -30.0; iwalk.offset_bottom = 30.0
				_goto_walk_time_lbl = UnityUiBuilder.find_node(bwalk, "TimeWalk") as Label
				var wtxt := UnityUiBuilder.find_node(bwalk, "Text") as Label
				if wtxt != null:
					wtxt.text = "Идти"
					_style_map_outline_label(wtxt)
				_style_map_outline_label(_goto_walk_time_lbl, true)
				_add_goto_btn_label_pill(bwalk)
				_wire_goto_button(bwalk, func() -> void: _start_travel(false, false))
	_style_map_outline_label(_goto_energy_txt)
	_style_map_outline_label(_goto_fuel_txt)
	_style_map_outline_label(_goto_energy_timer)


func _refresh_goto_dialog() -> void:
	var ld := ConfigDB.get_location(_selected_loc)
	if ld.is_empty():
		return
	if _goto_title != null:
		_goto_title.text = str(ld.get("name", _selected_loc)).to_upper()
	if _goto_desc != null:
		_goto_desc.text = str(ld.get("desc", ""))
	_refresh_goto_loot_preview(_selected_loc, ld)
	if _goto_art != null:
		UiSpriteHelper.apply_sprite(_goto_art, str(ld.get("preview_sprite", "")))
		_goto_art.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_COVERED

	var danger := int(ld.get("danger", 0))
	var dcol := Color(0.32, 0.88, 0.44) if danger <= 1 else (Color(0.96, 0.78, 0.18) if danger == 2 else Color(0.95, 0.28, 0.22))
	for i in range(_goto_skulls.size()):
		_goto_skulls[i].visible = (i < danger)
		_goto_skulls[i].self_modulate = Color.WHITE
		_goto_skulls[i].modulate = dcol

	var show_fulldrop := (danger >= 2) and not (_selected_loc in WorldState.PERSISTENT_CORPSE_LOCATIONS)
	if _goto_fulldrop != null:
		_goto_fulldrop.visible = show_fulldrop
	if _goto_loot_container != null:
		_goto_loot_container.anchor_top = 0.302 if show_fulldrop else 0.245

	var cur_loc := WorldState.last_playable_location_id
	if cur_loc in ["sewers", "genesis_lab"] and _selected_loc == "port":
		cur_loc = "port"
	var here := (_selected_loc == cur_loc) and not WorldState.travel_active
	if _goto_btn_enter != null:
		_goto_btn_enter.visible = here
		var eroot := _goto_btn_enter.get_node_or_null("Root") as Control
		if eroot != null:
			eroot.visible = true
	if _goto_btns_panel != null:
		_goto_btns_panel.visible = (not here) and (not WorldState.travel_active)
	if _goto_notify != null:
		_goto_notify.visible = WorldState.travel_active
		if WorldState.travel_active and _goto_notify_lbl != null:
			_goto_notify_lbl.text = "Персонаж уже в пути"

	if not here and map_world != null:
		var dist := map_world.get_distance_between(cur_loc, _selected_loc)
		var st := WorldState.calc_travel_stats(dist)
		var has_bike := WorldState.chopper_built
		if _goto_btn_ride != null:
			_goto_btn_ride.visible = has_bike
			if has_bike:
				_goto_btn_ride.anchor_left = 0.5; _goto_btn_ride.anchor_right = 0.5
				_goto_btn_ride.anchor_top = 0.68; _goto_btn_ride.anchor_bottom = 0.68
				_goto_btn_ride.offset_left = -222.0; _goto_btn_ride.offset_right = -88.0
				_goto_btn_ride.offset_top = -54.0; _goto_btn_ride.offset_bottom = 54.0
		if _goto_btn_run != null:
			_goto_btn_run.anchor_left = 0.5; _goto_btn_run.anchor_right = 0.5
			_goto_btn_run.anchor_top = 0.68; _goto_btn_run.anchor_bottom = 0.68
			_goto_btn_run.offset_left = -65.0 if has_bike else -142.0
			_goto_btn_run.offset_right = 65.0 if has_bike else -12.0
			_goto_btn_run.offset_top = -54.0; _goto_btn_run.offset_bottom = 54.0
		if _goto_btn_walk != null:
			_goto_btn_walk.anchor_left = 0.5; _goto_btn_walk.anchor_right = 0.5
			_goto_btn_walk.anchor_top = 0.68; _goto_btn_walk.anchor_bottom = 0.68
			_goto_btn_walk.offset_left = 86.0 if has_bike else 12.0
			_goto_btn_walk.offset_right = 216.0 if has_bike else 142.0
			_goto_btn_walk.offset_top = -54.0; _goto_btn_walk.offset_bottom = 54.0
		if _goto_ride_cost_lbl != null:
			_goto_ride_cost_lbl.text = str(int(st["fuel_cost"]))
		if _goto_ride_time_lbl != null:
			_goto_ride_time_lbl.text = "%d с" % int(ceilf(float(st["ride_sec"])))
		if _goto_run_cost_lbl != null:
			_goto_run_cost_lbl.text = str(int(st["energy_cost"]))
		if _goto_run_time_lbl != null:
			_goto_run_time_lbl.text = "%d с" % int(ceilf(float(st["run_sec"])))
		if _goto_walk_time_lbl != null:
			_goto_walk_time_lbl.text = "%d с" % int(st["walk_sec"])


func _start_travel(run_mode: bool, ride_mode: bool = false) -> void:
	if map_world == null or _selected_loc.is_empty():
		return
	if not EndgameLocationZone.is_location_unlocked(_selected_loc):
		EventBus.toast_requested.emit("Сначала почините сторожевую вышку этого региона!")
		return
	if WorldState.endgame_vehicles != null:
		var vgate := WorldState.endgame_vehicles.can_travel_to(_selected_loc)
		if not bool(vgate.get("ok", true)):
			EventBus.toast_requested.emit(str(vgate.get("reason", "Требуется специальный транспорт!")))
			return
	var dist := map_world.get_distance_between(WorldState.last_playable_location_id, _selected_loc)
	var is_veh_zone := _selected_loc in ["swamp_marsh", "ash_grove", "sand_quarry", "dead_island"]
	var ok := false
	if is_veh_zone and WorldState.endgame_vehicles != null:
		# Consume ONLY ATV/Boat fuel (do not double-bill Chopper fuel or Player energy)
		if WorldState.endgame_vehicles.consume_travel_fuel(_selected_loc):
			var st := WorldState.calc_travel_stats(dist)
			WorldState.travel_from = WorldState.last_playable_location_id
			WorldState.travel_to = _selected_loc
			WorldState.travel_mode = "ride"
			WorldState.travel_total = float(st["ride_sec"])
			WorldState.travel_remaining = WorldState.travel_total
			WorldState.travel_active = true
			EventBus.world_state_changed.emit()
			ok = true
	else:
		ok = WorldState.start_travel(_selected_loc, run_mode, dist, ride_mode)
	if ok:
		close_location_dialog()
		_update_hud_labels()


func _on_travel_arrived(loc_id: String) -> void:
	if not visible:
		return
	_update_hud_labels()
	open_location_dialog(loc_id)


func _rebuild_pins() -> void:
	for ch in _pins_layer.get_children():
		ch.queue_free()
	_pins.clear()
	_hovered_loc = ""
	if _hover_tip != null:
		_hover_tip.visible = false
	for lid in ConfigDB.locations.keys():
		var lid_s := str(lid)
		if lid_s in ["sewers", "genesis_lab"]:
			continue
		if lid_s == "raid_base" and (WorldState.raid_sys == null or not WorldState.raid_sys.raid_base_unlocked):
			continue
		var ld := ConfigDB.get_location(lid_s)
		if bool(ld.get("requires_floppy", false)) and not WorldState.floppy_unlocked:
			continue
		if bool(ld.get("is_dynamic_event", false)):
			if WorldState.event_director == null or not WorldState.event_director.is_event_active(lid_s):
				continue

		var danger := int(ld.get("danger", 0))
		var is_hex := lid_s in ["home_base", "settlement", "raid_base"]
		var is_event := lid_s in ["airdrop", "trader", "rest_stop", "destroyed_convoy"]
		var tint := Color.WHITE
		var spr_nm := "Map_Point"
		if lid_s == "home_base":
			spr_nm = "Map_Base"
		elif lid_s == "settlement":
			spr_nm = "Map_Base_Settlement"
		elif lid_s == "raid_base":
			spr_nm = "Map_OtherBase"
		elif is_event:
			spr_nm = "Map_ButtonEvent"
		else:
			if lid_s in ["watchtower_north", "watchtower_east", "port"]:
				tint = Color(0.36, 0.74, 0.98, 1.0)
			elif danger <= 1:
				tint = Color(0.38, 0.86, 0.24, 1.0)
			elif danger == 2:
				tint = Color(0.95, 0.74, 0.16, 1.0)
			else:
				tint = Color(0.90, 0.26, 0.24, 1.0)

		var pin_sz := Vector2(46.0, 50.0) if is_hex else (Vector2(40.0, 48.0) if is_event else Vector2(38.0, 48.0))
		var pin := Button.new()
		pin.name = "Pin_" + lid_s
		pin.flat = true
		pin.focus_mode = Control.FOCUS_NONE
		pin.custom_minimum_size = pin_sz
		pin.size = pin_sz
		pin.mouse_default_cursor_shape = Control.CURSOR_POINTING_HAND

		# Subtle dark drop-shadow behind APK teardrop/hex sprite for crisp contrast on grass/sand/snow
		var sh := TextureRect.new()
		sh.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		sh.offset_left = 1.0; sh.offset_top = 2.0; sh.offset_right = 1.0; sh.offset_bottom = 2.0
		sh.mouse_filter = Control.MOUSE_FILTER_IGNORE
		sh.modulate = Color(0.0, 0.0, 0.0, 0.48)
		UiSpriteHelper.apply_sprite(sh, spr_nm)
		sh.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		pin.add_child(sh)

		var ic := TextureRect.new()
		ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		ic.modulate = tint
		UiSpriteHelper.apply_sprite(ic, spr_nm)
		ic.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		pin.add_child(ic)

		if is_event:
			var ex_ic := TextureRect.new()
			ex_ic.anchor_left = 0.24; ex_ic.anchor_right = 0.76
			ex_ic.anchor_top = 0.14; ex_ic.anchor_bottom = 0.62
			ex_ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
			UiSpriteHelper.apply_sprite(ex_ic, "Map_IconEvent")
			ex_ic.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
			pin.add_child(ex_ic)
		elif not is_hex:
			# Authentic dark inner medallion + real APK thematic location icon inside every teardrop pin!
			var med := Panel.new()
			med.anchor_left = 0.5; med.anchor_right = 0.5
			med.anchor_top = 0.38; med.anchor_bottom = 0.38
			med.offset_left = -12.0; med.offset_right = 12.0
			med.offset_top = -12.0; med.offset_bottom = 12.0
			med.mouse_filter = Control.MOUSE_FILTER_IGNORE
			var msb := StyleBoxFlat.new()
			msb.bg_color = Color(0.10, 0.13, 0.12, 0.90)
			msb.set_corner_radius_all(12)
			med.add_theme_stylebox_override("panel", msb)
			pin.add_child(med)

			var emblem := TextureRect.new()
			emblem.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			emblem.offset_left = 3.0; emblem.offset_right = -3.0
			emblem.offset_top = 3.0; emblem.offset_bottom = -3.0
			emblem.mouse_filter = Control.MOUSE_FILTER_IGNORE
			emblem.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
			UiSpriteHelper.apply_sprite(emblem, _get_pin_emblem_sprite(lid_s, ld))
			med.add_child(emblem)

		var loc_key := lid_s
		var loc_disp := str(ld.get("name", lid_s))
		pin.pressed.connect(func() -> void: open_location_dialog(loc_key))
		pin.mouse_entered.connect(func() -> void:
			_hovered_loc = loc_key
			if _hover_lbl != null:
				_hover_lbl.text = loc_disp
			if _hover_tip != null:
				_hover_tip.visible = not _dialog_open
		)
		pin.mouse_exited.connect(func() -> void:
			if _hovered_loc == loc_key:
				_hovered_loc = ""
				if _hover_tip != null:
					_hover_tip.visible = false
		)
		_pins_layer.add_child(pin)
		_pins[loc_key] = pin


func _update_hud_labels() -> void:
	var e_frac := clampf(WorldState.energy / float(WorldState.MAX_ENERGY), 0.0, 1.0)
	var e_str := str(int(WorldState.energy))
	var show_e_timer := WorldState.energy < float(WorldState.MAX_ENERGY) - 0.5
	var e_rem_sec := int(ceilf((1.0 - fmod(WorldState.energy, 1.0)) * 300.0))
	var t_str := "%02d:%02d" % [e_rem_sec / 60, e_rem_sec % 60]
	var f_frac := clampf(WorldState.chopper_fuel / WorldState.MAX_CHOPPER_FUEL, 0.0, 1.0)
	var f_str := str(int(WorldState.chopper_fuel))
	if _fuel_panel != null:
		_fuel_panel.visible = WorldState.chopper_built
		if _fuel_txt != null: _fuel_txt.text = f_str
		UnityUiBuilder.set_image_fill(_fuel_bar, f_frac)
	if _goto_fuel_panel != null:
		_goto_fuel_panel.visible = WorldState.chopper_built
		if _goto_fuel_txt != null: _goto_fuel_txt.text = f_str
		UnityUiBuilder.set_image_fill(_goto_fuel_bar, f_frac)
	if _energy_txt != null:
		_energy_txt.text = e_str
	UnityUiBuilder.set_image_fill(_energy_bar, e_frac)
	if _energy_timer != null:
		_energy_timer.visible = show_e_timer
		_energy_timer.text = t_str
	if _coins_txt != null:
		_coins_txt.text = str(WorldState.coins)
	if _goto_energy_txt != null:
		_goto_energy_txt.text = e_str
	UnityUiBuilder.set_image_fill(_goto_energy_bar, e_frac)
	if _goto_energy_timer != null:
		_goto_energy_timer.visible = show_e_timer
		_goto_energy_timer.text = t_str
	if _goto_coins_txt != null:
		_goto_coins_txt.text = str(WorldState.coins)

	var active_id := WorldState.travel_to if WorldState.travel_active else WorldState.last_playable_location_id
	var active_name := str(ConfigDB.get_location(active_id).get("name", active_id))
	if _loc_status_lbl != null:
		_loc_status_lbl.text = "Назначение:" if WorldState.travel_active else "Текущая локация:"
	if _loc_name_lbl != null:
		_loc_name_lbl.text = active_name

	_travel_bar.visible = WorldState.travel_active
	if WorldState.travel_active:
		var mode_s := "Чоппер" if WorldState.travel_mode == "ride" else ("Бег" if WorldState.travel_mode == "run" else "Ходьба")
		_travel_lbl.text = "%s → %s: %.1f с" % [mode_s, active_name, WorldState.travel_remaining]
		var can_boost := (WorldState.travel_mode == "walk")
		_boost_btn.visible = can_boost
		if can_boost:
			_boost_btn.text = "БЕЖАТЬ (⚡%d)" % WorldState.get_boost_energy_cost()


func _process(_delta: float) -> void:
	if not visible or map_world == null or map_world.map_camera == null:
		return
	_update_hud_labels()

	var cam := map_world.map_camera
	var vp_sz := get_viewport_rect().size
	var vp_w := vp_sz.x
	var vp_h := vp_sz.y
	for lid in _pins.keys():
		var lid_s := str(lid)
		var w := _pins[lid_s] as Control
		var wp := map_world.get_marker_pos(lid_s)
		if not cam.is_position_behind(wp):
			var sp := cam.unproject_position(wp)
			var pin_top := sp.y - w.size.y * 0.88
			var pin_bot := sp.y + w.size.y * 0.12
			if _dialog_open:
				# Keep selected location pin clearly highlighted in left 64% map pane while GoToDialog is open!
				var is_sel := (lid_s == _selected_loc)
				w.visible = is_sel and sp.x > 16.0 and sp.x < vp_w * 0.62 and pin_top > 8.0 and pin_bot < vp_h - 140.0
				w.modulate = Color.WHITE
				w.scale = Vector2(1.16, 1.16) if is_sel else Vector2.ONE
			else:
				w.visible = (pin_bot < vp_h - 86.0 and pin_top > 8.0 and sp.x > 16.0 and sp.x < vp_w - 16.0)
				w.modulate = Color.WHITE
				w.scale = Vector2.ONE
			w.position = Vector2(sp.x - w.size.x * 0.5, pin_top)
		else:
			w.visible = false
	if _hover_tip != null:
		if not _dialog_open and not _hovered_loc.is_empty() and _pins.has(_hovered_loc):
			var hw := _pins[_hovered_loc] as Control
			if hw.visible:
				_hover_tip.visible = true
				_hover_tip.reset_size()
				var tx := clampf(hw.position.x + hw.size.x * 0.5 - _hover_tip.size.x * 0.5, 8.0, vp_w - _hover_tip.size.x - 8.0)
				var ty := maxf(8.0, hw.position.y - _hover_tip.size.y - 6.0)
				_hover_tip.position = Vector2(tx, ty)
			else:
				_hover_tip.visible = false
		else:
			_hover_tip.visible = false


func _set_subtree_mouse_ignore(node: Node) -> void:
	if node is Control:
		(node as Control).mouse_filter = Control.MOUSE_FILTER_IGNORE
	for ch in node.get_children():
		_set_subtree_mouse_ignore(ch)


func _enable_interactive_button(ctrl: Control) -> BaseButton:
	if ctrl == null:
		return null
	var btn := UnityUiBuilder.get_button(ctrl)
	if btn != null:
		btn.mouse_filter = Control.MOUSE_FILTER_STOP
	return btn


func _wire_goto_button(ctrl: Control, cb: Callable) -> void:
	if ctrl == null:
		return
	# Ensure inner decorative sprites/labels never swallow pointer clicks meant for this button!
	_set_subtree_mouse_ignore(ctrl)
	var btn := UnityUiBuilder.get_button(ctrl)
	if btn != null:
		btn.mouse_filter = Control.MOUSE_FILTER_STOP
		btn.pressed.connect(cb)
		return
	# Fallback full-rect click catcher if Unity Button component wasn't bound on this node
	var hit := Button.new()
	hit.name = "_ClickCatcher"
	hit.flat = true
	hit.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	hit.mouse_filter = Control.MOUSE_FILTER_STOP
	hit.pressed.connect(cb)
	ctrl.add_child(hit)


func _get_pin_emblem_sprite(loc_id: String, ld: Dictionary) -> String:
	match loc_id:
		"bunker_alfa", "bunker_bravo":
			return "Icon_Location_Bunker"
		"motel":
			return "Icon_Location_Motel"
		"farm":
			return "Icon_Location_Farm"
		"police_station":
			return "Icon_Location_Police"
		"gas_station":
			return "Icon_MapFuel"
		"port":
			return "Map_Boat"
		"factory":
			return "Map_Loot"
		"dead_island":
			return "Map_IconZombie"
		"watchtower_north", "watchtower_east":
			return "Icon_Location"
	var biome := str(ld.get("biome", ""))
	if biome == "stone" or "limestone" in loc_id or "quarry" in loc_id:
		return "Icon_Location_Rocks"
	return "Icon_Location_Forest"


func _add_energy_scrim(pe: Control) -> void:
	if pe == null or pe.get_node_or_null("EnergyReadabilityScrim") != null:
		return
	var scrim := Panel.new()
	scrim.name = "EnergyReadabilityScrim"
	scrim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	scrim.offset_left = -10.0; scrim.offset_right = 14.0
	scrim.offset_top = -6.0; scrim.offset_bottom = 8.0
	scrim.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0.05, 0.08, 0.07, 0.62)
	sb.set_corner_radius_all(8)
	scrim.add_theme_stylebox_override("panel", sb)
	pe.add_child(scrim)
	pe.move_child(scrim, 0)


func _add_goto_btn_label_pill(btn_ctrl: Control) -> void:
	if btn_ctrl == null:
		return
	var pill := Panel.new()
	pill.name = "LabelContrastPill"
	pill.anchor_left = 0.5; pill.anchor_right = 0.5
	pill.anchor_top = 1.0; pill.anchor_bottom = 1.0
	pill.offset_left = -58.0; pill.offset_right = 58.0
	pill.offset_top = 2.0; pill.offset_bottom = 58.0
	pill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var sb := StyleBoxFlat.new()
	sb.bg_color = Color(0.06, 0.09, 0.08, 0.88)
	sb.border_color = Color(0.28, 0.36, 0.34, 0.55)
	sb.set_border_width_all(1)
	sb.set_corner_radius_all(8)
	pill.add_theme_stylebox_override("panel", sb)
	btn_ctrl.add_child(pill)
	btn_ctrl.move_child(pill, 0)


func _style_map_outline_label(lbl: Label, bright_white: bool = false) -> void:
	if lbl == null:
		return
	if bright_white:
		lbl.add_theme_color_override("font_color", Color(0.98, 0.99, 0.96, 1.0))
	lbl.add_theme_color_override("font_outline_color", Color(0.0, 0.0, 0.0, 0.95))
	lbl.add_theme_constant_override("outline_size", 4 if bright_white else 3)
	lbl.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.85))
	lbl.add_theme_constant_override("shadow_offset_x", 1)
	lbl.add_theme_constant_override("shadow_offset_y", 2)


func _refresh_goto_loot_preview(loc_id: String, ld: Dictionary) -> void:
	if _goto_loot_grid == null:
		return
	for ch in _goto_loot_grid.get_children():
		ch.queue_free()
	var preview_map := {
		"home_base": ["wood_log", "stone", "berries", "plant_fiber", "baseball_bat", "bandage"],
		"settlement": ["wood_log", "iron_bar", "bolts", "rubber_parts", "wiring", "medkit"],
		"pine_grove": ["wood_log", "berries", "plant_fiber", "stone", "food_mushroom_normal", "raw_meat"],
		"pine_forest": ["wood_log", "stone", "iron_ore", "berries", "cloth", "bolts"],
		"pine_wood": ["wood_log", "iron_ore", "oak_log", "medkit", "glock", "bolts"],
		"factory": ["transistor", "wiring", "bolts", "scrap_metal", "iron_bar", "medkit"],
		"limestone_ridge": ["stone", "iron_ore", "plant_fiber", "berries", "wood_log"],
		"limestone_spires": ["stone", "iron_ore", "bolts", "scrap_metal", "medkit"],
		"limestone_cliffs": ["stone", "iron_ore", "bauxite", "glock", "bandage", "bolts"],
		"bunker_alfa": ["coupon_green", "coupon_yellow", "coupon_red", "engine_parts", "ak47", "gas_mask"],
		"bunker_bravo": ["carbon_fiber", "factory_parts", "atv_transmission", "ak47", "antirad_pills"],
		"motel": ["grenade", "bolts", "cloth", "bandage", "crowbar"],
		"farm": ["oak_log", "blue_blueprint", "copper_ore", "machete", "medkit"],
		"police_station": ["badge_brown", "badge_green", "badge_blue", "glock", "shotgun"],
		"gas_station": ["gasoline", "engine_parts", "bolts", "rubber_parts"],
		"port": ["propeller", "water_pump", "glass", "rubber_hose", "sunken_box"],
		"oak_woods": ["oak_log", "iron_ore", "copper_ore", "berries", "raw_hide"],
		"winter_pine_forest": ["copper_ore", "wood_log", "raw_hide", "medkit"],
	}
	var items: Array = preview_map.get(loc_id, []) as Array
	if items.is_empty():
		var biome := str(ld.get("biome", ""))
		if biome == "pine":
			items = ["wood_log", "berries", "plant_fiber", "stone"]
		elif biome == "limestone":
			items = ["stone", "iron_ore", "scrap_metal"]
		elif biome == "swamp":
			items = ["ash_log", "peat", "corn", "spore_sample"]
		else:
			items = ["wood_log", "stone", "bolts", "bandage"]
	if _goto_loot_hdr != null:
		_goto_loot_hdr.visible = not items.is_empty()
		_goto_loot_hdr.text = "РЕСУРСЫ И СТАНЦИИ БАЗЫ" if loc_id == "home_base" else "ВОЗМОЖНАЯ ДОБЫЧА"
	for iid_v in items:
		var iid := str(iid_v)
		if ConfigDB.get_item(iid).is_empty():
			continue
		var slot_v := UiSpriteHelper.make_item_slot_visual({"item_id": iid, "count": 1, "durability": 0}, Vector2(58, 58), false)
		slot_v.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		slot_v.mouse_filter = Control.MOUSE_FILTER_IGNORE
		# Hide "1" stack count on location loot preview icons
		for ch_s in slot_v.get_children():
			if ch_s is Label:
				(ch_s as Label).visible = false
		_goto_loot_grid.add_child(slot_v)
	if _goto_info_lbl != null:
		var danger_i := int(ld.get("danger", 0))
		var d_txt := "Безопасная зона" if danger_i == 0 else ("Низкая угроза (1 череп)" if danger_i == 1 else ("Средняя угроза (2 черепа)" if danger_i == 2 else "Высокая угроза (3 черепа)"))
		var is_persistent := (loc_id in WorldState.PERSISTENT_CORPSE_LOCATIONS or loc_id == "home_base" or loc_id == "settlement")
		var zone_type_txt := "Постоянная зона (вещи остаются в теле)" if is_persistent else ("Обновляется по таймеру (48 ч)" if loc_id == "factory" else "Временная зона (обновляется после выхода)")
		var tip_txt := "Возьмите топор/кирку, оружие и бинты перед вылазкой."
		match loc_id:
			"home_base":
				tip_txt = "Стройте стены, верстаки и сундуки для хранения ресурсов."
			"factory":
				tip_txt = "Возьмите оружие ближнего боя, бинты и место в рюкзаке под детали и электронику."
			"bunker_alfa", "bunker_bravo":
				tip_txt = "Возьмите огнестрельное оружие, аптечки, броню и код доступа."
			"police_station":
				tip_txt = "Приготовьте броню и гранаты для волн арены и обмена карточек ПУ."
			"gas_station", "motel", "farm":
				tip_txt = "Возьмите оружие, бинты и топор для скрытых ящиков и дверей."
			"port":
				tip_txt = "Проверьте терминал доставок и подготовьте снаряжение для лаборатории."
		_goto_info_lbl.text = "Опасность: %s\nТип зоны: %s\n\nСовет: %s" % [d_txt, zone_type_txt, tip_txt]
	if _goto_prep_lbl != null:
		var biome_ru := {"pine": "Хвойный лес", "stone": "Каменные пустоши", "winter": "Зимние горы", "swamp": "Болота", "island": "Острова", "underground": "Подземелье"}
		var b_nm := str(biome_ru.get(str(ld.get("biome", "")), "Убежище" if loc_id in ["home_base", "settlement"] else "Пустошь"))
		if loc_id == "factory":
			b_nm = "Промзона"
		var cur_l := WorldState.last_playable_location_id
		var dist_m := int(round(map_world.get_distance_between(cur_l, loc_id) * 10.0)) if map_world != null else 0
		var bike_s := "Чоппер готов (топливо %d/%d)" % [int(WorldState.chopper_fuel), int(WorldState.MAX_CHOPPER_FUEL)] if WorldState.chopper_built else "Транспорт: пешком / бегом"
		var extra_line := ""
		if loc_id == "bunker_alfa":
			extra_line = "\n• Бункер «Альфа»: %s" % WorldState.get_bunker_reset_remaining_str()
		elif loc_id == "home_base":
			extra_line = "\n• Орда зомби: %s" % WorldState.get_horde_remaining_str()
		_goto_prep_lbl.text = "СВОДКА РАЗВЕДКИ\n• Регион: %s\n• Дистанция: %s\n• %s%s" % [b_nm, ("Вы уже здесь" if loc_id == cur_l else ("%d м" % dist_m)), bike_s, extra_line]
