shader_type spatial;
render_mode cull_back, diffuse_lambert, specular_schlick_ggx;

uniform sampler2D foam_tex : source_color, filter_linear_mipmap, repeat_enable;
uniform vec3 deep_color : source_color = vec3(0.24, 0.42, 0.46);
uniform vec3 shallow_color : source_color = vec3(0.32, 0.52, 0.54);

void fragment() {
	vec2 uv1 = UV * 6.0 + vec2(TIME * 0.035, TIME * 0.02);
	vec2 uv2 = UV * 9.0 - vec2(TIME * 0.025, -TIME * 0.03);
	float f1 = texture(foam_tex, uv1).r;
	float f2 = texture(foam_tex, uv2).r;
	float ripple = clamp((f1 + f2) * 0.5, 0.0, 1.0);
	ALBEDO = mix(deep_color, shallow_color, ripple * 0.65) + vec3(0.12) * smoothstep(0.72, 0.92, ripple);
	ROUGHNESS = 0.28;
	METALLIC = 0.05;
}
