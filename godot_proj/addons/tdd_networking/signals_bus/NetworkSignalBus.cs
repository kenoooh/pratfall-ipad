#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;

public class NetworkSignalBus
{
	private static readonly Stack<List<Delegate>> BufferPool = new Stack<List<Delegate>>();

	private readonly Dictionary<Type, List<Delegate>> _subscribers = new Dictionary<Type, List<Delegate>>();

	public void Publish<T>(T signal) where T : struct
	{
		if (!_subscribers.TryGetValue(typeof(T), out var list))
		{
			return;
		}
		if (!BufferPool.TryPop(out var buffer))
		{
			buffer = new List<Delegate>(16);
		}
		try
		{
			buffer.AddRange(list);
			foreach (Action<T> item in buffer)
			{
				item(signal);
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		buffer.Clear();
		BufferPool.Push(buffer);
	}

	public void Subscribe<T>(Action<T> callback) where T : struct
	{
		if (!_subscribers.TryGetValue(typeof(T), out var list))
		{
			list = (_subscribers[typeof(T)] = new List<Delegate>());
		}
		list.Add(callback);
	}

	public void Unsubscribe<T>(Action<T> callback) where T : struct
	{
		if (_subscribers.TryGetValue(typeof(T), out var list))
		{
			list.Remove(callback);
		}
	}

	public void Clear()
	{
		_subscribers.Clear();
	}
}
