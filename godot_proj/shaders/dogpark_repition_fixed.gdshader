shader_type spatial;
render_mode blend_mix, depth_draw_opaque, depth_test_default, cull_back, diffuse_lambert, specular_schlick_ggx;

uniform sampler2D tex_frg_2;
uniform sampler2D tex_frg_8;
uniform sampler2D tex_frg_11;



void fragment() {
// Input:3
	vec2 n_out3p0 = UV;


// FloatConstant:5
	float n_out5p0 = 8.000000;


// UVFunc:4
	vec2 n_in4p2 = vec2(0.00000, 0.00000);
	vec2 n_out4p0 = (n_out3p0 - n_in4p2) * vec2(n_out5p0) + n_in4p2;


// Texture2D:2
	vec4 n_out2p0 = texture(tex_frg_2, n_out4p0);


// Input:6
	vec2 n_out6p0 = UV;


// FloatConstant:9
	float n_out9p0 = 3.000000;


// UVFunc:7
	vec2 n_in7p2 = vec2(0.00000, 0.00000);
	vec2 n_out7p0 = (n_out6p0 - n_in7p2) * vec2(n_out9p0) + n_in7p2;


// Texture2D:8
	vec4 n_out8p0 = texture(tex_frg_8, n_out7p0);


// Texture2D:11
	vec4 n_out11p0 = texture(tex_frg_11, UV);


// Mix:10
	vec3 n_out10p0 = mix(vec3(n_out2p0.xyz), vec3(n_out8p0.xyz), vec3(n_out11p0.xyz));


	vec3 n_out12p0;
// ColorFunc:12
	{
		vec3 c = n_out10p0;
		n_out12p0 = mix(pow((c.rgb + vec3(0.055)) * (1.0 / (1.0 + 0.055)), vec3(2.4)), c.rgb * (1.0 / 12.92), lessThan(c.rgb, vec3(0.04045)));
	}


// Output:0
	ALBEDO = n_out12p0;


}
