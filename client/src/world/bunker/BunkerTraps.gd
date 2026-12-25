class_name BunkerTraps
extends Node3D
## Authentic Bunker Alfa 3D hazards using real APK prefabs from packs/prefabs.ldoepak:
## Floor 2 corridor spikes/thorns (Builder_Trap_Spikes + Infected_Thorn oriented by APK quat),
## Floor 3 gas room (LocationObject_Gas_Trap_Rotating + drifting mist + Gas Valve shutoff),
## periodic electro arcs (LocationObject_Electric_Trap) & steam jets, Floor 4 frost rooms,
## and single-use Blind One Arena Bunker_AlarmBox buttons.

var _traps: Array[Dictionary] = []
var _player: PlayerController = null
var _vfx: VfxPool = null
var _tick_accum: float = 0.0


func setup(spec: Dictionary, player: PlayerController, vfx: VfxPool, extra_traps: Array = []) -> void:
	name = "BunkerTraps"
	_player = player
	_vfx = vfx
	_traps.clear()

	var all_traps: Array = []
	for t_v in (spec.get("traps", []) as Array):
		if t_v is Dictionary:
			var k := str((t_v as Dictionary).get("kind", "steam"))
			if k == "boss_stun":
				continue # StateActivatorTrap wall colliders are NOT alarm buttons
			all_traps.append(t_v)
	for e_v in extra_traps:
		if e_v is Dictionary:
			all_traps.append(e_v)

	for t_v in all_traps:
		var td := t_v as Dictionary
		var pa: Array = td.get("pos", [0, 0, 0])
		var sa: Array = td.get("size", [2.0, 1.0, 2.0])
		var qa: Array = td.get("quat", [0.0, 0.0, 0.0, 1.0])
		var pos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var sx := maxf(0.6, float(sa[0]))
		var sz := maxf(0.4, float(sa[2]))
		var q := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
		if q.length_squared() < 0.01:
			q = Quaternion.IDENTITY
		var kind := str(td.get("kind", "steam"))

		var built := _build_trap_visual(kind, sx, sz, q, pos)
		var vis := built["root"] as Node3D
		vis.position = pos
		vis.quaternion = q
		add_child(vis)

		if kind == "alarm_box":
			var bic := InteractableComp.new()
			bic.interact_id = "boss_alarm_%d" % _traps.size()
			bic.interact_kind = "terminal"
			bic.display_name = "Кнопка тревоги (одноразовая — сбить кормление)"
			bic.radius = 2.6
			bic.ring_radius = 0.9
			bic.position = pos
			bic.add_to_group("interactables")
			add_child(bic)
			bic.interacted.connect(func(_actor: Node3D) -> void:
				bic.enabled = false
				vis.visible = false
				AudioHub.play_sfx("sounds_bunker_hard_mode_alarm", -2.0)
				var interrupted := false
				for en in get_tree().get_nodes_in_group("enemies"):
					if en is EnemyController and (en as EnemyController).interrupt_boss_feeding():
						interrupted = true
				if not interrupted:
					EventBus.toast_requested.emit("Сирена использована впустую! Нажимайте её, когда Слепой кормится.")
			)

		_traps.append({
			"kind": kind,
			"pos": pos,
			"inv_quat": q.inverse(),
			"half_x": maxf(0.55, sx * 0.5),
			"half_z": maxf(0.45, sz * 0.5),
			"radius": maxf(0.8, maxf(sx, sz) * 0.5),
			"visual": vis,
			"fx_node": built.get("fx", null),
			"rot_node": built.get("rot", null),
			"phase": randf() * 4.0,
			"periodic": kind in ["electro", "steam"],
			"active_now": true,
		})


func get_trap_count() -> int:
	return _traps.size()


func get_traps_info() -> Array[Dictionary]:
	return _traps


func sync_fog_visibility(fog: BunkerFogOfWar, player_pos: Vector3) -> void:
	if fog == null:
		return
	for tr in _traps:
		var vis := tr["visual"] as Node3D
		if is_instance_valid(vis):
			if str(tr["kind"]) == "gas" and WorldState.bunker_gas_valve_closed:
				vis.visible = false
			else:
				vis.visible = fog.is_point_revealed(tr["pos"] as Vector3, player_pos)


func _build_trap_visual(kind: String, sx: float, sz: float, q: Quaternion, world_pos: Vector3 = Vector3.ZERO) -> Dictionary:
	var n := Node3D.new()
	n.name = "Trap_%s" % kind
	var fx_node: Node3D = null
	var rot_node: Node3D = null

	match kind:
		"fungus_hands", "spikes":
			var strip_len := maxf(1.4, sx)
			var strip_depth := clampf(sz, 0.45, 0.60)
			# Always push uniform 3D Builder_Trap_Spikes cleanly away from corridor walls toward x=0
			var local_z_world := q * Vector3(0.0, 0.0, 1.0)
			var inward_sign := 1.0
			if absf(world_pos.x) > 0.25 and absf(local_z_world.x) > 0.25:
				inward_sign = 1.0 if (local_z_world.x * (-world_pos.x) >= 0.0) else -1.0
			var z_in := 0.44 * inward_sign
			var count := maxi(1, int(round(strip_len / 1.25)))
			var seg_w := strip_len / float(count)
			for i in range(count):
				var lx := -strip_len * 0.5 + seg_w * (float(i) + 0.5)
				var sp := RigBuilder.build_prefab("Builder_Trap_Spikes", true)
				if sp.get_child_count() > 0:
					sp.name = "Spikes_%d" % i
					sp.position = Vector3(lx, 0.0, z_in)
					sp.scale = Vector3(
						clampf(seg_w / 1.55, 0.52, 0.96),
						0.76,
						clampf(strip_depth / 1.35, 0.34, 0.50)
					)
					n.add_child(sp)
				else:
					var fb := _make_fallback_spike_strip(seg_w, strip_depth)
					fb.position = Vector3(lx, 0.0, z_in)
					n.add_child(fb)

			var stain := MeshInstance3D.new()
			stain.name = "SpikeFloorShadow"
			var pm := PlaneMesh.new()
			pm.size = Vector2(strip_len * 0.94, maxf(0.68, strip_depth * 1.15))
			stain.mesh = pm
			var smat := StandardMaterial3D.new()
			smat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
			smat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
			smat.albedo_color = Color(0.05, 0.03, 0.03, 0.62)
			smat.no_depth_test = false
			stain.material_override = smat
			stain.position = Vector3(0.0, 0.025, z_in)
			n.add_child(stain)

		"electro":
			# Authentic 3D APK Electric_Trap emitter pillars + periodic glowing cyan lightning arc!
			var span := maxf(1.6, sx)
			var half_span := span * 0.5
			for side in [-1.0, 1.0]:
				var em := RigBuilder.build_prefab("LocationObject_Electric_Trap_OneEmmitter", true)
				if em.get_child_count() > 0:
					# OneEmmitter child mesh sits at local z=+2.5 -> re-center directly on pillar origin
					for ch in em.get_children():
						if ch is Node3D:
							(ch as Node3D).position = Vector3.ZERO
					em.position = Vector3(side * half_span, 0.0, 0.0)
					em.scale = Vector3(0.75, 0.82, 0.75)
					n.add_child(em)
				else:
					var post := MeshInstance3D.new()
					var pc := CylinderMesh.new()
					pc.top_radius = 0.14; pc.bottom_radius = 0.18; pc.height = 1.8
					post.mesh = pc
					post.position = Vector3(side * half_span, 0.9, 0.0)
					n.add_child(post)

			fx_node = Node3D.new()
			fx_node.name = "ElectroArcFx"
			var arc_mat := StandardMaterial3D.new()
			arc_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
			arc_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
			arc_mat.blend_mode = BaseMaterial3D.BLEND_MODE_ADD
			arc_mat.albedo_color = Color(0.32, 0.82, 1.0, 0.88)
			for h_y in [0.55, 1.15, 1.55]:
				var beam := MeshInstance3D.new()
				var bc := CylinderMesh.new()
				bc.top_radius = 0.045; bc.bottom_radius = 0.045; bc.height = span
				beam.mesh = bc
				beam.rotation_degrees = Vector3(0.0, 0.0, 90.0)
				beam.position = Vector3(0.0, h_y, 0.0)
				beam.material_override = arc_mat
				fx_node.add_child(beam)
			var elight := OmniLight3D.new()
			elight.light_color = Color(0.35, 0.82, 1.0)
			elight.light_energy = 1.6
			elight.omni_range = 4.2
			elight.position = Vector3(0.0, 1.1, 0.0)
			fx_node.add_child(elight)
			n.add_child(fx_node)

		"gas":
			# Authentic APK LocationObject_Gas_Trap_Rotating nozzles + layered soft drifting toxic green mist!
			var nozzle := RigBuilder.build_prefab("LocationObject_Gas_Trap_Rotating", true)
			if nozzle.get_child_count() > 0:
				nozzle.scale = Vector3(1.5, 1.5, 1.5)
				n.add_child(nozzle)
				rot_node = nozzle

			fx_node = Node3D.new()
			fx_node.name = "GasMistFx"
			var gmat := StandardMaterial3D.new()
			gmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
			gmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
			gmat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
			gmat.albedo_color = Color(0.24, 0.72, 0.22, 0.22)
			var puff_m := SphereMesh.new()
			puff_m.radial_segments = 12
			puff_m.rings = 6
			var cols := maxi(2, int(round(sx / 3.0)))
			var rows := maxi(2, int(round(sz / 3.0)))
			for ix in range(cols):
				for iz in range(rows):
					var px := -sx * 0.36 + (sx * 0.72) * (float(ix) / float(maxi(1, cols - 1)))
					var pz := -sz * 0.36 + (sz * 0.72) * (float(iz) / float(maxi(1, rows - 1)))
					var puff := MeshInstance3D.new()
					puff.mesh = puff_m
					puff.material_override = gmat
					puff.position = Vector3(px, 0.55 + 0.15 * float((ix + iz) % 2), pz)
					puff.scale = Vector3(2.1, 0.65, 2.1)
					fx_node.add_child(puff)
			n.add_child(fx_node)

		"steam":
			# Authentic 3D APK pipe emitter + periodic pressurized steam cloud jet!
			var em_s := RigBuilder.build_prefab("LocationObject_Gas_Trap_Rotating", true)
			if em_s.get_child_count() > 0:
				em_s.scale = Vector3(1.15, 1.15, 1.15)
				n.add_child(em_s)
			fx_node = Node3D.new()
			fx_node.name = "SteamJetFx"
			var st_mat := StandardMaterial3D.new()
			st_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
			st_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
			st_mat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
			st_mat.albedo_color = Color(0.86, 0.90, 0.92, 0.34)
			var sm := SphereMesh.new()
			sm.radial_segments = 10; sm.rings = 6
			for k in range(3):
				var jet := MeshInstance3D.new()
				jet.mesh = sm
				jet.material_override = st_mat
				jet.position = Vector3(0.0, 0.35 + float(k) * 0.45, 0.0)
				var sc := 0.55 + float(k) * 0.25
				jet.scale = Vector3(sc * 1.4, sc * 0.65, sc * 1.1)
				fx_node.add_child(jet)
			n.add_child(fx_node)

		"frost":
			# Subtle translucent icy frost sheen across Floor 4 freezing chambers
			var fm := MeshInstance3D.new()
			var pm_f := PlaneMesh.new()
			pm_f.size = Vector2(sx, sz)
			fm.mesh = pm_f
			var fmat := StandardMaterial3D.new()
			fmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
			fmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
			fmat.albedo_color = Color(0.55, 0.84, 1.0, 0.14)
			fm.material_override = fmat
			fm.position.y = 0.03
			n.add_child(fm)

		"alarm_box":
			var am := AssetRegistry.get_mesh("Bunker_AlarmBox")
			if am != null:
				var ami := MeshInstance3D.new()
				ami.name = "Bunker_AlarmBox"
				ami.mesh = am
				ami.position = Vector3(0.0, 1.0, 0.0)
				n.add_child(ami)
			else:
				var ab := MeshInstance3D.new()
				var bx := BoxMesh.new()
				bx.size = Vector3(0.32, 0.42, 0.16)
				ab.mesh = bx
				var amat := StandardMaterial3D.new()
				amat.albedo_color = Color(0.86, 0.22, 0.16)
				ab.material_override = amat
				ab.position = Vector3(0.0, 1.1, 0.0)
				n.add_child(ab)

		_:
			var sp_def := RigBuilder.build_prefab("Builder_Trap_Spikes", true)
			if sp_def.get_child_count() > 0:
				sp_def.scale = Vector3(0.85, 0.80, 0.85)
				n.add_child(sp_def)

	return {"root": n, "fx": fx_node, "rot": rot_node}


func _make_fallback_spike_strip(w: float, d: float) -> Node3D:
	var g := Node3D.new()
	var mat := StandardMaterial3D.new()
	mat.albedo_color = Color(0.38, 0.30, 0.22)
	mat.roughness = 0.85
	var cone := CylinderMesh.new()
	cone.top_radius = 0.015; cone.bottom_radius = 0.085; cone.height = 0.85
	for i in range(4):
		var s := MeshInstance3D.new()
		s.mesh = cone
		s.material_override = mat
		s.position = Vector3(-w * 0.36 + w * 0.24 * float(i), 0.38, (0.14 if i % 2 == 0 else -0.14) * d)
		s.rotation_degrees = Vector3(16.0 if i % 2 == 0 else -16.0, 0.0, -8.0 + float(i) * 5.0)
		g.add_child(s)
	return g


func _process(delta: float) -> void:
	if not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD:
		return
	_tick_accum += delta
	for tr in _traps:
		tr["phase"] = float(tr["phase"]) + delta
		var vis := tr["visual"] as Node3D
		if not is_instance_valid(vis):
			continue
		var kind := str(tr["kind"])
		if kind == "gas" and WorldState.bunker_gas_valve_closed:
			vis.visible = false
			continue
		var fx_v: Variant = tr.get("fx_node", null)
		var fx := fx_v as Node3D if fx_v is Node3D else null
		var rot_v: Variant = tr.get("rot_node", null)
		if rot_v is Node3D and is_instance_valid(rot_v as Node3D):
			(rot_v as Node3D).rotation.y += delta * 0.9
		if bool(tr.get("periodic", false)):
			# Exact PeriodTrapDamageController periodic cycle: 2.2s ON / 2.2s OFF
			var active_now := fmod(float(tr["phase"]), 4.4) < 2.2
			tr["active_now"] = active_now
			if is_instance_valid(fx):
				fx.visible = active_now
				if active_now and kind == "electro":
					fx.scale = Vector3(1.0, 0.92 + 0.16 * absf(sin(float(tr["phase"]) * 28.0)), 1.0)
				elif active_now and kind == "steam":
					var p := 0.88 + 0.22 * sin(float(tr["phase"]) * 7.5)
					fx.scale = Vector3(p, p, p)
		else:
			tr["active_now"] = true
			if kind == "gas" and is_instance_valid(fx):
				var drift := 0.95 + 0.07 * sin(float(tr["phase"]) * 1.8)
				fx.scale = Vector3(drift, 1.0, drift)

	if _tick_accum < 0.85:
		return
	_tick_accum = 0.0
	for tr in _traps:
		var kind := str(tr["kind"])
		if kind in ["alarm_box", "frost"]:
			continue
		if kind == "gas" and WorldState.bunker_gas_valve_closed:
			continue
		if not bool(tr.get("active_now", true)):
			continue
		var pos := tr["pos"] as Vector3
		var inv_q: Quaternion = tr.get("inv_quat", Quaternion.IDENTITY) as Quaternion
		var rel := inv_q * (_player.global_position - pos)
		var inside := absf(rel.x) <= float(tr["half_x"]) + 0.28 and absf(rel.z) <= float(tr["half_z"]) + 0.28
		if inside:
			if kind == "gas" and _player.equipment != null and _player.equipment.has_gas_mask():
				_player.equipment.damage_gas_mask(1)
				continue
			var dmg := 6 if kind == "gas" else (8 if kind == "electro" else 5)
			_player.receive_enemy_hit(dmg, kind == "gas", null)
			if kind in ["fungus_hands", "spikes"]:
				EventBus.toast_requested.emit("Ловушка с шипами наносит урон!")
			elif kind == "gas":
				AudioHub.play_sfx("sounds_other_trap_gas", -5.0)
				EventBus.toast_requested.emit("Утечка ядовитого газа! Наденьте противогаз или закройте вентиль.")
			elif kind == "electro":
				EventBus.toast_requested.emit("Электрический разряд! Проходите в паузу между импульсами.")
			elif kind == "steam":
				EventBus.toast_requested.emit("Горячий пар! Проходите в паузу между выбросами.")
