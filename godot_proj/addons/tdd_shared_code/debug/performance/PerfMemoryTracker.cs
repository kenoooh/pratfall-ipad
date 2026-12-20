using System;

public struct PerfMemoryTracker : IDisposable
{
	private readonly long _memory;

	private readonly Action<PerfMemoryTracker> _onDispose;

	public long AllocatedBytes => GC.GetAllocatedBytesForCurrentThread() - _memory;

	public PerfMemoryTracker()
	{
		_memory = GC.GetAllocatedBytesForCurrentThread();
		_onDispose = null;
	}

	public PerfMemoryTracker(Action<PerfMemoryTracker> onDispose)
	{
		_memory = GC.GetAllocatedBytesForCurrentThread();
		_onDispose = onDispose;
	}

	public void WriteToLog()
	{
		_ = AllocatedBytes;
	}

	public void WriteToLog(string prefix)
	{
		_ = AllocatedBytes;
	}

	public void Dispose()
	{
		_onDispose?.Invoke(this);
	}
}
