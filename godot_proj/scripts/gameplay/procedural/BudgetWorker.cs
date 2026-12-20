#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;

[GlobalClass]
public partial class BudgetWorker : Node, ILifecycleHandler
{
	public static BudgetWorker Instance;

	[Export(PropertyHint.None, "")]
	public float HighPrioBudgetInFrameTimeScale = 0.2f;

	[Export(PropertyHint.None, "")]
	public float NormalPrioBudgetInFrameTimeScale = 0.2f;

	private ConcurrentQueue<Action> _highPrioActions = new ConcurrentQueue<Action>();

	private ConcurrentQueue<Action> _normalPrioActions = new ConcurrentQueue<Action>();

	private BlockingCollection<Action> _threadActions = new BlockingCollection<Action>(new ConcurrentQueue<Action>());

	private BlockingCollection<Action> _parallelActions = new BlockingCollection<Action>(new ConcurrentQueue<Action>());

	private ReusableThread _thread;

	private readonly List<ReusableThread> _parallelThreads = new List<ReusableThread>();

	private double _currentTargetDeltaTime;

	private double _targetDeltaTimeTimer;

	private const int ParallelBacklogThreshold = 4;

	public double CurrentTargetDeltaTime => _currentTargetDeltaTime;

	public int GetActionCount()
	{
		return _normalPrioActions.Count;
	}

	public int GetHighPrioActionCount()
	{
		return _highPrioActions.Count;
	}

	public int GetThreadActionCount()
	{
		return _threadActions.Count + _parallelActions.Count;
	}

	public void OnReady()
	{
		Instance = this;
		_thread = new ReusableThread("BudgetWorker", ThreadPriority.Lowest);
		_thread.Start(delegate
		{
			ConsumeInThread(_threadActions);
		});
		int parallelThreads = GetParallelThreadCount();
		for (int i = 0; i < parallelThreads; i++)
		{
			ReusableThread thread = new ReusableThread($"BudgetWorkerParallel{i}", ThreadPriority.Lowest);
			thread.Start(delegate
			{
				ConsumeInThread(_parallelActions);
			});
			_parallelThreads.Add(thread);
		}
	}

	public void OnDestroy()
	{
		_threadActions.CompleteAdding();
		_parallelActions.CompleteAdding();
		_thread.Join();
		foreach (ReusableThread parallelThread in _parallelThreads)
		{
			parallelThread.Join();
		}
	}

	private static int GetParallelThreadCount()
	{
		return Math.Clamp(System.Environment.ProcessorCount / 4, 1, 4);
	}

	public static void SetGenerationThreadPriority()
	{
	}

	private static void ConsumeInThread(BlockingCollection<Action> actions)
	{
		SetGenerationThreadPriority();
		try
		{
			foreach (Action action in actions.GetConsumingEnumerable())
			{
				try
				{
					action();
				}
				catch (Exception ex)
				{
					Log.Error($"BudgetWorker action failed: {ex}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\procedural\\BudgetWorker.cs", 110);
					CrashReporter.CaptureException(ex);
				}
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (OperationCanceledException)
		{
		}
	}

	public void EnqueueInThread(Action action)
	{
		_threadActions.Add(action);
	}

	public void EnqueueParallel(Action action)
	{
		if (_parallelThreads.Count == 0 || _threadActions.Count < 4)
		{
			_threadActions.Add(action);
		}
		else
		{
			_parallelActions.Add(action);
		}
	}

	public void Enqueue(Action action, bool isHighPrio = false)
	{
		if (isHighPrio)
		{
			_highPrioActions.Enqueue(action);
		}
		else
		{
			_normalPrioActions.Enqueue(action);
		}
	}

	public static double GetTargetFPS()
	{
		if (DisplayServer.WindowGetVsyncMode() != DisplayServer.VSyncMode.Disabled)
		{
			return DisplayServer.ScreenGetRefreshRate();
		}
		int maxFps = Engine.MaxFps;
		if (maxFps > 0)
		{
			return maxFps;
		}
		return 60.0;
	}

	public override void _Process(double delta)
	{
		_targetDeltaTimeTimer += delta;
		if (_targetDeltaTimeTimer > 1.0)
		{
			_targetDeltaTimeTimer--;
			_currentTargetDeltaTime = 1.0 / GetTargetFPS();
			_currentTargetDeltaTime = Math.Min(_currentTargetDeltaTime, 0.05000000074505806);
		}
		long profileStart = ProcgenProfiler.Begin();
		ulong time = Time.GetTicksMsec();
		double actionBudgetHighInMs = (double)HighPrioBudgetInFrameTimeScale * CurrentTargetDeltaTime * 1000.0;
		double actionBudgetNormalInMs = (double)NormalPrioBudgetInFrameTimeScale * CurrentTargetDeltaTime * 1000.0;
		Action action;
		while ((double)(Time.GetTicksMsec() - time) < actionBudgetHighInMs && _highPrioActions.TryDequeue(out action))
		{
			action();
		}
		Action action2;
		while ((double)(Time.GetTicksMsec() - time) < actionBudgetNormalInMs && _normalPrioActions.TryDequeue(out action2))
		{
			action2();
		}
		ProcgenProfiler.End(ProcgenProfiler.Stage.BudgetMain, profileStart);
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
