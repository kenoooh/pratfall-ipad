using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Godot;
using Godot.Collections;

public class Loader
{
	public static readonly Loader Instance = new Loader();

	private JobHandle _updateJob;

	private readonly Job.JobUpdate _update;

	private readonly List<LoaderTask> _tasks = new List<LoaderTask>(16);

	private readonly Godot.Collections.Array _progressArray = new Godot.Collections.Array { 0f };

	public int TaskCount => _tasks.Count;

	public Loader()
	{
		_update = Update;
	}

	public void Load<T>(string resourcePath, Action<T> onComplete, Action<string, float> onProgress = null, bool useSubthreads = false, ResourceLoader.CacheMode cacheMode = ResourceLoader.CacheMode.Reuse, string typeHint = "") where T : Resource
	{
		_tasks.Add(new LoaderTask<T>
		{
			ResourcePath = resourcePath,
			CompleteCallback = onComplete,
			ProgressCallback = onProgress,
			UseSubthreads = useSubthreads,
			CacheMode = cacheMode,
			TypeHint = typeHint
		});
		ResourceLoader.LoadThreadedRequest(resourcePath, typeHint, useSubthreads, cacheMode);
		StartUpdateJob();
	}

	public void ForceLoad(string resourcePath)
	{
		for (int i = _tasks.Count - 1; i >= 0; i--)
		{
			LoaderTask task = _tasks[i];
			if (task.ResourcePath == resourcePath)
			{
				CompleteTask(task);
				_tasks.RemoveAt(i);
			}
		}
	}

	private void StartUpdateJob()
	{
		if (!_updateJob.IsValid())
		{
			_updateJob = Job.Create(_update);
		}
	}

	private void EndUpdateJob()
	{
		if (_updateJob.IsValid())
		{
			_tasks.Clear();
			Job.Complete(ref _updateJob);
		}
	}

	private void Update(JobHandle job, double delta)
	{
		if (_tasks.Count == 0)
		{
			EndUpdateJob();
			return;
		}
		for (int i = _tasks.Count - 1; i >= 0; i--)
		{
			LoaderTask task = _tasks[i];
			ResourceLoader.ThreadLoadStatus status = ResourceLoader.LoadThreadedGetStatus(task.ResourcePath, _progressArray);
			if ((ulong)status <= 3uL)
			{
				switch ((int)status)
				{
				case 1:
					if (task.ProgressCallback != null)
					{
						UpdateProgress(task);
					}
					break;
				case 3:
					CompleteTask(task);
					_tasks.RemoveAt(i);
					break;
				case 0:
				case 2:
					CancelTask(task);
					_tasks.RemoveAt(i);
					break;
				}
			}
		}
	}

	private void UpdateProgress(LoaderTask task)
	{
		float progress = _progressArray[0].AsSingle();
		if (!Mathf.IsEqualApprox(progress, task.Progress))
		{
			task.Progress = progress;
			task.ProgressCallback(task.ResourcePath, progress);
		}
	}

	private void CompleteTask(LoaderTask task)
	{
		Resource result = ResourceLoader.LoadThreadedGet(task.ResourcePath);
		task.InvokeCompleteCallback(result);
	}

	private void CancelTask(LoaderTask task)
	{
		task.InvokeCompleteCallback(null);
	}

	public ReadOnlyCollection<LoaderTask> GetTasks()
	{
		return _tasks.AsReadOnly();
	}
}
