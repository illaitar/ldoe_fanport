class_name ProgressionViews
extends CanvasLayer
## LDoE olive-slate progression dialogs:
##  (a) Путь выжившего (Survivor's Path 5-Act journal + Claim Reward)
##  (b) Поселение (Settlement buildings, Power/Water, Mercenary Expeditions & Daily Loot)
##  (c) Рейдеры (5-task checklist, Start Raid, Live Noise Meter HUD bar, Raiders Share)

signal panel_closed(panel_name: String)
signal reward_claimed(quest_id: String)
signal daily_loot_claimed(items: Array)
signal expedition_completed(result: Dictionary)
signal raid_start_requested()
signal share_submitted(result: Dictionary)

const PathSys = preload("res://src/gameplay/SurvivorsPathSystem.gd")
const SettSys = preload("res://src/gameplay/SettlementSystem.gd")
const RaidSys = preload("res://src/gameplay/RaidSystem.gd")

const BG_DARK := Color(0.08, 0.10, 0.09, 0.96)
const CARD_BG := Color(0.12, 0.15, 0.14, 0.94)
const CARD_BORDER := Color(0.28, 0.36, 0.34, 0.90)
const TEAL_HEADER := Color(0.11, 0.36, 0.35, 0.92)
const TEAL_BORDER := Color(0.26, 0.72, 0.68, 0.90)
const BTN_PRIMARY := Color(0.12, 0.42, 0.38, 0.96)
const BTN_WARN := Color(0.62, 0.24, 0.18, 0.95)
const BTN_GOLD := Color(0.56, 0.42, 0.12, 0.96)

var _active_panel: String = ""
var _path_sys: PathSys = null
var _settlement_sys: SettSys = null
var _raid_sys: RaidSys = null
var _active_inv: InventoryComp = null

# Survivor's Path UI refs
var _sp_root: Control = null
var _sp_act_tabs: HBoxContainer = null
var _sp_list: VBoxContainer = null
var _sp_tracker_lbl: Label = null
var _sp_selected_act: int = 1

# Settlement UI refs
var _st_root: Control = null
var _st_tab_bar: HBoxContainer = null
var _st_power_lbl: Label = null
var _st_water_lbl: Label = null
var _st_daily_lbl: Label = null
var _st_daily_btn: Button = null
var _st_content: VBoxContainer = null
var _st_mode: String = "buildings"  # "buildings" | "expeditions"
var _st_selected_region: String = "old_train_station"

# Raiders UI refs
var _rd_root: Control = null
var _rd_threat_box: HBoxContainer = null
var _rd_rep_lbl: Label = null
var _rd_revenge_lbl: Label = null
var _rd_task_list: VBoxContainer = null
var _rd_action_box: HBoxContainer = null
var _rd_share_box: VBoxContainer = null
var _rd_share_msg_lbl: Label = null
var _rd_share_val_lbl: Label = null
var _rd_share_inv_grid: GridContainer = null
var _rd_share_commit_btn: Button = null
var _rd_selected_offer: Dictionary = {}  # item_id -> count

# Live Noise Meter HUD Bar (non-blocking top-center overlay during Raid)
var _noise_hud: PanelContainer = null
var _noise_fill: ColorRect = null
var _noise_lbl: Label = null
var _noise_warn_lbl: Label = null


func _ready() -> void:
	name = "ProgressionViews"
	layer = 26
	_build_survivors_path_dialog()
	_build_settlement_dialog()
	_build_raiders_dialog()
	_build_noise_hud()


func is_any_open() -> bool:
	return not _active_panel.is_empty()


func get_active_panel() -> String:
	return _active_panel


func close_all() -> void:
	var prev := _active_panel
	_active_panel = ""
	if _sp_root != null: _sp_root.visible = false
	if _st_root != null: _st_root.visible = false
	if _rd_root != null: _rd_root.visible = false
	InputHub.set_gameplay_blocked(false)
	if not prev.is_empty():
		panel_closed.emit(prev)


func _open_panel(panel_name: String, ctrl: Control) -> void:
	if _sp_root != null: _sp_root.visible = false
	if _st_root != null: _st_root.visible = false
	if _rd_root != null: _rd_root.visible = false
	_active_panel = panel_name
	if ctrl != null:
		ctrl.visible = true
	InputHub.set_gameplay_blocked(true)


# ==============================================================================
# PUBLIC OPENERS
# ==============================================================================

func open_survivors_path(path_sys: PathSys, inv: InventoryComp) -> void:
	_path_sys = path_sys
	_active_inv = inv
	if _path_sys != null:
		_sp_selected_act = _path_sys.current_act
	_refresh_survivors_path()
	_open_panel("survivors_path", _sp_root)


func open_settlement(settlement_sys: SettSys, inv: InventoryComp, initial_mode: String = "buildings") -> void:
	_settlement_sys = settlement_sys
	_active_inv = inv
	_st_mode = initial_mode if initial_mode in ["buildings", "expeditions"] else "buildings"
	_refresh_settlement()
	_open_panel("settlement", _st_root)


func open_raiders(raid_sys: RaidSys, inv: InventoryComp) -> void:
	_raid_sys = raid_sys
	_active_inv = inv
	_rd_selected_offer.clear()
	_refresh_raiders()
	_open_panel("raiders", _rd_root)


func open_raiders_share(raid_sys: RaidSys, inv: InventoryComp) -> void:
	_raid_sys = raid_sys
	_active_inv = inv
	if _raid_sys != null:
		_raid_sys.raid_share_pending = true
	_rd_selected_offer.clear()
	_refresh_raiders()
	_open_panel("raiders_share", _rd_root)


func show_noise_hud(raid_sys: RaidSys) -> void:
	_raid_sys = raid_sys
	if _noise_hud != null:
		_noise_hud.visible = true
	if _raid_sys != null:
		update_noise_hud(_raid_sys.raid_noise, RaidSys.NOISE_MAX)


func hide_noise_hud() -> void:
	if _noise_hud != null:
		_noise_hud.visible = false


func update_noise_hud(noise: int, max_noise: int = 100) -> void:
	if _noise_hud == null:
		return
	var frac := clampf(float(noise) / float(maxi(1, max_noise)), 0.0, 1.0)
	_noise_fill.anchor_right = frac
	if noise >= 100:
		_noise_fill.color = Color(0.95, 0.14, 0.12, 1.0)
		_noise_warn_lbl.text = "ГРОМИЛА (THE BIG ONE) ПРИБЫЛ! БЕГИТЕ!"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(1.0, 0.30, 0.24))
	elif noise >= 75:
		_noise_fill.color = Color(0.96, 0.42, 0.14, 1.0)
		_noise_warn_lbl.text = "КРИТИЧЕСКИЙ ШУМ (Волна 3 — скоро Громила!)"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(1.0, 0.65, 0.28))
	elif noise >= 50:
		_noise_fill.color = Color(0.94, 0.72, 0.18, 1.0)
		_noise_warn_lbl.text = "Громко (Волна 2: Токсичные толстяки)"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(0.98, 0.84, 0.34))
	elif noise >= 25:
		_noise_fill.color = Color(0.62, 0.84, 0.24, 1.0)
		_noise_warn_lbl.text = "Замечены (Волна 1: Быстрые кусаки)"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(0.76, 0.94, 0.42))
	else:
		_noise_fill.color = Color(0.24, 0.80, 0.56, 1.0)
		_noise_warn_lbl.text = "Тихо (пороги волн: 25 / 50 / 75 / 100)"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(0.74, 0.88, 0.82))
	_noise_lbl.text = "ШУМ РЕЙДА: %d / %d" % [noise, max_noise]


# ==============================================================================
# SHARED WIDGET FACTORIES
# ==============================================================================

func _make_modal_shell(w: float, h: float, icon_sprite: String, title_text: String) -> Dictionary:
	var backdrop := ColorRect.new()
	backdrop.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	backdrop.color = Color(0.02, 0.03, 0.03, 0.68)
	backdrop.visible = false
	add_child(backdrop)

	var frame := PanelContainer.new()
	frame.anchor_left = 0.5; frame.anchor_right = 0.5
	frame.anchor_top = 0.5; frame.anchor_bottom = 0.5
	frame.offset_left = -w * 0.5; frame.offset_right = w * 0.5
	frame.offset_top = -h * 0.5; frame.offset_bottom = h * 0.5
	frame.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(BG_DARK, TEAL_BORDER, 2, 6))
	backdrop.add_child(frame)

	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 14)
	mg.add_theme_constant_override("margin_right", 14)
	mg.add_theme_constant_override("margin_top", 12)
	mg.add_theme_constant_override("margin_bottom", 12)
	frame.add_child(mg)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 10)
	mg.add_child(vbox)

	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	vbox.add_child(hdr)

	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(32, 32)
	UiSpriteHelper.apply_sprite(ic, icon_sprite)
	hdr.add_child(ic)

	var title_bg := PanelContainer.new()
	title_bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	title_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(TEAL_HEADER, TEAL_BORDER, 1, 2))
	hdr.add_child(title_bg)

	var tmg := MarginContainer.new()
	tmg.add_theme_constant_override("margin_left", 12); tmg.add_theme_constant_override("margin_right", 12)
	tmg.add_theme_constant_override("margin_top", 5); tmg.add_theme_constant_override("margin_bottom", 5)
	title_bg.add_child(tmg)

	var lbl := _make_label(title_text.to_upper(), 21, Color(0.95, 0.98, 0.96), true)
	tmg.add_child(lbl)

	var close_btn := _make_btn("X", Vector2(40, 36), false, close_all)
	hdr.add_child(close_btn)

	return {"backdrop": backdrop, "vbox": vbox}


func _make_label(txt: String, fsize: int = 15, col: Color = Color(0.90, 0.94, 0.92), bold: bool = false) -> Label:
	var l := Label.new()
	l.text = txt
	l.add_theme_font_size_override("font_size", fsize)
	l.add_theme_color_override("font_color", col)
	var f := UiSpriteHelper.font_bold() if bold else UiSpriteHelper.font_regular()
	if f != null:
		l.add_theme_font_override("font", f)
	return l


func _make_btn(txt: String, sz: Vector2, primary: bool, cb: Callable, enabled: bool = true, bg_override: Color = Color(0, 0, 0, 0)) -> Button:
	var b := Button.new()
	b.text = txt
	b.custom_minimum_size = sz
	b.disabled = not enabled
	var bg := bg_override if bg_override.a > 0.01 else (BTN_PRIMARY if primary else Color(0.18, 0.22, 0.21, 0.94))
	var bd := TEAL_BORDER if primary else CARD_BORDER
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, 2 if primary else 1, 3))
	b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.12), bd.lightened(0.12), 2 if primary else 1, 3))
	b.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.14, 0.16, 0.15, 0.70), Color(0.26, 0.28, 0.27, 0.55), 1, 3))
	b.add_theme_font_size_override("font_size", 15)
	b.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	if cb.is_valid():
		b.pressed.connect(cb)
	return b


func _clear_children(node: Node) -> void:
	for c in node.get_children():
		c.queue_free()


# ==============================================================================
# (A) SURVIVOR'S PATH DIALOG (5 ACTS, 25 QUESTS)
# ==============================================================================

func _build_survivors_path_dialog() -> void:
	var sh := _make_modal_shell(940.0, 610.0, "Icon_Global_Quest_Marker", "Путь выжившего")
	_sp_root = sh["backdrop"] as Control
	var vb := sh["vbox"] as VBoxContainer

	_sp_tracker_lbl = _make_label("", 15, Color(0.42, 0.94, 0.78), true)
	vb.add_child(_sp_tracker_lbl)

	_sp_act_tabs = HBoxContainer.new()
	_sp_act_tabs.add_theme_constant_override("separation", 6)
	vb.add_child(_sp_act_tabs)

	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	vb.add_child(scroll)

	_sp_list = VBoxContainer.new()
	_sp_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_sp_list.add_theme_constant_override("separation", 8)
	scroll.add_child(_sp_list)


func _refresh_survivors_path() -> void:
	if _path_sys == null:
		return
	_sp_tracker_lbl.text = "Текущая цель: %s  |  Выполнено: %d / %d" % [
		_path_sys.get_active_tracker_text(),
		_path_sys.get_total_claimed_count(),
		PathSys.QUEST_CATALOG.size(),
	]

	_clear_children(_sp_act_tabs)
	for act_d in PathSys.ACTS:
		var a := int(act_d["act"])
		var sm := _path_sys.get_act_summary(a)
		var is_sel := (a == _sp_selected_act)
		var label := "Акт %d (%d/%d)" % [a, int(sm["claimed"]), int(sm["total"])]
		var btn := _make_btn(label, Vector2(168, 34), is_sel, func() -> void:
			_sp_selected_act = a
			_refresh_survivors_path()
		)
		_sp_act_tabs.add_child(btn)

	_clear_children(_sp_list)
	var act_meta := PathSys.ACTS[_sp_selected_act - 1] as Dictionary
	var head_lbl := _make_label("%s — %s" % [str(act_meta["title"]), str(act_meta["subtitle"])], 16, Color(0.84, 0.92, 0.88), true)
	_sp_list.add_child(head_lbl)

	for q in _path_sys.get_quests_for_act(_sp_selected_act):
		var qid := str(q["id"])
		var st := int(q["state"])
		var card := PanelContainer.new()
		var border := Color(0.28, 0.88, 0.62) if st == PathSys.QuestState.COMPLETED else (TEAL_BORDER if st == PathSys.QuestState.ACTIVE else CARD_BORDER)
		card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, border, 2 if st in [PathSys.QuestState.ACTIVE, PathSys.QuestState.COMPLETED] else 1, 4))
		_sp_list.add_child(card)

		var mg := MarginContainer.new()
		mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
		mg.add_theme_constant_override("margin_top", 8); mg.add_theme_constant_override("margin_bottom", 8)
		card.add_child(mg)

		var row := HBoxContainer.new()
		row.add_theme_constant_override("separation", 12)
		mg.add_child(row)

		var info := VBoxContainer.new()
		info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		info.add_theme_constant_override("separation", 4)
		row.add_child(info)

		var st_tag := "[ЗАКРЫТО]"
		var st_col := Color(0.55, 0.60, 0.58)
		if st == PathSys.QuestState.ACTIVE:
			st_tag = "[АКТИВНО %d/%d]" % [int(q["current"]), int(q["required"])]
			st_col = Color(0.98, 0.84, 0.34)
		elif st == PathSys.QuestState.COMPLETED:
			st_tag = "[ГОТОВО]"
			st_col = Color(0.32, 0.96, 0.52)
		elif st == PathSys.QuestState.CLAIMED:
			st_tag = "[ПОЛУЧЕНО]"
			st_col = Color(0.46, 0.78, 0.74)

		info.add_child(_make_label("#%d  %s   %s" % [int(q["order"]), str(q["title"]), st_tag], 16, st_col, true))
		info.add_child(_make_label(str(q["description"]), 13, Color(0.80, 0.85, 0.83), false))

		var rew := q["reward"] as Dictionary
		var rew_row := HBoxContainer.new()
		rew_row.add_theme_constant_override("separation", 6)
		info.add_child(rew_row)
		for it_v in (rew.get("items", []) as Array):
			var it := it_v as Dictionary
			rew_row.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": str(it["item_id"]), "count": int(it["count"]), "durability": 0}, Vector2(44, 44)))
		rew_row.add_child(_make_label("+%d XP  +%d BP" % [int(rew.get("xp", 0)), int(rew.get("bp", 0))], 14, Color(0.96, 0.84, 0.40), true))

		if st == PathSys.QuestState.COMPLETED:
			var claim_btn := _make_btn("Забрать", Vector2(120, 42), true, func() -> void:
				if _path_sys.claim_reward(qid, _active_inv):
					reward_claimed.emit(qid)
					_sp_selected_act = _path_sys.current_act
					_refresh_survivors_path()
			, true, Color(0.14, 0.54, 0.28, 0.96))
			row.add_child(claim_btn)
		elif st == PathSys.QuestState.CLAIMED:
			var chk := TextureRect.new()
			chk.custom_minimum_size = Vector2(32, 32)
			UiSpriteHelper.apply_sprite(chk, "Icon_Check")
			row.add_child(chk)


# ==============================================================================
# (B) SETTLEMENT DIALOG (BUILDINGS, POWER/WATER, EXPEDITIONS, DAILY LOOT)
# ==============================================================================

func _build_settlement_dialog() -> void:
	var sh := _make_modal_shell(960.0, 620.0, "Icon_BoxSettler", "Поселение и Экспедиции")
	_st_root = sh["backdrop"] as Control
	var vb := sh["vbox"] as VBoxContainer

	# Top utility + Daily Loot bar
	var top_bar := PanelContainer.new()
	top_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, CARD_BORDER, 1, 4))
	vb.add_child(top_bar)
	var tmg := MarginContainer.new()
	tmg.add_theme_constant_override("margin_left", 10); tmg.add_theme_constant_override("margin_right", 10)
	tmg.add_theme_constant_override("margin_top", 6); tmg.add_theme_constant_override("margin_bottom", 6)
	top_bar.add_child(tmg)
	var thb := HBoxContainer.new()
	thb.add_theme_constant_override("separation", 14)
	tmg.add_child(thb)

	var p_ic := TextureRect.new(); p_ic.custom_minimum_size = Vector2(24, 24)
	UiSpriteHelper.apply_sprite(p_ic, "Icon_Power")
	thb.add_child(p_ic)
	_st_power_lbl = _make_label("Энергия: 0/0", 15, Color(0.98, 0.86, 0.32), true)
	thb.add_child(_st_power_lbl)

	var w_ic := TextureRect.new(); w_ic.custom_minimum_size = Vector2(24, 24)
	UiSpriteHelper.apply_sprite(w_ic, "Icon_Water")
	thb.add_child(w_ic)
	_st_water_lbl = _make_label("Вода: 0/0", 15, Color(0.38, 0.82, 0.98), true)
	thb.add_child(_st_water_lbl)

	var spacer := Control.new()
	spacer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	thb.add_child(spacer)

	_st_daily_lbl = _make_label("Ежедневный лут", 14, Color(0.84, 0.90, 0.86), false)
	thb.add_child(_st_daily_lbl)
	_st_daily_btn = _make_btn("Собрать лут", Vector2(142, 34), true, _on_claim_daily_loot, true, BTN_GOLD)
	thb.add_child(_st_daily_btn)

	_st_tab_bar = HBoxContainer.new()
	_st_tab_bar.add_theme_constant_override("separation", 8)
	vb.add_child(_st_tab_bar)

	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	vb.add_child(scroll)

	_st_content = VBoxContainer.new()
	_st_content.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_st_content.add_theme_constant_override("separation", 8)
	scroll.add_child(_st_content)


func _on_claim_daily_loot() -> void:
	if _settlement_sys == null:
		return
	var got := _settlement_sys.claim_daily_loot(_active_inv)
	if not got.is_empty():
		daily_loot_claimed.emit(got)
	_refresh_settlement()


func _refresh_settlement() -> void:
	if _settlement_sys == null:
		return
	var util := _settlement_sys.get_utility_balance()
	_st_power_lbl.text = "Энергия: %d / %d Вт" % [int(util["power_demand"]), int(util["power_supply"])]
	_st_power_lbl.add_theme_color_override("font_color", Color(0.98, 0.86, 0.32) if bool(util["is_powered"]) else Color(0.98, 0.32, 0.28))
	_st_water_lbl.text = "Вода: %d / %d Л" % [int(util["water_demand"]), int(util["water_supply"])]
	_st_water_lbl.add_theme_color_override("font_color", Color(0.38, 0.82, 0.98) if bool(util["is_watered"]) else Color(0.98, 0.32, 0.28))

	var can_daily := _settlement_sys.can_claim_daily_loot()
	_st_daily_lbl.text = _settlement_sys.format_daily_timer()
	_st_daily_btn.disabled = not can_daily

	_clear_children(_st_tab_bar)
	_st_tab_bar.add_child(_make_btn("Постройки Поселения (6)", Vector2(220, 34), _st_mode == "buildings", func() -> void:
		_st_mode = "buildings"
		_refresh_settlement()
	))
	_st_tab_bar.add_child(_make_btn("Экспедиции и Наёмники (%d жетонов)" % _settlement_sys.merc_tokens, Vector2(290, 34), _st_mode == "expeditions", func() -> void:
		_st_mode = "expeditions"
		_refresh_settlement()
	))

	_clear_children(_st_content)
	if _st_mode == "buildings":
		_populate_settlement_buildings()
	else:
		_populate_settlement_expeditions()


func _populate_settlement_buildings() -> void:
	for bid in SettSys.BUILDING_ORDER:
		var bdef := SettSys.BUILDINGS[bid] as Dictionary
		var lv := _settlement_sys.get_building_level(bid)
		var card := PanelContainer.new()
		card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, CARD_BORDER, 1, 4))
		_st_content.add_child(card)
		var mg := MarginContainer.new()
		mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
		mg.add_theme_constant_override("margin_top", 8); mg.add_theme_constant_override("margin_bottom", 8)
		card.add_child(mg)
		var row := HBoxContainer.new()
		row.add_theme_constant_override("separation", 10)
		mg.add_child(row)

		var info := VBoxContainer.new()
		info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		info.add_theme_constant_override("separation", 3)
		row.add_child(info)
		info.add_child(_make_label("%s — Ур.%d / %d" % [str(bdef["name"]), lv, SettSys.MAX_BUILDING_LEVEL], 16, Color(0.94, 0.97, 0.95), true))
		info.add_child(_make_label(str(bdef["role"]), 13, Color(0.76, 0.82, 0.80), false))

		var chk := _settlement_sys.can_upgrade_building(bid, _active_inv)
		if lv < SettSys.MAX_BUILDING_LEVEL:
			var cost_parts: Array[String] = []
			for c in _settlement_sys.get_upgrade_cost(bid):
				var iname := str(ConfigDB.get_item(str(c["item_id"])).get("name", str(c["item_id"])))
				cost_parts.append("%s ×%d" % [iname, int(c["count"])])
			info.add_child(_make_label("Улучшение до Ур.%d: %s" % [lv + 1, ", ".join(cost_parts)], 13, Color(0.94, 0.84, 0.44), false))
			if not bool(chk["ok"]):
				info.add_child(_make_label(str(chk["reason"]), 12, Color(0.96, 0.42, 0.36), false))
			var up_btn := _make_btn("Улучшить", Vector2(124, 38), bool(chk["ok"]), func() -> void:
				_settlement_sys.upgrade_building(bid, _active_inv)
				_refresh_settlement()
			, bool(chk["ok"]))
			row.add_child(up_btn)
		else:
			row.add_child(_make_label("МАКС. УРОВЕНЬ", 14, Color(0.34, 0.92, 0.62), true))


func _populate_settlement_expeditions() -> void:
	# Region tabs (3 regions x 40 stages)
	var reg_bar := HBoxContainer.new()
	reg_bar.add_theme_constant_override("separation", 8)
	_st_content.add_child(reg_bar)
	for rid in SettSys.REGION_ORDER:
		var rdef := SettSys.EXPEDITION_REGIONS[rid] as Dictionary
		var prog := int(_settlement_sys.expedition_progress.get(rid, 0))
		var unl := _settlement_sys.is_region_unlocked(rid)
		var txt := "%s (%d/%d)%s" % [str(rdef["name"]), prog, SettSys.MAX_EXPEDITION_STAGE, "" if unl else " [Закрыт]"]
		reg_bar.add_child(_make_btn(txt, Vector2(280, 34), _st_selected_region == rid, func() -> void:
			_st_selected_region = rid
			_refresh_settlement()
		))

	# Selected stage + Squad GS + Launch button
	var cur_cleared := int(_settlement_sys.expedition_progress.get(_st_selected_region, 0))
	var next_stage := mini(SettSys.MAX_EXPEDITION_STAGE, cur_cleared + 1)
	var squad_gs := _settlement_sys.get_squad_gear_score()
	var rec_gs := _settlement_sys.get_recommended_stage_gs(_st_selected_region, next_stage)
	var launch_row := HBoxContainer.new()
	launch_row.add_theme_constant_override("separation", 12)
	_st_content.add_child(launch_row)
	launch_row.add_child(_make_label(
		"Этап %d/%d  |  Сила отряда (GS): %d  vs  Реком.: %d  |  Отряд: %d/%d" % [
			next_stage, SettSys.MAX_EXPEDITION_STAGE,
			int(squad_gs), int(rec_gs),
			_settlement_sys.active_squad.size(), _settlement_sys.get_max_squad_size(),
		], 15, Color(0.42, 0.94, 0.78) if squad_gs >= rec_gs * 0.9 else Color(0.98, 0.64, 0.34), true
	))
	var run_btn := _make_btn("В экспедицию!", Vector2(158, 38), true, func() -> void:
		var res := _settlement_sys.run_expedition(_st_selected_region, next_stage)
		expedition_completed.emit(res)
		_refresh_settlement()
	, _settlement_sys.is_region_unlocked(_st_selected_region))
	launch_row.add_child(run_btn)

	if not _settlement_sys.last_expedition_result.is_empty():
		var lr := _settlement_sys.last_expedition_result
		var col := Color(0.32, 0.96, 0.52) if bool(lr.get("victory", false)) else Color(0.98, 0.36, 0.32)
		var summary := "%s — %s Этап %d (%d/3 волн, +%d жетонов)" % [
			"ПОБЕДА" if bool(lr.get("victory", false)) else "ПОРАЖЕНИЕ",
			str(lr.get("region_name", "")), int(lr.get("stage", 1)),
			int(lr.get("waves_cleared", 0)), int(lr.get("tokens_earned", 0)),
		]
		_st_content.add_child(_make_label(summary, 14, col, true))

	# 6 Mercenaries roster
	for mid in SettSys.MERCENARY_ORDER:
		var mdef := SettSys.MERCENARY_CATALOG[mid] as Dictionary
		var rec := _settlement_sys.is_mercenary_recruited(mid)
		var in_sq := _settlement_sys.active_squad.has(mid)
		var card := PanelContainer.new()
		card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, TEAL_BORDER if in_sq else CARD_BORDER, 2 if in_sq else 1, 4))
		_st_content.add_child(card)
		var mg := MarginContainer.new()
		mg.add_theme_constant_override("margin_left", 8); mg.add_theme_constant_override("margin_right", 8)
		mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
		card.add_child(mg)
		var row := HBoxContainer.new()
		row.add_theme_constant_override("separation", 10)
		mg.add_child(row)

		var pic := TextureRect.new(); pic.custom_minimum_size = Vector2(40, 40)
		UiSpriteHelper.apply_sprite(pic, str(mdef["sprite"]))
		row.add_child(pic)

		var info := VBoxContainer.new()
		info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		row.add_child(info)
		if rec:
			info.add_child(_make_label("%s (%s) — Ур.%d  |  GS: %d" % [
				str(mdef["name"]), str(mdef["role_ru"]),
				_settlement_sys.get_mercenary_level(mid), int(_settlement_sys.get_mercenary_gear_score(mid)),
			], 15, Color(0.94, 0.98, 0.95), true))
			row.add_child(_make_btn("Ур.+1 (%d ж.)" % _settlement_sys.get_level_up_token_cost(mid), Vector2(126, 34), false, func() -> void:
				_settlement_sys.level_up_mercenary(mid, 1)
				_refresh_settlement()
			))
			row.add_child(_make_btn("В отряде" if in_sq else "Взять", Vector2(106, 34), in_sq, func() -> void:
				_settlement_sys.toggle_squad_member(mid)
				_refresh_settlement()
			))
		else:
			info.add_child(_make_label("%s (%s) — Не нанят (Баз. GS: %d)" % [str(mdef["name"]), str(mdef["role_ru"]), int(mdef["base_gs"])], 15, Color(0.68, 0.74, 0.72), true))
			row.add_child(_make_btn("Нанять (%d ж.)" % int(mdef["recruit_tokens"]), Vector2(138, 34), true, func() -> void:
				_settlement_sys.recruit_mercenary(mid, _active_inv)
				_refresh_settlement()
			))


# ==============================================================================
# (C) RAIDERS DIALOG (5 TASKS, START RAID, RAIDERS SHARE) + NOISE HUD
# ==============================================================================

func _build_raiders_dialog() -> void:
	var sh := _make_modal_shell(900.0, 600.0, "Icon_CategoryRaids", "Рейдеры и Рейды")
	_rd_root = sh["backdrop"] as Control
	var vb := sh["vbox"] as VBoxContainer

	# Top status strip (Skulls 0..4, Reputation, Revenge Timer)
	var strip := PanelContainer.new()
	strip.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, CARD_BORDER, 1, 4))
	vb.add_child(strip)
	var smg := MarginContainer.new()
	smg.add_theme_constant_override("margin_left", 10); smg.add_theme_constant_override("margin_right", 10)
	smg.add_theme_constant_override("margin_top", 6); smg.add_theme_constant_override("margin_bottom", 6)
	strip.add_child(smg)
	var shb := HBoxContainer.new()
	shb.add_theme_constant_override("separation", 14)
	smg.add_child(shb)

	shb.add_child(_make_label("Угроза:", 15, Color(0.90, 0.92, 0.90), true))
	_rd_threat_box = HBoxContainer.new()
	_rd_threat_box.add_theme_constant_override("separation", 4)
	shb.add_child(_rd_threat_box)
	_rd_rep_lbl = _make_label("Репутация: 0/200", 15, Color(0.42, 0.92, 0.78), true)
	shb.add_child(_rd_rep_lbl)
	var sp := Control.new(); sp.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	shb.add_child(sp)
	_rd_revenge_lbl = _make_label("Нет угрозы ответного рейда", 14, Color(0.76, 0.82, 0.80), false)
	shb.add_child(_rd_revenge_lbl)

	# Tasks section
	_rd_task_list = VBoxContainer.new()
	_rd_task_list.add_theme_constant_override("separation", 6)
	vb.add_child(_rd_task_list)

	_rd_action_box = HBoxContainer.new()
	_rd_action_box.add_theme_constant_override("separation", 10)
	vb.add_child(_rd_action_box)

	# Post-Raid Raiders Share section
	_rd_share_box = VBoxContainer.new()
	_rd_share_box.size_flags_vertical = Control.SIZE_EXPAND_FILL
	_rd_share_box.add_theme_constant_override("separation", 8)
	_rd_share_box.visible = false
	vb.add_child(_rd_share_box)

	_rd_share_msg_lbl = _make_label("", 16, Color(0.98, 0.86, 0.36), true)
	_rd_share_box.add_child(_rd_share_msg_lbl)
	_rd_share_val_lbl = _make_label("", 14, Color(0.84, 0.90, 0.88), false)
	_rd_share_box.add_child(_rd_share_val_lbl)

	var sh_scroll := ScrollContainer.new()
	sh_scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	_rd_share_box.add_child(sh_scroll)
	_rd_share_inv_grid = GridContainer.new()
	_rd_share_inv_grid.columns = 4
	_rd_share_inv_grid.add_theme_constant_override("h_separation", 8)
	_rd_share_inv_grid.add_theme_constant_override("v_separation", 8)
	sh_scroll.add_child(_rd_share_inv_grid)

	_rd_share_commit_btn = _make_btn("Отдать долю рейдерам", Vector2(240, 42), true, _on_commit_share, true, BTN_GOLD)
	_rd_share_box.add_child(_rd_share_commit_btn)


func _refresh_raiders() -> void:
	if _raid_sys == null:
		return
	_clear_children(_rd_threat_box)
	for i in range(RaidSys.MAX_SKULL_THREAT):
		var sk := TextureRect.new()
		sk.custom_minimum_size = Vector2(24, 24)
		UiSpriteHelper.apply_sprite(sk, "Image_Commune_Skull")
		sk.modulate = Color(1.0, 0.28, 0.22, 1.0) if i < _raid_sys.skull_threat_level else Color(0.35, 0.38, 0.36, 0.40)
		_rd_threat_box.add_child(sk)

	_rd_rep_lbl.text = "Репутация рейдеров: %d / 200" % _raid_sys.raider_reputation
	_rd_revenge_lbl.text = ("Ответный рейд через: %s" % _raid_sys.get_revenge_remaining_str()) if _raid_sys.revenge_raid_active else "Ответный рейд: не активен"
	_rd_revenge_lbl.add_theme_color_override("font_color", Color(1.0, 0.38, 0.30) if _raid_sys.revenge_raid_active else Color(0.72, 0.80, 0.78))

	var share_mode := _raid_sys.raid_share_pending
	_rd_task_list.visible = not share_mode
	_rd_action_box.visible = not share_mode
	_rd_share_box.visible = share_mode

	if share_mode:
		_refresh_raiders_share()
		return

	_clear_children(_rd_task_list)
	if not _raid_sys.raiders_called:
		_rd_task_list.add_child(_make_label("Вызовите рейдеров по CB-Радио, чтобы получить 5 заданий на разведку соседней базы.", 15, Color(0.84, 0.90, 0.88), false))
	else:
		_rd_task_list.add_child(_make_label("Задания рейдеров (%d / 5):" % _raid_sys.get_completed_task_count(), 16, Color(0.95, 0.98, 0.96), true))
		for t in _raid_sys.active_tasks:
			var cur := int(t.get("current", 0))
			var req := maxi(1, int(t.get("required", 1)))
			var done := cur >= req
			var row_p := PanelContainer.new()
			row_p.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, Color(0.28, 0.86, 0.56) if done else CARD_BORDER, 1, 3))
			_rd_task_list.add_child(row_p)
			var mg := MarginContainer.new()
			mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
			mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
			row_p.add_child(mg)
			mg.add_child(_make_label("%s  —  %d / %d %s" % [str(t["title"]), cur, req, "[OK]" if done else ""], 15, Color(0.36, 0.95, 0.58) if done else Color(0.92, 0.94, 0.92), done))

	_clear_children(_rd_action_box)
	if not _raid_sys.raiders_called:
		_rd_action_box.add_child(_make_btn("Вызвать рейдеров по радио", Vector2(260, 42), true, func() -> void:
			_raid_sys.call_raiders(0)
			_refresh_raiders()
		))
	elif _raid_sys.raid_base_unlocked:
		var bname := str(_raid_sys.current_raid_base.get("name", "База соседа"))
		_rd_action_box.add_child(_make_btn("Начать рейд: %s" % bname, Vector2(290, 44), true, func() -> void:
			_raid_sys.start_raid()
			show_noise_hud(_raid_sys)
			close_all()
			raid_start_requested.emit()
		, true, BTN_WARN))


func _build_offered_array() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for iid in _rd_selected_offer.keys():
		var cnt := int(_rd_selected_offer[iid])
		if cnt > 0:
			out.append({"item_id": str(iid), "count": cnt})
	return out


func _refresh_raiders_share() -> void:
	var preview := _raid_sys.evaluate_share(_build_offered_array(), null, false)
	_rd_share_msg_lbl.text = "Рейдер: «%s»" % str(preview["message"])
	_rd_share_msg_lbl.add_theme_color_override("font_color", Color(0.34, 0.96, 0.56) if bool(preview["satisfied"]) else Color(0.98, 0.54, 0.34))
	_rd_share_val_lbl.text = "Предложено ценности: %d / %d (доля %.0f%%)" % [
		int(preview["offered_value"]), int(preview["required_value"]), float(preview["ratio"]) * 100.0,
	]

	_clear_children(_rd_share_inv_grid)
	if _active_inv != null:
		var seen: Dictionary = {}
		for i in range(_active_inv.get_capacity()):
			var sl := _active_inv.get_slot(i)
			if InventoryComp.is_slot_empty(sl):
				continue
			var iid := str(sl["item_id"])
			if seen.has(iid):
				continue
			seen[iid] = true
			var owned := _active_inv.count_item(iid)
			var offered := int(_rd_selected_offer.get(iid, 0))
			var iname := str(ConfigDB.get_item(iid).get("name", iid))
			var val := RaidSys.get_item_share_value(iid, 1)
			var btn := _make_btn("%s (+%d)\n%d / %d" % [iname, val, offered, owned], Vector2(195, 56), offered > 0, func() -> void:
				var next_c := offered + 1
				if next_c > owned:
					next_c = 0
				if next_c <= 0:
					_rd_selected_offer.erase(iid)
				else:
					_rd_selected_offer[iid] = next_c
				_refresh_raiders_share()
			)
			_rd_share_inv_grid.add_child(btn)


func _on_commit_share() -> void:
	if _raid_sys == null:
		return
	var res := _raid_sys.evaluate_share(_build_offered_array(), _active_inv, true)
	_rd_selected_offer.clear()
	share_submitted.emit(res)
	_refresh_raiders()


func _build_noise_hud() -> void:
	_noise_hud = PanelContainer.new()
	_noise_hud.name = "RaidNoiseHud"
	_noise_hud.anchor_left = 0.5; _noise_hud.anchor_right = 0.5
	_noise_hud.anchor_top = 0.0; _noise_hud.anchor_bottom = 0.0
	_noise_hud.offset_left = -210; _noise_hud.offset_right = 210
	_noise_hud.offset_top = 12; _noise_hud.offset_bottom = 78
	_noise_hud.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_noise_hud.visible = false
	_noise_hud.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.10, 0.90), Color(0.86, 0.42, 0.24, 0.90), 2, 5))
	add_child(_noise_hud)

	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
	mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
	mg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_noise_hud.add_child(mg)

	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 4)
	vb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	mg.add_child(vb)

	var top := HBoxContainer.new()
	top.add_theme_constant_override("separation", 8)
	top.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(top)
	var nic := TextureRect.new(); nic.custom_minimum_size = Vector2(20, 20)
	nic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(nic, "Icon_Contracts_Noise")
	top.add_child(nic)
	_noise_lbl = _make_label("ШУМ РЕЙДА: 0 / 100", 14, Color.WHITE, true)
	_noise_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	top.add_child(_noise_lbl)

	var bar_bg := ColorRect.new()
	bar_bg.custom_minimum_size = Vector2(390, 12)
	bar_bg.color = Color(0.14, 0.16, 0.16, 0.95)
	bar_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(bar_bg)

	_noise_fill = ColorRect.new()
	_noise_fill.anchor_left = 0.0; _noise_fill.anchor_right = 0.0
	_noise_fill.anchor_top = 0.0; _noise_fill.anchor_bottom = 1.0
	_noise_fill.color = Color(0.24, 0.80, 0.56, 1.0)
	_noise_fill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	bar_bg.add_child(_noise_fill)

	# Visual tick markers at 25 / 50 / 75%
	for frac in [0.25, 0.50, 0.75]:
		var mk := ColorRect.new()
		mk.anchor_left = frac; mk.anchor_right = frac
		mk.anchor_top = 0.0; mk.anchor_bottom = 1.0
		mk.offset_left = -1; mk.offset_right = 1
		mk.color = Color(0.05, 0.05, 0.05, 0.85)
		mk.mouse_filter = Control.MOUSE_FILTER_IGNORE
		bar_bg.add_child(mk)

	_noise_warn_lbl = _make_label("Тихо (пороги волн: 25 / 50 / 75 / 100)", 12, Color(0.74, 0.88, 0.82), false)
	_noise_warn_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(_noise_warn_lbl)
