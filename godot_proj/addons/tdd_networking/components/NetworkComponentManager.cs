#define INCLUDE_LOGGING
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Godot;

public class NetworkComponentManager
{
	public delegate Node NetworkSpawnParentCallback();

	private ulong _lastSpawnId;

	private uint _lastRuntimeNetworkIdSequence;

	private readonly List<NetworkComponent> _networkComponents = new List<NetworkComponent>(256);

	private readonly Dictionary<uint, NetworkComponent> _networkComponentsById = new Dictionary<uint, NetworkComponent>(256);

	private readonly Dictionary<uint, ulong> _blockedNetworkIds = new Dictionary<uint, ulong>(256);

	private readonly List<uint> _tempBlockList = new List<uint>(32);

	private double _passedTimeSinceLastBlockCheck;

	private readonly List<NetworkComponent> _reparentingQueue = new List<NetworkComponent>(64);

	private readonly List<NetworkSpawnData> _spawns = new List<NetworkSpawnData>(64);

	private readonly List<NetworkSpawnData> _tempSpawns = new List<NetworkSpawnData>(64);

	private bool _isSortingRequested;

	private readonly Dictionary<uint, List<NetworkVarNode>> _pendingNodeReferences = new Dictionary<uint, List<NetworkVarNode>>();

	private readonly List<NetworkComponent> _registeredWithPendingReferences = new List<NetworkComponent>();

	public event NetworkSpawnParentCallback OnGetNetworkSpawnParent;

	public void Prepare()
	{
		Network.EventManager.OnNetworkEventReceived += OnOnNetworkEventReceived;
	}

	public void AddPendingNodeReference(NetworkId networkId, NetworkVarNode networkVar)
	{
		if (_pendingNodeReferences.Count > 512)
		{
			_pendingNodeReferences.Clear();
		}
		if (!_pendingNodeReferences.TryGetValue(networkId.Id, out var list))
		{
			list = new List<NetworkVarNode>(2);
			_pendingNodeReferences[networkId.Id] = list;
		}
		if (!list.Contains(networkVar))
		{
			list.Add(networkVar);
		}
	}

	public void ResolvePendingNodeReferences()
	{
		if (_registeredWithPendingReferences.Count == 0)
		{
			return;
		}
		for (int i = 0; i < _registeredWithPendingReferences.Count; i++)
		{
			NetworkComponent component = _registeredWithPendingReferences[i];
			if (!component.IsValid() || !_pendingNodeReferences.Remove(component.NetworkId.Id, out var vars))
			{
				continue;
			}
			foreach (NetworkVarNode item in vars)
			{
				item.ResolvePendingReference(component);
			}
		}
		_registeredWithPendingReferences.Clear();
	}

	public void Cleanup()
	{
		_pendingNodeReferences.Clear();
		_registeredWithPendingReferences.Clear();
		_lastSpawnId = 0uL;
		_lastRuntimeNetworkIdSequence = 0u;
		_blockedNetworkIds.Clear();
		_tempBlockList.Clear();
		_passedTimeSinceLastBlockCheck = 0.0;
		_reparentingQueue.Clear();
		_tempSpawns.Clear();
		_isSortingRequested = false;
		ClearSpawnData();
		DestroyAllNetworkComponents();
	}

	private void OnOnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 1)
		{
			NetworkId networkId = new NetworkId(eventData.GetEvent<NetworkComponentDestroyEvent>().Value);
			NetworkComponent networkComponent = GetNetworkComponent(networkId);
			if (networkComponent.IsValid())
			{
				networkComponent.Destroy();
			}
			Network.CacheManager.ClearCache(networkId);
		}
	}

	public void RegisterNetworkComponent(NetworkComponent networkComponent)
	{
		NetworkComponent existingComponent;
		if (!networkComponent.NetworkId.IsValid())
		{
			Log.Error($"Cannot register NetworkComponent with invalid NetworkId:\n{networkComponent}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 126);
		}
		else if (_networkComponentsById.TryGetValue(networkComponent.NetworkId.Id, out existingComponent) && existingComponent.IsValid() && existingComponent != networkComponent)
		{
			Log.Error($"Duplicate NetworkId registration detected:\nId: {networkComponent.NetworkId}\nExisting: {existingComponent}, vars: {existingComponent.Vars.Count}, type: {existingComponent.ObjectType}, prefab: {existingComponent.PrefabIndex}\nNew: {networkComponent}, vars: {networkComponent.Vars.Count}, type: {networkComponent.ObjectType}, prefab: {networkComponent.PrefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 133);
		}
		else
		{
			if (networkComponent.HasAuthority() && networkComponent.ObjectType == NetworkComponentType.Prefab)
			{
				_spawns.Add(new NetworkSpawnData
				{
					NetworkId = networkComponent.NetworkId,
					PrefabIndex = networkComponent.PrefabIndex,
					OwnerIndex = networkComponent.OwnerIndex.Value
				});
			}
			_lastSpawnId++;
			networkComponent.SetSpawnId(_lastSpawnId);
			_networkComponents.Add(networkComponent);
			_networkComponentsById[networkComponent.NetworkId.Id] = networkComponent;
			if (_pendingNodeReferences.ContainsKey(networkComponent.NetworkId.Id))
			{
				_registeredWithPendingReferences.Add(networkComponent);
			}
			_isSortingRequested = true;
		}
	}

	public void UnregisterNetworkComponent(NetworkComponent networkComponent)
	{
		_networkComponents.Remove(networkComponent);
		if (_networkComponentsById.TryGetValue(networkComponent.NetworkId.Id, out var registeredComponent) && registeredComponent == networkComponent)
		{
			_networkComponentsById.Remove(networkComponent.NetworkId.Id);
		}
		if (networkComponent.ObjectType == NetworkComponentType.Prefab)
		{
			_blockedNetworkIds[networkComponent.NetworkId.Id] = Time.GetTicksMsec() + Network.Config.NetworkIdBlockTimeInMs;
			RemoveSpawnData(networkComponent.NetworkId);
		}
	}

	public NetworkId GenerateNetworkId()
	{
		if (Network.LobbyManager.LocalLobbyMember == null)
		{
			Log.Error("Cannot generate NetworkId, lobby member is null", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 196);
			return NetworkId.Invalid;
		}
		byte memberIndex = Network.LobbyManager.LocalLobbyMember.Index;
		if (memberIndex <= 0 || (uint)memberIndex > 254u)
		{
			Log.Error($"Cannot generate NetworkId, invalid lobby member index:\n{memberIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 204);
			return NetworkId.Invalid;
		}
		byte ownerId = memberIndex;
		for (uint attempts = 0u; attempts < 8388607; attempts++)
		{
			_lastRuntimeNetworkIdSequence++;
			if (_lastRuntimeNetworkIdSequence == 0 || _lastRuntimeNetworkIdSequence > 8388607)
			{
				_lastRuntimeNetworkIdSequence = 1u;
			}
			NetworkId networkId = NetworkId.CreateRuntimeNetworkId(ownerId, _lastRuntimeNetworkIdSequence);
			if (IsNetworkIdAvailable(networkId))
			{
				return networkId;
			}
		}
		Log.Error($"Failed to generate unique NetworkId, runtime ID space exhausted for member:\n{ownerId}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 227);
		return NetworkId.Invalid;
	}

	private bool IsNetworkIdAvailable(NetworkId networkId)
	{
		if (!networkId.IsValid())
		{
			return false;
		}
		if (GetNetworkComponent(networkId).IsValid())
		{
			return false;
		}
		if (_blockedNetworkIds.TryGetValue(networkId.Id, out var until))
		{
			if (Time.GetTicksMsec() < until)
			{
				return false;
			}
			_blockedNetworkIds.Remove(networkId.Id);
		}
		return true;
	}

	public void CheckBlockedNetworkIds(double delta)
	{
		_passedTimeSinceLastBlockCheck += delta;
		if (_passedTimeSinceLastBlockCheck < Network.Config.NetworkIdBlockCheckInterval)
		{
			return;
		}
		_passedTimeSinceLastBlockCheck = 0.0;
		if (_blockedNetworkIds.Count == 0)
		{
			return;
		}
		ulong now = Time.GetTicksMsec();
		foreach (KeyValuePair<uint, ulong> entry in _blockedNetworkIds)
		{
			if (now >= entry.Value)
			{
				_tempBlockList.Add(entry.Key);
			}
		}
		foreach (uint id in _tempBlockList)
		{
			_blockedNetworkIds.Remove(id);
		}
		_tempBlockList.Clear();
	}

	public Dictionary<uint, ulong> GetBlockedNetworkIds()
	{
		return _blockedNetworkIds;
	}

	public NetworkSpawnResult SpawnNetworkPrefab(PackedScene prefab, Node parent = null)
	{
		NetworkId networkId = GenerateNetworkId();
		if (!networkId.IsValid())
		{
			return NetworkSpawnResult.Invalid;
		}
		byte ownerId = Network.LobbyManager.LocalLobbyMember.Index;
		int prefabIndex = Network.PrefabManager.GetPrefabIndex(prefab);
		return InternalSpawnNetworkPrefab(prefabIndex, networkId, ownerId, parent);
	}

	public NetworkSpawnResult InternalSpawnNetworkPrefab(int prefabIndex, NetworkId networkId, byte ownerIndex, Node parent = null)
	{
		if (prefabIndex < 0 || prefabIndex >= 255)
		{
			Log.Error($"Invalid prefab index:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 329);
			return NetworkSpawnResult.Invalid;
		}
		if (GetNetworkComponent(networkId).IsValid())
		{
			return NetworkSpawnResult.Invalid;
		}
		NetworkPrefabInstantiateResult result = Network.PrefabManager.InstantiateNetworkPrefab((byte)prefabIndex);
		return ConfigureNetworkPrefabAndAddToTree(prefabIndex, networkId, ownerIndex, result, parent);
	}

	public NetworkSpawnResult ConfigureNetworkPrefabAndAddToTree(int prefabIndex, NetworkId networkId, byte ownerIndex, NetworkPrefabInstantiateResult instantiateResult, Node parent = null)
	{
		if (instantiateResult.SpawnedNode.IsValid())
		{
			NetworkComponent networkComponent = null;
			if (instantiateResult.NetworkComponentChildIndex >= 0)
			{
				networkComponent = instantiateResult.SpawnedNode.GetChild(instantiateResult.NetworkComponentChildIndex) as NetworkComponent;
			}
			if (!networkComponent.IsValid())
			{
				networkComponent = instantiateResult.SpawnedNode.FindChildRecursive<NetworkComponent>();
			}
			if (!networkComponent.IsValid())
			{
				Log.Error($"Spawn failed, network prefab has no NetworkComponent:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 390);
				instantiateResult.SpawnedNode.Free();
				return NetworkSpawnResult.Invalid;
			}
			networkComponent.Configure(networkId, ownerIndex, (byte)prefabIndex, NetworkComponentType.Prefab);
			networkComponent.EnsureRootNode();
			networkComponent.RootNode.Name = new StringName(instantiateResult.PrefabName + "_" + networkId.Id);
			Node parentNode = parent;
			if (!parentNode.IsValid() && OnGetNetworkSpawnParent != null)
			{
				parentNode = OnGetNetworkSpawnParent();
			}
			if (!parentNode.IsValid())
			{
				parentNode = Network.Instance.GameRoot;
				if (!parentNode.IsValid())
				{
					Log.Error($"Spawn failed, no valid parent found for network prefab:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 420);
					if (networkComponent.IsValid())
					{
						networkComponent.Destroy();
					}
					return NetworkSpawnResult.Invalid;
				}
			}
			parentNode.AddChild(instantiateResult.SpawnedNode, forceReadableName: false, Node.InternalMode.Disabled);
			return new NetworkSpawnResult(instantiateResult.SpawnedNode, networkComponent);
		}
		Log.Error($"Prefab with id not found:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponentManager.cs", 437);
		return NetworkSpawnResult.Invalid;
	}

	public NetworkComponent GetNetworkComponent(NetworkId networkId)
	{
		if (!networkId.IsValid())
		{
			return null;
		}
		return _networkComponentsById.GetValueOrDefault(networkId.Id);
	}

	public bool GetNetworkComponent(NetworkId networkId, out NetworkComponent networkComponent)
	{
		networkComponent = null;
		if (!networkId.IsValid())
		{
			return false;
		}
		if (_networkComponentsById.TryGetValue(networkId.Id, out networkComponent))
		{
			return networkComponent.IsValid();
		}
		return false;
	}

	public List<NetworkComponent> GetNetworkComponents()
	{
		return _networkComponents;
	}

	public int GetNetworkComponentsWithoutOwner(List<NetworkComponent> networkObjects)
	{
		return GetNetworkComponentsForMember(byte.MaxValue, networkObjects);
	}

	public int GetNetworkComponentsForMember(byte memberIndex, List<NetworkComponent> networkObjects)
	{
		int count = 0;
		foreach (NetworkComponent networkObject in _networkComponents)
		{
			if ((byte)networkObject.OwnerIndex == memberIndex)
			{
				networkObjects.Add(networkObject);
				count++;
			}
		}
		return count;
	}

	public void DestroyAllNetworkComponents()
	{
		for (int i = _networkComponents.Count - 1; i >= 0; i--)
		{
			NetworkComponent networkObject = _networkComponents[i];
			if (networkObject.IsValid() && networkObject.RootNode.IsValid())
			{
				if (networkObject.ObjectType == NetworkComponentType.Scene)
				{
					networkObject.ChangeAuthorityToServerPlayer(null);
				}
				else
				{
					networkObject.RootNode.Free();
				}
			}
		}
		_networkComponents.Clear();
		_networkComponentsById.Clear();
	}

	public void SortNetworkComponents()
	{
		if (_isSortingRequested)
		{
			_isSortingRequested = false;
			_networkComponents.Sort(NetworkConstants.NetworkComponentPriorityDescComparer);
		}
	}

	public void MigrateNetworkComponentsOfMember(NetworkLobbyMember member)
	{
		for (int i = _networkComponents.Count - 1; i >= 0; i--)
		{
			NetworkComponent networkComponent = _networkComponents[i];
			if (networkComponent.IsValid() && (byte)networkComponent.OwnerIndex == member.Index)
			{
				if (networkComponent.PlayerMigrationMode == NetworkComponentMigrationMode.Destroy)
				{
					networkComponent.Destroy();
				}
				else
				{
					networkComponent.ChangeAuthorityToServerPlayer(Network.LobbyManager.LobbyOwner);
				}
			}
		}
	}

	public NetworkVarBase GetNetworkVar(NetworkId networkId, byte index)
	{
		NetworkComponent networkComponent = GetNetworkComponent(networkId);
		if (networkComponent.IsValid())
		{
			return networkComponent.GetVar(index);
		}
		return null;
	}

	public NetworkVar<T> GetNetworkVar<T>(NetworkId networkId, byte index)
	{
		NetworkComponent networkComponent = GetNetworkComponent(networkId);
		if (networkComponent.IsValid())
		{
			return networkComponent.GetVar<T>(index);
		}
		return null;
	}

	public void ProcessChangeAuthorityMessage(ChangeAuthorityNetworkMessage message, NetworkLobbyMember sender)
	{
		NetworkComponent networkComponent = GetNetworkComponent(message.NetworkId);
		if (networkComponent.IsValid())
		{
			networkComponent.ProcessChangeAuthorityMessage(message, sender);
		}
	}

	public void ProcessChangeAuthorityResponseMessage(ChangeAuthorityResponseNetworkMessage message, NetworkLobbyMember sender)
	{
		NetworkComponent networkComponent = GetNetworkComponent(message.NetworkId);
		if (networkComponent.IsValid())
		{
			networkComponent.ProcessChangeAuthorityResponseMessage(message, sender);
		}
	}

	public List<NetworkSpawnData> GetSpawnData()
	{
		return _spawns;
	}

	public List<NetworkSpawnData> GetFullSpawnData(int ownerIndex = -1)
	{
		_tempSpawns.Clear();
		foreach (NetworkComponent networkComponent in _networkComponents)
		{
			if (networkComponent.IsValid() && networkComponent.ObjectType == NetworkComponentType.Prefab && (ownerIndex < 0 || networkComponent.OwnerIndex.Value == ownerIndex))
			{
				_tempSpawns.Add(new NetworkSpawnData
				{
					NetworkId = networkComponent.NetworkId,
					PrefabIndex = networkComponent.PrefabIndex,
					OwnerIndex = networkComponent.OwnerIndex.Value
				});
			}
		}
		return _tempSpawns;
	}

	private void RemoveSpawnData(NetworkId networkId)
	{
		for (int i = _spawns.Count - 1; i >= 0; i--)
		{
			if (_spawns[i].NetworkId == networkId)
			{
				_spawns.RemoveAt(i);
			}
		}
	}

	public void ClearSpawnData()
	{
		_spawns.Clear();
	}

	public void ScheduleReparenting(NetworkComponent networkComponent)
	{
		if (!_reparentingQueue.Contains(networkComponent))
		{
			_reparentingQueue.Add(networkComponent);
		}
	}

	public void UpdateReparentingQueue()
	{
		int count = _reparentingQueue.Count;
		if (count == 0)
		{
			return;
		}
		for (int i = count - 1; i >= 0; i--)
		{
			NetworkComponent networkComponent = _reparentingQueue[i];
			if (!networkComponent.IsValid() || networkComponent.ApplyParentChange())
			{
				_reparentingQueue.RemoveAt(i);
			}
		}
	}

	public ReadOnlyCollection<NetworkComponent> GetReparentingQueue()
	{
		return _reparentingQueue.AsReadOnly();
	}

	public string GetNetworkPath(Node node)
	{
		if (!node.IsValid())
		{
			return null;
		}
		return Network.Instance.GameRoot.GetPathTo(node);
	}

	public string GetNetworkPath(Node node, NetworkId referenceNetworkId)
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node referenceNode = GetReferenceNode(referenceNetworkId);
		return referenceNode.IsValid() ? referenceNode.GetPathTo(node) : null;
	}

	public string GetNetworkPath(Node node, NetworkComponent referenceNetworkComponent)
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node referenceNode = GetReferenceNode(referenceNetworkComponent);
		return referenceNode.IsValid() ? referenceNode.GetPathTo(node) : null;
	}

	public T GetNodeFromNetworkPath<T>(string path) where T : Node
	{
		if (path.IsNullOrEmpty())
		{
			return null;
		}
		return Network.Instance.GameRoot.GetNodeOrNull<T>(path);
	}

	public T GetNodeFromNetworkPath<T>(string path, NetworkId referenceNetworkId) where T : Node
	{
		if (path.IsNullOrEmpty())
		{
			return null;
		}
		Node referenceNode = GetReferenceNode(referenceNetworkId);
		if (!referenceNode.IsValid())
		{
			return null;
		}
		return referenceNode.GetNodeOrNull<T>(path);
	}

	public T GetNodeFromNetworkPath<T>(string path, NetworkComponent referenceNetworkComponent) where T : Node
	{
		if (path.IsNullOrEmpty())
		{
			return null;
		}
		Node referenceNode = GetReferenceNode(referenceNetworkComponent);
		if (!referenceNode.IsValid())
		{
			return null;
		}
		return referenceNode.GetNodeOrNull<T>(path);
	}

	private Node GetReferenceNode(NetworkId referenceNetworkId)
	{
		if (!referenceNetworkId.IsValid())
		{
			return null;
		}
		return GetReferenceNode(Network.ComponentManager.GetNetworkComponent(referenceNetworkId));
	}

	private Node GetReferenceNode(NetworkComponent networkComponent)
	{
		if (networkComponent.IsValid())
		{
			return networkComponent.RootNode;
		}
		return null;
	}
}
