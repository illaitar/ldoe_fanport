class_name MaterialFactory
extends RefCounted
## Compiles APK Material JSON specs + zero-recompression LTX1 ASTC textures into
## exact 1-to-1 Godot ports of LDoE's compiled Unity GLSL shaders (LDoEBuffer Trilight).

static var _cache: Dictionary = {} # canon_key -> Material
static var _shaders: Dictionary = {} # key -> Shader


static func clear_cache() -> void:
	_cache.clear()


static func _sh(id: String) -> Shader:
	if _shaders.has(id):
		return _shaders[id] as Shader
	var p := "res://shaders/%s.gdshader" % id
	var s := load(p) as Shader
	_shaders[id] = s
	return s


static func get_material(mat_key_or_name: String) -> Material:
	if mat_key_or_name.is_empty():
		return null
	if _cache.has(mat_key_or_name):
		return _cache[mat_key_or_name] as Material
	var spec := AssetRegistry.get_material_spec(mat_key_or_name)
	if spec.is_empty():
		return null
	var mat := build_from_spec(spec)
	if mat != null:
		_cache[mat_key_or_name] = mat
	return mat


static func _tex_and_st(texs: Dictionary, prop_name: String) -> Dictionary:
	var entry: Dictionary = texs.get(prop_name, {}) as Dictionary
	if entry.is_empty():
		return {"tex": null, "v_flip": true, "st": Vector4(1.0, 1.0, 0.0, 0.0)}
	var rec := AssetRegistry.get_texture_record(str(entry.get("tex", "")), true)
	var sc: Array = entry.get("scale", [1.0, 1.0]) as Array
	var of: Array = entry.get("offset", [0.0, 0.0]) as Array
	return {
		"tex": rec.get("tex", null) as Texture2D,
		"v_flip": bool(rec.get("v_flip", true)),
		"st": Vector4(float(sc[0]), float(sc[1]), float(of[0]), float(of[1])),
	}


static func _col(cols: Dictionary, prop_name: String, def_col: Color = Color.WHITE) -> Color:
	if not cols.has(prop_name):
		return def_col
	var a: Array = cols[prop_name] as Array
	if a.size() >= 4:
		return Color(float(a[0]), float(a[1]), float(a[2]), float(a[3]))
	if a.size() == 3:
		return Color(float(a[0]), float(a[1]), float(a[2]), 1.0)
	return def_col


static func build_from_spec(spec: Dictionary) -> Material:
	var nm := str(spec.get("name", "")).to_lower()
	var sh_name := AssetRegistry.get_shader_name(str(spec.get("shader", "")))
	var texs: Dictionary = spec.get("texs", {}) as Dictionary
	var cols: Dictionary = spec.get("colors", {}) as Dictionary
	var flts: Dictionary = spec.get("floats", {}) as Dictionary
	var rq := int(spec.get("rq", -1))
	var kw: Array = spec.get("kw", []) as Array

	var main := _tex_and_st(texs, "_MainTex")
	if main["tex"] == null:
		main = _tex_and_st(texs, "_BaseMap")
	var tint := _col(cols, "_Color", _col(cols, "_BaseColor", Color.WHITE))
	var main_tex: Texture2D = main["tex"] as Texture2D
	var main_st: Vector4 = main["st"] as Vector4
	var flip_v_f := 0.0 if bool(main["v_flip"]) else 1.0

	# 1. GlobalMap Ground / GroundOnTop / GroundOverWater (real 4-layer splat!)
	if sh_name in ["LDoE/GlobalMap/Ground", "LDoE/GlobalMap/GroundOnTop", "LDoE/GlobalMap/GroundOverWater"]:
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_globalmap_ground")
		var t2 := _tex_and_st(texs, "_Tex2")
		var t3 := _tex_and_st(texs, "_Tex3")
		var t4 := _tex_and_st(texs, "_Tex4")
		var tm := _tex_and_st(texs, "_Mask")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		if t2["tex"] != null: sm.set_shader_parameter("tex2", t2["tex"])
		if t3["tex"] != null: sm.set_shader_parameter("tex3", t3["tex"])
		if t4["tex"] != null: sm.set_shader_parameter("tex4", t4["tex"])
		if tm["tex"] != null: sm.set_shader_parameter("mask_tex", tm["tex"])
		sm.set_shader_parameter("main_st", main_st)
		sm.set_shader_parameter("tex2_st", t2["st"])
		sm.set_shader_parameter("tex3_st", t3["st"])
		sm.set_shader_parameter("tex4_st", t4["st"])
		sm.set_shader_parameter("mask_st", tm["st"])
		sm.set_shader_parameter("has_tex3", t3["tex"] != null)
		sm.set_shader_parameter("has_tex4", t4["tex"] != null)
		sm.set_shader_parameter("is_ground_on_top", sh_name == "LDoE/GlobalMap/GroundOnTop")
		sm.set_shader_parameter("is_ground_over_water", sh_name == "LDoE/GlobalMap/GroundOverWater")
		return sm

	# 2. GlobalMap Water
	if sh_name == "LDoE/GlobalMap/Water":
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_globalmap_water")
		var dm := _tex_and_st(texs, "_DistortionMap")
		var f1 := _tex_and_st(texs, "_FoamTex")
		var f2 := _tex_and_st(texs, "_FoamTex2")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		if dm["tex"] != null: sm.set_shader_parameter("distortion_map", dm["tex"])
		if f1["tex"] != null: sm.set_shader_parameter("foam_tex", f1["tex"])
		if f2["tex"] != null: sm.set_shader_parameter("foam_tex2", f2["tex"])
		sm.set_shader_parameter("main_st", main_st)
		sm.set_shader_parameter("dist_st", dm["st"])
		sm.set_shader_parameter("distortion_power", float(flts.get("_DistortionPower", 0.042)))
		return sm

	# 3. GlobalMap Parts (1,440 rocks/details/grasses with _Alpha texture)
	if sh_name == "LDoE/GlobalMap/Parts":
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_globalmap_parts")
		var al := _tex_and_st(texs, "_Alpha")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		if al["tex"] != null: sm.set_shader_parameter("alpha_tex", al["tex"])
		sm.set_shader_parameter("has_alpha", al["tex"] != null)
		return sm

	# 3b. GlobalMap ObjectOutline (Unity fog-of-war sketch overlay — invisible when fog is cleared!)
	if sh_name == "LDoE/GlobalMap/ObjectOutline":
		var omat := StandardMaterial3D.new()
		omat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		omat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		omat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
		omat.albedo_color = Color(0.0, 0.0, 0.0, 0.0)
		return omat

	# 4. GlobalMap Objects / ObjectsWithOutline / Trees / Matcap
	if sh_name in ["LDoE/GlobalMap/Objects", "LDoE/GlobalMap/ObjectsWithOutline", "LDoE/GlobalMap/Trees", "LDoE/GlobalMap/Matcap"]:
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_globalmap_objects")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		sm.set_shader_parameter("tint_color", tint)
		sm.set_shader_parameter("uv_scale", Vector2(main_st.x, main_st.y))
		sm.set_shader_parameter("uv_offset", Vector2(main_st.z, main_st.w))
		sm.set_shader_parameter("flip_v", flip_v_f)
		return sm

	# 5. GlobalMap SandDecal / DecalUV (unshaded) vs outdoor TerrainDecal / Road (lit!)
	if sh_name in ["LDoE/GlobalMap/SandDecal", "LDoE/GlobalMap/DecalUV"]:
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_globalmap_decal")
		var mk := _tex_and_st(texs, "_Mask")
		var t2 := _tex_and_st(texs, "_Tex2")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		if mk["tex"] != null: sm.set_shader_parameter("mask_tex", mk["tex"])
		if t2["tex"] != null: sm.set_shader_parameter("tex2", t2["tex"])
		sm.set_shader_parameter("has_mask", mk["tex"] != null)
		sm.set_shader_parameter("has_tex2", t2["tex"] != null)
		sm.set_shader_parameter("use_world_xz", sh_name == "LDoE/GlobalMap/SandDecal")
		sm.set_shader_parameter("is_global_map", true)
		sm.set_shader_parameter("main_st", main_st)
		sm.set_shader_parameter("mask_st", mk["st"])
		sm.set_shader_parameter("tint_color", tint)
		return sm

	if sh_name in ["LDoE/TerrainDecal", "LDoE/Road"]:
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_terrain_decal")
		var mk := _tex_and_st(texs, "_Mask")
		var t2 := _tex_and_st(texs, "_Tex2")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		if mk["tex"] != null: sm.set_shader_parameter("mask_tex", mk["tex"])
		if t2["tex"] != null: sm.set_shader_parameter("tex2", t2["tex"])
		sm.set_shader_parameter("has_mask", mk["tex"] != null)
		sm.set_shader_parameter("has_tex2", t2["tex"] != null)
		sm.set_shader_parameter("main_st", main_st)
		sm.set_shader_parameter("mask_st", mk["st"])
		sm.set_shader_parameter("tint_color", tint)
		return sm

	# 6. Outdoor 3-Layer Terrain (LDoE/Terrain)
	if sh_name == "LDoE/Terrain":
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_terrain")
		var l0 := _tex_and_st(texs, "_Layer0")
		var l1 := _tex_and_st(texs, "_Layer1")
		var l2 := _tex_and_st(texs, "_Layer2")
		var lm := _tex_and_st(texs, "_LayerMix")
		if l0["tex"] != null: sm.set_shader_parameter("layer0_tex", l0["tex"])
		if l1["tex"] != null: sm.set_shader_parameter("layer1_tex", l1["tex"])
		if l2["tex"] != null: sm.set_shader_parameter("layer2_tex", l2["tex"])
		if lm["tex"] != null: sm.set_shader_parameter("layer_mix_tex", lm["tex"])
		sm.set_shader_parameter("layer0_st", l0["st"])
		sm.set_shader_parameter("layer1_st", l1["st"])
		sm.set_shader_parameter("layer2_st", l2["st"])
		sm.set_shader_parameter("layer_mix_st", lm["st"])
		sm.set_shader_parameter("use_procedural_splat", false)
		return sm

	# 7. Foliage (Trees, Bushes, Grass tufts)
	if sh_name == "LDoE/Foliage":
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_foliage")
		var ar := _tex_and_st(texs, "_AlphaR")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		if ar["tex"] != null: sm.set_shader_parameter("alpha_r_tex", ar["tex"])
		sm.set_shader_parameter("has_alpha_r", ar["tex"] != null)
		sm.set_shader_parameter("tint_color", tint)
		sm.set_shader_parameter("uv_scale", Vector2(main_st.x, main_st.y))
		sm.set_shader_parameter("uv_offset", Vector2(main_st.z, main_st.w))
		sm.set_shader_parameter("flip_v", flip_v_f)
		return sm

	# 8. Character / CharacterUI (Survivor, Zombies, NPCs, Inventory 3D preview)
	if sh_name == "LDoE/CharacterUI":
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_character_ui")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		sm.set_shader_parameter("tint_color", tint)
		sm.set_shader_parameter("uv_scale", Vector2(main_st.x, main_st.y))
		sm.set_shader_parameter("uv_offset", Vector2(main_st.z, main_st.w))
		sm.set_shader_parameter("flip_v", flip_v_f)
		return sm

	if sh_name == "LDoE/Character":
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_character")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		sm.set_shader_parameter("tint_color", tint)
		sm.set_shader_parameter("uv_scale", Vector2(main_st.x, main_st.y))
		sm.set_shader_parameter("uv_offset", Vector2(main_st.z, main_st.w))
		sm.set_shader_parameter("shininess", float(flts.get("_Shininess", 8.0)))
		sm.set_shader_parameter("flip_v", flip_v_f)
		return sm

	# 9. VertexLit (2 Textures Mix)
	if sh_name == "LDoE/VertexLit (2 Textures Mix)":
		var sm := ShaderMaterial.new()
		sm.shader = _sh("ldoe_vertexlit_2mix")
		var m2 := _tex_and_st(texs, "_MainTex2")
		var lm := _tex_and_st(texs, "_LayerMix")
		if main_tex != null: sm.set_shader_parameter("main_tex", main_tex)
		if m2["tex"] != null: sm.set_shader_parameter("main_tex2", m2["tex"])
		if lm["tex"] != null: sm.set_shader_parameter("layer_mix_tex", lm["tex"])
		sm.set_shader_parameter("main_st", main_st)
		sm.set_shader_parameter("main2_st", m2["st"])
		sm.set_shader_parameter("mix_st", lm["st"])
		sm.set_shader_parameter("tint_color", tint)
		sm.set_shader_parameter("smooth1", float(flts.get("_Smooth1", -0.2)))
		sm.set_shader_parameter("smooth2", float(flts.get("_Smooth2", 0.2)))
		return sm

	# 9b. Unity Stencil Volumetric Light Cones (Bunker warning beacons, lamps, sirens):
	# Stencil_For_Light_Effect is an invisible stencil-write pass in Unity; LightEffectAdd is a subtle additive glow!
	if sh_name == "LDoE/LightEffect/Stencil_For_Light_Effect" or "stencil_for_light" in nm:
		var smat := StandardMaterial3D.new()
		smat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		smat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		smat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
		smat.albedo_color = Color(0.0, 0.0, 0.0, 0.0)
		return smat

	if sh_name == "LDoE/LightEffect/LightEffectAdd" or sh_name.begins_with("LDoE/LightEffect/") or nm == "light_effect":
		var lmat := StandardMaterial3D.new()
		lmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		lmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		lmat.blend_mode = BaseMaterial3D.BLEND_MODE_ADD
		lmat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
		lmat.cull_mode = BaseMaterial3D.CULL_DISABLED
		lmat.albedo_color = Color(tint.r, tint.g, tint.b, 0.12)
		if main_tex != null:
			lmat.albedo_texture = main_tex
		return lmat

	# 9c. Battle.unity Target Rings (EnemyTarget selector_enemy BEFORE UseTargetAdditive!)
	if nm == "selector_enemy" or "enemytarget" in sh_name.to_lower():
		var emat := StandardMaterial3D.new()
		emat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		emat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		emat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
		emat.cull_mode = BaseMaterial3D.CULL_DISABLED
		emat.render_priority = 5
		var ca := _col(cols, "_ColorA", Color(0.96, 0.22, 0.14, 0.92))
		emat.albedo_color = Color(ca.r, ca.g, ca.b, 0.92)
		return emat

	if nm == "usetarget" or "usetarget" in sh_name.to_lower() or "alphablend" in sh_name.to_lower():
		var umat := StandardMaterial3D.new()
		umat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		umat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		if "additive" in sh_name.to_lower() or nm == "usetarget":
			umat.blend_mode = BaseMaterial3D.BLEND_MODE_ADD
		umat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
		umat.cull_mode = BaseMaterial3D.CULL_DISABLED
		umat.render_priority = 4
		umat.albedo_color = tint
		if main_tex != null:
			umat.albedo_texture = main_tex
			umat.uv1_scale = Vector3(main_st.x, main_st.y, 1.0)
			umat.uv1_offset = Vector3(main_st.z, main_st.w, 0.0)
		return umat

	# 10. Glass / BuilderDraft / Water Stencil / InfectedThing / Transparent / FogEffect / Particles / Color
	if sh_name == "LDoE/BuilderDraft":
		var dmat := StandardMaterial3D.new()
		dmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		dmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		dmat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
		dmat.cull_mode = BaseMaterial3D.CULL_DISABLED
		dmat.albedo_color = Color(tint.r * 0.25, maxf(0.65, tint.g), tint.b * 0.65, 0.42)
		if main_tex != null:
			dmat.albedo_texture = main_tex
		return dmat

	if sh_name == "LDoE/Water Stencil":
		var wmat := StandardMaterial3D.new()
		wmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		wmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		wmat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
		wmat.cull_mode = BaseMaterial3D.CULL_DISABLED
		wmat.albedo_color = Color(0.08, 0.14, 0.15, 0.56)
		if main_tex != null:
			wmat.albedo_texture = main_tex
		return wmat

	if sh_name.begins_with("LDoE/Particles/Additive") or sh_name == "LDoE/Particles/FreshnelAdditive":
		var pmat := StandardMaterial3D.new()
		pmat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		pmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		pmat.blend_mode = BaseMaterial3D.BLEND_MODE_ADD
		pmat.depth_draw_mode = BaseMaterial3D.DEPTH_DRAW_DISABLED
		pmat.cull_mode = BaseMaterial3D.CULL_DISABLED
		pmat.albedo_color = Color(tint.r, tint.g, tint.b, 0.26 if main_tex != null else 0.14)
		if main_tex != null:
			pmat.albedo_texture = main_tex
		return pmat

	if sh_name == "LDoE/InfectedThing":
		var imat := StandardMaterial3D.new()
		imat.albedo_color = tint
		if main_tex != null:
			imat.albedo_texture = main_tex
		imat.emission_enabled = true
		imat.emission = Color(0.28, 0.78, 0.22)
		imat.emission_energy_multiplier = 0.65
		return imat

	var is_wall_occluder := "wallstransparent" in nm
	var has_sep_alpha := texs.has("_AlphaR") or texs.has("_AlphaTex")
	var kw_alpha_blend := kw.has("_ALPHABLEND_ON") or (kw.has("ALPHA") and kw.has("USE_ALPHA_FROM_MAINTEX") and rq >= 2900)
	if not has_sep_alpha and (sh_name in ["LDoE/Glass", "LDoE/FogEffect", "LDoE/GlobalMap/WastelandClouds"] or (not is_wall_occluder and (("glass" in nm) or ("transparent" in nm) or rq >= 3000 or kw_alpha_blend))):
		var mat := StandardMaterial3D.new()
		mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		mat.cull_mode = BaseMaterial3D.CULL_DISABLED
		mat.albedo_color = tint
		if main_tex != null:
			mat.albedo_texture = main_tex
			mat.uv1_scale = Vector3(main_st.x, main_st.y, 1.0)
			mat.uv1_offset = Vector3(main_st.z, main_st.w, 0.0)
		return mat

	if sh_name == "LDoE/Color" and main_tex == null:
		var mat := StandardMaterial3D.new()
		mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		mat.albedo_color = tint
		return mat

	# 11. Default: Exact LDoE/VertexLit (3,899 materials — Bunker, Home, Props, Weapons, Doors!)
	var ar := _tex_and_st(texs, "_AlphaR")
	if ar["tex"] == null:
		ar = _tex_and_st(texs, "_AlphaTex")
	var sm := ShaderMaterial.new()
	sm.shader = _sh("ldoe_vertexlit")
	if main_tex != null:
		sm.set_shader_parameter("main_tex", main_tex)
	if ar["tex"] != null:
		sm.set_shader_parameter("alpha_r_tex", ar["tex"])
		sm.set_shader_parameter("has_alpha_r", true)
	var is_cutout := (not is_wall_occluder) and (has_sep_alpha or ("fence" in nm) or ("stencil" in nm) or ("cutout" in nm) or ("leaf" in nm) or kw.has("CLIP") or kw.has("_ALPHATEST_ON") or (rq >= 2450 and rq < 3000))
	sm.set_shader_parameter("alpha_cutout", is_cutout)
	sm.set_shader_parameter("alpha_cutoff", float(flts.get("_Cutoff", 0.5)))
	sm.set_shader_parameter("tint_color", Color(tint.r, tint.g, tint.b, 1.0 if not is_cutout else tint.a))
	sm.set_shader_parameter("uv_scale", Vector2(main_st.x, main_st.y))
	sm.set_shader_parameter("uv_offset", Vector2(main_st.z, main_st.w))
	sm.set_shader_parameter("flip_v", flip_v_f)
	if kw.has("VERTEXCOLOR_BAKEDLIGHT") or kw.has("BAKEDPOINTLIGHT"):
		sm.set_shader_parameter("use_vertex_color", 1.0)
		sm.set_shader_parameter("vertex_color_intensity", clampf(float(flts.get("_VertexColorIntensity", 1.0)) * 0.30, 0.08, 0.45))
	var em_col := _col(cols, "_EmissionColor", _col(cols, "_EmisColor", Color(0.0, 0.0, 0.0, 0.0)))
	var has_em_kw := kw.has("EMISSION") or kw.has("EMISSION_UV2") or kw.has("_EMISSION") or kw.has("EMISSION_ON") or kw.has("_EMISSION_ON") or kw.has("VERTEXCOLOR_NEON")
	var em_tex := _tex_and_st(texs, "_EmitTex")
	if em_tex["tex"] == null:
		em_tex = _tex_and_st(texs, "_EmissionTex")
	if has_em_kw:
		var em_val := float(flts.get("_EmitValue", 0.0))
		if em_val <= 0.001 and (em_col.r + em_col.g + em_col.b) > 0.02 and not kw.has("EMISSION_UV2"):
			em_val = 0.65
		if em_val > 0.001:
			var has_et := em_tex["tex"] != null
			if has_et:
				sm.set_shader_parameter("emit_tex", em_tex["tex"])
				sm.set_shader_parameter("has_emit_tex", true)
			var use_uv2 := kw.has("EMISSION_UV2") and float(flts.get("_UVChannelEmission", 1.0)) >= 0.5
			sm.set_shader_parameter("use_emit_uv2", use_uv2)
			var ec_vec := Vector3(em_col.r, em_col.g, em_col.b)
			if has_et and (ec_vec.x + ec_vec.y + ec_vec.z) <= 0.02:
				ec_vec = Vector3(1.0, 1.0, 1.0)
			sm.set_shader_parameter("emission_color", ec_vec)
			sm.set_shader_parameter("emit_value", clampf(em_val, 0.0, 0.48 if use_uv2 else 0.95))
	return sm


static func make_character_material(tex_key: String, tint: Color = Color.WHITE, uv_scale: Vector2 = Vector2.ONE, uv_offset: Vector2 = Vector2.ZERO, ui_mode: bool = false) -> ShaderMaterial:
	var sm := ShaderMaterial.new()
	sm.shader = _sh("ldoe_character_ui" if ui_mode else "ldoe_character")
	var rec := AssetRegistry.get_texture_record(tex_key, not ui_mode)
	if not rec.is_empty():
		sm.set_shader_parameter("main_tex", rec["tex"])
		sm.set_shader_parameter("flip_v", 0.0 if bool(rec.get("v_flip", true)) else 1.0)
	sm.set_shader_parameter("tint_color", tint)
	sm.set_shader_parameter("uv_scale", uv_scale)
	sm.set_shader_parameter("uv_offset", uv_offset)
	return sm


static func make_prop_material(tex_key: String, alpha_key: String = "", tint: Color = Color.WHITE, is_foliage: bool = false) -> ShaderMaterial:
	var sm := ShaderMaterial.new()
	sm.shader = _sh("ldoe_foliage" if is_foliage else "ldoe_vertexlit")
	var rec := AssetRegistry.get_texture_record(tex_key, true)
	if not rec.is_empty():
		sm.set_shader_parameter("main_tex", rec["tex"])
		sm.set_shader_parameter("flip_v", 0.0 if bool(rec.get("v_flip", true)) else 1.0)
	if not alpha_key.is_empty():
		var arec := AssetRegistry.get_texture_record(alpha_key, true)
		if not arec.is_empty():
			sm.set_shader_parameter("alpha_r_tex", arec["tex"])
			sm.set_shader_parameter("has_alpha_r", true)
	sm.set_shader_parameter("tint_color", tint)
	return sm
