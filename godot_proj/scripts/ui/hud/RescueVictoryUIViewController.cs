using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class RescueVictoryUIViewController : UIViewControllerBase, ILifecycleHandler
{
	public static RescueVictoryUIViewController Instance;

	[Export(PropertyHint.None, "")]
	public Control RescueSuccessControl;

	[Export(PropertyHint.None, "")]
	public Control RescueUnlockControl;

	[Export(PropertyHint.None, "")]
	public AnimationPlayer AnimationPlayer;

	[Export(PropertyHint.None, "")]
	public StringName SuccessAnimation;

	[Export(PropertyHint.None, "")]
	public StringName UnlockAnimation;

	[Export(PropertyHint.None, "")]
	public Control Glow;

	[Export(PropertyHint.None, "")]
	public float GlowRotationSpeed = 0.075f;

	[Export(PropertyHint.None, "")]
	public Label OldTitle;

	[Export(PropertyHint.None, "")]
	public TextureRect OldRescueIcon;

	[Export(PropertyHint.None, "")]
	public TextureRect[] OldRewards;

	[Export(PropertyHint.None, "")]
	public Label NextTitle;

	[Export(PropertyHint.None, "")]
	public TextureRect NextRescueIcon;

	[Export(PropertyHint.None, "")]
	public TextureRect[] NextRewards;

	public DifficultyLevel ShowForDifficultyLevel;

	public bool ShowVictoryOnNextHubLoad;

	private DifficultyLevel _currentDifficultyLevel;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	public void ShowOnNextPartForDifficultyLevel(DifficultyLevel difficultyLevel)
	{
		if (ShowForDifficultyLevel < difficultyLevel)
		{
			ShowForDifficultyLevel = difficultyLevel;
		}
		ShowVictoryOnNextHubLoad = true;
	}

	private void OnPostLevelLoad()
	{
		if (!WorldEntity.Instance.IsValid() || !WorldEntity.Instance.IsHub || !ShowVictoryOnNextHubLoad)
		{
			return;
		}
		Job.Create(delegate(JobHandle j, double d)
		{
			if (!this.IsValid())
			{
				Job.Complete(ref j);
			}
			else if (!LoadingScreenManager.Instance.IsVisible)
			{
				Show(ShowForDifficultyLevel);
				ShowForDifficultyLevel = DifficultyLevel.Normal;
				ShowVictoryOnNextHubLoad = false;
				Job.Complete(ref j);
			}
		});
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		InputManager.Instance.RequestShowCursor(this);
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		InputManager.Instance.ReleaseShowCursor(this);
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				OnContinuePressed();
			}
		}, 1uL);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		Glow.Rotation += (float)delta * GlowRotationSpeed;
	}

	public void Show(DifficultyLevel difficultyLevel)
	{
		_currentDifficultyLevel = difficultyLevel;
		DifficultyMode mode = CustomGameManager.Instance.DifficultyModes[(int)difficultyLevel];
		OldTitle.Text = mode.Name.GetLocalizedValue();
		OldRescueIcon.Texture = mode.Icon;
		for (int i = 0; i < mode.Rewards.Length; i++)
		{
			OldRewards[i].Texture = mode.Rewards[i].Icon;
		}
		if (difficultyLevel != DifficultyLevel.Difficulty7)
		{
			DifficultyMode next = CustomGameManager.Instance.DifficultyModes[(int)(difficultyLevel + 1)];
			NextTitle.Text = next.Name.GetLocalizedValue();
			NextRescueIcon.Texture = next.Icon;
			for (int j = 0; j < next.Rewards.Length; j++)
			{
				NextRewards[j].Texture = next.Rewards[j].Icon;
			}
		}
		Show();
		RescueSuccessControl.Visible = true;
		RescueUnlockControl.Visible = false;
		AnimationPlayer.Play(SuccessAnimation);
	}

	private void OnContinuePressed()
	{
		if (_currentDifficultyLevel == DifficultyLevel.Difficulty7)
		{
			Hide();
		}
		else if (RescueSuccessControl.Visible)
		{
			RescueSuccessControl.Visible = false;
			RescueUnlockControl.Visible = true;
			AnimationPlayer.Play(UnlockAnimation);
		}
		else if (RescueUnlockControl.Visible)
		{
			Hide();
		}
	}

	[DebugAction("UI")]
	private void TestRescueVictory()
	{
		WaitJob.Create(delegate
		{
			Show(DifficultyLevel.Difficulty3);
		}, 2.0);
	}

	[DebugAction("UI")]
	private void TestRescueVictoryLast()
	{
		WaitJob.Create(delegate
		{
			Show(DifficultyLevel.Difficulty7);
		}, 2.0);
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
