class_name MeshDecoder
extends RefCounted
## Decodes compact binary LMS1 mesh blobs directly into Godot 4.8 ArrayMesh (zero glTF overhead).

const LMS_HAS_NORMAL: int = 1 << 0
const LMS_HAS_TANGENT: int = 1 << 1
const LMS_HAS_UV0: int = 1 << 2
const LMS_HAS_UV1: int = 1 << 3
const LMS_HAS_COLOR: int = 1 << 4
const LMS_HAS_SKIN: int = 1 << 5
const LMS_IDX_U32: int = 1 << 6


static func decode_lms1(blob: PackedByteArray) -> ArrayMesh:
	if blob.size() < 40:
		return null
	if blob[0] != 0x4C or blob[1] != 0x4D or blob[2] != 0x53 or blob[3] != 0x31: # "LMS1"
		return null

	var vcount := blob.decode_u32(4)
	var sm_count := blob.decode_u16(8)
	var flags := blob.decode_u16(10)
	var pos := 40 # skip magic(4) + vcount(4) + sm(2) + flags(2) + pad(4) + aabb(24)

	var verts := PackedVector3Array()
	verts.resize(vcount)
	for i in range(vcount):
		verts[i] = Vector3(
			blob.decode_float(pos),
			blob.decode_float(pos + 4),
			blob.decode_float(pos + 8)
		)
		pos += 12

	var normals := PackedVector3Array()
	if (flags & LMS_HAS_NORMAL) != 0:
		normals.resize(vcount)
		for i in range(vcount):
			normals[i] = Vector3(
				blob.decode_float(pos),
				blob.decode_float(pos + 4),
				blob.decode_float(pos + 8)
			)
			pos += 12

	var tangents := PackedFloat32Array()
	if (flags & LMS_HAS_TANGENT) != 0:
		var t_bytes := vcount * 16
		tangents = blob.slice(pos, pos + t_bytes).to_float32_array()
		pos += t_bytes

	var uv0 := PackedVector2Array()
	if (flags & LMS_HAS_UV0) != 0:
		uv0.resize(vcount)
		for i in range(vcount):
			uv0[i] = Vector2(blob.decode_float(pos), blob.decode_float(pos + 4))
			pos += 8

	var uv1 := PackedVector2Array()
	if (flags & LMS_HAS_UV1) != 0:
		uv1.resize(vcount)
		for i in range(vcount):
			uv1[i] = Vector2(blob.decode_float(pos), blob.decode_float(pos + 4))
			pos += 8

	var colors := PackedColorArray()
	if (flags & LMS_HAS_COLOR) != 0:
		colors.resize(vcount)
		for i in range(vcount):
			colors[i] = Color(
				float(blob[pos]) / 255.0,
				float(blob[pos + 1]) / 255.0,
				float(blob[pos + 2]) / 255.0,
				float(blob[pos + 3]) / 255.0
			)
			pos += 4

	var bones := PackedInt32Array()
	var weights := PackedFloat32Array()
	if (flags & LMS_HAS_SKIN) != 0:
		bones.resize(vcount * 4)
		for i in range(vcount * 4):
			bones[i] = blob.decode_u16(pos)
			pos += 2
		var w_bytes := vcount * 16
		weights = blob.slice(pos, pos + w_bytes).to_float32_array()
		pos += w_bytes

	var mesh := ArrayMesh.new()
	var use_u32 := (flags & LMS_IDX_U32) != 0
	for _s in range(sm_count):
		var icnt := blob.decode_u32(pos)
		pos += 4
		if icnt == 0:
			continue
		var idx := PackedInt32Array()
		idx.resize(icnt)
		if use_u32:
			for k in range(0, icnt, 3):
				idx[k] = blob.decode_u32(pos)
				idx[k + 1] = blob.decode_u32(pos + 8)
				idx[k + 2] = blob.decode_u32(pos + 4)
				pos += 12
		else:
			for k in range(0, icnt, 3):
				idx[k] = blob.decode_u16(pos)
				idx[k + 1] = blob.decode_u16(pos + 4)
				idx[k + 2] = blob.decode_u16(pos + 2)
				pos += 6
		var arrays: Array = []
		arrays.resize(Mesh.ARRAY_MAX)
		arrays[Mesh.ARRAY_VERTEX] = verts
		if not normals.is_empty():
			arrays[Mesh.ARRAY_NORMAL] = normals
		if not tangents.is_empty():
			arrays[Mesh.ARRAY_TANGENT] = tangents
		elif not normals.is_empty() and not uv0.is_empty():
			# Synthesize clean orthonormal tangents so 3D normal maps work with zero warnings!
			var gen_t := PackedFloat32Array()
			gen_t.resize(vcount * 4)
			for i in range(vcount):
				var n := normals[i]
				var ref_v := Vector3.UP if absf(n.y) < 0.9 else Vector3.RIGHT
				var t := ref_v.cross(n).normalized()
				var o := i * 4
				gen_t[o] = t.x
				gen_t[o + 1] = t.y
				gen_t[o + 2] = t.z
				gen_t[o + 3] = 1.0
			arrays[Mesh.ARRAY_TANGENT] = gen_t
		if not uv0.is_empty():
			arrays[Mesh.ARRAY_TEX_UV] = uv0
		if not uv1.is_empty():
			arrays[Mesh.ARRAY_TEX_UV2] = uv1
		if not colors.is_empty():
			arrays[Mesh.ARRAY_COLOR] = colors
		if not bones.is_empty():
			arrays[Mesh.ARRAY_BONES] = bones
			arrays[Mesh.ARRAY_WEIGHTS] = weights
		arrays[Mesh.ARRAY_INDEX] = idx
		mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)
	return mesh
