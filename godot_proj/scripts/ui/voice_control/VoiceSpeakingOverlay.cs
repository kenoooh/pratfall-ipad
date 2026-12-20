using System.Collections.Generic;
using Godot;

public partial class VoiceSpeakingOverlay : CanvasLayer
{
	private const int OverlayLayer = 128;

	private const double UpdateInterval = 0.1;

	private const int MaxRows = 8;

	private const float IconSize = 48f;

	private const int FontSize = 34;

	private const int OutlineSize = 8;

	private const float ScreenMargin = 100f;

	private const string SpeakerIconPath = "res://assets/sprites/voice_on.svg";

	private static readonly StringName SeparationName = new StringName("separation");

	private static readonly StringName PanelName = new StringName("panel");

	private static readonly StringName FontSizeName = new StringName("font_size");

	private static readonly StringName FontColorName = new StringName("font_color");

	private static readonly StringName FontOutlineColorName = new StringName("font_outline_color");

	private static readonly StringName OutlineSizeName = new StringName("outline_size");

	private static Control _hudAnchor;

	private readonly List<PanelContainer> _rowRoots = new List<PanelContainer>(8);

	private readonly List<TextureRect> _rowPlatformIcons = new List<TextureRect>(8);

	private readonly List<Label> _rowNameLabels = new List<Label>(8);

	private VBoxContainer _rowContainer;

	private double _updateTimer;

	public static void SetHudAnchor(Control anchor)
	{
		_hudAnchor = anchor;
	}

	public static void ClearHudAnchor(Control anchor)
	{
		if (_hudAnchor == anchor)
		{
			_hudAnchor = null;
		}
	}

	public override void _Ready()
	{
		base._Ready();
		base.Layer = 128;
		base.ProcessMode = ProcessModeEnum.Always;
		_rowContainer = new VBoxContainer();
		_rowContainer.AddThemeConstantOverride(SeparationName, 8);
		_rowContainer.MouseFilter = Control.MouseFilterEnum.Ignore;
		AddChild(_rowContainer, forceReadableName: false, InternalMode.Disabled);
		StyleBoxFlat background = new StyleBoxFlat();
		background.BgColor = new Color(0f, 0f, 0f, 0.5f);
		background.SetCornerRadiusAll(8);
		background.SetContentMargin(Side.Left, 12f);
		background.SetContentMargin(Side.Right, 16f);
		background.SetContentMargin(Side.Top, 6f);
		background.SetContentMargin(Side.Bottom, 6f);
		Texture2D speakerIcon = GD.Load<Texture2D>("res://assets/sprites/voice_on.svg");
		for (int i = 0; i < 8; i++)
		{
			CreateRow(background, speakerIcon);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		_updateTimer += delta;
		if (!(_updateTimer < 0.1))
		{
			_updateTimer = 0.0;
			UpdateRows();
			UpdatePosition();
		}
	}

	private void UpdatePosition()
	{
		if (_rowContainer.IsValid())
		{
			Vector2 size = _rowContainer.GetCombinedMinimumSize();
			Vector2 topRight;
			if (_hudAnchor.IsValid() && _hudAnchor.IsVisibleInTree())
			{
				Rect2 rect = _hudAnchor.GetGlobalRect();
				topRight = new Vector2(rect.End.X, rect.Position.Y);
			}
			else
			{
				topRight = new Vector2(_rowContainer.GetViewportRect().Size.X - 100f, 100f);
			}
			Vector2 position = new Vector2(topRight.X - size.X, topRight.Y);
			if (_rowContainer.Position != position)
			{
				_rowContainer.Position = position;
			}
			if (_rowContainer.Size != size)
			{
				_rowContainer.Size = size;
			}
		}
	}

	private void CreateRow(StyleBox background, Texture2D speakerIcon)
	{
		PanelContainer root = new PanelContainer();
		root.AddThemeStyleboxOverride(PanelName, background);
		root.MouseFilter = Control.MouseFilterEnum.Ignore;
		root.SizeFlagsHorizontal = Control.SizeFlags.ShrinkEnd;
		root.Visible = false;
		_rowContainer.AddChild(root, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer content = new HBoxContainer();
		content.AddThemeConstantOverride(SeparationName, 12);
		content.MouseFilter = Control.MouseFilterEnum.Ignore;
		root.AddChild(content, forceReadableName: false, InternalMode.Disabled);
		content.AddChild(CreateIcon(speakerIcon), forceReadableName: false, InternalMode.Disabled);
		TextureRect platformIcon = CreateIcon(null);
		content.AddChild(platformIcon, forceReadableName: false, InternalMode.Disabled);
		Label nameLabel = new Label();
		nameLabel.VerticalAlignment = VerticalAlignment.Center;
		nameLabel.AutoTranslateMode = AutoTranslateModeEnum.Disabled;
		nameLabel.AddThemeFontSizeOverride(FontSizeName, 34);
		nameLabel.AddThemeColorOverride(FontColorName, Colors.White);
		nameLabel.AddThemeColorOverride(FontOutlineColorName, Colors.Black);
		nameLabel.AddThemeConstantOverride(OutlineSizeName, 8);
		content.AddChild(nameLabel, forceReadableName: false, InternalMode.Disabled);
		_rowRoots.Add(root);
		_rowPlatformIcons.Add(platformIcon);
		_rowNameLabels.Add(nameLabel);
	}

	private static TextureRect CreateIcon(Texture2D texture)
	{
		return new TextureRect
		{
			Texture = texture,
			CustomMinimumSize = new Vector2(48f, 48f),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
	}

	private void UpdateRows()
	{
		int rowIndex = 0;
		if (Network.IsInOnlineLobby)
		{
			List<NetworkLobbyMember> members = Network.LobbyManager.LobbyMembers;
			for (int i = 0; i < members.Count; i++)
			{
				if (rowIndex >= _rowRoots.Count)
				{
					break;
				}
				NetworkLobbyMember member = members[i];
				if (!(member == null) && IsSpeaking(member) && IsAudible(member))
				{
					SetRow(rowIndex, member);
					rowIndex++;
				}
			}
		}
		for (int j = rowIndex; j < _rowRoots.Count; j++)
		{
			PanelContainer root = _rowRoots[j];
			if (root.Visible)
			{
				root.Visible = false;
			}
		}
	}

	private static bool IsSpeaking(NetworkLobbyMember member)
	{
		if (!member.IsLocal)
		{
			return Network.VoiceManager.IsSpeaking(member);
		}
		return Network.VoiceManager.IsSpeaking();
	}

	private bool IsAudible(NetworkLobbyMember member)
	{
		if (member.IsLocal || !PlayerManager.Instance.IsValid())
		{
			return true;
		}
		Player player = PlayerManager.Instance.GetPlayer(member.Index);
		if (!player.IsValid())
		{
			return true;
		}
		NetworkVoicePlayerComponent voice = player.NetworkVoicePlayerComponent;
		if (!voice.IsValid() || !voice.Spatial3DEnabled || !voice.AudioPlayer.IsValid())
		{
			return true;
		}
		float maxDistance = voice.AudioPlayer.MaxDistance;
		if (maxDistance <= 0f)
		{
			return true;
		}
		Camera3D camera = GetViewport().GetCamera3D();
		if (!camera.IsValid())
		{
			return true;
		}
		return camera.GlobalPosition.DistanceSquaredTo(voice.AudioPlayer.GlobalPosition) <= maxDistance * maxDistance;
	}

	private void SetRow(int index, NetworkLobbyMember member)
	{
		string name = null;
		Texture2D platformIcon = null;
		Player player = (PlayerManager.Instance.IsValid() ? PlayerManager.Instance.GetPlayer(member.Index) : null);
		if (player.IsValid())
		{
			name = player.GetPlayerName();
			if (PlatformIconManager.Instance.IsValid())
			{
				platformIcon = PlatformIconManager.Instance.GetIconForPlatform(player.GetGamePlatformType());
			}
		}
		if (string.IsNullOrEmpty(name))
		{
			name = member.User.Name ?? string.Empty;
		}
		Label nameLabel = _rowNameLabels[index];
		TextureRect icon = _rowPlatformIcons[index];
		PanelContainer root = _rowRoots[index];
		bool hasIcon = platformIcon != null;
		if (nameLabel.Text != name)
		{
			nameLabel.Text = name;
		}
		if (icon.Texture != platformIcon)
		{
			icon.Texture = platformIcon;
		}
		if (icon.Visible != hasIcon)
		{
			icon.Visible = hasIcon;
		}
		if (!root.Visible)
		{
			root.Visible = true;
		}
	}
}
