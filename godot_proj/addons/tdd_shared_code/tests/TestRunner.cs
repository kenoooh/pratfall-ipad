#define INCLUDE_LOGGING
using System.Threading.Tasks;
using Godot;

public partial class TestRunner : Node
{
	public static TestRunner Instance;

	private string _cachedDataPath;

	private string _currentTest;

	private Node _testSceneRoot;

	public static void Create(Node parent = null)
	{
		if (!Instance.IsValid())
		{
			if (!parent.IsValid())
			{
				parent = Game.RootNode;
			}
			Instance = new TestRunner();
			Instance.Name = new StringName("TestRunner");
			parent.AddChild(Instance, forceReadableName: false, InternalMode.Disabled);
			Instance.CheckCommandLineArgs();
		}
	}

	private void CheckCommandLineArgs()
	{
		string[] args = SystemArguments.All;
		for (int i = 0; i < args.Length; i++)
		{
			if (args[i] == "--run-test" && i + 1 < args.Length)
			{
				string testName = args[i + 1];
				if (!string.IsNullOrEmpty(testName))
				{
					_currentTest = testName;
					break;
				}
			}
		}
		for (int j = 0; j < args.Length; j++)
		{
			if (args[j] == "--test-data-dir" && j + 1 < args.Length)
			{
				string dataPath = args[j + 1];
				if (!string.IsNullOrEmpty(dataPath))
				{
					_cachedDataPath = dataPath;
					break;
				}
			}
		}
	}

	public bool HasTest()
	{
		return _currentTest != null;
	}

	public void ForceTest(string testName)
	{
		_currentTest = testName;
	}

	public void StartTest()
	{
		if (!HasTest())
		{
			return;
		}
		string scenePath = "res://tests/" + _currentTest + ".tscn";
		PackedScene sceneAsset = ResourceLoader.Load<PackedScene>(scenePath, null, ResourceLoader.CacheMode.Reuse);
		if (!sceneAsset.IsValid())
		{
			Log.Error("Test scene not found:\n" + scenePath, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 89);
			EndTest(TestResult.Failed);
			return;
		}
		Node scene = sceneAsset.Instantiate(PackedScene.GenEditState.Disabled);
		if (!scene.IsValid())
		{
			Log.Error("Failed to instantiate test scene:\n" + scenePath, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 98);
			EndTest(TestResult.Failed);
		}
		else
		{
			_testSceneRoot = scene;
			AddChild(scene, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public void EndTest(TestResult result, bool shouldCloseGame = true)
	{
		if (HasTest())
		{
			if (_testSceneRoot.IsValid())
			{
				_testSceneRoot.QueueFree();
				_testSceneRoot = null;
			}
			_currentTest = null;
			if (shouldCloseGame)
			{
				Game.Quit((int)result);
			}
		}
	}

	public void CaptureScreenshot(string fileName)
	{
		CaptureScreenshotAsync(fileName);
	}

	public async Task CaptureScreenshotAsync(string fileName)
	{
		if (!HasTest() || string.IsNullOrEmpty(_cachedDataPath))
		{
			return;
		}
		await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
		ViewportTexture tex = GetViewport().GetTexture();
		if (tex == null)
		{
			Log.Error("Failed to capture screenshot: Viewport texture is null", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 149);
			return;
		}
		Image img = tex.GetImage();
		if (img == null)
		{
			Log.Error("Failed to capture screenshot: Failed to get image from viewport texture", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 157);
			return;
		}
		string filePath = _cachedDataPath + "/" + fileName + ".png";
		Error err = img.SavePng(filePath);
		if (err != Error.Ok)
		{
			Log.Error($"Failed to capture screenshot: Failed to save photo:\n{err} ({filePath})", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\tests\\TestRunner.cs", 166);
		}
	}

	public void StartPerformanceCapture()
	{
		PerformanceMonitorUIController.Create();
		PerformanceMonitorUIController.Instance.EnableMonitor(PerformanceMonitorType.TimeFps);
		PerformanceMonitorUIController.Instance.Start();
	}

	public void EndPerformanceCapture()
	{
		PerformanceMonitorUIController.Instance.Stop();
		string filePath = _cachedDataPath + "/Performance.json";
		PerformanceMonitorUIController.Instance.WriteToFile(filePath);
	}
}
