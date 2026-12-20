#define QH_CRASH_REPORTER_ENABLED
using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class GameOverGifCaptureUIController : Node
{
	public static GameOverGifCaptureUIController Instance;

	[Export(PropertyHint.None, "")]
	public SubViewport SubViewport;

	[Export(PropertyHint.None, "")]
	public CanvasLayer LoadingOverlay;

	[Export(PropertyHint.None, "")]
	public Control LoadingOverlayRoot;

	[Export(PropertyHint.None, "")]
	public Label PathLabel;

	[Export(PropertyHint.None, "")]
	public GifRecorder GifRecorder;

	[Export(PropertyHint.None, "")]
	public PlayerJourneyGraph JourneyGraph;

	[Export(PropertyHint.None, "")]
	public TextureRect LogoTexture;

	[Export(PropertyHint.None, "")]
	public Dictionary<string, Texture2D> LogoTextures;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isCapturing;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		SubViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
		LoadingOverlay.Visible = false;
		JourneyGraph.PlayAudio = false;
	}

	public void Capture(Action<string> onComplete = null)
	{
		if (_isCapturing)
		{
			return;
		}
		_isCapturing = true;
		Texture2D texture = LogoTextures["en"];
		if (LogoTextures.TryGetValue(SettingsManager.Current.General.Locale, out var logoTexture))
		{
			texture = logoTexture;
		}
		LogoTexture.Texture = texture;
		Analytics.Track("GifCapture");
		string exportPath = GifRecorder.GetDirectoryPath();
		if (!string.IsNullOrEmpty(exportPath))
		{
			PathLabel.SetVisible(visible: true);
			PathLabel.Text = exportPath;
		}
		else
		{
			PathLabel.SetVisible(visible: false);
		}
		SubViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
		LoadingOverlay.Visible = true;
		LoadingOverlayRoot.Modulate = Colors.Transparent;
		_tasks.Add(CommonTasks.FadeIn(LoadingOverlayRoot, 0.2));
		GifRecorder.StartRecording();
		JourneyGraph.Load(delegate
		{
			GifRecorder.StopRecording(onComplete);
			_tasks.Add(CommonTasks.FadeOut(LoadingOverlayRoot, 0.2));
			_tasks.Add(CommonTasks.Execute(delegate
			{
				LoadingOverlay.Visible = false;
				_isCapturing = false;
			}));
			SubViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
		});
	}

	private void OnCopyToClipboardButtonPressed()
	{
		string path = PathLabel.Text;
		if (path.IsNullOrEmpty())
		{
			return;
		}
		try
		{
			DisplayServer.ClipboardSet(path);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}
}
