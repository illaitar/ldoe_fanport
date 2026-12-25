class_name SceneAssembler
extends RefCounted
## Instantiates compiled packs/scenes.ldoepak manifests directly from LMS1 binary meshes
## and zero-recompression LTX1 ASTC materials (zero GLB, zero duplicate textures).


static func build_render_item(item: Dictionary, parent: Node3D, cast_shadows: bool = true) -> MeshInstance3D:
	var mesh_key := str(item.get("mesh", ""))
	if mesh_key.is_empty():
		return null
	var mesh := AssetRegistry.get_mesh(mesh_key)
	if mesh == null:
		return null
	var mi := MeshInstance3D.new()
	mi.mesh = mesh
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_DOUBLE_SIDED if cast_shadows else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	var mats: Array = item.get("mats", [])
	var sc := mesh.get_surface_count()
	for s_idx in range(sc):
		if s_idx < mats.size():
			var mkey := str(mats[s_idx])
			var mat := MaterialFactory.get_material(mkey)
			if mat != null:
				mi.set_surface_override_material(s_idx, mat)
	_apply_trs(mi, item)
	parent.add_child(mi)
	return mi


static func _apply_trs(node: Node3D, item: Dictionary) -> void:
	var pa: Array = item.get("pos", [0.0, 0.0, 0.0])
	var qa: Array = item.get("quat", [0.0, 0.0, 0.0, 1.0])
	var sa: Array = item.get("scale", [1.0, 1.0, 1.0])
	var q := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
	var b := Basis(q).scaled(Vector3(float(sa[0]), float(sa[1]), float(sa[2])))
	node.transform = Transform3D(b, Vector3(float(pa[0]), float(pa[1]), float(pa[2])))


static func assemble_scene(scene_id: String, root_node: Node3D, show_rooms_revealed: bool = false) -> Dictionary:
	var spec := AssetRegistry.get_scene_spec(scene_id)
	if spec.is_empty():
		return {}

	var static_root := Node3D.new()
	static_root.name = "StaticWorld"
	root_node.add_child(static_root)
	var mesh_cnt := 0
	for ri_v in (spec.get("render_items", []) as Array):
		if ri_v is Dictionary and build_render_item(ri_v as Dictionary, static_root, true) != null:
			mesh_cnt += 1

	# Door leaves
	var doors_root := Node3D.new()
	doors_root.name = "Doors"
	root_node.add_child(doors_root)
	var door_nodes: Array[Dictionary] = []
	for di in range((spec.get("doors", []) as Array).size()):
		var dd: Dictionary = (spec["doors"] as Array)[di] as Dictionary
		var d_mi := build_render_item(dd, doors_root, true)
		if d_mi != null:
			d_mi.name = "Door_%d" % di
			door_nodes.append({"spec": dd, "node": d_mi})

	# Per-room fog-of-war roofs
	var roofs_root := Node3D.new()
	roofs_root.name = "RoomRoofs"
	root_node.add_child(roofs_root)
	var room_nodes: Dictionary = {}
	var rooms_dict: Dictionary = spec.get("rooms", {}) as Dictionary
	for rname in rooms_dict.keys():
		var rn := Node3D.new()
		rn.name = str(rname)
		rn.visible = not show_rooms_revealed
		roofs_root.add_child(rn)
		for ri_v in (rooms_dict[rname] as Array):
			if ri_v is Dictionary:
				build_render_item(ri_v as Dictionary, rn, false)
		room_nodes[rname] = rn

	# Static BoxColliders (Unity layer-filtered: zero ResourceChecker/RagdollCollider)
	var col_body := StaticBody3D.new()
	col_body.name = "StaticColliders"
	col_body.collision_layer = 1
	col_body.collision_mask = 1
	root_node.add_child(col_body)
	for c_v in (spec.get("colliders", []) as Array):
		if not (c_v is Dictionary):
			continue
		var cd := c_v as Dictionary
		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		var sa: Array = cd.get("size", [1.0, 2.0, 1.0])
		bs.size = Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		cs.shape = bs
		var pa: Array = cd.get("pos", [0.0, 1.0, 0.0])
		var qa: Array = cd.get("quat", [0.0, 0.0, 0.0, 1.0])
		var q := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
		cs.transform = Transform3D(Basis(q), Vector3(float(pa[0]), float(pa[1]), float(pa[2])))
		col_body.add_child(cs)

	# Lights (real extracted Unity point & spot lights)
	var lights_root := Node3D.new()
	lights_root.name = "SceneLights"
	root_node.add_child(lights_root)
	var light_budget := 0
	for l_v in (spec.get("lights", []) as Array):
		if not (l_v is Dictionary) or light_budget >= 96:
			continue
		var ld := l_v as Dictionary
		var lt := int(ld.get("type", 2))
		var pa: Array = ld.get("pos", [0.0, 2.5, 0.0]) as Array
		var ca: Array = ld.get("color", [1.0, 0.95, 0.85]) as Array
		if lt == 2: # PointLight
			var pl := OmniLight3D.new()
			pl.position = Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
			pl.light_color = Color(float(ca[0]), float(ca[1]), float(ca[2]))
			pl.light_energy = clampf(float(ld.get("energy", 1.0)) * 0.85, 0.3, 2.4)
			pl.omni_range = clampf(float(ld.get("range", 8.0)), 4.0, 14.0)
			pl.shadow_enabled = false
			lights_root.add_child(pl)
			light_budget += 1
		elif lt == 0: # SpotLight
			var sl := SpotLight3D.new()
			sl.position = Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
			if ld.has("quat"):
				var qa: Array = ld.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
				sl.quaternion = Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
			else:
				sl.rotation_degrees = Vector3(-90.0, 0.0, 0.0)
			sl.light_color = Color(float(ca[0]), float(ca[1]), float(ca[2]))
			sl.light_energy = clampf(float(ld.get("energy", 1.0)) * 0.85, 0.3, 2.4)
			sl.spot_range = clampf(float(ld.get("range", 10.0)), 4.0, 18.0)
			sl.spot_angle = clampf(float(ld.get("spot_angle", 50.0)) * 0.5, 14.0, 72.0)
			sl.shadow_enabled = false
			lights_root.add_child(sl)
			light_budget += 1

	return {
		"spec": spec,
		"mesh_count": mesh_cnt,
		"doors": door_nodes,
		"rooms": room_nodes,
		"colliders": col_body,
	}
