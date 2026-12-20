using System;
using System.Diagnostics;

public struct PerfTimeTracker : IDisposable
{
	private readonly long _time;

	private readonly Action<PerfTimeTracker> _onDispose;

	public long ElapsedTicks => Stopwatch.GetTimestamp() - _time;

	public TimeSpan ElapsedTime => TimeSpan.FromTicks((long)((double)ElapsedTicks * (10000000.0 / (double)Stopwatch.Frequency)));

	public PerfTimeTracker()
	{
		_time = Stopwatch.GetTimestamp();
		_onDispose = null;
	}

	public PerfTimeTracker(Action<PerfTimeTracker> onDispose)
	{
		_time = Stopwatch.GetTimestamp();
		_onDispose = onDispose;
	}

	public void WriteToLog()
	{
	}

	public void WriteToLog(string prefix)
	{
	}

	public void Dispose()
	{
		_onDispose?.Invoke(this);
	}
}
