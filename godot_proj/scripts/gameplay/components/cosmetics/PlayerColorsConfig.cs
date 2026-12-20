using Godot;

[GlobalClass]
public partial class PlayerColorsConfig : Resource
{
	[Export(PropertyHint.None, "")]
	public Color[] Colors { get; set; }

	public Color GetColor(int index)
	{
		return Colors[index % Colors.Length];
	}
}
