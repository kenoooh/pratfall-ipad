shader_type spatial;
render_mode blend_mix,depth_draw_opaque,cull_disabled,diffuse_burley,specular_schlick_ggx,unshaded;

uniform vec4 fresnel_color : source_color = vec4(1.0, 0.0, 0.0, 1.0);
uniform float fresnel_sharpness : hint_range(0.0,1.0) = 0.02;
uniform float fresnel_size : hint_range(0.0,1.0) = 0.1;
uniform bool hard_edge = false;

void fragment() {

	float fresnel = 1.0;
	
	if(hard_edge)
	{
		fresnel = 1.0 - floor(dot(NORMAL, VIEW) + fresnel_size);
	}
	else
	{
		fresnel = 1.0 - pow(dot(NORMAL, VIEW) * fresnel_size * 20.0, fresnel_sharpness * 20.0);
	}
	
	ALBEDO = fresnel_color.rgb * COLOR.rgb;
	ALPHA = clamp(fresnel, 0.0, 1.0) * fresnel_color.a * COLOR.a;
}