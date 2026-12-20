using System;
using Godot;

[GlobalClass]
public partial class IntroSceneManager : Node
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Control WarningPanel;

	[Export(PropertyHint.None, "")]
	public Control LogoPanel;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double InitialWaitTime = 1.0;

	[Export(PropertyHint.None, "")]
	public double ShowTime = 2.5;

	[Export(PropertyHint.None, "")]
	public double TimeBetween = 0.5;

	[Export(PropertyHint.None, "")]
	public double FadeTime = 0.5;

	private readonly TaskQueue _tasks = new TaskQueue();

	public override void _Ready()
	{
		base._Ready();
		WarningPanel.Visible = true;
		WarningPanel.Modulate = Colors.Transparent;
		LogoPanel.Visible = true;
		LogoPanel.Modulate = Colors.Transparent;
		_tasks.Add(CommonTasks.Wait(InitialWaitTime));
		_tasks.Add(CommonTasks.FadeIn(WarningPanel, FadeTime));
		_tasks.Add(CommonTasks.Wait(ShowTime));
		_tasks.Add(CommonTasks.FadeOut(WarningPanel, FadeTime));
		_tasks.Add(CommonTasks.Wait(TimeBetween));
		_tasks.Add(CommonTasks.FadeIn(LogoPanel, FadeTime));
		_tasks.Add(CommonTasks.Wait(ShowTime));
		_tasks.Add(CommonTasks.FadeOut(LogoPanel, FadeTime));
		_tasks.Add(CommonTasks.Wait(TimeBetween));
		_tasks.Add(WaitForPreload());
		_tasks.Add(LoadNextScene());
	}

	private static Func<double, bool> WaitForPreload()
	{
		return delegate
		{
			if (!Preloader.Instance.IsValid() || Preloader.Instance.IsPreloadCompleted)
			{
				return true;
			}
			if (LoadingScreenManager.Instance.IsValid() && !LoadingScreenManager.Instance.IsVisible)
			{
				LoadingScreenManager.Instance.ShowLoadingScreen(animated: true);
			}
			return false;
		};
	}

	private static Func<double, bool> LoadGameController()
	{
		return delegate
		{
			Scenes.LoadAndAddScene(GameEntry.RootNode, "res://scenes/core/game_controller.tscn");
			return true;
		};
	}

	private static Func<double, bool> LoadNextScene()
	{
		return delegate
		{
			GameController.Instance.CanAcceptNetworkInvites = true;
			if (Network.Invites.Count == 0)
			{
				SceneManager instance = SceneManager.Instance;
				SceneLoadSettings settings = SceneLoadSettings.Default;
				settings.ShowLoadingScreen = false;
				instance.LoadScene("res://scenes/main_menu.tscn", settings);
				return true;
			}
			GameController.Instance.CheckInvites();
			return true;
		};
	}
}
