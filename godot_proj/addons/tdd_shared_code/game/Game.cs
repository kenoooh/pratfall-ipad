using System;
using System.Threading.Tasks;
using Godot;

public static class Game
{
	public static Action<bool> OnPause;

	public static Action OnQuit;

	public static Node RootNode { get; private set; }

	public static bool IsReady { get; private set; }

	public static bool IsShuttingDown { get; private set; }

	public static GameConfig Config { get; private set; }

	public static GamePlatformBase Platform { get; private set; }

	public static GameVersion Version { get; private set; }

	public static bool IsRunningInEditor { get; private set; }

	public static bool IsRunningOnDesktop { get; private set; }

	public static bool IsRunningOnMobile { get; private set; }

	public static bool IsRunningOnConsole { get; private set; }

	public static void Start(Node rootNode, GameConfig gameConfig, Action onComplete = null)
	{
		if (IsReady)
		{
			return;
		}
		RootNode = rootNode;
		IsReady = true;
		Config = gameConfig;
		Version = new GameVersion();
		IsRunningInEditor = OS.HasFeature("editor");
		IsRunningOnMobile = OS.HasFeature("mobile");
		IsRunningOnConsole = OS.HasFeature("console");
		IsRunningOnDesktop = !IsRunningOnMobile && !IsRunningOnConsole;
		Log.Always("Launch args: " + string.Join("; ", SystemArguments.All), Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 60);
		Log.Always("System Info: " + HardwareInfo.GetSpecsString(), Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 61);
		Log.Always($"Current Time: {DateTime.Now:G}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 64);
		Log.Always($"Current Time UTC: {DateTime.UtcNow:G}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 65);
		SetupCoreSystems();
		PreSetup(delegate(bool preSetupSuccess)
		{
			if (preSetupSuccess)
			{
				Setup(delegate(bool setupSuccess)
				{
					if (setupSuccess)
					{
						SetupPlatformSystems();
						LocalizationManager.Instance.LoadUserLocalizations();
						Log.Always($"Setup completed: {Config.GameName} ({Version.GetVersion()}) - {Version.BuildNumber} build at {Version.BuildDate}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 85);
						int value = (Engine.PhysicsTicksPerSecond = ((Config.PhysicsFramesPerSecond > 0) ? Config.PhysicsFramesPerSecond : Platform.GetPhysicsFramesPerSecond()));
						Log.Always($"Setting Physics Frames Per Second to: {value}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 93);
						onComplete?.Invoke();
					}
					else
					{
						QuitImmediately(1);
					}
				});
			}
			else
			{
				QuitImmediately(1);
			}
		});
	}

	public static void Pause(bool paused)
	{
		if (RootNode.IsValid())
		{
			OnPause?.Invoke(paused);
			RootNode.GetTree().Paused = paused;
		}
	}

	public static async void Quit(int exitCode = 0, float delay = 0.5f)
	{
		try
		{
			Log.Always("Game is shutting down...", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 125);
			IsShuttingDown = true;
			Platform.ClearRichPresence();
			CrashReporter.SetEnabled(isEnabled: false);
			CrashReporter.Shutdown();
			OnQuit?.Invoke();
			Task task = Analytics.Shutdown();
			Task timeoutTask = Task.Delay(3000);
			await Task.WhenAny(task, timeoutTask);
			WaitJob.Create(delegate
			{
				Platform.Shutdown();
				if (RootNode.IsValid())
				{
					Log.Always("Game shutdown completed", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\Game.cs", 148);
					GameNotificationHandler.IsEnabled = false;
					RootNode.GetTree().Root.PropagateNotification(1006);
					RootNode.GetTree().Quit(exitCode);
				}
			}, delay);
		}
		catch
		{
		}
	}

	public static void QuitImmediately(int exitCode)
	{
		if (RootNode.IsValid())
		{
			RootNode.GetTree().Quit(exitCode);
		}
	}

	private static void SetupCoreSystems()
	{
		Log.Setup();
		ThreadHelper.InitFromMainThread();
		MainThreadDispatcher mainThreadDispatcher = new MainThreadDispatcher();
		mainThreadDispatcher.Name = new StringName("MainThreadDispatcher");
		RootNode.AddChild(mainThreadDispatcher, forceReadableName: false, Node.InternalMode.Disabled);
		GameNotificationHandler gameNotificationHandler = new GameNotificationHandler();
		gameNotificationHandler.Name = new StringName("GameNotificationHandler");
		RootNode.AddChild(gameNotificationHandler, forceReadableName: false, Node.InternalMode.Disabled);
		ThreadDispatcher threadDispatcher = new ThreadDispatcher();
		threadDispatcher.Name = new StringName("ThreadDispatcher");
		RootNode.AddChild(threadDispatcher, forceReadableName: false, Node.InternalMode.Disabled);
		GcManager gcManager = new GcManager();
		gcManager.Name = new StringName("GcManager");
		RootNode.AddChild(gcManager, forceReadableName: false, Node.InternalMode.Disabled);
		LocalizationManager localizationManager = new LocalizationManager();
		localizationManager.Name = new StringName("LocalizationManager");
		RootNode.AddChild(localizationManager, forceReadableName: false, Node.InternalMode.Disabled);
		LifecycleManager lifecycleManager = new LifecycleManager();
		lifecycleManager.Name = new StringName("LifecycleManager");
		RootNode.AddChild(lifecycleManager, forceReadableName: false, Node.InternalMode.Disabled);
		JobManager jobManager = new JobManager();
		jobManager.Name = new StringName("JobManager");
		RootNode.AddChild(jobManager, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static void SetupPlatformSystems()
	{
		InputManager inputManager = new InputManager();
		inputManager.Name = new StringName("InputManager");
		RootNode.AddChild(inputManager, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private static void PreSetup(Action<bool> onComplete)
	{
		Platform = GamePlatformInit.GetPlatform();
		bool num = Platform.Init();
		Platform.ApplyHardwareModelOverrideFromCommandLine();
		Platform.GetPerformanceClass(out var _);
		if (num)
		{
			Platform.PreSetup(onComplete);
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	private static void Setup(Action<bool> onComplete)
	{
		Platform.Setup(delegate(bool success)
		{
			if (Platform.IsMobile())
			{
				IsRunningOnMobile = true;
			}
			if (Platform.IsConsole())
			{
				IsRunningOnConsole = true;
			}
			onComplete?.Invoke(success);
		});
	}
}
