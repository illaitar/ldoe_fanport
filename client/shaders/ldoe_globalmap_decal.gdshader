shader_type spatial;
render_mode cull_disabled, unshaded, depth_draw_never, blend_mix;

// Exact 1-to-1 port of Unity LDoE/GlobalMap/SandDecal, DecalUV & LDoE/TerrainDecal (feathered edges!)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform vec3 ldoe_ambient_sky;
global uniform vec3 ldoe_fog_color;

uniform sampler2D main_tex : filter_linear_mipmap, repeat_enable;
uniform sampler2D mask_tex : filter_linear_mipmap, repeat_enable;
uniform sampler2D tex2 : filter_linear_mipmap, repeat_enable;
uniform bool has_mask = false;
uniform bool has_tex2 = false;
uniform bool use_world_xz = false;
uniform bool is_global_map = true;
uniform vec4 main_st = vec4(1.0, 1.0, 0.0, 0.0);
uniform vec4 mask_st = vec4(1.0, 1.0, 0.0, 0.0);
uniform vec4 tint_color = vec4(1.0, 1.0, 1.0, 1.0);

varying vec2 v_uv_main;
varying vec2 v_uv_mask;
varying vec3 v_sun_lit;
varying vec4 v_vcol;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	vec2 base_uv = use_world_xz ? vec2(-wp.x, wp.z) : UV;
	v_uv_main = base_uv * main_st.xy + main_st.zw;
	v_uv_mask = base_uv * mask_st.xy + mask_st.zw;
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	v_sun_lit = vec3(ndl) * ldoe_sun_color;
	v_vcol = COLOR;
}

void fragment() {
	vec4 m_samp = texture(main_tex, v_uv_main);
	vec3 col = m_samp.rgb * tint_color.rgb;
	// Verified from real APK Dirt/Stone_Dirt meshes: center vertices have COLOR.r = 0.0, outer edge = 1.0!
	float vr = is_global_map ? clamp(1.0 - v_vcol.r, 0.0, 1.0) : clamp(v_vcol.r, 0.0, 1.0);
	if (has_tex2) {
		float m2 = has_mask ? texture(mask_tex, v_uv_mask).r : 0.5;
		col = mix(col, texture(tex2, v_uv_main * 0.5).rgb, m2 * 0.55);
	}
	float a = m_samp.a * tint_color.a;
	if (has_mask) {
		float m = texture(mask_tex, v_uv_mask).r;
		float feathered = smoothstep(0.04, 0.72, vr * (1.28 - m * 0.65));
		a = feathered * vr * tint_color.a;
	} else {
		a *= vr;
	}
	if (a < 0.015) {
		discard;
	}
	vec3 lit = is_global_map ? (v_sun_lit + ldoe_fog_color) : (v_sun_lit + ldoe_ambient_sky);
	ALBEDO = srgb_to_linear(clamp(col * lit, 0.0, 1.5));
	ALPHA = a;
}
