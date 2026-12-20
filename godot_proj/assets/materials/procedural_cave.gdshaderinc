// Cave terrain shader (procedural_cave.tres, procedural_cave_switch2.gdshader).
// CAVE_LITE (Switch 2): roughness and noise from the dominant projection only, emission only for emissive materials.
// Originally converted from Godot Engine 4.4.1.stable.mono's StandardMaterial3D.

render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;

uniform sampler2D texture_ambient_occlusion : hint_default_white, filter_linear_mipmap, repeat_enable;
uniform vec4 ao_texture_channel;
uniform float ao_light_affect : hint_range(0.0, 1.0, 0.01);

uniform sampler2D meta;

// Player fill light (Player.cs), an omni light without a light node. Color: linear * energy,
// params.x = range (0 = off), params.y = attenuation.
global uniform vec3 player_fill_light_position;
global uniform vec3 player_fill_light_color;
global uniform vec2 player_fill_light_params;

group_uniforms x_plane;
uniform sampler2DArray x_albedo: source_color;
uniform sampler2DArray x_albedo_wall: source_color;
uniform sampler2DArray x_emission: source_color;
uniform sampler2DArray x_normal_map: hint_normal;
uniform sampler2DArray x_roughness: hint_roughness_r;
uniform sampler2D noise;

varying flat int materialId;
varying vec3 v_bary;
varying vec3 v_ids_enc;
varying vec4 color_mask;

vec3 triplanar_map(vec3 x, vec3 y, vec3 z, vec3 n) {
	n = abs(n*n*n*n*n);
    return (x*n.x + y*n.y + z*n.z)/(n.x+n.y+n.z);
}

vec3 triplanar_tritexture(int textureId, int matId, sampler2DArray x_texture, sampler2DArray y_texture, sampler2DArray z_texture, vec3 d, vec3 n, float scale) {
    vec3 colx = texture(x_texture, vec3(d.zy * scale, float(textureId))).xyz;
	vec3 coly = texture(y_texture, vec3(d.xz * scale, float(textureId))).xyz;
	vec3 colz = texture(z_texture, vec3(d.xy * scale, float(textureId))).xyz;
    return triplanar_map(colx, coly, colz, n);
}

vec3 noise_tritexture(vec3 d, vec3 n, float scale) {
    vec3 colx = texture(noise, vec2(d.zy * scale)).xyz;
    vec3 coly = texture(noise, vec2(d.xz * scale)).xyz;
    vec3 colz = texture(noise, vec2(d.xy * scale)).xyz;
    return triplanar_map(colx, coly, colz, n);
}

#ifdef CAVE_LITE
// The projection the triplanar blend weights most: one sample instead of three
vec2 dominant_uv(vec3 d, vec3 n) {
	vec3 a = abs(n);
	if (a.x >= a.y && a.x >= a.z) {
		return d.zy;
	}
	return a.y >= a.z ? d.xz : d.xy;
}
#endif

void vertex()
{
	//materialId = int(round(COLOR.r * 255.0));
	v_bary = CUSTOM0.rgb;
	v_ids_enc = CUSTOM1.rgb;
	color_mask = COLOR;
}

void fragment() {
	vec2 base_uv = UV;

	float wa = v_bary.x;
    float wb = v_bary.y;
    float wc = v_bary.z;

    // tiny epsilon to avoid div-by-zero
    const float EPS = 1e-6;

    // recover ids (0..255 range)
    float ida = (wa > EPS) ? (v_ids_enc.r / wa) * 255.0 : -1.0;
    float idb = (wb > EPS) ? (v_ids_enc.g / wb) * 255.0 : -1.0;
    float idc = (wc > EPS) ? (v_ids_enc.b / wc) * 255.0 : -1.0;

    if (wa >= wb && wa >= wc) {
        materialId = int(round(ida));
    } else if (wb >= wa && wb >= wc) {
        materialId = int(round(idb));
    } else {
        materialId = int(round(idc));
    }

	int textureId = materialId;

	vec3 world_vertex = (INV_VIEW_MATRIX * vec4(VERTEX, 1.)).xyz;
	vec3 world_normal = (INV_VIEW_MATRIX * vec4(NORMAL, 0.)).xyz;

	BINORMAL = triplanar_map(
		normalize((VIEW_MATRIX * vec4(0.,-1.,0.,0)).xyz),
		normalize((VIEW_MATRIX * vec4(0.,0.,1.,0)).xyz),
		normalize((VIEW_MATRIX * vec4(0,-1.,0.,0)).xyz),
		world_normal
	);

	TANGENT = triplanar_map(
		normalize((VIEW_MATRIX * vec4(0.,1.,0.,-1.)).xyz),
		normalize((VIEW_MATRIX * vec4(1.,0.,0.,1.)).xyz),
		normalize((VIEW_MATRIX * vec4(0,0.,1.,-1.)).xyz),
		world_normal
	);

	vec4 meta0 = texelFetch(meta, ivec2(0, materialId), 0);
	vec4 meta1 = texelFetch(meta, ivec2(1, materialId), 0);
	vec4 meta2 = texelFetch(meta, ivec2(2, materialId), 0);
	vec4 meta3 = texelFetch(meta, ivec2(3, materialId), 0);
	vec4 meta4 = texelFetch(meta, ivec2(4, materialId), 0);
	vec4 meta5 = texelFetch(meta, ivec2(5, materialId), 0);
	vec4 meta6 = texelFetch(meta, ivec2(6, materialId), 0);

	vec4 albedo = meta0;
	vec4 emission = meta1;
	vec4 backlight = meta2;
	float albedo_scale = meta3.x;
	float emission_scale = meta3.y;
	float normal_depth = meta3.z;
	float normal_scale = meta3.w;
	float roughness_scale = meta4.x;
	vec4 noiseScale = meta5.xyzw;
	vec3 noiseColor = meta6.rgb;

	NORMAL_MAP = triplanar_tritexture(textureId, materialId, x_normal_map, x_normal_map, x_normal_map, world_vertex, world_normal, normal_scale);
	NORMAL_MAP_DEPTH = normal_depth;
	ALBEDO = albedo.rgb * triplanar_tritexture(textureId, materialId, x_albedo_wall, x_albedo, x_albedo_wall, world_vertex, world_normal, albedo_scale);

#ifdef CAVE_LITE
	vec3 noiseValue = texture(noise, dominant_uv(world_vertex, world_normal) * noiseScale.x).xyz;
#else
	vec3 noiseValue = noise_tritexture(world_vertex, world_normal, noiseScale.x);
#endif
	noiseValue = -1.0f + (noiseValue - 0.0f) * (1.0f - -1.0f) / (1.0f - 0.0f);
	noiseColor *= noiseValue.x * noiseScale.w;
	ALBEDO += noiseColor;

#ifdef CAVE_LITE
	ROUGHNESS = texture(x_roughness, vec3(dominant_uv(world_vertex, world_normal) * roughness_scale, float(textureId))).r;

	// Only crystals, lava and similar glow, the other materials have a black emission color
	if (any(greaterThan(emission.rgb, vec3(0.0)))) {
		EMISSION = emission.rgb * triplanar_tritexture(textureId, materialId, x_emission, x_emission, x_emission, world_vertex, world_normal, emission_scale);
	}
#else
	ROUGHNESS = triplanar_tritexture(textureId, materialId, x_roughness, x_roughness, x_roughness, world_vertex, world_normal, roughness_scale).r;

	EMISSION = emission.rgb * triplanar_tritexture(textureId, materialId, x_emission, x_emission, x_emission, world_vertex, world_normal, emission_scale);
#endif

	//float metallic_tex = dot(texture(texture_metallic, base_uv), metallic_texture_channel);
	//METALLIC = metallic_tex * metallic;

	//SPECULAR = (1.0 - triplanar_tritexture(textureId, materialId, x_specular, x_specular, x_specular, world_vertex, world_normal).r) * 0.5;
	// Ambient Occlusion: Enabled
	float ao = dot(texture(texture_ambient_occlusion, base_uv), ao_texture_channel);
	AO = ao;
	AO_LIGHT_AFFECT = ao_light_affect;

	// Player fill light: diffuse only, Godot's omni falloff
	if (player_fill_light_params.x > 0.0) {
		vec3 to_light = player_fill_light_position - world_vertex;
		float dist = max(length(to_light), 0.0001);
		float nd = dist / player_fill_light_params.x;
		nd *= nd;
		nd *= nd;
		nd = max(1.0 - nd, 0.0);
		float atten = nd * nd * pow(dist, -player_fill_light_params.y);
		float n_dot_l = max(dot(normalize(world_normal), to_light / dist), 0.0);
		EMISSION += ALBEDO * player_fill_light_color * (n_dot_l * atten * mix(1.0, ao, ao_light_affect));
	}

	// Backlight: Enabled
	BACKLIGHT = backlight.rgb;
}
