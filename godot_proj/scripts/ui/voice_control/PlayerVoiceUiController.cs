using System;
using Godot;

[GlobalClass]
public partial class PlayerVoiceUiController : MarginContainer
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label NameLabel;

	[Export(PropertyHint.None, "")]
	public Slider VolumeSlider;

	[Export(PropertyHint.None, "")]
	public Control VolumeSliderPlaceholder;

	[Export(PropertyHint.None, "")]
	public Button MuteButton;

	[Export(PropertyHint.None, "")]
	public Button KickButton;

	[Export(PropertyHint.None, "")]
	public Button ManageButton;

	[Export(PropertyHint.None, "")]
	public Control IsSpeakingIndicator;

	[Export(PropertyHint.None, "")]
	public Label PingLabel;

	[Export(PropertyHint.None, "")]
	public Texture2D MuteStateIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D UnmuteStateIcon;

	[Export(PropertyHint.None, "")]
	public TextureRect PlatformIcon;

	[Export(PropertyHint.None, "")]
	public bool ShowKickButton = true;

	private static readonly Color HalfTransparent = new Color(1f, 1f, 1f, 0.25f);

	private bool _hasPlayerName;

	private double _lastPing = -1.0;

	public NetworkLobbyMember LobbyMember { get; private set; }

	public bool IsLocalPlayer { get; private set; }

	public NetworkVoicePlayerComponent PlayerComponent { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		VolumeSlider.Step = 0.10000000149011612;
		VolumeSlider.MinValue = 0.0;
		VolumeSlider.MaxValue = 2.0;
		VolumeSlider.Value = 1.0;
		if (IsSpeakingIndicator.IsValid())
		{
			IsSpeakingIndicator.Modulate = HalfTransparent;
		}
		if (KickButton.IsValid())
		{
			KickButton.Visible = false;
		}
		UpdateBlockReportButtons();
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (InputManager.IsCursorVisible)
		{
			UpdateIsSpeakingIndicator();
			UpdatePingLabel();
			if (!_hasPlayerName && NameLabel.IsValid())
			{
				UpdatePlayerName();
			}
		}
	}

	public void SetVoiceComponent(NetworkVoicePlayerComponent playerComponent, NetworkLobbyMember lobbyMember)
	{
		LobbyMember = lobbyMember;
		IsLocalPlayer = lobbyMember.IsLocal;
		PlayerComponent = playerComponent;
		if (PlayerComponent.IsValid())
		{
			if (ShowKickButton && KickButton.IsValid())
			{
				bool isVisible = Network.LobbyManager.IsLobbyOwner && !IsLocalPlayer;
				KickButton.Visible = isVisible;
			}
			UpdatePlayerName();
			if (lobbyMember.IsLocal)
			{
				VolumeSlider.SetVisible(visible: false);
				VolumeSliderPlaceholder.SetVisible(visible: true);
			}
			else
			{
				VolumeSlider.SetVisible(visible: true);
				VolumeSliderPlaceholder.SetVisible(visible: false);
			}
			UpdateUI();
		}
	}

	private void OnVolumeSliderChanged(double value)
	{
		float floatValue = (float)value;
		if (Network.VoiceManager.Recorder != null && Network.VoiceManager.Recorder.CanChangeVolume())
		{
			Network.VoiceManager.Recorder.SetVolume(LobbyMember, floatValue);
		}
		else if (PlayerComponent.IsValid())
		{
			PlayerComponent.SetNormalizedVoiceGain(floatValue);
		}
	}

	private void OnMuteButtonPressed()
	{
		if (PlayerComponent.IsValid())
		{
			bool mute = !Network.VoiceManager.IsMuted(LobbyMember, NetworkVoiceMuteReason.User);
			Network.VoiceManager.Mute(mute, NetworkVoiceMuteReason.User, LobbyMember);
			UpdateUI();
		}
	}

	private void OnKickButtonPressed()
	{
		if (!PlayerComponent.IsValid())
		{
			return;
		}
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = string.Format(Localization.KickPlayerTitleText, NameLabel.Text),
			Message = string.Empty,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText,
			HideCancelButton = false
		};
		DialogUIViewController.Instance.Show(options, delegate(bool result)
		{
			if (result)
			{
				byte ownerIndex = PlayerComponent.GetOwnerIndex();
				NetworkLobbyMember memberByIndex = Network.LobbyManager.GetMemberByIndex(ownerIndex);
				if (!(memberByIndex == null))
				{
					Network.LobbyManager.KickPlayer(memberByIndex);
				}
			}
		});
	}

	private void OnManageButtonPressed()
	{
		byte playerIndex = PlayerComponent.GetOwnerIndex();
		Player player = PlayerManager.Instance.GetPlayer(playerIndex);
		ManagePlayerUIViewController.Instance.Show(LobbyMember, player);
	}

	private void UpdatePingLabel()
	{
		if (!PingLabel.IsValid() || !PingLabel.Visible || !Network.IsReady || Network.IsShuttingDown || LobbyMember == null || LobbyMember.IsLocal || LobbyMember.Status != NetworkConnectionStatus.Connected)
		{
			return;
		}
		double ping = LobbyMember.Ping;
		if (!(Math.Abs(ping - _lastPing) < 1.0))
		{
			_lastPing = ping;
			PingLabel.Text = $"{ping:F0}ms";
			if (_lastPing < 100.0)
			{
				PingLabel.Modulate = Colors.Green;
			}
			else if (_lastPing < 200.0)
			{
				PingLabel.Modulate = Colors.Orange;
			}
			else
			{
				PingLabel.Modulate = Colors.Red;
			}
		}
	}

	private void UpdatePlayerName()
	{
		if (!PlayerComponent.IsValid())
		{
			_hasPlayerName = false;
			return;
		}
		byte playerIndex = PlayerComponent.GetOwnerIndex();
		Player player = PlayerManager.Instance.GetPlayer(playerIndex);
		if (player.IsValid() && player.GetPlayerName().IsNotNullOrEmpty())
		{
			_hasPlayerName = true;
			NameLabel.Text = player.GetPlayerName();
			PlatformIcon.Texture = PlatformIconManager.Instance.GetIconForPlatform(player.GetGamePlatformType());
			UpdateBlockReportButtons();
		}
		else
		{
			_hasPlayerName = false;
			NameLabel.Text = string.Empty;
		}
	}

	public void UpdateBlockReportButtons()
	{
		if (IsLocalPlayer || LobbyMember == null)
		{
			ManageButton.Visible = false;
		}
		else
		{
			ManageButton.Visible = true;
		}
	}

	public void UpdateUI()
	{
		if (PlayerComponent.IsValid())
		{
			if ((Network.VoiceManager.GetMuteReasons(LobbyMember) & ~NetworkVoiceMuteReason.PushToTalk) == 0)
			{
				MuteButton.Icon = UnmuteStateIcon;
				VolumeSlider.SetEditable(editable: true);
			}
			else
			{
				MuteButton.Icon = MuteStateIcon;
				VolumeSlider.SetEditable(editable: false);
			}
		}
	}

	private void UpdateIsSpeakingIndicator()
	{
		if (PlayerComponent.IsValid() && IsSpeakingIndicator.IsValid())
		{
			bool isSpeaking = ((!LobbyMember.IsLocal) ? Network.VoiceManager.IsSpeaking(LobbyMember) : Network.VoiceManager.IsSpeaking());
			IsSpeakingIndicator.Modulate = (isSpeaking ? Colors.White : HalfTransparent);
		}
	}
}
