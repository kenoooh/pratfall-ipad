using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class ButtonPrompBarController : Node
{
	public static ButtonPrompBarController Instance;

	[Export(PropertyHint.None, "")]
	public BoxContainer BoxContainer;

	[Export(PropertyHint.None, "")]
	public PackedScene ButtonPromptScene;

	private readonly Dictionary<string, List<Control>> _buttonPrompts = new Dictionary<string, List<Control>>();

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public void ClearButtonPrompts(string context)
	{
		if (!_buttonPrompts.TryGetValue(context, out var list) || list == null || list.Count == 0)
		{
			return;
		}
		foreach (Control buttonPrompt in list)
		{
			if (buttonPrompt.IsValid())
			{
				buttonPrompt.QueueFree();
			}
		}
		list.Clear();
	}

	public void AddButtonPrompt(ButtonPromptOptions options, string context)
	{
		HBoxContainer box = new HBoxContainer();
		Control spacer = new Control();
		spacer.SizeFlagsHorizontal |= Control.SizeFlags.Expand;
		box.AddChild(spacer, forceReadableName: false, InternalMode.Disabled);
		ButtonPromptControl control = (ButtonPromptControl)ButtonPromptScene.Instantiate(PackedScene.GenEditState.Disabled);
		box.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		control.GrowHorizontal = Control.GrowDirection.End;
		control.UpdateWithActionName(options.ActionName, options.GetDescription(), options.ShowEvenWithoutButton);
		if (_buttonPrompts.TryGetValue(context, out var list))
		{
			list.Add(box);
		}
		else
		{
			_buttonPrompts.Add(context, new List<Control> { box });
		}
		BoxContainer.AddChild(box, forceReadableName: false, InternalMode.Disabled);
	}
}
