class_name DogAndVehicleViews
extends CanvasLayer

const KennelSys = preload("res://src/gameplay/DogKennelSystem.gd")
const VehicleSys = preload("res://src/gameplay/EndgameVehiclesSystem.gd")

signal panel_closed(panel_name: String)

var _active_panel: String = ""
var _kennel: KennelSys = null
var _vehicles: VehicleSys = null
var _active_inv: InventoryComp = null

var _breed_pick_a: String = ""
var _breed_pick_b: String = ""

var _dog_root: Control = null
var _dog_feed_lbl: Label = null
var _dog_feed_fill: ColorRect = null
var _dog_feed_btns_row: HBoxContainer = null
var _dog_bonus_box: VBoxContainer = null
var _dog_breed_lbl: Label = null
var _dog_breed_btn: Button = null
var _dog_list_box: VBoxContainer = null

var _veh_root: Control = null
var _veh_id: String = "atv"
var _veh_inv_grid: GridContainer = null
var _veh_title_lbl: Label = null
var _veh_icon_rect: TextureRect = null
var _veh_prog_lbl: Label = null
var _veh_prog_fill: ColorRect = null
var _veh_parts_box: VBoxContainer = null
var _veh_fuel_lbl: Label = null
var _veh_fuel_fill: ColorRect = null
var _veh_refuel_btn: Button = null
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
	UiSpriteHelper.apply_sprite(ic, icon_sprite)
	hdr.add_child(ic)
	var bg := PanelContainer.new()
	bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.90), Color(0.24, 0.66, 0.64, 0.80), 1, 0))
	hdr.add_child(bg)
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 12)
	mg.add_theme_constant_override("margin_right", 12)
	mg.add_theme_constant_override("margin_top", 5)
	mg.add_theme_constant_override("margin_bottom", 5)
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
	b.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.16, 0.18, 0.17, 0.72), Color(0.28, 0.30, 0.29, 0.55), 1, 2))
	b.add_theme_font_size_override("font_size", 13)
	b.add_theme_color_override("font_color", Color(0.94, 0.97, 0.95))
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	b.pressed.connect(cb)
	return b


# ==============================================================================
# PANEL A: DOG CRATE / KENNEL
# ==============================================================================
func _build_dog_kennel_panel() -> void:
	_dog_root = Control.new()
	_dog_root.name = "DogKennelDialog"
	_dog_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_dog_root.visible = false
	add_child(_dog_root)
	_dog_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	var left := VBoxContainer.new()
	left.anchor_left = 0.035
	left.anchor_right = 0.445
	left.anchor_top = 0.045
	left.anchor_bottom = 0.945
	left.add_theme_constant_override("separation", 10)
	_dog_root.add_child(left)
	left.add_child(_make_header("dog_enclosure", AssetRegistry.tr_i2("inventory_stack_view_buildingsite_dog_enclosure_name", "Вольер для собак")))

	# Feeder card
	var feed_card := PanelContainer.new()
	feed_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), Color(0.28, 0.44, 0.40, 0.85), 1, 2))
	left.add_child(feed_card)
	var fmg := MarginContainer.new()
	fmg.add_theme_constant_override("margin_left", 10); fmg.add_theme_constant_override("margin_right", 10)
	fmg.add_theme_constant_override("margin_top", 8); fmg.add_theme_constant_override("margin_bottom", 8)
	feed_card.add_child(fmg)
	var fvb := VBoxContainer.new()
	fvb.add_theme_constant_override("separation", 6)
	fmg.add_child(fvb)

	_dog_feed_lbl = Label.new()
	_dog_feed_lbl.add_theme_font_size_override("font_size", 15)
	_dog_feed_lbl.add_theme_color_override("font_color", Color.WHITE)
	fvb.add_child(_dog_feed_lbl)

	var fbg := ColorRect.new()
	fbg.custom_minimum_size = Vector2(0, 12)
	fbg.color = Color(0.07, 0.09, 0.08, 0.95)
	fvb.add_child(fbg)
	_dog_feed_fill = ColorRect.new()
	_dog_feed_fill.anchor_left = 0.0; _dog_feed_fill.anchor_top = 0.0; _dog_feed_fill.anchor_bottom = 1.0
	_dog_feed_fill.anchor_right = 0.0
	_dog_feed_fill.color = Color(0.32, 0.84, 0.52, 1.0)
	fbg.add_child(_dog_feed_fill)

	_dog_feed_btns_row = HBoxContainer.new()
	_dog_feed_btns_row.add_theme_constant_override("separation", 6)
	fvb.add_child(_dog_feed_btns_row)

	# Breeding bench card
	var breed_card := PanelContainer.new()
	breed_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), Color(0.32, 0.46, 0.42, 0.85), 1, 2))
	left.add_child(breed_card)
	var bmg := MarginContainer.new()
	bmg.add_theme_constant_override("margin_left", 10); bmg.add_theme_constant_override("margin_right", 10)
	bmg.add_theme_constant_override("margin_top", 8); bmg.add_theme_constant_override("margin_bottom", 8)
	breed_card.add_child(bmg)
	var bvb := VBoxContainer.new()
	bvb.add_theme_constant_override("separation", 6)
	bmg.add_child(bvb)

	var btitle := Label.new()
	btitle.text = "СКРЕЩИВАНИЕ (САМЕЦ ♂ + САМКА ♀)"
	btitle.add_theme_font_size_override("font_size", 14)
	btitle.add_theme_color_override("font_color", Color(0.68, 0.94, 0.86))
	bvb.add_child(btitle)

	_dog_breed_lbl = Label.new()
	_dog_breed_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD
	_dog_breed_lbl.add_theme_font_size_override("font_size", 13)
	_dog_breed_lbl.add_theme_color_override("font_color", Color(0.86, 0.90, 0.88))
	bvb.add_child(_dog_breed_lbl)

	var brow := HBoxContainer.new()
	brow.add_theme_constant_override("separation", 8)
	bvb.add_child(brow)
	_dog_breed_btn = _make_btn("СКРЕСТИТЬ", Vector2(150, 36), true, _on_breed_pressed, false)
	brow.add_child(_dog_breed_btn)
	brow.add_child(_make_btn("СБРОС ВЫБОРА", Vector2(126, 36), false, func() -> void:
		_breed_pick_a = ""
		_breed_pick_b = ""
		_refresh_dog_kennel()
	))

	# Total Active Trait Bonuses card
	var bonus_card := PanelContainer.new()
	bonus_card.size_flags_vertical = Control.SIZE_EXPAND_FILL
	bonus_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.13, 0.92), Color(0.26, 0.44, 0.42, 0.85), 1, 2))
	left.add_child(bonus_card)
	var tmg := MarginContainer.new()
	tmg.add_theme_constant_override("margin_left", 10); tmg.add_theme_constant_override("margin_right", 10)
	tmg.add_theme_constant_override("margin_top", 8); tmg.add_theme_constant_override("margin_bottom", 8)
	bonus_card.add_child(tmg)
	_dog_bonus_box = VBoxContainer.new()
	_dog_bonus_box.add_theme_constant_override("separation", 5)
	tmg.add_child(_dog_bonus_box)

	# Right column: Puppies & Adult Dogs list
	var right := VBoxContainer.new()
	right.anchor_left = 0.465
	right.anchor_right = 0.91
	right.anchor_top = 0.045
	right.anchor_bottom = 0.945
	right.add_theme_constant_override("separation", 8)
	_dog_root.add_child(right)
	right.add_child(_make_header("Icon_Puppy", "Собаки и щенки в вольере"))

	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	right.add_child(scroll)
	_dog_list_box = VBoxContainer.new()
	_dog_list_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_dog_list_box.add_theme_constant_override("separation", 6)
	scroll.add_child(_dog_list_box)

	_dog_root.add_child(LootDialogView.make_close_strip(close_all))


func open_dog_kennel(kennel: KennelSys, inv: InventoryComp) -> void:
	_kennel = kennel
	_active_inv = inv
	_breed_pick_a = ""
	_breed_pick_b = ""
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
	_dog_feed_lbl.text = "КОРМУШКА: %s  (%s / %d ч)" % [
		"СЫТЫ — БОНУСЫ АКТИВНЫ" if fed else "ПУСТО — БОНУСЫ ВЫКЛ.",
		_kennel.get_food_time_str(),
		int(KennelSys.MAX_FEEDER_HOURS),
	]
	_dog_feed_lbl.add_theme_color_override("font_color", Color(0.48, 0.95, 0.68) if fed else Color(0.95, 0.45, 0.36))
	_dog_feed_fill.anchor_right = clampf(_kennel.get_food_hours() / KennelSys.MAX_FEEDER_HOURS, 0.0, 1.0)
	_dog_feed_fill.color = Color(0.32, 0.84, 0.52) if fed else Color(0.65, 0.25, 0.22)

	for ch in _dog_feed_btns_row.get_children():
		ch.queue_free()
	for fid_v in ["raw_meat", "raw_turkey", "dry_food"]:
		var fid: String = str(fid_v)
		var cnt := _active_inv.count_item(fid) if _active_inv != null else 0
		var short_lbl := "Мясо" if fid == "raw_meat" else ("Индейка" if fid == "raw_turkey" else "Сух.корм")
		var fid_cap: String = fid
		_dog_feed_btns_row.add_child(_make_btn("%s (%d)" % [short_lbl, cnt], Vector2(110, 34), cnt > 0, func() -> void:
			var fres := _kennel.feed_from_inventory(fid_cap, _active_inv, 1)
			if not bool(fres["ok"]):
				EventBus.toast_requested.emit(str(fres.get("reason", "")))
			_refresh_dog_kennel()
		, cnt > 0))

	# Breeding status
	var da := _kennel.get_dog(_breed_pick_a) if not _breed_pick_a.is_empty() else {}
	var db := _kennel.get_dog(_breed_pick_b) if not _breed_pick_b.is_empty() else {}
	if da.is_empty() and db.is_empty():
		_dog_breed_lbl.text = "Выберите взрослого самца и самку одного ранга справа."
		_dog_breed_btn.disabled = true
	else:
		var chk := _kennel.can_breed(_breed_pick_a, _breed_pick_b)
		var na := str(da.get("name", "—"))
		var nb := str(db.get("name", "—"))
		if bool(chk["ok"]):
			_dog_breed_lbl.text = "Пара: %s + %s (шанс повышения ранга: %d%%)" % [na, nb, int(round(float(chk["rank_up_chance"]) * 100.0))]
			_dog_breed_btn.disabled = false
		else:
			_dog_breed_lbl.text = "Выбрано: %s / %s — %s" % [na, nb, str(chk["reason"])]
			_dog_breed_btn.disabled = true

	# Active Trait Bonuses summary
	for ch in _dog_bonus_box.get_children():
		ch.queue_free()
	var b := _kennel.get_active_trait_bonuses()
	var b_hdr := Label.new()
	b_hdr.text = "АКТИВНЫЕ БОНУСЫ ВОЛЬЕРА (%d/%d слотов)" % [_kennel.active_slot_ids.size(), KennelSys.MAX_ACTIVE_SLOTS]
	b_hdr.add_theme_font_size_override("font_size", 14)
	b_hdr.add_theme_color_override("font_color", Color(0.68, 0.94, 0.86))
	_dog_bonus_box.add_child(b_hdr)

	var lines := [
		"Острый нюх (редкий лут): +%d%%" % int(round(float(b["bloodhound_bonus"]) * 100.0)),
		"Вожак (урон атак): +%d%%" % int(round(float(b["damage_bonus"]) * 100.0)),
		"Запасливый / Смышлёный (опыт): +%d%%" % int(round(float(b["xp_bonus"]) * 100.0)),
		"Охотник (редкие животные): +%d%%" % int(round(float(b["hunter_bonus"]) * 100.0)),
		"Бережливый (прочность/монеты): +%d%%" % int(round(float(b["careful_bonus"]) * 100.0)),
		"Верный друг (3D компаньон): %s" % ("В СТРОЮ" if bool(b["equipped_companion"]) else ("ДОСТУПЕН" if bool(b["true_friend"]) else "НЕТ")),
	]
	for line in lines:
		var l := Label.new()
		l.text = line
		l.add_theme_font_size_override("font_size", 13)
		l.add_theme_color_override("font_color", Color(0.90, 0.94, 0.92) if fed else Color(0.60, 0.64, 0.62))
		_dog_bonus_box.add_child(l)

	# Dogs list
	for ch in _dog_list_box.get_children():
		ch.queue_free()
	var all_dogs := _kennel.get_all_dogs()
	if all_dogs.is_empty():
		var empty := Label.new()
		empty.text = "В вольере пока нет собак. Найдите щенков на локациях."
		empty.add_theme_font_size_override("font_size", 14)
		empty.add_theme_color_override("font_color", Color(0.70, 0.74, 0.72))
		_dog_list_box.add_child(empty)
		return

	for d in all_dogs:
		_dog_list_box.add_child(_make_dog_card(d))


func _make_dog_card(d: Dictionary) -> PanelContainer:
	var did := str(d["id"])
	var adult := bool(d.get("is_adult", false))
	var rk := int(d.get("rank", 1))
	var br := str(d.get("breed", "shepherd"))
	var bdef := KennelSys.BREEDS.get(br, KennelSys.BREEDS["shepherd"]) as Dictionary
	var gsym := "♂" if str(d.get("gender", "male")) == "male" else "♀"
	var is_active := _kennel.active_slot_ids.has(did)
	var is_tf := _kennel.dog_has_trait(d, "true_friend")
	var is_comp := (_kennel.companion_dog_id == did)

	var pc := PanelContainer.new()
	var bd := Color(0.32, 0.88, 0.78, 0.95) if (is_active or is_comp) else Color(0.28, 0.34, 0.32, 0.85)
	pc.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), bd, 2 if is_comp else 1, 2))
	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 8); mg.add_theme_constant_override("margin_right", 8)
	mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
	pc.add_child(mg)
	var hb := HBoxContainer.new()
	hb.add_theme_constant_override("separation", 8)
	mg.add_child(hb)

	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(46, 46)
	UiSpriteHelper.apply_sprite(ic, str(bdef["adult_sprite"] if adult else bdef["puppy_sprite"]))
	hb.add_child(ic)

	var mid := VBoxContainer.new()
	mid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	mid.add_theme_constant_override("separation", 2)
	hb.add_child(mid)

	var tl := Label.new()
	tl.text = "%s %s  •  %s  •  Ранг %s%s" % [
		str(d.get("name", did)), gsym, str(bdef["name"]),
		str(KennelSys.RANK_ROMAN.get(rk, "I")),
		"" if adult else (" (Щенок %d%%)" % int(round(_kennel.get_puppy_growth_ratio(d) * 100.0))),
	]
	tl.add_theme_font_size_override("font_size", 14)
	tl.add_theme_color_override("font_color", Color.WHITE)
	mid.add_child(tl)

	var sl := Label.new()
	sl.text = _kennel.format_dog_traits(d)
	sl.autowrap_mode = TextServer.AUTOWRAP_WORD
	sl.add_theme_font_size_override("font_size", 12)
	sl.add_theme_color_override("font_color", Color(0.72, 0.92, 0.82))
	mid.add_child(sl)

	if adult:
		var acts := HBoxContainer.new()
		acts.add_theme_constant_override("separation", 4)
		hb.add_child(acts)
		acts.add_child(_make_btn("СНЯТЬ" if is_active else "АКТИВ", Vector2(72, 34), not is_active, func() -> void:
			var r := _kennel.set_dog_active(did, not is_active)
			if not bool(r["ok"]):
				EventBus.toast_requested.emit(str(r["reason"]))
			_refresh_dog_kennel()
		))
		if is_tf:
			acts.add_child(_make_btn("В СТРОЮ" if is_comp else "С СОБОЙ", Vector2(80, 34), not is_comp, func() -> void:
				_kennel.set_true_friend_companion("" if is_comp else did)
				_refresh_dog_kennel()
			))
		var picked := (did == _breed_pick_a or did == _breed_pick_b)
		acts.add_child(_make_btn("ПАРА✓" if picked else "ПАРА", Vector2(64, 34), picked, func() -> void:
			if _breed_pick_a == did:
				_breed_pick_a = ""
			elif _breed_pick_b == did:
				_breed_pick_b = ""
			elif _breed_pick_a.is_empty():
				_breed_pick_a = did
			else:
				_breed_pick_b = did
			_refresh_dog_kennel()
		))
	return pc


# ==============================================================================
# PANEL B & C: ATV AND MOTORBOAT ASSEMBLY & REFUEL
# ==============================================================================
func _build_vehicle_panel() -> void:
	_veh_root = Control.new()
	_veh_root.name = "EndgameVehicleDialog"
	_veh_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_veh_root.visible = false
	add_child(_veh_root)
	_veh_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	# Left: Inventory
	var left := VBoxContainer.new()
	left.anchor_left = 0.035; left.anchor_right = 0.43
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

	# Right: Vehicle assembly & refuel
	var right := VBoxContainer.new()
	right.anchor_left = 0.455; right.anchor_right = 0.91
	right.anchor_top = 0.045; right.anchor_bottom = 0.945
	right.add_theme_constant_override("separation", 10)
	_veh_root.add_child(right)

	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	right.add_child(hdr)
	_veh_icon_rect = TextureRect.new()
	_veh_icon_rect.custom_minimum_size = Vector2(36, 36)
	hdr.add_child(_veh_icon_rect)
	var hbg := PanelContainer.new()
	hbg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	hbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.36, 0.35, 0.90), Color(0.24, 0.66, 0.64, 0.80), 1, 0))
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

	_veh_prog_lbl = Label.new()
	_veh_prog_lbl.add_theme_font_size_override("font_size", 14)
	_veh_prog_lbl.add_theme_color_override("font_color", Color(0.74, 0.94, 0.86))
	right.add_child(_veh_prog_lbl)
	var pbg := ColorRect.new()
	pbg.custom_minimum_size = Vector2(0, 12)
	pbg.color = Color(0.07, 0.09, 0.08, 0.95)
	right.add_child(pbg)
	_veh_prog_fill = ColorRect.new()
	_veh_prog_fill.anchor_left = 0.0; _veh_prog_fill.anchor_top = 0.0; _veh_prog_fill.anchor_bottom = 1.0
	_veh_prog_fill.anchor_right = 0.0
	_veh_prog_fill.color = Color(0.24, 0.86, 0.78)
	pbg.add_child(_veh_prog_fill)

	var pscroll := ScrollContainer.new()
	pscroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	pscroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	right.add_child(pscroll)
	_veh_parts_box = VBoxContainer.new()
	_veh_parts_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_veh_parts_box.add_theme_constant_override("separation", 6)
	pscroll.add_child(_veh_parts_box)

	# Fuel panel
	var fuel_card := PanelContainer.new()
	fuel_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.92), Color(0.32, 0.48, 0.44, 0.85), 1, 2))
	right.add_child(fuel_card)
	var fmg := MarginContainer.new()
	fmg.add_theme_constant_override("margin_left", 10); fmg.add_theme_constant_override("margin_right", 10)
	fmg.add_theme_constant_override("margin_top", 8); fmg.add_theme_constant_override("margin_bottom", 8)
	fuel_card.add_child(fmg)
	var fhb := HBoxContainer.new()
	fhb.add_theme_constant_override("separation", 10)
	fmg.add_child(fhb)
	var fvb := VBoxContainer.new()
	fvb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	fvb.add_theme_constant_override("separation", 5)
	fhb.add_child(fvb)
	_veh_fuel_lbl = Label.new()
	_veh_fuel_lbl.add_theme_font_size_override("font_size", 14)
	_veh_fuel_lbl.add_theme_color_override("font_color", Color.WHITE)
	fvb.add_child(_veh_fuel_lbl)
	var flbg := ColorRect.new()
	flbg.custom_minimum_size = Vector2(0, 12)
	flbg.color = Color(0.07, 0.09, 0.08, 0.95)
	fvb.add_child(flbg)
	_veh_fuel_fill = ColorRect.new()
	_veh_fuel_fill.anchor_left = 0.0; _veh_fuel_fill.anchor_top = 0.0; _veh_fuel_fill.anchor_bottom = 1.0
	_veh_fuel_fill.anchor_right = 0.0
	_veh_fuel_fill.color = Color(0.94, 0.68, 0.20)
	flbg.add_child(_veh_fuel_fill)
	_veh_refuel_btn = _make_btn("ЗАПРАВИТЬ (+25)", Vector2(150, 40), true, func() -> void:
		if _vehicles != null:
			var r := _vehicles.refuel_vehicle(_veh_id, _active_inv)
			if not bool(r["ok"]):
				EventBus.toast_requested.emit(str(r.get("reason", "")))
			_refresh_vehicle_ui()
	)
	fhb.add_child(_veh_refuel_btn)

	_veh_unlocks_lbl = Label.new()
	_veh_unlocks_lbl.add_theme_font_size_override("font_size", 13)
	_veh_unlocks_lbl.add_theme_color_override("font_color", Color(0.72, 0.92, 0.80))
	right.add_child(_veh_unlocks_lbl)

	_veh_root.add_child(LootDialogView.make_close_strip(close_all))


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
	UiSpriteHelper.apply_sprite(_veh_icon_rect, "buildingsite_atv" if is_atv else "buildingsite_speedboat")
	_veh_title_lbl.text = "ВЕЗДЕХОД (СБОРКА И ЗАПРАВКА)" if is_atv else "КАТЕР (СБОРКА И ЗАПРАВКА)"

	for ch in _veh_inv_grid.get_children():
		ch.queue_free()
	if _active_inv != null:
		for i in range(_active_inv.get_capacity()):
			_veh_inv_grid.add_child(UiSpriteHelper.make_item_slot_visual(_active_inv.get_slot(i), Vector2(66, 66), false))

	var prog := _vehicles.get_assembly_progress(_veh_id)
	var built := bool(prog["is_built"])
	_veh_prog_lbl.text = "СТАТУС: СОБРАН И ГОТОВ К ВЫЕЗДУ" if built else "СБОРКА: %d / %d деталей (%d%%)" % [
		int(prog["installed_total"]), int(prog["required_total"]), int(round(float(prog["fraction"]) * 100.0)),
	]
	_veh_prog_fill.anchor_right = float(prog["fraction"])

	for ch in _veh_parts_box.get_children():
		ch.queue_free()
	var req := _vehicles.get_required_parts(_veh_id)
	var cur := _vehicles.get_installed_parts(_veh_id)
	for iid_v in req.keys():
		var iid := str(iid_v)
		var need := int(req[iid])
		var inst := int(cur.get(iid, 0))
		var have := _active_inv.count_item(iid) if _active_inv != null else 0
		var idef := ConfigDB.get_item(iid)
		var nm := str(idef.get("name", iid))
		var row := PanelContainer.new()
		row.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.12, 0.15, 0.14, 0.90), Color(0.28, 0.36, 0.34, 0.85), 1, 2))
		var rmg := MarginContainer.new()
		rmg.add_theme_constant_override("margin_left", 8); rmg.add_theme_constant_override("margin_right", 8)
		rmg.add_theme_constant_override("margin_top", 5); rmg.add_theme_constant_override("margin_bottom", 5)
		row.add_child(rmg)
		var hb := HBoxContainer.new()
		hb.add_theme_constant_override("separation", 8)
		rmg.add_child(hb)
		hb.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": iid, "count": need, "durability": 0}, Vector2(46, 46), inst >= need))
		var mid := VBoxContainer.new()
		mid.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		mid.alignment = BoxContainer.ALIGNMENT_CENTER
		hb.add_child(mid)
		var nl := Label.new()
		nl.text = "%s (%d / %d)" % [nm, inst, need]
		nl.add_theme_font_size_override("font_size", 14)
		nl.add_theme_color_override("font_color", Color(0.48, 0.95, 0.68) if inst >= need else Color.WHITE)
		mid.add_child(nl)
		var hl := Label.new()
		hl.text = "В инвентаре: %d" % have
		hl.add_theme_font_size_override("font_size", 12)
		hl.add_theme_color_override("font_color", Color(0.74, 0.80, 0.78))
		mid.add_child(hl)
		var can_put := (not built) and inst < need and have > 0
		var iid_cap := iid
		hb.add_child(_make_btn("ГОТОВО" if inst >= need else "УСТАНОВИТЬ", Vector2(114, 36), can_put, func() -> void:
			_vehicles.install_part(_veh_id, iid_cap, _active_inv, 1)
			_refresh_vehicle_ui()
		, can_put))
		_veh_parts_box.add_child(row)

	var fuel := _vehicles.get_fuel(_veh_id)
	var max_f := _vehicles.get_max_fuel(_veh_id)
	var gas_cnt := _active_inv.count_item("gasoline") if _active_inv != null else 0
	_veh_fuel_lbl.text = "ТОПЛИВО: %d / %d  (Бензин в рюкзаке: %d)" % [int(fuel), int(max_f), gas_cnt]
	_veh_fuel_fill.anchor_right = clampf(fuel / maxf(1.0, max_f), 0.0, 1.0)
	_veh_refuel_btn.disabled = (gas_cnt <= 0 or fuel >= max_f - 0.01)

	var zone_names := "Болота, Ясеневая роща" if is_atv else "Песчаный карьер, Мёртвый остров"
	_veh_unlocks_lbl.text = ("Открытые локации: " if built else "Разблокирует локации: ") + zone_names
