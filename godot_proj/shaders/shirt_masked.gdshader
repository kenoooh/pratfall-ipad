shader_type spatial;

uniform sampler2D tex_albedo;
uniform vec4 color: source_color;
uniform sampler2D tex_mask;
uniform sampler2D tex_picture;
uniform sampler2D tex_normal;
uniform bool has_normal;
uniform vec4 backlight: source_color;

void fragment()
{
	float mask = texture(tex_mask, UV).r;
	vec4 c = texture(tex_albedo, UV) * color * (1.0 - mask) + mask * texture(tex_picture, UV);
	ALBEDO = c.rgb;
	BACKLIGHT = backlight.rgb;
	if (has_normal)
	{
		NORMAL = texture(tex_normal, UV).rgb;
	}
}