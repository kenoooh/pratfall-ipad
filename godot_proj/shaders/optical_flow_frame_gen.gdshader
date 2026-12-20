shader_type canvas_item;
render_mode unshaded;

// Bidirectional gradient-based optical flow frame interpolation shader.
// Synthesizes intermediate frame (N - 0.5) between prev_frame (N - 1) and curr_frame (N)
// with occlusion/disocclusion confidence fallback to prevent ghosting artifacts.
// Rendered on a layer beneath HUD & TouchControls so UI stays crisp at native rate.

uniform sampler2D prev_frame : source_color, filter_linear, repeat_disable;
uniform sampler2D curr_frame : source_color, filter_linear, repeat_disable;
uniform vec2 texel_size = vec2(1.0 / 1920.0, 1.0 / 1080.0);
uniform float blend_factor : hint_range(0.0, 1.0) = 0.5;
uniform float flow_scale : hint_range(0.0, 4.0) = 1.25;
uniform float occlusion_threshold : hint_range(0.02, 0.6) = 0.18;

float luma(vec3 c) {
	return dot(c, vec3(0.299, 0.587, 0.114));
}

void fragment() {
	vec3 p = texture(prev_frame, UV).rgb;
	vec3 c = texture(curr_frame, UV).rgb;

	// Lucas-Kanade single-step gradient optical flow approximation.
	float l_curr = luma(c);
	float l_prev = luma(p);
	float dt = l_curr - l_prev;

	vec2 step_uv = texel_size * 2.0;
	float gx = (luma(texture(curr_frame, UV + vec2(step_uv.x, 0.0)).rgb)
	          - luma(texture(curr_frame, UV - vec2(step_uv.x, 0.0)).rgb)) * 0.5;
	float gy = (luma(texture(curr_frame, UV + vec2(0.0, step_uv.y)).rgb)
	          - luma(texture(curr_frame, UV - vec2(0.0, step_uv.y)).rgb)) * 0.5;

	float grad_sq = gx * gx + gy * gy + 0.0025;
	vec2 flow = vec2(gx, gy) * (dt / grad_sq);

	// Clamp displacement to limit warping artifacts on fast camera cuts.
	float max_disp = 18.0 * texel_size.x;
	float flow_len = length(flow * step_uv);
	vec2 mv = flow * step_uv * flow_scale;
	if (flow_len > max_disp && flow_len > 0.00001) {
		mv = normalize(mv) * max_disp;
	}

	vec2 uv_fwd = clamp(UV - mv * blend_factor, vec2(0.0), vec2(1.0));
	vec2 uv_bwd = clamp(UV + mv * (1.0 - blend_factor), vec2(0.0), vec2(1.0));

	vec3 sample_prev = texture(prev_frame, uv_fwd).rgb;
	vec3 sample_curr = texture(curr_frame, uv_bwd).rgb;

	// Occlusion / scene-cut detection: fall back smoothly to current frame if mismatch is high.
	float diff = abs(luma(sample_curr) - luma(sample_prev));
	float confidence = 1.0 - smoothstep(occlusion_threshold * 0.5, occlusion_threshold, diff);

	vec3 interp = mix(sample_prev, sample_curr, blend_factor);
	vec3 final_color = mix(c, interp, confidence);

	COLOR = vec4(final_color, 1.0);
}
