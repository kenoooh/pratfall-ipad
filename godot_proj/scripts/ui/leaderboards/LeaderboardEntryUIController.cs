using System;
using Godot;

[GlobalClass]
public partial class LeaderboardEntryUIController : HBoxContainer
{
	[Export(PropertyHint.None, "")]
	public Label RankLabel;

	[Export(PropertyHint.None, "")]
	public TextureRect PlatformIcon;

	[Export(PropertyHint.None, "")]
	public Label NameLabel;

	[Export(PropertyHint.None, "")]
	public Label GroupSizeLabel;

	[Export(PropertyHint.None, "")]
	public Label TimeLabel;

	[Export(PropertyHint.None, "")]
	public Button OpenProfileButton;

	[Export(PropertyHint.None, "")]
	public Color LocalPlayerColor = new Color(0.2f, 0.8f, 0.2f);

	[Export(PropertyHint.None, "")]
	public Color OtherPlayerColor = Colors.White;

	private const string TimeFormatter = "hh\\:mm\\:ss\\.fff";

	private const string DefaultGroupSize = "1";

	private GamePlatformUser _user;

	public void SetData(GamePlatformUser user, bool isLocalPlayer, int rank, int groupSize, int time)
	{
		_user = user;
		string displayTime = TimeSpan.FromMilliseconds(time).ToString("hh\\:mm\\:ss\\.fff");
		RankLabel.Text = rank.ToString();
		NameLabel.Text = _user.Name;
		GroupSizeLabel.Text = ((groupSize == 1) ? "1" : groupSize.ToString());
		TimeLabel.Text = displayTime;
		PlatformIcon.Texture = PlatformIconManager.Instance.GetIconForPlatform(Game.Platform.GetPlatform());
		if (isLocalPlayer)
		{
			RankLabel.Modulate = LocalPlayerColor;
			NameLabel.Modulate = LocalPlayerColor;
			GroupSizeLabel.Modulate = LocalPlayerColor;
			TimeLabel.Modulate = LocalPlayerColor;
		}
		else
		{
			RankLabel.Modulate = OtherPlayerColor;
			NameLabel.Modulate = OtherPlayerColor;
			GroupSizeLabel.Modulate = OtherPlayerColor;
			TimeLabel.Modulate = OtherPlayerColor;
		}
		bool isProfileAllowed = GamePlatformUser.IsXboxPlatform(Game.Platform.GetPlatform());
		OpenProfileButton.Visible = isProfileAllowed && Game.Platform.IsSupportingUserOverlay() && _user.IsValid() && _user.IsSamePlatform();
	}

	private void OnOpenProfileButtonPressed()
	{
		Game.Platform.ShowUserOverlay(_user);
	}
}
