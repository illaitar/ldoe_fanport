class_name InventoryDialogView
extends Control
## 1-to-1 LDOE Inventory & Character Equipment screen with full Drag-and-Drop swap/merge/equip,
## Split/Use/Delete, and live rotatable 3D Survivor preview SubViewport (matching screenshot #2).

signal closed()

var player: PlayerController = null
var _pockets_grid: GridContainer = null
var _bag_grid: GridContainer = null
var _equip_hosts: Dictionary = {} # slot_name -> Control
var _selected_inv_idx: int = -1
var _use_btn: Button = null
var _split_btn: Button = null
var _del_btn: Button = null
var _dmg_lbl: Label = null
var _arm_lbl: Label = null
var _spd_lbl: Label = null
var _aspd_lbl: Label = null
var _cold_lbl: Label = null
var _rad_lbl: Label = null
var _spore_lbl: Label = null
var _food_lbl: Label = null
var _water_lbl: Label = null
var _coins_lbl: Label = null
var _lvl_lbl: Label = null
var _next_lvl_lbl: Label = null
var _xp_bar: ColorRect = null

# 3D Survivor Preview
var _preview_vp: SubViewport = null
var _preview_rig: Dictionary = {}
var _preview_pivot: Node3D = null
var _rotating_3d: bool = false


func _ready() -> void:
	name = "InventoryDialogView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false
	_build_layout()
	EventBus.inventory_changed.connect(func() -> void:
		if visible: _refresh()
	)
	EventBus.equipment_changed.connect(func() -> void:
		if visible: _refresh()
	)


func open_for(p: PlayerController) -> void:
	player = p
	_selected_inv_idx = -1
	visible = true
	InputHub.set_gameplay_blocked(true)
	_refresh()


func close_dialog() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	closed.emit()


func _build_layout() -> void:
	# Mount real APK Inventory/UICanvas BG + Gradient chrome when available
	var apk_bg := UnityUiBuilder.build_from_pack("Inventory/UICanvas", Vector2(1280.0, 720.0), UiSpriteHelper.font_regular(), false, UnityUiBuilder.LDOE_REF_RES)
	if apk_bg != null and apk_bg.root != null:
		var ip := apk_bg.find_first("UI_InventoryPanel")
		if ip != null:
			ip.visible = true
			for hide_nm in ["InventoryPanelsContainer", "ButtonsPanel", "SplitScale", "DragCell", "ContextMenu", "ButtonClose"]:
				var hn := UnityUiBuilder.find_node(ip, hide_nm)
				if hn != null:
					hn.visible = false
		apk_bg.root.mouse_filter = Control.MOUSE_FILTER_IGNORE
		add_child(apk_bg.root)
	else:
		add_child(LootDialogView.make_ldoe_dialog_backdrop())

	# LEFT COLUMN: ИНВЕНТАРЬ (vertical КАРМАНЫ 2x5 + РЮКЗАК 3x5+ + 4 action buttons matching 14_apk_inventory.png!)
	var left := VBoxContainer.new()
	left.anchor_left = 0.035; left.anchor_right = 0.338
	left.anchor_top = 0.045; left.anchor_bottom = 0.945
	left.add_theme_constant_override("separation", 8)
	add_child(left)

	var lhdr_row := HBoxContainer.new()
	lhdr_row.add_theme_constant_override("separation", 10)
	left.add_child(lhdr_row)
	var bag_ic := TextureRect.new()
	bag_ic.custom_minimum_size = Vector2(30, 30)
	UiSpriteHelper.apply_sprite(bag_ic, "Icon_inventory")
	lhdr_row.add_child(bag_ic)
	var lhdr := Label.new()
	lhdr.text = AssetRegistry.tr_i2("ui_inventory_inventory_title", "Инвентарь").to_upper()
	lhdr.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	lhdr.add_theme_font_size_override("font_size", 24)
	lhdr.add_theme_color_override("font_color", Color(0.95, 0.96, 0.94))
	if UiSpriteHelper.font_regular() != null:
		lhdr.add_theme_font_override("font", UiSpriteHelper.font_regular())
	lhdr_row.add_child(lhdr)
	var coin_chip := HBoxContainer.new()
	coin_chip.add_theme_constant_override("separation", 5)
	coin_chip.alignment = BoxContainer.ALIGNMENT_END
	var coin_ic := TextureRect.new()
	coin_ic.custom_minimum_size = Vector2(22, 22)
	coin_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(coin_ic, "Icon_Coin")
	coin_chip.add_child(coin_ic)
	_coins_lbl = Label.new()
	_coins_lbl.text = str(WorldState.coins)
	_coins_lbl.add_theme_font_size_override("font_size", 18)
	_coins_lbl.add_theme_color_override("font_color", Color(0.96, 0.96, 0.94))
	if UiSpriteHelper.font_bold() != null:
		_coins_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	coin_chip.add_child(_coins_lbl)
	lhdr_row.add_child(coin_chip)

	var p_row := HBoxContainer.new()
	p_row.add_theme_constant_override("separation", 6)
	left.add_child(p_row)
	p_row.add_child(LootDialogView.make_vertical_section_label(AssetRegistry.tr_i2("ui_inventory_pockets_label", "Карманы")))
	_pockets_grid = GridContainer.new()
	_pockets_grid.columns = 5
	_pockets_grid.add_theme_constant_override("h_separation", 5)
	_pockets_grid.add_theme_constant_override("v_separation", 5)
	p_row.add_child(_pockets_grid)

	var sep := ColorRect.new()
	sep.custom_minimum_size = Vector2(0, 2)
	sep.color = Color(0.14, 0.16, 0.14, 0.72)
	left.add_child(sep)

	var b_row := HBoxContainer.new()
	b_row.size_flags_vertical = Control.SIZE_EXPAND_FILL
	b_row.add_theme_constant_override("separation", 6)
	left.add_child(b_row)
	b_row.add_child(LootDialogView.make_vertical_section_label(AssetRegistry.tr_i2("ui_inventory_backpack_label", "Рюкзак")))
	var bag_scroll := ScrollContainer.new()
	bag_scroll.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bag_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	b_row.add_child(bag_scroll)
	_bag_grid = GridContainer.new()
	_bag_grid.columns = 5
	_bag_grid.add_theme_constant_override("h_separation", 5)
	_bag_grid.add_theme_constant_override("v_separation", 5)
	bag_scroll.add_child(_bag_grid)

	# Bottom left action bar: ПРИМЕНИТЬ / РАЗДЕЛИТЬ / СОРТ / УДАЛИТЬ (1-to-1 with 14_apk_inventory.png!)
	var act_row := HBoxContainer.new()
	act_row.add_theme_constant_override("separation", 7)
	left.add_child(act_row)
	_use_btn = _make_action_btn(AssetRegistry.tr_i2("ui_inventory_use_button", "Применить").to_upper(), Vector2(130, 44), _on_use_selected)
	_split_btn = _make_action_btn(AssetRegistry.tr_i2("ui_inventory_split_button", "Разделить").to_upper(), Vector2(130, 44), _on_split_selected)
	var sort_btn := _make_action_btn("", Vector2(52, 44), _on_sort_selected)
	sort_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.34, 0.34, 0.92), Color(0.24, 0.72, 0.70, 0.95), 2, 0))
	var sort_ic := TextureRect.new()
	sort_ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	sort_ic.offset_left = 11; sort_ic.offset_top = 8; sort_ic.offset_right = -11; sort_ic.offset_bottom = -8
	sort_ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(sort_ic, "Icon_Combine")
	sort_btn.add_child(sort_ic)
	_del_btn = _make_action_btn("", Vector2(52, 44), _on_delete_selected)
	var del_ic := TextureRect.new()
	del_ic.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	del_ic.offset_left = 12; del_ic.offset_top = 8; del_ic.offset_right = -12; del_ic.offset_bottom = -8
	del_ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(del_ic, "Icon_Delete")
	del_ic.modulate = Color(0.86, 0.88, 0.86, 0.85)
	_del_btn.add_child(del_ic)
	act_row.add_child(_use_btn)
	act_row.add_child(_split_btn)
	act_row.add_child(sort_btn)
	act_row.add_child(_del_btn)

	# RIGHT COLUMN: Character Level + XP Bar + Needs (Stomach/Drop) + Equipment + 3D Survivor + 4-Icon Stats Footer
	var right := Control.new()
	right.anchor_left = 0.48; right.anchor_right = 0.92
	right.anchor_top = 0.04; right.anchor_bottom = 0.95
	add_child(right)

	_lvl_lbl = Label.new()
	_lvl_lbl.text = "%02d  |  %s" % [WorldState.player_level, WorldState.player_name]
	_lvl_lbl.position = Vector2(0, 0)
	_lvl_lbl.add_theme_font_size_override("font_size", 26)
	_lvl_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_lvl_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	right.add_child(_lvl_lbl)

	_next_lvl_lbl = Label.new()
	_next_lvl_lbl.text = "19"
	_next_lvl_lbl.anchor_left = 1.0; _next_lvl_lbl.anchor_right = 1.0
	_next_lvl_lbl.offset_left = -46; _next_lvl_lbl.offset_right = 0; _next_lvl_lbl.offset_top = 6; _next_lvl_lbl.offset_bottom = 28
	_next_lvl_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	_next_lvl_lbl.add_theme_font_size_override("font_size", 16)
	_next_lvl_lbl.add_theme_color_override("font_color", Color(0.72, 0.76, 0.72))
	right.add_child(_next_lvl_lbl)

	# Green XP bar matching screenshot #2
	var xp_bg := ColorRect.new()
	xp_bg.color = Color(0.20, 0.24, 0.22, 0.92)
	xp_bg.anchor_left = 0.0; xp_bg.anchor_right = 1.0
	xp_bg.offset_left = 54; xp_bg.offset_right = 0; xp_bg.offset_top = 34; xp_bg.offset_bottom = 40
	right.add_child(xp_bg)
	_xp_bar = ColorRect.new()
	_xp_bar.color = Color(0.28, 0.86, 0.36, 1.0)
	_xp_bar.anchor_left = 0.0; _xp_bar.anchor_right = 0.45; _xp_bar.anchor_top = 0.0; _xp_bar.anchor_bottom = 1.0
	xp_bg.add_child(_xp_bar)

	# Needs panel: Food + Water (white APK digits) on left, ★ НАВЫКИ flush-right (1-to-1 with 14_apk_inventory.png!)
	var nbar := PanelContainer.new()
	nbar.anchor_left = 0.0; nbar.anchor_right = 1.0
	nbar.offset_top = 48; nbar.offset_bottom = 90
	nbar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.12, 0.11, 0.78), Color(0.26, 0.32, 0.29, 0.7), 1, 3))
	right.add_child(nbar)
	var nmg := MarginContainer.new()
	nmg.add_theme_constant_override("margin_left", 12); nmg.add_theme_constant_override("margin_right", 6)
	nmg.add_theme_constant_override("margin_top", 4); nmg.add_theme_constant_override("margin_bottom", 4)
	nbar.add_child(nmg)
	var nrow := HBoxContainer.new()
	nrow.add_theme_constant_override("separation", 24)
	nmg.add_child(nrow)
	_food_lbl = _add_stat_chip(nrow, "Icon_Food", "100", Color(0.96, 0.98, 0.96))
	_water_lbl = _add_stat_chip(nrow, "Icon_Symbol_Water", "100", Color(0.96, 0.98, 0.96))
	var n_spacer := Control.new()
	n_spacer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	nrow.add_child(n_spacer)
	var skills_btn := Button.new()
	skills_btn.text = ""
	skills_btn.custom_minimum_size = Vector2(146, 32)
	skills_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.11, 0.32, 0.30, 0.92), Color(0.26, 0.78, 0.72, 0.90), 1, 2))
	skills_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.15, 0.42, 0.40, 0.96), Color(0.38, 0.92, 0.86, 1.0), 1, 2))
	var sk_hb := HBoxContainer.new()
	sk_hb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	sk_hb.alignment = BoxContainer.ALIGNMENT_CENTER
	sk_hb.add_theme_constant_override("separation", 6)
	sk_hb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	skills_btn.add_child(sk_hb)
	var sk_star := TextureRect.new()
	sk_star.custom_minimum_size = Vector2(18, 18)
	sk_star.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	sk_star.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(sk_star, "Icon_Star")
	sk_star.modulate = Color(0.98, 0.86, 0.32)
	sk_hb.add_child(sk_star)
	var sk_lbl := Label.new()
	sk_lbl.text = AssetRegistry.tr_i2("ui_skills_title", "НАВЫКИ").to_upper()
	sk_lbl.add_theme_font_size_override("font_size", 14)
	sk_lbl.add_theme_color_override("font_color", Color(0.95, 0.98, 0.96))
	if UiSpriteHelper.font_bold() != null:
		sk_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	sk_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	sk_hb.add_child(sk_lbl)
	skills_btn.pressed.connect(func() -> void:
		close_dialog()
		InputHub.emit_action("toggle_perks")
	)
	nrow.add_child(skills_btn)

	# 3D Survivor SubViewport in center between left/right equip columns
	var vp_container := SubViewportContainer.new()
	vp_container.anchor_left = 0.22; vp_container.anchor_right = 0.78
	vp_container.anchor_top = 0.14; vp_container.anchor_bottom = 0.86
	vp_container.stretch = true
	vp_container.gui_input.connect(_on_3d_preview_input)
	right.add_child(vp_container)

	_preview_vp = SubViewport.new()
	_preview_vp.own_world_3d = true
	_preview_vp.transparent_bg = true
	_preview_vp.msaa_3d = Viewport.MSAA_2X
	vp_container.add_child(_preview_vp)
	_setup_3d_preview()

	# Left equip column: weapon, backpack, quick_1, quick_2
	var l_col := VBoxContainer.new()
	l_col.anchor_left = 0.0; l_col.anchor_right = 0.20
	l_col.anchor_top = 0.16; l_col.anchor_bottom = 0.84
	l_col.add_theme_constant_override("separation", 14)
	right.add_child(l_col)
	for sname in ["weapon", "backpack", "quick_1", "quick_2"]:
		var h := Control.new()
		h.custom_minimum_size = Vector2(74, 74)
		l_col.add_child(h)
		_equip_hosts[sname] = h

	# Right equip column: head, torso, legs, feet (flush-right matching НАВЫКИ & stats bar!)
	var r_col := VBoxContainer.new()
	r_col.anchor_left = 0.82; r_col.anchor_right = 1.0
	r_col.anchor_top = 0.16; r_col.anchor_bottom = 0.84
	r_col.add_theme_constant_override("separation", 14)
	right.add_child(r_col)
	for sname in ["head", "torso", "legs", "feet"]:
		var h := Control.new()
		h.custom_minimum_size = Vector2(74, 74)
		h.size_flags_horizontal = Control.SIZE_SHRINK_END
		r_col.add_child(h)
		_equip_hosts[sname] = h

	# Bottom stats footer with exact APK order & resistance icons (1-to-1 with 14_apk_inventory.png!)
	var sbar := PanelContainer.new()
	sbar.anchor_left = 0.0; sbar.anchor_right = 1.0
	sbar.anchor_top = 0.89; sbar.anchor_bottom = 0.99
	sbar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.09, 0.88), Color(0.28, 0.34, 0.30, 0.8), 1, 4))
	right.add_child(sbar)
	var srow := HBoxContainer.new()
	srow.alignment = BoxContainer.ALIGNMENT_CENTER
	srow.add_theme_constant_override("separation", 18)
	sbar.add_child(srow)
	_dmg_lbl = _add_stat_chip(srow, "Icon_Symbol_Damage", "6", Color(0.95, 0.97, 0.95), 17)
	_aspd_lbl = _add_stat_chip(srow, "Icon_Symbol_Speed_Attack", "1.8", Color(0.95, 0.97, 0.95), 17)
	_spd_lbl = _add_stat_chip(srow, "Icon_speed", "42", Color(0.95, 0.97, 0.95), 17)
	var sdiv := ColorRect.new()
	sdiv.custom_minimum_size = Vector2(1, 24)
	sdiv.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	sdiv.color = Color(0.55, 0.62, 0.58, 0.45)
	srow.add_child(sdiv)
	_arm_lbl = _add_stat_chip(srow, "Icon_Symbol_Armor", "11", Color(0.95, 0.97, 0.95), 17)
	_cold_lbl = _add_stat_chip(srow, "Icon_Cold_Resist", "0", Color(0.84, 0.90, 0.94), 17)
	_rad_lbl = _add_stat_chip(srow, "Icon_Radiation", "0", Color(0.84, 0.90, 0.94), 17)
	_spore_lbl = _add_stat_chip(srow, "Icon_Spore_Armor", "0", Color(0.84, 0.90, 0.94), 17)

	# Far-right vertical Close strip with rotated -90° "ЗАКРЫТЬ" (1-to-1 with live APK 14_apk_inventory.png!)
	add_child(LootDialogView.make_close_strip(close_dialog))


func _setup_3d_preview() -> void:
	var cam := Camera3D.new()
	cam.fov = 34.0
	cam.position = Vector3(0.0, 1.02, 3.05)
	_preview_vp.add_child(cam)
	cam.look_at(Vector3(0.0, 0.92, 0.0), Vector3.UP)

	var l1 := DirectionalLight3D.new()
	l1.rotation_degrees = Vector3(-28.0, 26.0, 0.0)
	l1.light_energy = 1.45
	_preview_vp.add_child(l1)

	var l2 := DirectionalLight3D.new()
	l2.rotation_degrees = Vector3(-12.0, -145.0, 0.0)
	l2.light_color = Color(0.75, 0.85, 0.95)
	l2.light_energy = 0.55
	_preview_vp.add_child(l2)

	var we := WorldEnvironment.new()
	var env := Environment.new()
	env.tonemap_mode = Environment.TONE_MAPPER_LINEAR
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color(0.65, 0.68, 0.66)
	env.ambient_light_energy = 1.0
	we.environment = env
	_preview_vp.add_child(we)

	_preview_pivot = Node3D.new()
	_preview_pivot.rotation_degrees.y = -22.0
	_preview_vp.add_child(_preview_pivot)
	# Subtle grounded circular shadow disc beneath feet so 3D survivor never floats in empty space
	var sh_disc := MeshInstance3D.new()
	var sh_qm := PlaneMesh.new()
	sh_qm.size = Vector2(1.15, 1.15)
	sh_disc.mesh = sh_qm
	sh_disc.position = Vector3(0.0, 0.005, 0.0)
	var sh_sh := Shader.new()
	sh_sh.code = """shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;
void fragment() {
	float d = length(UV - vec2(0.5));
	float a = smoothstep(0.48, 0.08, d) * 0.42;
	ALBEDO = vec3(0.02, 0.03, 0.02);
	ALPHA = a;
}"""
	var sh_m := ShaderMaterial.new()
	sh_m.shader = sh_sh
	sh_disc.material_override = sh_m
	_preview_vp.add_child(sh_disc)
	_preview_rig = RigBuilder.build_rig("survivor", false, true)
	if not _preview_rig.is_empty():
		_preview_pivot.add_child(_preview_rig["root"] as Node3D)


func _on_3d_preview_input(ev: InputEvent) -> void:
	if ev is InputEventMouseButton and (ev as InputEventMouseButton).button_index == MOUSE_BUTTON_LEFT:
		_rotating_3d = (ev as InputEventMouseButton).pressed
	elif ev is InputEventMouseMotion and _rotating_3d and _preview_pivot != null:
		_preview_pivot.rotation.y += (ev as InputEventMouseMotion).relative.x * 0.015


func _refresh() -> void:
	if player == null:
		return
	for ch in _pockets_grid.get_children():
		ch.queue_free()
	for ch in _bag_grid.get_children():
		ch.queue_free()

	var cap := player.inventory.get_capacity()
	var total_shown := maxi(25, cap)
	for i in range(total_shown):
		if i < cap:
			var slot := player.inventory.get_slot(i)
			var cell := DragSlotControl.new()
			cell.setup_inv(i, slot, i == _selected_inv_idx, self)
			if i < InventoryComp.BASE_POCKET_SLOTS:
				_pockets_grid.add_child(cell)
			else:
				_bag_grid.add_child(cell)
		else:
			var locked := Panel.new()
			locked.custom_minimum_size = Vector2(68, 68)
			locked.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.18, 0.21, 0.19, 0.26), Color(0.32, 0.36, 0.33, 0.35), 1, 0))
			_bag_grid.add_child(locked)

	for sname in _equip_hosts.keys():
		var host := _equip_hosts[sname] as Control
		for ch in host.get_children():
			ch.queue_free()
		var cell := DragSlotControl.new()
		cell.setup_equip(str(sname), player.equipment.get_slot(str(sname)), self)
		host.add_child(cell)

	# Sync 3D preview outfit, weapon & matching idle stance!
	if not _preview_rig.is_empty():
		RigBuilder.apply_survivor_outfit(_preview_rig["parts"] as Dictionary, player.equipment.equipped)
		var wdef := player.equipment.get_weapon_def()
		RigBuilder.attach_weapon(_preview_rig["hand_mount"] as Node3D, str(wdef.get("prefab", "")))
		var ap := _preview_rig["anim_player"] as AnimationPlayer
		if ap != null:
			var st := str(wdef.get("weapon_anim", "1h"))
			var clip := "shotgun_idle" if (st == "shotgun" and ap.has_animation("shotgun_idle")) else ("rifle_idle" if (st == "rifle" and ap.has_animation("rifle_idle")) else ("pistol_idle" if (st == "pistol" and ap.has_animation("pistol_idle")) else "idle"))
			if ap.has_animation(clip):
				ap.play(clip)

	var wd := player.equipment.get_weapon_def()
	_lvl_lbl.text = "%02d  |  %s" % [WorldState.player_level, WorldState.player_name]
	_next_lvl_lbl.text = str(player.health.hp)
	_xp_bar.anchor_right = clampf(float(player.health.hp) / float(maxi(1, player.health.max_hp)), 0.0, 1.0)
	_food_lbl.text = str(int(player.status.hunger))
	_water_lbl.text = str(int(player.status.thirst))
	if _coins_lbl != null:
		_coins_lbl.text = str(WorldState.coins)
	_dmg_lbl.text = str(int(wd.get("damage", 6)))
	_arm_lbl.text = str(int(player.equipment.get_total_armor()))
	_spd_lbl.text = str(int(round((PlayerController.RUN_SPEED + player.equipment.get_move_speed_bonus()) * 10.0)))
	_aspd_lbl.text = "%.1f" % EquipmentComp.get_weapon_attack_speed(wd)
	if _cold_lbl != null:
		_cold_lbl.text = str(int(round(player.equipment.get_cold_resist() * 100.0))) if player.equipment.has_method("get_cold_resist") else "0"
	if _rad_lbl != null:
		_rad_lbl.text = str(int(round(BunkerBravoZone.compute_player_rad_resist(player) * 100.0)))
	if _spore_lbl != null:
		_spore_lbl.text = "0"


func on_slot_clicked(kind: String, id_or_idx: Variant, double_click: bool) -> void:
	if kind == "inv":
		_selected_inv_idx = int(id_or_idx)
		if double_click:
			_on_use_selected()
		else:
			_refresh()
	elif kind == "equip" and double_click:
		player.equipment.unequip_to_inventory(player.inventory, str(id_or_idx))


func on_slot_dropped(src: Dictionary, dst_kind: String, dst_id: Variant) -> void:
	var skind := str(src.get("kind", ""))
	if skind == "inv" and dst_kind == "inv":
		player.inventory.move_or_merge(int(src["idx"]), int(dst_id))
	elif skind == "inv" and dst_kind == "equip":
		player.equipment.equip_from_inventory(player.inventory, int(src["idx"]), str(dst_id))
	elif skind == "equip" and dst_kind == "inv":
		player.equipment.unequip_to_inventory(player.inventory, str(src["slot"]), int(dst_id))
	elif skind == "equip" and dst_kind == "equip":
		var es_a := str(src["slot"])
		var es_b := str(dst_id)
		if es_a != es_b:
			var ia := player.equipment.get_slot(es_a)
			var ib := player.equipment.get_slot(es_b)
			if (InventoryComp.is_slot_empty(ia) or EquipmentComp.can_equip_in_slot(str(ia["item_id"]), es_b)) \
					and (InventoryComp.is_slot_empty(ib) or EquipmentComp.can_equip_in_slot(str(ib["item_id"]), es_a)):
				player.equipment.set_slot(es_a, ib)
				player.equipment.set_slot(es_b, ia)
	_refresh()


func _on_use_selected() -> void:
	if _selected_inv_idx < 0 or player == null:
		return
	var slot := player.inventory.get_slot(_selected_inv_idx)
	if InventoryComp.is_slot_empty(slot):
		return
	var iid := str(slot["item_id"])
	var def := ConfigDB.get_item(iid)
	var heal_amt := int(def.get("heal_amount", def.get("heal", 0)))
	var food_amt := float(def.get("hunger_restore", def.get("food", 0.0)))
	var water_amt := float(def.get("thirst_restore", def.get("water", 0.0)))
	if heal_amt > 0 or food_amt > 0.0 or water_amt > 0.0:
		if heal_amt > 0:
			player.health.heal(heal_amt)
		if food_amt > 0.0:
			player.status.eat(food_amt)
		if water_amt > 0.0:
			player.status.drink(water_amt)
		var rem := int(slot["count"]) - 1
		if rem <= 0:
			player.inventory.set_slot(_selected_inv_idx, {})
		else:
			slot["count"] = rem
			player.inventory.set_slot(_selected_inv_idx, slot)
		# Decrement/clear BEFORE adding return_item (empty_bottle) so full inventory keeps the bottle!
		var ret_item := str(def.get("return_item", ""))
		if not ret_item.is_empty():
			player.inventory.add_item(ret_item, 1)
	else:
		player.equipment.equip_from_inventory(player.inventory, _selected_inv_idx)
	_refresh()


func _add_stat_chip(parent: HBoxContainer, sprite_name: String, init_txt: String, col: Color, font_sz: int = 20) -> Label:
	var hb := HBoxContainer.new()
	hb.add_theme_constant_override("separation", 5)
	hb.alignment = BoxContainer.ALIGNMENT_CENTER
	parent.add_child(hb)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(20, 20) if font_sz < 20 else Vector2(22, 22)
	ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(ic, sprite_name)
	ic.modulate = Color(0.92, 0.96, 0.92, 0.92)
	hb.add_child(ic)
	var lbl := Label.new()
	lbl.text = init_txt
	lbl.add_theme_font_size_override("font_size", font_sz)
	lbl.add_theme_color_override("font_color", col)
	if UiSpriteHelper.font_bold() != null:
		lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	hb.add_child(lbl)
	return lbl


func _on_split_selected() -> void:
	if _selected_inv_idx >= 0 and player != null:
		player.inventory.split_slot(_selected_inv_idx)
		_refresh()


func _on_delete_selected() -> void:
	if _selected_inv_idx >= 0 and player != null:
		player.inventory.set_slot(_selected_inv_idx, {})
		_selected_inv_idx = -1
		_refresh()


func _on_sort_selected() -> void:
	if player == null:
		return
	var cap := player.inventory.get_capacity()
	var items: Array[Dictionary] = []
	for i in range(cap):
		var s := player.inventory.get_slot(i)
		if not InventoryComp.is_slot_empty(s):
			items.append(s.duplicate(true))
		player.inventory.set_slot(i, {})
	var cat_order := {"weapon": 0, "tool": 1, "armor": 2, "backpack": 3, "consumable": 4, "furniture": 5, "workbench": 6, "resource": 7}
	items.sort_custom(func(a: Dictionary, b: Dictionary) -> bool:
		var ca := int(cat_order.get(str(ConfigDB.get_item(str(a["item_id"])).get("category", "resource")), 7))
		var cb := int(cat_order.get(str(ConfigDB.get_item(str(b["item_id"])).get("category", "resource")), 7))
		if ca != cb:
			return ca < cb
		return str(a["item_id"]) < str(b["item_id"])
	)
	for it in items:
		player.inventory.add_item(str(it["item_id"]), int(it["count"]), int(it.get("durability", -1)))
	_selected_inv_idx = -1
	_refresh()


func _make_action_btn(txt: String, sz: Vector2, cb: Callable) -> Button:
	var b := Button.new()
	b.text = txt
	b.custom_minimum_size = sz
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.18, 0.22, 0.20, 0.94), Color(0.45, 0.50, 0.48, 0.9), 1, 3))
	b.add_theme_font_size_override("font_size", 17)
	b.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b


class DragSlotControl extends Control:
	var _kind: String = "inv"
	var _idx: int = -1
	var _slot_name: String = ""
	var _data: Dictionary = {}
	var _owner_view: InventoryDialogView = null
	var _press_pos: Vector2 = Vector2.ZERO
	var _is_pressed: bool = false
	var _drag_started: bool = false

	func setup_inv(idx: int, data: Dictionary, sel: bool, owner_v: InventoryDialogView) -> void:
		_kind = "inv"; _idx = idx; _data = data; _owner_view = owner_v
		mouse_filter = Control.MOUSE_FILTER_STOP
		custom_minimum_size = Vector2(68, 68)
		var vis := UiSpriteHelper.make_item_slot_visual(data, Vector2(68, 68), sel)
		vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
		add_child(vis)

	func setup_equip(sname: String, data: Dictionary, owner_v: InventoryDialogView) -> void:
		_kind = "equip"; _slot_name = sname; _data = data; _owner_view = owner_v
		mouse_filter = Control.MOUSE_FILTER_STOP
		custom_minimum_size = Vector2(74, 74)
		var vis := UiSpriteHelper.make_item_slot_visual(data, Vector2(74, 74), false)
		vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
		add_child(vis)
		if InventoryComp.is_slot_empty(data):
			var ph_map := {
				"weapon": "Icon_Weapon",
				"backpack": "Icon_Backpack",
				"quick_1": "Icon_QuickSlot",
				"quick_2": "Icon_QuickSlot",
				"head": "Icon_Head",
				"torso": "Icon_Body",
				"legs": "Icon_Legs",
				"feet": "Icon_Boots",
			}
			var ph_spr := str(ph_map.get(sname, ""))
			if not ph_spr.is_empty():
				var ph := TextureRect.new()
				ph.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				ph.offset_left = 14; ph.offset_top = 14; ph.offset_right = -14; ph.offset_bottom = -14
				ph.mouse_filter = Control.MOUSE_FILTER_IGNORE
				ph.modulate = Color(0.62, 0.66, 0.64, 0.42)
				UiSpriteHelper.apply_sprite(ph, ph_spr)
				add_child(ph)

	func _gui_input(ev: InputEvent) -> void:
		# CRITICAL: NEVER call _refresh() / queue_free() on MOUSE_DOWN, otherwise Godot cancels _get_drag_data!
		if ev is InputEventMouseButton and (ev as InputEventMouseButton).button_index == MOUSE_BUTTON_LEFT:
			var mb := ev as InputEventMouseButton
			if mb.pressed:
				_press_pos = mb.position
				_is_pressed = true
				_drag_started = false
				if mb.double_click:
					_is_pressed = false
					_owner_view.on_slot_clicked(_kind, _idx if _kind == "inv" else _slot_name, true)
			else:
				var was_click := _is_pressed and not _drag_started and _press_pos.distance_to(mb.position) < 10.0
				_is_pressed = false
				_drag_started = false
				if was_click:
					_owner_view.on_slot_clicked(_kind, _idx if _kind == "inv" else _slot_name, false)

	func _get_drag_data(_at_pos: Vector2) -> Variant:
		if InventoryComp.is_slot_empty(_data):
			return null
		_drag_started = true
		_is_pressed = false
		var prev := UiSpriteHelper.make_item_slot_visual(_data, Vector2(58, 58), true)
		prev.mouse_filter = Control.MOUSE_FILTER_IGNORE
		set_drag_preview(prev)
		return {"kind": _kind, "idx": _idx, "slot": _slot_name}

	func _can_drop_data(_at_pos: Vector2, data: Variant) -> bool:
		return data is Dictionary and data.has("kind")

	func _drop_data(_at_pos: Vector2, data: Variant) -> void:
		_owner_view.on_slot_dropped(data as Dictionary, _kind, _idx if _kind == "inv" else _slot_name)
