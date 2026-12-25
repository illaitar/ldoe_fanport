extends Node
## Autoload: AssetRegistry — zero-recompression GPU-native ASTC/ETC2, LMS1 mesh, OGG audio & UI loader.

const LTX_FLAG_UNITY_V_FLIP: int = 1 << 0

var packs_dir: String = ""
var _p_tex := PackReader.new()
var _p_spr := PackReader.new()
var _p_mesh := PackReader.new()
var _p_mat := PackReader.new()
var _p_ui := PackReader.new()
var _p_aud := PackReader.new()
var _p_cfg := PackReader.new()
var _p_scn := PackReader.new()
var _p_prefabs := PackReader.new()
var _p_kefir := PackReader.new()
var _p_anim := PackReader.new()
var _p_hd := PackReader.new()

var index: Dictionary = {}
var _prefab_lib_index: Dictionary = {}
var _prefab_lib_cache: Dictionary = {}
var _kefir_ref_cache: Dictionary = {}
var _tex_cache: Dictionary = {}       # canon -> {"tex": ImageTexture, "v_flip": bool, "w": int, "h": int}
var use_hd_upscales: bool = false # Off by default for 1-to-1 authentic APK ASTC visuals
var _so_cache: Dictionary = {}        # so key -> parsed Dictionary
var _sprite_cache: Dictionary = {}    # canon -> Dictionary (with built AtlasTexture + shader meta)
var _mesh_cache: Dictionary = {}      # canon -> ArrayMesh
var _rig_mesh_cache: Dictionary = {}  # key -> ArrayMesh
var _scn_mesh_cache: Dictionary = {}  # key -> ArrayMesh
var _prefabs_cache: Dictionary = {}
var _prefab_meta_cache: Dictionary = {}
var _mat_cache: Dictionary = {}       # canon -> Material
var _audio_cache: Dictionary = {}     # canon -> AudioStreamOggVorbis
var _font_cache: Dictionary = {}      # canon -> FontFile
var _i2_ru: Dictionary = {}           # official APK I2Languages Russian strings (25,411 keys)
var _i2_loaded: bool = false
var _ui_vflip_shader: Shader = null
var _ready_ok: bool = false


func _ready() -> void:
	init_packs()


func init_packs(custom_dir: String = "") -> bool:
	if _ready_ok and custom_dir.is_empty():
		return true
	packs_dir = custom_dir if not custom_dir.is_empty() else _resolve_packs_dir()
	var idx_path := packs_dir.path_join("index.json")
	if FileAccess.file_exists(idx_path):
		var parsed: Variant = JSON.parse_string(FileAccess.get_file_as_string(idx_path))
		if parsed is Dictionary:
			index = parsed as Dictionary
	var ok := true
	ok = _p_tex.open(packs_dir.path_join("textures.ldoepak")) and ok
	ok = _p_spr.open(packs_dir.path_join("sprites.ldoepak")) and ok
	ok = _p_mesh.open(packs_dir.path_join("meshes.ldoepak")) and ok
	ok = _p_mat.open(packs_dir.path_join("materials.ldoepak")) and ok
	ok = _p_ui.open(packs_dir.path_join("ui.ldoepak")) and ok
	_p_aud.open(packs_dir.path_join("audio.ldoepak"))
	_p_cfg.open(packs_dir.path_join("configs.ldoepak"))
	_p_scn.open(packs_dir.path_join("scenes.ldoepak"))
	_p_prefabs.open(packs_dir.path_join("prefabs.ldoepak"))
	_p_kefir.open(packs_dir.path_join("kefir_refs.ldoepak"))
	_p_anim.open(packs_dir.path_join("anims.ldoepak"))
	_p_hd.open(packs_dir.path_join("hd.ldoepak"))
	if ResourceLoader.exists("res://shaders/ui_astc_vflip.gdshader"):
		_ui_vflip_shader = load("res://shaders/ui_astc_vflip.gdshader") as Shader
	_ready_ok = ok
	return ok


func _resolve_packs_dir() -> String:
	var exe_dir := OS.get_executable_path().get_base_dir()
	var candidates := [
		ProjectSettings.globalize_path("res://packs"),
		exe_dir.path_join("../Resources/packs").simplify_path(),
		exe_dir.path_join("packs"),
		exe_dir.path_join("../../../packs").simplify_path(),
		ProjectSettings.globalize_path("res://../packs"),
	]
	for p in candidates:
		if FileAccess.file_exists(p.path_join("textures.ldoepak")):
			return p
	return ProjectSettings.globalize_path("res://../packs")


func resolve_tex_key(key_or_name: String) -> String:
	if _p_tex.has_key(key_or_name):
		return key_or_name
	var by_name: Dictionary = index.get("tex_by_name", {})
	if by_name.has(key_or_name):
		return str(by_name[key_or_name])
	return ""


func get_texture_record(key_or_name: String, want_mipmaps: bool = false) -> Dictionary:
	var canon := resolve_tex_key(key_or_name)
	if canon.is_empty():
		return {}
	var cache_key := (canon + "|mip") if want_mipmaps else canon
	if _tex_cache.has(cache_key):
		return _tex_cache[cache_key] as Dictionary
	if want_mipmaps and _tex_cache.has(canon):
		var existing := _tex_cache[canon] as Dictionary
		if int(existing.get("mips", 1)) > 1:
			_tex_cache[cache_key] = existing
			return existing
	var raw := _p_tex.read_bytes(canon)
	if raw.size() < 16:
		return {}
	if raw[0] != 0x4C or raw[1] != 0x54 or raw[2] != 0x58 or raw[3] != 0x31: # "LTX1"
		return {}
	var w := raw.decode_u16(4)
	var h := raw.decode_u16(6)
	var mips := raw.decode_u8(8)
	var g_fmt := raw.decode_u8(9)
	# Remap LTX1 legacy Godot 4.3 format ids -> exact Godot 4.8 Image.Format constants
	match g_fmt:
		35: g_fmt = Image.FORMAT_ETC2_RGB8
		36: g_fmt = Image.FORMAT_ETC2_RGBA8
		37: g_fmt = Image.FORMAT_ETC2_RGB8A1
		39: g_fmt = Image.FORMAT_ASTC_4x4
		41: g_fmt = Image.FORMAT_ASTC_8x8
	var flags := raw.decode_u8(10)
	var data_len := raw.decode_u32(12)
	if 16 + data_len > raw.size():
		return {}
	var payload := raw.slice(16, 16 + data_len)
	var img := Image.create_from_data(w, h, mips > 1, g_fmt as Image.Format, payload)
	if img == null or img.is_empty():
		return {}
	if want_mipmaps and mips <= 1 and w >= 64 and h >= 64:
		if img.is_compressed():
			img.decompress()
		if not img.is_compressed():
			img.generate_mipmaps()
			mips = img.get_mipmap_count()
	var tex := ImageTexture.create_from_image(img)
	var rec := {
		"tex": tex,
		"v_flip": (flags & LTX_FLAG_UNITY_V_FLIP) != 0,
		"w": w,
		"h": h,
		"fmt": g_fmt,
		"mips": mips,
	}
	_tex_cache[cache_key] = rec
	if not want_mipmaps or mips > 1:
		_tex_cache[canon] = rec
	return rec


func get_texture(key_or_name: String) -> Texture2D:
	var rec := get_texture_record(key_or_name)
	return rec.get("tex", null) as Texture2D


var _hd_tex_cache: Dictionary = {}    # stem -> ImageTexture


func get_hd_texture(stem: String) -> Texture2D:
	if not use_hd_upscales or stem.is_empty():
		return null
	if _hd_tex_cache.has(stem):
		return _hd_tex_cache[stem] as Texture2D
	if not _p_hd.has_key(stem):
		return null
	var raw := _p_hd.read_bytes(stem)
	if raw.size() < 16 or raw[0] != 0x4C or raw[1] != 0x54 or raw[2] != 0x58 or raw[3] != 0x31:
		return null
	var w := raw.decode_u16(4)
	var h := raw.decode_u16(6)
	var g_fmt := raw.decode_u8(9)
	var data_len := raw.decode_u32(12)
	if 16 + data_len > raw.size():
		return null
	var img := Image.create_from_data(w, h, false, g_fmt as Image.Format, raw.slice(16, 16 + data_len))
	if img == null or img.is_empty():
		return null
	img.generate_mipmaps()
	var tex := ImageTexture.create_from_image(img)
	_hd_tex_cache[stem] = tex
	return tex


func resolve_sprite_key(key_or_name: String) -> String:
	if _p_spr.has_key(key_or_name):
		return key_or_name
	var by_name: Dictionary = index.get("sprite_by_name", {})
	if by_name.has(key_or_name):
		return str(by_name[key_or_name])
	return ""


func get_sprite(key_or_name: String) -> Dictionary:
	var canon := resolve_sprite_key(key_or_name)
	if canon.is_empty():
		return {}
	if _sprite_cache.has(canon):
		return _sprite_cache[canon] as Dictionary
	var sd: Variant = _p_spr.read_json(canon)
	if not (sd is Dictionary):
		return {}
	var d := sd as Dictionary
	var tex_rec := get_texture_record(str(d.get("tex", "")))
	if tex_rec.is_empty():
		return {}
	var base_tex := tex_rec["tex"] as Texture2D
	var tw := float(tex_rec["w"])
	var th := float(tex_rec["h"])
	var v_flip := bool(tex_rec["v_flip"])
	var ra: Array = d.get("rect", [0, 0, tw, th])
	var rx := float(ra[0])
	var ry := float(ra[1])
	var rw := maxf(1.0, float(ra[2]))
	var rh := maxf(1.0, float(ra[3]))

	var atlas := AtlasTexture.new()
	atlas.atlas = base_tex
	if v_flip:
		# Unity textureRect.y is bottom-up, matching bottom-up LTX1 memory directly!
		atlas.region = Rect2(rx, ry, rw, rh)
	else:
		atlas.region = Rect2(rx, maxf(0.0, th - (ry + rh)), rw, rh)

	var alpha_key := str(d.get("alpha_tex", ""))
	var alpha_t: Texture2D = get_texture(alpha_key) if not alpha_key.is_empty() else null

	var mat: ShaderMaterial = null
	var u0 := rx / maxf(1.0, tw)
	var v0 := (ry / maxf(1.0, th)) if v_flip else (maxf(0.0, th - (ry + rh)) / maxf(1.0, th))
	var du := rw / maxf(1.0, tw)
	var dv := rh / maxf(1.0, th)
	if (v_flip or alpha_t != null) and _ui_vflip_shader != null:
		mat = ShaderMaterial.new()
		mat.shader = _ui_vflip_shader
		mat.set_shader_parameter("flip_v", 1.0 if v_flip else 0.0)
		mat.set_shader_parameter("uv_y_sum", (ry + ry + rh) / maxf(1.0, th))
		mat.set_shader_parameter("uv_x_sum", (rx + rx + rw) / maxf(1.0, tw))
		mat.set_shader_parameter("uv_rect", Vector4(u0, v0, du, dv))
		if alpha_t != null:
			mat.set_shader_parameter("has_alpha_tex", 1.0)
			mat.set_shader_parameter("alpha_tex", alpha_t)

	var ba: Array = d.get("border", [0, 0, 0, 0])
	var out := {
		"name": str(d.get("name", "")),
		"atlas": atlas,
		"material": mat,
		"v_flip": v_flip,
		"uv_rect": Vector4(u0, v0, du, dv),
		"uv_x_sum": (rx + rx + rw) / maxf(1.0, tw),
		"uv_y_sum": (ry + ry + rh) / maxf(1.0, th),
		"size": Vector2(rw, rh),
		"border": Vector4(float(ba[0]), float(ba[1]), float(ba[2]), float(ba[3])),
		"has_border": (float(ba[0]) + float(ba[1]) + float(ba[2]) + float(ba[3])) > 0.5,
	}
	_sprite_cache[canon] = out
	return out


func make_unique_ui_material(spr: Dictionary) -> ShaderMaterial:
	if spr.is_empty() or _ui_vflip_shader == null:
		return null
	var base_m: Variant = spr.get("material", null)
	if base_m is ShaderMaterial:
		return (base_m as ShaderMaterial).duplicate() as ShaderMaterial
	var sm := ShaderMaterial.new()
	sm.shader = _ui_vflip_shader
	sm.set_shader_parameter("flip_v", 1.0 if bool(spr.get("v_flip", false)) else 0.0)
	sm.set_shader_parameter("uv_y_sum", float(spr.get("uv_y_sum", 1.0)))
	sm.set_shader_parameter("uv_x_sum", float(spr.get("uv_x_sum", 1.0)))
	sm.set_shader_parameter("uv_rect", spr.get("uv_rect", Vector4(0.0, 0.0, 1.0, 1.0)))
	return sm


func get_mesh(key_or_name: String) -> ArrayMesh:
	var canon := key_or_name
	if not _p_mesh.has_key(canon):
		var by_name: Dictionary = index.get("mesh_by_name", {})
		canon = str(by_name.get(key_or_name, ""))
	if canon.is_empty():
		return null
	if _mesh_cache.has(canon):
		return _mesh_cache[canon] as ArrayMesh
	var blob := _p_mesh.read_bytes(canon)
	var m := MeshDecoder.decode_lms1(blob)
	if m != null:
		_mesh_cache[canon] = m
	return m


func get_material_spec(key_or_name: String) -> Dictionary:
	var canon := key_or_name
	if not _p_mat.has_key(canon):
		var by_name: Dictionary = index.get("mat_by_name", {})
		canon = str(by_name.get(key_or_name, ""))
	if canon.is_empty():
		return {}
	var v: Variant = _p_mat.read_json(canon)
	return v as Dictionary if v is Dictionary else {}


func get_shader_name(shader_key: String) -> String:
	if shader_key.is_empty():
		return ""
	var smap: Dictionary = index.get("shader_map", {}) as Dictionary
	return str(smap.get(shader_key, ""))


func get_ui_tree(key_or_root_name: String) -> Dictionary:
	var key := key_or_root_name
	if not _p_ui.has_key(key):
		var by_name: Dictionary = index.get("ui_by_name", {})
		var arr: Variant = by_name.get(key_or_root_name, [])
		if arr is Array and not (arr as Array).is_empty():
			key = str((arr as Array)[0])
	if key.is_empty() or not _p_ui.has_key(key):
		return {}
	var v: Variant = _p_ui.read_json(key)
	return v as Dictionary if v is Dictionary else {}


func list_ui_keys() -> PackedStringArray:
	var out := PackedStringArray()
	if _p_ui == null:
		return out
	for k in _p_ui.keys():
		if not k.begins_with("font/"):
			out.append(k)
	out.sort()
	return out


func get_font(key_or_name: String) -> FontFile:
	var key := key_or_name
	if not _p_ui.has_key(key):
		var by_name: Dictionary = index.get("font_by_name", {})
		key = str(by_name.get(key_or_name, ""))
	if key.is_empty():
		return null
	if _font_cache.has(key):
		return _font_cache[key] as FontFile
	var raw := _p_ui.read_bytes(key)
	if raw.is_empty():
		return null
	var ff := FontFile.new()
	ff.data = raw
	_font_cache[key] = ff
	return ff


func get_audio(key_or_name: String) -> AudioStream:
	var canon := key_or_name
	if not _p_aud.has_key(canon):
		var by_name: Dictionary = index.get("audio_by_name", {})
		canon = str(by_name.get(key_or_name, ""))
	if canon.is_empty():
		return null
	if _audio_cache.has(canon):
		return _audio_cache[canon] as AudioStream
	var raw := _p_aud.read_bytes(canon)
	if raw.is_empty():
		return null
	var stream: AudioStream = null
	if raw.size() >= 4 and raw[0] == 0x4F and raw[1] == 0x67 and raw[2] == 0x67 and raw[3] == 0x53:
		stream = AudioStreamOggVorbis.load_from_buffer(raw)
	else:
		var mp3 := AudioStreamMP3.new()
		mp3.data = raw
		stream = mp3
	if stream != null:
		_audio_cache[canon] = stream
	return stream


func get_so_data(so_key: String) -> Dictionary:
	if _so_cache.has(so_key):
		return _so_cache[so_key] as Dictionary
	var v: Variant = _p_cfg.read_json(so_key)
	var d: Dictionary = v as Dictionary if v is Dictionary else {}
	_so_cache[so_key] = d
	return d


func get_sunlight_presets() -> Dictionary:
	return get_so_data("so/sunlight_presets")


func get_survivor_parts() -> Dictionary:
	return get_so_data("so/survivor_parts")


func get_weapon_assets() -> Dictionary:
	return get_so_data("so/weapon_assets")


func get_config_bytes(key_or_name: String) -> PackedByteArray:
	var canon := key_or_name
	if not _p_cfg.has_key(canon):
		var by_name: Dictionary = index.get("config_by_name", {})
		canon = str(by_name.get(key_or_name, ""))
	if canon.is_empty():
		return PackedByteArray()
	return _p_cfg.read_bytes(canon)


func tr_i2(key: String, fallback: String = "") -> String:
	if not _i2_loaded:
		_i2_loaded = true
		var parsed: Variant = _p_cfg.read_json("i2_ru")
		if parsed is Dictionary:
			_i2_ru = parsed as Dictionary
	if _i2_ru.has(key):
		var s := str(_i2_ru[key])
		if not s.is_empty():
			return s
	return fallback if not fallback.is_empty() else key


func get_scene_spec(scene_id: String) -> Dictionary:
	var v: Variant = _p_scn.read_json(scene_id)
	return v as Dictionary if v is Dictionary else {}


func get_scene_mesh(key: String) -> ArrayMesh:
	if _scn_mesh_cache.has(key):
		return _scn_mesh_cache[key] as ArrayMesh
	var blob := _p_scn.read_bytes(key)
	var m := MeshDecoder.decode_lms1(blob)
	if m != null:
		_scn_mesh_cache[key] = m
	return m


func get_prefab_spec(prefab_id: String) -> Array:
	if _prefabs_cache.is_empty():
		var v: Variant = _p_scn.read_json("prefabs")
		if v is Dictionary:
			_prefabs_cache = v as Dictionary
	var parts: Variant = _prefabs_cache.get(prefab_id, null)
	if parts is Array and not (parts as Array).is_empty():
		return parts as Array
	var full := get_full_prefab(prefab_id)
	if not full.is_empty():
		var fparts: Array = []
		for pt_v in (full.get("parts", []) as Array):
			if pt_v is Dictionary and bool((pt_v as Dictionary).get("active", true)) and str((pt_v as Dictionary).get("role", "")) != "broken":
				fparts.append(pt_v)
		return fparts
	return []


func get_prefab_meta(prefab_id: String) -> Dictionary:
	if _prefab_meta_cache.is_empty():
		var v: Variant = _p_scn.read_json("prefab_meta")
		if v is Dictionary:
			_prefab_meta_cache = v as Dictionary
	var meta: Variant = _prefab_meta_cache.get(prefab_id, null)
	if meta is Dictionary and not (meta as Dictionary).is_empty():
		return meta as Dictionary
	var full := get_full_prefab(prefab_id)
	if not full.is_empty():
		return full.get("meta", {}) as Dictionary
	return {}


func get_full_prefab(name_or_path: String) -> Dictionary:
	if name_or_path.is_empty() or _p_prefabs.size() == 0:
		return {}
	if _prefab_lib_cache.has(name_or_path):
		return _prefab_lib_cache[name_or_path] as Dictionary
	if _prefab_lib_index.is_empty():
		var iv: Variant = _p_prefabs.read_json("_index")
		if iv is Dictionary:
			_prefab_lib_index = iv as Dictionary
	var key := name_or_path
	if not _p_prefabs.has_key(key):
		if _p_prefabs.has_key("p/" + key):
			key = "p/" + key
		else:
			var by_nm: Dictionary = _prefab_lib_index.get("by_name", {}) as Dictionary
			key = str(by_nm.get(name_or_path, ""))
	if key.is_empty() or not _p_prefabs.has_key(key):
		return {}
	var rv: Variant = _p_prefabs.read_json(key)
	var out: Dictionary = rv as Dictionary if rv is Dictionary else {}
	_prefab_lib_cache[name_or_path] = out
	return out


func list_prefabs_in_category(category: String) -> Array:
	if _p_prefabs.size() == 0:
		return []
	if _prefab_lib_index.is_empty():
		var iv: Variant = _p_prefabs.read_json("_index")
		if iv is Dictionary:
			_prefab_lib_index = iv as Dictionary
	var by_cat: Dictionary = _prefab_lib_index.get("by_category", {}) as Dictionary
	return by_cat.get(category, []) as Array


func get_kefir_ref(table_name: String) -> Variant:
	var key := "refs/" + table_name
	if _kefir_ref_cache.has(key):
		return _kefir_ref_cache[key]
	if _p_kefir.size() == 0 or not _p_kefir.has_key(key):
		return {}
	var v: Variant = _p_kefir.read_json(key)
	_kefir_ref_cache[key] = v
	return v


func get_kefir_client_ref(table_name: String) -> Variant:
	var key := "client/" + table_name
	if _kefir_ref_cache.has(key):
		return _kefir_ref_cache[key]
	if _p_kefir.size() == 0 or not _p_kefir.has_key(key):
		return {}
	var v: Variant = _p_kefir.read_json(key)
	_kefir_ref_cache[key] = v
	return v


func get_rig_spec(rig_id: String) -> Dictionary:
	var v: Variant = _p_anim.read_json("rig/" + rig_id)
	return v as Dictionary if v is Dictionary else {}


func get_rig_mesh(mesh_key: String) -> ArrayMesh:
	if _rig_mesh_cache.has(mesh_key):
		return _rig_mesh_cache[mesh_key] as ArrayMesh
	var blob := _p_anim.read_bytes(mesh_key)
	var m := MeshDecoder.decode_lms1(blob)
	if m != null:
		_rig_mesh_cache[mesh_key] = m
	return m


func get_anim_blob(clip_key: String) -> PackedByteArray:
	return _p_anim.read_bytes(clip_key)


func get_pack_counts() -> Dictionary:
	return {
		"textures": _p_tex.size(),
		"sprites": _p_spr.size(),
		"meshes": _p_mesh.size(),
		"materials": _p_mat.size(),
		"ui": _p_ui.size(),
		"audio": _p_aud.size(),
		"configs": _p_cfg.size(),
		"scenes": _p_scn.size(),
		"prefabs": _p_prefabs.size(),
		"kefir_refs": _p_kefir.size(),
		"anims": _p_anim.size(),
	}
