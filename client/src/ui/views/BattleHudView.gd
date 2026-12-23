class_name BattleHudView
extends Control
## 1-to-1 LDOE Battle HUD using official APK HUD icon sprites (Joystick_Background, Button_Round,
## Icon_Interact, Icon_Attack, Icon_SneakingOff/On, Icon_Auto, Icon_inventory, Icon_Blueprints, Icon_Build).

var player: PlayerController = null
var _joy_base: Control = null
var _joy_knob: Control = null
var _joy_active: bool = false
var _joy_center: Vector2 = Vector2.ZERO
var _joy_radius: float = 64.0

var _hp_bar: ColorRect = null
var _hp_lbl: Label = null
var _lvl_lbl: Label = null
var _xp_fill: ColorRect = null
var _debuff_row: HBoxContainer = null
var _debuff_hunger: TextureRect = null
var _debuff_thirst: TextureRect = null
var _debuff_stink: TextureRect = null
var _debuff_cold: TextureRect = null
var _debuff_gasmask: TextureRect = null
var _enemy_panel: Control = null
var _enemy_name: Label = null
var _enemy_hp_lbl: Label = null
var _enemy_bar: ColorRect = null
var _search_panel: Control = null
var _search_bar: ColorRect = null
var _search_world_pos: Vector3 = Vector3.ZERO
var _search_active: bool = false
var _notify_box: VBoxContainer = null
var _loc_lbl: Label = null
var _weapon_icon: TextureRect = null
var _q1_icon: TextureRect = null
var _q1_cnt: Label = null
var _q2_icon: TextureRect = null
var _q2_cnt: Label = null
var _sneak_icon: TextureRect = null
var _use_glow: TextureRect = null
var _auto_badge: ColorRect = null
var _build_btn: Control = null
var _combat_widgets: Array[Control] = []
var _minimap: Control = null
var _desktop_hint: Label = null
var _quest_tracker_btn: Button = null
var _quest_tracker_lbl: Label = null
var _mobile_layout: bool = true
var _dmg_vignette: ColorRect = null
var _status_vignette: ColorRect = null
var _dmg_vignette_alpha: float = 0.0


func _ready() -> void:
	name = "BattleHudView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	_build_hud()
	_connect_events()


func bind_player(p: PlayerController) -> void:
	player = p
	_refresh_all()


func _build_hud() -> void:
	# 0. Authentic DamageVignetteController + Stealth/Freeze edge overlays (matching IL2CPP DamageVignetteController)
	_status_vignette = ColorRect.new()
	_status_vignette.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_status_vignette.color = Color(0.0, 0.0, 0.0, 0.0)
	_status_vignette.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_status_vignette)

	_dmg_vignette = ColorRect.new()
	_dmg_vignette.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_dmg_vignette.color = Color(0.75, 0.04, 0.04, 0.0)
	_dmg_vignette.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_dmg_vignette)

	# 1. Top-Left Player HP Bar (1-to-1 with official LDOE screenshots #1 & #4)
	var hp_wrap := Control.new()
	hp_wrap.position = Vector2(20, 16)
	hp_wrap.size = Vector2(266, 52)
	hp_wrap.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(hp_wrap)

	var pname := Label.new()
	pname.text = "Никита"
	pname.position = Vector2(2, 0)
	pname.add_theme_font_size_override("font_size", 19)
	pname.add_theme_color_override("font_color", Color(0.96, 0.97, 0.95))
	pname.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
	pname.add_theme_constant_override("outline_size", 3)
	if UiSpriteHelper.font_bold() != null:
		pname.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hp_wrap.add_child(pname)

	var hp_badge := ColorRect.new()
	hp_badge.color = Color(0.28, 0.72, 0.26, 0.42)
	hp_badge.position = Vector2(206, 0); hp_badge.size = Vector2(60, 23)
	hp_wrap.add_child(hp_badge)
	_hp_lbl = Label.new()
	_hp_lbl.text = "100"
	_hp_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_hp_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_hp_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_hp_lbl.add_theme_font_size_override("font_size", 18)
	_hp_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_hp_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hp_badge.add_child(_hp_lbl)

	var hp_bg := ColorRect.new()
	hp_bg.color = Color(0.08, 0.10, 0.09, 0.78)
	hp_bg.position = Vector2(0, 26); hp_bg.size = Vector2(266, 9)
	hp_wrap.add_child(hp_bg)
	_hp_bar = ColorRect.new()
	_hp_bar.color = Color(0.32, 0.78, 0.28, 1.0)
	_hp_bar.position = Vector2(1, 1); _hp_bar.size = Vector2(264, 7)
	hp_bg.add_child(_hp_bar)

	_loc_lbl = Label.new()
	_loc_lbl.text = "Бункер «Альфа»"
	_loc_lbl.position = Vector2(2, 38)
	_loc_lbl.add_theme_font_size_override("font_size", 13)
	_loc_lbl.add_theme_color_override("font_color", Color(0.86, 0.90, 0.84, 0.85))
	_loc_lbl.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.8))
	_loc_lbl.add_theme_constant_override("outline_size", 2)
	hp_wrap.add_child(_loc_lbl)

	# Authentic LDoE HUD survival debuff icons (Hunger, Thirst, Stink, Freeze/Cold, GasMask)
	_debuff_row = HBoxContainer.new()
	_debuff_row.position = Vector2(2, 58)
	_debuff_row.add_theme_constant_override("separation", 6)
	_debuff_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hp_wrap.add_child(_debuff_row)
	_debuff_hunger = _make_debuff_icon("Icon_HungerTime", Color(1.0, 0.72, 0.28))
	_debuff_thirst = _make_debuff_icon("Icon_ThirstTime", Color(0.36, 0.78, 1.0))
	_debuff_stink = _make_debuff_icon("Icon_Stink", Color(0.55, 0.92, 0.34))
	_debuff_cold = _make_debuff_icon("Icon_Freeze", Color(0.52, 0.86, 1.0))
	_debuff_gasmask = _make_debuff_icon("Icon_GasMask", Color(0.75, 0.95, 0.78))

	# 2. Top-Center Targeted Enemy HP Bar (1-to-1 with screenshot #4: "Бегун  80")
	_enemy_panel = Control.new()
	_enemy_panel.anchor_left = 0.5; _enemy_panel.anchor_right = 0.5
	_enemy_panel.offset_left = -133; _enemy_panel.offset_right = 133
	_enemy_panel.offset_top = 16; _enemy_panel.offset_bottom = 54
	_enemy_panel.visible = false
	_enemy_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_enemy_panel)

	_enemy_name = Label.new()
	_enemy_name.text = "Бегун"
	_enemy_name.position = Vector2(2, 0)
	_enemy_name.add_theme_font_size_override("font_size", 19)
	_enemy_name.add_theme_color_override("font_color", Color(1.0, 0.96, 0.94))
	_enemy_name.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
	_enemy_name.add_theme_constant_override("outline_size", 3)
	if UiSpriteHelper.font_bold() != null:
		_enemy_name.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_enemy_panel.add_child(_enemy_name)

	var ebadge := ColorRect.new()
	ebadge.color = Color(0.82, 0.28, 0.22, 0.55)
	ebadge.position = Vector2(206, 0); ebadge.size = Vector2(60, 23)
	_enemy_panel.add_child(ebadge)
	_enemy_hp_lbl = Label.new()
	_enemy_hp_lbl.text = "80"
	_enemy_hp_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_enemy_hp_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_enemy_hp_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_enemy_hp_lbl.add_theme_font_size_override("font_size", 18)
	_enemy_hp_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_enemy_hp_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	ebadge.add_child(_enemy_hp_lbl)

	var ebg := ColorRect.new()
	ebg.color = Color(0.14, 0.09, 0.09, 0.78)
	ebg.position = Vector2(0, 26); ebg.size = Vector2(266, 9)
	_enemy_panel.add_child(ebg)
	_enemy_bar = ColorRect.new()
	_enemy_bar.color = Color(0.84, 0.30, 0.22, 1.0)
	_enemy_bar.position = Vector2(1, 1); _enemy_bar.size = Vector2(264, 7)
	ebg.add_child(_enemy_bar)

	# 4. Top-Right Circular Minimap Radar + Gear Icon (opens real APK SettingsDialog!)
	_minimap = MinimapRadar.new()
	_minimap.anchor_left = 1.0; _minimap.anchor_right = 1.0
	_minimap.offset_left = -188; _minimap.offset_right = -24
	_minimap.offset_top = 16; _minimap.offset_bottom = 180
	add_child(_minimap)

	var gear := _make_flat_icon_btn("Icon_settings", Vector2(-50, 14), Vector2(34, 34), func() -> void: InputHub.emit_action("toggle_settings"), false, true)
	gear.modulate = Color(1, 1, 1, 0.85)

	# 5. Bottom-Left Official APK Dpad Joystick + AUTO + Level
	_joy_base = Control.new()
	_joy_base.anchor_left = 0.0; _joy_base.anchor_top = 1.0; _joy_base.anchor_bottom = 1.0
	_joy_base.offset_left = 70; _joy_base.offset_right = 238
	_joy_base.offset_top = -238; _joy_base.offset_bottom = -70
	add_child(_joy_base)
	var jbg := TextureRect.new()
	jbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	jbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if not UiSpriteHelper.apply_sprite(jbg, "Joystick_Background"):
		var fallback := Panel.new()
		fallback.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		fallback.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(1, 1, 1, 0.14), Color(1, 1, 1, 0.45), 2, 84))
		fallback.mouse_filter = Control.MOUSE_FILTER_IGNORE
		_joy_base.add_child(fallback)
	else:
		jbg.modulate = Color(1, 1, 1, 0.72)
		_joy_base.add_child(jbg)

	_joy_knob = TextureRect.new()
	_joy_knob.size = Vector2(64, 64)
	_joy_knob.position = Vector2(52, 52)
	_joy_knob.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if not UiSpriteHelper.apply_sprite(_joy_knob as TextureRect, "Joystick_Controller"):
		var fk := Panel.new()
		fk.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		fk.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(1, 1, 1, 0.55), Color.WHITE, 2, 32))
		fk.mouse_filter = Control.MOUSE_FILTER_IGNORE
		_joy_knob.add_child(fk)
	else:
		_joy_knob.modulate = Color(1, 1, 1, 0.88)
	_joy_base.add_child(_joy_knob)

	var auto_btn := _make_apk_round_btn("Icon_Auto", Vector2(10, -86), Vector2(76, 76), func() -> void: InputHub.emit_action("auto_toggle"), true)
	var aic := auto_btn.get_node_or_null("_Icon") as TextureRect
	if aic != null:
		aic.offset_left = 18; aic.offset_top = 8; aic.offset_right = -18; aic.offset_bottom = -24
	_auto_badge = ColorRect.new()
	_auto_badge.color = Color(0.24, 0.92, 0.72, 0.30)
	_auto_badge.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_auto_badge.visible = false
	_auto_badge.mouse_filter = Control.MOUSE_FILTER_IGNORE
	auto_btn.add_child(_auto_badge)
	var albl := Label.new()
	albl.text = "АВТО"
	albl.anchor_left = 0.0; albl.anchor_right = 1.0; albl.anchor_top = 0.70; albl.anchor_bottom = 0.95
	albl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	albl.add_theme_font_size_override("font_size", 11)
	albl.add_theme_color_override("font_color", Color.WHITE)
	albl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	auto_btn.add_child(albl)

	_lvl_lbl = Label.new()
	_lvl_lbl.text = AssetRegistry.tr_i2("ui_inventory_character_lvl", "Ур.") + " 18"
	_lvl_lbl.anchor_top = 1.0; _lvl_lbl.anchor_bottom = 1.0
	_lvl_lbl.offset_left = 104; _lvl_lbl.offset_top = -30; _lvl_lbl.offset_right = 175; _lvl_lbl.offset_bottom = -8
	_lvl_lbl.add_theme_font_size_override("font_size", 14)
	_lvl_lbl.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94, 0.92))
	_lvl_lbl.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
	_lvl_lbl.add_theme_constant_override("outline_size", 2)
	add_child(_lvl_lbl)

	# Full-width slim bottom XP progress bar (1-to-1 with live APK 06_home_clean.png!)
	var xp_bg := ColorRect.new()
	xp_bg.anchor_left = 0.0; xp_bg.anchor_right = 1.0
	xp_bg.anchor_top = 1.0; xp_bg.anchor_bottom = 1.0
	xp_bg.offset_left = 160; xp_bg.offset_right = -210
	xp_bg.offset_top = -18; xp_bg.offset_bottom = -14
	xp_bg.color = Color(1.0, 1.0, 1.0, 0.24)
	xp_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(xp_bg)
	_xp_fill = ColorRect.new()
	_xp_fill.anchor_left = 0.0; _xp_fill.anchor_right = 0.36
	_xp_fill.anchor_top = 0.0; _xp_fill.anchor_bottom = 1.0
	_xp_fill.color = Color(0.24, 0.88, 0.84, 0.95)
	_xp_fill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	xp_bg.add_child(_xp_fill)

	# 6. Bottom-Right Authentic APK Action Cluster (EXACT match to screenshots #1 & #4!)
	# Sneak (bottom-right corner — real Icon_SneakingOff / Icon_SneakingOn!)
	var sneak_btn := _make_apk_round_btn("Icon_SneakingOff", Vector2(-82, -82), Vector2(70, 70), func() -> void: InputHub.emit_action("sneak_toggle"), false)
	_sneak_icon = sneak_btn.get_node_or_null("_Icon") as TextureRect
	_combat_widgets.append(sneak_btn)

	# Attack (large circle right-center — weapon icon or Icon_Attack fist + subtle teal rim!)
	var atk_btn := _make_apk_round_btn("Icon_Attack", Vector2(-128, -220), Vector2(106, 106), func() -> void: pass, false)
	_combat_widgets.append(atk_btn)
	var atk_rim := TextureRect.new()
	atk_rim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	atk_rim.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(atk_rim, "Button_Large_Glow")
	atk_rim.modulate = Color(0.76, 0.96, 0.92, 0.42)
	atk_btn.add_child(atk_rim)
	var atk_click := atk_btn.get_node("_Click") as Button
	atk_click.button_down.connect(func() -> void:
		InputHub.set_attack_held(true)
		InputHub.emit_action("attack")
	)
	atk_click.button_up.connect(func() -> void: InputHub.set_attack_held(false))
	_weapon_icon = atk_btn.get_node("_Icon") as TextureRect

	# Interact / Use (left-below Attack — real white hand Icon_Interact + teal ring!)
	var use_btn := _make_apk_round_btn("Icon_Interact", Vector2(-216, -142), Vector2(82, 82), func() -> void: InputHub.emit_action("interact"), false)
	_combat_widgets.append(use_btn)
	_use_glow = TextureRect.new()
	_use_glow.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_use_glow.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(_use_glow, "Button_Medium_Glow")
	_use_glow.modulate = Color(0.24, 0.95, 0.82, 0.95)
	_use_glow.visible = false
	use_btn.add_child(_use_glow)

	# Quick Slot 1 (left of Attack) & Quick Slot 2 (above Attack)
	var q1_btn := _make_apk_round_btn("", Vector2(-224, -236), Vector2(70, 70), func() -> void: InputHub.emit_action("quick_1"), false)
	_combat_widgets.append(q1_btn)
	_q1_icon = q1_btn.get_node("_Icon") as TextureRect
	_q1_cnt = _add_corner_count(q1_btn)

	var q2_btn := _make_apk_round_btn("", Vector2(-132, -310), Vector2(68, 68), func() -> void: InputHub.emit_action("quick_2"), false)
	_combat_widgets.append(q2_btn)
	_q2_icon = q2_btn.get_node("_Icon") as TextureRect
	_q2_cnt = _add_corner_count(q2_btn)

	# Build button (above Attack, Home Base only — real Icon_Build hammer+saw!)
	_build_btn = _make_apk_round_btn("Icon_Builder", Vector2(-100, -396), Vector2(74, 74), func() -> void: InputHub.emit_action("toggle_build"), false)
	var bic := _build_btn.get_node_or_null("_Icon") as TextureRect
	if bic != null and bic.texture == null:
		UiSpriteHelper.apply_sprite(bic, "Icon_Build")
	_build_btn.visible = false

	# Bottom Flat White Silhouette Icons (EXACT match to screenshots #1 & #4: Backpack + Craft!)
	_combat_widgets.append(_make_flat_icon_btn("Icon_inventory", Vector2(-296, -74), Vector2(54, 54), func() -> void: InputHub.emit_action("toggle_inventory"), false, false))
	_combat_widgets.append(_make_flat_icon_btn("Icon_Blueprints", Vector2(-368, -74), Vector2(54, 54), func() -> void: InputHub.emit_action("toggle_craft"), false, false))

	# 1-to-1 live APK Search / Harvest progress bar (12_apk_loot.png: sleek 108x7px white bar floating over character head, ZERO teal border!)
	_search_panel = Control.new()
	_search_panel.name = "WorldProgressBar"
	_search_panel.size = Vector2(108, 7)
	_search_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_search_panel.visible = false
	add_child(_search_panel)
	var sp_bg := ColorRect.new()
	sp_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	sp_bg.color = Color(0.06, 0.08, 0.08, 0.62)
	sp_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_search_panel.add_child(sp_bg)
	_search_bar = ColorRect.new()
	_search_bar.position = Vector2(1, 1)
	_search_bar.size = Vector2(0, 5)
	_search_bar.color = Color(0.98, 0.99, 0.98, 0.96)
	_search_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_search_panel.add_child(_search_bar)

	# Authentic APK Top-Left Survivor's Path Quest Tracker strip (matching live APK 06_home_clean.png!)
	_quest_tracker_btn = Button.new()
	_quest_tracker_btn.name = "QuestTrackerChip"
	_quest_tracker_btn.position = Vector2(20, 96)
	_quest_tracker_btn.size = Vector2(268, 44)
	_quest_tracker_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.44), Color(0.0, 0.0, 0.0, 0.0), 0, 2))
	_quest_tracker_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.14, 0.18, 0.16, 0.68), Color(0.95, 0.72, 0.22, 0.55), 1, 2))
	_quest_tracker_btn.pressed.connect(func() -> void: InputHub.emit_action("toggle_quests"))
	add_child(_quest_tracker_btn)
	_quest_tracker_lbl = Label.new()
	_quest_tracker_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_quest_tracker_lbl.offset_left = 8; _quest_tracker_lbl.offset_right = -6
	_quest_tracker_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_quest_tracker_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_quest_tracker_lbl.add_theme_font_size_override("font_size", 13)
	_quest_tracker_lbl.add_theme_color_override("font_color", Color(0.97, 0.78, 0.26))
	_quest_tracker_lbl.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.85))
	_quest_tracker_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_quest_tracker_btn.add_child(_quest_tracker_lbl)

	# Desktop shortcut hint (F2 toggle)
	_desktop_hint = Label.new()
	_desktop_hint.text = "WASD: Ходьба | Space: Удар | E: Взять | C: Стелс | Q/R: Слоты | Tab: Рюкзак | K: Крафт | M: Карта | J: Квесты | U: Поселение | O: Собаки | Y: Рейдеры"
	_desktop_hint.anchor_left = 0.5; _desktop_hint.anchor_right = 0.5; _desktop_hint.anchor_top = 1.0; _desktop_hint.anchor_bottom = 1.0
	_desktop_hint.offset_left = -380; _desktop_hint.offset_right = 380; _desktop_hint.offset_top = -22; _desktop_hint.offset_bottom = -4
	_desktop_hint.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_desktop_hint.add_theme_font_size_override("font_size", 12)
	_desktop_hint.add_theme_color_override("font_color", Color(0.90, 0.92, 0.88, 0.75))
	_desktop_hint.visible = false
	add_child(_desktop_hint)


func _make_apk_round_btn(icon_sprite: String, offset_corner: Vector2, sz: Vector2, cb: Callable, left_anchor: bool) -> Control:
	var wrap := Control.new()
	wrap.anchor_left = 0.0 if left_anchor else 1.0
	wrap.anchor_right = 0.0 if left_anchor else 1.0
	wrap.anchor_top = 1.0; wrap.anchor_bottom = 1.0
	wrap.offset_left = offset_corner.x
	wrap.offset_top = offset_corner.y
	wrap.offset_right = offset_corner.x + sz.x
	wrap.offset_bottom = offset_corner.y + sz.y
	add_child(wrap)

	var bg := TextureRect.new()
	bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.apply_sprite(bg, "Button_Round"):
		# Subtle translucent dark ring matching live APK 06_home_clean.png!
		bg.modulate = Color(0.14, 0.16, 0.15, 0.56)
	else:
		var p := Panel.new()
		p.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		p.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.14, 0.13, 0.48), Color(0.88, 0.92, 0.88, 0.36), 2, int(sz.x * 0.5)))
		p.mouse_filter = Control.MOUSE_FILTER_IGNORE
		wrap.add_child(p)
	wrap.add_child(bg)
	var ring := Panel.new()
	ring.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	ring.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0, 0, 0, 0), Color(0.92, 0.95, 0.92, 0.34), 2, int(sz.x * 0.5)))
	ring.mouse_filter = Control.MOUSE_FILTER_IGNORE
	wrap.add_child(ring)

	var ic := TextureRect.new()
	ic.name = "_Icon"
	ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	var pad := sz.x * 0.18
	ic.offset_left = pad; ic.offset_top = pad; ic.offset_right = -pad; ic.offset_bottom = -pad
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if not icon_sprite.is_empty():
		UiSpriteHelper.apply_sprite(ic, icon_sprite)
	wrap.add_child(ic)

	var btn := Button.new()
	btn.name = "_Click"
	btn.flat = true
	btn.focus_mode = Control.FOCUS_NONE
	btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	btn.add_theme_stylebox_override("normal", StyleBoxEmpty.new())
	btn.add_theme_stylebox_override("hover", StyleBoxEmpty.new())
	btn.add_theme_stylebox_override("pressed", StyleBoxEmpty.new())
	btn.pressed.connect(cb)
	wrap.add_child(btn)
	return wrap


func _make_flat_icon_btn(icon_sprite: String, offset_corner: Vector2, sz: Vector2, cb: Callable, left_anchor: bool, top_anchor: bool) -> Control:
	var wrap := Control.new()
	wrap.anchor_left = 0.0 if left_anchor else 1.0
	wrap.anchor_right = 0.0 if left_anchor else 1.0
	wrap.anchor_top = 0.0 if top_anchor else 1.0
	wrap.anchor_bottom = 0.0 if top_anchor else 1.0
	wrap.offset_left = offset_corner.x
	wrap.offset_top = offset_corner.y
	wrap.offset_right = offset_corner.x + sz.x
	wrap.offset_bottom = offset_corner.y + sz.y
	add_child(wrap)

	var ic := TextureRect.new()
	ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(ic, icon_sprite)
	wrap.add_child(ic)

	var btn := Button.new()
	btn.flat = true
	btn.focus_mode = Control.FOCUS_NONE
	btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	btn.add_theme_stylebox_override("normal", StyleBoxEmpty.new())
	btn.add_theme_stylebox_override("hover", StyleBoxEmpty.new())
	btn.add_theme_stylebox_override("pressed", StyleBoxEmpty.new())
	btn.pressed.connect(cb)
	wrap.add_child(btn)
	return wrap


func _add_corner_count(parent: Control) -> Label:
	var l := Label.new()
	l.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	l.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	l.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
	l.offset_right = -6; l.offset_bottom = -4
	l.add_theme_font_size_override("font_size", 14)
	l.add_theme_color_override("font_color", Color.WHITE)
	l.add_theme_color_override("font_outline_color", Color.BLACK)
	l.add_theme_constant_override("outline_size", 3)
	l.mouse_filter = Control.MOUSE_FILTER_IGNORE
	parent.add_child(l)
	return l


func _connect_events() -> void:
	EventBus.player_hp_changed.connect(func(hp: int, mhp: int) -> void:
		_hp_lbl.text = str(hp)
		_hp_bar.size.x = 264.0 * clampf(float(hp) / float(maxi(1, mhp)), 0.0, 1.0)
	)
	EventBus.damage_dealt.connect(func(target: Node, amt: int, _crit: bool, _wp: Vector3) -> void:
		if target == player and amt > 0:
			_dmg_vignette_alpha = minf(0.42, _dmg_vignette_alpha + 0.28)
	)
	EventBus.player_xp_changed.connect(func(lvl: int, xp: int, next_xp: int) -> void:
		_lvl_lbl.text = "Ур. %d" % lvl
		if _xp_fill != null:
			_xp_fill.anchor_right = clampf(float(xp) / float(maxi(1, next_xp)), 0.0, 1.0)
	)
	EventBus.player_sneak_changed.connect(func(act: bool) -> void:
		if _sneak_icon != null:
			UiSpriteHelper.apply_sprite(_sneak_icon, "Icon_SneakingOn" if act else "Icon_SneakingOff")
	)
	EventBus.player_auto_changed.connect(func(act: bool) -> void: _auto_badge.visible = act)
	EventBus.interact_target_changed.connect(func(t: Node) -> void:
		if _use_glow != null:
			_use_glow.visible = is_instance_valid(t)
	)
	EventBus.equipment_changed.connect(_refresh_equipment_icons)
	EventBus.weapon_changed.connect(func(_id: String, _d: int, _md: int) -> void: _refresh_equipment_icons())
	EventBus.attack_target_changed.connect(_on_enemy_target)
	EventBus.search_progress_changed.connect(func(act: bool, prog: float, wp: Vector3) -> void:
		_search_active = act
		_search_world_pos = wp
		_search_panel.visible = act
		_search_bar.size.x = 106.0 * clampf(prog, 0.0, 1.0)
		if act:
			_update_search_bar_pos()
	)
	EventBus.settings_changed.connect(func() -> void:
		set_mobile_layout(WorldState.mobile_hud_enabled)
	)
	EventBus.location_changed.connect(func(lid: String, floor_i: int) -> void:
		visible = (lid != "global_map")
		if _build_btn != null:
			_build_btn.visible = (lid == "home_base")
		if _minimap != null:
			(_minimap as MinimapRadar).show_exit_border = (lid != "global_map") and not (lid == "bunker_alfa" and floor_i >= 1)
		if lid == "bunker_alfa":
			var fnames := ["Поверхность", "Лобби (Этаж 1)", "Этаж 2", "Этаж 3", "Этаж 4"]
			_loc_lbl.text = "Бункер «Альфа» — %s" % fnames[clampi(floor_i, 0, 4)]
		else:
			_loc_lbl.text = str(ConfigDB.get_location(lid).get("name", lid))
	)


func set_mobile_layout(mobile: bool) -> void:
	_mobile_layout = mobile
	if _joy_base != null:
		_joy_base.visible = _mobile_layout
	if _desktop_hint != null:
		_desktop_hint.visible = not _mobile_layout


func set_build_mode_active(active: bool) -> void:
	for w in _combat_widgets:
		if is_instance_valid(w):
			w.visible = not active
	if _build_btn != null:
		_build_btn.visible = (not active) and (WorldState.current_location_id == "home_base")


func _refresh_all() -> void:
	if player == null:
		return
	_hp_lbl.text = str(player.health.hp)
	_hp_bar.size.x = 264.0 * clampf(float(player.health.hp) / float(maxi(1, player.health.max_hp)), 0.0, 1.0)
	_lvl_lbl.text = "Ур. %d" % WorldState.player_level
	if _xp_fill != null:
		_xp_fill.anchor_right = clampf(float(WorldState.player_xp) / float(maxi(1, WorldState.get_xp_for_next_level())), 0.0, 1.0)
	_refresh_equipment_icons()
	_refresh_debuff_icons()


func _make_debuff_icon(sprite_name: String, tint: Color) -> TextureRect:
	var tr := TextureRect.new()
	tr.custom_minimum_size = Vector2(28, 28)
	tr.visible = false
	tr.modulate = tint
	tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(tr, sprite_name)
	_debuff_row.add_child(tr)
	return tr


func _refresh_debuff_icons() -> void:
	if player == null or player.status == null:
		return
	if _debuff_hunger != null:
		_debuff_hunger.visible = player.status.hunger <= 25.0
	if _debuff_thirst != null:
		_debuff_thirst.visible = player.status.thirst <= 25.0
	if _debuff_stink != null:
		_debuff_stink.visible = player.status.is_stinky()
	if _debuff_cold != null:
		_debuff_cold.visible = player.status.cold >= 35.0
	if _debuff_gasmask != null:
		_debuff_gasmask.visible = player.equipment != null and player.equipment.has_gas_mask()


func _refresh_equipment_icons() -> void:
	if player == null:
		return
	var w := player.equipment.get_slot("weapon")
	if InventoryComp.is_slot_empty(w):
		UiSpriteHelper.apply_sprite(_weapon_icon, "Icon_Attack")
	else:
		UiSpriteHelper.apply_item_icon(_weapon_icon, str(w.get("item_id", "")))
	var q1 := player.equipment.get_slot("quick_1")
	UiSpriteHelper.apply_item_icon(_q1_icon, str(q1.get("item_id", "")))
	_q1_cnt.text = str(int(q1.get("count", 0))) if int(q1.get("count", 0)) > 1 else ""
	var q2 := player.equipment.get_slot("quick_2")
	UiSpriteHelper.apply_item_icon(_q2_icon, str(q2.get("item_id", "")))
	_q2_cnt.text = str(int(q2.get("count", 0))) if int(q2.get("count", 0)) > 1 else ""


func _on_enemy_target(target: Node) -> void:
	if target == null or not is_instance_valid(target) or not target.has_method("is_alive_enemy"):
		_enemy_panel.visible = false
		return
	if not bool(target.call("is_alive_enemy")):
		_enemy_panel.visible = false
		return
	var th: HealthComp = target.get("health") as HealthComp
	if th == null:
		_enemy_panel.visible = false
		return
	_enemy_panel.visible = true
	var dname := str(target.get("display_name")) if target.get("display_name") != null else str(target.get("enemy_name"))
	_enemy_name.text = dname
	_enemy_hp_lbl.text = str(th.hp)
	_enemy_bar.size.x = 264.0 * clampf(float(th.hp) / float(maxi(1, th.max_hp)), 0.0, 1.0)


func _update_search_bar_pos() -> void:
	if _search_panel == null or not _search_active:
		return
	var cam := get_viewport().get_camera_3d() if get_viewport() != null else null
	var anchor := player.global_position if is_instance_valid(player) else _search_world_pos
	if cam != null and not cam.is_position_behind(anchor + Vector3(0.0, 2.25, 0.0)):
		var sp := cam.unproject_position(anchor + Vector3(0.0, 2.25, 0.0))
		_search_panel.position = sp - Vector2(_search_panel.size.x * 0.5, _search_panel.size.y * 0.5)
	else:
		var vp := get_viewport_rect().size
		_search_panel.position = Vector2(vp.x * 0.5 - _search_panel.size.x * 0.5, vp.y * 0.42)


func push_notification(text: String, is_alert: bool = false) -> void:
	if is_alert:
		EventBus.floating_delta_requested.emit(text, true)
	else:
		EventBus.toast_requested.emit(text)


func _process(delta: float) -> void:
	if _search_active:
		_update_search_bar_pos()
	if _dmg_vignette != null and _dmg_vignette_alpha > 0.001:
		_dmg_vignette_alpha = maxf(0.0, _dmg_vignette_alpha - delta * 1.45)
		_dmg_vignette.color = Color(0.75, 0.04, 0.04, _dmg_vignette_alpha)
	if _status_vignette != null and player != null:
		if player.status != null and player.status.is_freezing:
			_status_vignette.color = Color(0.32, 0.70, 0.98, 0.16)
		elif player.is_sneaking:
			_status_vignette.color = Color(0.03, 0.06, 0.05, 0.14)
		else:
			_status_vignette.color = Color(0.0, 0.0, 0.0, 0.0)
	if player != null and is_instance_valid(player.current_enemy_target):
		_on_enemy_target(player.current_enemy_target)
	_refresh_debuff_icons()
	if _minimap != null and player != null:
		(_minimap as MinimapRadar).update_radar(player)
	if _quest_tracker_lbl != null and WorldState.survivors_path != null:
		var qtxt := WorldState.survivors_path.get_active_tracker_text()
		_quest_tracker_btn.visible = not qtxt.is_empty()
		if _quest_tracker_lbl.text != qtxt:
			_quest_tracker_lbl.text = qtxt


func _input(event: InputEvent) -> void:
	if event is InputEventKey and (event as InputEventKey).pressed and (event as InputEventKey).keycode == KEY_F2:
		WorldState.mobile_hud_enabled = not _mobile_layout
		set_mobile_layout(WorldState.mobile_hud_enabled)
	if not visible or InputHub.is_gameplay_blocked():
		if _joy_active:
			_reset_joystick()
		return
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_LEFT:
			if mb.pressed and _joy_base.get_global_rect().has_point(mb.position):
				_joy_active = true
				_joy_center = _joy_base.get_global_rect().get_center()
				_update_joystick(mb.position)
			elif not mb.pressed and _joy_active:
				_reset_joystick()
	elif event is InputEventMouseMotion and _joy_active:
		_update_joystick((event as InputEventMouseMotion).position)


func _update_joystick(screen_pos: Vector2) -> void:
	var delta := screen_pos - _joy_center
	if delta.length() > _joy_radius:
		delta = delta.normalized() * _joy_radius
	_joy_knob.position = Vector2(52, 52) + delta
	InputHub.set_virtual_stick(delta / _joy_radius)


func _reset_joystick() -> void:
	_joy_active = false
	_joy_knob.position = Vector2(52, 52)
	InputHub.set_virtual_stick(Vector2.ZERO)


class MinimapRadar extends Control:
	var _player_pos: Vector3 = Vector3.ZERO
	var _player_yaw: float = 0.0
	var _cam_yaw: float = 45.0
	var _dots: Array[Dictionary] = []
	var show_exit_border: bool = true

	func update_radar(p: PlayerController) -> void:
		_player_pos = p.global_position
		_player_yaw = p.rotation.y
		_cam_yaw = p.camera_yaw_deg
		_dots.clear()
		var tree := get_tree()
		if tree == null:
			return
		for n in tree.get_nodes_in_group("enemies"):
			if n is Node3D and n.has_method("is_alive_enemy"):
				var en := n as Node3D
				if bool(en.call("is_alive_enemy")) and en.visible:
					var col_e := Color(0.96, 0.62, 0.16) if en is WildlifeController else Color(0.95, 0.24, 0.18)
					_dots.append({"pos": en.global_position, "kind": "enemy", "col": col_e})
		for n in tree.get_nodes_in_group("interactables"):
			if n is InteractableComp and (n as InteractableComp).enabled:
				var ic := n as InteractableComp
				var k := "chest" if ic.interact_kind in ["chest", "terminal", "elevator"] else ("tree" if "сосн" in ic.display_name.to_lower() or "дерев" in ic.display_name.to_lower() else ("rock" if "кам" in ic.display_name.to_lower() or "руд" in ic.display_name.to_lower() else "other"))
				var col := Color(0.96, 0.80, 0.26) if k == "chest" else (Color(0.42, 0.84, 0.44) if k == "tree" else (Color(0.76, 0.78, 0.74) if k == "rock" else Color(0.32, 0.88, 0.76)))
				_dots.append({"pos": ic.global_position, "kind": k, "col": col})
		queue_redraw()

	func _draw() -> void:
		var ctr := size * 0.5
		var rad := minf(size.x, size.y) * 0.48
		draw_circle(ctr, rad, Color(0.14, 0.17, 0.15, 0.72))
		var yaw_r := deg_to_rad(_cam_yaw)
		var scale_px := rad / 22.0
		# Authentic LDOE green perimeter exit zone rendered inside the circular radar (matching live APK #1!)
		if show_exit_border:
			var border_m := 24.0
			var step_px := 5.0
			var gcol := Color(0.18, 0.62, 0.22, 0.48)
			var y_px := -rad
			while y_px <= rad:
				var x_px := -rad
				while x_px <= rad:
					if x_px * x_px + y_px * y_px <= (rad - 2.0) * (rad - 2.0):
						var rx_m := x_px / scale_px
						var rz_m := y_px / scale_px
						var wx := _player_pos.x + rx_m * cos(-yaw_r) - rz_m * sin(-yaw_r)
						var wz := _player_pos.z + rx_m * sin(-yaw_r) + rz_m * cos(-yaw_r)
						if absf(wx) >= border_m or absf(wz) >= border_m:
							draw_rect(Rect2(ctr + Vector2(x_px - step_px * 0.5, y_px - step_px * 0.5), Vector2(step_px, step_px)), gcol, true)
					x_px += step_px
				y_px += step_px
		var d45 := rad * 0.7071
		draw_line(ctr - Vector2(d45, d45), ctr + Vector2(d45, d45), Color(0.88, 0.92, 0.88, 0.18), 1.0)
		draw_line(ctr - Vector2(-d45, d45), ctr + Vector2(-d45, d45), Color(0.88, 0.92, 0.88, 0.18), 1.0)
		draw_arc(ctr, rad * 0.55, 0.0, TAU, 36, Color(0.88, 0.92, 0.88, 0.20), 1.0)
		draw_arc(ctr, rad, 0.0, TAU, 48, Color(0.88, 0.92, 0.88, 0.80), 2.2)
		for d in _dots:
			var rel := (d["pos"] as Vector3) - _player_pos
			var rx := rel.x * cos(yaw_r) - rel.z * sin(yaw_r)
			var rz := rel.x * sin(yaw_r) + rel.z * cos(yaw_r)
			var pt := Vector2(rx, rz) * scale_px
			if pt.length() > rad - 6.0:
				continue
			var p := ctr + pt
			var kind := str(d.get("kind", "other"))
			var col := d["col"] as Color
			if kind == "enemy":
				# Authentic LDOE red teardrop enemy radar marker!
				var drop := PackedVector2Array([p + Vector2(0, 6), p + Vector2(-4, -1), p + Vector2(0, -5), p + Vector2(4, -1)])
				draw_colored_polygon(drop, col)
			elif kind == "tree":
				# Small pine triangle silhouette matching screenshot #1
				var tri := PackedVector2Array([p + Vector2(0, -5.5), p + Vector2(-4.2, 3.5), p + Vector2(4.2, 3.5)])
				draw_colored_polygon(tri, col)
			elif kind == "chest":
				draw_rect(Rect2(p - Vector2(3.5, 3.5), Vector2(7, 7)), col, true)
			else:
				draw_circle(p, 3.2, col)
		var ang := -(_player_yaw - yaw_r) - PI * 0.5
		var fwd := Vector2(cos(ang), sin(ang))
		var perp := Vector2(-fwd.y, fwd.x)
		var poly := PackedVector2Array([ctr + fwd * 8.5, ctr - fwd * 5.0 + perp * 5.2, ctr - fwd * 2.5, ctr - fwd * 5.0 - perp * 5.2])
		draw_colored_polygon(poly, Color.WHITE)
