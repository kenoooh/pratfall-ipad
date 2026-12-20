using Godot;

[GlobalClass]
public partial class EmptyUIControl : UIControlBase
{
	public override void ApplyDefaultValue()
	{
		this.FindChildrenRecursive(delegate(UIControlBase control)
		{
			if (control.IsValid())
			{
				control.ApplyDefaultValue();
			}
		}, includeRoot: false);
	}
}
