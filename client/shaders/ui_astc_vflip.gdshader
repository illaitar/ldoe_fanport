shader_type canvas_item;

// Zero-recompression V-flip, optional split-alpha, UIFlippable, and Unity Image.Type.Filled shader.
uniform float uv_y_sum = 1.0;
uniform float uv_x_sum = 1.0;
uniform float flip_v = 1.0;
uniform float flip_x = 0.0;
uniform float flip_y_ui = 0.0;
uniform float has_alpha_tex = 0.0;
uniform sampler2D alpha_tex : filter_linear_mipmap;

// Local atlas rect (u0, v0, du, dv) for exact [0..1] fill computation inside AtlasTexture
uniform vec4 uv_rect = vec4(0.0, 0.0, 1.0, 1.0);
// fill_method: -1=off, 0=Horizontal, 1=Vertical, 2=Radial90, 3=Radial180, 4=Radial360
uniform int fill_method = -1;
uniform int fill_origin = 0;
uniform float fill_amount = 1.0;
uniform float fill_cw = 1.0;

varying vec4 v_modulate;

void vertex() {
	v_modulate = COLOR;
}

void fragment() {
	// Compute normalized [0..1] sprite-local coordinates (top-down in Godot screen space)
	vec2 loc = (UV - uv_rect.xy) / max(uv_rect.zw, vec2(0.0001));
	if (fill_method >= 0) {
		float fa = clamp(fill_amount, 0.0, 1.0);
		if (fa <= 0.0001) {
			discard;
		}
		if (fa < 0.9999) {
			if (fill_method == 0) {
				// Horizontal: origin 0=Left, 1=Right
				float t = (fill_origin == 1) ? (1.0 - loc.x) : loc.x;
				if (t > fa) {
					discard;
				}
			} else if (fill_method == 1) {
				// Vertical: origin 0=Bottom (loc.y=1), 1=Top (loc.y=0)
				float t = (fill_origin == 1) ? loc.y : (1.0 - loc.y);
				if (t > fa) {
					discard;
				}
			} else if (fill_method == 4) {
				// Radial360: origin 0=Bottom, 1=Right, 2=Top, 3=Left
				vec2 d = loc - vec2(0.5);
				float ang = atan(d.y, d.x); // -PI..PI, 0=Right, PI/2=Bottom, -PI/2=Top
				float start_a = (fill_origin == 0) ? 1.5707963 : ((fill_origin == 1) ? 0.0 : ((fill_origin == 2) ? -1.5707963 : 3.14159265));
				float diff = (fill_cw > 0.5) ? (ang - start_a) : (start_a - ang);
				float frac = fract(diff / 6.2831853 + 1.0);
				if (frac > fa) {
					discard;
				}
			} else if (fill_method == 3) {
				// Radial180
				float t = (fill_origin == 0) ? loc.x : (1.0 - loc.x);
				if (t > fa) {
					discard;
				}
			} else if (fill_method == 2) {
				// Radial90
				float t = max(loc.x, 1.0 - loc.y);
				if (t > fa) {
					discard;
				}
			}
		}
	}

	vec2 uv = UV;
	if (flip_x > 0.5) {
		uv.x = uv_x_sum - uv.x;
	}
	float effective_vflip = abs(flip_v - flip_y_ui);
	if (effective_vflip > 0.5) {
		uv.y = uv_y_sum - uv.y;
	}
	vec4 c = texture(TEXTURE, uv);
	if (has_alpha_tex > 0.5) {
		c.a *= texture(alpha_tex, uv).r;
	}
	COLOR = c * v_modulate;
}
