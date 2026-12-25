extends Node
## Clean root orchestrator for LDOE v2: boots ZoneManager, 1-to-1 APK UI views, save/load, and modals.

var zone_mgr: ZoneManager = null
var ui_layer: CanvasLayer = null
var dmg_popups: DamagePopup = null
var hud: BattleHudView = null
var inv_view: InventoryDialogView = null
var craft_view: CraftDialogView = null
var loot_view: LootDialogView = null
var lift_view: LiftDialogView = null
var term_view: TerminalDialogView = null
var coupon_view: BunkerCouponView = null
var map_view: GlobalMapView = null
var settings_view: SettingsDialogView = null
var util_views: DeathAndUtilityViews = null
var base_views: BaseAdvancedViews = null
var perk_view: PerkModalView = null
var bravo_view: BravoTerminalView = null
var port_lab_views: PortAndLabViews = null
var dog_veh_views: DogAndVehicleViews = null
var prog_views: ProgressionViews = null
var _toast_box: VBoxContainer = null


func _ready() -> void:
	zone_mgr = ZoneManager.new()
	add_child(zone_mgr)

	ui_layer = CanvasLayer.new()
	ui_layer.layer = 10
	add_child(ui_layer)

	dmg_popups = DamagePopup.new()
	ui_layer.add_child(dmg_popups)

	hud = BattleHudView.new()
	ui_layer.add_child(hud)
	hud.bind_player(zone_mgr.player)

	map_view = GlobalMapView.new()
	ui_layer.add_child(map_view)

	inv_view = InventoryDialogView.new()
	ui_layer.add_child(inv_view)

	craft_view = CraftDialogView.new()
	ui_layer.add_child(craft_view)

	loot_view = LootDialogView.new()
	ui_layer.add_child(loot_view)

	lift_view = LiftDialogView.new()
	ui_layer.add_child(lift_view)

	term_view = TerminalDialogView.new()
	ui_layer.add_child(term_view)

	coupon_view = BunkerCouponView.new()
	ui_layer.add_child(coupon_view)

	util_views = DeathAndUtilityViews.new()
	ui_layer.add_child(util_views)

	settings_view = SettingsDialogView.new()
	ui_layer.add_child(settings_view)

	base_views = BaseAdvancedViews.new()
	add_child(base_views)

	perk_view = PerkModalView.new()
	add_child(perk_view)
	perk_view.perk_selected.connect(func(_pid: String) -> void: save_game())

	bravo_view = BravoTerminalView.new()
	add_child(bravo_view)
	bravo_view.floor_selected.connect(func(tf: int) -> void:
		util_views.flash_loading("БУНКЕР «БРАВО» — ЭТАЖ %d..." % tf)
		zone_mgr.load_location("bunker_bravo", tf)
	)

	port_lab_views = PortAndLabViews.new()
	add_child(port_lab_views)
	port_lab_views.delivery_dispatched.connect(func(_res: Dictionary) -> void: save_game())

	dog_veh_views = DogAndVehicleViews.new()
	add_child(dog_veh_views)

	prog_views = ProgressionViews.new()
	add_child(prog_views)
	prog_views.reward_claimed.connect(func(_qid: String) -> void: save_game())
	prog_views.daily_loot_claimed.connect(func(_items: Array) -> void: save_game())
	prog_views.share_submitted.connect(func(_res: Dictionary) -> void: save_game())
	prog_views.expedition_completed.connect(func(res: Dictionary) -> void:
		if bool(res.get("victory", false)):
			WorldState.notify_progression_event("complete_expedition", str(res.get("region_id", "")), 1)
		save_game()
	)
	prog_views.raid_start_requested.connect(func() -> void:
		util_views.flash_loading("РЕЙД НА БАЗУ ВЫЖИВШЕГО...")
		zone_mgr.load_location("raid_base", 0)
	)
	if WorldState.raid_sys != null:
		WorldState.raid_sys.noise_changed.connect(func(n_val: int, max_n: int) -> void:
			if prog_views != null:
				prog_views.update_noise_hud(n_val, max_n)
		)

	# 1-to-1 APK GeneralPushNotification / NotifyHud toast container (wide Gradient_TwoWays fade bar, zero teal box!)
	_toast_box = VBoxContainer.new()
	_toast_box.name = "GlobalToastStack"
	_toast_box.anchor_left = 0.5; _toast_box.anchor_right = 0.5
	_toast_box.offset_left = -370; _toast_box.offset_right = 370
	_toast_box.offset_top = 88; _toast_box.offset_bottom = 220
	_toast_box.add_theme_constant_override("separation", 4)
	_toast_box.mouse_filter = Control.MOUSE_FILTER_IGNORE
	ui_layer.add_child(_toast_box)

	_connect_signals()
	_load_or_init_save()
	hud.bind_player(zone_mgr.player)
	SettingsDialogView.apply_runtime_settings()
	zone_mgr.load_location(WorldState.current_location_id, WorldState.bunker_floor)


func _connect_signals() -> void:
	zone_mgr.zone_unloading.connect(_clear_toasts)
	zone_mgr.modal_requested.connect(_on_modal_requested)
	zone_mgr.zone_ready.connect(func(lid: String, _f: int) -> void:
		map_view.bind_map(zone_mgr.global_map if lid == "global_map" else null)
		if bravo_view != null:
			if lid == "bunker_bravo" and zone_mgr.current_bravo != null:
				bravo_view.bind_zone(zone_mgr.current_bravo, zone_mgr.player)
			else:
				bravo_view.set_radiation_hud_visible(false)
		if prog_views != null:
			if lid == "raid_base" and WorldState.raid_sys != null:
				prog_views.show_noise_hud(WorldState.raid_sys)
			else:
				prog_views.hide_noise_hud()
		save_game()
	)
	InputHub.action_triggered.connect(_on_global_action)

	EventBus.damage_dealt.connect(func(target: Node, amt: int, is_crit: bool, wp: Vector3) -> void:
		if amt < 0:
			dmg_popups.spawn(wp, "+%d" % (-amt), Color(0.32, 0.94, 0.44), false)
			return
		var col := Color(1.0, 0.84, 0.22) if is_crit else (Color(1.0, 0.28, 0.24) if target == zone_mgr.player else Color.WHITE)
		var txt := ("-%d!" % amt) if is_crit else ("-%d" % amt)
		dmg_popups.spawn(wp, txt, col, is_crit)
	)
	EventBus.player_died.connect(func() -> void:
		if zone_mgr != null and zone_mgr.target_ring != null:
			zone_mgr.target_ring.hide_ring()
		var has_corpse := WorldState.record_player_death(
			WorldState.current_location_id,
			WorldState.bunker_floor,
			zone_mgr.player.global_position,
			zone_mgr.player.inventory,
			zone_mgr.player.equipment
		)
		if has_corpse:
			EventBus.toast_requested.emit("Вы погибли! Вещи остались в вашем теле — вернитесь и заберите их.")
		else:
			EventBus.toast_requested.emit("Вы погибли во временной зоне — снаряжение утеряно.")
		save_game()
		util_views.show_death()
	)
	EventBus.modal_opened.connect(_on_eventbus_modal)
	EventBus.toast_requested.connect(func(txt: String) -> void: _push_toast(txt, false))
	EventBus.floating_delta_requested.connect(func(txt: String, alert: bool) -> void: _push_toast(txt, alert))
	EventBus.travel_arrived.connect(func(_lid: String) -> void: save_game())
	settings_view.save_requested.connect(save_game)

	lift_view.floor_selected.connect(func(tf: int) -> void:
		if zone_mgr.current_bunker != null and zone_mgr.current_bunker.elevators != null:
			var going_dn := tf > WorldState.bunker_floor
			zone_mgr.current_bunker.elevators.play_elevator_ride(zone_mgr.player, going_dn, func() -> void:
				util_views.flash_loading("ПЕРЕХОД НА ЭТАЖ %d..." % tf)
				zone_mgr.load_location("bunker_alfa", tf)
			)
		else:
			util_views.flash_loading("ПЕРЕХОД НА ЭТАЖ %d..." % tf)
			zone_mgr.load_location("bunker_alfa", tf)
	)
	lift_view.cancelled.connect(func() -> void:
		if zone_mgr.current_bunker != null and zone_mgr.current_bunker.elevators != null:
			zone_mgr.current_bunker.elevators.exit_cargo_elevator_cancel(zone_mgr.player)
	)
	term_view.code_accepted.connect(func() -> void:
		if zone_mgr.current_bunker != null and zone_mgr.current_bunker.elevators != null:
			zone_mgr.current_bunker.elevators.play_surface_open_animation()
		else:
			WorldState.bunker_unlocked = true
		WorldState.notify_progression_event("bunker_unlock", "bunker_alfa", 1)
		save_game()
	)
	term_view.code_rejected.connect(func() -> void:
		if zone_mgr.current_bunker != null and zone_mgr.current_bunker.elevators != null:
			zone_mgr.current_bunker.elevators.play_surface_stuck_shake()
	)
	term_view.hardmode_activated.connect(func() -> void: save_game())
	util_views.build_piece_requested.connect(func(tid: String) -> void:
		if zone_mgr.current_home != null and zone_mgr.current_home.build_sys != null:
			zone_mgr.current_home.build_sys.place_piece(zone_mgr.player.global_position, tid, zone_mgr.player.inventory)
			save_game()
	)
	util_views.build_closed.connect(func() -> void:
		if zone_mgr.current_home != null and zone_mgr.current_home.build_sys != null:
			zone_mgr.current_home.build_sys.set_build_mode(false)
		hud.set_build_mode_active(false)
	)
	coupon_view.redeem_confirmed.connect(func(tid: String) -> void:
		if zone_mgr.current_bunker != null and zone_mgr.current_bunker.conveyors != null:
			zone_mgr.current_bunker.conveyors.redeem_tier(tid, zone_mgr.player.inventory)
			save_game()
	)
	map_view.enter_location.connect(func(lid: String) -> void:
		if lid == "settlement":
			if prog_views != null and WorldState.settlement != null:
				prog_views.open_settlement(WorldState.settlement, zone_mgr.player.inventory)
			return
		util_views.flash_loading("ЗАГРУЗКА: %s..." % str(ConfigDB.get_location(lid).get("name", lid)).to_upper())
		zone_mgr.load_location(lid, 0)
	)
	util_views.respawn_requested.connect(func() -> void:
		var bonus_hp := WorldState.perks.get_bonus_max_hp() if WorldState.perks != null else 0
		zone_mgr.player.health.reset(100 + bonus_hp)
		zone_mgr.player.status.hunger = 100.0
		zone_mgr.player.status.thirst = 100.0
		zone_mgr.player.status.cold = 0.0
		zone_mgr.player.status.wash_clean()
		if WorldState.perks != null:
			WorldState.perks.clear_effects()
		zone_mgr.player.state = PlayerController.State.IDLE
		zone_mgr.load_location("home_base", 0)
	)


func _on_modal_requested(kind: String, payload: Dictionary) -> void:
	match kind:
		"lift":
			lift_view.open_for_floor(int(payload.get("from_floor", WorldState.bunker_floor)))
		"keypad":
			if WorldState.bunker_unlocked:
				EventBus.toast_requested.emit("Лифт Бункера «Альфа» уже поднят (%s)." % WorldState.get_bunker_reset_remaining_str())
			else:
				term_view.open_keypad()
		"hardmode":
			term_view.open_hardmode()
		"specialist":
			util_views.open_specialist(zone_mgr.player.inventory)
		"coupon":
			coupon_view.open_for_tier(str(payload.get("tier", "green")), zone_mgr.player.inventory)
		"trader":
			util_views.open_trader(zone_mgr.player.inventory)
		"workbench":
			util_views.open_workbench(str(payload.get("kind", "campfire")), zone_mgr.player.inventory)
		"chopper":
			util_views.open_chopper(zone_mgr.player.inventory)
		"radio":
			util_views.open_radio()
		"shower":
			util_views.open_shower(zone_mgr.player)
		"police_terminal":
			util_views.open_police_terminal(zone_mgr.player.inventory)
		"recycler":
			if zone_mgr.current_home != null and zone_mgr.current_home.furniture_sys != null and base_views != null:
				base_views.open_recycler(zone_mgr.current_home.furniture_sys, str(payload.get("fid", "")), zone_mgr.player.inventory)
		"acid_bath":
			if zone_mgr.current_home != null and zone_mgr.current_home.furniture_sys != null and base_views != null:
				base_views.open_acid_bath(zone_mgr.current_home.furniture_sys, str(payload.get("fid", "")), zone_mgr.player.inventory)
		"gunsmith":
			if base_views != null:
				var wslot := zone_mgr.player.equipment.get_slot("weapon")
				var wid := str(wslot.get("item_id", "glock"))
				base_views.open_gunsmith(WorldState.weapon_mods, zone_mgr.player.inventory, wid)
		"furniture":
			if zone_mgr.current_home != null and zone_mgr.current_home.furniture_sys != null and base_views != null:
				base_views.open_furniture_panel(zone_mgr.current_home.furniture_sys, zone_mgr.player.inventory, str(payload.get("fid", "")))
		"global_map_select":
			if map_view != null:
				map_view.open_location_dialog(str(payload.get("loc_id", "")))
		"bravo_terminal":
			if bravo_view != null:
				bravo_view.open_terminal(int(payload.get("floor", WorldState.bunker_floor)), zone_mgr.player)
		"port_delivery":
			if port_lab_views != null:
				port_lab_views.open_port_delivery(zone_mgr.player.inventory, zone_mgr.current_endgame)
		"lab_terminal":
			if port_lab_views != null:
				port_lab_views.open_lab_terminal(zone_mgr.player.inventory, zone_mgr.current_endgame)
		"dog_kennel":
			if dog_veh_views != null and WorldState.dog_kennel != null:
				dog_veh_views.open_dog_kennel(WorldState.dog_kennel, zone_mgr.player.inventory)
		"atv":
			if dog_veh_views != null and WorldState.endgame_vehicles != null:
				dog_veh_views.open_atv(WorldState.endgame_vehicles, zone_mgr.player.inventory)
		"boat":
			if dog_veh_views != null and WorldState.endgame_vehicles != null:
				dog_veh_views.open_boat(WorldState.endgame_vehicles, zone_mgr.player.inventory)
		"survivors_path":
			if prog_views != null and WorldState.survivors_path != null:
				prog_views.open_survivors_path(WorldState.survivors_path, zone_mgr.player.inventory)
		"settlement":
			if prog_views != null and WorldState.settlement != null:
				prog_views.open_settlement(WorldState.settlement, zone_mgr.player.inventory)
		"raiders":
			if prog_views != null and WorldState.raid_sys != null:
				prog_views.open_raiders(WorldState.raid_sys, zone_mgr.player.inventory)
		"raiders_share":
			if prog_views != null and WorldState.raid_sys != null:
				prog_views.open_raiders_share(WorldState.raid_sys, zone_mgr.player.inventory)


func _on_eventbus_modal(mname: String) -> void:
	if mname == "bunker_surface_exit":
		if zone_mgr.current_bunker != null and zone_mgr.current_bunker.elevators != null:
			zone_mgr.current_bunker.elevators.play_elevator_ride(zone_mgr.player, false, func() -> void:
				util_views.flash_loading("ПОДЪЁМ НА ПОВЕРХНОСТЬ...")
				zone_mgr.load_location("bunker_alfa", 0)
			, true)
		else:
			util_views.flash_loading("ПОДЪЁМ НА ПОВЕРХНОСТЬ...")
			zone_mgr.load_location("bunker_alfa", 0)
	elif mname == "level_up_perk":
		if perk_view != null and WorldState.perks != null:
			perk_view.open_for(WorldState.perks)
	elif mname.begins_with("chopper_trunk:"):
		var cid := int(mname.split(":")[1])
		var ch_obj := instance_from_id(cid)
		if ch_obj is Node:
			loot_view.open_for(zone_mgr.player, ch_obj as Node, "Багажник чоппера")
	elif mname.begins_with("loot_container:") or mname.begins_with("loot_corpse:"):
		var oid := int(mname.split(":")[1])
		var obj := instance_from_id(oid)
		if obj is Node:
			var disp := str(obj.get("display_name")) if obj.get("display_name") != null else "ДОБЫЧА"
			loot_view.open_for(zone_mgr.player, obj as Node, disp)


func _on_global_action(action_name: String) -> void:
	match action_name:
		"toggle_inventory":
			if inv_view.visible: inv_view.close_dialog()
			else: _close_all_modals(); inv_view.open_for(zone_mgr.player)
		"toggle_craft":
			if craft_view.visible: craft_view.close_dialog()
			else: _close_all_modals(); craft_view.open_for(zone_mgr.player)
		"toggle_map":
			_close_all_modals()
			if WorldState.current_location_id == "global_map":
				var ret_loc := WorldState.last_playable_location_id
				var ret_floor := WorldState.bunker_floor if ret_loc == "bunker_alfa" else 0
				zone_mgr.load_location(ret_loc, ret_floor)
			else:
				zone_mgr.load_location("global_map", 0)
		"toggle_settings":
			if settings_view.visible: settings_view.close_dialog()
			else: _close_all_modals(); settings_view.open_dialog()
		"toggle_build":
			if zone_mgr.current_home != null and zone_mgr.current_home.build_sys != null:
				var next_bm := not zone_mgr.current_home.build_sys.build_mode
				zone_mgr.current_home.build_sys.set_build_mode(next_bm)
				util_views.set_build_toolbar_visible(next_bm)
				hud.set_build_mode_active(next_bm)
			else:
				EventBus.toast_requested.emit("Строительство доступно только на домашней базе!")
		"toggle_furniture":
			if zone_mgr.current_home != null and zone_mgr.current_home.furniture_sys != null and base_views != null:
				_close_all_modals()
				base_views.open_furniture_panel(zone_mgr.current_home.furniture_sys, zone_mgr.player.inventory)
			else:
				EventBus.toast_requested.emit("Мебель можно расставлять только на домашней базе!")
		"toggle_perks":
			if perk_view != null and WorldState.perks != null:
				_close_all_modals()
				perk_view.open_for(WorldState.perks)
		"toggle_quests":
			if prog_views != null and WorldState.survivors_path != null:
				_close_all_modals()
				prog_views.open_survivors_path(WorldState.survivors_path, zone_mgr.player.inventory)
		"toggle_settlement":
			if prog_views != null and WorldState.settlement != null:
				_close_all_modals()
				prog_views.open_settlement(WorldState.settlement, zone_mgr.player.inventory)
		"toggle_dogs":
			if dog_veh_views != null and WorldState.dog_kennel != null:
				_close_all_modals()
				dog_veh_views.open_dog_kennel(WorldState.dog_kennel, zone_mgr.player.inventory)
		"toggle_raiders":
			if prog_views != null and WorldState.raid_sys != null:
				_close_all_modals()
				prog_views.open_raiders(WorldState.raid_sys, zone_mgr.player.inventory)
		"escape":
			if map_view != null and map_view.is_location_dialog_open():
				map_view.close_location_dialog()
			else:
				_close_all_modals()


func _close_all_modals() -> void:
	if inv_view.visible: inv_view.close_dialog()
	if craft_view.visible: craft_view.close_dialog()
	if loot_view.visible: loot_view.close_dialog()
	if lift_view.visible: lift_view.close_dialog()
	if term_view.visible: term_view.close_dialog()
	if coupon_view.visible: coupon_view.close_dialog()
	if settings_view.visible: settings_view.close_dialog()
	if base_views != null: base_views.close_all()
	if perk_view != null: perk_view.close_modal()
	if bravo_view != null and bravo_view.visible: bravo_view.close_dialog()
	if port_lab_views != null: port_lab_views.close_all()
	if dog_veh_views != null: dog_veh_views.close_all()
	if prog_views != null: prog_views.close_all()
	if map_view != null and map_view.is_location_dialog_open(): map_view.close_location_dialog()
	util_views.close_utility()


func _process(_delta: float) -> void:
	if _toast_box != null:
		var blocked := InputHub.is_gameplay_blocked()
		_toast_box.visible = not blocked


func _clear_toasts() -> void:
	if _toast_box == null:
		return
	for ch in _toast_box.get_children():
		_toast_box.remove_child(ch)
		ch.queue_free()


func _push_toast(text: String, is_alert: bool = false) -> void:
	if _toast_box == null or text.is_empty():
		return
	# Cap visible stack to 2 clean LDoE notifications and suppress exact duplicates
	for existing in _toast_box.get_children():
		if existing.get_meta("toast_text", "") == text:
			return
	while _toast_box.get_child_count() >= 2:
		var oldest := _toast_box.get_child(0)
		_toast_box.remove_child(oldest)
		oldest.queue_free()

	# Exact APK GeneralPushNotification (Gradient_TwoWays #232828 horizontal soft fade, ZERO border!)
	# + NotifyHud warm amber (#F99F36) / off-white (#CCCAC4) typography
	var row := Control.new()
	row.set_meta("toast_text", text)
	row.custom_minimum_size = Vector2(740, 40)
	row.mouse_filter = Control.MOUSE_FILTER_IGNORE

	var bg := TextureRect.new()
	bg.set_anchors_preset(Control.PRESET_FULL_RECT)
	bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if UiSpriteHelper.apply_sprite(bg, "Gradient_TwoWays"):
		bg.stretch_mode = TextureRect.STRETCH_SCALE
		bg.modulate = Color(0.1373, 0.1569, 0.1569, 0.90)
		row.add_child(bg)
	else:
		bg.queue_free()
		var fallback := ColorRect.new()
		fallback.set_anchors_preset(Control.PRESET_FULL_RECT)
		fallback.color = Color(0.1373, 0.1569, 0.1569, 0.78)
		fallback.mouse_filter = Control.MOUSE_FILTER_IGNORE
		row.add_child(fallback)

	var lbl := Label.new()
	lbl.text = text
	lbl.set_anchors_preset(Control.PRESET_FULL_RECT)
	lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	lbl.add_theme_font_size_override("font_size", 18)
	# Exact APK colors: NotifyHud warm amber (0.9765, 0.6235, 0.2118) vs alert coral-red
	lbl.add_theme_color_override("font_color", Color(0.96, 0.36, 0.28) if is_alert else Color(0.9765, 0.6235, 0.2118))
	lbl.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.85))
	lbl.add_theme_constant_override("shadow_offset_x", 1)
	lbl.add_theme_constant_override("shadow_offset_y", 2)
	if UiSpriteHelper.font_bold() != null:
		lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	row.add_child(lbl)

	row.modulate.a = 0.0
	_toast_box.add_child(row)
	var tw := create_tween()
	tw.tween_property(row, "modulate:a", 1.0, 0.16)
	tw.tween_interval(2.4)
	tw.tween_property(row, "modulate:a", 0.0, 0.42)
	tw.tween_callback(row.queue_free)


func _load_or_init_save() -> void:
	var data := SaveStore.load_state()
	if data.is_empty():
		WorldState.create_authentic_starter_inventory(zone_mgr.player.inventory, zone_mgr.player.equipment)
		save_game()
		return
	if data.has("world"):
		WorldState.deserialize(data["world"] as Dictionary)
	if data.has("equipment"):
		zone_mgr.player.equipment.deserialize(data["equipment"] as Dictionary)
	zone_mgr.player.inventory.set_capacity(InventoryComp.BASE_POCKET_SLOTS + zone_mgr.player.equipment.get_bonus_slots())
	if data.has("inventory"):
		zone_mgr.player.inventory.deserialize(data["inventory"] as Array)
	if data.has("status"):
		zone_mgr.player.status.deserialize(data["status"] as Dictionary)
	var perk_max_hp := 100 + (WorldState.perks.get_bonus_max_hp() if WorldState.perks != null else 0)
	zone_mgr.player.health.max_hp = perk_max_hp
	if data.has("hp"):
		zone_mgr.player.health.hp = clampi(int(data["hp"]), 1, zone_mgr.player.health.max_hp)


func save_game() -> void:
	if zone_mgr == null or zone_mgr.player == null:
		return
	var t0 := Time.get_ticks_usec()
	SaveStore.save_state({
		"world": WorldState.serialize(),
		"inventory": zone_mgr.player.inventory.serialize(),
		"equipment": zone_mgr.player.equipment.serialize(),
		"status": zone_mgr.player.status.serialize(),
		"hp": zone_mgr.player.health.hp,
	})
	if DebugProfiler != null:
		DebugProfiler.log_event("save_io", {"ms": snappedf(float(Time.get_ticks_usec() - t0) * 0.001, 0.05)})


func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventKey and (event as InputEventKey).pressed and not (event as InputEventKey).echo:
		if (event as InputEventKey).keycode == KEY_F9:
			WorldState.player_level = maxi(WorldState.player_level, 18)
			WorldState.blueprint_points = maxi(WorldState.blueprint_points, 15)
			WorldState.bunker_code_known = true
			WorldState.chopper_built = true
			WorldState.chopper_fuel = WorldState.MAX_CHOPPER_FUEL
			WorldState.create_bunker_starter_inventory(zone_mgr.player.inventory, zone_mgr.player.equipment)
			save_game()
			EventBus.toast_requested.emit("Dev-набор активирован: Тактика, АК-47, Чоппер и код Бункера «Альфа»!")


func _notification(what: int) -> void:
	if what == NOTIFICATION_WM_CLOSE_REQUEST:
		save_game()
