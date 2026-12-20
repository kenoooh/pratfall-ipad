#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using System.Diagnostics;

public class FrameBudgetTaskRunner
{
	private readonly double _timeBudgetMs;

	private readonly ConcurrentQueue<Action> _tasks = new ConcurrentQueue<Action>();

	private readonly Stopwatch _stopwatch = new Stopwatch();

	private volatile bool _breakRequested;

	private readonly object _startLock = new object();

	private JobHandle _updateJob;

	private readonly Job.JobUpdate _update;

	public static FrameBudgetTaskRunner AssetLoader { get; } = new FrameBudgetTaskRunner(12.0);

	public FrameBudgetTaskRunner(double timeBudgetMs = 2.0)
	{
		_timeBudgetMs = timeBudgetMs;
		_update = UpdateQueue;
	}

	public void Add(Action task)
	{
		_tasks.Enqueue(task);
		StartUpdateJob();
	}

	public void Clear()
	{
		_tasks.Clear();
		StopUpdate();
	}

	public void StartUpdateJob()
	{
		if (_updateJob.IsValid())
		{
			return;
		}
		lock (_startLock)
		{
			if (!_updateJob.IsValid())
			{
				_updateJob = Job.Create(_update);
			}
		}
	}

	public void StopUpdate()
	{
		if (_updateJob.IsValid())
		{
			Job.Complete(ref _updateJob);
		}
	}

	public void RequestBreak()
	{
		_breakRequested = true;
	}

	public int GetTaskCount()
	{
		return _tasks.Count;
	}

	private void UpdateQueue(JobHandle job, double delta)
	{
		if (_tasks.Count == 0)
		{
			StopUpdate();
			return;
		}
		_stopwatch.Restart();
		_breakRequested = false;
		int initialCount = _tasks.Count;
		for (int i = 0; i < initialCount; i++)
		{
			if (_stopwatch.Elapsed.TotalMilliseconds >= _timeBudgetMs)
			{
				break;
			}
			if (_breakRequested)
			{
				break;
			}
			if (!_tasks.TryDequeue(out var task))
			{
				break;
			}
			try
			{
				task?.Invoke();
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
	}
}
