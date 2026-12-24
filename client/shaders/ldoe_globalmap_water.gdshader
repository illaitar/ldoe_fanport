shader_type spatial;
render_mode cull_back, unshaded, blend_mix, depth_draw_opaque;

// Exact 1-to-1 port of Unity LDoE/GlobalMap/Water (decompiled GLSL ES 3.00 — fixed clamped specular!)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform vec3 ldoe_fog_color;

uniform sampler2D main_tex : filter_linear_mipmap, repeat_enable;
uniform sampler2D distortion_map : filter_linear_mipmap, repeat_enable;
uniform sampler2D foam_tex : filter_linear_mipmap, repeat_enable;
uniform sampler2D foam_tex2 : filter_linear_mipmap, repeat_enable;
uniform vec4 main_st = vec4(0.03, 0.03, -0.05, 0.05);
uniform vec4 dist_st = vec4(0.04, 0.05, -0.1, 0.1);
uniform float distortion_power = 0.042;

varying vec2 v_uv_main;
varying vec2 v_uv_dist;
varying vec3 v_sun_lit;
varying vec3 v_world_n;
varying vec3 v_view_dir;
varying float v_shore;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	vec2 wxz = vec2(-wp.x, wp.z);
	v_uv_main = wxz * main_st.xy + main_st.zw;
	v_uv_dist = wxz * dist_st.xy + dist_st.zw;
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	v_world_n = wn;
	v_view_dir = normalize(CAMERA_POSITION_WORLD - wp);
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	v_sun_lit = vec3(ndl) * ldoe_sun_color;
	v_shore = COLOR.r;
}

void fragment() {
	vec2 dist_uv = v_uv_dist + vec2(TIME * 0.015, -TIME * 0.012);
	vec2 dist = (texture(distortion_map, dist_uv).xy * 2.0 - 1.0) * distortion_power;
	vec2 f2_uv = dist * 16.0 + vec2(v_shore) - vec2(TIME * 0.08);
	float f2a = texture(foam_tex2, f2_uv).r;
	float f2b = texture(foam_tex2, f2_uv + vec2(0.5)).r;
	float m_r = texture(main_tex, v_uv_main + dist * 0.5).r;
	float foam_wave = clamp(f2a * (m_r * 1.2) + f2b * (1.0 - m_r * 1.2), 0.0, 1.0);
	float sh_t = clamp((v_shore - 0.2) * 0.76923, 0.0, 1.0);
	sh_t = sh_t * sh_t * (3.0 - 2.0 * sh_t);
	float foam_mask = texture(foam_tex, vec2(sh_t) + dist * 16.0).b;
	float foam = clamp((foam_wave + (1.0 - foam_mask)) * v_shore, 0.0, 1.0);
	vec3 wn = normalize(v_world_n);
	vec3 half_v = normalize(normalize(v_view_dir) + normalize(ldoe_sun_dir));
	float ndh = clamp(dot(wn, half_v), 0.0, 1.0);
	float spec = pow(ndh, 28.0) * 0.35;
	vec3 foam_col = vec3(foam) * vec3(0.62, 0.72, 0.76) * (1.0 - spec) * 0.45;
	vec3 water_base = vec3(0.24, 0.48, 0.56);
	vec3 lit = v_sun_lit + ldoe_fog_color;
	vec3 col = water_base * lit + foam_col + vec3(spec) * vec3(0.76, 0.82, 0.80);
	ALBEDO = srgb_to_linear(clamp(col, 0.0, 1.0));
	float edge_fade = clamp((1.0 - v_shore) * 8.0, 0.0, 1.0);
	edge_fade = edge_fade * edge_fade * (3.0 - 2.0 * edge_fade);
	ALPHA = clamp(edge_fade * 0.25 + 0.75, 0.0, 1.0);
}
