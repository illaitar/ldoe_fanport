shader_type spatial;
render_mode cull_disabled, unshaded, blend_mix, depth_draw_never;

// Exact 1-to-1 port of Unity LDoE/GlobalMap/Parts (decompiled GLSL ES 3.00 lines 74, 99-101!)
uniform sampler2D main_tex : filter_linear_mipmap, repeat_enable;
uniform sampler2D alpha_tex : filter_linear_mipmap, repeat_enable;
uniform bool has_alpha = true;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void fragment() {
	vec3 rgb = texture(main_tex, UV).rgb;
	float a = has_alpha ? texture(alpha_tex, UV).r : 1.0;
	if (a < 0.02) {
		discard;
	}
	ALBEDO = srgb_to_linear(clamp(rgb, 0.0, 1.0));
	ALPHA = a;
}
