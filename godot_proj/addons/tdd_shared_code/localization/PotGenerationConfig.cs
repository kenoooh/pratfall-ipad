using Godot;

[Tool]
[GlobalClass]
public partial class PotGenerationConfig : Resource
{
	[Export(PropertyHint.None, "")]
	public bool FindLocalizedStrings = true;

	[Export(PropertyHint.None, "")]
	public bool FindLocalizationScripting = true;
}
