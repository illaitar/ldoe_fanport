shader_type spatial;
render_mode unshaded, cull_back, depth_test_disabled, depth_draw_never, blend_mix;

// Exact 1-to-1 LDoE URP Xray RenderPass equivalent for Godot 4.8 Reverse-Z Metal/Vulkan.
// Draws a crisp subtle silhouette whenever the survivor is occluded behind walls, roofs, or trees.
uniform sampler2D depth_tex : hint_depth_texture, filter_nearest;
uniform vec4 xray_color : source_color = vec4(0.16, 0.56, 0.60, 0.58);
uniform vec4 rim_color : source_color = vec4(0.32, 0.90, 0.88, 0.78);

void fragment() {
	float scene_depth = texture(depth_tex, SCREEN_UV).r;
	// Godot 4.3+ Reverse-Z: require real wall/tree occlusion (> ~1.1m closer), NEVER self-occluding swinging limbs/backpack!
	if (FRAGCOORD.z >= scene_depth - 0.0024) {
		discard;
	}
	float ndv = clamp(abs(dot(normalize(NORMAL), normalize(VIEW))), 0.0, 1.0);
	float rim = pow(1.0 - ndv, 2.2);
	vec4 col = mix(xray_color, rim_color, rim * 0.75);
	ALBEDO = col.rgb;
	ALPHA = col.a;
}
