using System;
using Godot;

public partial class BlockedPlayerUIControl : ButtonUIControl
{
	[Export(PropertyHint.None, "")]
	public TextureRect PlatformIcon;

	public Action OnUnblocked;

	private string _playerId;

	public void LoadWithPlayer(LocalBlockListEntry playerEntry)
	{
		_playerId = playerEntry.PlayerId;
		Title.Text = playerEntry.PlayerName;
		PlatformIcon.Texture = PlatformIconManager.Instance.GetIconForPlatform(playerEntry.PlatformType);
	}

	public void ApplyResolvedName(string username)
	{
		if (this.IsValid() && Title.IsValid())
		{
			Title.Text = username;
		}
	}

	protected override void OnButtonPressedInternal()
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.UnblockTitleText,
			Message = Localization.UnblockPlayerText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogCancelText
		};
		DialogUIViewController.Instance.Show(options, delegate(bool response)
		{
			if (response)
			{
				LocalBlockListManager.UnblockPlayer(_playerId);
				OnUnblocked?.Invoke();
			}
		});
		base.OnButtonPressedInternal();
	}
}
