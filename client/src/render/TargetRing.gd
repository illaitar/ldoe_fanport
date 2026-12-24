class_name TargetRing
extends Node3D
## 1-to-1 LDoE Battle.unity EnemyTarget (4 Arrow0..3 meshes) + UseTarget (UseTargetAlphaBlend quad).

const USE_TARGET_MAT_KEY := "CAB-6950211a6e691ca9859d8d0ae45fb7da:8664304206255893880"

var _use_quad: MeshInstance3D = null
var _enemy_pivot: Node3D = null
var _is_hostile: bool = false


func _ready() -> void:
	name = "TargetRing"

	# 1. Exact Battle.unity UseTarget/Stand quad + LDoE/UseTargetAlphaBlend material
	_use_quad = MeshInstance3D.new()
	_use_quad.name = "UseTargetStand"
	var qm := QuadMesh.new()
	qm.size = Vector2(2.0, 2.0)
	qm.orientation = PlaneMesh.FACE_Y
	_use_quad.mesh = qm
	var umat: Material = MaterialFactory.get_material(USE_TARGET_MAT_KEY)
	if umat == null:
		var fallback := StandardMaterial3D.new()
		fallback.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		fallback.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		fallback.albedo_color = Color(0.24, 0.90, 0.78, 0.65)
		umat = fallback
	if umat is BaseMaterial3D:
		(umat as BaseMaterial3D).render_priority = 4
	_use_quad.material_override = umat
	_use_quad.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	add_child(_use_quad)

	# 2. Exact Battle.unity EnemyTarget/Stand/Arrow0..3 prefab (4 rotating red chevrons)
	_enemy_pivot = RigBuilder.build_prefab("enemy_target_arrows", false)
	if _enemy_pivot.get_child_count() == 0:
		_enemy_pivot.queue_free()
		_enemy_pivot = Node3D.new()
		var arrow_mesh: Mesh = AssetRegistry.get_mesh("Arrow0")
		var amat := StandardMaterial3D.new()
		amat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		amat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		amat.cull_mode = BaseMaterial3D.CULL_DISABLED
		amat.albedo_color = Color(0.95, 0.24, 0.14, 0.90)
		amat.render_priority = 5
		if arrow_mesh != null:
			for i in range(4):
				var h := Node3D.new()
				var ang := float(i) * PI * 0.5 + PI * 0.25
				h.position = Vector3(cos(ang) * 0.50, 0.0, sin(ang) * 0.50)
				h.rotation.y = -ang + PI
				var mi := MeshInstance3D.new()
				mi.mesh = arrow_mesh
				mi.material_override = amat
				mi.scale = Vector3(0.42, 0.42, 0.42)
				mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
				h.add_child(mi)
				_enemy_pivot.add_child(h)
	else:
		_enemy_pivot.name = "EnemyChevrons"
		_enemy_pivot.rotation_degrees.x = -90.0
		_enemy_pivot.scale = Vector3(0.24, 0.24, 0.24)
		for ch in _enemy_pivot.get_children():
			if ch is MeshInstance3D:
				(ch as MeshInstance3D).rotation_degrees.z += 180.0
				var m_ov := (ch as MeshInstance3D).get_surface_override_material(0)
				if m_ov is BaseMaterial3D:
					(m_ov as BaseMaterial3D).render_priority = 5
	add_child(_enemy_pivot)

	visible = false


func _process(delta: float) -> void:
	var blocked := InputHub != null and InputHub.is_gameplay_blocked()
	if blocked:
		if _use_quad != null: _use_quad.visible = false
		if _enemy_pivot != null: _enemy_pivot.visible = false
		return
	elif visible:
		if _use_quad != null: _use_quad.visible = not _is_hostile
		if _enemy_pivot != null: _enemy_pivot.visible = _is_hostile
	if visible and _is_hostile and _enemy_pivot != null:
		_enemy_pivot.rotation.y += delta * 1.1


func show_at(world_pos: Vector3, radius: float = 0.85, is_hostile: bool = false) -> void:
	visible = true
	_is_hostile = is_hostile
	global_position = Vector3(world_pos.x, maxf(0.05, world_pos.y + 0.04), world_pos.z)
	_use_quad.visible = not is_hostile
	_enemy_pivot.visible = is_hostile
	if not is_hostile:
		var sc := maxf(0.55, radius / 0.85)
		_use_quad.scale = Vector3(sc, 1.0, sc)


func hide_ring() -> void:
	visible = false
