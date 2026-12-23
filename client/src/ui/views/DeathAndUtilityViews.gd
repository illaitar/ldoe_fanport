class_name DeathAndUtilityViews
extends Control
## Houses APK DeathDialog, Trader Joe barter, Bunker Specialist Rep (Floppy Disk),
## authentic persistent timed Workbenches (Campfire/Wood/Smeltery/Sewing/Rain/Garden),
## Home Base Build Mode toolbar, and LoadingOverlay.

signal respawn_requested()
signal build_piece_requested(tool_id: String)
signal build_closed()

const BENCH_CATALOG := {
	"campfire":       {"title": "КОСТЁР",           "recipes": [{"in_id": "carrot", "in_cnt": 2, "out_id": "carrot_stew", "out_cnt": 1, "dur": 5.0}, {"in_id": "wood_log", "in_cnt": 2, "out_id": "charcoal", "out_cnt": 2, "dur": 6.0}]},
	"wood_workbench": {"title": "СТОЛЯРНЫЙ СТАНОК", "recipes": [{"in_id": "wood_log", "in_cnt": 1, "out_id": "pine_plank", "out_cnt": 1, "dur": 4.0}]},
	"smeltery":       {"title": "ПЛАВИЛЬНЯ",        "recipes": [{"in_id": "iron_ore", "in_cnt": 2, "out_id": "iron_bar", "out_cnt": 1, "dur": 6.0}, {"in_id": "scrap_metal", "in_cnt": 3, "out_id": "iron_bar", "out_cnt": 1, "dur": 5.0}]},
	"sewing_table":   {"title": "ШВЕЙНЫЙ СТОЛ",     "recipes": [{"in_id": "plant_fiber", "in_cnt": 2, "out_id": "cloth", "out_cnt": 1, "dur": 4.0}, {"in_id": "raw_hide", "in_cnt": 2, "out_id": "leather", "out_cnt": 1, "dur": 5.0}]},
	"rain_catcher":   {"title": "ВОДОСБОРНИК",      "recipes": [{"in_id": "empty_bottle", "in_cnt": 1, "out_id": "water_bottle", "out_cnt": 1, "dur": 5.0}]},
	"garden_bed":     {"title": "ГРЯДКА",           "recipes": [{"in_id": "carrot_seed", "in_cnt": 1, "out_id": "carrot", "out_cnt": 2, "dur": 6.0}]},
}

var _death_root: Control = null
var _util_panel: PanelContainer = null
var _util_title: Label = null
var _util_sub: Label = null
var _util_list: VBoxContainer = null
var _build_bar: PanelContainer = null
var _build_tool: String = "floor"
var _build_btns: Dictionary = {}
var _loading_bg: ColorRect = null
var _loading_lbl: Label = null
var _active_bench: String = ""
var _active_inv: InventoryComp = null
var _bench_status_lbl: Label = null


func _ready() -> void:
	name = "DeathAndUtilityViews"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	_build_death_dialog()
	_build_util_dialog()
	_build_toolbar()
	_build_loading()


func _build_death_dialog() -> void:
	_death_root = UnityUiBuilder.build_prefab("7bfadce90f7a6819b099790dd46a8331/DeathDialog")
	if _death_root != null:
		UnityUiBuilder.activate_dialog(_death_root)
		_death_root.visible = false
		add_child(_death_root)
		var rb := Button.new()
		rb.text = "ВОЗРОДИТЬСЯ ДОМА"
		rb.anchor_left = 0.5; rb.anchor_right = 0.5; rb.anchor_top = 0.78; rb.anchor_bottom = 0.78
		rb.offset_left = -150; rb.offset_right = 150; rb.offset_top = -28; rb.offset_bottom = 28
		rb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.22, 0.54, 0.34), Color(0.6, 0.95, 0.65), 2, 6))
		rb.add_theme_font_size_override("font_size", 22)
		rb.pressed.connect(func() -> void:
			_death_root.visible = false
			InputHub.set_gameplay_blocked(false)
			respawn_requested.emit()
		)
		_death_root.add_child(rb)


func show_death() -> void:
	if _death_root != null:
		_death_root.visible = true
		InputHub.set_gameplay_blocked(true)


func _build_util_dialog() -> void:
	_util_panel = PanelContainer.new()
	_util_panel.anchor_left = 0.22; _util_panel.anchor_right = 0.78
	_util_panel.anchor_top = 0.14; _util_panel.anchor_bottom = 0.86
	_util_panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.14, 0.13, 0.96), Color(0.35, 0.45, 0.40), 2, 8))
	_util_panel.visible = false
	add_child(_util_panel)

	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 10)
	_util_panel.add_child(vb)
	_util_title = Label.new()
	_util_title.add_theme_font_size_override("font_size", 24)
	_util_title.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		_util_title.add_theme_font_override("font", UiSpriteHelper.font_bold())
	vb.add_child(_util_title)

	_util_sub = Label.new()
	_util_sub.add_theme_font_size_override("font_size", 15)
	_util_sub.add_theme_color_override("font_color", Color(0.68, 0.86, 0.78))
	vb.add_child(_util_sub)

	_util_list = VBoxContainer.new()
	_util_list.size_flags_vertical = Control.SIZE_EXPAND_FILL
	_util_list.add_theme_constant_override("separation", 8)
	vb.add_child(_util_list)

	var cb := Button.new()
	cb.text = "ЗАКРЫТЬ"
	cb.custom_minimum_size = Vector2(0, 44)
	cb.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.18, 0.22, 0.21), Color(0.4, 0.48, 0.44), 1, 5))
	cb.pressed.connect(close_utility)
	vb.add_child(cb)


func _build_toolbar() -> void:
	_build_bar = PanelContainer.new()
	_build_bar.anchor_left = 0.5; _build_bar.anchor_right = 0.5
	_build_bar.anchor_top = 1.0; _build_bar.anchor_bottom = 1.0
	_build_bar.offset_left = -390; _build_bar.offset_right = 390
	_build_bar.offset_top = -152; _build_bar.offset_bottom = -86
	_build_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.10, 0.13, 0.12, 0.94), Color(0.32, 0.84, 0.72, 0.9), 2, 8))
	_build_bar.visible = false
	add_child(_build_bar)

	var hb := HBoxContainer.new()
	hb.alignment = BoxContainer.ALIGNMENT_CENTER
	hb.add_theme_constant_override("separation", 6)
	_build_bar.add_child(hb)
	for pair in [["floor", "Пол"], ["wall", "Стена"], ["window", "Окно"], ["door", "Дверь"], ["upgrade", "Улучшить"], ["demolish", "Снести"]]:
		var tid: String = pair[0]
		var b := Button.new()
		b.text = pair[1]
		b.custom_minimum_size = Vector2(82, 46)
		b.add_theme_font_size_override("font_size", 14)
		b.pressed.connect(func() -> void:
			_build_tool = tid
			_refresh_build_bar()
		)
		hb.add_child(b)
		_build_btns[tid] = b

	var place_b := Button.new()
	place_b.text = "ПОСТРОИТЬ"
	place_b.custom_minimum_size = Vector2(118, 46)
	place_b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.18, 0.56, 0.42), Color(0.4, 0.95, 0.75), 2, 5))
	place_b.add_theme_font_size_override("font_size", 15)
	place_b.pressed.connect(func() -> void: build_piece_requested.emit(_build_tool))
	hb.add_child(place_b)

	var done_b := Button.new()
	done_b.text = "✕"
	done_b.custom_minimum_size = Vector2(44, 46)
	done_b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.45, 0.18, 0.16), Color(0.85, 0.35, 0.30), 1, 5))
	done_b.pressed.connect(func() -> void:
		_build_bar.visible = false
		build_closed.emit()
	)
	hb.add_child(done_b)
	_refresh_build_bar()


func set_build_toolbar_visible(v: bool) -> void:
	_build_bar.visible = v
	if v:
		_refresh_build_bar()


func _refresh_build_bar() -> void:
	for tid in _build_btns.keys():
		var b := _build_btns[tid] as Button
		var active := (str(tid) == _build_tool)
		b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(
			Color(0.14, 0.48, 0.44) if active else Color(0.16, 0.20, 0.19),
			Color(0.35, 0.96, 0.84) if active else Color(0.32, 0.38, 0.35), 2 if active else 1, 5))


func open_trader(inv: InventoryComp) -> void:
	_active_bench = ""
	_active_inv = inv
	_util_sub.text = "Сделка дня у Торговца Джо"
	_open_exchange_list("ТОРГОВЕЦ ДЖО — ОБМЕН", [
		{"in_id": "wood_log", "in_cnt": 10, "out_id": "glock", "out_cnt": 1},
		{"in_id": "stone", "in_cnt": 10, "out_id": "medkit", "out_cnt": 3},
		{"in_id": "iron_ore", "in_cnt": 8, "out_id": "coupon_red", "out_cnt": 5},
	], inv)


func open_specialist(inv: InventoryComp) -> void:
	_active_bench = ""
	_active_inv = inv
	_util_title.text = "СПЕЦИАЛИСТ БУНКЕРА «АЛЬФА»"
	_rebuild_specialist_ui(inv)
	_util_panel.visible = true
	InputHub.set_gameplay_blocked(true)


func _rebuild_specialist_ui(inv: InventoryComp) -> void:
	for ch in _util_list.get_children():
		ch.queue_free()
	var rep := WorldState.bunker_specialist_rep
	var lv := rep / 100
	var prog := rep % 100
	_util_sub.text = "Уровень репутации: %d  |  Прогресс до дискеты: %d / 100" % [lv + 1, prog]
	for pair in [
		{"id": "dog_tag", "pts": 15, "name": "Сдать Армейский жетон (+15 реп.)"},
		{"id": "bunker_notebook", "pts": 35, "name": "Сдать Записную книжку (+35 реп.)"},
	]:
		var iid: String = pair["id"]
		var pts: int = pair["pts"]
		var have := inv.count_item(iid)
		var b := Button.new()
		b.text = "%s  [в наличии: %d]" % [pair["name"], have]
		b.custom_minimum_size = Vector2(0, 50)
		b.disabled = have <= 0
		b.pressed.connect(func() -> void:
			if inv.count_item(iid) <= 0:
				return
			inv.remove_item(iid, 1)
			var old_tier := WorldState.bunker_specialist_rep / 100
			WorldState.bunker_specialist_rep += pts
			var new_tier := WorldState.bunker_specialist_rep / 100
			if new_tier > old_tier:
				inv.add_item("floppy_disk", 1)
				EventBus.toast_requested.emit("Награда Специалиста: получена «Дискета с координатами»!")
			else:
				EventBus.toast_requested.emit("Репутация Специалиста +%d (%d/100)" % [pts, WorldState.bunker_specialist_rep % 100])
			_rebuild_specialist_ui(inv)
		)
		_util_list.add_child(b)


func open_workbench(bench_kind: String, inv: InventoryComp) -> void:
	_active_bench = bench_kind
	_active_inv = inv
	_rebuild_workbench_ui()
	_util_panel.visible = true
	InputHub.set_gameplay_blocked(true)


func _rebuild_workbench_ui() -> void:
	if _active_bench.is_empty() or _active_inv == null:
		return
	var cfg: Dictionary = BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])
	_util_title.text = str(cfg["title"])
	var wb: Dictionary = WorldState.home_workbenches.get(_active_bench, {}) as Dictionary
	var q_cnt := int(wb.get("queued", 0))
	var r_cnt := int(wb.get("ready", 0))
	var out_id := str(wb.get("out_id", ""))
	_util_sub.text = "В очереди: %d  |  Готово к выдаче: %d" % [q_cnt, r_cnt]
	for ch in _util_list.get_children():
		ch.queue_free()

	_bench_status_lbl = Label.new()
	_bench_status_lbl.add_theme_font_size_override("font_size", 15)
	_bench_status_lbl.add_theme_color_override("font_color", Color(0.55, 0.96, 0.72))
	_util_list.add_child(_bench_status_lbl)

	if r_cnt > 0 and not out_id.is_empty():
		var take_b := Button.new()
		take_b.text = "ЗАБРАТЬ ГОТОВОЕ: %d × %s" % [r_cnt, str(ConfigDB.get_item(out_id).get("name", out_id))]
		take_b.custom_minimum_size = Vector2(0, 52)
		take_b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.18, 0.54, 0.36), Color(0.45, 0.95, 0.68), 2, 5))
		take_b.pressed.connect(func() -> void:
			_active_inv.add_item(out_id, r_cnt)
			wb["ready"] = 0
			WorldState.home_workbenches[_active_bench] = wb
			EventBus.toast_requested.emit("Получено %d × %s" % [r_cnt, str(ConfigDB.get_item(out_id).get("name", out_id))])
			_rebuild_workbench_ui()
		)
		_util_list.add_child(take_b)

	for r_v in (cfg["recipes"] as Array):
		var r := r_v as Dictionary
		var in_id := str(r["in_id"])
		var in_cnt := int(r["in_cnt"])
		var o_id := str(r["out_id"])
		var o_cnt := int(r["out_cnt"])
		var dur := float(r["dur"])
		var have := _active_inv.count_item(in_id)
		var b := Button.new()
		b.text = "Загрузить: %d × %s  →  %d × %s (%.0fс) [есть: %d]" % [
			in_cnt, str(ConfigDB.get_item(in_id).get("name", in_id)),
			o_cnt, str(ConfigDB.get_item(o_id).get("name", o_id)), dur, have,
		]
		b.custom_minimum_size = Vector2(0, 48)
		b.pressed.connect(func() -> void:
			if _active_inv.count_item(in_id) < in_cnt:
				EventBus.toast_requested.emit("Недостаточно ресурсов!")
				return
			_active_inv.remove_item(in_id, in_cnt)
			var cur: Dictionary = (WorldState.home_workbenches.get(_active_bench, {}) as Dictionary).duplicate(true)
			cur["out_id"] = o_id
			cur["out_per"] = o_cnt
			cur["dur"] = dur
			cur["queued"] = int(cur.get("queued", 0)) + 1
			WorldState.home_workbenches[_active_bench] = cur
			EventBus.toast_requested.emit("Запущено производство на верстаке!")
			_rebuild_workbench_ui()
		)
		_util_list.add_child(b)


func _process(_delta: float) -> void:
	if _util_panel.visible and not _active_bench.is_empty() and _bench_status_lbl != null:
		var wb: Dictionary = WorldState.home_workbenches.get(_active_bench, {}) as Dictionary
		var q_cnt := int(wb.get("queued", 0))
		var r_cnt := int(wb.get("ready", 0))
		if q_cnt > 0:
			var dur := maxf(1.0, float(wb.get("dur", 6.0)))
			var rem := maxf(0.0, dur - float(wb.get("progress", 0.0)))
			_bench_status_lbl.text = "В работе... осталось %.1f с (в очереди: %d, готово: %d)" % [rem, q_cnt, r_cnt]
		else:
			_bench_status_lbl.text = "Очередь пуста (готово к выдаче: %d)" % r_cnt
		if r_cnt > 0 and _util_list.get_child_count() <= (BENCH_CATALOG.get(_active_bench, BENCH_CATALOG["wood_workbench"])["recipes"] as Array).size() + 1:
			_rebuild_workbench_ui()


func _open_exchange_list(title: String, deals: Array, inv: InventoryComp) -> void:
	_util_title.text = title
	for ch in _util_list.get_children():
		ch.queue_free()
	for d_v in deals:
		var d := d_v as Dictionary
		var in_id := str(d["in_id"])
		var out_id := str(d["out_id"])
		if ConfigDB.get_item(out_id).is_empty():
			out_id = "bandage"
		var b := Button.new()
		b.text = "%d × %s  →  %d × %s  [есть: %d]" % [
			int(d["in_cnt"]), str(ConfigDB.get_item(in_id).get("name", in_id)),
			int(d["out_cnt"]), str(ConfigDB.get_item(out_id).get("name", out_id)),
			inv.count_item(in_id),
		]
		b.custom_minimum_size = Vector2(0, 48)
		b.pressed.connect(func() -> void:
			if inv.count_item(in_id) < int(d["in_cnt"]):
				EventBus.toast_requested.emit("Недостаточно ресурсов!")
				return
			inv.remove_item(in_id, int(d["in_cnt"]))
			inv.add_item(out_id, int(d["out_cnt"]))
			EventBus.toast_requested.emit("Обмен выполнен!")
		)
		_util_list.add_child(b)
	_util_panel.visible = true
	InputHub.set_gameplay_blocked(true)


func close_utility() -> void:
	_active_bench = ""
	_util_panel.visible = false
	InputHub.set_gameplay_blocked(false)


func _build_loading() -> void:
	_loading_bg = ColorRect.new()
	_loading_bg.color = Color(0.05, 0.06, 0.06, 0.96)
	_loading_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_loading_bg.visible = false
	add_child(_loading_bg)
	_loading_lbl = Label.new()
	_loading_lbl.text = "ЗАГРУЗКА..."
	_loading_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_loading_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_loading_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_loading_lbl.add_theme_font_size_override("font_size", 28)
	if UiSpriteHelper.font_bold() != null:
		_loading_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_loading_bg.add_child(_loading_lbl)


func flash_loading(label: String) -> void:
	_loading_lbl.text = label
	_loading_bg.visible = true
	_loading_bg.modulate.a = 1.0
	var tw := create_tween()
	tw.tween_interval(0.18)
	tw.tween_property(_loading_bg, "modulate:a", 0.0, 0.25)
	tw.tween_callback(func() -> void: _loading_bg.visible = false)
