using System;
using Godot;

public partial class PlayerHudController : Node
{
	public static PlayerHudController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CanvasLayer RootLayer;

	[Export(PropertyHint.None, "")]
	public Control RootControl;

	[Export(PropertyHint.None, "")]
	public Control Crosshair;

	[Export(PropertyHint.None, "")]
	public ColorRect FadeOverlay;

	[Export(PropertyHint.None, "")]
	public Control SpectatorRoot;

	[Export(PropertyHint.None, "")]
	public Label SpectatorNameLabel;

	[Export(PropertyHint.None, "")]
	public Control[] SpectatorButtonPrompts;

	[Export(PropertyHint.None, "")]
	public Label InteractionLabel;

	[Export(PropertyHint.None, "")]
	public Label InteractionDetailLabel;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl InteractionButtonPrompt;

	[Export(PropertyHint.None, "")]
	public Control CatchButtonPromptParent;

	[Export(PropertyHint.None, "")]
	public Control InteractionPanel;

	[Export(PropertyHint.None, "")]
	public Control InteractionDetailPanel;

	[Export(PropertyHint.None, "")]
	public Label FpsLabel;

	[Export(PropertyHint.None, "")]
	public Label CountdownLabel;

	[Export(PropertyHint.None, "")]
	public TextureProgressBar ThrowPowerProgressBar;

	[Export(PropertyHint.None, "")]
	public TextureProgressBar PrimaryActionProgressBar;

	[Export(PropertyHint.None, "")]
	public TextureProgressBar InteractProgressBar;

	[Export(PropertyHint.None, "")]
	public TextureRect Vignette;

	[Export(PropertyHint.None, "")]
	public TextureRect DamageVignette;

	[Export(PropertyHint.None, "")]
	public HealthBarUIController PlayerHealthBar;

	[Export(PropertyHint.None, "")]
	public HealthBarUIController ArmorHealthBar;

	[Export(PropertyHint.None, "")]
	public HealthBarUIController BossHealthBar;

	[Export(PropertyHint.None, "")]
	public PlayerBuffBarController BuffBar;

	[Export(PropertyHint.None, "")]
	public Control NetworkProblemIndicator;

	[Export(PropertyHint.None, "")]
	public Control SpeakingListAnchor;

	[Export(PropertyHint.None, "")]
	public Control LateJoinToastControl;

	[Export(PropertyHint.None, "")]
	public ProgressBar LateJoinProgressBar;

	[Export(PropertyHint.None, "")]
	public Label GoldCountLabel;

	[Export(PropertyHint.None, "")]
	public Control GoldCountControl;

	[Export(PropertyHint.None, "")]
	public TextureRect GoldCoinIcon;

	[Export(PropertyHint.None, "")]
	public TextureRect ModeIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D StandardIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D CustomIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D ChallengeIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D CoinIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D ClumpIcon;

	[Export(PropertyHint.None, "")]
	public PackedScene TouchControlsPrefab;

	[Export(PropertyHint.None, "")]
	public Control[] HideOnTouchControls;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double FadeDuration = 0.2;

	[Export(PropertyHint.None, "")]
	public double SpectateFadeDuration = 0.2;

	[Export(PropertyHint.None, "")]
	public double SpectateFadeDelay = 0.1;

	[Export(PropertyHint.None, "")]
	public double NetworkIssueFadeSpeed = 4.0;

	[Export(PropertyHint.None, "")]
	public float NetworkIssueMinAlpha = 0.4f;

	private bool _isVisible;

	private bool _isHidden;

	private TouchControlsController _touchControls;

	private ShaderMaterial _vignetteMaterial;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isSpectating;

	private JobHandle _damageVignetteJob;

	private JobHandle _networkIssueJob;

	private bool _isNetworkConnectionProblemIndicatorVisible;

	public bool IsSpectating => _isSpectating;

	public bool IsHidden => _isHidden;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		if (FpsLabel.IsValid())
		{
			FpsLabel.QueueFree();
		}
		_vignetteMaterial = Vignette.Material as ShaderMaterial;
		PauseMenuUIViewController.OnShow = (Action)Delegate.Combine(PauseMenuUIViewController.OnShow, new Action(OnPauseMenuShow));
		PauseMenuUIViewController.OnHide = (Action)Delegate.Combine(PauseMenuUIViewController.OnHide, new Action(OnPauseMenuHide));
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Combine(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
	}

	public override void _Ready()
	{
		base._Ready();
		SetSpectatorButtonPromptsVisible(isVisible: false);
		SpectatorRoot.SetVisible(visible: false);
		NetworkProblemIndicator.Visible = false;
		VoiceSpeakingOverlay.SetHudAnchor(SpeakingListAnchor);
		if (Game.IsRunningOnMobile && TouchControlsPrefab.IsValid())
		{
			_touchControls = TouchControlsPrefab.Instantiate<TouchControlsController>(PackedScene.GenEditState.Disabled);
			if (_touchControls.IsValid())
			{
				AddChild(_touchControls, forceReadableName: false, InternalMode.Disabled);
				_touchControls.SetEnabled(_isVisible);
			}
		}
		else if (Game.IsRunningOnMobile)
		{
			GD.PushWarning("Touch controls scene is not assigned to PlayerHudController.");
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		PauseMenuUIViewController.OnShow = (Action)Delegate.Remove(PauseMenuUIViewController.OnShow, new Action(OnPauseMenuShow));
		PauseMenuUIViewController.OnHide = (Action)Delegate.Remove(PauseMenuUIViewController.OnHide, new Action(OnPauseMenuHide));
		GameModeManager.OnGameModeChanged = (Action<byte>)Delegate.Remove(GameModeManager.OnGameModeChanged, new Action<byte>(OnGameModeChanged));
		VoiceSpeakingOverlay.ClearHudAnchor(SpeakingListAnchor);
		_tasks.Clear();
		Job.Cancel(ref _networkIssueJob);
	}

	public bool CanSpectateOtherPlayer()
	{
		if (_isSpectating && Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerSpectateOnDeathComponent.IsValid() && Player.LocalPlayer.PlayerSpectateOnDeathComponent.SpectatorCamera.IsValid())
		{
			return Player.LocalPlayer.PlayerSpectateOnDeathComponent.SpectatorCamera.AllowedToSpectateOtherPlayers;
		}
		return false;
	}

	private void OnPauseMenuShow()
	{
		SetVisible(isVisible: false);
	}

	private void OnPauseMenuHide()
	{
		SetVisible(isVisible: true);
	}

	private void OnGameModeChanged(byte index)
	{
		UpdateModeIcon();
	}

	public void UpdateModeIcon()
	{
		GameModeBaseConfig mode = GameModeManager.Instance.GetCurrentMode();
		if (mode.IsValid())
		{
			if (mode.ModeType == GameModeType.Speedrun)
			{
				ModeIcon.Texture = ChallengeIcon;
			}
			else if (mode.ModeType == GameModeType.Custom)
			{
				ModeIcon.Texture = CustomIcon;
			}
			else if (mode.ModeType == GameModeType.Default)
			{
				ModeIcon.Texture = StandardIcon;
			}
			else if (mode.ModeType == GameModeType.Progression)
			{
				DifficultyMode difficulty = CustomGameManager.Instance.DifficultyModes[(int)CustomGameManager.GetGameSettings(CustomGameSettings.SelectedDifficulty, DifficultyLevel.Normal)];
				ModeIcon.Texture = difficulty.HudIcon;
			}
		}
		if (WorldEntity.Instance.IsValid())
		{
			GoldCoinIcon.Texture = (WorldEntity.Instance.IsHub ? CoinIcon : ClumpIcon);
		}
	}

	public void SetVisible(bool isVisible)
	{
		_isVisible = isVisible;
		if (isVisible)
		{
			RootLayer.Visible = !_isHidden;
			RootControl.Modulate = Colors.Transparent;
			_tasks.Add(CommonTasks.FadeIn(RootControl, FadeDuration));
			if (_touchControls.IsValid())
			{
				_touchControls.SetEnabled(isEnabled: true);
			}
		}
		else
		{
			RootLayer.Visible = _isHidden;
			RootControl.Modulate = Colors.White;
			_tasks.Add(CommonTasks.FadeOut(RootControl, FadeDuration));
			if (_touchControls.IsValid())
			{
				_touchControls.SetEnabled(isEnabled: false);
			}
		}
	}

	public void SetHidden(bool isHidden)
	{
		_isHidden = isHidden;
		if (isHidden)
		{
			RootLayer.Visible = !_isVisible;
		}
		else
		{
			RootLayer.Visible = _isVisible;
		}
	}

	public void ClearInteraction()
	{
		InteractionButtonPrompt.Visible = false;
		InteractionPanel.Visible = false;
		InteractionLabel.Text = string.Empty;
		InteractionDetailLabel.Text = string.Empty;
		InteractionDetailPanel.Visible = false;
	}

	public void UpdateInteraction(string interactionText, bool showDetail = false, string detailText = "")
	{
		InteractionPanel.Visible = interactionText.IsNotNullOrEmpty();
		InteractionLabel.Text = interactionText;
		if (showDetail)
		{
			InteractionDetailPanel.Visible = true;
			InteractionDetailLabel.Text = detailText;
		}
		else
		{
			InteractionDetailPanel.Visible = false;
		}
	}

	public void UpdateInteractionButtonPrompt(ButtonPromptOptions options)
	{
		InteractionButtonPrompt.Visible = true;
		InteractionButtonPrompt.UpdateWithActionName(options.ActionName, options.GetDescription(), options.ShowEvenWithoutButton);
	}

	public void ShowDamageVignette(float duration = 0.5f)
	{
		DamageVignette.Visible = true;
		Job.Cancel(ref _damageVignetteJob);
		_damageVignetteJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				DamageVignette.Visible = false;
				_damageVignetteJob = JobHandle.Invalid;
			}
		}, duration);
	}

	public void SetNetworkConnectionProblemIndicatorVisible(bool visible)
	{
		if (_isNetworkConnectionProblemIndicatorVisible == visible)
		{
			return;
		}
		_isNetworkConnectionProblemIndicatorVisible = visible;
		if (_isNetworkConnectionProblemIndicatorVisible)
		{
			NetworkProblemIndicator.Visible = true;
			double elapsed = 0.0;
			_networkIssueJob = Job.Create(delegate(JobHandle _, double delta)
			{
				if (!NetworkProblemIndicator.IsValid())
				{
					Job.Cancel(ref _networkIssueJob);
				}
				else
				{
					elapsed += delta;
					float a = Mathf.Clamp(0.5f + 0.5f * Mathf.Sin((float)(elapsed * NetworkIssueFadeSpeed)), NetworkIssueMinAlpha, 1f);
					NetworkProblemIndicator.Modulate = new Color(1f, 1f, 1f, a);
				}
			});
		}
		else
		{
			NetworkProblemIndicator.Modulate = Colors.White;
			NetworkProblemIndicator.Visible = false;
			Job.Cancel(ref _networkIssueJob);
		}
	}

	public void SetSpectatorName(string name)
	{
		SpectatorNameLabel.Text = name;
	}

	public void SetSpectatorButtonPromptsVisible(bool isVisible)
	{
		if (isVisible)
		{
			_tasks.Add(CommonTasks.FadeIn(SpectatorRoot, SpectateFadeDuration));
		}
		else
		{
			SpectatorRoot.Modulate = new Color(1f, 1f, 1f, 0f);
		}
	}

	public void SetSpectatorMode(bool isSpectating, Action onFadeInCompleted = null)
	{
		if (_isSpectating != isSpectating)
		{
			_isSpectating = isSpectating;
			_tasks.Add(CommonTasks.FadeIn(FadeOverlay, SpectateFadeDuration));
			_tasks.Add(CommonTasks.Execute(onFadeInCompleted));
			_tasks.Add(CommonTasks.Wait(SpectateFadeDelay));
			_tasks.Add(CommonTasks.FadeOut(FadeOverlay, SpectateFadeDuration));
			SpectatorRoot.SetVisible(_isSpectating);
			Crosshair.SetVisible(!_isSpectating);
		}
	}

	public override void _Process(double delta)
	{
		if (Player.LocalPlayer.IsValid())
		{
			if (!Game.IsRunningOnMobile && Input.IsActionJustPressed(InputActions.HideHud))
			{
				SetHidden(!_isHidden);
			}
			float vignetteValue = Mathf.Remap(0f - Player.LocalPlayer.LinearVelocity.Y, 6f, 10f, 0f, 0.3f);
			if (_isSpectating)
			{
				vignetteValue = 0f;
			}
			_vignetteMaterial.SetShaderParameter(Constants.MainAlphaShaderParam, Mathf.Clamp(vignetteValue, 0f, 0.3f));
			if (WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub)
			{
				ModeIcon.Visible = true;
			}
			else
			{
				ModeIcon.Visible = false;
			}
		}
	}

	[DebugAction("UI")]
	public void ToggleSpectatorMode()
	{
		SetSpectatorMode(!_isSpectating);
	}

	[DebugAction("UI")]
	public void HideFpsLabel()
	{
		if (FpsLabel.IsValid())
		{
			FpsLabel.Visible = !FpsLabel.Visible;
		}
	}
}
