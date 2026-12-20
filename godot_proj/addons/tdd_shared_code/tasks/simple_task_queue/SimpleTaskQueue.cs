#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;

public sealed class SimpleTaskQueue
{
	private readonly Queue<ITaskQueueItem> _tasks;

	private ITaskQueueItem _current;

	private bool _isExecuting;

	private bool _isPumping;

	private int _token;

	public SimpleTaskQueue()
	{
		_tasks = new Queue<ITaskQueueItem>();
	}

	public SimpleTaskQueue(int capacity)
	{
		_tasks = new Queue<ITaskQueueItem>(capacity);
	}

	public void Add(ITaskQueueItem item)
	{
		_tasks.Enqueue(item);
		Pump();
	}

	public void Clear()
	{
		_token++;
		_current?.Cancel();
		_current = null;
		_isExecuting = false;
		_tasks.Clear();
	}

	private void Pump()
	{
		if (_isExecuting || _isPumping)
		{
			return;
		}
		_isPumping = true;
		try
		{
			while (!_isExecuting && _tasks.Count > 0)
			{
				_isExecuting = true;
				_current = _tasks.Dequeue();
				TaskHandle handle = new TaskHandle(this, _token);
				try
				{
					_current.Start(in handle);
				}
				catch (Exception exception)
				{
					CrashReporter.CaptureException(exception);
					CompleteInternal(_token);
				}
			}
		}
		finally
		{
			_isPumping = false;
		}
	}

	internal void CompleteInternal(int token)
	{
		if (token == _token && _isExecuting)
		{
			_isExecuting = false;
			_current = null;
			Pump();
		}
	}
}
