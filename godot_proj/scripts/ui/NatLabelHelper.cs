using Godot;

public static class NatLabelHelper
{
	private static readonly StringName ValueLabelName = new StringName("NatValueLabel");

	private static readonly StringName ValueThemeType = new StringName("label_list_value");

	private static readonly StringName FontColorName = new StringName("font_color");

	private static readonly Color OpenColor = new Color(0.45f, 0.88f, 0.48f);

	private static readonly Color ModerateColor = new Color(1f, 0.74f, 0.28f);

	private static readonly Color StrictColor = new Color(1f, 0.42f, 0.37f);

	public static void Show(Label natLabel, NetworkNatType natType)
	{
		if (natLabel.IsValid())
		{
			natLabel.Text = "NAT:";
			Label valueLabel = natLabel.GetParent().GetNodeOrNull<Label>(new NodePath(ValueLabelName));
			if (!valueLabel.IsValid())
			{
				valueLabel = (Label)natLabel.Duplicate();
				valueLabel.Name = ValueLabelName;
				valueLabel.ThemeTypeVariation = ValueThemeType;
				natLabel.AddSibling(valueLabel);
			}
			valueLabel.Text = natType.ToString();
			valueLabel.AddThemeColorOverride(FontColorName, GetColor(natType));
		}
	}

	private static Color GetColor(NetworkNatType natType)
	{
		return natType switch
		{
			NetworkNatType.Open => OpenColor, 
			NetworkNatType.Moderate => ModerateColor, 
			_ => StrictColor, 
		};
	}
}
