shader_type spatial;
render_mode cull_back, depth_draw_opaque;

// Exact 1-to-1 port of Unity LDoE/Character (LDoE__Character_lit.glsl, 361 materials)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform float ldoe_sun_mult;
global uniform vec3 ldoe_ambient_sky;
global uniform vec3 ldoe_ambient_equator;
global uniform vec3 ldoe_ambient_ground;

uniform sampler2D main_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec4 tint_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec2 uv_scale = vec2(1.0, 1.0);
uniform vec2 uv_offset = vec2(0.0, 0.0);
uniform float shininess = 8.0;
uniform float flip_v = 0.0;
uniform float has_vertex_spec_mask = 0.0;

varying vec3 v_sun_lit;
varying float v_spec_term;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	// Exact LDoE__Character_lit.glsl lines 185-196
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	float sun_t = min(ndl, 1.0);
	float gnd_t = max(0.5 - ndl, 0.0) * 2.0;
	vec3 hemi = mix(ldoe_ambient_equator, ldoe_sun_color, sun_t);
	hemi = mix(hemi, ldoe_ambient_ground, gnd_t);
	v_sun_lit = hemi * max(ldoe_sun_mult, 0.35);

	// Exact view-dependent specular term (lines 255-264)
	vec3 view_dir = normalize(CAMERA_POSITION_WORLD - wp);
	float ndv = max(dot(wn, view_dir), 0.0);
	float spec_mask = has_vertex_spec_mask > 0.5 ? COLOR.r : 0.14;
	v_spec_term = pow(max(ndv, 0.0001), max(shininess, 1.0)) * spec_mask;
}

void fragment() {
	vec2 uv = UV;
	if (flip_v > 0.5) {
		uv.y = 1.0 - uv.y;
	}
	vec2 tuv = uv * uv_scale + uv_offset;
	ALBEDO = texture(main_tex, tuv).rgb * tint_color.rgb;
	ROUGHNESS = 1.0;
	METALLIC = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float sh = mix(0.34, 1.0, ATTENUATION);
		vec3 sun_part = v_sun_lit * sh;
		vec3 lit_srgb = sun_part + ldoe_ambient_sky;
		vec3 spec_srgb = clamp(sun_part, vec3(0.0), vec3(1.0)) * v_spec_term;
		vec3 col_srgb = ALBEDO * lit_srgb + spec_srgb;
		SPECULAR_LIGHT += srgb_to_linear(clamp(col_srgb, 0.0, 1.5));
	} else {
		// Exact LDoE__Character_lit.glsl AdditionalLights with 1.7x saturation boost (lines 244-250)
		float ndl = max(dot(NORMAL, LIGHT), 0.0);
		float att = clamp(ATTENUATION, 0.0, 1.0);
		vec3 raw_add = LIGHT_COLOR * (att * ndl * 0.20);
		float luma = dot(raw_add, vec3(0.2126729, 0.7151522, 0.0721750));
		vec3 sat_add = clamp(mix(vec3(luma), raw_add, 1.7), vec3(0.0), vec3(0.65));
		SPECULAR_LIGHT += srgb_to_linear(ALBEDO) * sat_add;
	}
}
