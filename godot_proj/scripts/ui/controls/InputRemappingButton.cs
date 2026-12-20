using Godot;

[GlobalClass]
public partial class InputRemappingButton : Button
{
	[Export(PropertyHint.None, "")]
	public InputRemappingControl ParentControl;

	public void ApplyDefaultValue()
	{
		if (ParentControl.IsValid())
		{
			ParentControl.ApplyDefaultValue();
		}
	}
}
