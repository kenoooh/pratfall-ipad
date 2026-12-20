// NOTE: Shader automatically converted from Godot Engine 4.6.1.stable.mono's StandardMaterial3D.

shader_type spatial;
render_mode blend_add, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;

uniform float hit_flash_mix : hint_range(0.0, 1.0, 0.01);
uniform vec3 hit_flash_color: source_color;

void fragment() {
	vec2 base_uv = UV;

	vec3 emissionColor = hit_flash_color;
	
	ALBEDO = vec3(0,0,0);
	EMISSION = emissionColor * hit_flash_mix;
	SPECULAR = 0.0;
}
