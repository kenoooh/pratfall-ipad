using Godot;

[GlobalClass]
public partial class ButtonPromptOptions : Resource
{
	public string Description;

	[Export(PropertyHint.None, "")]
	public LocalizedString LocalizedDescription;

	[Export(PropertyHint.None, "")]
	public string ActionName;

	[Export(PropertyHint.None, "")]
	public bool ShowEvenWithoutButton;

	public string GetDescription()
	{
		if (!Description.IsNullOrEmpty())
		{
			return Description;
		}
		if (LocalizedDescription.IsValid())
		{
			return LocalizedDescription.GetLocalizedValue();
		}
		return string.Empty;
	}
}
