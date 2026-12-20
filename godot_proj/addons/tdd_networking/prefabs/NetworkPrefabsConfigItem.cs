#define INCLUDE_LOGGING
using Godot;

[Tool]
[GlobalClass]
public partial class NetworkPrefabsConfigItem : Resource
{
	[Export(PropertyHint.None, "")]
	public PackedScene Prefab;

	[Export(PropertyHint.None, "")]
	public int NetworkComponentChildIndex = -1;

	[Export(PropertyHint.None, "")]
	public string Name;

	[Export(PropertyHint.None, "")]
	public string Path;

	[Export(PropertyHint.None, "")]
	public bool ShouldPreload = true;

	[Export(PropertyHint.None, "")]
	public bool LoadOnDemand;

	private PackedScene _loadedPrefab;

	public PackedScene GetOrLoadPrefab()
	{
		if (Prefab.IsValid())
		{
			return Prefab;
		}
		if (_loadedPrefab.IsValid())
		{
			return _loadedPrefab;
		}
		if (string.IsNullOrEmpty(Path))
		{
			return null;
		}
		_loadedPrefab = ResourceLoader.Load<PackedScene>(Path, null, ResourceLoader.CacheMode.Reuse);
		if (!_loadedPrefab.IsValid())
		{
			Log.Error("Failed to load network prefab: " + Path, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabsConfigItem.cs", 32);
		}
		return _loadedPrefab;
	}
}
