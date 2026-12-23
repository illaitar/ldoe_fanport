shader_type spatial;
render_mode cull_disabled, diffuse_lambert;

uniform sampler2D grass_tex : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D dirt_tex : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D paper_tex : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D grass_norm : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform float tex_scale = 0.095;
uniform float paper_strength = 0.28;

varying vec3 v_world_pos;

void vertex() {
	v_world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	vec2 wuv = v_world_pos.xz * tex_scale;
	vec3 g = texture(grass_tex, wuv).rgb;
	vec3 d = texture(dirt_tex, wuv * 0.85 + vec2(0.31, 0.17)).rgb;
	float n1 = sin(v_world_pos.x * 0.12 + v_world_pos.z * 0.07) * 0.5 + 0.5;
	float n2 = cos(v_world_pos.x * 0.06 - v_world_pos.z * 0.14) * 0.5 + 0.5;
	float n3 = sin(v_world_pos.x * 0.24 - v_world_pos.z * 0.19) * 0.5 + 0.5;
	float dirt_mix = smoothstep(0.46, 0.82, n1 * 0.45 + n2 * 0.35 + n3 * 0.20) * 0.56;
	vec3 base_col = mix(g * vec3(0.84, 0.90, 0.68), d * vec3(0.92, 0.84, 0.66), dirt_mix);

	vec3 paper = texture(paper_tex, v_world_pos.xz * 0.045).rgb;
	vec3 aged = mix(base_col, base_col * (0.76 + paper * 0.48), paper_strength);

	vec2 grid_uv = abs(fract(v_world_pos.xz * 0.10 - 0.5) - 0.5) / 0.10;
	float grid_d = min(grid_uv.x, grid_uv.y);
	float grid_line = (1.0 - smoothstep(0.02, 0.08, grid_d)) * 0.09;
	aged = mix(aged, vec3(0.20, 0.16, 0.11), grid_line);

	float r_edge = smoothstep(30.0, 66.0, length(v_world_pos.xz));
	aged = mix(aged, aged * vec3(0.72, 0.64, 0.50), r_edge * 0.45);

	ALBEDO = aged;
	NORMAL_MAP = texture(grass_norm, wuv * 1.1).rgb;
	NORMAL_MAP_DEPTH = 0.65;
	ROUGHNESS = 0.94;
	SPECULAR = 0.05;
}
