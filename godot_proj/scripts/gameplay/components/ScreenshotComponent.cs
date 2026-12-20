#define INCLUDE_LOGGING
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ScreenshotComponent : Node3D, IComponent
{
	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public SubViewport PhotoViewport;

	[Export(PropertyHint.None, "")]
	public string FileName = "screenshot.png";

	[Export(PropertyHint.None, "")]
	public bool AddToSteam = true;

	[Export(PropertyHint.None, "")]
	public bool AddToSwitch2Album = true;

	private Viewport _targetViewport;

	private bool _isTakingPhoto;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void TakePhoto()
	{
		if (_isTakingPhoto)
		{
			return;
		}
		_isTakingPhoto = true;
		_targetViewport = GetTargetViewport();
		if (!_targetViewport.IsValid())
		{
			_isTakingPhoto = false;
			return;
		}
		if (_targetViewport is SubViewport subViewport)
		{
			subViewport.SetUpdateMode(SubViewport.UpdateMode.Once);
		}
		RenderingServer.Singleton.FramePostDraw += OnFramePostDraw;
	}

	private void OnFramePostDraw()
	{
		_isTakingPhoto = false;
		RenderingServer.Singleton.FramePostDraw -= OnFramePostDraw;
		if (!_targetViewport.IsValid())
		{
			return;
		}
		ViewportTexture tex = _targetViewport.GetTexture();
		if (!tex.IsValid())
		{
			Log.Error("Failed to capture screenshot: Viewport texture is null", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\ScreenshotComponent.cs", 52);
			return;
		}
		Image img = tex.GetImage();
		if (!img.IsValid())
		{
			Log.Error("Failed to capture screenshot: Failed to get image from viewport texture", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\ScreenshotComponent.cs", 60);
			return;
		}
		string filePath = "user://" + FileName;
		Error err = img.SavePng(filePath);
		if (err != Error.Ok)
		{
			Log.Error($"Failed to capture screenshot: Failed to save photo: {err} ({filePath})", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\ScreenshotComponent.cs", 71);
		}
		else if (AddToSteam)
		{
#if !IOS && !DISABLE_STEAMWORKS
			Steam.UploadScreenshot(filePath);
#endif
		}
	}

	private Viewport GetTargetViewport()
	{
		if (PhotoViewport.IsValid())
		{
			return PhotoViewport;
		}
		return GetViewport();
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ScreenshotComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
