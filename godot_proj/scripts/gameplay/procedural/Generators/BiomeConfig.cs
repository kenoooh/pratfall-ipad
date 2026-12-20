using Godot;

[GlobalClass]
public partial class BiomeConfig : Resource
{
	[Export(PropertyHint.None, "")]
	public string Name;

	[Export(PropertyHint.None, "")]
	public ProceduralGenerator[] Generators;

	[Export(PropertyHint.None, "")]
	public NoiseGraphResource NoiseGraph;

	[Export(PropertyHint.None, "")]
	public Environment Environment;

	[Export(PropertyHint.None, "")]
	public Texture2D BackgroundTexture;

	[Export(PropertyHint.None, "")]
	public Color BackgroundTextureColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Color FlareLightColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Color AmbientLight = Colors.Black;

	[Export(PropertyHint.None, "")]
	public PackedScene AmbientParticlesScene;

	[Export(PropertyHint.None, "")]
	public MaterialConfig DefaultBiomeMaterial;

	[Export(PropertyHint.None, "")]
	public bool AllowWormSpawn = true;

	[Export(PropertyHint.None, "")]
	public MusicType MusicType;

	public NoiseNodeResource CachedNode;

	public BiomeGeneratorEntry[] CachedGenerators;
}
