// Nameplate platform logo: no lighting, fog, transparency or environment darkening (brand guidelines)
shader_type spatial;
render_mode unshaded, fog_disabled, blend_mix, depth_draw_opaque, cull_disabled, shadows_disabled;

uniform sampler2D icon_texture : source_color, filter_linear_mipmap, repeat_disable;
uniform float brightness_compensation = 1.0;

void vertex() {
	MODELVIEW_MATRIX = VIEW_MATRIX * mat4(
			MAIN_CAM_INV_VIEW_MATRIX[0],
			MAIN_CAM_INV_VIEW_MATRIX[1],
			MAIN_CAM_INV_VIEW_MATRIX[2],
			MODEL_MATRIX[3]);
	MODELVIEW_MATRIX = MODELVIEW_MATRIX * mat4(
			vec4(length(MODEL_MATRIX[0].xyz), 0.0, 0.0, 0.0),
			vec4(0.0, length(MODEL_MATRIX[1].xyz), 0.0, 0.0),
			vec4(0.0, 0.0, length(MODEL_MATRIX[2].xyz), 0.0),
			vec4(0.0, 0.0, 0.0, 1.0));
	MODELVIEW_NORMAL_MATRIX = mat3(MODELVIEW_MATRIX);
}

void fragment() {
	vec4 color = texture(icon_texture, UV);
	ALBEDO = color.rgb * brightness_compensation;
	// Mipmaps fade the logo's alpha, keep it solid
	ALPHA = clamp(color.a * 2.0, 0.0, 1.0);
}
