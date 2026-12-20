using Godot;

public struct NetworkPrefabInstantiateResult
{
	public static readonly NetworkPrefabInstantiateResult Invalid = new NetworkPrefabInstantiateResult
	{
		SpawnedNode = null,
		PrefabName = null,
		NetworkComponentChildIndex = -1
	};

	public Node SpawnedNode;

	public string PrefabName;

	public int NetworkComponentChildIndex;
}
