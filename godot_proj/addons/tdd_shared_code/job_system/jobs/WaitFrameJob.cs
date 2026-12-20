using Godot;

public class WaitFrameJob : Job
{
	private static readonly ObjectPool<WaitFrameJob> JobPool = new ObjectPool<WaitFrameJob>(16);

	private ulong _startFrame;

	private ulong _frameCount;

	public static JobHandle Create(JobComplete complete, ulong frameCount, JobCancel cancel = null)
	{
		WaitFrameJob waitFrameJob = JobPool.Get();
		waitFrameJob.JobCompleteCallback = complete;
		waitFrameJob._frameCount = frameCount;
		waitFrameJob.JobCancelCallback = cancel;
		waitFrameJob.JobUpdateCallback = waitFrameJob.Wait;
		waitFrameJob._startFrame = Engine.GetProcessFrames();
		return waitFrameJob.AddJob();
	}

	private void Wait(JobHandle job, double delta)
	{
		ulong frames = Engine.GetProcessFrames() - _startFrame;
		if ((frames != 0L || delta != 0.0 || _frameCount != 0L) && frames >= _frameCount)
		{
			Complete();
		}
	}

	protected override void ResetJob()
	{
		base.ResetJob();
		_startFrame = 0uL;
		_frameCount = 0uL;
	}

	public override void OnRemovedFromQueue()
	{
		JobPool.Return(this);
	}

	public override string ToString()
	{
		return $"{GetType()} - Id: {Handle.Id} - In Queue: {IsInQueue} - Wait Count: {_frameCount} - Owner: {GetOwnerName()}";
	}

	public static ObjectPool<WaitFrameJob> GetWaitFrameJobPool()
	{
		return JobPool;
	}
}
