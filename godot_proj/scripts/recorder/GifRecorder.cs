#define QH_CRASH_REPORTER_ENABLED
#define INCLUDE_LOGGING
using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Godot;

[GlobalClass]
public partial class GifRecorder : Node
{
	[Export(PropertyHint.None, "")]
	public SubViewport TargetViewport;

	[Export(PropertyHint.None, "")]
	public int CaptureFps = 12;

	[Export(PropertyHint.None, "")]
	public int FrameDelay;

	private bool _isRecording;

	private Viewport _currentViewport;

	private double _frameTimer;

	private double _frameInterval;

	private MemoryStream _gifStream;

	private GifEncoder _encoder;

	private int _frameWidth;

	private int _frameHeight;

	private int _frameCount;

	private bool _encodeFailed;

	private string _cachedUserDataPath;

	public bool IsRecording => _isRecording;

	public override void _Ready()
	{
		base._Ready();
		if (CaptureFps > 0)
		{
			_frameInterval = 1.0 / (double)CaptureFps;
		}
		SetProcess(enable: false);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (_isRecording)
		{
			_frameTimer += delta;
			if (CaptureFps == 0 || _frameTimer >= _frameInterval)
			{
				_frameTimer -= _frameInterval;
				CaptureFrame();
			}
		}
	}

	private async Task CaptureFrame()
	{
		await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
		if (!_isRecording || _encodeFailed)
		{
			return;
		}
		try
		{
			Image img = _currentViewport.GetTexture().GetImage();
			img.Convert(Image.Format.Rgba8);
			EncodeFrame(img);
		}
		catch (Exception exception)
		{
			_encodeFailed = true;
			CrashReporter.CaptureException(exception);
		}
	}

	private void EncodeFrame(Image img)
	{
		int width = img.GetWidth();
		int height = img.GetHeight();
		if (_encoder == null)
		{
			_frameWidth = width;
			_frameHeight = height;
			_encoder = new GifEncoder(_gifStream, width, height);
		}
		else if (width != _frameWidth || height != _frameHeight)
		{
			return;
		}
		_encoder.AddFrame(img.GetData(), GetFrameDelay());
		_frameCount++;
	}

	private string SaveGif()
	{
		try
		{
			if (_encoder == null || _frameCount == 0 || _encodeFailed)
			{
				return null;
			}
			_encoder.Finish();
			CreateUserDataDirectory();
			string filePath = GetUniqueFilePath();
			using Godot.FileAccess file = Godot.FileAccess.Open(filePath, Godot.FileAccess.ModeFlags.Write);
			if (file == null)
			{
				Log.Error("Failed to open gif file for writing:\n" + filePath, null, "C:\\Dev\\pratfall\\Project\\scripts\\recorder\\GifRecorder.cs", 127);
				return null;
			}
			file.StoreBuffer(_gifStream.ToArray());
			file.Flush();
			return filePath;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		finally
		{
			ResetEncoder();
		}
		return null;
	}

	private void ResetEncoder()
	{
		_gifStream?.Dispose();
		_gifStream = null;
		_encoder = null;
		_frameCount = 0;
		_encodeFailed = false;
	}

	public void StartRecording()
	{
		if (!_isRecording)
		{
			_isRecording = true;
			_frameTimer = 0.0;
			if (TargetViewport.IsValid())
			{
				TargetViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
				_currentViewport = TargetViewport;
			}
			else
			{
				_currentViewport = GetViewport();
			}
			ResetEncoder();
			_gifStream = new MemoryStream();
			SetProcess(enable: true);
		}
	}

	public void StopRecording(Action<string> onComplete = null)
	{
		if (!_isRecording)
		{
			onComplete?.Invoke(null);
			return;
		}
		_isRecording = false;
		string path = SaveGif();
		if (TargetViewport.IsValid())
		{
			TargetViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.WhenVisible;
		}
		SetProcess(enable: false);
		onComplete?.Invoke(path);
	}

	public string GetDirectoryPath()
	{
		try
		{
			CreateUserDataDirectory();
			return ProjectSettings.GlobalizePath(_cachedUserDataPath);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return null;
		}
	}

	private void CreateUserDataDirectory()
	{
		try
		{
			if (string.IsNullOrEmpty(_cachedUserDataPath))
			{
				string rootPath = Game.Platform.GetUserDataPath();
				_cachedUserDataPath = rootPath + "/gifs";
				if (!DirAccess.DirExistsAbsolute(_cachedUserDataPath))
				{
					DirAccess.MakeDirAbsolute(_cachedUserDataPath);
				}
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private int GetFrameDelay()
	{
		if (FrameDelay > 0 || CaptureFps <= 0)
		{
			return FrameDelay;
		}
		return Mathf.Max(1, Mathf.RoundToInt(100.0 / (double)CaptureFps));
	}

	private string GetUniqueFilePath()
	{
		string baseName = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss", CultureInfo.InvariantCulture);
		string filePath = _cachedUserDataPath + "/" + baseName + ".gif";
		int i = 2;
		while (Godot.FileAccess.FileExists(filePath) && i < 100)
		{
			filePath = $"{_cachedUserDataPath}/{baseName} ({i}).gif";
			i++;
		}
		return filePath;
	}
}
