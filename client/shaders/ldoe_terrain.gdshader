shader_type spatial;
render_mode cull_back, depth_draw_opaque;

// Exact 1-to-1 port of Unity LDoE/Terrain (decompiled GLSL ES 3.00 — 3-layer splat + green exit border!)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform float ldoe_sun_mult;
global uniform vec3 ldoe_ambient_sky;
global uniform vec3 ldoe_ambient_equator;
global uniform vec3 ldoe_ambient_ground;
global uniform vec4 ldoe_border_color;
global uniform vec2 ldoe_border_offset;
global uniform float ldoe_chunk_size;

uniform sampler2D layer0_tex : filter_linear_mipmap, repeat_enable;
uniform sampler2D layer1_tex : filter_linear_mipmap, repeat_enable;
uniform sampler2D layer2_tex : filter_linear_mipmap, repeat_enable;
uniform sampler2D layer_mix_tex : filter_linear_mipmap, repeat_enable;
uniform vec4 layer0_st = vec4(0.3, 0.3, 0.0, 0.0);
uniform vec4 layer1_st = vec4(0.4, 0.4, 0.0, 0.0);
uniform vec4 layer2_st = vec4(0.3, 0.3, 0.0, 0.0);
uniform vec4 layer_mix_st = vec4(0.2, 0.2, 0.0, 0.0);
uniform bool use_procedural_splat = false;
uniform bool enable_border = true;

varying vec4 v_uv01;
varying vec4 v_uv2m;
varying vec3 v_sun_lit;
varying vec4 v_vcol;
varying vec3 v_wpos;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	v_wpos = wp;
	// Exact LDoE/Terrain lines 180-183: world XZ * _LayerN_ST.xy + zw
	v_uv01.xy = wp.xz * layer0_st.xy + layer0_st.zw;
	v_uv01.zw = wp.xz * layer1_st.xy + layer1_st.zw;
	v_uv2m.xy = wp.xz * layer2_st.xy + layer2_st.zw;
	v_uv2m.zw = wp.xz * layer_mix_st.xy + layer_mix_st.zw;
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	float sun_t = min(ndl, 1.0);
	float gnd_t = max(0.5 - ndl, 0.0) * 2.0;
	vec3 hemi = mix(ldoe_ambient_equator, ldoe_sun_color, sun_t);
	hemi = mix(hemi, ldoe_ambient_ground, gnd_t);
	v_sun_lit = hemi * ldoe_sun_mult;
	v_vcol = COLOR;
}

void fragment() {
	float m = texture(layer_mix_tex, v_uv2m.zw).r;
	vec2 splat = v_vcol.rg;
	if (use_procedural_splat) {
		// Low-frequency organic patches matching live APK Home Base / Pine Grove density
		float n_a = texture(layer_mix_tex, v_wpos.xz * 0.036 + vec2(0.13, 0.41)).r;
		float n_b = texture(layer_mix_tex, v_wpos.xz * 0.052 + vec2(0.67, 0.22)).r;
		// R = grass2 vs mud1 weight, G = rocks0 stone patches (visible like live APK!)
		splat.r = clamp(n_a * 1.12 - 0.16, 0.0, 1.0);
		splat.g = clamp(n_b * 1.18 - 0.36, 0.0, 1.0);
	}
	// Exact LDoE/Terrain lines 335-356 smoothstep blending!
	float w21 = clamp((splat.r - (m - 0.5)) / 0.5, 0.0, 1.0);
	w21 = w21 * w21 * (3.0 - 2.0 * w21);
	vec3 c2 = texture(layer2_tex, v_uv2m.xy).rgb;
	vec3 c1 = texture(layer1_tex, v_uv01.zw).rgb;
	vec3 c12 = mix(c1, c2, w21);
	float w0 = clamp((splat.g - (m - 0.2)) * 1.6666666, 0.0, 1.0);
	w0 = w0 * w0 * (3.0 - 2.0 * w0);
	vec3 c0 = texture(layer0_tex, v_uv01.xy).rgb;
	ALBEDO = mix(c12, c0, w0);
	ROUGHNESS = 1.0;
	METALLIC = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float sh = mix(0.24, 1.0, ATTENUATION);
		vec3 lit_srgb = v_sun_lit * sh + ldoe_ambient_sky;
		vec3 col_srgb = ALBEDO * lit_srgb;
		if (enable_border) {
			// Exact LDoE crisp emerald map-exit border strip (tight edge ribbon, never washing out snow!)
			vec2 inner = ldoe_border_offset - vec2(ldoe_chunk_size * 0.55);
			float d_out = max(abs(v_wpos.x) - inner.x, abs(v_wpos.z) - inner.y);
			float outside = smoothstep(0.0, 0.95, d_out);
			vec3 tinted = col_srgb * vec3(0.66, 0.86, 0.56) + ldoe_border_color.rgb * 0.20;
			col_srgb = mix(col_srgb, tinted, outside * 0.34);
		}
		SPECULAR_LIGHT += srgb_to_linear(clamp(col_srgb, 0.0, 1.25));
	} else {
		float ndl = max(dot(NORMAL, LIGHT), 0.0);
		float att = clamp(ATTENUATION, 0.0, 1.0);
		vec3 raw_add = LIGHT_COLOR * (att * ndl * 0.22);
		float luma = dot(raw_add, vec3(0.2126729, 0.7151522, 0.0721750));
		vec3 sat_add = clamp(mix(vec3(luma), raw_add, 1.7), vec3(0.0), vec3(0.75));
		SPECULAR_LIGHT += srgb_to_linear(ALBEDO) * sat_add;
	}
}
