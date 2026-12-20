using System;
using System.Threading;

public sealed class ReusableThread
{
	private readonly string _name;

	private readonly ThreadPriority _priority;

	private Thread _thread;

	public ReusableThread(string name, ThreadPriority priority = ThreadPriority.Normal)
	{
		_name = name;
		_priority = priority;
	}

	public void Start(Action body)
	{
		_thread = new Thread((ThreadStart)delegate
		{
			body();
		});
		_thread.Name = _name;
		_thread.Priority = _priority;
		_thread.IsBackground = true;
		_thread.Start();
	}

	public void Join()
	{
		_thread?.Join();
		_thread = null;
	}
}
