#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Godot;

public partial class JobManager : Node, ILifecycleHandler
{
	public static JobManager Instance;

	private readonly List<Job> _jobQueue = new List<Job>(64);

	private uint _lastJobId;

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void OnReady()
	{
		base.ProcessPriority = 10000;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public override void _Process(double delta)
	{
		int count = _jobQueue.Count;
		for (int i = 0; i < _jobQueue.Count; i++)
		{
			Job job = _jobQueue[i];
			double jobDelta = ((i < count) ? delta : 0.0);
			if (job != null && job.IsInQueue)
			{
				if (job.JobUpdateCallback != null)
				{
					try
					{
						object target = job.JobUpdateCallback.Target;
						if (target is GodotObject godotObject)
						{
							if (godotObject.IsValid())
							{
								job.JobUpdateCallback(job.Handle, jobDelta);
								continue;
							}
							job.Handle = JobHandle.Invalid;
							job.IsInQueue = false;
						}
						else if (target != null)
						{
							job.JobUpdateCallback(job.Handle, jobDelta);
						}
					}
					catch (Exception exception)
					{
						CrashReporter.CaptureException(exception);
					}
				}
				else
				{
					CancelJob(job);
				}
			}
			else
			{
				_jobQueue.RemoveAt(i);
				if (i < count)
				{
					count--;
				}
				i--;
				job?.OnRemovedFromQueue();
			}
		}
	}

	public JobHandle AddJob(Job job)
	{
		_lastJobId++;
		job.Handle = new JobHandle(_lastJobId);
		job.IsInQueue = true;
		_jobQueue.Add(job);
		return job.Handle;
	}

	public void CancelJob(ref JobHandle handle)
	{
		if (handle.IsValid())
		{
			Job job = GetJob(handle);
			CancelJob(job);
			handle = JobHandle.Invalid;
		}
	}

	public void CompleteJob(ref JobHandle handle)
	{
		if (handle.IsValid())
		{
			Job job = GetJob(handle);
			CompleteJob(job);
			handle = JobHandle.Invalid;
		}
	}

	public void CancelJob(Job job)
	{
		if (job == null || !job.IsInQueue)
		{
			return;
		}
		if (job.JobCancelCallback != null)
		{
			try
			{
				object target = job.JobCancelCallback.Target;
				if (target is GodotObject godotObject)
				{
					if (godotObject.IsValid())
					{
						job.JobCancelCallback(job.Handle);
					}
				}
				else if (target != null)
				{
					job.JobCancelCallback(job.Handle);
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
		job.Handle = JobHandle.Invalid;
		job.IsInQueue = false;
	}

	public void CompleteJob(Job job)
	{
		if (job == null || !job.IsInQueue)
		{
			return;
		}
		if (job.JobCompleteCallback != null)
		{
			try
			{
				object target = job.JobCompleteCallback.Target;
				if (target is GodotObject godotObject)
				{
					if (godotObject.IsValid())
					{
						job.JobCompleteCallback(job.Handle);
					}
				}
				else if (target != null)
				{
					job.JobCompleteCallback(job.Handle);
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
		job.Handle = JobHandle.Invalid;
		job.IsInQueue = false;
	}

	public void ClearQueue()
	{
		for (int i = _jobQueue.Count - 1; i >= 0; i--)
		{
			Job.Cancel(ref _jobQueue[i].Handle);
		}
		foreach (Job job in _jobQueue)
		{
			if (job != null && !job.IsInQueue)
			{
				job.OnRemovedFromQueue();
			}
		}
		_jobQueue.Clear();
	}

	public bool IsInQueue(JobHandle handle)
	{
		if (!handle.IsValid())
		{
			return false;
		}
		foreach (Job item in _jobQueue)
		{
			if (item.Handle.Id == handle.Id)
			{
				return true;
			}
		}
		return false;
	}

	private Job GetJob(JobHandle handle)
	{
		if (!handle.IsValid())
		{
			return null;
		}
		foreach (Job job in _jobQueue)
		{
			if (job.Handle.Id == handle.Id)
			{
				return job;
			}
		}
		return null;
	}

	public uint GetLastJobId()
	{
		return _lastJobId;
	}

	public ReadOnlyCollection<Job> GetQueue()
	{
		return _jobQueue.AsReadOnly();
	}

	public int GetQueueCount()
	{
		return _jobQueue.Count;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
