using Godot;

[Tool]
[GlobalClass]
public partial class LocalizedString : Resource
{
	[Export(PropertyHint.None, "")]
	public StringName Value;

	[Export(PropertyHint.MultilineText, "")]
	public string MultilineValue;

	public StringName GetLocalizedValue()
	{
		if (MultilineValue.IsNotNullOrEmpty())
		{
			return Tr(MultilineValue);
		}
		return Tr(Value);
	}
}
