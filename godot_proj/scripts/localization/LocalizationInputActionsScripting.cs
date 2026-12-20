using Godot;
using Godot.Collections;

[Tool]
[GlobalClass]
public partial class LocalizationInputActionsScripting : LocalizationScripting
{
	private const string InputPrefix = "input/";

	public override Array<string[]> GetLocalizedValues()
	{
		return new Array<string[]>();
	}
}
