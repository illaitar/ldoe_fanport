shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, blend_mix;

// Ground blood splatter decal using authentic APK BloodTexture_1..4 with organic edge fade (zero square corners!)
uniform sampler2D blood_tex : source_color, filter_linear_mipmap, repeat_disable;
uniform bool has_tex = true;
uniform vec4 tint_color : source_color = vec4(0.56, 0.03, 0.03, 0.88);
uniform float fade = 1.0;

void fragment() {
	vec2 d = UV - vec2(0.5);
	float dist = length(d);
	float radial = smoothstep(0.49, 0.24, dist);
	float alpha = 0.0;
	vec3 col = tint_color.rgb;
	if (has_tex) {
		vec4 t = texture(blood_tex, UV);
		float edge_fade = smoothstep(0.495, 0.36, max(abs(d.x), abs(d.y)));
		// Support both RGBA blood sprites (alpha channel) and RGB-only blood masks
		float mask = (t.a < 0.99) ? t.a : smoothstep(0.10, 0.55, max(t.r, max(t.g, t.b)));
		alpha = mask * edge_fade * tint_color.a * fade;
		col = mix(tint_color.rgb * 0.72, t.rgb * tint_color.rgb * 1.35, clamp(t.r * 1.4, 0.0, 1.0));
	} else {
		float ang = atan(d.y, d.x);
		float lobe = 0.36 + 0.08 * sin(ang * 5.0 + 1.1) + 0.05 * cos(ang * 9.0 - 0.7);
		float blot = smoothstep(lobe, lobe - 0.09, dist);
		alpha = blot * radial * tint_color.a * fade;
	}
	if (alpha < 0.02) {
		discard;
	}
	ALBEDO = col;
	ALPHA = clamp(alpha, 0.0, 0.92);
}
