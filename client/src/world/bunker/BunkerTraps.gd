class_name BunkerTraps
extends Node3D
## Authentic Bunker Alfa hazards: fungus_hands, periodic steam/electro traps, Floor 3 gas room
## (Gas Mask immunity + durability drain + Gas Valve shutoff), Floor 4 frost/spike zones,
## and single-use Blind One Arena Bunker_AlarmBox buttons!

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
				continue # StateActivatorTrap wall colliders are NOT alarm buttons!
			all_traps.append(t_v)
	for e_v in extra_traps:
		if e_v is Dictionary:
			all_traps.append(e_v)

	for t_v in all_traps:
		var td := t_v as Dictionary
		var pa: Array = td.get("pos", [0, 0, 0])
		var sa: Array = td.get("size", [2.0, 1.0, 2.0])
		var pos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var sx := maxf(1.2, float(sa[0]))
		var sz := maxf(1.2, float(sa[2]))
		var r := maxf(1.0, maxf(sx, sz) * 0.5)
		var kind := str(td.get("kind", "steam"))

		var vis := _build_trap_visual(kind, sx, sz)
		vis.position = pos
		add_child(vis)

		if kind == "alarm_box":
			# Exact APK single-use Bunker_AlarmBox button for Blind One feeding interruption!
			var am := AssetRegistry.get_mesh("Bunker_AlarmBox")
			if am != null:
				var ami := MeshInstance3D.new()
				ami.mesh = am
				ami.position = Vector3(0.0, 1.0, 0.0)
				vis.add_child(ami)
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
				bic.enabled = false # Single-use per Blind One fight (matching real LDoE!)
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
			"half_x": sx * 0.5,
			"half_z": sz * 0.5,
			"radius": r,
			"visual": vis,
			"phase": randf() * 4.0,
			"periodic": kind in ["electro", "steam"],
		})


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


func _build_trap_visual(kind: String, sx: float, sz: float) -> Node3D:
	var n := Node3D.new()
	var m := MeshInstance3D.new()
	if kind in ["gas", "frost"]:
		var bm := BoxMesh.new()
		bm.size = Vector3(sx, 0.08, sz)
		m.mesh = bm
	else:
		var cm := CylinderMesh.new()
		var rad := maxf(0.85, maxf(sx, sz) * 0.42)
		cm.top_radius = rad
		cm.bottom_radius = rad
		cm.height = 0.06
		m.mesh = cm
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	match kind:
		"fungus_hands":
			mat.albedo_color = Color(0.58, 0.14, 0.12, 0.42)
		"gas":
			mat.albedo_color = Color(0.22, 0.78, 0.24, 0.34)
		"electro":
			mat.albedo_color = Color(0.28, 0.65, 0.98, 0.48)
		"frost":
			mat.albedo_color = Color(0.45, 0.80, 1.0, 0.22)
		"alarm_box":
			mat.albedo_color = Color(0.95, 0.72, 0.18, 0.50)
		_: # steam / spikes
			mat.albedo_color = Color(0.82, 0.85, 0.88, 0.30)
	m.material_override = mat
	m.position.y = 0.05
	n.add_child(m)
	return n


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
		if bool(tr.get("periodic", false)):
			# Exact PeriodTrapDamageController periodic cycle: 2.2s ON / 2.2s OFF so player can time crossing!
			var active_now := fmod(float(tr["phase"]), 4.4) < 2.2
			vis.scale = Vector3(1.0, 1.0, 1.0) if active_now else Vector3(0.45, 1.0, 0.45)
			tr["active_now"] = active_now
		else:
			var pulse := 0.94 + 0.06 * sin(float(tr["phase"]) * 3.6)
			vis.scale = Vector3(pulse, 1.0, pulse)
			tr["active_now"] = true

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
		var dx := absf(_player.global_position.x - pos.x)
		var dz := absf(_player.global_position.z - pos.z)
		var inside := (dx <= float(tr["half_x"]) and dz <= float(tr["half_z"])) if kind == "gas" else (Vector2(dx, dz).length() <= float(tr["radius"]))
		if inside:
			if kind == "gas" and _player.equipment != null and _player.equipment.has_gas_mask():
				_player.equipment.damage_gas_mask(1)
				continue
			var dmg := 6 if kind == "gas" else (8 if kind == "electro" else 5)
			_player.receive_enemy_hit(dmg, kind == "gas", null)
			if kind == "fungus_hands":
				EventBus.toast_requested.emit("Споровый грибок наносит урон!")
			elif kind == "gas":
				AudioHub.play_sfx("sounds_other_trap_gas", -5.0)
				EventBus.toast_requested.emit("Утечка ядовитого газа! Наденьте противогаз или закройте вентиль.")
			elif kind == "electro":
				EventBus.toast_requested.emit("Электрический разряд! Проходите в паузу между импульсами.")
