shader_type spatial;
render_mode cull_back, depth_draw_opaque;

// Exact 1-to-1 port of Unity LDoE/VertexLit (2 Textures Mix) (decompiled GLSL ES 3.00, 162 materials)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform float ldoe_sun_mult;
global uniform vec3 ldoe_ambient_sky;
global uniform vec3 ldoe_ambient_equator;
global uniform vec3 ldoe_ambient_ground;
global uniform vec3 ldoe_fog_color;
global uniform float ldoe_fog_power;

uniform sampler2D main_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D main_tex2 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D layer_mix_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec4 main_st = vec4(1.0, 1.0, 0.0, 0.0);
uniform vec4 main2_st = vec4(1.0, 1.0, 0.0, 0.0);
uniform vec4 mix_st = vec4(1.0, 1.0, 0.0, 0.0);
uniform vec4 tint_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform float smooth1 = -0.2;
uniform float smooth2 = 0.2;

varying vec3 v_sun_lit;
varying float v_blend_v;
varying float v_fog_f;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	float sun_t = min(ndl, 1.0);
	float gnd_t = max(0.5 - ndl, 0.0) * 2.0;
	vec3 hemi = mix(ldoe_ambient_equator, ldoe_sun_color, sun_t);
	hemi = mix(hemi, ldoe_ambient_ground, gnd_t);
	v_sun_lit = hemi * ldoe_sun_mult;
	v_blend_v = COLOR.r;
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	float dist = length(CAMERA_POSITION_WORLD - wp);
	float far_f = clamp(1.0 - smoothstep(25.0, 55.0, dist) * ldoe_fog_power, 0.0, 1.0);
	float h_ramp = clamp((wp.y - 2.0) * -0.5, 0.0, 1.0);
	float height_f = max(1.0 - ldoe_fog_power * 0.45 * h_ramp, 1.0 - ldoe_fog_power);
	v_fog_f = clamp(far_f * height_f, 0.0, 1.0);
}

void fragment() {
	float m = texture(layer_mix_tex, UV * mix_st.xy + mix_st.zw).r;
	float e0 = m + smooth1 + 0.001;
	float e1 = m + smooth2;
	float t = clamp((v_blend_v - e0) / max(abs(e1 - e0), 0.001), 0.0, 1.0);
	t = t * t * (3.0 - 2.0 * t);
	vec3 c1 = texture(main_tex, UV * main_st.xy + main_st.zw).rgb;
	vec3 c2 = texture(main_tex2, UV * main2_st.xy + main2_st.zw).rgb;
	ALBEDO = mix(c1, c2, t) * tint_color.rgb;
	ROUGHNESS = 1.0;
	METALLIC = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float sh = mix(0.28, 1.0, ATTENUATION);
		vec3 lit_srgb = v_sun_lit * sh + ldoe_ambient_sky;
		vec3 col_srgb = mix(ldoe_fog_color, ALBEDO * lit_srgb, v_fog_f);
		SPECULAR_LIGHT += srgb_to_linear(clamp(col_srgb, 0.0, 1.5));
	} else {
		float ndl = max(dot(NORMAL, LIGHT), 0.0);
		float att = clamp(ATTENUATION, 0.0, 1.0);
		vec3 raw_add = LIGHT_COLOR * (att * ndl * 0.22);
		float luma = dot(raw_add, vec3(0.2126729, 0.7151522, 0.0721750));
		vec3 sat_add = clamp(mix(vec3(luma), raw_add, 1.7), vec3(0.0), vec3(0.75));
		SPECULAR_LIGHT += srgb_to_linear(ALBEDO) * sat_add;
	}
}
