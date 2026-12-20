using System;
using Godot;

[GlobalClass]
public partial class TabBarButtonControl : MarginContainer
{
	[Export(PropertyHint.None, "")]
	public Button Button;

	[Export(PropertyHint.None, "")]
	public Color SelectedButtonColor = new Color(0.2f, 0.8f, 0.2f);

	public Action OnClick;

	private Color _buttonColor;

	public override void _Ready()
	{
		base._Ready();
		_buttonColor = Button.Modulate;
		Button.Pressed += delegate
		{
			OnClick?.Invoke();
		};
	}

	public void SetActive(bool isActive)
	{
		if (isActive)
		{
			Button.Modulate = SelectedButtonColor;
		}
		else
		{
			Button.Modulate = _buttonColor;
		}
	}
}
