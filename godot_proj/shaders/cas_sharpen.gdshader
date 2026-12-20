shader_type canvas_item;
render_mode unshaded;

// Lightweight AMD FidelityFX Contrast Adaptive Sharpening (CAS) approximation
// tuned for Apple Silicon tile-based GPUs (Mobile/Metal renderer fallback).

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_linear;
uniform float sharpness : hint_range(0.0, 1.0) = 0.45;

void fragment() {
	vec2 texel = SCREEN_PIXEL_SIZE;
	vec3 c = texture(screen_texture, SCREEN_UV).rgb;
	vec3 n = texture(screen_texture, SCREEN_UV + vec2(0.0, -texel.y)).rgb;
	vec3 s = texture(screen_texture, SCREEN_UV + vec2(0.0, texel.y)).rgb;
	vec3 w = texture(screen_texture, SCREEN_UV + vec2(-texel.x, 0.0)).rgb;
	vec3 e = texture(screen_texture, SCREEN_UV + vec2(texel.x, 0.0)).rgb;

	vec3 mn = min(c, min(min(n, s), min(w, e)));
	vec3 mx = max(c, max(max(n, s), max(w, e)));

	vec3 amp = clamp(min(mn, 1.0 - mx) / max(mx, vec3(0.0001)), 0.0, 1.0);
	amp = sqrt(amp);

	float peak = -1.0 / mix(8.0, 5.0, sharpness);
	vec3 weight = amp * peak;
	vec3 rcp = 1.0 / (1.0 + 4.0 * weight);

	vec3 result = clamp((c + (n + s + w + e) * weight) * rcp, 0.0, 1.0);
	COLOR = vec4(result, 1.0);
}
