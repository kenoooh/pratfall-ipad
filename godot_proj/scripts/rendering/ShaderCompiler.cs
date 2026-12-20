#define QH_CRASH_REPORTER_ENABLED
#define INCLUDE_LOGGING
using System;
using Godot;

[GlobalClass]
public partial class ShaderCompiler : Node
{
	[Export(PropertyHint.None, "")]
	public Node3D PrefabParent;

	[Export(PropertyHint.None, "")]
	public Label LoadingLabel;

	private float _cachedProgress = -1f;

	public override void _Ready()
	{
		base._Ready();
		try
		{
			Log.Always($"Start shader compilation at frame: {Engine.GetFramesDrawn()}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\rendering\\ShaderCompiler.cs", 22);
			GcManager.Instance.RequestCollectBlock(this, 3, 300000uL);
			ShaderPreloader.PreloadMaterials(PrefabParent, delegate
			{
				GcManager.Instance.ReleaseCollectBlock(this);
				Log.Always($"End shader compilation at frame: {Engine.GetFramesDrawn()}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\rendering\\ShaderCompiler.cs", 39);
				LoadNextScene();
			});
		}
		catch (Exception exception)
		{
			GcManager.Instance.ReleaseCollectBlock(this);
			CrashReporter.CaptureException(exception);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		float progress = ShaderPreloader.GetProgress();
		if (!(Math.Abs(progress - _cachedProgress) < 0.01f))
		{
			_cachedProgress = progress;
			LoadingLabel.Text = $"{Localization.CompilingShadersText}: {progress * 100f:F0}%";
		}
	}

	private void LoadNextScene(int tryCount = 0)
	{
		if (tryCount > 0)
		{
			Log.Error($"Failed to load GameController, try count:\n{tryCount}", null, "C:\\Dev\\pratfall\\Project\\scripts\\rendering\\ShaderCompiler.cs", 79);
		}
		if (tryCount > 3)
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			try
			{
				Node node = SceneCache.CreateInstanceFromScene<Node>("res://scenes/core/game_controller.tscn");
				if (node.IsValid())
				{
					Game.RootNode.AddChild(node, forceReadableName: false, InternalMode.Disabled);
					ShaderPreloader.ReleasePreloadedResources();
					QueueFree();
				}
				else
				{
					tryCount++;
					LoadNextScene(tryCount);
				}
			}
			catch
			{
				tryCount++;
				LoadNextScene(tryCount);
			}
		}, 3uL);
	}
}
