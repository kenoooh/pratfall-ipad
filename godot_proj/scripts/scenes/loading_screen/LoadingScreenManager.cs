using System;
using Godot;

[GlobalClass]
public partial class LoadingScreenManager : Node
{
	public static LoadingScreenManager Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CanvasLayer CanvasLayer;

	[Export(PropertyHint.None, "")]
	public Control Root;

	[Export(PropertyHint.None, "")]
	public Label TextLabel;

	[Export(PropertyHint.None, "")]
	public Control[] HideOnMobile;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double FadeTime = 0.4;

	[Export(PropertyHint.None, "")]
	public double TextScaleTime = 0.6;

	[Export(PropertyHint.None, "")]
	public Vector2 TextLabelScale = Vector2.One * 2f;

	[Export(PropertyHint.None, "")]
	public double TextChangeFadeTime = 0.3;

	private readonly TaskQueue _tasks = new TaskQueue();

	public bool IsVisible { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		base.ProcessMode = ProcessModeEnum.Always;
		CanvasLayer.Visible = false;
		if (!Game.IsRunningOnMobile || HideOnMobile == null)
		{
			return;
		}
		Control[] hideOnMobile = HideOnMobile;
		foreach (Control control in hideOnMobile)
		{
			if (control.IsValid())
			{
				control.Visible = false;
			}
		}
	}

	public void ShowLoadingScreen(bool animated, Action onComplete = null)
	{
		if (IsVisible)
		{
			onComplete?.Invoke();
			return;
		}
		IsVisible = true;
		if (DynamicResolutionManager.Instance.IsValid())
		{
			DynamicResolutionManager.Instance.SetPaused(paused: true);
		}
		if (CanvasLayer.IsValid())
		{
			CanvasLayer.Visible = true;
		}
		TextLabel.PivotOffset = TextLabel.Size / 2f;
		SetLoadingScreenText(Tr(Localization.LoadingText));
		if (animated)
		{
			Root.Modulate = Colors.Transparent;
			_tasks.Add(CommonTasks.FadeIn(Root, FadeTime), CommonTasks.FadeIn(TextLabel, FadeTime), CommonTasks.Scale(TextLabel, TextLabelScale, Vector2.One, TextScaleTime));
			_tasks.Add(CommonTasks.Execute(onComplete));
		}
		else
		{
			Root.Modulate = Colors.White;
			onComplete?.Invoke();
		}
	}

	public void HideLoadingScreen(bool animated)
	{
		if (!IsVisible)
		{
			return;
		}
		IsVisible = false;
		if (DynamicResolutionManager.Instance.IsValid())
		{
			DynamicResolutionManager.Instance.SetPaused(paused: false);
		}
		if (animated)
		{
			_tasks.Add(CommonTasks.FadeOut(Root, FadeTime), CommonTasks.FadeOut(TextLabel, FadeTime), CommonTasks.Scale(TextLabel, Vector2.One, TextLabelScale, TextScaleTime));
			_tasks.Add(CommonTasks.Execute(delegate
			{
				if (CanvasLayer.IsValid())
				{
					CanvasLayer.Visible = false;
				}
				SetLoadingScreenTextVisible(visible: true);
			}));
		}
		else
		{
			if (CanvasLayer.IsValid())
			{
				CanvasLayer.Visible = false;
			}
			SetLoadingScreenTextVisible(visible: true);
		}
	}

	public void SetLoadingScreenTextVisible(bool visible)
	{
		TextLabel.Visible = visible;
	}

	public void SetLoadingScreenText(string text, bool animated = false)
	{
		if (animated)
		{
			_tasks.Add(CommonTasks.FadeTextChange(TextLabel, text, TextChangeFadeTime));
		}
		else
		{
			TextLabel.Text = text;
		}
	}
}
