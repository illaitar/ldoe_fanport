class_name BunkerTraps
extends Node3D
## Authentic Bunker Alfa hazards: fungus_hands spore bursts, steam pipes, gas leaks, electro floors, boss_stun bells.

var _traps: Array[Dictionary] = []
var _player: PlayerController = null
var _vfx: VfxPool = null
var _tick_accum: float = 0.0


func setup(spec: Dictionary, player: PlayerController, vfx: VfxPool) -> void:
	name = "BunkerTraps"
	_player = player
	_vfx = vfx
	_traps.clear()

	for t_v in (spec.get("traps", []) as Array):
		if not (t_v is Dictionary):
			continue
		var td := t_v as Dictionary
		var pa: Array = td.get("pos", [0, 0, 0])
		var sa: Array = td.get("size", [2.0, 1.0, 2.0])
		var pos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var r := maxf(1.0, maxf(float(sa[0]), float(sa[2])) * 0.5)
		var kind := str(td.get("kind", "steam"))

		var vis := _build_trap_visual(kind, r)
		vis.position = pos
		add_child(vis)

		if kind == "boss_stun":
			var bic := InteractableComp.new()
			bic.interact_id = "boss_alarm_%d" % _traps.size()
			bic.interact_kind = "terminal"
			bic.display_name = "Кнопка тревоги (сбить кормление Слепого)"
			bic.radius = 2.4
			bic.ring_radius = 0.9
			bic.position = pos
			bic.add_to_group("interactables")
			add_child(bic)
			bic.interacted.connect(func(_actor: Node3D) -> void:
				AudioHub.play_sfx("sounds_other_bunker_turret_fire", -2.0, 0.72)
				var interrupted := false
				for en in get_tree().get_nodes_in_group("enemies"):
					if en is EnemyController and (en as EnemyController).interrupt_boss_feeding():
						interrupted = true
				if not interrupted:
					EventBus.toast_requested.emit("Сирена сработала! Используйте её, когда Слепой начнёт кормиться.")
			)

		_traps.append({
			"kind": kind,
			"pos": pos,
			"radius": r,
			"visual": vis,
			"phase": randf() * 4.0,
		})


func sync_fog_visibility(fog: BunkerFogOfWar, player_pos: Vector3) -> void:
	if fog == null:
		return
	for tr in _traps:
		var vis := tr["visual"] as Node3D
		if is_instance_valid(vis):
			vis.visible = fog.is_point_revealed(tr["pos"] as Vector3, player_pos)


func _build_trap_visual(kind: String, radius: float) -> Node3D:
	var n := Node3D.new()
	var m := MeshInstance3D.new()
	var cm := CylinderMesh.new()
	cm.top_radius = radius * 0.82
	cm.bottom_radius = radius * 0.85
	cm.height = 0.06
	m.mesh = cm
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	match kind:
		"fungus_hands":
			mat.albedo_color = Color(0.58, 0.14, 0.12, 0.42)
		"gas":
			mat.albedo_color = Color(0.26, 0.72, 0.24, 0.36)
		"electro":
			mat.albedo_color = Color(0.28, 0.65, 0.98, 0.42)
		"boss_stun":
			mat.albedo_color = Color(0.92, 0.72, 0.22, 0.45)
		_: # steam
			mat.albedo_color = Color(0.82, 0.85, 0.88, 0.28)
	m.material_override = mat
	m.position.y = 0.04
	n.add_child(m)
	return n


func _process(delta: float) -> void:
	if not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD:
		return
	_tick_accum += delta
	for tr in _traps:
		tr["phase"] = float(tr["phase"]) + delta
		var vis := tr["visual"] as Node3D
		var pulse := 0.92 + 0.08 * sin(float(tr["phase"]) * 3.8)
		vis.scale = Vector3(pulse, 1.0, pulse)

	if _tick_accum < 0.85:
		return
	_tick_accum = 0.0
	for tr in _traps:
		var kind := str(tr["kind"])
		if kind == "boss_stun":
			continue
		var pos := tr["pos"] as Vector3
		var r := float(tr["radius"])
		var d := Vector2(_player.global_position.x - pos.x, _player.global_position.z - pos.z).length()
		if d <= r:
			var dmg := 6 if kind == "gas" else (8 if kind == "electro" else 5)
			_player.receive_enemy_hit(dmg, kind == "gas", null)
			if kind == "fungus_hands":
				EventBus.toast_requested.emit("Споровый грибок наносит урон!")
			elif kind == "gas":
				EventBus.toast_requested.emit("Утечка ядовитого газа!")
			elif kind == "electro":
				EventBus.toast_requested.emit("Электрический разряд!")
