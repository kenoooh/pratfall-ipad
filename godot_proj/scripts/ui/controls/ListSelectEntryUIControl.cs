using Godot;

[GlobalClass]
public partial class ListSelectEntryUIControl : ButtonUIControl
{
	[Export(PropertyHint.None, "")]
	public Control SelectedMarker;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Color UnfocusedFontColor = new Color(1f, 1f, 1f);

	private static readonly StringName FontColorName = new StringName("font_color");

	public int Index { get; private set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		base.FocusEntered += UpdateFontColor;
		base.FocusExited += UpdateFontColor;
		UpdateFontColor();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		base.FocusEntered -= UpdateFontColor;
		base.FocusExited -= UpdateFontColor;
	}

	public void Setup(int index, string text, bool isSelected)
	{
		Index = index;
		Title.Text = text;
		SelectedMarker.Visible = isSelected;
	}

	private void UpdateFontColor()
	{
		if (HasFocus())
		{
			Title.RemoveThemeColorOverride(FontColorName);
		}
		else
		{
			Title.AddThemeColorOverride(FontColorName, UnfocusedFontColor);
		}
	}
}
