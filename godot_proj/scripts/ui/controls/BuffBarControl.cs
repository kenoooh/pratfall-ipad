using Godot;

[GlobalClass]
public partial class BuffBarControl : MarginContainer
{
	[Export(PropertyHint.None, "")]
	public TextureProgressBar TextureProgressBar;

	private PlayerBuffComponentBase _playerBuffComponent;

	private readonly RangeValueSetter _progress = new RangeValueSetter();

	public void SetPlayerBuffComponent(PlayerBuffComponentBase playerBuffComponent)
	{
		_playerBuffComponent = playerBuffComponent;
		if (playerBuffComponent.Icon.IsValid())
		{
			TextureProgressBar.TextureUnder = playerBuffComponent.Icon;
			TextureProgressBar.TextureProgress = playerBuffComponent.Icon;
			TextureProgressBar.SetTintUnder(new Color(playerBuffComponent.IconColor.R, playerBuffComponent.IconColor.G, playerBuffComponent.IconColor.B, 0.5f));
			TextureProgressBar.SetTintProgress(playerBuffComponent.IconColor);
		}
	}

	public void UpdateUI()
	{
		if (base.Visible = _playerBuffComponent.IsEnabled)
		{
			double value = (_playerBuffComponent.ShowCooldownInBuffBar ? (_playerBuffComponent.PercentageLeft * 100f) : 100f);
			_progress.Set(TextureProgressBar, value);
		}
	}
}
