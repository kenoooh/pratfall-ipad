#define INCLUDE_LOGGING
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class NetworkComponent : Node, IComponent, ILifecycleHandler
{
	public delegate bool AuthorityRequestCallback(byte ownerIndex);

	public delegate void AuthorityChangedCallback(byte newOwnerIndex);

	[Export(PropertyHint.None, "")]
	public NetworkComponentMigrationMode PlayerMigrationMode;

	[Export(PropertyHint.None, "")]
	public bool SyncParentNode = true;

	public AuthorityRequestCallback OnAuthorityRequested;

	public AuthorityChangedCallback OnAuthorityChanged;

	public readonly List<NetworkVarBase> Vars = new List<NetworkVarBase>(8);

	public NetworkEventReceived OnNetworkEventReceived;

	private bool _isRegistered;

	private bool _didSetupNetVars;

	private bool _hasDirtyVarsReliable;

	private bool _hasDirtyVarsUnreliable;

	private bool _ownershipChangeRequested;

	private byte _nextOwnerIndex;

	private bool _hasOwnerIndexChangedDuringApplyFrame;

	private List<AuthorityChangedCallback> _authorityChangedRequests;

	private uint _networkLayoutHash;

	private bool _hasNetworkLayoutHash;

	private IEntity __internalEntity;

	public NetworkId NetworkId { get; private set; } = NetworkId.Invalid;

	public ulong SpawnId { get; private set; }

	public Node RootNode { get; private set; }

	public NetworkComponentType ObjectType { get; private set; }

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public int Priority { get; set; }

	public NetworkVarOwnerIndex OwnerIndex { get; } = new NetworkVarOwnerIndex(0);

	public bool CanChangeOwner { get; set; } = true;

	public byte PrefabIndex { get; private set; }

	public NetworkVarString ParentNodePath { get; } = new NetworkVarString();

	public int VarsCount { get; private set; }

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		EnsureRootNode();
		if (ObjectType == NetworkComponentType.Unknown)
		{
			Network.SceneComponentManager.RegisterNetworkComponent(this);
		}
		if (IsNodeReady())
		{
			UpdateParentNode();
		}
	}

	public void OnDestroy()
	{
		Unregister();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	private void Register()
	{
		if (!_isRegistered)
		{
			_isRegistered = true;
			Network.ComponentManager.RegisterNetworkComponent(this);
		}
	}

	public void SetSpawnId(ulong internalId)
	{
		SpawnId = internalId;
	}

	private void Unregister()
	{
		if (!_isRegistered)
		{
			return;
		}
		_isRegistered = false;
		if (Network.IsShuttingDown)
		{
			return;
		}
		if (HasAuthority() && Network.IsReady)
		{
			Network.EventManager.SendEvent(1, new NetworkComponentDestroyEvent(NetworkId.Id), NetworkMessageSendOption.Reliable, "NetworkConstants.NETWORK_COMPONENT_DESTROYED_EVENT_ID");
		}
		if (ObjectType == NetworkComponentType.Scene)
		{
			Network.SceneComponentManager.RegisterDestroyedComponent(NetworkId);
			Network.SceneComponentManager.UnregisterNetworkComponent(this);
		}
		Network.CacheManager.ClearCache(NetworkId);
		Network.ComponentManager.UnregisterNetworkComponent(this);
		foreach (NetworkVarBase var in Vars)
		{
			var.NetworkComponentReferenceGotDestroyed();
		}
	}

	private void SetupNetVars()
	{
		if (!_didSetupNetVars)
		{
			_didSetupNetVars = true;
			RegisterOwnerIndex();
			if (SyncParentNode)
			{
				RegisterParentNode();
			}
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void OnBeforeSerialize()
	{
		if (_ownershipChangeRequested)
		{
			OwnerIndex.Value = _nextOwnerIndex;
			_nextOwnerIndex = 0;
			_ownershipChangeRequested = false;
		}
	}

	public void OnAfterApply()
	{
		ApplyOwnerChange();
	}

	private void ApplyOwnerChange()
	{
		if (!_hasOwnerIndexChangedDuringApplyFrame)
		{
			return;
		}
		_hasOwnerIndexChangedDuringApplyFrame = false;
		if (_authorityChangedRequests != null && _authorityChangedRequests.Count > 0)
		{
			foreach (AuthorityChangedCallback authorityChangedRequest in _authorityChangedRequests)
			{
				authorityChangedRequest?.Invoke(OwnerIndex.Value);
			}
			_authorityChangedRequests.Clear();
		}
		OnAuthorityChanged?.Invoke(OwnerIndex.Value);
	}

	public bool ApplyParentChange()
	{
		if (RootNode.IsValid())
		{
			Node newParent = Network.ComponentManager.GetNodeFromNetworkPath<Node>(ParentNodePath.Value);
			if (newParent.IsValid())
			{
				RootNode.Reparent(newParent);
				return true;
			}
		}
		return false;
	}

	private void RegisterOwnerIndex()
	{
		RegisterVar(OwnerIndex);
		OwnerIndex.OnValueChanged += delegate(byte newValue)
		{
			if (Network.UpdateManager.IsApplyingFrame)
			{
				_hasOwnerIndexChangedDuringApplyFrame = true;
			}
			else
			{
				if (_authorityChangedRequests != null && _authorityChangedRequests.Count > 0)
				{
					foreach (AuthorityChangedCallback authorityChangedRequest in _authorityChangedRequests)
					{
						authorityChangedRequest?.Invoke(newValue);
					}
					_authorityChangedRequests.Clear();
				}
				OnAuthorityChanged?.Invoke(newValue);
			}
		};
	}

	public void Configure(NetworkId networkId, byte ownerIndex, byte prefabIndex, NetworkComponentType objectType)
	{
		NetworkId = networkId;
		ObjectType = objectType;
		PrefabIndex = prefabIndex;
		SetupNetVars();
		OwnerIndex.Value = ownerIndex;
		Register();
	}

	public void ProcessChangeAuthorityMessage(ChangeAuthorityNetworkMessage message, NetworkLobbyMember sender)
	{
		bool isRequestApproved = CanChangeOwner && !IsQueuedForDeletion();
		if (isRequestApproved && OnAuthorityRequested != null)
		{
			isRequestApproved = OnAuthorityRequested(message.OwnerIndex);
		}
		if (isRequestApproved)
		{
			_nextOwnerIndex = message.OwnerIndex;
			_ownershipChangeRequested = true;
		}
		if (sender != null)
		{
			ChangeAuthorityResponseNetworkMessage response = new ChangeAuthorityResponseNetworkMessage
			{
				NetworkId = NetworkId,
				IsApproved = isRequestApproved
			};
			Network.MessageManager.SendMessageToMember(response, NetworkMessageSendOption.Reliable, sender);
		}
	}

	public void ProcessChangeAuthorityResponseMessage(ChangeAuthorityResponseNetworkMessage message, NetworkLobbyMember sender)
	{
		if (!message.IsApproved)
		{
			_authorityChangedRequests.Clear();
		}
	}

	public void ChangeAuthorityToServerPlayer(NetworkLobbyMember server)
	{
		if (server != null)
		{
			OwnerIndex.Value = server.Index;
		}
		else
		{
			OwnerIndex.Value = 0;
		}
	}

	public bool HasAuthority()
	{
		if (!Network.IsReady || Network.IsShuttingDown || Network.LobbyManager.LocalLobbyMember == null)
		{
			return true;
		}
		return OwnerIndex.Value == Network.LobbyManager.LocalLobbyMember.Index;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool HasAuthority(byte ownerIndex)
	{
		return OwnerIndex.Value == ownerIndex;
	}

	public bool HasOwner()
	{
		if (!Network.IsReady)
		{
			return true;
		}
		return OwnerIndex.Value != byte.MaxValue;
	}

	public void RequestAuthority(AuthorityChangedCallback onAuthorityChanged = null)
	{
		if (!HasAuthority())
		{
			if (HasOwner())
			{
				ChangeAuthorityNetworkMessage message = new ChangeAuthorityNetworkMessage
				{
					NetworkId = NetworkId,
					OwnerIndex = Network.LobbyManager.LocalLobbyMember.Index
				};
				if (onAuthorityChanged != null)
				{
					if (_authorityChangedRequests == null)
					{
						_authorityChangedRequests = new List<AuthorityChangedCallback>();
					}
					_authorityChangedRequests.Add(onAuthorityChanged);
				}
				Network.MessageManager.SendMessageToMemberIndex(message, NetworkMessageSendOption.Reliable, OwnerIndex.Value);
			}
			else
			{
				OwnerIndex.Value = Network.LobbyManager.LocalLobbyMember.Index;
				onAuthorityChanged?.Invoke(OwnerIndex.Value);
			}
		}
		else
		{
			onAuthorityChanged?.Invoke(OwnerIndex.Value);
		}
	}

	private void RegisterParentNode()
	{
		RegisterVar(ParentNodePath);
		ParentNodePath.OnRemoteValueChanged += delegate
		{
			Network.ComponentManager.ScheduleReparenting(this);
		};
	}

	private void UpdateParentNode()
	{
		if (SyncParentNode && HasAuthority())
		{
			ParentNodePath.Value = Network.ComponentManager.GetNetworkPath(RootNode.GetParent());
		}
	}

	public void RegisterVar(NetworkVarBase var, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable)
	{
		byte index = (byte)Vars.Count;
		var.SetNetworkComponentReference(this, NetworkId, index, sendOption);
		Vars.Add(var);
		VarsCount = index + 1;
	}

	public NetworkVarBase GetVar(byte index)
	{
		if (index < VarsCount)
		{
			return Vars[index];
		}
		Log.Error($"Invalid var index for network component:\nComponent: {this}\nIndex: {index}\nAvailable indices: {Vars.Count}\nNetworkId: {NetworkId}\nObjectType: {ObjectType}\nPrefabIndex: {PrefabIndex}\nOwnerIndex: {OwnerIndex.Value}\nSpawnId: {SpawnId}\nLayoutHash: {GetNetworkLayoutHash()}\nRootPath: {RootNode?.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponent.cs", 570);
		return null;
	}

	public NetworkVar<T> GetVar<T>(byte index)
	{
		if (index < VarsCount)
		{
			return (NetworkVar<T>)Vars[index];
		}
		Log.Error($"Invalid var index for network component:\nComponent: {this}\nIndex: {index}\nAvailable indices: {Vars.Count}\nNetworkId: {NetworkId}\nObjectType: {ObjectType}\nPrefabIndex: {PrefabIndex}\nOwnerIndex: {OwnerIndex.Value}\nSpawnId: {SpawnId}\nLayoutHash: {GetNetworkLayoutHash()}\nRootPath: {RootNode?.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\components\\NetworkComponent.cs", 593);
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetHasDirtyVars(NetworkMessageSendOption sendOption)
	{
		if (sendOption == NetworkMessageSendOption.Reliable)
		{
			_hasDirtyVarsReliable = true;
		}
		else
		{
			_hasDirtyVarsUnreliable = true;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool HasDirtyVars(NetworkMessageSendOption sendOption)
	{
		if (sendOption != NetworkMessageSendOption.Reliable)
		{
			return _hasDirtyVarsUnreliable;
		}
		return _hasDirtyVarsReliable;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ClearHasDirtyVars(NetworkMessageSendOption sendOption)
	{
		if (sendOption == NetworkMessageSendOption.Reliable)
		{
			_hasDirtyVarsReliable = false;
		}
		else
		{
			_hasDirtyVarsUnreliable = false;
		}
	}

	public void SendEvent(ushort eventId, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, [CallerArgumentExpression("eventId")] string eventIdName = null)
	{
		Network.EventManager.SendEvent(this, eventId, NetworkEvent.Empty, sendOption, eventIdName);
	}

	public void SendEvent<T>(ushort eventId, T networkEvent, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, [CallerArgumentExpression("eventId")] string eventIdName = null) where T : INetworkEvent
	{
		Network.EventManager.SendEvent(this, eventId, networkEvent, sendOption, eventIdName);
	}

	public void InvokeEventLocallyFromNetwork(NetworkFrameEvent networkEvent)
	{
		OnNetworkEventReceived?.Invoke(networkEvent.EventId, networkEvent);
	}

	public uint GetNetworkLayoutHash(bool forceRecalculate = false)
	{
		if (_hasNetworkLayoutHash && !forceRecalculate)
		{
			return _networkLayoutHash;
		}
		uint hash = 2166136261u;
		AddToHash(ref hash, ObjectType.ToString());
		AddToHash(ref hash, PrefabIndex.ToString());
		AddToHash(ref hash, VarsCount.ToString());
		for (int i = 0; i < VarsCount; i++)
		{
			NetworkVarBase networkVar = Vars[i];
			AddToHash(ref hash, i.ToString());
			AddToHash(ref hash, networkVar.GetType().FullName);
			AddToHash(ref hash, networkVar.SendOption.ToString());
		}
		_hasNetworkLayoutHash = true;
		_networkLayoutHash = hash;
		return hash;
	}

	private static void AddToHash(ref uint hash, string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		for (int i = 0; i < value.Length; i++)
		{
			hash ^= value[i];
			hash *= 16777619u;
		}
		hash ^= 255u;
		hash *= 16777619u;
	}

	public void EnsureRootNode()
	{
		if (!RootNode.IsValid())
		{
			RootNode = Entity as Node;
		}
		UpdateParentNode();
	}

	public void Destroy()
	{
		if (RootNode.IsValid() && !RootNode.IsQueuedForDeletion())
		{
			RootNode.QueueFree();
		}
	}

	public override string ToString()
	{
		if (RootNode.IsValid())
		{
			return RootNode.Name;
		}
		return $"NetworkComponent_{NetworkId}";
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.NetworkComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
