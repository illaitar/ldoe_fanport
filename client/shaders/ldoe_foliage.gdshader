shader_type spatial;
render_mode cull_disabled, depth_draw_opaque;

// Exact 1-to-1 port of Unity LDoE/Foliage (decompiled GLSL ES 3.00, 165 materials — Pine Trees & Bushes!)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform float ldoe_sun_mult;
global uniform vec3 ldoe_ambient_sky;
global uniform vec3 ldoe_ambient_equator;
global uniform vec3 ldoe_ambient_ground;

uniform sampler2D main_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D alpha_r_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform bool has_alpha_r = false;
uniform vec4 tint_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec2 uv_scale = vec2(1.0, 1.0);
uniform vec2 uv_offset = vec2(0.0, 0.0);
uniform float flip_v = 0.0;

varying vec3 v_sun_lit;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	float sway_h = clamp((VERTEX.y - 0.35) * 0.35, 0.0, 1.0);
	float phase = wp.x * 0.65 + wp.z * 0.45;
	VERTEX.x += sin(TIME * 1.85 + phase) * 0.055 * sway_h;
	VERTEX.z += cos(TIME * 1.45 + phase * 1.3) * 0.038 * sway_h;
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	float sun_t = min(ndl, 1.0);
	float gnd_t = max(0.5 - ndl, 0.0) * 2.0;
	vec3 hemi = mix(ldoe_ambient_equator, ldoe_sun_color, sun_t);
	hemi = mix(hemi, ldoe_ambient_ground, gnd_t);
	v_sun_lit = hemi * ldoe_sun_mult;
}

void fragment() {
	vec2 uv = UV;
	if (flip_v > 0.5) {
		uv.y = 1.0 - uv.y;
	}
	vec2 tuv = uv * uv_scale + uv_offset;
	if (has_alpha_r) {
		if (texture(alpha_r_tex, tuv).r < 0.5) {
			discard;
		}
	}
	vec3 tex = texture(main_tex, tuv).rgb;
	// Exact LDoE/Foliage line 297: mix(tex, tex * _Color, 0.25)
	ALBEDO = mix(tex, tex * tint_color.rgb, 0.25);
	ROUGHNESS = 1.0;
	METALLIC = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float sh = mix(0.32, 1.0, ATTENUATION);
		vec3 lit_srgb = v_sun_lit * sh + ldoe_ambient_sky;
		SPECULAR_LIGHT += srgb_to_linear(clamp(ALBEDO * lit_srgb, 0.0, 1.5));
	} else {
		float ndl = max(dot(NORMAL, LIGHT), 0.0);
		float att = clamp(ATTENUATION, 0.0, 1.0);
		vec3 raw_add = LIGHT_COLOR * (att * ndl * 0.22);
		float luma = dot(raw_add, vec3(0.2126729, 0.7151522, 0.0721750));
		vec3 sat_add = clamp(mix(vec3(luma), raw_add, 1.7), vec3(0.0), vec3(0.75));
		SPECULAR_LIGHT += srgb_to_linear(ALBEDO) * sat_add;
	}
}
