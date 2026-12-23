shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;

uniform sampler2D main_tex : source_color, filter_linear_mipmap, repeat_disable;
uniform sampler2D alpha_tex : filter_linear_mipmap, repeat_disable;
uniform bool has_alpha_tex = false;
uniform bool use_luma_alpha = false;
uniform bool procedural_puff = false;
uniform vec4 tint_color : source_color = vec4(1.0);
uniform float fade = 1.0;

void vertex() {
	MODELVIEW_MATRIX = VIEW_MATRIX * mat4(
		vec4(normalize(cross(vec3(0.0, 1.0, 0.0), INV_VIEW_MATRIX[2].xyz)), 0.0) * length(MODEL_MATRIX[0].xyz),
		vec4(normalize(INV_VIEW_MATRIX[1].xyz), 0.0) * length(MODEL_MATRIX[1].xyz),
		vec4(normalize(INV_VIEW_MATRIX[2].xyz), 0.0) * length(MODEL_MATRIX[2].xyz),
		MODEL_MATRIX[3]
	);
}

void fragment() {
	vec2 d = UV - vec2(0.5);
	float dist = length(d);
	if (procedural_puff) {
		float core = smoothstep(0.48, 0.08, dist);
		float wisp = 0.85 + 0.15 * sin(UV.x * 18.0 + UV.y * 13.0) * cos(UV.y * 15.0 - UV.x * 11.0);
		ALBEDO = tint_color.rgb;
		ALPHA = clamp(core * core * wisp * tint_color.a * fade, 0.0, 1.0);
	} else {
		vec4 c = texture(main_tex, UV);
		float a = c.a;
		if (has_alpha_tex) {
			a = texture(alpha_tex, UV).r;
		} else if (use_luma_alpha) {
			float luma = max(c.r, max(c.g, c.b));
			a = smoothstep(0.08, 0.55, luma);
		}
		float radial = smoothstep(0.50, 0.22, dist);
		ALBEDO = c.rgb * tint_color.rgb;
		ALPHA = clamp(a * radial * tint_color.a * fade, 0.0, 1.0);
	}
}
