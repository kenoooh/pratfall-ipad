#define QH_CRASH_REPORTER_ENABLED
using System;
using System.IO;
using Godot;
using Godot.Collections;

[Tool]
[GlobalClass]
public partial class NetworkPrefabsConfig : Resource, IPreBuildCallback
{
	[Export(PropertyHint.None, "")]
	public Array<NetworkPrefabsConfigItem> Prefabs;

	[Export(PropertyHint.None, "")]
	public string[] IgnorePreloadList;

	[Export(PropertyHint.None, "")]
	public string[] LoadOnDemandList;

	public NetworkPrefabsConfigItem GetPrefab(PackedScene prefab)
	{
		if (Prefabs == null)
		{
			return null;
		}
		foreach (NetworkPrefabsConfigItem item in Prefabs)
		{
			if (item != null)
			{
				if (item.Prefab == prefab)
				{
					return item;
				}
				if (!item.Prefab.IsValid() && !string.IsNullOrEmpty(item.Path) && item.Path == prefab.ResourcePath)
				{
					return item;
				}
			}
		}
		return null;
	}

	public void EnsureResourceNameIsSet()
	{
		if (Prefabs == null)
		{
			return;
		}
		foreach (NetworkPrefabsConfigItem prefab in Prefabs)
		{
			try
			{
				if (string.IsNullOrEmpty(prefab.ResourceName))
				{
					prefab.ResourceName = Path.GetFileNameWithoutExtension(prefab.ResourcePath);
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
	}
}
