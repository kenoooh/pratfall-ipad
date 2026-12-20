using Godot;

[GlobalClass]
public partial class BiomeGenerationConfig : Resource
{
	[Export(PropertyHint.None, "")]
	public BiomeDepthMapping[] BiomeConfigDepths;

	[Export(PropertyHint.None, "")]
	public float BottomDepth;

	[Export(PropertyHint.None, "")]
	public float DepthOffset;
}
