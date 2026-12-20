using System;
using Godot;

public abstract class LoaderTask : IPooledObject
{
	public string ResourcePath;

	public string TypeHint;

	public bool UseSubthreads;

	public ResourceLoader.CacheMode CacheMode;

	public float Progress;

	public Action<string, float> ProgressCallback;

	public bool IsInPool { get; set; }

	public abstract void InvokeCompleteCallback(object result);

	public override string ToString()
	{
		return $"LoaderTask: {ResourcePath}, Hint: {TypeHint}, Use Subthreads: {UseSubthreads}, Cached Mode: {CacheMode}";
	}

	public virtual void OnReturn()
	{
		ResourcePath = null;
		TypeHint = null;
		UseSubthreads = false;
		CacheMode = ResourceLoader.CacheMode.Reuse;
		Progress = 0f;
		ProgressCallback = null;
	}
}
public class LoaderTask<T> : LoaderTask where T : Resource
{
	public Action<T> CompleteCallback;

	public override void InvokeCompleteCallback(object result)
	{
		CompleteCallback?.Invoke(result as T);
	}

	public override void OnReturn()
	{
		base.OnReturn();
		CompleteCallback = null;
	}
}
