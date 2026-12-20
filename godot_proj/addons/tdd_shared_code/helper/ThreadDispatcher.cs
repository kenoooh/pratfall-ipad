#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using System.Threading;
using Godot;

public partial class ThreadDispatcher : Node
{
	public static ThreadDispatcher Instance;

	private BlockingCollection<Action> _threadActions = new BlockingCollection<Action>(new ConcurrentQueue<Action>());

	private Thread _thread;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		_thread = new Thread(OnUpdateInThread);
		_thread.Priority = ThreadPriority.Lowest;
		_thread.IsBackground = true;
		_thread.Start();
	}

	public override void _Notification(int what)
	{
		if ((long)what == 1)
		{
			_threadActions.CompleteAdding();
			_thread.Join();
		}
	}

	private void OnUpdateInThread()
	{
		try
		{
			foreach (Action item in _threadActions.GetConsumingEnumerable())
			{
				item();
			}
		}
		catch (ObjectDisposedException exception)
		{
			CrashReporter.CaptureException(exception);
		}
		catch (OperationCanceledException exception2)
		{
			CrashReporter.CaptureException(exception2);
		}
	}

	public void Enqueue(Action action)
	{
		_threadActions.Add(action);
	}
}
