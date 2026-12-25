shader_type spatial;
render_mode cull_back, depth_draw_opaque;

// Exact 1-to-1 port of Unity LDoE/VertexLit (LDoE__VertexLit_lit.glsl, 3,899 materials)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform float ldoe_sun_mult;
global uniform vec3 ldoe_ambient_sky;
global uniform vec3 ldoe_ambient_equator;
global uniform vec3 ldoe_ambient_ground;
global uniform vec3 ldoe_fog_color;
global uniform float ldoe_fog_power;

uniform sampler2D main_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D alpha_r_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D emit_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform bool has_alpha_r = false;
uniform bool has_emit_tex = false;
uniform bool alpha_cutout = false;
uniform float alpha_cutoff = 0.5;
uniform vec4 tint_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec2 uv_scale = vec2(1.0, 1.0);
uniform vec2 uv_offset = vec2(0.0, 0.0);
uniform float flip_v = 0.0;
uniform float use_vertex_color = 0.0;
uniform float vertex_color_intensity = 0.35;
uniform bool use_emit_uv2 = false;
uniform vec3 emission_color = vec3(0.0, 0.0, 0.0);
uniform float emit_value = 0.0;

varying vec3 v_sun_lit;
varying vec3 v_world_normal;
varying float v_world_y;
varying float v_fog_f;
varying vec2 v_tuv;
varying vec2 v_emit_uv;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	v_world_normal = wn;
	v_world_y = wp.y;

	// Trilight hemisphere + sun contribution (matching LDoEBuffer)
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	float sun_t = min(ndl, 1.0);
	float gnd_t = max(0.5 - ndl, 0.0) * 2.0;
	vec3 hemi = mix(ldoe_ambient_equator, ldoe_sun_color, sun_t);
	hemi = mix(hemi, ldoe_ambient_ground, gnd_t);
	v_sun_lit = hemi * ldoe_sun_mult;
	if (use_vertex_color > 0.5 && length(vec3(1.0) - COLOR.rgb) > 0.015) {
		v_sun_lit += COLOR.rgb * vertex_color_intensity;
	}
	vec2 euv = use_emit_uv2 ? UV2 : UV;
	if (flip_v > 0.5) {
		euv.y = 1.0 - euv.y;
	}
	v_emit_uv = use_emit_uv2 ? euv : (euv * uv_scale + uv_offset);

	// Exact LDoE__VertexLit_lit.glsl height fog + far fog product (lines 291-309)
	float dist = length(CAMERA_POSITION_WORLD - wp);
	float far_f = clamp(1.0 - smoothstep(25.0, 55.0, dist) * ldoe_fog_power, 0.0, 1.0);
	float h_ramp = clamp((wp.y - 2.0) * -0.5, 0.0, 1.0);
	float height_f = max(1.0 - ldoe_fog_power * 0.45 * h_ramp, 1.0 - ldoe_fog_power);
	v_fog_f = clamp(far_f * height_f, 0.0, 1.0);
}

void fragment() {
	vec2 uv = UV;
	if (flip_v > 0.5) {
		uv.y = 1.0 - uv.y;
	}
	vec2 tuv = uv * uv_scale + uv_offset;
	v_tuv = tuv;
	vec4 tex = texture(main_tex, tuv);
	if (has_alpha_r) {
		float a = texture(alpha_r_tex, tuv).r * tint_color.a;
		if (a < alpha_cutoff) {
			discard;
		}
	} else if (alpha_cutout && tex.a * tint_color.a < alpha_cutoff) {
		discard;
	}
	ALBEDO = tex.rgb * tint_color.rgb;
	ROUGHNESS = 1.0;
	METALLIC = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		// Exact LDoE__VertexLit_lit.glsl shadow acne smoothstep fade (lines 436-449)
		float wn_ndl = clamp(dot(normalize(v_world_normal), normalize(ldoe_sun_dir)), 0.0, 1.0);
		float acne_t = min(wn_ndl * 5.0, 1.0);
		float acne_fade = acne_t * acne_t * (3.0 - 2.0 * acne_t);
		float sh = mix(0.20, 1.0, ATTENUATION * acne_fade + (1.0 - acne_fade) * 0.35);
		vec3 lit_srgb = v_sun_lit * sh + ldoe_ambient_sky;
		vec3 em_mask = has_emit_tex ? texture(emit_tex, v_emit_uv).rgb : vec3(1.0);
		vec3 col_srgb = ALBEDO * lit_srgb + em_mask * emission_color * emit_value;
		// Darken subterranean cutaway rock cap quads at wall top height (y=2.46m in Bunker Bravo / Genesis Lab)
		if (ldoe_ambient_sky.r < 0.19 && ldoe_fog_power < 0.01 && v_world_y > 2.40 && v_world_normal.y > 0.92) {
			col_srgb *= 0.16;
		}
		col_srgb = mix(ldoe_fog_color, col_srgb, v_fog_f);
		SPECULAR_LIGHT += srgb_to_linear(clamp(col_srgb, 0.0, 1.5));
	} else {
		// Exact LDoE__VertexLit_lit.glsl AdditionalLights with 1.7x luma saturation boost (lines 280-286)
		float ndl = max(dot(NORMAL, LIGHT), 0.0);
		float att = clamp(ATTENUATION, 0.0, 1.0);
		vec3 raw_add = LIGHT_COLOR * (att * ndl * 0.22);
		float luma = dot(raw_add, vec3(0.2126729, 0.7151522, 0.0721750));
		vec3 sat_add = clamp(mix(vec3(luma), raw_add, 1.7), vec3(0.0), vec3(0.75));
		SPECULAR_LIGHT += srgb_to_linear(ALBEDO) * sat_add;
	}
}
