using System;
using System.Collections.Generic;
using Godot;

[Tool]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/resource_group.svg")]
public partial class ResourceGroup : Resource
{
	[Export(PropertyHint.Dir, "")]
	public string OverrideBaseFolder;

	[Export(PropertyHint.None, "")]
	public string[] Includes = new string[1] { "*" };

	[Export(PropertyHint.None, "")]
	public string[] Excludes;

	[ExportGroup("Generated", "")]
	[Export(PropertyHint.None, "")]
	public string[] Paths;

	public T Load<T>(int index) where T : Resource
	{
		if (Paths == null || index < 0 || index >= Paths.Length)
		{
			return null;
		}
		return ResourceLoader.Load<T>(Paths[index], null, ResourceLoader.CacheMode.Reuse);
	}

	public T[] LoadAll<T>() where T : Resource
	{
		if (Paths == null)
		{
			return null;
		}
		int length = Paths.Length;
		T[] assets = new T[length];
		for (int i = 0; i < length; i++)
		{
			assets[i] = ResourceLoader.Load<T>(Paths[i], null, ResourceLoader.CacheMode.Reuse);
		}
		return assets;
	}

	public int LoadAllNonAlloc<T>(List<T> assets) where T : Resource
	{
		if (Paths == null)
		{
			return 0;
		}
		int length = Paths.Length;
		for (int i = 0; i < length; i++)
		{
			assets.Add(ResourceLoader.Load<T>(Paths[i], null, ResourceLoader.CacheMode.Reuse));
		}
		return length;
	}

	public void LoadAll<T>(Action<int, T> onLoad) where T : Resource
	{
		if (Paths != null)
		{
			for (int i = 0; i < Paths.Length; i++)
			{
				onLoad(i, ResourceLoader.Load<T>(Paths[i], null, ResourceLoader.CacheMode.Reuse));
			}
		}
	}

	public void LoadAllInBackground<T>(Action<T[]> onComplete, bool useSubthreads = false, ResourceLoader.CacheMode cacheMode = ResourceLoader.CacheMode.Reuse) where T : Resource
	{
		if (Paths == null)
		{
			onComplete(null);
			return;
		}
		int count = 0;
		int length = Paths.Length;
		T[] assets = new T[length];
		for (int i = 0; i < length; i++)
		{
			int index = i;
			Loader.Instance.Load(Paths[i], delegate(T resource)
			{
				int num = count;
				count = num + 1;
				assets[index] = resource;
				if (count == assets.Length)
				{
					onComplete(assets);
				}
			}, null, useSubthreads, cacheMode);
		}
	}
}
