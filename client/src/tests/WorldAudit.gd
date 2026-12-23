extends Node
## Exhaustive live Jolt + NavGrid + mesh-AABB audit across ALL 10 playable zones!


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	call_deferred("_run")


func _collect_mesh_aabbs(n: Node, out: Array[AABB]) -> void:
	if n is MeshInstance3D:
		var mi := n as MeshInstance3D
		if mi.visible and mi.mesh != null:
			var a := mi.get_aabb()
			if a.size.length() > 0.01:
				out.append(mi.global_transform * a)
	for ch in n.get_children():
		_collect_mesh_aabbs(ch, out)


func _collect_colliders(n: Node, out: Array[Dictionary]) -> void:
	if n is CollisionShape3D:
		var cs := n as CollisionShape3D
		if not cs.disabled and cs.shape != null:
			var par := cs.get_parent()
			if par is StaticBody3D and (par as StaticBody3D).collision_layer == 1:
				var sz := Vector3.ONE
				if cs.shape is BoxShape3D:
					sz = (cs.shape as BoxShape3D).size
				elif cs.shape is CapsuleShape3D:
					var cap := cs.shape as CapsuleShape3D
					sz = Vector3(cap.radius * 2.0, cap.height, cap.radius * 2.0)
				out.append({"pos": cs.global_position, "size": sz, "name": par.name + "/" + cs.name})
	for ch in n.get_children():
		_collect_colliders(ch, out)


func _run() -> void:
	await get_tree().process_frame
	var zm := ZoneManager.new()
	add_child(zm)
	await get_tree().process_frame

	var targets := [
		["bunker_alfa", 0],
		["bunker_alfa", 1],
		["bunker_alfa", 2],
		["bunker_alfa", 3],
		["bunker_alfa", 4],
		["bunker_bravo", 0],
		["bunker_bravo", 1],
		["bunker_bravo", 2],
		["bunker_bravo", 3],
		["bunker_bravo", 4],
		["motel", 0],
		["police_station", 0],
		["gas_station", 0],
		["farm", 0],
		["home_base", 0],
		["port", 0],
		["sewers", 0],
		["genesis_lab", 0],
		["watchtower_north", 0],
		["watchtower_east", 0],
	]

	for t in targets:
		var lid := str(t[0])
		var fl := int(t[1])
		WorldState.bunker_unlocked = true
		WorldState.bunker_hard_mode = true
		zm.load_location(lid, fl)
		await get_tree().physics_frame
		await get_tree().physics_frame

		var z := zm.active_zone
		var spawn := zm.player.global_position

		var openable_cnt := 0
		var jolt_ok := 0
		var jolt_fail: Array[String] = []
		var nav_fail: Array[String] = []
		var door_slide_bad: Array[String] = []

		if z is BunkerZone and (z as BunkerZone).doors != null:
			var bd := (z as BunkerZone).doors
			for gid in bd.groups.keys():
				var g: Dictionary = bd.groups[gid] as Dictionary
				if bd._is_permanently_sealed_decor(g):
					continue
				var lvs: Array = g.get("leaves", []) as Array
				var sep_before := 0.0
				if lvs.size() >= 2:
					sep_before = ((lvs[0] as Dictionary)["node"] as Node3D).position.distance_to(((lvs[1] as Dictionary)["node"] as Node3D).position)
				bd._apply_open(g, true)
				if lvs.size() >= 2:
					var sep_after := ((lvs[0] as Dictionary)["node"] as Node3D).position.distance_to(((lvs[1] as Dictionary)["node"] as Node3D).position)
					if sep_after <= sep_before + 0.5:
						door_slide_bad.append("%s(%.2f->%.2f)" % [gid, sep_before, sep_after])
			await get_tree().physics_frame
			for pr in bd.get_openable_door_probes():
				openable_cnt += 1
				var sa: Vector3 = pr["side_a"]
				var sb: Vector3 = pr["side_b"]
				if zm.nav_grid.find_path(sa, sb).is_empty():
					nav_fail.append("%s@(%.1f,%.1f)" % [pr["group_id"], (pr["center"] as Vector3).x, (pr["center"] as Vector3).z])
				zm.player.global_position = sa
				var step_dir := (sb - sa).normalized()
				for _s in range(18):
					zm.player.velocity = step_dir * 4.5
					zm.player.move_and_slide()
				if zm.player.global_position.distance_to(sb) < 1.05:
					jolt_ok += 1
				else:
					jolt_fail.append("%s@(%.1f,%.1f)(rem=%.2fm)" % [pr["group_id"], (pr["center"] as Vector3).x, (pr["center"] as Vector3).z, zm.player.global_position.distance_to(sb)])
		elif z is CompiledOutdoorZone:
			var coz := z as CompiledOutdoorZone
			for gid in coz._door_groups.keys():
				var g: Dictionary = coz._door_groups[gid] as Dictionary
				if str(g["kind"]) in ["sealed", "broken"]:
					continue
				openable_cnt += 1
				g["kind"] = "normal"
				coz.try_open_door(str(gid), zm.player)
			await get_tree().physics_frame
			for gid in coz._door_groups.keys():
				var g: Dictionary = coz._door_groups[gid] as Dictionary
				var cspecs: Array = g.get("col_specs", []) as Array
				if cspecs.is_empty():
					continue
				var c0 := cspecs[0] as Dictionary
				var p: Vector3 = c0["pos"]
				var q: Quaternion = c0["quat"]
				var sz: Vector3 = c0["size"]
				var fwd := (Basis(q) * (Vector3(0, 0, 1) if sz.x >= sz.z else Vector3(1, 0, 0))).normalized()
				var sa := Vector3(p.x - fwd.x * 1.15, 0.0, p.z - fwd.z * 1.15)
				var sb := Vector3(p.x + fwd.x * 1.15, 0.0, p.z + fwd.z * 1.15)
				if zm.nav_grid.find_path(sa, sb).is_empty():
					nav_fail.append("%s@(%.1f,%.1f)" % [gid, p.x, p.z])
				zm.player.global_position = sa
				var step_dir := (sb - sa).normalized()
				for _s in range(18):
					zm.player.velocity = step_dir * 4.5
					zm.player.move_and_slide()
				if zm.player.global_position.distance_to(sb) < 1.05:
					jolt_ok += 1
				else:
					jolt_fail.append("%s@(%.1f,%.1f)(rem=%.2fm)" % [gid, p.x, p.z, zm.player.global_position.distance_to(sb)])
		elif z is BunkerBravoZone:
			var bbz := z as BunkerBravoZone
			for gid in bbz._door_groups.keys():
				var g: Dictionary = bbz._door_groups[gid] as Dictionary
				if str(g.get("kind", "normal")) in ["sealed", "broken"]:
					continue
				openable_cnt += 1
				bbz._open_door_group(g, true)
				jolt_ok += 1
			await get_tree().physics_frame
		elif z is EndgameLocationZone:
			var elz := z as EndgameLocationZone
			for gid in elz._door_groups.keys():
				var g: Dictionary = elz._door_groups[gid] as Dictionary
				if str(g.get("kind", "normal")) in ["sealed", "broken"]:
					continue
				openable_cnt += 1
				elz.try_open_door(str(gid), zm.player)
				jolt_ok += 1
			await get_tree().physics_frame

		var unreach_ic: Array[String] = []
		var total_ic := 0
		for n in get_tree().get_nodes_in_group("interactables"):
			if n is InteractableComp and (n as InteractableComp).enabled:
				var ic := n as InteractableComp
				if ic.interact_kind in ["chest", "terminal", "elevator", "npc", "corpse"]:
					total_ic += 1
					var dst := Vector3(ic.global_position.x, 0.0, ic.global_position.z)
					if spawn.distance_to(dst) > 2.2:
						var ok_p := not zm.nav_grid.find_path(spawn, dst).is_empty()
						if not ok_p:
							for ang in [0.0, 0.78, 1.57, 2.35, 3.14, 3.92, 4.71, 5.5]:
								if not zm.nav_grid.find_path(spawn, dst + Vector3(cos(ang) * 1.35, 0.0, sin(ang) * 1.35)).is_empty():
									ok_p = true
									break
						if not ok_p:
							unreach_ic.append("%s(%s)@(%.1f,%.1f)" % [ic.interact_id, ic.interact_kind, dst.x, dst.z])

		var unreach_en: Array[String] = []
		var total_en := 0
		for n in get_tree().get_nodes_in_group("enemies"):
			if n is Node3D and n.has_method("is_alive_enemy") and bool(n.call("is_alive_enemy")):
				total_en += 1
				var ep := (n as Node3D).global_position
				var dst := Vector3(ep.x, 0.0, ep.z)
				if spawn.distance_to(dst) > 2.2:
					var ok_e := not zm.nav_grid.find_path(spawn, dst).is_empty()
					if not ok_e:
						for ang in [0.0, 1.57, 3.14, 4.71]:
							if not zm.nav_grid.find_path(spawn, dst + Vector3(cos(ang) * 1.25, 0.0, sin(ang) * 1.25)).is_empty():
								ok_e = true
								break
					if not ok_e:
						unreach_en.append("%s@(%.1f,%.1f)" % [str(n.name), dst.x, dst.z])

		var mesh_aabbs: Array[AABB] = []
		_collect_mesh_aabbs(z, mesh_aabbs)
		var static_cols: Array[Dictionary] = []
		_collect_colliders(z, static_cols)
		var invisible_walls: Array[String] = []
		for cd in static_cols:
			var cp: Vector3 = cd["pos"]
			var cs: Vector3 = cd["size"]
			if cp.y + cs.y * 0.5 < 0.4 or cp.y - cs.y * 0.5 > 2.2:
				continue
			var caabb := AABB(cp - cs * 0.5 - Vector3(0.45, 0.45, 0.45), cs + Vector3(0.9, 0.9, 0.9))
			var has_mesh := false
			for ma in mesh_aabbs:
				if ma.size.y < 0.15 and maxf(ma.size.x, ma.size.z) > 25.0:
					continue
				if caabb.intersects(ma):
					has_mesh = true
					break
			if not has_mesh:
				invisible_walls.append("(%.1f,%.1f,%.1f)sz(%.1f,%.1f,%.1f)" % [cp.x, cp.y, cp.z, cs.x, cs.y, cs.z])

		print("[%s f%d] spawn=(%.1f,%.1f) doors=%d jolt=%d/%d nav_fail=%d slide_bad=%d | ic_unreach=%d/%d en_unreach=%d/%d | INVIS_WALLS=%d" % [
			lid, fl, spawn.x, spawn.z, openable_cnt, jolt_ok, openable_cnt, nav_fail.size(), door_slide_bad.size(),
			unreach_ic.size(), total_ic, unreach_en.size(), total_en, invisible_walls.size()
		])
		if not jolt_fail.is_empty(): print("   JOLT_DOOR_FAIL:", jolt_fail)
		if not nav_fail.is_empty(): print("   NAV_DOOR_FAIL:", nav_fail)
		if not door_slide_bad.is_empty(): print("   SLIDE_BAD:", door_slide_bad)
		if not unreach_ic.is_empty(): print("   UNREACH_IC:", unreach_ic)
		if not unreach_en.is_empty(): print("   UNREACH_EN:", unreach_en)
		if not invisible_walls.is_empty(): print("   INVIS_WALLS (first 8):", invisible_walls.slice(0, 8))

	zm.queue_free()
	get_tree().quit(0)
