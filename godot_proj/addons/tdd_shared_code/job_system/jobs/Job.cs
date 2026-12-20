using Godot;

public class Job : IPooledObject
{
	public delegate void JobUpdate(JobHandle job, double delta);

	public delegate void JobComplete(JobHandle job);

	public delegate void JobCancel(JobHandle job);

	private static readonly ObjectPool<Job> JobPool = new ObjectPool<Job>(16);

	public JobHandle Handle;

	public JobUpdate JobUpdateCallback;

	public JobComplete JobCompleteCallback;

	public JobCancel JobCancelCallback;

	public bool IsInQueue;

	public bool IsInPool { get; set; }

	public static JobHandle Create(JobUpdate update, JobComplete complete = null, JobCancel cancel = null)
	{
		Job job = JobPool.Get();
		job.JobUpdateCallback = update;
		job.JobCompleteCallback = complete;
		job.JobCancelCallback = cancel;
		return job.AddJob();
	}

	protected JobHandle AddJob()
	{
		return JobManager.Instance.AddJob(this);
	}

	protected void Complete()
	{
		JobManager.Instance.CompleteJob(this);
	}

	protected void Cancel()
	{
		JobManager.Instance.CancelJob(this);
	}

	public virtual void OnRemovedFromQueue()
	{
		JobPool.Return(this);
	}

	protected virtual void ResetJob()
	{
		Handle = JobHandle.Invalid;
		JobUpdateCallback = null;
		JobCompleteCallback = null;
		JobCancelCallback = null;
		IsInQueue = false;
	}

	public override string ToString()
	{
		return $"{GetType()} - Id: {Handle.Id} - In Queue: {IsInQueue} - Owner: {GetOwnerName()}";
	}

	protected string GetOwnerName()
	{
		if (JobUpdateCallback != null && GetTargetName(JobUpdateCallback.Target, out var updateTarget))
		{
			return updateTarget;
		}
		if (JobCompleteCallback != null && GetTargetName(JobCompleteCallback.Target, out var completeTarget))
		{
			return completeTarget;
		}
		if (JobCancelCallback != null && GetTargetName(JobCancelCallback.Target, out var cancelTarget))
		{
			return cancelTarget;
		}
		return null;
	}

	private bool GetTargetName(object target, out string name)
	{
		if (target != null)
		{
			if (!(target is GodotObject godotObject))
			{
				if (target is Job)
				{
					goto IL_0021;
				}
			}
			else if (!godotObject.IsValid())
			{
				goto IL_0021;
			}
			name = target.ToString();
			return true;
		}
		goto IL_0021;
		IL_0021:
		name = null;
		return false;
	}

	public void OnReturn()
	{
		ResetJob();
	}

	public static void Complete(ref JobHandle handle)
	{
		JobManager.Instance.CompleteJob(ref handle);
	}

	public static void Cancel(ref JobHandle handle)
	{
		JobManager.Instance.CancelJob(ref handle);
	}

	public static ObjectPool<Job> GetJobPool()
	{
		return JobPool;
	}
}
