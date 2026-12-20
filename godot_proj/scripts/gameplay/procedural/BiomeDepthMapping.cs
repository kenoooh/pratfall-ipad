using Godot;

[GlobalClass]
public partial class BiomeDepthMapping : Resource
{
	[Export(PropertyHint.None, "")]
	public int Depth;

	[Export(PropertyHint.None, "")]
	public BiomeConfig Biome;

	[Export(PropertyHint.None, "")]
	public bool IsMarkedAsBiome = true;

	[Export(PropertyHint.None, "")]
	public bool ScaleWithCustomGame = true;

	[Export(PropertyHint.None, "")]
	public bool CountInTotalDepth = true;

	[Export(PropertyHint.None, "")]
	public bool DisableInInfiniteMode;

	public int MinWorldDepth;

	public int MaxWorldDepth;

	public int ModifiedDepth;
}
