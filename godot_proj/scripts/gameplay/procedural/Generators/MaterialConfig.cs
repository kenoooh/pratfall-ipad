using Godot;

[GlobalClass]
public partial class MaterialConfig : Resource
{
	[Export(PropertyHint.None, "")]
	public byte MaterialId;

	[Export(PropertyHint.None, "")]
	public LocalizedString Name;

	[Export(PropertyHint.None, "")]
	public Texture2D Icon;

	[Export(PropertyHint.None, "")]
	public float Friction = 1f;

	[Export(PropertyHint.None, "")]
	public float MovementMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public float Bounce;

	[Export(PropertyHint.None, "")]
	public ushort Damage;

	[Export(PropertyHint.None, "")]
	public bool DestructibleByPickaxe = true;

	[Export(PropertyHint.None, "")]
	public int HitsNeededToBreak = 1;

	[Export(PropertyHint.None, "")]
	public float DiggableRadiusMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public bool CanBeReplacedWithOtherMaterial = true;

	[Export(PropertyHint.None, "")]
	public AudioClip HitClip;

	[Export(PropertyHint.None, "")]
	public Color DebugColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public bool FallDamage = true;

	[Export(PropertyHint.None, "")]
	public bool SpawnChunkOnBreaking;

	[Export(PropertyHint.None, "")]
	public int SpawnChunkChance = 100;

	[Export(PropertyHint.None, "")]
	public PackedScene MaterialChunkScene;

	[Export(PropertyHint.None, "")]
	public PackedScene ExtractorChunkScene;

	[Export(PropertyHint.None, "")]
	public bool SpawnGoldOnDestruction;

	[Export(PropertyHint.None, "")]
	public AudioClip LandingSound;

	[Export(PropertyHint.None, "")]
	public AudioClip PlayerGroundHitClip;

	[Export(PropertyHint.None, "")]
	public AudioClip PlayerFootStepSoundClip;

	[Export(PropertyHint.None, "")]
	public PackedScene FootStepDecalScene;

	[Export(PropertyHint.None, "")]
	public PackedScene SlidingEffectScene;

	[Export(PropertyHint.None, "")]
	public Color ParticleColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Texture2D AlbedoTexture;

	[Export(PropertyHint.None, "")]
	public Texture2D AlbedoWallTexture;

	[Export(PropertyHint.None, "")]
	public Color AlbedoColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public float AlbedoScale = 1f;

	[Export(PropertyHint.None, "")]
	public Color EmissionColor = Colors.Black;

	[Export(PropertyHint.None, "")]
	public Texture2D EmissionTexture;

	[Export(PropertyHint.None, "")]
	public float EmissionScale = 1f;

	[Export(PropertyHint.None, "")]
	public Texture2D NormalTexture;

	[Export(PropertyHint.None, "")]
	public float NormalDepth = 1f;

	[Export(PropertyHint.None, "")]
	public float NormalScale = 1f;

	[Export(PropertyHint.None, "")]
	public Texture2D RoughnessTexture;

	[Export(PropertyHint.None, "")]
	public float RoughnessScale = 1f;

	[Export(PropertyHint.None, "")]
	public Color BacklightColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Vector4 NoiseScale = new Vector4(1f, 1f, 1f, 0f);

	[Export(PropertyHint.None, "")]
	public Color NoiseColor = Colors.White;
}
