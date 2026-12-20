using Godot;
using Godot.Collections;

[GlobalClass]
public partial class TouchControlsConfig : Resource
{
	[Export(PropertyHint.None, "")]
	public Dictionary<TouchControlId, TouchControlsConfigItem> Items;
}
