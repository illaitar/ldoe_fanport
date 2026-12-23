class_name TargetRing
extends Node3D
## 1-to-1 LDOE ground selection indicators:
## - Interactable: thin translucent teal ground circle (matching screenshot #1)
## - Hostile enemy: 4 small rotating outward red chevron arrows from APK Arrow0 (matching screenshot #4)

var _interact_ring: MeshInstance3D = null
var _interact_fill: MeshInstance3D = null
var _enemy_pivot: Node3D = null
var _is_hostile: bool = false


func _ready() -> void:
	name = "TargetRing"
	# 1. Thin teal outline + soft inner disc for interactables
	_interact_ring = MeshInstance3D.new()
	var tm := TorusMesh.new()
	tm.inner_radius = 0.62
	tm.outer_radius = 0.68
	tm.rings = 32
	tm.ring_segments = 8
	_interact_ring.mesh = tm
	_interact_ring.scale = Vector3(1.0, 0.06, 1.0)
	var rmat := StandardMaterial3D.new()
	rmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	rmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	rmat.albedo_color = Color(0.24, 0.90, 0.78, 0.85)
	rmat.render_priority = 4
	_interact_ring.material_override = rmat
	_interact_ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	add_child(_interact_ring)

	_interact_fill = MeshInstance3D.new()
	var cm := CylinderMesh.new()
	cm.top_radius = 0.64; cm.bottom_radius = 0.64; cm.height = 0.01; cm.radial_segments = 28
	_interact_fill.mesh = cm
	var fmat := StandardMaterial3D.new()
	fmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	fmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	fmat.albedo_color = Color(0.20, 0.82, 0.72, 0.16)
	fmat.render_priority = 3
	_interact_fill.material_override = fmat
	_interact_fill.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	add_child(_interact_fill)

	# 2. 4 small outward red chevron arrows for enemies (1-to-1 with LDOE prefab_EnemyTarget!)
	_enemy_pivot = Node3D.new()
	_enemy_pivot.name = "EnemyChevrons"
	add_child(_enemy_pivot)
	var arrow_mesh: Mesh = AssetRegistry.get_mesh("Arrow0")
	if arrow_mesh == null:
		var st := SurfaceTool.new()
		st.begin(Mesh.PRIMITIVE_TRIANGLES)
		st.add_vertex(Vector3(0.24, 0.0, 0.0))
		st.add_vertex(Vector3(-0.10, 0.0, -0.17))
		st.add_vertex(Vector3(-0.10, 0.0, 0.17))
		arrow_mesh = st.commit()
	var amat := StandardMaterial3D.new()
	amat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	amat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	amat.cull_mode = BaseMaterial3D.CULL_DISABLED
	amat.albedo_color = Color(0.95, 0.24, 0.14, 0.90)
	amat.render_priority = 5
	for i in range(4):
		var h := Node3D.new()
		var ang := float(i) * PI * 0.5 + PI * 0.25
		h.position = Vector3(cos(ang) * 0.50, 0.0, sin(ang) * 0.50)
		h.rotation.y = -ang
		var mi := MeshInstance3D.new()
		mi.mesh = arrow_mesh
		mi.material_override = amat
		mi.scale = Vector3(0.42, 0.42, 0.42)
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
		h.add_child(mi)
		_enemy_pivot.add_child(h)

	visible = false


func _process(delta: float) -> void:
	if visible and _is_hostile and _enemy_pivot != null:
		_enemy_pivot.rotation.y += delta * 1.1


func show_at(world_pos: Vector3, radius: float = 0.85, is_hostile: bool = false) -> void:
	visible = true
	_is_hostile = is_hostile
	# Float cleanly above wooden/concrete Home Base floors (Floor_01 top = 0.16m) as well as terrain (y = 0.0)
	global_position = Vector3(world_pos.x, maxf(0.05, world_pos.y + 0.04), world_pos.z)
	_interact_ring.visible = not is_hostile
	_interact_fill.visible = not is_hostile
	_enemy_pivot.visible = is_hostile
	if not is_hostile:
		var sc := maxf(0.55, radius / 0.68)
		_interact_ring.scale = Vector3(sc, 0.06, sc)
		_interact_fill.scale = Vector3(sc, 1.0, sc)


func hide_ring() -> void:
	visible = false
