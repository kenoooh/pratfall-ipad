using Godot;

[GlobalClass]
public partial class InputSourceButtonMapping : Resource
{
	[Export(PropertyHint.None, "")]
	public InputSourceButtonMappingEntry[] Entries;

	public InputSourceButtonMappingEntry GetForInputEvent(InputEvent inputEvent)
	{
		InputSourceButtonMappingEntry[] entries = Entries;
		foreach (InputSourceButtonMappingEntry inputSourceButtonMappingEntry in entries)
		{
			if (inputSourceButtonMappingEntry.InputEvent.IsEqualsToEvent(inputEvent))
			{
				return inputSourceButtonMappingEntry;
			}
		}
		return null;
	}

	public string GetForInputEventAsRichText(InputEvent inputEvent)
	{
		InputSourceButtonMappingEntry[] entries = Entries;
		foreach (InputSourceButtonMappingEntry inputSourceButtonMappingEntry in entries)
		{
			if (inputSourceButtonMappingEntry.InputEvent.IsEqualsToEvent(inputEvent))
			{
				return "[img]" + inputSourceButtonMappingEntry.Icon.ResourcePath + "[/img]";
			}
		}
		return string.Empty;
	}
}
