shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, blend_mix;

// Authentic LDoE tactical AoE / Cone / Line attack telegraph with crisp bright border & animated fill sweep
uniform vec4 base_color : source_color = vec4(0.92, 0.16, 0.12, 0.85);
uniform vec4 border_color : source_color = vec4(1.0, 0.34, 0.24, 0.96);
uniform float fill_frac = 0.0;
uniform int shape_mode = 0; // 0 = circle, 1 = cone (UV.x=angle 0..1, UV.y=radius 0..1), 2 = line rect

void fragment() {
	float edge = 0.0;
	float prog = 0.0;
	float body_mask = 1.0;

	if (shape_mode == 0) {
		float r = length(UV - vec2(0.5)) * 2.0;
		if (r > 1.0) {
			discard;
		}
		edge = smoothstep(0.88, 0.97, r);
		prog = 1.0 - smoothstep(max(0.02, fill_frac - 0.04), fill_frac + 0.01, r);
		body_mask = smoothstep(1.0, 0.96, r);
	} else if (shape_mode == 1) {
		float r = UV.y;
		float side_d = min(UV.x, 1.0 - UV.x);
		float arc_edge = smoothstep(0.91, 0.985, r);
		float side_edge = (1.0 - smoothstep(0.015, 0.055, side_d)) * smoothstep(0.04, 0.12, r);
		edge = clamp(max(arc_edge, side_edge), 0.0, 1.0);
		prog = 1.0 - smoothstep(max(0.02, fill_frac - 0.04), fill_frac + 0.01, r);
		body_mask = smoothstep(0.0, 0.04, r);
	} else {
		float bx = min(UV.x, 1.0 - UV.x);
		float by = min(UV.y, 1.0 - UV.y);
		edge = 1.0 - smoothstep(0.03, 0.08, min(bx, by));
		prog = 1.0 - smoothstep(max(0.02, fill_frac - 0.04), fill_frac + 0.01, UV.y);
	}

	float alpha = (0.18 + prog * 0.28 + edge * 0.52) * base_color.a * body_mask;
	vec3 col = mix(base_color.rgb, border_color.rgb, clamp(edge + prog * 0.25, 0.0, 1.0));
	ALBEDO = col;
	ALPHA = clamp(alpha, 0.0, 0.92);
}
