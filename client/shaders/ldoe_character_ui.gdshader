shader_type spatial;
render_mode cull_back, unshaded;

// Exact 1-to-1 port of Unity LDoE/CharacterUI (decompiled GLSL ES 3.00 — Inventory 3D preview!)
uniform sampler2D main_tex : filter_linear_mipmap, repeat_enable;
uniform vec4 tint_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec2 uv_scale = vec2(1.0, 1.0);
uniform vec2 uv_offset = vec2(0.0, 0.0);
uniform float flip_v = 0.0;
uniform vec3 ui_light_dir = vec3(-0.243, 0.509, 0.826);
uniform float light_intensity = 0.65;

varying vec3 v_lit;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(dot(wn, normalize(ui_light_dir)), 0.0);
	v_lit = vec3(ndl * light_intensity) + vec3(0.5);
}

void fragment() {
	vec2 uv = UV;
	if (flip_v > 0.5) {
		uv.y = 1.0 - uv.y;
	}
	vec2 tuv = uv * uv_scale + uv_offset;
	vec3 tex = texture(main_tex, tuv).rgb * tint_color.rgb;
	ALBEDO = srgb_to_linear(clamp(tex * v_lit, 0.0, 1.2));
}
