using System;
using System.Collections.Generic;

public class TaskQueue
{
	private static ObjectPool<TaskGroup> _taskPool;

	public double DeltaTimeMultiplier = 1.0;

	private readonly TaskQueueUpdateMode _updateMode;

	private JobHandle _updateJob;

	private readonly Job.JobUpdate _update;

	private readonly Queue<TaskGroup> _taskGroups = new Queue<TaskGroup>();

	public int Count => _taskGroups.Count;

	public TaskQueue(TaskQueueUpdateMode updateMode = TaskQueueUpdateMode.Job)
	{
		_updateMode = updateMode;
		if (_updateMode == TaskQueueUpdateMode.Job)
		{
			_update = delegate(JobHandle _, double delta)
			{
				UpdateQueue(delta);
			};
		}
		if (_taskPool == null)
		{
			_taskPool = new ObjectPool<TaskGroup>(16);
		}
	}

	public void Add(Func<double, bool> task)
	{
		TaskGroup group = GetTaskGroup(isParallel: false);
		group.Tasks.Add(task);
		_taskGroups.Enqueue(group);
		StartUpdateJob();
	}

	public void Add(Func<double, bool> task0, Func<double, bool> task1)
	{
		TaskGroup group = GetTaskGroup(isParallel: true);
		group.Tasks.Add(task0);
		group.Tasks.Add(task1);
		_taskGroups.Enqueue(group);
		StartUpdateJob();
	}

	public void Add(Func<double, bool> task0, Func<double, bool> task1, Func<double, bool> task2)
	{
		TaskGroup group = GetTaskGroup(isParallel: true);
		group.Tasks.Add(task0);
		group.Tasks.Add(task1);
		group.Tasks.Add(task2);
		_taskGroups.Enqueue(group);
		StartUpdateJob();
	}

	public void AddTaskGroup(TaskGroup group)
	{
		_taskGroups.Enqueue(group);
		StartUpdateJob();
	}

	public void Clear()
	{
		while (_taskGroups.Count > 0)
		{
			_taskPool.Return(_taskGroups.Dequeue());
		}
		EndUpdateJob();
	}

	private TaskGroup GetTaskGroup(bool isParallel)
	{
		TaskGroup taskGroup = _taskPool.Get();
		taskGroup.IsParallel = isParallel;
		return taskGroup;
	}

	public void UpdateQueue(double delta)
	{
		if (_taskGroups.Count == 0)
		{
			EndUpdateJob();
			return;
		}
		delta *= DeltaTimeMultiplier;
		TaskGroup currentGroup = _taskGroups.Peek();
		if (currentGroup.IsParallel)
		{
			for (int i = currentGroup.Tasks.Count - 1; i >= 0; i--)
			{
				bool done = currentGroup.Tasks[i](delta);
				if (IsGroupRemoved(currentGroup))
				{
					return;
				}
				if (done)
				{
					currentGroup.Tasks.RemoveAt(i);
				}
			}
			if (currentGroup.Tasks.Count == 0)
			{
				_taskGroups.Dequeue();
				_taskPool.Return(currentGroup);
			}
		}
		else
		{
			bool done2 = currentGroup.Tasks[0](delta);
			if (!IsGroupRemoved(currentGroup) && done2)
			{
				_taskGroups.Dequeue();
				_taskPool.Return(currentGroup);
			}
		}
	}

	private bool IsGroupRemoved(TaskGroup group)
	{
		if (_taskGroups.Count != 0)
		{
			return _taskGroups.Peek() != group;
		}
		return true;
	}

	private void StartUpdateJob()
	{
		if (_updateMode == TaskQueueUpdateMode.Job && !_updateJob.IsValid())
		{
			_updateJob = Job.Create(_update);
		}
	}

	private void EndUpdateJob()
	{
		if (_updateMode == TaskQueueUpdateMode.Job && _updateJob.IsValid())
		{
			while (_taskGroups.Count > 0)
			{
				TaskGroup group = _taskGroups.Dequeue();
				_taskPool.Return(group);
			}
			Job.Complete(ref _updateJob);
		}
	}

	public static ObjectPool<TaskGroup> GetTaskGroupPool()
	{
		return _taskPool;
	}
}
