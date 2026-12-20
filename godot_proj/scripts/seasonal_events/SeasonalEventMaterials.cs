using Godot;

[Tool]
[GlobalClass]
public partial class SeasonalEventMaterials : Resource
{
	[Export(PropertyHint.None, "")]
	public SeasonalEvent Event;

	[Export(PropertyHint.None, "")]
	public string[] RootPaths;

	[Export(PropertyHint.None, "")]
	public string[] MaterialPaths;
}
