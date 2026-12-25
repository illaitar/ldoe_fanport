shader_type spatial;
render_mode cull_disabled, depth_draw_never, blend_mix;

// Lit outdoor TerrainDecal / Road shader (receives directional shadows & point lights)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform float ldoe_sun_mult;
global uniform vec3 ldoe_ambient_sky;
global uniform vec3 ldoe_ambient_equator;
global uniform vec3 ldoe_ambient_ground;
global uniform vec3 ldoe_fog_color;
global uniform float ldoe_fog_power;

uniform sampler2D main_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D mask_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D tex2 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform bool has_mask = false;
uniform bool has_tex2 = false;
uniform vec4 main_st = vec4(1.0, 1.0, 0.0, 0.0);
uniform vec4 mask_st = vec4(1.0, 1.0, 0.0, 0.0);
uniform vec4 tint_color = vec4(1.0, 1.0, 1.0, 1.0);

varying vec2 v_uv_main;
varying vec2 v_uv_mask;
varying vec3 v_sun_lit;
varying vec4 v_vcol;
varying float v_fog_f;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	v_uv_main = UV * main_st.xy + main_st.zw;
	v_uv_mask = UV * mask_st.xy + mask_st.zw;
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	float sun_t = min(ndl, 1.0);
	float gnd_t = max(0.5 - ndl, 0.0) * 2.0;
	vec3 hemi = mix(ldoe_ambient_equator, ldoe_sun_color, sun_t);
	hemi = mix(hemi, ldoe_ambient_ground, gnd_t);
	v_sun_lit = hemi * ldoe_sun_mult;
	v_vcol = COLOR;
	float dist = length(CAMERA_POSITION_WORLD - wp);
	v_fog_f = clamp(1.0 - smoothstep(25.0, 55.0, dist) * ldoe_fog_power, 0.0, 1.0);
}

void fragment() {
	vec4 m_samp = texture(main_tex, v_uv_main);
	vec3 col = m_samp.rgb * tint_color.rgb;
	float vr = clamp(v_vcol.r, 0.0, 1.0);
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
	ALBEDO = col;
	ALPHA = a;
	ROUGHNESS = 1.0;
	METALLIC = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float sh = mix(0.28, 1.0, ATTENUATION);
		vec3 lit_srgb = v_sun_lit * sh + ldoe_ambient_sky;
		vec3 col_srgb = mix(ldoe_fog_color, ALBEDO * lit_srgb, v_fog_f);
		SPECULAR_LIGHT += srgb_to_linear(clamp(col_srgb, 0.0, 1.35));
	} else {
		float ndl = max(dot(NORMAL, LIGHT), 0.0);
		float att = clamp(ATTENUATION, 0.0, 1.0);
		vec3 raw_add = LIGHT_COLOR * (att * ndl * 0.22);
		float luma = dot(raw_add, vec3(0.2126729, 0.7151522, 0.0721750));
		vec3 sat_add = clamp(mix(vec3(luma), raw_add, 1.7), vec3(0.0), vec3(0.75));
		SPECULAR_LIGHT += srgb_to_linear(ALBEDO) * sat_add;
	}
}
