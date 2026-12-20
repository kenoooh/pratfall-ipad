public class WaitJob : Job
{
	private static readonly ObjectPool<WaitJob> JobPool = new ObjectPool<WaitJob>(32);

	private double _waitTime;

	public static JobHandle Create(JobComplete complete, double waitTime, JobCancel cancel = null)
	{
		WaitJob waitJob = JobPool.Get();
		waitJob.JobCompleteCallback = complete;
		waitJob._waitTime = waitTime;
		waitJob.JobCancelCallback = cancel;
		waitJob.JobUpdateCallback = waitJob.Wait;
		return waitJob.AddJob();
	}

	private void Wait(JobHandle job, double delta)
	{
		_waitTime -= delta;
		if (_waitTime <= 0.0)
		{
			Complete();
		}
	}

	protected override void ResetJob()
	{
		base.ResetJob();
		_waitTime = 0.0;
	}

	public override void OnRemovedFromQueue()
	{
		JobPool.Return(this);
	}

	public override string ToString()
	{
		return $"{GetType()} - Id: {Handle.Id} - In Queue: {IsInQueue} - Wait Time: {_waitTime:F2} - Owner: {GetOwnerName()}";
	}

	public static ObjectPool<WaitJob> GetWaitJobPool()
	{
		return JobPool;
	}
}
