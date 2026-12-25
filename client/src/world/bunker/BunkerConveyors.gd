class_name BunkerConveyors
extends Node3D
## Lobby Floor 1 coupon terminals & animated conveyor crate rollouts (Green/Yellow/Red ordered +x -> -x).

signal coupon_terminal_requested(tier: String)

const TIERS := [
	{"id": "green",  "name": "Терминал выживания (Зелёный)", "coupon": "coupon_green",  "cost": 20, "prefab": "bunker_chest_green",  "loot": "bunker_green_crate"},
	{"id": "yellow", "name": "Терминал снаряжения (Жёлтый)", "coupon": "coupon_yellow", "cost": 25, "prefab": "bunker_chest_yellow", "loot": "bunker_yellow_crate"},
	{"id": "red",    "name": "Боевой терминал (Красный)",    "coupon": "coupon_red",    "cost": 30, "prefab": "bunker_chest_red",    "loot": "bunker_red_crate"},
]

var _lanes: Dictionary = {} # tier_id -> Dictionary


func setup(spec: Dictionary) -> void:
	name = "BunkerConveyors"
	_lanes.clear()
	var convs: Array = (spec.get("conveyors", []) as Array).duplicate()
	# Authentic LDOE order: +x -> -x == Green, Yellow, Red!
	convs.sort_custom(func(a: Dictionary, b: Dictionary) -> bool:
		return float((a.get("pos", [0, 0, 0]) as Array)[0]) > float((b.get("pos", [0, 0, 0]) as Array)[0])
	)

	for i in range(mini(convs.size(), TIERS.size())):
		var cd := convs[i] as Dictionary
		var tcfg: Dictionary = TIERS[i] as Dictionary
		var tid := str(tcfg["id"])
		var sp_a: Array = cd.get("start_pos", [0, 0.82, 13.4])
		var ep_a: Array = cd.get("end_pos", [0, 0.82, 8.9])
		var sp := Vector3(float(sp_a[0]), float(sp_a[1]), float(sp_a[2]))
		var ep := Vector3(float(ep_a[0]), float(ep_a[1]), float(ep_a[2]))

		var dl: MeshInstance3D = SceneAssembler.build_render_item(cd["door_l"] as Dictionary, self, true) if cd.has("door_l") else null
		var dr: MeshInstance3D = SceneAssembler.build_render_item(cd["door_r"] as Dictionary, self, true) if cd.has("door_r") else null

		var ic := InteractableComp.new()
		ic.interact_id = "coupon_term_" + tid
		ic.interact_kind = "terminal"
		ic.display_name = str(tcfg["name"])
		ic.radius = 2.4
		ic.ring_radius = 0.9
		ic.position = Vector3(ep.x + 1.35, 0.0, ep.z - 0.6)
		ic.add_to_group("interactables")
		add_child(ic)
		ic.interacted.connect(func(_actor: Node3D) -> void: coupon_terminal_requested.emit(tid))

		_lanes[tid] = {
			"cfg": tcfg,
			"start": sp,
			"end": ep,
			"door_l": dl,
			"door_r": dr,
			"door_l_base": dl.position if dl != null else Vector3.ZERO,
			"door_r_base": dr.position if dr != null else Vector3.ZERO,
			"term_ic": ic,
			"spawned": false,
		}
		if WorldState.bunker_opened_conveyors.has(tid):
			_spawn_crate(tid, true)


func redeem_tier(tier_id: String, inv: InventoryComp) -> bool:
	if not _lanes.has(tier_id):
		return false
	var lane := _lanes[tier_id] as Dictionary
	if bool(lane["spawned"]):
		EventBus.toast_requested.emit("Ящик уже выдан в этом цикле!")
		return false
	var cfg := lane["cfg"] as Dictionary
	var cid := str(cfg["coupon"])
	var cost := int(cfg["cost"])
	if inv.count_item(cid) < cost:
		EventBus.toast_requested.emit("Недостаточно талонов (%d/%d)" % [inv.count_item(cid), cost])
		return false
	inv.remove_item(cid, cost)
	WorldState.bunker_opened_conveyors[tier_id] = true
	WorldState.notify_progression_event("open_coupon_crate", tier_id, 1)
	EventBus.floating_delta_requested.emit("-%d %s" % [cost, str(ConfigDB.get_item(cid).get("name", "талонов"))], false)
	_spawn_crate(tier_id, false)
	EventBus.bunker_state_changed.emit()
	return true


func _spawn_crate(tier_id: String, instant: bool) -> void:
	var lane := _lanes[tier_id] as Dictionary
	lane["spawned"] = true
	var cfg := lane["cfg"] as Dictionary
	var sp := lane["start"] as Vector3
	var ep := lane["end"] as Vector3

	var lc := LootContainer.new()
	lc.setup("conveyor_" + tier_id, str(cfg["name"]), str(cfg["prefab"]), str(cfg["loot"]), 1, 0.9)
	lc.position = ep if instant else sp
	add_child(lc)

	if instant:
		return

	# Authentic slow 3-phase rollout (1.25s shutters open -> 2.75s crate glide -> 1.25s shutters close)
	AudioHub.play_sfx("sounds_bunker_conveyor", -1.5)
	var dl := lane["door_l"] as MeshInstance3D
	var dr := lane["door_r"] as MeshInstance3D
	var dlb := lane["door_l_base"] as Vector3
	var drb := lane["door_r_base"] as Vector3

	var tw := create_tween()
	if dl != null:
		tw.parallel().tween_property(dl, "position", dlb + Vector3(-0.78, 0.0, 0.0), 1.25).set_trans(Tween.TRANS_SINE)
	if dr != null:
		tw.parallel().tween_property(dr, "position", drb + Vector3(0.78, 0.0, 0.0), 1.25).set_trans(Tween.TRANS_SINE)
	tw.tween_property(lc, "position", ep, 2.75).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
	if dl != null:
		tw.tween_property(dl, "position", dlb, 1.25).set_trans(Tween.TRANS_SINE)
	if dr != null:
		tw.parallel().tween_property(dr, "position", drb, 1.25).set_trans(Tween.TRANS_SINE)
