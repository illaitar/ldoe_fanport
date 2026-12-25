class_name BattleHudView
extends Control
## Authentic 1-to-1 LDoE 1.55.2 Battle HUD & Real APK Minimap built directly from
## packs/sprites.ldoepak + packs/textures.ldoepak (Minimap_Atlas & Minimap_Radar) + minimap_uvs.

var player: PlayerController = null
var apk_ui: UnityUiBuilder.BuiltUi = null

var _joy_base: Control = null
var _joy_knob: Control = null
var _joy_knob_home: Vector2 = Vector2.ZERO
var _hud_slow_accum: float = 0.0
var _joy_active: bool = false
var _joy_center: Vector2 = Vector2.ZERO
var _joy_radius: float = 54.0

var _hp_bar: ColorRect = null
var _hp_bar_max_w: float = 228.0
var _hp_lbl: Label = null
var _player_name_lbl: Label = null
var _rank_lbl: Label = null
var _lvl_lbl: Label = null
var _xp_fill: ColorRect = null
var _xp_track: Control = null

var _debuff_row: HBoxContainer = null
var _debuff_hunger: TextureRect = null
var _debuff_thirst: TextureRect = null
var _debuff_stink: TextureRect = null
var _debuff_cold: TextureRect = null
var _debuff_gasmask: TextureRect = null

var _enemy_bar_obj: Control = null
var _enemy_name: Label = null
var _enemy_hp_lbl: Label = null
var _enemy_bar: ColorRect = null

var _search_panel: Control = null
var _search_bar: ColorRect = null
var _search_world_pos: Vector3 = Vector3.ZERO
var _search_active: bool = false

var _weapon_icon: TextureRect = null
var _weapon_dur_bar: ColorRect = null
var _weapon_dur_bg: Control = null
var _q1_btn: Control = null
var _q1_icon: TextureRect = null
var _q1_cnt: Label = null
var _q2_btn: Control = null
var _q2_icon: TextureRect = null
var _q2_cnt: Label = null
var _active_skill_btn: Control = null
var _active_skill_lbl: Label = null
var _weapon_skill_btn: Control = null
var _weapon_skill_lbl: Label = null
var _sneak_icon: TextureRect = null
var _use_btn: Control = null
var _use_glow: TextureRect = null
var _use_bg: TextureRect = null
var _auto_glow: TextureRect = null
var _build_btn: Control = null
var _inbox_btn: Control = null
var _combat_widgets: Array[Control] = []

var _minimap_view: ApkMinimapView = null
var _quest_panel: Control = null
var _quest_title_lbl: Label = null
var _quest_task_lbl: Label = null
var _quest_collapsed: bool = false
var _quest_collapse_lbl: Label = null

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


func _make_font_label(txt: String, sz: int, col: Color, bold: bool = false) -> Label:
	var l := Label.new()
	l.text = txt
	l.add_theme_font_size_override("font_size", sz)
	l.add_theme_color_override("font_color", col)
	l.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.75))
	l.add_theme_constant_override("shadow_offset_x", 1)
	l.add_theme_constant_override("shadow_offset_y", 1)
	l.add_theme_color_override("font_outline_color", Color(0.0, 0.0, 0.0, 0.74))
	l.add_theme_constant_override("outline_size", 2)
	var fnt: Font = UiSpriteHelper.font_bold() if bold else UiSpriteHelper.font_regular()
	if fnt != null:
		l.add_theme_font_override("font", fnt)
	l.mouse_filter = Control.MOUSE_FILTER_IGNORE
	return l


func _make_sprite_rect(sp_name: String, col: Color = Color.WHITE, keep_aspect: bool = true) -> TextureRect:
	var tr := TextureRect.new()
	tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	tr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED if keep_aspect else TextureRect.STRETCH_SCALE
	tr.self_modulate = col
	tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if not sp_name.is_empty():
		UiSpriteHelper.apply_sprite(tr, sp_name)
	return tr


func _attach_click(host: Control, on_pressed: Callable, on_down: Callable = Callable(), on_up: Callable = Callable()) -> Button:
	var btn := Button.new()
	btn.name = "_Click"
	btn.flat = true
	btn.focus_mode = Control.FOCUS_NONE
	btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	var empty_sb := StyleBoxEmpty.new()
	btn.add_theme_stylebox_override("normal", empty_sb)
	btn.add_theme_stylebox_override("hover", empty_sb)
	btn.add_theme_stylebox_override("pressed", empty_sb)
	btn.add_theme_stylebox_override("disabled", empty_sb)
	if on_pressed.is_valid():
		btn.pressed.connect(on_pressed)
	if on_down.is_valid():
		btn.button_down.connect(on_down)
	if on_up.is_valid():
		btn.button_up.connect(on_up)
	host.add_child(btn)
	return btn


func _make_round_hud_button(btn_name: String, diam: float, bg_col: Color, ring_sprite: String, ring_col: Color, icon_sprite: String, icon_sz: Vector2, icon_col: Color = Color.WHITE) -> Dictionary:
	var root := Control.new()
	root.name = btn_name
	root.size = Vector2(diam, diam)
	root.mouse_filter = Control.MOUSE_FILTER_IGNORE

	var bg := _make_sprite_rect("Button_Round", Color(bg_col.r, bg_col.g, bg_col.b, maxf(bg_col.a, 0.48)), false)
	bg.name = "BG"
	bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	bg.offset_left = 4.0; bg.offset_top = 4.0; bg.offset_right = -4.0; bg.offset_bottom = -4.0
	root.add_child(bg)

	var ring := _make_sprite_rect(ring_sprite, ring_col, false)
	ring.name = "Ring"
	ring.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root.add_child(ring)

	var ic := _make_sprite_rect(icon_sprite, icon_col, true)
	ic.name = "Icon"
	ic.anchor_left = 0.5; ic.anchor_right = 0.5
	ic.anchor_top = 0.5; ic.anchor_bottom = 0.5
	ic.offset_left = -icon_sz.x * 0.5; ic.offset_right = icon_sz.x * 0.5
	ic.offset_top = -icon_sz.y * 0.5; ic.offset_bottom = icon_sz.y * 0.5
	root.add_child(ic)

	return {"root": root, "bg": bg, "ring": ring, "icon": ic}


func _build_hud() -> void:
	# 0. Damage & Status edge vignettes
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

	# 1. TOP-LEFT: Survivor Rank Shield Emblem + Name + HP Pill + Sleek 6px Green HP Bar (05_home_base.png)
	_build_top_left_health()

	# 2. TOP-LEFT: Gradient Quest Tracker (Bg_Quest_Gradient + Amber Title + Gold Diamond Objective + <<)
	_build_quest_tracker()

	# 3. TOP-CENTER: Enemy Health Bar (hidden until actively engaged in combat)
	_build_enemy_health_bar()

	# 4. TOP-RIGHT: Real 1-to-1 APK Minimap (Minimap_Atlas + Minimap_Radar + minimap_uvs) + Inbox + Settings + Build
	_build_top_right_minimap_and_buttons()

	# 5. BOTTOM-LEFT: APK Joystick (Joystick_Background + PointerStore + Joystick_Controller) + AUTO Button
	_build_bottom_left_controls()

	# 6. BOTTOM-CENTER: Sleek bottom XP Bar + aligned "Ур. 1"
	_build_bottom_xp_bar()

	# 7. BOTTOM-RIGHT: Attack, Use, Sneak, Quick Slots (auto-hidden when empty!), and Secondary Utility Bar
	_build_bottom_right_controls()

	# 8. World-Space Floating Search Progress Bar (108x7px) & Survivor Speech Bubble
	_build_world_overlays()


func _build_top_left_health() -> void:
	var host := Control.new()
	host.name = "PlayerHealthHud"
	host.anchor_left = 0.0; host.anchor_right = 0.0
	host.anchor_top = 0.0; host.anchor_bottom = 0.0
	host.offset_left = 14.0; host.offset_top = 14.0
	host.offset_right = 320.0; host.offset_bottom = 86.0
	host.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(host)

	# Rank / Survivor's Path emblem on the left (clean APK BattlePass shield icon, zero overlapping text)
	var badge_host := Control.new()
	badge_host.name = "RankBadge"
	badge_host.position = Vector2(2.0, 2.0)
	badge_host.size = Vector2(44.0, 44.0)
	badge_host.mouse_filter = Control.MOUSE_FILTER_IGNORE
	host.add_child(badge_host)

	var badge_bg := Panel.new()
	badge_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	badge_bg.offset_left = -2.0; badge_bg.offset_top = -2.0; badge_bg.offset_right = 2.0; badge_bg.offset_bottom = 2.0
	badge_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	badge_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.08, 0.08, 0.56), Color(1.0, 1.0, 1.0, 0.22), 1, 24))
	badge_host.add_child(badge_bg)

	var badge_ic := _make_sprite_rect("Icon_BattlePass_1", Color(0.95, 0.98, 0.94, 0.95), true)
	badge_ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	badge_ic.offset_left = 3.0; badge_ic.offset_top = 3.0; badge_ic.offset_right = -3.0; badge_ic.offset_bottom = -3.0
	badge_host.add_child(badge_ic)
	_rank_lbl = null
	_attach_click(badge_host, func() -> void: InputHub.emit_action("toggle_quests"))

	# Player Name
	_player_name_lbl = _make_font_label(WorldState.player_name, 16, Color(0.94, 0.96, 0.93, 0.96), false)
	_player_name_lbl.position = Vector2(54.0, 2.0)
	_player_name_lbl.size = Vector2(170.0, 22.0)
	host.add_child(_player_name_lbl)

	# Translucent Green HP Value Pill flush right above HP bar (exact APK color 0.27, 0.72, 0.25, 0.42)
	var hp_pill := ColorRect.new()
	hp_pill.position = Vector2(236.0, 3.0)
	hp_pill.size = Vector2(46.0, 21.0)
	hp_pill.color = Color(0.16, 0.50, 0.17, 0.86)
	hp_pill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	host.add_child(hp_pill)

	_hp_lbl = _make_font_label("100", 15, Color(0.97, 0.99, 0.96), false)
	_hp_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_hp_lbl.offset_right = -4.0
	_hp_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	_hp_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	hp_pill.add_child(_hp_lbl)

	# Sleek 6px HP Bar Track + Fill (exact 05_home_base.png proportions)
	_hp_bar_max_w = 228.0
	var track := ColorRect.new()
	track.position = Vector2(54.0, 28.0)
	track.size = Vector2(_hp_bar_max_w, 6.0)
	track.color = Color(0.96, 0.98, 0.95, 0.22)
	track.mouse_filter = Control.MOUSE_FILTER_IGNORE
	host.add_child(track)

	_hp_bar = ColorRect.new()
	_hp_bar.position = Vector2(0.0, 0.0)
	_hp_bar.size = Vector2(_hp_bar_max_w, 6.0)
	_hp_bar.color = Color(0.31, 0.78, 0.24, 0.96)
	_hp_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
	track.add_child(_hp_bar)

	# Debuff icons cleanly tucked under HP bar (invisible when healthy)
	_debuff_row = HBoxContainer.new()
	_debuff_row.position = Vector2(54.0, 40.0)
	_debuff_row.add_theme_constant_override("separation", 6)
	_debuff_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	host.add_child(_debuff_row)
	_debuff_hunger = _make_debuff_icon("Icon_HungerTime", Color(1.0, 0.72, 0.28))
	_debuff_thirst = _make_debuff_icon("Icon_ThirstTime", Color(0.36, 0.78, 1.0))
	_debuff_stink = _make_debuff_icon("Icon_Stink", Color(0.55, 0.92, 0.34))
	_debuff_cold = _make_debuff_icon("Icon_Freeze", Color(0.52, 0.86, 1.0))
	_debuff_gasmask = _make_debuff_icon("Icon_GasMask", Color(0.75, 0.95, 0.78))


func _build_quest_tracker() -> void:
	_quest_panel = Control.new()
	_quest_panel.name = "QuestTrackerPanel"
	_quest_panel.anchor_left = 0.0; _quest_panel.anchor_right = 0.0
	_quest_panel.anchor_top = 0.0; _quest_panel.anchor_bottom = 0.0
	_quest_panel.offset_left = 0.0; _quest_panel.offset_top = 86.0
	_quest_panel.offset_right = 310.0; _quest_panel.offset_bottom = 158.0
	_quest_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_quest_panel)

	# Smooth uniform horizontal fade (dark left -> transparent right, matching 05_home_base.png!)
	var gtex := GradientTexture2D.new()
	gtex.width = 256
	gtex.height = 4
	gtex.fill = GradientTexture2D.FILL_LINEAR
	gtex.fill_from = Vector2(0.0, 0.5)
	gtex.fill_to = Vector2(1.0, 0.5)
	var g := Gradient.new()
	g.offsets = PackedFloat32Array([0.0, 0.82, 1.0])
	g.colors = PackedColorArray([Color(0.06, 0.08, 0.08, 0.64), Color(0.06, 0.08, 0.08, 0.48), Color(0.06, 0.08, 0.08, 0.0)])
	gtex.gradient = g
	var grad := TextureRect.new()
	grad.texture = gtex
	grad.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	grad.stretch_mode = TextureRect.STRETCH_SCALE
	grad.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	grad.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_quest_panel.add_child(grad)

	_quest_title_lbl = _make_font_label("Обустройство", 15, Color(0.97, 0.76, 0.16, 0.98), false)
	_quest_title_lbl.position = Vector2(54.0, 14.0)
	_quest_title_lbl.size = Vector2(210.0, 22.0)
	_quest_panel.add_child(_quest_title_lbl)

	_quest_task_lbl = _make_font_label("◆  Обыщите старый пикап", 13, Color(0.95, 0.96, 0.94, 0.95), false)
	_quest_task_lbl.position = Vector2(54.0, 38.0)
	_quest_task_lbl.size = Vector2(212.0, 22.0)
	_quest_task_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_quest_panel.add_child(_quest_task_lbl)

	# Click main quest body -> open Quests dialog
	var click_area := Control.new()
	click_area.position = Vector2(0.0, 0.0)
	click_area.size = Vector2(268.0, 72.0)
	_quest_panel.add_child(click_area)
	_attach_click(click_area, func() -> void: InputHub.emit_action("toggle_quests"))

	# Real APK QuestListNew/ButtonQuests/ArrowPanel double chevron (2x Arrow_Chat @ alpha 0.35 & 0.80)
	var col_btn := Control.new()
	col_btn.position = Vector2(268.0, 19.0)
	col_btn.size = Vector2(34.0, 34.0)
	_quest_panel.add_child(col_btn)
	var arr_back := _make_sprite_rect("Arrow_Chat", Color(1.0, 1.0, 1.0, 0.35), true)
	arr_back.position = Vector2(6.0, 9.0)
	arr_back.size = Vector2(10.0, 16.0)
	arr_back.flip_h = true
	col_btn.add_child(arr_back)
	var arr_front := _make_sprite_rect("Arrow_Chat", Color(1.0, 1.0, 1.0, 0.82), true)
	arr_front.position = Vector2(14.0, 9.0)
	arr_front.size = Vector2(10.0, 16.0)
	arr_front.flip_h = true
	col_btn.add_child(arr_front)
	_quest_collapse_lbl = null
	_attach_click(col_btn, func() -> void:
		_quest_collapsed = not _quest_collapsed
		_quest_title_lbl.visible = not _quest_collapsed
		_quest_task_lbl.visible = not _quest_collapsed
		arr_back.flip_h = not _quest_collapsed
		arr_front.flip_h = not _quest_collapsed
		_quest_panel.offset_left = -256.0 if _quest_collapsed else 0.0
		_quest_panel.offset_right = 54.0 if _quest_collapsed else 310.0
	)


func _build_enemy_health_bar() -> void:
	_enemy_bar_obj = Control.new()
	_enemy_bar_obj.name = "EnemyHealthPanel"
	_enemy_bar_obj.anchor_left = 0.5; _enemy_bar_obj.anchor_right = 0.5
	_enemy_bar_obj.anchor_top = 0.0; _enemy_bar_obj.anchor_bottom = 0.0
	_enemy_bar_obj.offset_left = -138.0; _enemy_bar_obj.offset_right = 138.0
	_enemy_bar_obj.offset_top = 14.0; _enemy_bar_obj.offset_bottom = 54.0
	_enemy_bar_obj.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_enemy_bar_obj.visible = false
	add_child(_enemy_bar_obj)

	var ebg := Panel.new()
	ebg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	ebg.offset_left = -8.0; ebg.offset_right = 8.0; ebg.offset_top = -3.0; ebg.offset_bottom = 2.0
	ebg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	ebg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.08, 0.08, 0.62), Color(0.84, 0.30, 0.22, 0.38), 1, 5))
	_enemy_bar_obj.add_child(ebg)

	_enemy_name = _make_font_label("Бродячий зомби", 15, Color(0.96, 0.96, 0.94), false)
	_enemy_name.position = Vector2(4.0, 1.0)
	_enemy_name.size = Vector2(216.0, 22.0)
	_enemy_bar_obj.add_child(_enemy_name)

	var epill := ColorRect.new()
	epill.position = Vector2(226.0, 2.0)
	epill.size = Vector2(46.0, 20.0)
	epill.color = Color(0.72, 0.22, 0.16, 0.86)
	epill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_enemy_bar_obj.add_child(epill)

	_enemy_hp_lbl = _make_font_label("40", 14, Color(0.98, 0.98, 0.96), false)
	_enemy_hp_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_enemy_hp_lbl.offset_right = -4.0
	_enemy_hp_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	_enemy_hp_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	epill.add_child(_enemy_hp_lbl)

	var etrack := ColorRect.new()
	etrack.position = Vector2(0.0, 25.0)
	etrack.size = Vector2(264.0, 6.0)
	etrack.color = Color(0.95, 0.95, 0.94, 0.22)
	etrack.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_enemy_bar_obj.add_child(etrack)

	_enemy_bar = ColorRect.new()
	_enemy_bar.position = Vector2(0.0, 0.0)
	_enemy_bar.size = Vector2(264.0, 6.0)
	_enemy_bar.color = Color(0.84, 0.28, 0.18, 0.96)
	_enemy_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
	etrack.add_child(_enemy_bar)


func _build_top_right_minimap_and_buttons() -> void:
	# Exact 05_home_base.png top-right cluster: Inbox Gift (left of minimap) + Circular Minimap + Settings Gear (right of minimap)
	var mm_size := 180.0
	var mm_host := Control.new()
	mm_host.name = "Minimap_Object"
	mm_host.anchor_left = 1.0; mm_host.anchor_right = 1.0
	mm_host.anchor_top = 0.0; mm_host.anchor_bottom = 0.0
	mm_host.offset_left = -(mm_size + 52.0); mm_host.offset_right = -52.0
	mm_host.offset_top = 16.0; mm_host.offset_bottom = 16.0 + mm_size
	mm_host.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(mm_host)

	# Lightweight 2D-only SubViewport (no 3D camera!) clipped with an antialiased circular mask shader
	var mm_vp := SubViewport.new()
	mm_vp.name = "Minimap2DViewport"
	mm_vp.size = Vector2i(256, 256)
	mm_vp.transparent_bg = true
	mm_vp.disable_3d = true
	mm_vp.render_target_update_mode = SubViewport.UPDATE_ALWAYS
	add_child(mm_vp)

	_minimap_view = ApkMinimapView.new()
	_minimap_view.name = "ApkMinimapView"
	_minimap_view.position = Vector2.ZERO
	_minimap_view.size = Vector2(256.0, 256.0)
	_minimap_view.mouse_filter = Control.MOUSE_FILTER_IGNORE
	mm_vp.add_child(_minimap_view)

	var mm_feed := TextureRect.new()
	mm_feed.name = "MinimapCircularFeed"
	mm_feed.texture = mm_vp.get_texture()
	mm_feed.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	mm_feed.stretch_mode = TextureRect.STRETCH_SCALE
	mm_feed.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mm_feed.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var csh := Shader.new()
	csh.code = """shader_type canvas_item;
void fragment() {
	vec2 d = UV - vec2(0.5);
	float r = length(d);
	float edge = 1.0 - smoothstep(0.482, 0.495, r);
	if (edge <= 0.001) discard;
	vec4 c = texture(TEXTURE, UV);
	COLOR = vec4(c.rgb, c.a * edge);
}"""
	var cmat := ShaderMaterial.new()
	cmat.shader = csh
	mm_feed.material = cmat
	mm_host.add_child(mm_feed)

	# Real APK Minimap_Radar crisp white rings, diagonal crosshairs & outer white rim on top!
	var radar_tex := AssetRegistry.get_texture("Minimap_Radar")
	if radar_tex != null:
		var r_ov := TextureRect.new()
		r_ov.name = "MinimapRadarOverlay"
		r_ov.texture = radar_tex
		r_ov.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		r_ov.stretch_mode = TextureRect.STRETCH_SCALE
		r_ov.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		r_ov.self_modulate = Color(1.0, 1.0, 1.0, 0.78)
		r_ov.mouse_filter = Control.MOUSE_FILTER_IGNORE
		mm_host.add_child(r_ov)

	# Inbox Gift icon to top-left of minimap (crisp dark translucent circle backing so visible on bright wood/stone!)
	_inbox_btn = Control.new()
	_inbox_btn.name = "Button_Inbox"
	_inbox_btn.anchor_left = 1.0; _inbox_btn.anchor_right = 1.0
	_inbox_btn.anchor_top = 0.0; _inbox_btn.anchor_bottom = 0.0
	_inbox_btn.offset_left = -276.0; _inbox_btn.offset_right = -242.0
	_inbox_btn.offset_top = 18.0; _inbox_btn.offset_bottom = 52.0
	add_child(_inbox_btn)
	var inbox_bg := Panel.new()
	inbox_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	inbox_bg.offset_left = -3.0; inbox_bg.offset_top = -3.0; inbox_bg.offset_right = 3.0; inbox_bg.offset_bottom = 3.0
	inbox_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	inbox_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.52), Color(1.0, 1.0, 1.0, 0.28), 1, 20))
	_inbox_btn.add_child(inbox_bg)
	var inbox_ic := _make_sprite_rect("Icon_Inbox", Color(1.0, 1.0, 1.0, 0.84), true)
	inbox_ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	inbox_ic.offset_left = 4.0; inbox_ic.offset_top = 4.0; inbox_ic.offset_right = -4.0; inbox_ic.offset_bottom = -4.0
	_inbox_btn.add_child(inbox_ic)
	_attach_click(_inbox_btn, func() -> void: InputHub.emit_action("toggle_quests"))

	# Settings Gear icon to top-right of minimap (crisp dark circle backing so clearly visible on snow!)
	var set_btn := Control.new()
	set_btn.name = "ButtonSettings"
	set_btn.anchor_left = 1.0; set_btn.anchor_right = 1.0
	set_btn.anchor_top = 0.0; set_btn.anchor_bottom = 0.0
	set_btn.offset_left = -46.0; set_btn.offset_right = -12.0
	set_btn.offset_top = 16.0; set_btn.offset_bottom = 50.0
	add_child(set_btn)
	var set_bg := Panel.new()
	set_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	set_bg.offset_left = -3.0; set_bg.offset_top = -3.0; set_bg.offset_right = 3.0; set_bg.offset_bottom = 3.0
	set_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	set_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.50), Color(1.0, 1.0, 1.0, 0.24), 1, 20))
	set_btn.add_child(set_bg)
	var set_ic := _make_sprite_rect("Icon_settings", Color(1.0, 1.0, 1.0, 0.92), true)
	set_ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	set_ic.offset_left = 3.0; set_ic.offset_top = 3.0; set_ic.offset_right = -3.0; set_ic.offset_bottom = -3.0
	set_btn.add_child(set_ic)
	_attach_click(set_btn, func() -> void: InputHub.emit_action("toggle_settings"))

	# Build Mode button right below minimap (Home Base only, translucent glass circle matching 05_home_base.png)
	var bb := _make_round_hud_button(
		"Button_Build", 64.0,
		Color(0.16, 0.18, 0.17, 0.32),
		"Button_Medium_Glow", Color(1.0, 1.0, 1.0, 0.38),
		"Icon_Builder", Vector2(32.0, 32.0), Color(1.0, 1.0, 1.0, 0.72)
	)
	_build_btn = bb["root"] as Control
	_build_btn.anchor_left = 1.0; _build_btn.anchor_right = 1.0
	_build_btn.anchor_top = 0.0; _build_btn.anchor_bottom = 0.0
	_build_btn.offset_left = -92.0; _build_btn.offset_right = -28.0
	_build_btn.offset_top = 238.0; _build_btn.offset_bottom = 302.0
	_build_btn.visible = false
	add_child(_build_btn)
	_attach_click(_build_btn, func() -> void: InputHub.emit_action("toggle_build"))


func _build_bottom_left_controls() -> void:
	# 1. Virtual Joystick cleanly positioned above-right of AUTO button (zero overlap, 1-to-1 with 05_home_base.png!)
	_joy_base = Control.new()
	_joy_base.name = "DpadBase"
	_joy_base.anchor_left = 0.0; _joy_base.anchor_right = 0.0
	_joy_base.anchor_top = 1.0; _joy_base.anchor_bottom = 1.0
	_joy_base.offset_left = 96.0; _joy_base.offset_right = 240.0
	_joy_base.offset_top = -278.0; _joy_base.offset_bottom = -134.0
	_joy_base.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(_joy_base)

	var jscrim := Panel.new()
	jscrim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	jscrim.offset_left = 4.0; jscrim.offset_top = 4.0; jscrim.offset_right = -4.0; jscrim.offset_bottom = -4.0
	jscrim.mouse_filter = Control.MOUSE_FILTER_IGNORE
	jscrim.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.09, 0.09, 0.46), Color(1.0, 1.0, 1.0, 0.26), 1, 68))
	_joy_base.add_child(jscrim)

	var jbg := _make_sprite_rect("Joystick_Background", Color(1.0, 1.0, 1.0, 0.86), true)
	jbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_joy_base.add_child(jbg)

	# 4 subtle directional chevrons inside joystick ring (matching 05_home_base.png)
	for pair in [
		[Vector2(72.0, 18.0), -90.0],
		[Vector2(72.0, 126.0), 90.0],
		[Vector2(18.0, 72.0), 180.0],
		[Vector2(126.0, 72.0), 0.0],
	]:
		var arr := _make_sprite_rect("PointerStore", Color(1.0, 1.0, 1.0, 0.52), true)
		arr.size = Vector2(8.0, 12.0)
		arr.pivot_offset = arr.size * 0.5
		arr.position = (pair[0] as Vector2) - arr.pivot_offset
		arr.rotation_degrees = float(pair[1])
		_joy_base.add_child(arr)

	_joy_knob = _make_sprite_rect("Joystick_Controller", Color(1.0, 1.0, 1.0, 0.90), true)
	_joy_knob.size = Vector2(64.0, 64.0)
	_joy_knob.position = Vector2(40.0, 40.0)
	_joy_knob_home = _joy_knob.position
	_joy_base.add_child(_joy_knob)

	# 2. AUTO Button cleanly tucked in bottom-left corner BELOW-LEFT of Joystick (zero overlap, crisp aspect ratio!)
	var auto_host := Control.new()
	auto_host.name = "Button_Auto"
	auto_host.anchor_left = 0.0; auto_host.anchor_right = 0.0
	auto_host.anchor_top = 1.0; auto_host.anchor_bottom = 1.0
	auto_host.offset_left = 48.0; auto_host.offset_right = 122.0
	auto_host.offset_top = -114.0; auto_host.offset_bottom = -40.0
	add_child(auto_host)

	var abg := _make_sprite_rect("Button_Round", Color(0.10, 0.13, 0.13, 0.56), false)
	abg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	abg.offset_left = 3.0; abg.offset_top = 3.0; abg.offset_right = -3.0; abg.offset_bottom = -3.0
	auto_host.add_child(abg)

	_auto_glow = _make_sprite_rect("Button_Large_Glow", Color(1.0, 1.0, 1.0, 0.44), false)
	_auto_glow.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	auto_host.add_child(_auto_glow)

	var aic := _make_sprite_rect("Icon_Auto", Color(1.0, 1.0, 1.0, 0.72), true)
	aic.position = Vector2(26.0, 15.0)
	aic.size = Vector2(22.0, 20.0)
	auto_host.add_child(aic)

	var albl := _make_font_label("АВТО", 13, Color(1.0, 1.0, 1.0, 0.74), false)
	albl.position = Vector2(0.0, 38.0)
	albl.size = Vector2(74.0, 20.0)
	albl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	auto_host.add_child(albl)

	_attach_click(auto_host, func() -> void: InputHub.emit_action("auto_toggle"))


func _build_bottom_xp_bar() -> void:
	var exp_p := Control.new()
	exp_p.name = "Panel_Exp"
	exp_p.anchor_left = 0.0; exp_p.anchor_right = 1.0
	exp_p.anchor_top = 1.0; exp_p.anchor_bottom = 1.0
	exp_p.offset_left = 152.0; exp_p.offset_right = -182.0
	exp_p.offset_top = -38.0; exp_p.offset_bottom = -10.0
	exp_p.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(exp_p)

	# Single clean baseline "Ур. 1" right above the left start of the thin XP bar (exact 05_home_base.png!)
	var lvl_row := HBoxContainer.new()
	lvl_row.position = Vector2(0.0, 0.0)
	lvl_row.size = Vector2(120.0, 20.0)
	lvl_row.add_theme_constant_override("separation", 4)
	lvl_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	exp_p.add_child(lvl_row)

	var cap := _make_font_label("Ур.", 13, Color(0.92, 0.94, 0.90, 0.88), false)
	cap.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	lvl_row.add_child(cap)

	_lvl_lbl = _make_font_label(str(WorldState.player_level), 13, Color(0.95, 0.97, 0.94, 0.94), false)
	_lvl_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	lvl_row.add_child(_lvl_lbl)

	# Sleek 5px horizontal XP track along the bottom margin with crisp dark backing over grass
	_xp_track = ColorRect.new()
	_xp_track.anchor_left = 0.0; _xp_track.anchor_right = 1.0
	_xp_track.anchor_top = 1.0; _xp_track.anchor_bottom = 1.0
	_xp_track.offset_left = 0.0; _xp_track.offset_right = 0.0
	_xp_track.offset_top = -6.0; _xp_track.offset_bottom = -1.0
	(_xp_track as ColorRect).color = Color(0.05, 0.07, 0.06, 0.68)
	_xp_track.mouse_filter = Control.MOUSE_FILTER_IGNORE
	exp_p.add_child(_xp_track)

	_xp_fill = ColorRect.new()
	_xp_fill.anchor_left = 0.0; _xp_fill.anchor_right = 0.0
	_xp_fill.anchor_top = 0.0; _xp_fill.anchor_bottom = 1.0
	_xp_fill.offset_left = 0.0; _xp_fill.offset_right = 0.0
	_xp_fill.color = Color(0.16, 0.84, 0.80, 0.98)
	_xp_fill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_xp_track.add_child(_xp_fill)


func _build_bottom_right_controls() -> void:
	# 1. Main Attack Button (108x108 double-ring translucent circle with centered fist/weapon icon)
	var atk := _make_round_hud_button(
		"Button_Attack", 108.0,
		Color(0.16, 0.18, 0.17, 0.36),
		"Button_Large_Glow", Color(1.0, 1.0, 1.0, 0.56),
		"Icon_Attack", Vector2(54.0, 44.0), Color.WHITE
	)
	var atk_btn := atk["root"] as Control
	atk_btn.anchor_left = 1.0; atk_btn.anchor_right = 1.0
	atk_btn.anchor_top = 1.0; atk_btn.anchor_bottom = 1.0
	atk_btn.offset_left = -132.0; atk_btn.offset_right = -24.0
	atk_btn.offset_top = -224.0; atk_btn.offset_bottom = -116.0
	add_child(atk_btn)
	_combat_widgets.append(atk_btn)
	_weapon_icon = atk["icon"] as TextureRect

	# Inner crisp circular ring + sleek durability bar under weapon icon
	var inner_ring := _make_sprite_rect("Button_LargeDurability", Color(1.0, 1.0, 1.0, 0.30), false)
	inner_ring.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	inner_ring.offset_left = 6.0; inner_ring.offset_top = 6.0; inner_ring.offset_right = -6.0; inner_ring.offset_bottom = -6.0
	atk_btn.add_child(inner_ring)

	_weapon_dur_bg = ColorRect.new()
	_weapon_dur_bg.position = Vector2(36.0, 84.0)
	_weapon_dur_bg.size = Vector2(36.0, 4.0)
	(_weapon_dur_bg as ColorRect).color = Color(0.0, 0.0, 0.0, 0.62)
	_weapon_dur_bg.visible = false
	_weapon_dur_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	atk_btn.add_child(_weapon_dur_bg)
	_weapon_dur_bar = ColorRect.new()
	_weapon_dur_bar.position = Vector2(0.0, 0.0)
	_weapon_dur_bar.size = Vector2(36.0, 4.0)
	_weapon_dur_bar.color = Color(0.32, 0.85, 0.42, 0.95)
	_weapon_dur_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_weapon_dur_bg.add_child(_weapon_dur_bar)

	_attach_click(
		atk_btn,
		Callable(),
		func() -> void:
			InputHub.set_attack_held(true)
			InputHub.emit_action("attack"),
		func() -> void: InputHub.set_attack_held(false)
	)

	# 2. Sneak Button (bottom-right corner, 76x76 clean translucent ring)
	var snk := _make_round_hud_button(
		"Button_Sneak", 76.0,
		Color(0.16, 0.18, 0.17, 0.32),
		"Button_Medium_Glow", Color(1.0, 1.0, 1.0, 0.48),
		"Icon_SneakingOff", Vector2(28.0, 32.0), Color(1.0, 1.0, 1.0, 0.88)
	)
	var snk_btn := snk["root"] as Control
	snk_btn.anchor_left = 1.0; snk_btn.anchor_right = 1.0
	snk_btn.anchor_top = 1.0; snk_btn.anchor_bottom = 1.0
	snk_btn.offset_left = -104.0; snk_btn.offset_right = -28.0
	snk_btn.offset_top = -104.0; snk_btn.offset_bottom = -28.0
	add_child(snk_btn)
	_combat_widgets.append(snk_btn)
	_sneak_icon = snk["icon"] as TextureRect
	_attach_click(snk_btn, func() -> void: InputHub.emit_action("sneak_toggle"))

	# 3. Use / Hand Button (left of Sneak, 84x84, dimmed when idle & glowing teal when interactable in range!)
	var ub := _make_round_hud_button(
		"Button_Use", 84.0,
		Color(0.16, 0.18, 0.17, 0.28),
		"Button_Medium_Glow", Color(1.0, 1.0, 1.0, 0.36),
		"Icon_Interact", Vector2(44.0, 38.0), Color(1.0, 1.0, 1.0, 0.62)
	)
	_use_btn = ub["root"] as Control
	_use_bg = ub["bg"] as TextureRect
	_use_glow = ub["ring"] as TextureRect
	_use_btn.anchor_left = 1.0; _use_btn.anchor_right = 1.0
	_use_btn.anchor_top = 1.0; _use_btn.anchor_bottom = 1.0
	_use_btn.offset_left = -202.0; _use_btn.offset_right = -118.0
	_use_btn.offset_top = -116.0; _use_btn.offset_bottom = -32.0
	add_child(_use_btn)
	_combat_widgets.append(_use_btn)
	_attach_click(_use_btn, func() -> void: InputHub.emit_action("interact"))

	# 4. Quick Slot 1 & 2 (arc above-left of Attack — AUTO-HIDDEN WHEN EMPTY so zero ugly blobs on Lv.1!)
	var q1 := _make_round_hud_button(
		"Button_QuickSlot", 64.0,
		Color(0.16, 0.18, 0.17, 0.40),
		"Button_Medium_Glow", Color(1.0, 1.0, 1.0, 0.46),
		"", Vector2(42.0, 42.0), Color.WHITE
	)
	_q1_btn = q1["root"] as Control
	_q1_icon = q1["icon"] as TextureRect
	_q1_btn.anchor_left = 1.0; _q1_btn.anchor_right = 1.0
	_q1_btn.anchor_top = 1.0; _q1_btn.anchor_bottom = 1.0
	_q1_btn.offset_left = -208.0; _q1_btn.offset_right = -144.0
	_q1_btn.offset_top = -194.0; _q1_btn.offset_bottom = -130.0
	_q1_btn.visible = false
	add_child(_q1_btn)
	_combat_widgets.append(_q1_btn)
	_q1_cnt = _make_font_label("", 13, Color.WHITE, true)
	_q1_cnt.position = Vector2(18.0, 38.0)
	_q1_cnt.size = Vector2(30.0, 18.0)
	_q1_cnt.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	_q1_cnt.add_theme_color_override("font_outline_color", Color(0.0, 0.0, 0.0, 0.9))
	_q1_cnt.add_theme_constant_override("outline_size", 2)
	_q1_btn.add_child(_q1_cnt)
	_attach_click(_q1_btn, func() -> void: InputHub.emit_action("quick_1"))

	var q2 := _make_round_hud_button(
		"Button_QuickSlot_second", 64.0,
		Color(0.16, 0.18, 0.17, 0.40),
		"Button_Medium_Glow", Color(1.0, 1.0, 1.0, 0.46),
		"", Vector2(42.0, 42.0), Color.WHITE
	)
	_q2_btn = q2["root"] as Control
	_q2_icon = q2["icon"] as TextureRect
	_q2_btn.anchor_left = 1.0; _q2_btn.anchor_right = 1.0
	_q2_btn.anchor_top = 1.0; _q2_btn.anchor_bottom = 1.0
	_q2_btn.offset_left = -168.0; _q2_btn.offset_right = -104.0
	_q2_btn.offset_top = -276.0; _q2_btn.offset_bottom = -212.0
	_q2_btn.visible = false
	add_child(_q2_btn)
	_combat_widgets.append(_q2_btn)
	_q2_cnt = _make_font_label("", 13, Color.WHITE, true)
	_q2_cnt.position = Vector2(18.0, 38.0)
	_q2_cnt.size = Vector2(30.0, 18.0)
	_q2_cnt.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	_q2_cnt.add_theme_color_override("font_outline_color", Color(0.0, 0.0, 0.0, 0.9))
	_q2_cnt.add_theme_constant_override("outline_size", 2)
	_q2_btn.add_child(_q2_cnt)
	_attach_click(_q2_btn, func() -> void: InputHub.emit_action("quick_2"))

	# 4b. Active Perk Skill (V) & Weapon Mod Active Skill (X) buttons (auto-hidden until unlocked/equipped)
	var ask := _make_round_hud_button(
		"Button_ActiveSkill", 58.0,
		Color(0.14, 0.28, 0.34, 0.65),
		"Button_Medium_Glow", Color(0.36, 0.90, 0.86, 0.72),
		"Icon_ActiveSkill", Vector2(34.0, 34.0), Color.WHITE
	)
	_active_skill_btn = ask["root"] as Control
	_active_skill_btn.anchor_left = 1.0; _active_skill_btn.anchor_right = 1.0
	_active_skill_btn.anchor_top = 1.0; _active_skill_btn.anchor_bottom = 1.0
	_active_skill_btn.offset_left = -268.0; _active_skill_btn.offset_right = -210.0
	_active_skill_btn.offset_top = -176.0; _active_skill_btn.offset_bottom = -118.0
	_active_skill_btn.visible = false
	add_child(_active_skill_btn)
	_combat_widgets.append(_active_skill_btn)
	_active_skill_lbl = _make_font_label("V", 12, Color(0.95, 0.98, 0.95), true)
	_active_skill_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_active_skill_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_active_skill_lbl.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
	_active_skill_lbl.offset_bottom = -4.0
	_active_skill_btn.add_child(_active_skill_lbl)
	_attach_click(_active_skill_btn, func() -> void: InputHub.emit_action("active_skill"))

	var wsk := _make_round_hud_button(
		"Button_WeaponSkill", 58.0,
		Color(0.34, 0.18, 0.12, 0.65),
		"Button_Medium_Glow", Color(0.98, 0.64, 0.24, 0.78),
		"Icon_Attack", Vector2(34.0, 34.0), Color(1.0, 0.88, 0.52)
	)
	_weapon_skill_btn = wsk["root"] as Control
	_weapon_skill_btn.anchor_left = 1.0; _weapon_skill_btn.anchor_right = 1.0
	_weapon_skill_btn.anchor_top = 1.0; _weapon_skill_btn.anchor_bottom = 1.0
	_weapon_skill_btn.offset_left = -246.0; _weapon_skill_btn.offset_right = -188.0
	_weapon_skill_btn.offset_top = -254.0; _weapon_skill_btn.offset_bottom = -196.0
	_weapon_skill_btn.visible = false
	add_child(_weapon_skill_btn)
	_combat_widgets.append(_weapon_skill_btn)
	_weapon_skill_lbl = _make_font_label("X", 12, Color(1.0, 0.92, 0.72), true)
	_weapon_skill_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_weapon_skill_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_weapon_skill_lbl.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
	_weapon_skill_lbl.offset_bottom = -4.0
	_weapon_skill_btn.add_child(_weapon_skill_lbl)
	_attach_click(_weapon_skill_btn, func() -> void: InputHub.emit_action("weapon_skill"))

	# 5. Secondary Bottom Utility Icon Row (left of Use button, evenly spaced cleanly above XP bar)
	var sec_row := HBoxContainer.new()
	sec_row.name = "SecondaryButtonsPanel"
	sec_row.anchor_left = 1.0; sec_row.anchor_right = 1.0
	sec_row.anchor_top = 1.0; sec_row.anchor_bottom = 1.0
	sec_row.offset_left = -436.0; sec_row.offset_right = -222.0
	sec_row.offset_top = -84.0; sec_row.offset_bottom = -46.0
	sec_row.alignment = BoxContainer.ALIGNMENT_END
	sec_row.add_theme_constant_override("separation", 20)
	sec_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(sec_row)
	_combat_widgets.append(sec_row)

	_add_sec_icon_btn(sec_row, "Button_Acts", "Icon_Trophy_Road", func() -> void: InputHub.emit_action("toggle_quests"))
	_add_sec_icon_btn(sec_row, "Button_Craft", "Icon_Blueprints", func() -> void: InputHub.emit_action("toggle_craft"))
	_add_sec_icon_btn(sec_row, "Button_Backpack", "Icon_inventory", func() -> void: InputHub.emit_action("toggle_inventory"))


func _add_sec_icon_btn(parent: Control, bname: String, sp_name: String, cb: Callable) -> void:
	var c := Control.new()
	c.name = bname
	c.custom_minimum_size = Vector2(40.0, 40.0)
	parent.add_child(c)
	var sbg := Panel.new()
	sbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	sbg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	sbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.07, 0.09, 0.09, 0.48), Color(1.0, 1.0, 1.0, 0.22), 1, 20))
	c.add_child(sbg)
	var ic := _make_sprite_rect(sp_name, Color(1.0, 1.0, 1.0, 0.90), true)
	ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	ic.offset_left = 6.0; ic.offset_top = 6.0; ic.offset_right = -6.0; ic.offset_bottom = -6.0
	c.add_child(ic)
	_attach_click(c, cb)


func _build_world_overlays() -> void:
	# Floating World Search / Harvest progress bar (108x7px matching 12_apk_loot.png)
	_search_panel = Control.new()
	_search_panel.name = "WorldProgressBar"
	_search_panel.size = Vector2(108.0, 7.0)
	_search_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_search_panel.visible = false
	add_child(_search_panel)
	var sp_bg := ColorRect.new()
	sp_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	sp_bg.color = Color(0.06, 0.08, 0.08, 0.62)
	sp_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_search_panel.add_child(sp_bg)
	_search_bar = ColorRect.new()
	_search_bar.position = Vector2(1.0, 1.0)
	_search_bar.size = Vector2(0.0, 5.0)
	_search_bar.color = Color(0.98, 0.99, 0.98, 0.96)
	_search_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_search_panel.add_child(_search_bar)

	# Authentic LDoE world-projected Survivor speech bubble (matching 05_home_base.png!)
	_speech_panel = PanelContainer.new()
	_speech_panel.name = "SurvivorSpeechBubble"
	_speech_panel.visible = false
	_speech_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_speech_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.08, 0.07, 0.84), Color(0.42, 0.48, 0.44, 0.55), 1, 8))
	add_child(_speech_panel)
	var sp_pad := MarginContainer.new()
	sp_pad.add_theme_constant_override("margin_left", 14)
	sp_pad.add_theme_constant_override("margin_right", 14)
	sp_pad.add_theme_constant_override("margin_top", 8)
	sp_pad.add_theme_constant_override("margin_bottom", 8)
	sp_pad.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_speech_panel.add_child(sp_pad)
	_speech_lbl = _make_font_label("", 15, Color(0.96, 0.98, 0.95), false)
	_speech_lbl.custom_minimum_size = Vector2(250.0, 0.0)
	_speech_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_speech_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	sp_pad.add_child(_speech_lbl)


func _connect_events() -> void:
	EventBus.player_hp_changed.connect(func(hp: int, mhp: int) -> void:
		if _hp_lbl != null:
			_hp_lbl.text = str(hp)
		if _hp_bar != null:
			_hp_bar.size.x = _hp_bar_max_w * clampf(float(hp) / float(maxi(1, mhp)), 0.0, 1.0)
	)
	EventBus.damage_dealt.connect(func(target: Node, amt: int, _crit: bool, _wp: Vector3) -> void:
		if target == player and amt > 0:
			_dmg_vignette_alpha = minf(0.42, _dmg_vignette_alpha + 0.28)
	)
	EventBus.player_xp_changed.connect(func(lvl: int, xp: int, next_xp: int) -> void:
		if _lvl_lbl != null:
			_lvl_lbl.text = str(lvl)
		if _xp_fill != null and _xp_track != null:
			var frac := clampf(float(xp) / float(maxi(1, next_xp)), 0.0, 1.0)
			_xp_fill.anchor_right = frac
	)
	EventBus.player_sneak_changed.connect(func(act: bool) -> void:
		if _sneak_icon != null:
			UiSpriteHelper.apply_sprite(_sneak_icon, "Icon_SneakingOn" if act else "Icon_SneakingOff")
	)
	EventBus.player_auto_changed.connect(func(act: bool) -> void:
		if _auto_glow != null:
			_auto_glow.self_modulate = Color(0.20, 0.94, 0.84, 0.95) if act else Color(1.0, 1.0, 1.0, 0.44)
	)
	EventBus.interact_target_changed.connect(func(t: Node) -> void:
		var has_t := is_instance_valid(t)
		if _use_glow != null:
			_use_glow.self_modulate = Color(0.18, 0.92, 0.84, 0.96) if has_t else Color(1.0, 1.0, 1.0, 0.36)
		if _use_bg != null:
			_use_bg.self_modulate = Color(0.14, 0.22, 0.21, 0.62) if has_t else Color(0.10, 0.13, 0.13, 0.48)
		if _use_btn != null:
			var uic := _use_btn.get_node_or_null("Icon") as TextureRect
			if uic != null:
				uic.self_modulate = Color(1.0, 1.0, 1.0, 0.98) if has_t else Color(1.0, 1.0, 1.0, 0.56)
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
		if _minimap_view != null:
			_minimap_view.current_loc_id = lid
			_minimap_view.current_floor = floor_i
			_minimap_view.show_exit_border = (lid != "global_map") and not (lid == "bunker_alfa" and floor_i >= 1) and not (lid == "bunker_bravo" and floor_i >= 1) and not EndgameLocationZone.is_underground_zone(lid)
	)


func set_mobile_layout(mobile: bool) -> void:
	_mobile_layout = mobile
	if _joy_base != null:
		_joy_base.visible = _mobile_layout


func set_build_mode_active(active: bool) -> void:
	for w in _combat_widgets:
		if is_instance_valid(w):
			w.visible = not active
	if not active:
		_refresh_equipment_icons()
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
		_hp_bar.size.x = _hp_bar_max_w * clampf(float(player.health.hp) / float(maxi(1, player.health.max_hp)), 0.0, 1.0)
	if _lvl_lbl != null:
		_lvl_lbl.text = str(WorldState.player_level)
	if _xp_fill != null:
		_xp_fill.anchor_right = clampf(float(WorldState.player_xp) / float(maxi(1, WorldState.get_xp_for_next_level())), 0.0, 1.0)
	_refresh_equipment_icons()
	_refresh_debuff_icons()


func _make_debuff_icon(sprite_name: String, tint: Color) -> TextureRect:
	var tr := _make_sprite_rect(sprite_name, tint, true)
	tr.custom_minimum_size = Vector2(24.0, 24.0)
	tr.visible = false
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
			_weapon_icon.offset_left = -27.0; _weapon_icon.offset_right = 27.0
			_weapon_icon.offset_top = -22.0; _weapon_icon.offset_bottom = 22.0
		else:
			UiSpriteHelper.apply_item_icon(_weapon_icon, str(w.get("item_id", "")))
			_weapon_icon.offset_left = -30.0; _weapon_icon.offset_right = 30.0
			_weapon_icon.offset_top = -36.0; _weapon_icon.offset_bottom = 24.0
	if _weapon_dur_bg != null and _weapon_dur_bar != null:
		var wdef := player.equipment.get_weapon_def()
		var mdur := int(wdef.get("durability", 0))
		if mdur > 0 and not InventoryComp.is_slot_empty(w):
			_weapon_dur_bg.visible = true
			var df := clampf(float(w.get("durability", mdur)) / float(mdur), 0.0, 1.0)
			_weapon_dur_bar.size.x = 36.0 * df
			_weapon_dur_bar.color = Color(0.92, 0.28, 0.20) if df <= 0.25 else Color(0.32, 0.85, 0.42)
		else:
			_weapon_dur_bg.visible = false

	var q1 := player.equipment.get_slot("quick_1")
	var has_q1 := not InventoryComp.is_slot_empty(q1)
	if _q1_btn != null:
		_q1_btn.visible = has_q1
	if has_q1:
		if _q1_icon != null: UiSpriteHelper.apply_item_icon(_q1_icon, str(q1.get("item_id", "")))
		if _q1_cnt != null: _q1_cnt.text = str(int(q1.get("count", 0))) if int(q1.get("count", 0)) > 1 else ""

	var q2 := player.equipment.get_slot("quick_2")
	var has_q2 := not InventoryComp.is_slot_empty(q2)
	if _q2_btn != null:
		_q2_btn.visible = has_q2
	if has_q2:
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


func _refresh_quest_tracker() -> void:
	if _quest_panel == null or WorldState.survivors_path == null:
		return
	var sp := WorldState.survivors_path
	var qid := sp.get_active_quest_id()
	if _rank_lbl != null:
		_rank_lbl.text = str(maxi(1, sp.current_act))
	if qid.is_empty():
		_quest_title_lbl.text = "Путь выжившего"
		_quest_task_lbl.text = "✓  Все главы пройдены"
		_quest_task_lbl.add_theme_color_override("font_color", Color(0.38, 0.90, 0.34))
		return
	var prog := sp.get_quest_progress(qid)
	var act_n := int(prog.get("act", 1))
	var act_names := {1: "Обустройство", 2: "Бункер «Альфа»", 3: "Дорога к Чопперу", 4: "Порт и Катер", 5: "Поселение"}
	_quest_title_lbl.text = str(act_names.get(act_n, "Акт %d" % act_n))
	var qtitle := str(prog.get("title", ""))
	if int(prog.get("state", 0)) == SurvivorsPathSystem.QuestState.COMPLETED:
		_quest_task_lbl.text = "✓  %s — заберите награду" % qtitle
		_quest_task_lbl.add_theme_color_override("font_color", Color(0.38, 0.90, 0.34))
	else:
		var cur := int(prog.get("current", 0))
		var req := int(prog.get("required", 1))
		_quest_task_lbl.text = "◆  %s (%d/%d)" % [qtitle, cur, req] if req > 1 else ("◆  %s" % qtitle)
		_quest_task_lbl.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94, 0.94))


func _process(delta: float) -> void:
	var should_show := (WorldState.current_location_id != "global_map") and not InputHub.is_gameplay_blocked()
	if visible != should_show:
		visible = should_show
	if not should_show:
		if _speech_panel != null and _speech_panel.visible:
			_speech_panel.visible = false
		return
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
	if player != null:
		if is_instance_valid(player.current_enemy_target):
			_on_enemy_target(player.current_enemy_target)
		if _active_skill_btn != null and WorldState.perks != null:
			var has_ask := not WorldState.perks.equipped_active_skill.is_empty() and WorldState.perks.get_perk_rank(WorldState.perks.equipped_active_skill) > 0
			_active_skill_btn.visible = has_ask
			if has_ask and _active_skill_lbl != null:
				var acd := WorldState.perks.active_skill_cooldown
				_active_skill_lbl.text = ("%ds" % int(ceilf(acd))) if acd > 0.1 else "V"
				_active_skill_btn.modulate = Color(0.6, 0.6, 0.6, 0.85) if acd > 0.1 else Color.WHITE
		if _weapon_skill_btn != null and WorldState.weapon_mods != null:
			var wslot := player.equipment.get_slot("weapon")
			var wid := str(wslot.get("item_id", ""))
			var sk_dict := WorldState.weapon_mods.get_active_skill_for_weapon(wid) if not wid.is_empty() else {}
			var wsk_id := str(sk_dict.get("id", ""))
			_weapon_skill_btn.visible = not wsk_id.is_empty()
			if not wsk_id.is_empty() and _weapon_skill_lbl != null:
				var wcd := WorldState.weapon_mods.get_skill_cooldown_remaining(wsk_id)
				_weapon_skill_lbl.text = ("%ds" % int(ceilf(wcd))) if wcd > 0.1 else "X"
				_weapon_skill_btn.modulate = Color(0.6, 0.6, 0.6, 0.85) if wcd > 0.1 else Color.WHITE
		elif _enemy_bar_obj != null and _enemy_bar_obj.visible:
			_enemy_bar_obj.visible = false
	_hud_slow_accum += delta
	if _hud_slow_accum >= 0.10:
		_hud_slow_accum = 0.0
		_refresh_debuff_icons()
		_refresh_quest_tracker()
	if _minimap_view != null and player != null and visible:
		if DebugProfiler != null: DebugProfiler.begin_scope("minimap")
		_minimap_view.update_radar(player, delta)
		if DebugProfiler != null: DebugProfiler.end_scope("minimap")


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
				_joy_radius = maxf(36.0, minf(_joy_base.size.x, _joy_base.size.y) * 0.36)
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


class ApkMinimapView extends Control:
	## Authentic 1-to-1 LDoE Minimap using real APK Minimap_Atlas (512x512 RGBA8) & exact Mesh_Minimap_* UV rects!
	## Underground Bunker/Lab/Sewer blueprint is pre-baked ONCE per NavGrid into a crisp ImageTexture (1 draw call, zero cell-parity jitter!).
	const RADAR_RADIUS_M: float = 16.5
	const EXIT_BORDER_M: float = 24.8

	var _atlas_tex: Texture2D = null
	var _uvs: Dictionary = {}
	var _player_pos: Vector3 = Vector3.ZERO
	var _player_yaw: float = 0.0
	var _cam_yaw: float = 45.0
	var _icons: Array[Dictionary] = []
	var _has_bike_wb: bool = false
	var _bike_wb_pos: Vector3 = Vector3.ZERO
	var _decor_positions: Array[Vector3] = []
	var _nav_grid: NavGrid = null
	var _ug_tex: ImageTexture = null
	var _ug_baked_key: String = ""
	var _ug_grid_origin: Vector2 = Vector2.ZERO
	var _ug_grid_world_size: Vector2 = Vector2.ZERO
	var _scan_accum: float = 1.0
	var current_loc_id: String = "home_base"
	var current_floor: int = 0
	var show_exit_border: bool = true
	var last_underground_wall_count: int = 0

	func _ensure_atlas() -> void:
		if _atlas_tex == null:
			_atlas_tex = AssetRegistry.get_texture("Minimap_Atlas")
		if _uvs.is_empty():
			var raw := AssetRegistry.get_scene_spec("minimap_uvs")
			for k in raw.keys():
				var arr: Variant = raw[k]
				if arr is Array and (arr as Array).size() == 4:
					var a := arr as Array
					_uvs[str(k)] = Rect2(float(a[0]), float(a[1]), float(a[2]), float(a[3]))

	func _ensure_underground_blueprint() -> void:
		if show_exit_border or _nav_grid == null or _nav_grid.width <= 0 or _nav_grid.height <= 0:
			return
		var bkey := "%s:%d:%d:%dx%d:%.1f:%.1f" % [current_loc_id, current_floor, _nav_grid.get_instance_id(), _nav_grid.width, _nav_grid.height, _nav_grid.min_x, _nav_grid.min_z]
		if bkey == _ug_baked_key and _ug_tex != null:
			return
		_ug_baked_key = bkey
		var w := _nav_grid.width
		var h := _nav_grid.height
		var img := Image.create(w, h, false, Image.FORMAT_RGBA8)
		img.fill(Color(0.0, 0.0, 0.0, 0.0))
		var floor_col := Color(0.24, 0.32, 0.33, 0.80)
		var wall_col := Color(0.84, 0.92, 0.90, 0.96)
		var wall_cnt := 0
		var use_static := (_nav_grid._static_solid.size() == w * h)
		for cz in range(h):
			var row_off := cz * w
			for cx in range(w):
				var blocked := (_nav_grid._static_solid[row_off + cx] != 0) if use_static else _nav_grid.is_blocked_cell(cx, cz)
				if not blocked:
					img.set_pixel(cx, cz, floor_col)
				else:
					var near_open := (
						(cx + 1 < w and (not (_nav_grid._static_solid[row_off + cx + 1] != 0) if use_static else not _nav_grid.is_blocked_cell(cx + 1, cz)))
						or (cx > 0 and (not (_nav_grid._static_solid[row_off + cx - 1] != 0) if use_static else not _nav_grid.is_blocked_cell(cx - 1, cz)))
						or (cz + 1 < h and (not (_nav_grid._static_solid[row_off + w + cx] != 0) if use_static else not _nav_grid.is_blocked_cell(cx, cz + 1)))
						or (cz > 0 and (not (_nav_grid._static_solid[row_off - w + cx] != 0) if use_static else not _nav_grid.is_blocked_cell(cx, cz - 1)))
					)
					if near_open:
						var blk_nbrs := 0
						if cx + 1 < w and ((_nav_grid._static_solid[row_off + cx + 1] != 0) if use_static else _nav_grid.is_blocked_cell(cx + 1, cz)): blk_nbrs += 1
						if cx > 0 and ((_nav_grid._static_solid[row_off + cx - 1] != 0) if use_static else _nav_grid.is_blocked_cell(cx - 1, cz)): blk_nbrs += 1
						if cz + 1 < h and ((_nav_grid._static_solid[row_off + w + cx] != 0) if use_static else _nav_grid.is_blocked_cell(cx, cz + 1)): blk_nbrs += 1
						if cz > 0 and ((_nav_grid._static_solid[row_off - w + cx] != 0) if use_static else _nav_grid.is_blocked_cell(cx, cz - 1)): blk_nbrs += 1
						if blk_nbrs >= 1:
							wall_cnt += 1
							img.set_pixel(cx, cz, wall_col)
						else:
							img.set_pixel(cx, cz, floor_col)
		last_underground_wall_count = wall_cnt
		_ug_tex = ImageTexture.create_from_image(img)
		_ug_grid_origin = Vector2(_nav_grid.min_x, _nav_grid.min_z)
		_ug_grid_world_size = Vector2(float(w) * NavGrid.CELL_SIZE, float(h) * NavGrid.CELL_SIZE)

	func update_radar(p: PlayerController, delta: float = 0.1) -> void:
		_ensure_atlas()
		_player_pos = p.get_global_transform_interpolated().origin if p.is_inside_tree() else p.global_position
		_player_yaw = p.rotation.y
		_cam_yaw = p.camera_yaw_deg
		_nav_grid = p.nav_grid
		_ensure_underground_blueprint()
		_scan_accum += delta
		if _scan_accum < 0.085 and not _icons.is_empty():
			queue_redraw()
			return
		_scan_accum = 0.0
		_icons.clear()
		_has_bike_wb = false
		_decor_positions.clear()

		var tree := get_tree()
		if tree == null:
			return

		# 1. Home Base static decor (Sofa, Dining Table) & unbuilt Bike Workbench pad
		if current_loc_id == "home_base":
			var hb := tree.get_root().find_child("HomeBaseZone", true, false) as Node3D
			if hb != null:
				var bw := hb.get_node_or_null("HomeBikeWorkbench") as Node3D
				if bw != null:
					_has_bike_wb = true
					_bike_wb_pos = bw.global_position
				for dname in ["HomeSofa", "HomeDiningTable"]:
					var dn := hb.get_node_or_null(dname) as Node3D
					if dn != null:
						_decor_positions.append(dn.global_position)

		# 2. Harvestables, Containers, Furniture, Vehicles, Terminals
		var seen_nodes := {}
		for n in tree.get_nodes_in_group("interactables"):
			if not (n is InteractableComp) or not (n as InteractableComp).enabled:
				continue
			var ic := n as InteractableComp
			var par := ic.get_parent()
			if par == null or seen_nodes.has(par.get_instance_id()):
				continue
			seen_nodes[par.get_instance_id()] = true

			var pos := ic.global_position
			if par is HarvestableNode:
				var hn := par as HarvestableNode
				if hn.depleted:
					continue
				match hn.resource_kind:
					"tree": _icons.append({"pos": pos, "key": "pine", "sz": Vector2(18.0, 26.0), "prio": 2})
					"oak", "maple": _icons.append({"pos": pos, "key": "maple", "sz": Vector2(20.0, 24.0), "prio": 2})
					"berry": _icons.append({"pos": pos, "key": "berry", "sz": Vector2(17.0, 17.0), "prio": 2})
					"fiber": _icons.append({"pos": pos, "key": "fiber", "sz": Vector2(12.0, 21.0), "prio": 2})
					"rock": _icons.append({"pos": pos, "key": "stone", "sz": Vector2(16.0, 14.0), "prio": 1})
					"iron": _icons.append({"pos": pos, "key": "iron", "sz": Vector2(16.0, 14.0), "prio": 1})
					"copper": _icons.append({"pos": pos, "key": "copper", "sz": Vector2(16.0, 14.0), "prio": 1})
			elif par is LootContainer:
				var lc := par as LootContainer
				if lc.container_id == "home_pickup_truck":
					_icons.append({"pos": pos, "key": "event_airdrop", "sz": Vector2(22.0, 22.0), "prio": 4, "pulse": true})
				elif lc.container_id.begins_with("player_corpse_"):
					_icons.append({"pos": pos, "key": "player_corpse", "sz": Vector2(18.0, 18.0), "prio": 5})
				elif current_loc_id.begins_with("bunker_"):
					_icons.append({"pos": pos, "key": "bunker_locker", "sz": Vector2(14.0, 18.0), "prio": 3})
				else:
					var ck := "container_opened" if (lc.searched and lc.get_loot_items().is_empty()) else "container"
					_icons.append({"pos": pos, "key": ck, "sz": Vector2(17.0, 16.0), "prio": 3})
			elif par is ChopperController:
				_icons.append({"pos": pos, "key": "bike", "sz": Vector2(24.0, 15.0), "prio": 4})
			elif ic.interact_id == "home_bike_workbench":
				pass # Rendered on top of the 2x2 teal pad!
			elif ic.interact_kind == "chest":
				_icons.append({"pos": pos, "key": "container", "sz": Vector2(17.0, 16.0), "prio": 3})
			elif ic.interact_kind in ["workbench", "radio"]:
				_icons.append({"pos": pos, "key": "builder_workbench", "sz": Vector2(18.0, 18.0), "prio": 3})
			elif ic.interact_kind == "terminal":
				_icons.append({"pos": pos, "key": "bunker_terminal", "sz": Vector2(18.0, 18.0), "prio": 3})
			elif ic.interact_kind == "door" and not show_exit_border:
				_icons.append({"pos": pos, "key": "bunker_door", "sz": Vector2(14.0, 14.0), "prio": 3})
			elif ic.interact_kind == "elevator":
				_icons.append({"pos": pos, "key": "vault_elevator", "sz": Vector2(18.0, 18.0), "prio": 4})

		# 3. Enemies, Dead Corpses & Wildlife
		for n in tree.get_nodes_in_group("enemies"):
			if not (n is Node3D) or not (n as Node3D).visible:
				continue
			var en := n as Node3D
			var alive := en.has_method("is_alive_enemy") and bool(en.call("is_alive_enemy"))
			if alive:
				if en is WildlifeController:
					_icons.append({"pos": en.global_position, "key": "neutral", "sz": Vector2(14.0, 18.0), "prio": 5})
				else:
					_icons.append({"pos": en.global_position, "key": "enemy", "sz": Vector2(14.0, 18.0), "prio": 5})
			else:
				_icons.append({"pos": en.global_position, "key": "enemy_corpse", "sz": Vector2(13.0, 13.0), "prio": 4})

		queue_redraw()

	func _world_to_mm(wp: Vector3, ctr: Vector2, scale_px: float, cos_y: float, sin_y: float) -> Vector2:
		var dx := wp.x - _player_pos.x
		var dz := wp.z - _player_pos.z
		return ctr + Vector2(dx * cos_y - dz * sin_y, dx * sin_y + dz * cos_y) * scale_px

	func _draw_icon(key: String, center_pos: Vector2, sz: Vector2, tint: Color = Color.WHITE) -> void:
		if _atlas_tex == null or not _uvs.has(key):
			return
		var uv_r := _uvs[key] as Rect2
		draw_texture_rect_region(_atlas_tex, Rect2(center_pos - sz * 0.5, sz), uv_r, tint, false)

	func _draw() -> void:
		var ctr := size * 0.5
		var rad := minf(size.x, size.y) * 0.5
		var ui_s := rad / 90.0
		var scale_px := rad / RADAR_RADIUS_M
		var yaw_r := deg_to_rad(_cam_yaw)
		var cos_y := cos(yaw_r)
		var sin_y := sin(yaw_r)

		# 1. Translucent olive-grey (outdoor) or dark bunker slate (underground) radar disc background
		var disc_col := Color(0.27, 0.29, 0.24, 0.72) if show_exit_border else Color(0.08, 0.10, 0.11, 0.84)
		draw_rect(Rect2(Vector2.ZERO, size), disc_col, true)

		# 1b. Underground Bunker / Lab / Sewer real floor & wall blueprint (pre-baked ImageTexture: 1 draw call, zero jitter!)
		if not show_exit_border and _nav_grid != null:
			_ensure_underground_blueprint()
			if _ug_tex != null:
				var orig_mm := _world_to_mm(Vector3(_ug_grid_origin.x, 0.0, _ug_grid_origin.y), ctr, scale_px, cos_y, sin_y)
				draw_set_transform(orig_mm, yaw_r, Vector2.ONE)
				draw_texture_rect(_ug_tex, Rect2(Vector2.ZERO, _ug_grid_world_size * scale_px), false)
				draw_set_transform(Vector2.ZERO, 0.0, Vector2.ONE)

		# 2. Crisp smooth outdoor green exit border (4 rotated half-planes, clipped cleanly by circular mask!)
		if show_exit_border:
			var orig_mm := _world_to_mm(Vector3.ZERO, ctr, scale_px, cos_y, sin_y)
			var b_px := EXIT_BORDER_M * scale_px
			var ext := 380.0
			draw_set_transform(orig_mm, yaw_r, Vector2.ONE)
			var g_fill := Color(0.18, 0.58, 0.20, 0.36)
			var g_line := Color(0.28, 0.84, 0.30, 0.92)
			draw_rect(Rect2(-b_px - ext, -b_px - ext, ext, 2.0 * (b_px + ext)), g_fill, true)
			draw_rect(Rect2(b_px, -b_px - ext, ext, 2.0 * (b_px + ext)), g_fill, true)
			draw_rect(Rect2(-b_px, -b_px - ext, 2.0 * b_px, ext), g_fill, true)
			draw_rect(Rect2(-b_px, b_px, 2.0 * b_px, ext), g_fill, true)
			draw_line(Vector2(-b_px, -b_px), Vector2(b_px, -b_px), g_line, 3.0 * ui_s, true)
			draw_line(Vector2(-b_px, b_px), Vector2(b_px, b_px), g_line, 3.0 * ui_s, true)
			draw_line(Vector2(-b_px, -b_px), Vector2(-b_px, b_px), g_line, 3.0 * ui_s, true)
			draw_line(Vector2(b_px, -b_px), Vector2(b_px, b_px), g_line, 3.0 * ui_s, true)
			draw_set_transform(Vector2.ZERO, 0.0, Vector2.ONE)

		# 3. Home Base Architecture from WorldState.home_tiles using real APK Builder_Floor/Wall/Door sprites!
		if current_loc_id == "home_base" and _atlas_tex != null:
			var tile_px := 2.0 * scale_px
			var wall_t := maxf(4.5 * ui_s, tile_px * 0.28)
			# 3a. Floor tiles
			for tk in WorldState.home_tiles.keys():
				var parts := str(tk).split(",")
				if parts.size() != 2:
					continue
				var td := WorldState.home_tiles[tk] as Dictionary
				if int(td.get("floor", 0)) <= 0:
					continue
				var wx := (float(int(parts[0])) + 0.5) * 2.0
				var wz := (float(int(parts[1])) + 0.5) * 2.0
				var tpos := _world_to_mm(Vector3(wx, 0.0, wz), ctr, scale_px, cos_y, sin_y)
				if (tpos - ctr).length() > rad + tile_px:
					continue
				draw_set_transform(tpos, yaw_r, Vector2.ONE)
				_draw_icon("builder_floor", Vector2.ZERO, Vector2(tile_px + 1.0, tile_px + 1.0))
			draw_set_transform(Vector2.ZERO, 0.0, Vector2.ONE)

			# 3b. Concrete Garage 2x2 cyan Bike Workbench pad (Builder_Furniture_Back2x2)
			if _has_bike_wb:
				var bpos := _world_to_mm(_bike_wb_pos, ctr, scale_px, cos_y, sin_y)
				if (bpos - ctr).length() <= rad - tile_px * 0.75:
					draw_set_transform(bpos, yaw_r, Vector2.ONE)
					_draw_icon("builder_furniture_back2x2", Vector2.ZERO, Vector2(tile_px * 2.0, tile_px * 2.0))
					draw_set_transform(Vector2.ZERO, 0.0, Vector2.ONE)

			# 3c. Static Decor (Sofa, Dining Table -> warm orange isometric squares!)
			for dp in _decor_positions:
				var dmm := _world_to_mm(dp, ctr, scale_px, cos_y, sin_y)
				if (dmm - ctr).length() <= rad - tile_px * 0.75:
					_draw_icon("builder_decor", dmm, Vector2(tile_px * 1.05, tile_px * 1.05))

			# 3d. Walls & Doors (intact solid/window -> builder_wall, door -> green builder_door!)
			for tk in WorldState.home_tiles.keys():
				var parts := str(tk).split(",")
				if parts.size() != 2:
					continue
				var td := WorldState.home_tiles[tk] as Dictionary
				var wx := (float(int(parts[0])) + 0.5) * 2.0
				var wz := (float(int(parts[1])) + 0.5) * 2.0
				var tpos := _world_to_mm(Vector3(wx, 0.0, wz), ctr, scale_px, cos_y, sin_y)
				if (tpos - ctr).length() > rad + tile_px:
					continue
				for edge in [
					["wall_n", Vector2(0.0, -tile_px * 0.5), 0.0],
					["wall_s", Vector2(0.0, tile_px * 0.5), 0.0],
					["wall_w", Vector2(-tile_px * 0.5, 0.0), PI * 0.5],
					["wall_e", Vector2(tile_px * 0.5, 0.0), PI * 0.5],
				]:
					var wv := int(td.get(edge[0], 0))
					if wv <= 0 or (wv >= 101 and wv <= 104):
						continue # Broken walls are open on minimap (matching 41_inspect_house.png!)
					var wkey := "builder_door" if wv in [20, 21] else "builder_wall"
					var loff := edge[1] as Vector2
					var erot := float(edge[2])
					var r_off := Vector2(loff.x * cos_y - loff.y * sin_y, loff.x * sin_y + loff.y * cos_y)
					draw_set_transform(tpos + r_off, yaw_r + erot, Vector2.ONE)
					_draw_icon(wkey, Vector2.ZERO, Vector2(tile_px + 3.0 * ui_s, wall_t))
			draw_set_transform(Vector2.ZERO, 0.0, Vector2.ONE)

			# 3e. Upright white wrench icon centered over the 2x2 Bike Workbench pad (strictly inside white rim!)
			if _has_bike_wb:
				var bpos2 := _world_to_mm(_bike_wb_pos, ctr, scale_px, cos_y, sin_y)
				if (bpos2 - ctr).length() <= rad - 16.0 * ui_s:
					_draw_icon("builder_workbench", bpos2, Vector2(21.0, 21.0) * ui_s)

		# 4. World Entities sorted by priority (strictly inside white circular rim — zero poke-through!)
		_icons.sort_custom(func(a: Dictionary, b: Dictionary) -> bool: return int(a["prio"]) < int(b["prio"]))
		for it in _icons:
			var mm := _world_to_mm(it["pos"] as Vector3, ctr, scale_px, cos_y, sin_y)
			var isz := (it["sz"] as Vector2) * ui_s
			var margin_r := maxf(isz.x, isz.y) * 0.52 + 4.0 * ui_s
			if (mm - ctr).length() > rad - margin_r:
				continue
			if bool(it.get("pulse", false)):
				draw_arc(mm, 15.0 * ui_s, 0.0, TAU, 36, Color(1.0, 1.0, 1.0, 0.30), 1.4 * ui_s, true)
			_draw_icon(str(it["key"]), mm, isz)

		# 5. Crisp APK Player Arrow right at center (rotated accurately to player facing!)
		var fx := sin(_player_yaw)
		var fz := cos(_player_yaw)
		var mx := fx * cos_y - fz * sin_y
		var my := fx * sin_y + fz * cos_y
		var arrow_ang := atan2(mx, -my)
		draw_set_transform(ctr, arrow_ang, Vector2.ONE)
		_draw_icon("player", Vector2.ZERO, Vector2(18.0, 18.0) * ui_s)
		draw_set_transform(Vector2.ZERO, 0.0, Vector2.ONE)
