shader_type spatial;
render_mode cull_disabled, depth_draw_opaque;

// Double-sided LDoE/VertexLit for Home Base walls/doors/windows so no edge is ever see-through or inside-out.
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform float ldoe_sun_mult;
global uniform vec3 ldoe_ambient_sky;
global uniform vec3 ldoe_ambient_equator;
global uniform vec3 ldoe_ambient_ground;
global uniform vec3 ldoe_fog_color;
global uniform float ldoe_fog_power;

uniform sampler2D main_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec4 tint_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec2 uv_scale = vec2(1.0, 1.0);
uniform vec2 uv_offset = vec2(0.0, 0.0);
uniform float flip_v = 0.0;

varying vec3 v_sun_lit;
varying float v_fog_f;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(abs(dot(wn, normalize(ldoe_sun_dir))), 0.15);
	float sun_t = min(ndl, 1.0);
	float gnd_t = max(0.5 - ndl, 0.0) * 2.0;
	vec3 hemi = mix(ldoe_ambient_equator, ldoe_sun_color, sun_t);
	hemi = mix(hemi, ldoe_ambient_ground, gnd_t);
	v_sun_lit = hemi * ldoe_sun_mult;
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	float dist = length(CAMERA_POSITION_WORLD - wp);
	v_fog_f = clamp(1.0 - smoothstep(25.0, 55.0, dist) * ldoe_fog_power, 0.0, 1.0);
}

void fragment() {
	vec2 uv = UV;
	if (flip_v > 0.5) {
		uv.y = 1.0 - uv.y;
	}
	vec2 tuv = uv * uv_scale + uv_offset;
	vec4 tex = texture(main_tex, tuv);
	ALBEDO = tex.rgb * tint_color.rgb;
	ROUGHNESS = 1.0;
	METALLIC = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float sh = mix(0.32, 1.0, ATTENUATION);
		vec3 lit_srgb = v_sun_lit * sh + ldoe_ambient_sky;
		vec3 col_srgb = ALBEDO * lit_srgb;
		col_srgb = mix(ldoe_fog_color, col_srgb, v_fog_f);
		SPECULAR_LIGHT += srgb_to_linear(clamp(col_srgb, 0.0, 1.5));
	} else {
		float ndl = max(dot(NORMAL, LIGHT), 0.0);
		float att = clamp(ATTENUATION, 0.0, 1.0);
		vec3 lin_albedo = srgb_to_linear(ALBEDO);
		vec3 lin_light = clamp(LIGHT_COLOR * 0.18, vec3(0.0), vec3(0.55));
		SPECULAR_LIGHT += lin_albedo * lin_light * (att * ndl);
	}
}
