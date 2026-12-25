class_name PerkModalView
extends CanvasLayer
## 1-to-1 LDoE 1.55.2 Level-Up Skill Selection Screen built directly from real APK prefab:
##   - c641c09d165fa4a5c89e2b085b62069c/PerksDialog

signal perk_selected(perk_id: String)
signal reroll_requested()
signal modal_closed()

const PERKS_DIALOG_PREFAB := "c641c09d165fa4a5c89e2b085b62069c/PerksDialog"

const RARITY_PALETTE := {
	"common": {
		"header": Color(0.094, 0.604, 0.580, 1.0),
		"ribbon": Color(0.059, 0.463, 0.455, 1.0),
		"label": "ОБЫЧНЫЙ",
	},
	"rare": {
		"header": Color(0.165, 0.478, 0.855, 1.0),
		"ribbon": Color(0.102, 0.333, 0.647, 1.0),
		"label": "РЕДКИЙ",
	},
	"very_rare": {
		"header": Color(0.612, 0.251, 0.816, 1.0),
		"ribbon": Color(0.435, 0.145, 0.608, 1.0),
		"label": "ОЧЕНЬ РЕДКИЙ",
	},
}

const _PerkSys = preload("res://src/gameplay/PerkAndEffectSystem.gd")

var perk_system: _PerkSys = null
var _built: UnityUiBuilder.BuiltUi = null
var _root: Control = null
var _title_lbl: Label = null
var _points_lbl: Label = null
var _cards: Array[Dictionary] = []
var _refresh_ctrl: Control = null
var _refresh_btn: BaseButton = null
var _refresh_price_lbl: Label = null
var _confirm_ctrl: Control = null
var _confirm_btn: BaseButton = null
var _displayed_choices: Array[Dictionary] = []
var _selected_idx: int = 0


func _ready() -> void:
	name = "PerkModalView"
	layer = 20
	visible = false
	_build_ui()


func _build_ui() -> void:
	_built = UnityUiBuilder.build_from_pack(
		PERKS_DIALOG_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _built == null or _built.root == null:
		return
	_root = _built.root
	UnityUiBuilder.activate_dialog(_root)
	add_child(_root)

	var bg := _built.find_first("Background")
	if bg != null:
		bg.visible = true
		bg.self_modulate = Color(0.0, 0.0, 0.0, 0.64)
		bg.mouse_filter = Control.MOUSE_FILTER_STOP

	var root_box := _built.find_first("Root")
	if root_box != null:
		root_box.visible = true

	var hdr := _built.find_first("Header")
	if hdr != null:
		_title_lbl = UnityUiBuilder.find_node(hdr, "Title") as Label
		if _title_lbl != null:
			_title_lbl.text = AssetRegistry.tr_i2("ui_perks_select_title", "Выберите навык").to_upper()
			_title_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			_title_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			_title_lbl.add_theme_font_size_override("font_size", 30)
			if UiSpriteHelper.font_bold() != null:
				_title_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
		_points_lbl = UnityUiBuilder.find_node(hdr, "PointsLabel") as Label
		if _points_lbl != null:
			_points_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			_points_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			_points_lbl.add_theme_font_size_override("font_size", 18)
			_points_lbl.add_theme_color_override("font_color", Color(0.86, 0.90, 0.84, 0.88))
		var close_ctrl := UnityUiBuilder.find_node(hdr, "ButtonCloseSmall")
		if close_ctrl != null:
			var cb := UnityUiBuilder.get_button(close_ctrl)
			if cb != null:
				cb.pressed.connect(close_modal)
			else:
				var hit_c := Button.new()
				hit_c.flat = true
				hit_c.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				hit_c.pressed.connect(close_modal)
				close_ctrl.add_child(hit_c)

	# Bind the 3 real APK perk cards inside ContentPanel
	var cpanel := _built.find_first("ContentPanel")
	if cpanel != null:
		var card_names := ["Card", "Card (1)", "Card (2)"]
		var card_w := 252.0
		var card_h := 370.0
		var gap := 50.0
		var total_w := card_w * 3.0 + gap * 2.0
		for ci in range(card_names.size()):
			var cnode := UnityUiBuilder.find_node(cpanel, card_names[ci])
			if cnode == null:
				continue
			cnode.anchor_left = 0.5; cnode.anchor_right = 0.5
			cnode.anchor_top = 0.5; cnode.anchor_bottom = 0.5
			var x0 := -total_w * 0.5 + float(ci) * (card_w + gap)
			cnode.offset_left = x0
			cnode.offset_right = x0 + card_w
			cnode.offset_top = -card_h * 0.5
			cnode.offset_bottom = card_h * 0.5

			var cbg := cnode.get_node_or_null("BG") as Control
			if cbg != null:
				cbg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				cbg.mouse_filter = Control.MOUSE_FILTER_IGNORE

			var cont := cnode.get_node_or_null("Container") as Control
			if cont == null:
				cont = cnode
			else:
				cont.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				cont.mouse_filter = Control.MOUSE_FILTER_IGNORE

			var sel := cont.get_node_or_null("Select") as Control
			if sel != null:
				sel.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				sel.offset_left = 2.0; sel.offset_right = -2.0
				sel.offset_top = 2.0; sel.offset_bottom = -2.0
				sel.mouse_filter = Control.MOUSE_FILTER_IGNORE
				var sel_img := sel.get_node_or_null("Image") as Control
				if sel_img != null:
					sel_img.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					sel_img.offset_left = -8.0; sel_img.offset_right = 8.0
					sel_img.offset_top = -8.0; sel_img.offset_bottom = 8.0
					sel_img.mouse_filter = Control.MOUSE_FILTER_IGNORE

			var chdr := cont.get_node_or_null("Header") as Control
			var rib_l: Control = null
			var rib_r: Control = null
			var hdr_bg: Control = null
			var name_lbl: Label = null
			if chdr != null:
				chdr.anchor_left = 0.0; chdr.anchor_right = 1.0
				chdr.anchor_top = 0.0; chdr.anchor_bottom = 0.0
				chdr.offset_left = -4.0; chdr.offset_right = 4.0
				chdr.offset_top = 14.0; chdr.offset_bottom = 54.0
				chdr.mouse_filter = Control.MOUSE_FILTER_IGNORE
				rib_l = chdr.get_node_or_null("Ribbon") as Control
				rib_r = chdr.get_node_or_null("Ribbon (1)") as Control
				hdr_bg = chdr.get_node_or_null("Image") as Control
				if hdr_bg != null:
					hdr_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					hdr_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
				name_lbl = chdr.get_node_or_null("Name") as Label
				if name_lbl != null:
					name_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					name_lbl.offset_left = 8.0; name_lbl.offset_right = -8.0
					name_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
					name_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
					name_lbl.add_theme_font_size_override("font_size", 20)
					name_lbl.add_theme_color_override("font_color", Color.WHITE)
					name_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
					if UiSpriteHelper.font_bold() != null:
						name_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())

			var ic_cont := cont.get_node_or_null("IconContainer") as Control
			var ic_rect: TextureRect = null
			if ic_cont != null:
				ic_cont.anchor_left = 0.5; ic_cont.anchor_right = 0.5
				ic_cont.anchor_top = 0.0; ic_cont.anchor_bottom = 0.0
				ic_cont.offset_left = -58.0; ic_cont.offset_right = 58.0
				ic_cont.offset_top = 68.0; ic_cont.offset_bottom = 184.0
				ic_cont.mouse_filter = Control.MOUSE_FILTER_IGNORE
				for ic_ch in ic_cont.get_children():
					if ic_ch is Control:
						(ic_ch as Control).mouse_filter = Control.MOUSE_FILTER_IGNORE
				ic_rect = ic_cont.get_node_or_null("Icon") as TextureRect
				if ic_rect != null:
					ic_rect.anchor_left = 0.5; ic_rect.anchor_right = 0.5
					ic_rect.anchor_top = 0.5; ic_rect.anchor_bottom = 0.5
					ic_rect.offset_left = -34.0; ic_rect.offset_right = 34.0
					ic_rect.offset_top = -34.0; ic_rect.offset_bottom = 34.0
					ic_rect.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED

			# Rebuild LevelPanel cleanly as centered HBox keeping authentic APK StartLevel / Arrow / EndLevel / Star!
			var lvl_p := cont.get_node_or_null("LevelPanel") as Control
			var start_lbl: Label = null
			var arrow_ic: Control = null
			var end_lbl: Label = null
			var star_ic: TextureRect = null
			if lvl_p != null:
				lvl_p.anchor_left = 0.0; lvl_p.anchor_right = 1.0
				lvl_p.anchor_top = 0.0; lvl_p.anchor_bottom = 0.0
				lvl_p.offset_left = 14.0; lvl_p.offset_right = -14.0
				lvl_p.offset_top = 194.0; lvl_p.offset_bottom = 224.0
				lvl_p.mouse_filter = Control.MOUSE_FILTER_IGNORE
				var orig_start := lvl_p.get_node_or_null("StartLevel") as Label
				var orig_arrow := lvl_p.get_node_or_null("Arrow") as TextureRect
				var orig_end := lvl_p.get_node_or_null("EndLevel") as Label
				var orig_star := lvl_p.get_node_or_null("Image") as TextureRect
				var arrow_tex: Texture2D = orig_arrow.texture if orig_arrow != null else null
				var arrow_mat: Material = orig_arrow.material if orig_arrow != null else null
				var star_tex: Texture2D = orig_star.texture if orig_star != null else null
				var star_mat: Material = orig_star.material if orig_star != null else null
				for lch in lvl_p.get_children():
					if lch is Control:
						(lch as Control).visible = false
				var lhb := HBoxContainer.new()
				lhb.name = "CenteredLevelRow"
				lhb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				lhb.alignment = BoxContainer.ALIGNMENT_CENTER
				lhb.add_theme_constant_override("separation", 6)
				lhb.mouse_filter = Control.MOUSE_FILTER_IGNORE
				lvl_p.add_child(lhb)

				start_lbl = Label.new()
				start_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				start_lbl.add_theme_font_size_override("font_size", 17)
				start_lbl.add_theme_color_override("font_color", Color(0.88, 0.92, 0.88, 0.85))
				start_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
				if UiSpriteHelper.font_bold() != null:
					start_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
				lhb.add_child(start_lbl)

				var a_tr := TextureRect.new()
				a_tr.custom_minimum_size = Vector2(14, 14)
				a_tr.size_flags_vertical = Control.SIZE_SHRINK_CENTER
				a_tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
				a_tr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
				a_tr.flip_h = true
				a_tr.self_modulate = Color(0.28, 0.90, 0.34, 1.0)
				a_tr.texture = arrow_tex
				if arrow_mat != null:
					a_tr.material = arrow_mat
				a_tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
				lhb.add_child(a_tr)
				arrow_ic = a_tr

				end_lbl = Label.new()
				end_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				end_lbl.add_theme_font_size_override("font_size", 17)
				end_lbl.add_theme_color_override("font_color", Color(0.32, 0.92, 0.36, 1.0))
				end_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
				if UiSpriteHelper.font_bold() != null:
					end_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
				lhb.add_child(end_lbl)

				star_ic = TextureRect.new()
				star_ic.custom_minimum_size = Vector2(18, 18)
				star_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
				star_ic.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
				star_ic.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
				star_ic.self_modulate = Color(1.0, 0.82, 0.14, 1.0)
				star_ic.texture = star_tex
				if star_mat != null:
					star_ic.material = star_mat
				star_ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
				lhb.add_child(star_ic)

			var desc_lbl := cont.get_node_or_null("Description") as Label
			if desc_lbl != null:
				desc_lbl.anchor_left = 0.0; desc_lbl.anchor_right = 1.0
				desc_lbl.anchor_top = 0.0; desc_lbl.anchor_bottom = 1.0
				desc_lbl.offset_left = 16.0; desc_lbl.offset_right = -16.0
				desc_lbl.offset_top = 228.0; desc_lbl.offset_bottom = -56.0
				desc_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
				desc_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				desc_lbl.vertical_alignment = VERTICAL_ALIGNMENT_TOP
				desc_lbl.add_theme_font_size_override("font_size", 15)
				desc_lbl.add_theme_color_override("font_color", Color(0.92, 0.95, 0.92, 1.0))
				desc_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
				if UiSpriteHelper.font_regular() != null:
					desc_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())

			var act_panel := cont.get_node_or_null("ActiveSkillPanel") as Control
			if act_panel != null:
				act_panel.anchor_left = 0.0; act_panel.anchor_right = 1.0
				act_panel.anchor_top = 1.0; act_panel.anchor_bottom = 1.0
				act_panel.offset_left = 6.0; act_panel.offset_right = -6.0
				act_panel.offset_top = -46.0; act_panel.offset_bottom = -10.0
				act_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
				var act_txt := act_panel.get_node_or_null("Text") as Label
				if act_txt != null:
					act_txt.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					act_txt.text = "АКТИВНЫЙ НАВЫК"
					act_txt.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
					act_txt.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
					act_txt.add_theme_font_size_override("font_size", 15)
					act_txt.add_theme_color_override("font_color", Color.WHITE)
					act_txt.mouse_filter = Control.MOUSE_FILTER_IGNORE
					if UiSpriteHelper.font_bold() != null:
						act_txt.add_theme_font_override("font", UiSpriteHelper.font_bold())

			# Full-card click catcher to select (single click) or confirm (double click)
			var card_hit := Button.new()
			card_hit.name = "CardSelectHit"
			card_hit.flat = true
			card_hit.focus_mode = Control.FOCUS_NONE
			card_hit.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			card_hit.mouse_default_cursor_shape = Control.CURSOR_POINTING_HAND
			var card_idx := ci
			card_hit.pressed.connect(func() -> void: _on_card_clicked(card_idx))
			cnode.add_child(card_hit)

			_cards.append({
				"node": cnode,
				"select": sel,
				"ribbon_l": rib_l,
				"ribbon_r": rib_r,
				"hdr_bg": hdr_bg,
				"name": name_lbl,
				"icon": ic_rect,
				"start_lvl": start_lbl,
				"arrow": arrow_ic,
				"end_lvl": end_lbl,
				"star": star_ic,
				"desc": desc_lbl,
				"active_panel": act_panel,
			})

	# BottomPanel: hide mobile AdsButton, center ButtonRefresh & ConfirmButton cleanly!
	var bpanel := _built.find_first("BottomPanel")
	if bpanel != null:
		var ads_b := UnityUiBuilder.find_node(bpanel, "AdsButton")
		if ads_b != null:
			ads_b.visible = false

		_refresh_ctrl = UnityUiBuilder.find_node(bpanel, "ButtonRefresh")
		if _refresh_ctrl != null:
			_refresh_ctrl.anchor_left = 0.5; _refresh_ctrl.anchor_right = 0.5
			_refresh_ctrl.anchor_top = 0.5; _refresh_ctrl.anchor_bottom = 0.5
			_refresh_ctrl.offset_left = -286.0; _refresh_ctrl.offset_right = -16.0
			_refresh_ctrl.offset_top = -29.0; _refresh_ctrl.offset_bottom = 29.0
			_refresh_ctrl.self_modulate = Color(0.55, 0.62, 0.62, 0.85)
			var orig_rtxt := _refresh_ctrl.get_node_or_null("Text") as Control
			var orig_price := _refresh_ctrl.get_node_or_null("Price") as Control
			var coin_tex: Texture2D = null
			var coin_mat: Material = null
			if orig_price != null:
				var ric := orig_price.get_node_or_null("ResourseIcon") as TextureRect
				if ric != null:
					coin_tex = ric.texture
					coin_mat = ric.material
				orig_price.visible = false
			if orig_rtxt != null:
				orig_rtxt.visible = false

			var rhb := HBoxContainer.new()
			rhb.name = "RefreshCenteredRow"
			rhb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			rhb.alignment = BoxContainer.ALIGNMENT_CENTER
			rhb.add_theme_constant_override("separation", 8)
			rhb.mouse_filter = Control.MOUSE_FILTER_IGNORE
			_refresh_ctrl.add_child(rhb)

			var rl := Label.new()
			rl.text = "ОБНОВИТЬ"
			rl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			rl.add_theme_font_size_override("font_size", 21)
			rl.add_theme_color_override("font_color", Color(0.95, 0.98, 0.97, 1.0))
			rl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if UiSpriteHelper.font_bold() != null:
				rl.add_theme_font_override("font", UiSpriteHelper.font_bold())
			rhb.add_child(rl)

			_refresh_price_lbl = Label.new()
			_refresh_price_lbl.text = str(_PerkSys.REROLL_COIN_COST)
			_refresh_price_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			_refresh_price_lbl.add_theme_font_size_override("font_size", 21)
			_refresh_price_lbl.add_theme_color_override("font_color", Color(1.0, 0.94, 0.68, 1.0))
			_refresh_price_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if UiSpriteHelper.font_bold() != null:
				_refresh_price_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
			rhb.add_child(_refresh_price_lbl)

			var c_ic := TextureRect.new()
			c_ic.custom_minimum_size = Vector2(24, 24)
			c_ic.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
			c_ic.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
			if coin_tex != null:
				c_ic.texture = coin_tex
				if coin_mat != null:
					c_ic.material = coin_mat
			else:
				UiSpriteHelper.apply_sprite(c_ic, "Icon_Coins")
			c_ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
			rhb.add_child(c_ic)

			_refresh_btn = UnityUiBuilder.get_button(_refresh_ctrl)
			if _refresh_btn == null:
				var rb := Button.new()
				rb.flat = true
				rb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_refresh_ctrl.add_child(rb)
				_refresh_btn = rb
			_refresh_btn.pressed.connect(_on_reroll_pressed)

		_confirm_ctrl = UnityUiBuilder.find_node(bpanel, "ConfirmButton")
		if _confirm_ctrl != null:
			_confirm_ctrl.anchor_left = 0.5; _confirm_ctrl.anchor_right = 0.5
			_confirm_ctrl.anchor_top = 0.5; _confirm_ctrl.anchor_bottom = 0.5
			_confirm_ctrl.offset_left = 16.0; _confirm_ctrl.offset_right = 286.0
			_confirm_ctrl.offset_top = -29.0; _confirm_ctrl.offset_bottom = 29.0
			_confirm_ctrl.self_modulate = Color(1.0, 1.0, 1.0, 1.0)
			var c_bg := Panel.new()
			c_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			c_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
			c_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.48, 0.46, 0.96), Color(0.32, 0.96, 0.92, 1.0), 2, 2))
			_confirm_ctrl.add_child(c_bg)
			var ctxt := _confirm_ctrl.get_node_or_null("Text") as Label
			if ctxt != null:
				ctxt.visible = false
			var clbl := Label.new()
			clbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			clbl.text = "ПРИНЯТЬ"
			clbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			clbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			clbl.add_theme_font_size_override("font_size", 22)
			clbl.add_theme_color_override("font_color", Color.WHITE)
			clbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if UiSpriteHelper.font_bold() != null:
				clbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
			c_bg.add_child(clbl)
			_confirm_btn = UnityUiBuilder.get_button(_confirm_ctrl)
			if _confirm_btn == null:
				var cb2 := Button.new()
				cb2.flat = true
				cb2.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_confirm_ctrl.add_child(cb2)
				_confirm_btn = cb2
			_confirm_btn.pressed.connect(_on_confirm_pressed)


func open_for(p_sys: _PerkSys, choices: Array[Dictionary] = []) -> void:
	perk_system = p_sys
	var use_choices := choices
	if use_choices.is_empty() and perk_system != null:
		if not perk_system.current_choices.is_empty():
			use_choices = perk_system.current_choices.duplicate(true)
		else:
			use_choices = perk_system.roll_three_choices()
	_selected_idx = 0
	refresh_cards(use_choices)
	visible = true
	InputHub.set_gameplay_blocked(true)
	AudioHub.play_sfx("sounds_interface_perk_plate", -3.0)


func refresh_cards(choices: Array[Dictionary]) -> void:
	_displayed_choices = choices.duplicate(true)
	if _selected_idx >= _displayed_choices.size():
		_selected_idx = 0

	var pts := perk_system.pending_perk_points if perk_system != null else 1
	if _points_lbl != null:
		_points_lbl.text = "Доступно очков навыков: %d   •   Монеты: %d" % [maxi(1, pts), WorldState.coins]

	var can_reroll := WorldState.coins >= _PerkSys.REROLL_COIN_COST
	if _refresh_btn != null:
		_refresh_btn.disabled = not can_reroll
	if _refresh_ctrl != null:
		_refresh_ctrl.modulate = Color(1.0, 1.0, 1.0, 1.0 if can_reroll else 0.45)

	for ci in range(_cards.size()):
		var cd := _cards[ci] as Dictionary
		var cnode := cd["node"] as Control
		if ci >= _displayed_choices.size():
			cnode.visible = false
			continue
		cnode.visible = true
		var data := _displayed_choices[ci] as Dictionary
		var pid := str(data.get("id", ""))
		var rarity := str(data.get("rarity", "common"))
		var pal := RARITY_PALETTE.get(rarity, RARITY_PALETTE["common"]) as Dictionary
		var hcol := pal["header"] as Color
		var rcol := pal["ribbon"] as Color

		if cd["hdr_bg"] != null:
			(cd["hdr_bg"] as Control).self_modulate = hcol
		if cd["ribbon_l"] != null:
			(cd["ribbon_l"] as Control).self_modulate = rcol
		if cd["ribbon_r"] != null:
			(cd["ribbon_r"] as Control).self_modulate = rcol
		if cd["name"] != null:
			(cd["name"] as Label).text = str(data.get("name", pid))
		if cd["icon"] != null:
			UiSpriteHelper.apply_sprite(cd["icon"] as TextureRect, str(data.get("icon", "")))

		var cur_rank := int(data.get("current_rank", 0))
		var next_rank := int(data.get("next_rank", cur_rank + 1))
		var max_rank := maxi(1, int(data.get("max_rank", 1)))
		if cd["start_lvl"] != null:
			(cd["start_lvl"] as Label).text = "Ур. %d" % cur_rank
			if cd["arrow"] != null: (cd["arrow"] as Control).visible = true
			if cd["end_lvl"] != null:
				(cd["end_lvl"] as Control).visible = true
				(cd["end_lvl"] as Label).text = "Ур. %d" % next_rank
		if cd["desc"] != null:
			(cd["desc"] as Label).text = str(data.get("description", ""))
		if cd["active_panel"] != null:
			(cd["active_panel"] as Control).visible = bool(data.get("active", false))

	_update_selection_visuals()


func _update_selection_visuals() -> void:
	for ci in range(_cards.size()):
		var cd := _cards[ci] as Dictionary
		var sel := cd["select"] as Control
		if sel != null:
			sel.visible = (ci == _selected_idx and ci < _displayed_choices.size())
	var has_sel := (_selected_idx >= 0 and _selected_idx < _displayed_choices.size())
	if _confirm_btn != null:
		_confirm_btn.disabled = not has_sel
	if _confirm_ctrl != null:
		_confirm_ctrl.modulate = Color(1.0, 1.0, 1.0, 1.0 if has_sel else 0.48)


func _on_card_clicked(idx: int) -> void:
	if idx < 0 or idx >= _displayed_choices.size():
		return
	_selected_idx = idx
	_update_selection_visuals()
	AudioHub.play_sfx("audio_sounds_terminal_click", -5.0)


func _on_confirm_pressed() -> void:
	if _selected_idx < 0 or _selected_idx >= _displayed_choices.size():
		return
	var pid := str((_displayed_choices[_selected_idx] as Dictionary).get("id", ""))
	if pid.is_empty():
		return
	if perk_system != null:
		perk_system.pick_perk(pid)
	AudioHub.play_sfx("audio_sounds_perk_button_apply_ui", -2.0)
	perk_selected.emit(pid)
	close_modal()


func _on_reroll_pressed() -> void:
	if perk_system == null:
		return
	var res := perk_system.reroll_choices(WorldState.coins)
	if not bool(res.get("ok", false)):
		EventBus.toast_requested.emit("Недостаточно монет для обновления навыков!")
		return
	WorldState.coins = int(res["remaining_coins"])
	AudioHub.play_sfx("audio_sounds_reroll_animation_perk_ui", -2.0)
	_selected_idx = 0
	refresh_cards(res["choices"] as Array[Dictionary])
	reroll_requested.emit()


func close_modal() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	modal_closed.emit()


func get_displayed_card_count() -> int:
	return _displayed_choices.size()
