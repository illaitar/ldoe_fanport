class_name BunkerDoors
extends Node3D
## Deterministic grouped Bunker Alfa doorways: immediate Jolt + NavGrid sync,
## double-door leaf pairing, and strict normal/sealed/broken/overseer/crowbar/boss rules.

signal door_opened(group_id: String, world_pos: Vector3)

var floor_idx: int = 1
var nav_grid: NavGrid = null
var groups: Dictionary = {} # group_id -> Dictionary


func setup(p_floor: int, spec: Dictionary, assembled_doors: Array, p_nav: NavGrid) -> void:
	name = "BunkerDoors"
	floor_idx = p_floor
	nav_grid = p_nav
	groups.clear()

	# 1. Group door leaves by exact APK group_id
	for entry_v in assembled_doors:
		var entry := entry_v as Dictionary
		var ds: Dictionary = entry["spec"] as Dictionary
		var leaf := entry["node"] as MeshInstance3D
		var gid := str(ds.get("group_id", ""))
		if gid.is_empty():
			continue
		if not groups.has(gid):
			var rp: Array = ds.get("root_pos", ds.get("pos", [0, 0, 0]))
			groups[gid] = {
				"group_id": gid,
				"kind": str(ds.get("door_kind", "normal")),
				"root_pos": Vector3(float(rp[0]), float(rp[1]), float(rp[2])),
				"leaves": [],
				"colliders": [],
				"col_specs": [],
				"open": false,
				"interact": null,
			}
		var g: Dictionary = groups[gid] as Dictionary
		(g["leaves"] as Array).append({"node": leaf, "closed_pos": leaf.position, "name": str(ds.get("name", ""))})

	# 2. Create Layer-2 BoxColliders for door_colliders and pair each to closest group
	var door_body := StaticBody3D.new()
	door_body.name = "DoorColliders"
	door_body.collision_layer = 2 # Layer 2 = Door
	door_body.collision_mask = 0
	add_child(door_body)

	var unpaired_idx := 0
	for dc_v in (spec.get("door_colliders", []) as Array):
		if not (dc_v is Dictionary):
			continue
		var dc := dc_v as Dictionary
		var pa: Array = dc.get("pos", [0, 1, 0])
		var sa: Array = dc.get("size", [1.5, 2.2, 0.3])
		var qa: Array = dc.get("quat", [0, 0, 0, 1])
		var dpos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var dsz := Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		var dq := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()

		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		bs.size = dsz
		cs.shape = bs
		cs.transform = Transform3D(Basis(dq), dpos)
		door_body.add_child(cs)

		# Pair with nearest door group within 2.4m
		var best_gid := ""
		var best_d := 2.4
		for gid in groups.keys():
			var rp: Vector3 = (groups[gid] as Dictionary)["root_pos"] as Vector3
			var d := Vector2(rp.x - dpos.x, rp.z - dpos.z).length()
			if d < best_d:
				best_d = d
				best_gid = str(gid)
		if best_gid.is_empty():
			# Recover unnamed APK doorways (e.g., 3 north Lobby locker doors at z=16!) so they never stay permanently blocked!
			unpaired_idx += 1
			best_gid = "dg_recovered_%d" % unpaired_idx
			groups[best_gid] = {
				"group_id": best_gid,
				"kind": "normal",
				"root_pos": Vector3(dpos.x, 0.0, dpos.z),
				"leaves": [],
				"colliders": [],
				"col_specs": [],
				"open": false,
				"interact": null,
			}
			# Grab any nearby door MeshInstance3D inside parent StaticWorld so it visibly slides open too
			var pnode := get_parent()
			if pnode != null:
				var sw := pnode.get_node_or_null("StaticWorld")
				if sw != null:
					for ch in sw.get_children():
						if ch is MeshInstance3D:
							var cmi := ch as MeshInstance3D
							if Vector2(cmi.position.x - dpos.x, cmi.position.z - dpos.z).length() < 1.25 and absf(cmi.position.y - 0.95) < 1.2:
								var mb := cmi.get_aabb().size
								if mb.y > 1.3 and mb.y < 3.2 and minf(mb.x, mb.z) < 0.65:
									(groups[best_gid]["leaves"] as Array).append({"node": cmi, "closed_pos": cmi.position, "name": cmi.name})
		var g: Dictionary = groups[best_gid] as Dictionary
		(g["colliders"] as Array).append(cs)
		(g["col_specs"] as Array).append({"pos": dpos, "size": dsz, "quat": dq})
		if not g.has("door_nav_ids"):
			g["door_nav_ids"] = []
		if nav_grid != null:
			var didx := nav_grid.register_door_box(dpos, dsz, dq)
			if didx >= 0:
				(g["door_nav_ids"] as Array).append(didx)

	# 3. Attach InteractableComp centered on actual doorway geometry & restore persisted open doors
	for gid in groups.keys():
		var g: Dictionary = groups[gid] as Dictionary
		var kind := str(g["kind"])
		var center_xz := _compute_door_center(g)
		g["center_pos"] = center_xz
		var ic := InteractableComp.new()
		ic.interact_id = "door_" + str(gid)
		ic.interact_kind = "door"
		ic.display_name = _label_for_kind(kind)
		ic.radius = 1.65 if (kind == "sealed" or kind == "broken") else 2.25
		ic.ring_radius = 0.72 if (kind == "sealed" or kind == "broken") else 0.85
		ic.position = Vector3(center_xz.x, 0.0, center_xz.z)
		ic.add_to_group("interactables")
		add_child(ic)
		g["interact"] = ic
		ic.interacted.connect(func(actor: Node3D) -> void: try_open_door(str(gid), actor))

		if WorldState.is_door_opened(floor_idx, str(gid)):
			_apply_open(g, true)


func _compute_door_center(g: Dictionary) -> Vector3:
	var cspecs: Array = g.get("col_specs", []) as Array
	if not cspecs.is_empty():
		var acc := Vector3.ZERO
		for cs_v in cspecs:
			acc += (cs_v as Dictionary)["pos"] as Vector3
		acc /= float(cspecs.size())
		return Vector3(acc.x, 0.0, acc.z)
	var leaves: Array = g.get("leaves", []) as Array
	if not leaves.is_empty():
		var acc2 := Vector3.ZERO
		for lv in leaves:
			acc2 += (lv as Dictionary)["closed_pos"] as Vector3
		acc2 /= float(leaves.size())
		return Vector3(acc2.x, 0.0, acc2.z)
	var rp: Vector3 = g["root_pos"] as Vector3
	return Vector3(rp.x, 0.0, rp.z)


func _is_permanently_sealed_decor(g: Dictionary) -> bool:
	var kind := str(g.get("kind", "normal"))
	if kind != "broken":
		return false
	# Lobby's far-north off-map decorative broken door dg_30 (z=38) is permanently sealed;
	# Floor 4's in-bounds broken wing doors (dg_15, dg_42) are prying-openable progression doors!
	var rp: Vector3 = g.get("root_pos", Vector3.ZERO) as Vector3
	return floor_idx == 1 and rp.z > 30.0


func try_open_door(group_id: String, actor: Node3D) -> bool:
	if not groups.has(group_id):
		return false
	var g: Dictionary = groups[group_id] as Dictionary
	if bool(g["open"]):
		return true
	var kind := str(g["kind"])
	if _is_permanently_sealed_decor(g):
		EventBus.toast_requested.emit("Дверь заклинила — её невозможно открыть")
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
		return false
	if kind == "boss" and not WorldState.bunker_hard_mode:
		EventBus.toast_requested.emit("Доступно только в режиме протокола безопасности")
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
		return false
	if kind.begins_with("burglar_"):
		var req_lv := int(kind.trim_prefix("burglar_"))
		if WorldState.perks == null or not WorldState.perks.can_unlock_burglar_lock(req_lv):
			EventBus.toast_requested.emit("Требуется навык «Взломщик» Ур.%d!" % req_lv)
			AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
			return false
	if kind == "hacker":
		if WorldState.perks == null or not WorldState.perks.has_hacker():
			EventBus.toast_requested.emit("Требуется навык «Хакер» для взлома терминала!")
			AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
			return false
	if kind == "crowbar" and actor is PlayerController:
		var pc := actor as PlayerController
		var used_cb := pc.equipment.consume_tool_durability("crowbar", pc.inventory, 5)
		if not used_cb:
			EventBus.toast_requested.emit("Нужен лом, чтобы взломать дверь")
			return false
		EventBus.toast_requested.emit("Дверь взломана ломом (-5 прочности)")
	_apply_open(g, false)
	WorldState.mark_door_opened(floor_idx, group_id)
	AudioHub.play_sfx("sounds_hydraulic_door", -3.0)
	door_opened.emit(group_id, g.get("center_pos", g["root_pos"]) as Vector3)
	return true


func _apply_open(g: Dictionary, instant: bool) -> void:
	g["open"] = true
	var ic := g.get("interact") as InteractableComp
	if ic != null:
		ic.enabled = false
	for cs_v in (g["colliders"] as Array):
		(cs_v as CollisionShape3D).disabled = true
	if nav_grid != null:
		var dids: Array = g.get("door_nav_ids", []) as Array
		if not dids.is_empty():
			for did_v in dids:
				nav_grid.set_door_open(int(did_v), true)
		else:
			for cspec_v in (g["col_specs"] as Array):
				var cspec := cspec_v as Dictionary
				nav_grid.stamp_box(cspec["pos"] as Vector3, (cspec["size"] as Vector3) + Vector3(0.45, 0.0, 0.45), cspec["quat"] as Quaternion, false)
	var leaves: Array = g["leaves"] as Array
	# Compute exact geometric outward slide direction so mirrored Unity->Godot double doors ALWAYS open outward!
	var mid := Vector3.ZERO
	if leaves.size() >= 2:
		for lv in leaves:
			mid += (lv as Dictionary)["closed_pos"] as Vector3
		mid /= float(leaves.size())
	else:
		mid = g.get("center_pos", g["root_pos"]) as Vector3
	for li in range(leaves.size()):
		var ld := leaves[li] as Dictionary
		var leaf := ld["node"] as MeshInstance3D
		var base_p := ld["closed_pos"] as Vector3
		var slide_dir := Vector3.ZERO
		if leaves.size() >= 2:
			var out_v := base_p - mid
			out_v.y = 0.0
			if out_v.length_squared() > 0.001:
				slide_dir = out_v.normalized() * 1.18
			else:
				var sgn := 1.0 if li == 0 else -1.0
				slide_dir = leaf.global_transform.basis.x.normalized() * (1.18 * sgn)
		else:
			# Single leaf slides along its doorway axis away from the doorway center into the wall pocket
			var axis := leaf.global_transform.basis.x
			axis.y = 0.0
			axis = axis.normalized() if axis.length_squared() > 0.001 else Vector3(1, 0, 0)
			var delta_v := base_p - (g["root_pos"] as Vector3)
			delta_v.y = 0.0
			var sgn := 1.0 if delta_v.dot(axis) >= 0.0 else -1.0
			slide_dir = axis * (1.18 * sgn)
		var target_p := base_p + slide_dir
		if instant:
			leaf.position = target_p
		else:
			var tw := leaf.create_tween()
			tw.tween_property(leaf, "position", target_p, 0.42).set_trans(Tween.TRANS_SINE)


func get_openable_door_probes() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for gid in groups.keys():
		var g: Dictionary = groups[gid] as Dictionary
		if _is_permanently_sealed_decor(g) or str(g["kind"]) in ["boss", "crowbar"]:
			continue
		var cspecs: Array = g["col_specs"] as Array
		if cspecs.is_empty():
			continue
		var c0 := cspecs[0] as Dictionary
		var p := c0["pos"] as Vector3
		var q := c0["quat"] as Quaternion
		var fwd := (Basis(q) * Vector3(0, 0, 1)).normalized()
		out.append({
			"group_id": str(gid),
			"center": Vector3(p.x, 0.0, p.z),
			"side_a": Vector3(p.x - fwd.x * 1.1, 0.0, p.z - fwd.z * 1.1),
			"side_b": Vector3(p.x + fwd.x * 1.1, 0.0, p.z + fwd.z * 1.1),
		})
	return out


func _label_for_kind(kind: String) -> String:
	match kind:
		"sealed": return "Открыть защитную дверь"
		"broken": return "Взломать заклинившую дверь"
		"boss": return "Дверь арены (Протокол)"
		"crowbar": return "Взломать ломом"
		"overseer": return "Дверь терминала"
		_: return "Открыть дверь"
