shader_type spatial;
render_mode cull_disabled, unshaded;

// Exact 1-to-1 port of Unity LDoE/GlobalMap/Objects & LDoE/GlobalMap/Trees (decompiled GLSL ES 3.00!)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform vec3 ldoe_fog_color;

uniform sampler2D main_tex : filter_linear_mipmap, repeat_enable;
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
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	v_sun_lit = vec3(ndl) * ldoe_sun_color;
}

void fragment() {
	vec2 uv = UV;
	if (flip_v > 0.5) {
		uv.y = 1.0 - uv.y;
	}
	vec3 base = texture(main_tex, uv * uv_scale + uv_offset).rgb * tint_color.rgb;
	// Exact LDoE/GlobalMap/Objects: crisp sunlit relief over cool ambient fill
	vec3 lit = v_sun_lit * 1.12 + ldoe_fog_color * 0.92;
	ALBEDO = srgb_to_linear(clamp(base * lit, 0.0, 1.35));
}
