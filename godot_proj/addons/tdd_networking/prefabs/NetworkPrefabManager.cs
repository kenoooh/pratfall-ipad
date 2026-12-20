#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using Godot;
using Godot.Collections;

public class NetworkPrefabManager
{
	public static readonly StringName NetworkPrefabsConfigPath = new StringName("res://data/network/network_prefabs.tres");

	private bool _isPreloading;

	private bool _isPreloadComplete;

	private NetworkPrefabsConfig _config;

	public bool IsPreloadComplete
	{
		get
		{
			if (_isPreloadComplete)
			{
				return _config.IsValid();
			}
			return false;
		}
	}

	public void PreloadData(bool prespawnPrefabs, Action onComplete = null)
	{
		if (_isPreloading || IsPreloadComplete)
		{
			return;
		}
		_isPreloading = true;
		LoadData(delegate
		{
			if (prespawnPrefabs && _config.IsValid())
			{
				PrespawnPrefabs(_config, delegate
				{
					_isPreloading = false;
					_isPreloadComplete = true;
					onComplete?.Invoke();
				});
			}
			else
			{
				_isPreloading = false;
				_isPreloadComplete = true;
				onComplete?.Invoke();
			}
		});
	}

	public void LoadData(Action onLoaded)
	{
		if (_config.IsValid() || !Game.Platform.UseThreadedResourceLoading())
		{
			EnsureDataIsLoaded();
			onLoaded?.Invoke();
			return;
		}
		Loader.Instance.Load(NetworkPrefabsConfigPath, delegate(NetworkPrefabsConfig config)
		{
			if (config.IsValid() && !_config.IsValid())
			{
				_config = config;
				_config.EnsureResourceNameIsSet();
			}
			EnsureDataIsLoaded();
			onLoaded?.Invoke();
		}, null, useSubthreads: false, ResourceLoader.CacheMode.Reuse);
	}

	public void EnsureDataIsLoaded()
	{
		if (!_config.IsValid())
		{
			_config = ResourceLoader.Load<NetworkPrefabsConfig>(NetworkPrefabsConfigPath, null, ResourceLoader.CacheMode.Reuse);
			if (!_config.IsValid())
			{
				Log.Error("Failed to load network prefabs config", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabManager.cs", 84);
			}
			else
			{
				_config.EnsureResourceNameIsSet();
			}
		}
	}

	public NetworkPrefabsConfigItem GetPrefab(byte index)
	{
		EnsureDataIsLoaded();
		Array<NetworkPrefabsConfigItem> prefabs = _config.Prefabs;
		if (index < prefabs.Count)
		{
			return prefabs[index];
		}
		return null;
	}

	public int GetPrefabIndex(PackedScene packedPrefab)
	{
		if (!packedPrefab.IsValid())
		{
			Log.Error("Invalid prefab", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabManager.cs", 106);
			return -1;
		}
		EnsureDataIsLoaded();
		if (!_config.IsValid())
		{
			return -1;
		}
		Array<NetworkPrefabsConfigItem> prefabs = _config.Prefabs;
		int count = prefabs.Count;
		string packedPrefabPath = null;
		for (int i = 0; i < count; i++)
		{
			NetworkPrefabsConfigItem prefab = prefabs[i];
			if (prefab.IsValid() && ComparePackedScenes(prefab, packedPrefab, ref packedPrefabPath))
			{
				return i;
			}
		}
		Log.Error("Failed to find prefab in prefab config:\n" + packedPrefab.ResourcePath, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabManager.cs", 130);
		return -1;
	}

	public NetworkPrefabInstantiateResult InstantiateNetworkPrefab(byte prefabIndex)
	{
		NetworkPrefabsConfigItem networkPrefabItem = GetPrefab(prefabIndex);
		PackedScene prefab = (networkPrefabItem.IsValid() ? networkPrefabItem.GetOrLoadPrefab() : null);
		if (!prefab.IsValid())
		{
			Log.Error($"Failed to find prefab with index:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabManager.cs", 141);
			return NetworkPrefabInstantiateResult.Invalid;
		}
		return new NetworkPrefabInstantiateResult
		{
			SpawnedNode = prefab.Instantiate(PackedScene.GenEditState.Disabled),
			PrefabName = networkPrefabItem.Name,
			NetworkComponentChildIndex = networkPrefabItem.NetworkComponentChildIndex
		};
	}

	private static bool ComparePackedScenes(NetworkPrefabsConfigItem config, PackedScene prefab, ref string prefabPath)
	{
		if (config.Prefab == prefab)
		{
			return true;
		}
		if (prefabPath == null)
		{
			prefabPath = prefab.ResourcePath;
		}
		return config.Path == prefabPath;
	}

	private static void PrespawnPrefabs(NetworkPrefabsConfig config, Action onComplete = null)
	{
		foreach (NetworkPrefabsConfigItem prefab in config.Prefabs)
		{
			FrameBudgetTaskRunner.AssetLoader.Add(delegate
			{
				if (prefab.IsValid() && prefab.ShouldPreload && prefab.Prefab.IsValid())
				{
					LifecycleHelper.BlockAllNotifications = true;
					try
					{
						Node node = prefab.Prefab.Instantiate(PackedScene.GenEditState.Disabled);
						if (node.IsValid())
						{
							node.Free();
						}
					}
					catch (Exception exception)
					{
						CrashReporter.CaptureException(exception);
					}
					LifecycleHelper.BlockAllNotifications = false;
				}
			});
		}
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			onComplete?.Invoke();
		});
	}
}
