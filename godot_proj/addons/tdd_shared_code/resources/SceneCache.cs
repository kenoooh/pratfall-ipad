using System.Collections.Generic;
using Godot;

public static class SceneCache
{
	public static readonly Dictionary<string, PackedScene> CachedScenes = new Dictionary<string, PackedScene>();

	public static T CreateInstanceFromScene<T>(string path) where T : Node
	{
		try
		{
			if (!CachedScenes.TryGetValue(path, out var cachedScene) || !cachedScene.IsValid())
			{
				cachedScene = ResourceLoader.Load<PackedScene>(path, null, ResourceLoader.CacheMode.Reuse);
				CachedScenes[path] = cachedScene;
			}
			if (cachedScene.IsValid())
			{
				return cachedScene.Instantiate<T>(PackedScene.GenEditState.Disabled);
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static void Clear()
	{
		CachedScenes.Clear();
	}
}
