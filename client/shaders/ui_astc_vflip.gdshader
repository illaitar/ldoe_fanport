shader_type canvas_item;

// Zero-recompression V-flip + optional split-alpha shader for Unity bottom-up ASTC/ETC2 UI sprites.
uniform float uv_y_sum = 1.0;
uniform float flip_v = 1.0;
uniform float has_alpha_tex = 0.0;
uniform sampler2D alpha_tex : filter_linear_mipmap;

varying vec4 v_modulate;

void vertex() {
	v_modulate = COLOR;
}

void fragment() {
	vec2 uv = UV;
	if (flip_v > 0.5) {
		uv.y = uv_y_sum - uv.y;
	}
	vec4 c = texture(TEXTURE, uv);
	if (has_alpha_tex > 0.5) {
		c.a *= texture(alpha_tex, uv).r;
	}
	COLOR = c * v_modulate;
}
