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
var util_views: DeathAndUtilityViews = null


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

	_connect_signals()
	_load_or_init_save()
	zone_mgr.load_location(WorldState.current_location_id, WorldState.bunker_floor)


func _connect_signals() -> void:
	zone_mgr.modal_requested.connect(_on_modal_requested)
	zone_mgr.zone_ready.connect(func(lid: String, _f: int) -> void:
		map_view.bind_map(zone_mgr.global_map if lid == "global_map" else null)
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
	EventBus.player_died.connect(func() -> void: util_views.show_death())
	EventBus.modal_opened.connect(_on_eventbus_modal)

	lift_view.floor_selected.connect(func(tf: int) -> void:
		util_views.flash_loading("ПЕРЕХОД НА ЭТАЖ %d..." % tf)
		zone_mgr.load_location("bunker_alfa", tf)
	)
	term_view.code_accepted.connect(func() -> void:
		if zone_mgr.current_bunker != null and zone_mgr.current_bunker.elevators != null:
			zone_mgr.current_bunker.elevators.play_surface_open_animation()
		else:
			WorldState.bunker_unlocked = true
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
	)
	coupon_view.redeem_confirmed.connect(func(tid: String) -> void:
		if zone_mgr.current_bunker != null and zone_mgr.current_bunker.conveyors != null:
			zone_mgr.current_bunker.conveyors.redeem_tier(tid, zone_mgr.player.inventory)
			save_game()
	)
	map_view.enter_location.connect(func(lid: String) -> void:
		util_views.flash_loading("ЗАГРУЗКА: %s..." % str(ConfigDB.get_location(lid).get("name", lid)).to_upper())
		zone_mgr.load_location(lid, 0)
	)
	util_views.respawn_requested.connect(func() -> void:
		zone_mgr.player.health.reset(100)
		zone_mgr.player.status.hunger = 100.0
		zone_mgr.player.status.thirst = 100.0
		zone_mgr.player.state = PlayerController.State.IDLE
		zone_mgr.load_location("home_base", 0)
	)


func _on_modal_requested(kind: String, payload: Dictionary) -> void:
	match kind:
		"lift":
			lift_view.open_for_floor(int(payload.get("from_floor", WorldState.bunker_floor)))
		"keypad":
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


func _on_eventbus_modal(mname: String) -> void:
	if mname == "bunker_surface_exit":
		util_views.flash_loading("ПОДЪЁМ НА ПОВЕРХНОСТЬ...")
		zone_mgr.load_location("bunker_alfa", 0)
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
				zone_mgr.load_location("bunker_alfa", WorldState.bunker_floor)
			else:
				zone_mgr.load_location("global_map", 0)
		"toggle_build":
			if zone_mgr.current_home != null and zone_mgr.current_home.build_sys != null:
				var next_bm := not zone_mgr.current_home.build_sys.build_mode
				zone_mgr.current_home.build_sys.set_build_mode(next_bm)
				util_views.set_build_toolbar_visible(next_bm)
			else:
				EventBus.toast_requested.emit("Строительство доступно только на домашней базе!")
		"escape":
			_close_all_modals()


func _close_all_modals() -> void:
	if inv_view.visible: inv_view.close_dialog()
	if craft_view.visible: craft_view.close_dialog()
	if loot_view.visible: loot_view.close_dialog()
	if lift_view.visible: lift_view.close_dialog()
	if term_view.visible: term_view.close_dialog()
	if coupon_view.visible: coupon_view.close_dialog()
	util_views.close_utility()


func _load_or_init_save() -> void:
	var data := SaveStore.load_state()
	if data.is_empty():
		WorldState.current_location_id = "bunker_alfa"
		WorldState.bunker_floor = 0
		WorldState.bunker_code_known = true
		WorldState.create_bunker_starter_inventory(zone_mgr.player.inventory, zone_mgr.player.equipment)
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
	if data.has("hp"):
		zone_mgr.player.health.hp = clampi(int(data["hp"]), 1, zone_mgr.player.health.max_hp)


func save_game() -> void:
	if zone_mgr == null or zone_mgr.player == null:
		return
	SaveStore.save_state({
		"world": WorldState.serialize(),
		"inventory": zone_mgr.player.inventory.serialize(),
		"equipment": zone_mgr.player.equipment.serialize(),
		"status": zone_mgr.player.status.serialize(),
		"hp": zone_mgr.player.health.hp,
	})


func _notification(what: int) -> void:
	if what == NOTIFICATION_WM_CLOSE_REQUEST:
		save_game()
