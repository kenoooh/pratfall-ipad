shader_type spatial;

uniform sampler2D tex_albedo;
uniform float tex_albedo_scale = 1.0;

uniform sampler2D tex_normal;
uniform float tex_normal_scale = 1.0;

varying vec3 world_position;

vec3 triplanar_albedo(vec3 world_pos, vec3 normal, float scale, sampler2D tex) {
    // Absolute normal for blending weights
    vec3 blend = abs(normal);
    blend = normalize(max(blend, 0.00001)); // avoid div by zero
    blend /= (blend.x + blend.y + blend.z);

    // Scale coordinates
    vec3 scaled_pos = world_pos * scale;

    // Projection UVs
    vec2 uv_x = scaled_pos.yz; // X projection
    vec2 uv_y = scaled_pos.xz; // Y projection
    vec2 uv_z = scaled_pos.xy; // Z projection

    // Sample projections
    vec3 x_proj = texture(tex, uv_x).rgb;
    vec3 y_proj = texture(tex, uv_y).rgb;
    vec3 z_proj = texture(tex, uv_z).rgb;

    // Blend by weights
    return x_proj * blend.x + y_proj * blend.y + z_proj * blend.z;
}

void vertex()
{
    world_position = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
    int matId = int(COLOR.r * 255.0); // unpack material id

    // Compute world position in Godot 3.x
    vec3 world_pos = world_position;

    // Transform normal into world space
    vec3 world_normal = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);

    if (matId < 125) {
        ALBEDO = triplanar_albedo(world_pos, world_normal, tex_albedo_scale, tex_albedo);
    } else {
        ALBEDO = vec3(1.0, 0.0, 0.0);
        //EMISSION = vec3(0.01, 0.0, 0.0);
    }

	AO_LIGHT_AFFECT = 1.0;
}
