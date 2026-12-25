shader_type spatial;
render_mode cull_back, depth_draw_opaque;

// Exact 1-to-1 port of Unity LDoE/GlobalMap/Ground & GroundOnTop (decompiled GLSL ES 3.00!)
global uniform vec3 ldoe_sun_dir;
global uniform vec3 ldoe_sun_color;
global uniform vec3 ldoe_fog_color;

uniform sampler2D main_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D tex2 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D tex3 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D tex4 : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D mask_tex : filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec4 main_st = vec4(0.15, 0.2, 0.0, 0.0);
uniform vec4 tex2_st = vec4(0.04, 0.04, -0.66, 0.0);
uniform vec4 tex3_st = vec4(0.3, 0.3, 0.36, 0.0);
uniform vec4 tex4_st = vec4(0.04, 0.04, 0.0, 0.0);
uniform vec4 mask_st = vec4(0.02, 0.02, 0.0, 0.0);
uniform bool has_tex3 = true;
uniform bool has_tex4 = true;
uniform bool is_ground_on_top = false;
uniform bool is_ground_over_water = false;

varying vec4 v_uv01;
varying vec4 v_uv23;
varying vec2 v_uvm;
varying vec3 v_sun_lit;
varying vec4 v_vcol;

vec3 srgb_to_linear(vec3 c) {
	vec3 lo = c / 12.92;
	vec3 hi = pow(max((c + 0.055) / 1.055, vec3(0.0)), vec3(2.4));
	return mix(lo, hi, step(vec3(0.04045), c));
}

void vertex() {
	vec3 wp = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	// Unity world X was negated in Godot -> negate wp.x back for identical world-space tiling!
	vec2 wxz = vec2(-wp.x, wp.z);
	v_uv01.xy = wxz * main_st.xy + main_st.zw;
	v_uv01.zw = wxz * tex2_st.xy + tex2_st.zw;
	v_uv23.xy = wxz * tex3_st.xy + tex3_st.zw;
	v_uv23.zw = wxz * tex4_st.xy + tex4_st.zw;
	v_uvm = wxz * mask_st.xy + mask_st.zw;
	vec3 wn = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	float ndl = max(dot(wn, normalize(ldoe_sun_dir)), 0.0);
	v_sun_lit = vec3(ndl) * ldoe_sun_color;
	v_vcol = COLOR;
}

void fragment() {
	float m = clamp(texture(mask_tex, v_uvm).r, 0.0, 1.0);
	vec3 c1 = texture(main_tex, v_uv01.xy).rgb;
	vec3 c2 = texture(tex2, v_uv01.zw).rgb;
	// Explored GlobalMap terrain uses crisp green grass (_Tex2) & sandy coast (_MainTex) with subtle organic noise variation
	// (_Tex3/_Tex4 are Unity's unexplored brown fog-of-war textures, so keep only a gentle 8% organic dirt breakup!)
	vec3 c3 = has_tex3 ? texture(tex3, v_uv23.xy).rgb : c1;
	vec3 c4 = has_tex4 ? texture(tex4, v_uv23.zw).rgb : c2;
	vec3 hi = mix(c2, c4, m * 0.10);
	vec3 lo = mix(c1, c3, m * 0.12);
	vec3 base = mix(lo, hi, v_vcol.a);
	ALBEDO = base;
	ROUGHNESS = 1.0;
	METALLIC = 0.0;
	if (is_ground_on_top) {
		float a = clamp(v_vcol.r * 1.4 - m * 0.35, 0.0, 1.0);
		if (a < 0.04) {
			discard;
		}
		ALPHA = a;
	} else if (is_ground_over_water) {
		float a = smoothstep(0.02, 0.30, v_vcol.a);
		if (a < 0.04) {
			discard;
		}
		ALPHA = a;
	}
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float sh = mix(0.42, 1.0, ATTENUATION);
		vec3 lit = v_sun_lit * sh + ldoe_fog_color;
		SPECULAR_LIGHT += srgb_to_linear(clamp(ALBEDO * lit, 0.0, 1.35));
	}
}
