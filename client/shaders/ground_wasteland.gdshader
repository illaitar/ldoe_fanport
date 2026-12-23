shader_type spatial;
render_mode cull_back, diffuse_lambert, specular_schlick_ggx;

uniform sampler2D grass_tex : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D dirt_tex : source_color, filter_linear_mipmap, repeat_enable;
uniform float tile_scale = 0.22;
uniform vec3 grass_tint : source_color = vec3(0.78, 0.82, 0.66);
uniform vec3 dirt_tint : source_color = vec3(0.72, 0.68, 0.58);

varying vec3 v_wpos;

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

void vertex() {
	v_wpos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	vec2 uv = v_wpos.xz * tile_scale;
	vec2 uv_rot = vec2(uv.x * 0.866 - uv.y * 0.5, uv.x * 0.5 + uv.y * 0.866) * 0.63;
	float m = vnoise(v_wpos.xz * 0.14) * 0.65 + vnoise(v_wpos.xz * 0.42) * 0.35;
	vec3 g = mix(texture(grass_tex, uv).rgb, texture(grass_tex, uv_rot).rgb, 0.35) * grass_tint;
	vec3 d = mix(texture(dirt_tex, uv * 1.15).rgb, texture(dirt_tex, uv_rot * 0.9).rgb, 0.35) * dirt_tint;
	float blend = smoothstep(0.32, 0.68, m);
	vec3 col = mix(g, d, blend);
	// Micro relief shading
	float micro = vnoise(v_wpos.xz * 2.4) * 0.10 - 0.05;
	ALBEDO = clamp(col + micro, vec3(0.0), vec3(1.0));
	ROUGHNESS = mix(0.88, 0.96, blend);
	METALLIC = 0.0;
}
