using System;
using Godot;

public class LerpJob : Job
{
	private static readonly ObjectPool<LerpJob> JobPool = new ObjectPool<LerpJob>(16);

	private double _duration;

	private double _currentTime;

	private Action<LerpJob, float> _update;

	public static JobHandle Create(Action<LerpJob, float> update, JobComplete complete, double duration, JobCancel cancel = null)
	{
		LerpJob lerpJob = JobPool.Get();
		lerpJob.JobCompleteCallback = complete;
		lerpJob._duration = duration;
		lerpJob._currentTime = 0.0;
		lerpJob._update = update;
		lerpJob.JobCancelCallback = cancel;
		lerpJob.JobUpdateCallback = lerpJob.Wait;
		return lerpJob.AddJob();
	}

	private void Wait(JobHandle job, double delta)
	{
		_currentTime += delta;
		_update(this, Mathf.Clamp((float)(_currentTime / _duration), 0f, 1f));
		if (_currentTime >= _duration)
		{
			_update(this, 1f);
			Complete();
		}
	}

	protected override void ResetJob()
	{
		base.ResetJob();
		_duration = 0.0;
		_currentTime = 0.0;
		_update = null;
	}

	public override void OnRemovedFromQueue()
	{
		JobPool.Return(this);
	}

	public override string ToString()
	{
		return $"{GetType()} - Id: {Handle.Id} - In Queue: {IsInQueue} - Duration: {_duration} - Current Time: {_currentTime} - Owner: {GetOwnerName()}";
	}

	public static ObjectPool<LerpJob> GetLerpJobPool()
	{
		return JobPool;
	}
}
