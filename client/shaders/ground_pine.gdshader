shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;

uniform sampler2D tex_grass : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D tex_dirt : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D tex_stone : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D norm_grass : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D norm_dirt : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D norm_stone : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform float tile_scale = 0.34;
uniform float normal_strength = 1.85;

varying vec3 v_world_pos;

float hash21(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

float vnoise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	float a = hash21(i);
	float b = hash21(i + vec2(1.0, 0.0));
	float c = hash21(i + vec2(0.0, 1.0));
	float d = hash21(i + vec2(1.0, 1.0));
	return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
	float v = 0.0;
	v += 0.55 * vnoise(p);
	v += 0.30 * vnoise(p * 2.13 + vec2(7.3, 1.9));
	v += 0.15 * vnoise(p * 4.37 + vec2(-3.1, 5.7));
	return v;
}

void vertex() {
	v_world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	vec2 wuv = v_world_pos.xz * tile_scale;
	vec3 grass_col = texture(tex_grass, wuv).rgb * vec3(0.95, 0.90, 0.72);
	vec3 dirt_col = texture(tex_dirt, wuv * 0.85).rgb * vec3(1.18, 1.08, 0.92);
	vec3 stone_col = texture(tex_stone, wuv * 1.15).rgb * vec3(1.06, 1.00, 0.86);

	vec3 n_grass = texture(norm_grass, wuv).rgb;
	vec3 n_dirt = texture(norm_dirt, wuv * 0.85).rgb;
	vec3 n_stone = texture(norm_stone, wuv * 1.15).rgb;

	float n_dirt_f = fbm(v_world_pos.xz * 0.12 + vec2(4.2, -1.7));
	float dirt_mask = smoothstep(0.32, 0.68, n_dirt_f);

	float n_stone_f = fbm(v_world_pos.xz * 0.17 + vec2(-9.5, 6.4));
	float stone_mask = smoothstep(0.58, 0.76, n_stone_f) * 0.55;

	vec3 col = mix(grass_col, dirt_col, dirt_mask * 0.78);
	col = mix(col, stone_col, stone_mask);

	vec3 n_mix = mix(n_grass, n_dirt, dirt_mask * 0.78);
	n_mix = mix(n_mix, n_stone, stone_mask);

	float macro = 0.90 + 0.18 * vnoise(v_world_pos.xz * 0.08 + vec2(12.0, -5.0));
	ALBEDO = col * macro;
	NORMAL_MAP = n_mix;
	NORMAL_MAP_DEPTH = normal_strength;
	ROUGHNESS = mix(mix(0.94, 0.86, dirt_mask * 0.6), 0.70, stone_mask);
	SPECULAR = mix(0.12, 0.28, stone_mask);
}
