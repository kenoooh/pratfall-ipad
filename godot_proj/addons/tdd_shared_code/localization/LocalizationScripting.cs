using Godot;
using Godot.Collections;

[Tool]
[GlobalClass]
public abstract partial class LocalizationScripting : Resource
{
	[Export(PropertyHint.None, "")]
	public bool IsEnabled = true;

	public abstract Array<string[]> GetLocalizedValues();
}
