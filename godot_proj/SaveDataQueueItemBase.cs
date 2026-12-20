using System;

public abstract class SaveDataQueueItemBase
{
	private Action _onComplete;

	public void Start(Action onComplete)
	{
		_onComplete = onComplete;
		Process();
	}

	protected void Complete()
	{
		_onComplete();
	}

	protected abstract void Process();
}
