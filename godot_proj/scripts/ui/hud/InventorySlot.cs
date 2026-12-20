using Godot;

[GlobalClass]
public partial class InventorySlot : VBoxContainer
{
	[Export(PropertyHint.None, "")]
	public MarginContainer Margin;

	[Export(PropertyHint.None, "")]
	public Panel Panel;

	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public Label Label;

	[Export(PropertyHint.None, "")]
	public Color HighlightColor;

	[Export(PropertyHint.None, "")]
	public Color NormalColor;

	[Export(PropertyHint.None, "")]
	public Color HighlightBorderColor;

	[Export(PropertyHint.None, "")]
	public Color NormalBorderColor;

	[Export(PropertyHint.None, "")]
	public bool HighlightIconColor;

	[Export(PropertyHint.None, "")]
	public float HighlightPanelSize;

	[Export(PropertyHint.None, "")]
	public float NormalPanelSize;

	private StyleBoxFlat _styleBox;

	private readonly TaskQueue _tasks = new TaskQueue();

	public override void _Ready()
	{
		base._Ready();
		StyleBox styleBox = Panel.GetThemeStylebox(Constants.PanelName);
		_styleBox = styleBox as StyleBoxFlat;
		_styleBox = (StyleBoxFlat)_styleBox.Duplicate();
		Panel.AddThemeStyleboxOverride(Constants.PanelName, _styleBox);
	}

	public void SetHighlight(bool highlight)
	{
		Margin.CustomMinimumSize = (highlight ? new Vector2(HighlightPanelSize, HighlightPanelSize) : new Vector2(NormalPanelSize, NormalPanelSize));
		_styleBox.BgColor = (highlight ? HighlightColor : NormalColor);
		_styleBox.BorderColor = (highlight ? HighlightBorderColor : NormalBorderColor);
		Label.Visible = highlight;
		if (HighlightIconColor)
		{
			Icon.SelfModulate = (highlight ? HighlightColor : NormalColor);
			if (highlight)
			{
				_tasks.Clear();
				_tasks.Add(CommonTasks.Scale(Icon, Vector2.One * 1f, Vector2.One * 1.2f, 0.20000000298023224));
				_tasks.Add(CommonTasks.Scale(Icon, Vector2.One * 1.2f, Vector2.One * 1f, 0.20000000298023224));
			}
		}
	}
}
