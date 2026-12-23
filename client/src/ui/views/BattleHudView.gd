class_name BattleHudView
extends Control
## 1-to-1 LDoE Battle HUD mounted directly from Battle.unity -> Battle/UI_MainScreen via UnityUiBuilder v2.

var player: PlayerController = null
var apk_ui: UnityUiBuilder.BuiltUi = null

var _joy_base: Control = null
var _joy_knob: Control = null
var _joy_knob_home: Vector2 = Vector2.ZERO
var _joy_active: bool = false
var _joy_center: Vector2 = Vector2.ZERO
var _joy_radius: float = 64.0

var _hp_bar: Control = null
var _hp_lbl: Label = null
var _player_name_lbl: Label = null
var _lvl_lbl: Label = null
var _xp_fill: Control = null
var _xp_hud: Control = null
var _debuff_row: HBoxContainer = null
var _debuff_hunger: TextureRect = null
var _debuff_thirst: TextureRect = null
var _debuff_stink: TextureRect = null
var _debuff_cold: TextureRect = null
var _debuff_gasmask: TextureRect = null
var _enemy_bar_obj: Control = null
var _enemy_name: Label = null
var _enemy_hp_lbl: Label = null
var _enemy_bar: Control = null
var _search_panel: Control = null
var _search_bar: ColorRect = null
var _search_world_pos: Vector3 = Vector3.ZERO
var _search_active: bool = false
var _loc_lbl: Label = null
var _weapon_icon: TextureRect = null
var _weapon_dur_bar: Control = null
var _q1_icon: TextureRect = null
var _q1_cnt: Label = null
var _q2_icon: TextureRect = null
var _q2_cnt: Label = null
var _sneak_icon: TextureRect = null
var _use_glow: Control = null
var _auto_glow: Control = null
var _build_btn: Control = null
var _combat_widgets: Array[Control] = []
var _shortcut_tips: Array[Control] = []
var _broken_slots: Dictionary = {}
var _minimap: Control = null
var _minimap_vp_rect: TextureRect = null
var _minimap_vp: SubViewport = null
var _minimap_cam: Camera3D = null
var _quest_tracker_btn: Button = null
var _quest_tracker_lbl: Label = null
var _speech_panel: PanelContainer = null
var _speech_lbl: Label = null
var _speech_timer: float = 0.0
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


func _attach_click_overlay(ctrl: Control, on_pressed: Callable, on_down: Callable = Callable(), on_up: Callable = Callable()) -> Button:
	if ctrl == null:
		return null
	var existing := UnityUiBuilder.get_button(ctrl)
	var btn: Button = existing as Button if existing is Button else null
	if btn == null:
		btn = Button.new()
		btn.name = "_HudClick"
		btn.flat = true
		btn.focus_mode = Control.FOCUS_NONE
		btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		var empty_sb := StyleBoxEmpty.new()
		btn.add_theme_stylebox_override("normal", empty_sb)
		btn.add_theme_stylebox_override("hover", empty_sb)
		btn.add_theme_stylebox_override("pressed", empty_sb)
		btn.add_theme_stylebox_override("disabled", empty_sb)
		ctrl.add_child(btn)
	if on_pressed.is_valid():
		btn.pressed.connect(on_pressed)
	if on_down.is_valid():
		btn.button_down.connect(on_down)
	if on_up.is_valid():
		btn.button_up.connect(on_up)
	return btn


func _hide_nodes(names: Array[String]) -> void:
	if apk_ui == null:
		return
	for nm in names:
		var c := apk_ui.find_first(nm)
		if c != null:
			c.visible = false


func _set_tree_mouse_ignore(node: Node) -> void:
	if node is Control and not (node is BaseButton):
		(node as Control).mouse_filter = Control.MOUSE_FILTER_IGNORE
	for ch in node.get_children():
		_set_tree_mouse_ignore(ch)


func _build_hud() -> void:
	# 0. Damage & Status edge overlays (matching Battle.unity DamageVignette / RadiationVignette)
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

	# 1. Mount real 1-to-1 Battle.unity -> UI_MainScreen via UnityUiBuilder v2
	var vp_sz := Vector2(1280.0, 720.0)
	apk_ui = UnityUiBuilder.build_from_pack("Battle/UI_MainScreen", vp_sz, UiSpriteHelper.font_regular(), false, UnityUiBuilder.LDOE_REF_RES)
	if apk_ui == null or apk_ui.root == null:
		push_error("[BattleHudView] Failed to mount Battle/UI_MainScreen from packs/ui.ldoepak")
		return
	apk_ui.root.visible = true
	_set_tree_mouse_ignore(apk_ui.root)
	add_child(apk_ui.root)

	# Hide live-service / online / unused store clutter for clean offline 1-to-1 HUD
	_hide_nodes([
		"Vignette", "CurrencyPanel", "TopPanel", "ScorePanel", "NoiseLevel", "BuffsDescriptions",
		"Button_Social", "Events", "ImgSeparator", "ImgSeparatorForStateGr", "Separator",
		"Button_EndGameShop", "Button_Season", "Button_Calendar", "Button_Store", "Button_Inbox",
		"Button_Switch_Base", "Button_WeaponPerk", "Button_Skill", "NotificationsPanel",
		"GoToSquad", "RidingModePanel", "LeaderMark", "RevivalMark", "StatusPanel",
		"UiHudButtonControll", "UiHudCompanionAbilityButton", "UiHudCompanionUseButton",
		"UiHudCompanionModeButton", "ZombieTypePanel", "PanelAuto",
	])

	# Collect real APK SingleShortcutTip badges (Space, E, Q, B, Ctrl, T) for desktop mode
	for tip_v in apk_ui.find_all_by_script("SingleShortcutTip"):
		if tip_v is Control:
			_shortcut_tips.append(tip_v as Control)

	# 2. Player HealthPanel (exact APK HP_Bar FILL(0), HP count, PlayerName)
	var hp_panel := apk_ui.find_first("HealthPanel")
	if hp_panel != null:
		_hp_bar = UnityUiBuilder.find_node(hp_panel, "HP_Bar")
		var hp_back := UnityUiBuilder.find_node(hp_panel, "HP_Bar_Back")
		var hp_debuff := UnityUiBuilder.find_node(hp_panel, "HP_Debuff")
		var hp_hot := UnityUiBuilder.find_node(hp_panel, "HP_Heal_Over_Time")
		if hp_back != null: UnityUiBuilder.set_image_fill(hp_back, 0.0)
		if hp_debuff != null: UnityUiBuilder.set_image_fill(hp_debuff, 0.0)
		if hp_hot != null: UnityUiBuilder.set_image_fill(hp_hot, 0.0)
		var hp_img := UnityUiBuilder.find_node(hp_panel, "Image")
		if hp_img != null:
			# Unity ContentSizeFitter auto-sizes green HP badge pill flush-right over HP bar
			hp_img.anchor_left = 1.0; hp_img.anchor_right = 1.0
			hp_img.anchor_top = 0.0; hp_img.anchor_bottom = 0.0
			hp_img.offset_left = -56.0; hp_img.offset_right = 0.0
			hp_img.offset_top = 2.0; hp_img.offset_bottom = 26.0
			_hp_lbl = UnityUiBuilder.find_label(hp_img)
			if _hp_lbl != null:
				_hp_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_hp_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				_hp_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		var name_panel := UnityUiBuilder.find_node(hp_panel, "NamePanel")
		_player_name_lbl = UnityUiBuilder.find_label(name_panel) if name_panel != null else null
		if _player_name_lbl != null:
			_player_name_lbl.text = WorldState.player_name
			_player_name_lbl.offset_left = 0.0
			_player_name_lbl.offset_right = 200.0

		# Location subtitle + survival debuff row neatly tucked beneath HealthPanel
		_loc_lbl = Label.new()
		_loc_lbl.text = ""
		_loc_lbl.position = Vector2(18, 48)
		_loc_lbl.add_theme_font_size_override("font_size", 13)
		_loc_lbl.add_theme_color_override("font_color", Color(0.88, 0.92, 0.86, 0.88))
		_loc_lbl.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
		_loc_lbl.add_theme_constant_override("outline_size", 2)
		_loc_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		hp_panel.add_child(_loc_lbl)

		_debuff_row = HBoxContainer.new()
		_debuff_row.position = Vector2(18, 68)
		_debuff_row.add_theme_constant_override("separation", 6)
		_debuff_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
		hp_panel.add_child(_debuff_row)
		_debuff_hunger = _make_debuff_icon("Icon_HungerTime", Color(1.0, 0.72, 0.28))
		_debuff_thirst = _make_debuff_icon("Icon_ThirstTime", Color(0.36, 0.78, 1.0))
		_debuff_stink = _make_debuff_icon("Icon_Stink", Color(0.55, 0.92, 0.34))
		_debuff_cold = _make_debuff_icon("Icon_Freeze", Color(0.52, 0.86, 1.0))
		_debuff_gasmask = _make_debuff_icon("Icon_GasMask", Color(0.75, 0.95, 0.78))

	# 3. EnemyHealthPanel (exact APK HP_Bar FILL(0), TxtHealthCount, TxtName)
	var ep := apk_ui.find_first("EnemyHealthPanel")
	if ep != null:
		_enemy_bar_obj = UnityUiBuilder.find_node(ep, "Bar_Object")
		if _enemy_bar_obj != null:
			_enemy_bar_obj.visible = false
			_enemy_bar = UnityUiBuilder.find_node(_enemy_bar_obj, "HP_Bar")
			var eb_back := UnityUiBuilder.find_node(_enemy_bar_obj, "HP_Bar_Back")
			if eb_back != null: UnityUiBuilder.set_image_fill(eb_back, 0.0)
			var eb_cnt := UnityUiBuilder.find_node(_enemy_bar_obj, "TxtHealthCount")
			_enemy_hp_lbl = UnityUiBuilder.find_label(eb_cnt) if eb_cnt != null else null
			var eb_nm := UnityUiBuilder.find_node(_enemy_bar_obj, "TxtName")
			_enemy_name = eb_nm as Label if eb_nm is Label else UnityUiBuilder.find_label(eb_nm)

	# 4. Panel_Exp (exact APK Bar_Exp FILL(0), LevelNumber)
	var exp_p := apk_ui.find_first("Panel_Exp")
	if exp_p != null:
		exp_p.offset_top -= 26.0
		exp_p.offset_bottom -= 26.0
		_xp_fill = UnityUiBuilder.find_node(exp_p, "Bar_Exp")
		var exp_back := UnityUiBuilder.find_node(exp_p, "Bar_Exp_Back")
		if exp_back != null: UnityUiBuilder.set_image_fill(exp_back, 0.0)
		var lvl_p := UnityUiBuilder.find_node(exp_p, "LevelPanel")
		if lvl_p != null:
			lvl_p.offset_left = -74.0; lvl_p.offset_right = -6.0
		var lvl_n := UnityUiBuilder.find_node(exp_p, "LevelNumber")
		_lvl_lbl = lvl_n as Label if lvl_n is Label else UnityUiBuilder.find_label(lvl_n)
		var lvl_up_lbl := UnityUiBuilder.find_node(exp_p, "Label")
		if lvl_up_lbl != null: lvl_up_lbl.visible = false
		_xp_hud = UnityUiBuilder.find_node(exp_p, "XP_Hud")
		if _xp_hud != null: _xp_hud.visible = false

	# 5. Combat & Action Buttons from NormalModePanel (exact APK layout & sprites!)
	var atk_btn := apk_ui.find_first("Button_Attack")
	if atk_btn != null:
		_combat_widgets.append(atk_btn)
		_weapon_icon = UnityUiBuilder.find_node(atk_btn, "Icon") as TextureRect
		var dur_bar := UnityUiBuilder.find_node(atk_btn, "DurabilityBar")
		if dur_bar != null:
			UnityUiBuilder.set_image_fill(dur_bar, 1.0)
			_weapon_dur_bar = UnityUiBuilder.find_node(dur_bar, "Level")
		if _weapon_dur_bar == null:
			_weapon_dur_bar = dur_bar
		var locked_bar := UnityUiBuilder.find_node(atk_btn, "Locked")
		if locked_bar != null: locked_bar.visible = false
		_attach_click_overlay(
			atk_btn,
			Callable(),
			func() -> void:
				InputHub.set_attack_held(true)
				InputHub.emit_action("attack"),
			func() -> void: InputHub.set_attack_held(false)
		)

	var use_btn := apk_ui.find_first("Button_Use")
	if use_btn != null:
		_combat_widgets.append(use_btn)
		_use_glow = UnityUiBuilder.find_node(use_btn, "Glow")
		if _use_glow != null: _use_glow.visible = false
		var use_dot := UnityUiBuilder.find_node(use_btn, "Image")
		if use_dot != null: use_dot.visible = false
		_attach_click_overlay(use_btn, func() -> void: InputHub.emit_action("interact"))

	var sneak_btn := apk_ui.find_first("Button_RightAngle")
	if sneak_btn != null:
		_combat_widgets.append(sneak_btn)
		# Keep Sneak circular button inside bottom-right safe area (matching 05_home_base.png!)
		sneak_btn.offset_left = -104.0; sneak_btn.offset_right = -12.0
		sneak_btn.offset_top = -98.0; sneak_btn.offset_bottom = -6.0
		var sr := UnityUiBuilder.find_node(sneak_btn, "Root")
		if sr != null:
			sr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			var sbg := UnityUiBuilder.find_node(sr, "ButtonBG")
			if sbg != null:
				sbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				sbg.self_modulate = Color(0.18, 0.20, 0.20, 0.56)
			var sc_content := UnityUiBuilder.find_node(sr, "Content")
			if sc_content != null:
				sc_content.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_sneak_icon = UnityUiBuilder.find_node(sc_content, "Image") as TextureRect
				if _sneak_icon != null:
					_sneak_icon.visible = true
					_sneak_icon.anchor_left = 0.5; _sneak_icon.anchor_right = 0.5
					_sneak_icon.anchor_top = 0.5; _sneak_icon.anchor_bottom = 0.5
					_sneak_icon.offset_left = -22.0; _sneak_icon.offset_right = 22.0
					_sneak_icon.offset_top = -22.0; _sneak_icon.offset_bottom = 22.0
					UiSpriteHelper.apply_sprite(_sneak_icon, "Icon_SneakingOff")
				var sc_txt := UnityUiBuilder.find_node(sc_content, "Text")
				if sc_txt != null: sc_txt.visible = false
		var sc_cd := UnityUiBuilder.find_node(sneak_btn, "Cooldown")
		if sc_cd != null: sc_cd.visible = false
		_attach_click_overlay(sneak_btn, func() -> void: InputHub.emit_action("sneak_toggle"))

	var auto_btn := apk_ui.find_first("Button_LeftAngle")
	if auto_btn != null:
		# Keep AUTO circular button inside bottom-left safe area (matching 05_home_base.png!)
		auto_btn.offset_left = 20.0; auto_btn.offset_right = 104.0
		auto_btn.offset_top = -96.0; auto_btn.offset_bottom = -12.0
		var ar := UnityUiBuilder.find_node(auto_btn, "Root")
		if ar != null:
			ar.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			var abg := UnityUiBuilder.find_node(ar, "ButtonBG")
			if abg != null:
				abg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				abg.self_modulate = Color(0.18, 0.20, 0.20, 0.56)
			var ac_content := UnityUiBuilder.find_node(ar, "Content")
			if ac_content != null:
				ac_content.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				var aimg := UnityUiBuilder.find_node(ac_content, "Image") as TextureRect
				if aimg != null:
					aimg.visible = true
					aimg.anchor_left = 0.5; aimg.anchor_right = 0.5
					aimg.anchor_top = 0.5; aimg.anchor_bottom = 0.5
					aimg.offset_left = -16.0; aimg.offset_right = 16.0
					aimg.offset_top = -24.0; aimg.offset_bottom = 4.0
				var atxt := UnityUiBuilder.find_node(ac_content, "Text") as Label
				if atxt != null:
					atxt.visible = true
					atxt.anchor_left = 0.0; atxt.anchor_right = 1.0
					atxt.anchor_top = 0.5; atxt.anchor_bottom = 0.5
					atxt.offset_left = 0.0; atxt.offset_right = 0.0
					atxt.offset_top = 4.0; atxt.offset_bottom = 26.0
					atxt.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
					atxt.add_theme_font_size_override("font_size", 14)
		var ac_cd := UnityUiBuilder.find_node(auto_btn, "Cooldown")
		if ac_cd != null: ac_cd.visible = false
		_auto_glow = UnityUiBuilder.find_node(auto_btn, "Border")
		_attach_click_overlay(auto_btn, func() -> void: InputHub.emit_action("auto_toggle"))

	var q1_btn := apk_ui.find_first("Button_QuickSlot")
	if q1_btn != null:
		_combat_widgets.append(q1_btn)
		_q1_icon = UnityUiBuilder.find_node(q1_btn, "Icon") as TextureRect
		var q1_t := UnityUiBuilder.find_node(q1_btn, "Text")
		_q1_cnt = q1_t as Label if q1_t is Label else UnityUiBuilder.find_label(q1_t)
		var q1_dd := UnityUiBuilder.find_node(q1_btn, "DroneDurability")
		if q1_dd != null: q1_dd.visible = false
		var q1_gl := UnityUiBuilder.find_node(q1_btn, "Glow")
		if q1_gl != null: q1_gl.visible = false
		_attach_click_overlay(q1_btn, func() -> void: InputHub.emit_action("quick_1"))

	var q2_btn := apk_ui.find_first("Button_QuickSlot_second")
	if q2_btn != null:
		_combat_widgets.append(q2_btn)
		_q2_icon = UnityUiBuilder.find_node(q2_btn, "Icon") as TextureRect
		var q2_t := UnityUiBuilder.find_node(q2_btn, "Text")
		_q2_cnt = q2_t as Label if q2_t is Label else UnityUiBuilder.find_label(q2_t)
		var q2_gl := UnityUiBuilder.find_node(q2_btn, "Glow")
		if q2_gl != null: q2_gl.visible = false
		_attach_click_overlay(q2_btn, func() -> void: InputHub.emit_action("quick_2"))

	_build_btn = apk_ui.find_first("Button_Build")
	if _build_btn != null:
		var bg_as := UnityUiBuilder.find_node(_build_btn, "BG_ActiveSkill")
		if bg_as != null: bg_as.visible = false
		var gl_as := UnityUiBuilder.find_node(_build_btn, "Glow_ActiveSkill")
		if gl_as != null: gl_as.visible = false
		var gl_b := UnityUiBuilder.find_node(_build_btn, "Glow")
		if gl_b != null: gl_b.visible = false
		_build_btn.visible = false
		_attach_click_overlay(_build_btn, func() -> void: InputHub.emit_action("toggle_build"))

	# 6. SecondaryButtonsPanel (Backpack, Craft, Acts/Quests) + ButtonSettings
	var btn_bag := apk_ui.find_first("Button_Backpack")
	if btn_bag != null:
		_combat_widgets.append(btn_bag)
		var b_notif := UnityUiBuilder.find_node(btn_bag, "Notification")
		if b_notif != null: b_notif.visible = false
		_attach_click_overlay(btn_bag, func() -> void: InputHub.emit_action("toggle_inventory"))
	var btn_craft := apk_ui.find_first("Button_Craft")
	if btn_craft != null:
		_combat_widgets.append(btn_craft)
		var c_notif := UnityUiBuilder.find_node(btn_craft, "Notification")
		if c_notif != null: c_notif.visible = false
		var c_num := UnityUiBuilder.find_node(btn_craft, "Numbers")
		if c_num != null: c_num.visible = false
		_attach_click_overlay(btn_craft, func() -> void: InputHub.emit_action("toggle_craft"))
	var btn_acts := apk_ui.find_first("Button_Acts")
	if btn_acts != null:
		var a_notif := UnityUiBuilder.find_node(btn_acts, "Notification")
		if a_notif != null: a_notif.visible = false
		_attach_click_overlay(btn_acts, func() -> void: InputHub.emit_action("toggle_quests"))
	var btn_set := apk_ui.find_first("ButtonSettings")
	if btn_set != null:
		var set_notif := UnityUiBuilder.find_node(btn_set, "Notification")
		if set_notif != null: set_notif.visible = false
		var gift_badge := UnityUiBuilder.find_node(btn_set, "Gift")
		if gift_badge != null: gift_badge.visible = false
		var set_ic := UnityUiBuilder.find_node(btn_set, "Icon")
		if set_ic != null:
			for sub in set_ic.get_children():
				if sub is Control:
					(sub as Control).visible = false
		_attach_click_overlay(btn_set, func() -> void: InputHub.emit_action("toggle_settings"))

	# 7. BrokenEquipPanel (Head/Body/Legs/Boots/Weapon low-durability indicators)
	var bep := apk_ui.find_first("BrokenEquipPanel")
	if bep != null:
		for pair in [["head", "Head"], ["torso", "Body"], ["legs", "Legs"], ["feet", "Boots"], ["weapon", "Weapon"]]:
			var n := UnityUiBuilder.find_node(bep, str(pair[1]))
			if n != null:
				n.visible = false
				_broken_slots[str(pair[0])] = n

	# 8. Real APK DpadController (dpad + joystick)
	var dpad_ctrl := apk_ui.find_first("DpadController")
	if dpad_ctrl != null:
		_joy_base = UnityUiBuilder.find_node(dpad_ctrl, "dpad")
		if _joy_base == null:
			_joy_base = dpad_ctrl
		_joy_knob = UnityUiBuilder.find_node(_joy_base, "joystick")
		if _joy_knob != null:
			_joy_knob_home = _joy_knob.position

	# 9. Minimap_Object: mount live Top-Down Orthographic MiniMapCamera + Radar Pointer Overlay inside exact APK frame!
	var mm_host := apk_ui.find_first("Minimap_Object")
	if mm_host != null:
		_build_live_minimap(mm_host)

	# 10. Floating World Search / Harvest progress bar (108x7px matching 12_apk_loot.png)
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

	# 11. Top-Left Survivor's Path Quest Tracker strip (matching 05_home_base.png)
	_quest_tracker_btn = Button.new()
	_quest_tracker_btn.name = "QuestTrackerChip"
	_quest_tracker_btn.position = Vector2(20, 102)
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

	# 12. Authentic LDoE world-projected Survivor speech bubble (matching 05_home_base.png!)
	_speech_panel = PanelContainer.new()
	_speech_panel.name = "SurvivorSpeechBubble"
	_speech_panel.visible = false
	_speech_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_speech_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.07, 0.08, 0.07, 0.78), Color(0.25, 0.27, 0.25, 0.35), 1, 2))
	add_child(_speech_panel)
	var sp_pad := MarginContainer.new()
	sp_pad.add_theme_constant_override("margin_left", 12)
	sp_pad.add_theme_constant_override("margin_right", 12)
	sp_pad.add_theme_constant_override("margin_top", 7)
	sp_pad.add_theme_constant_override("margin_bottom", 7)
	sp_pad.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_speech_panel.add_child(sp_pad)
	_speech_lbl = Label.new()
	_speech_lbl.custom_minimum_size = Vector2(280, 0)
	_speech_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_speech_lbl.add_theme_font_size_override("font_size", 15)
	_speech_lbl.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94))
	if UiSpriteHelper.font_regular() != null:
		_speech_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	_speech_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	sp_pad.add_child(_speech_lbl)


func _build_live_minimap(mm_host: Control) -> void:
	# Circular-masked SubViewport sharing main World3D + Battle.unity MiniMapCamera (ortho size=30, top-down)
	_minimap_vp = SubViewport.new()
	_minimap_vp.name = "MiniMapViewport"
	_minimap_vp.size = Vector2i(192, 192)
	_minimap_vp.render_target_update_mode = SubViewport.UPDATE_ALWAYS
	_minimap_vp.transparent_bg = false
	_minimap_vp.msaa_3d = Viewport.MSAA_DISABLED
	add_child(_minimap_vp)

	_minimap_cam = Camera3D.new()
	_minimap_cam.name = "MiniMapCamera"
	_minimap_cam.physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	_minimap_cam.projection = Camera3D.PROJECTION_ORTHOGONAL
	_minimap_cam.size = 38.0
	_minimap_cam.near = 1.0
	_minimap_cam.far = 120.0
	_minimap_cam.current = true
	_minimap_vp.add_child(_minimap_cam)

	_minimap_vp_rect = TextureRect.new()
	_minimap_vp_rect.name = "LiveMiniMapFeed"
	_minimap_vp_rect.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_minimap_vp_rect.offset_left = 4; _minimap_vp_rect.offset_top = 4
	_minimap_vp_rect.offset_right = -4; _minimap_vp_rect.offset_bottom = -4
	_minimap_vp_rect.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	_minimap_vp_rect.stretch_mode = TextureRect.STRETCH_SCALE
	_minimap_vp_rect.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_minimap_vp_rect.texture = _minimap_vp.get_texture()
	# Circular clip shader for clean radar disc
	var csh := Shader.new()
	csh.code = """shader_type canvas_item;
void fragment() {
	vec2 d = UV - vec2(0.5);
	if (dot(d, d) > 0.245) discard;
	vec4 c = texture(TEXTURE, UV);
	COLOR = vec4(c.rgb * 0.85, 0.88);
}"""
	var cmat := ShaderMaterial.new()
	cmat.shader = csh
	_minimap_vp_rect.material = cmat
	mm_host.add_child(_minimap_vp_rect)
	mm_host.move_child(_minimap_vp_rect, 0)

	_minimap = MinimapRadar.new()
	_minimap.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_minimap.mouse_filter = Control.MOUSE_FILTER_IGNORE
	mm_host.add_child(_minimap)


func _connect_events() -> void:
	EventBus.player_hp_changed.connect(func(hp: int, mhp: int) -> void:
		if _hp_lbl != null:
			_hp_lbl.text = str(hp)
		if _hp_bar != null:
			UnityUiBuilder.set_image_fill(_hp_bar, clampf(float(hp) / float(maxi(1, mhp)), 0.0, 1.0))
	)
	EventBus.damage_dealt.connect(func(target: Node, amt: int, _crit: bool, _wp: Vector3) -> void:
		if target == player and amt > 0:
			_dmg_vignette_alpha = minf(0.42, _dmg_vignette_alpha + 0.28)
	)
	EventBus.player_xp_changed.connect(func(lvl: int, xp: int, next_xp: int) -> void:
		if _lvl_lbl != null:
			_lvl_lbl.text = str(lvl)
		if _xp_fill != null:
			UnityUiBuilder.set_image_fill(_xp_fill, clampf(float(xp) / float(maxi(1, next_xp)), 0.0, 1.0))
	)
	EventBus.player_sneak_changed.connect(func(act: bool) -> void:
		if _sneak_icon != null:
			UiSpriteHelper.apply_sprite(_sneak_icon, "Icon_SneakingOn" if act else "Icon_SneakingOff")
	)
	EventBus.player_auto_changed.connect(func(act: bool) -> void:
		if _auto_glow != null:
			_auto_glow.self_modulate = Color(0.24, 0.95, 0.80, 1.0) if act else Color(1.0, 1.0, 1.0, 0.65)
	)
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
	EventBus.speech_bubble_requested.connect(show_speech_bubble)
	EventBus.location_changed.connect(func(lid: String, floor_i: int) -> void:
		visible = (lid != "global_map")
		if _speech_panel != null and lid != "home_base":
			_speech_panel.visible = false
			_speech_timer = 0.0
		if _build_btn != null:
			_build_btn.visible = (lid == "home_base")
		if _minimap != null:
			(_minimap as MinimapRadar).show_exit_border = (lid != "global_map") and not (lid == "bunker_alfa" and floor_i >= 1) and not (lid == "bunker_bravo" and floor_i >= 1)
		if _loc_lbl != null:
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
	for tip in _shortcut_tips:
		if is_instance_valid(tip):
			tip.visible = not _mobile_layout


func set_build_mode_active(active: bool) -> void:
	for w in _combat_widgets:
		if is_instance_valid(w):
			w.visible = not active
	if _build_btn != null:
		_build_btn.visible = (not active) and (WorldState.current_location_id == "home_base")


func _refresh_all() -> void:
	if player == null:
		return
	if _player_name_lbl != null:
		_player_name_lbl.text = WorldState.player_name
	if _hp_lbl != null:
		_hp_lbl.text = str(player.health.hp)
	if _hp_bar != null:
		UnityUiBuilder.set_image_fill(_hp_bar, clampf(float(player.health.hp) / float(maxi(1, player.health.max_hp)), 0.0, 1.0))
	if _lvl_lbl != null:
		_lvl_lbl.text = str(WorldState.player_level)
	if _xp_fill != null:
		UnityUiBuilder.set_image_fill(_xp_fill, clampf(float(WorldState.player_xp) / float(maxi(1, WorldState.get_xp_for_next_level())), 0.0, 1.0))
	_refresh_equipment_icons()
	_refresh_debuff_icons()


func _make_debuff_icon(sprite_name: String, tint: Color) -> TextureRect:
	var tr := TextureRect.new()
	tr.custom_minimum_size = Vector2(26, 26)
	tr.visible = false
	tr.modulate = tint
	tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(tr, sprite_name)
	_debuff_row.add_child(tr)
	return tr


func _refresh_debuff_icons() -> void:
	if player == null or player.status == null:
		return
	if _debuff_hunger != null: _debuff_hunger.visible = player.status.hunger <= 25.0
	if _debuff_thirst != null: _debuff_thirst.visible = player.status.thirst <= 25.0
	if _debuff_stink != null: _debuff_stink.visible = player.status.is_stinky()
	if _debuff_cold != null: _debuff_cold.visible = player.status.cold >= 35.0
	if _debuff_gasmask != null: _debuff_gasmask.visible = player.equipment != null and player.equipment.has_gas_mask()


func _refresh_equipment_icons() -> void:
	if player == null:
		return
	var w := player.equipment.get_slot("weapon")
	if _weapon_icon != null:
		if InventoryComp.is_slot_empty(w):
			UiSpriteHelper.apply_sprite(_weapon_icon, "Icon_Attack")
		else:
			UiSpriteHelper.apply_item_icon(_weapon_icon, str(w.get("item_id", "")))
	if _weapon_dur_bar != null:
		var wdef := player.equipment.get_weapon_def()
		var mdur := int(wdef.get("durability", 0))
		if mdur > 0 and not InventoryComp.is_slot_empty(w):
			_weapon_dur_bar.visible = true
			UnityUiBuilder.set_image_fill(_weapon_dur_bar, clampf(float(w.get("durability", mdur)) / float(mdur), 0.0, 1.0))
		else:
			_weapon_dur_bar.visible = false
	# Update BrokenEquipPanel warnings (<25% durability)
	for slot_k in _broken_slots.keys():
		var ctrl := _broken_slots[slot_k] as Control
		var sl := player.equipment.get_slot(str(slot_k))
		if InventoryComp.is_slot_empty(sl):
			ctrl.visible = false
		else:
			var idef := ConfigDB.get_item(str(sl.get("item_id", "")))
			var md := int(idef.get("durability", 0))
			ctrl.visible = md > 0 and float(sl.get("durability", md)) / float(md) <= 0.25

	var q1 := player.equipment.get_slot("quick_1")
	if _q1_icon != null: UiSpriteHelper.apply_item_icon(_q1_icon, str(q1.get("item_id", "")))
	if _q1_cnt != null: _q1_cnt.text = str(int(q1.get("count", 0))) if int(q1.get("count", 0)) > 1 else ""
	var q2 := player.equipment.get_slot("quick_2")
	if _q2_icon != null: UiSpriteHelper.apply_item_icon(_q2_icon, str(q2.get("item_id", "")))
	if _q2_cnt != null: _q2_cnt.text = str(int(q2.get("count", 0))) if int(q2.get("count", 0)) > 1 else ""


func _on_enemy_target(target: Node) -> void:
	if _enemy_bar_obj == null:
		return
	if target == null or not is_instance_valid(target) or not target.has_method("is_alive_enemy"):
		_enemy_bar_obj.visible = false
		return
	if not bool(target.call("is_alive_enemy")):
		_enemy_bar_obj.visible = false
		return
	var th: HealthComp = target.get("health") as HealthComp
	if th == null:
		_enemy_bar_obj.visible = false
		return
	_enemy_bar_obj.visible = true
	var dname := str(target.get("display_name")) if target.get("display_name") != null else str(target.get("enemy_name"))
	if _enemy_name != null: _enemy_name.text = dname
	if _enemy_hp_lbl != null: _enemy_hp_lbl.text = str(th.hp)
	if _enemy_bar != null:
		UnityUiBuilder.set_image_fill(_enemy_bar, clampf(float(th.hp) / float(maxi(1, th.max_hp)), 0.0, 1.0))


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


func show_speech_bubble(text: String, duration: float = 5.5) -> void:
	if _speech_panel == null or _speech_lbl == null or text.is_empty():
		return
	_speech_lbl.text = text
	_speech_timer = maxf(1.0, duration)
	_speech_panel.visible = true
	_speech_panel.modulate.a = 1.0
	_update_speech_bubble_pos()


func _update_speech_bubble_pos() -> void:
	if _speech_panel == null or not _speech_panel.visible:
		return
	var cam := get_viewport().get_camera_3d() if get_viewport() != null else null
	var anchor := (player.global_position + Vector3(0.0, 2.45, 0.0)) if is_instance_valid(player) else Vector3(0.0, 2.45, 0.0)
	var bsz := _speech_panel.get_combined_minimum_size()
	if cam != null and not cam.is_position_behind(anchor):
		var sp := cam.unproject_position(anchor)
		_speech_panel.position = Vector2(clampf(sp.x - bsz.x * 0.5, 16.0, 1264.0 - bsz.x), clampf(sp.y - bsz.y - 8.0, 64.0, 640.0 - bsz.y))
	else:
		_speech_panel.position = Vector2(640.0 - bsz.x * 0.5, 210.0)


func _process(delta: float) -> void:
	if _search_active:
		_update_search_bar_pos()
	if _speech_timer > 0.0 and _speech_panel != null:
		_speech_timer -= delta
		_update_speech_bubble_pos()
		if _speech_timer <= 0.0:
			_speech_panel.visible = false
		elif _speech_timer < 0.6:
			_speech_panel.modulate.a = clampf(_speech_timer / 0.6, 0.0, 1.0)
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
	if _minimap_cam != null and player != null and visible:
		if _minimap_vp != null and get_viewport() != null and _minimap_vp.world_3d != get_viewport().world_3d:
			_minimap_vp.world_3d = get_viewport().world_3d
		_minimap_cam.global_position = Vector3(player.global_position.x, 42.0, player.global_position.z)
		_minimap_cam.rotation_degrees = Vector3(-90.0, player.camera_yaw_deg, 0.0)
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
	if _joy_base == null or not _joy_base.visible:
		return
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_LEFT:
			if mb.pressed and _joy_base.get_global_rect().has_point(mb.position):
				_joy_active = true
				_joy_center = _joy_base.get_global_rect().get_center()
				_joy_radius = maxf(36.0, minf(_joy_base.size.x, _joy_base.size.y) * 0.38)
				_update_joystick(mb.position)
			elif not mb.pressed and _joy_active:
				_reset_joystick()
	elif event is InputEventMouseMotion and _joy_active:
		_update_joystick((event as InputEventMouseMotion).position)


func _update_joystick(screen_pos: Vector2) -> void:
	var delta := screen_pos - _joy_center
	if delta.length() > _joy_radius:
		delta = delta.normalized() * _joy_radius
	if _joy_knob != null:
		_joy_knob.position = _joy_knob_home + delta
	InputHub.set_virtual_stick(delta / _joy_radius)


func _reset_joystick() -> void:
	_joy_active = false
	if _joy_knob != null:
		_joy_knob.position = _joy_knob_home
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
		var yaw_r := deg_to_rad(_cam_yaw)
		var scale_px := rad / 19.0
		if show_exit_border:
			var border_m := 24.0
			var step_px := 5.0
			var gcol := Color(0.18, 0.68, 0.24, 0.42)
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
		draw_line(ctr - Vector2(d45, d45), ctr + Vector2(d45, d45), Color(0.88, 0.92, 0.88, 0.16), 1.0)
		draw_line(ctr - Vector2(-d45, d45), ctr + Vector2(-d45, d45), Color(0.88, 0.92, 0.88, 0.16), 1.0)
		draw_arc(ctr, rad * 0.55, 0.0, TAU, 36, Color(0.88, 0.92, 0.88, 0.18), 1.0)
		draw_arc(ctr, rad, 0.0, TAU, 48, Color(0.88, 0.92, 0.88, 0.82), 2.0)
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
				var drop := PackedVector2Array([p + Vector2(0, 6), p + Vector2(-4, -1), p + Vector2(0, -5), p + Vector2(4, -1)])
				draw_colored_polygon(drop, col)
			elif kind == "tree":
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
