using Godot;
using Godot.Collections;

[GlobalClass]
public partial class InputButtonMappingManager : Node
{
	public static InputButtonMappingManager Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Dictionary<InputSource, InputSourceButtonMapping> InputSourceButtonMappings = new Dictionary<InputSource, InputSourceButtonMapping>();

	public override void _Ready()
	{
		Instance = this;
	}
}
