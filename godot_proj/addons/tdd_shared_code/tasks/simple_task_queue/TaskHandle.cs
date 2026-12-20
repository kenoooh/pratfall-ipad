public readonly struct TaskHandle
{
	private readonly SimpleTaskQueue _queue;

	private readonly int _token;

	internal TaskHandle(SimpleTaskQueue queue, int token)
	{
		_queue = queue;
		_token = token;
	}

	public void Complete()
	{
		_queue?.CompleteInternal(_token);
	}
}
