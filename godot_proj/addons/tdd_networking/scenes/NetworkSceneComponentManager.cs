using System.Collections.Generic;
using System.Collections.ObjectModel;
using Godot;

public class NetworkSceneComponentManager
{
	private readonly List<NetworkComponent> _networkComponents = new List<NetworkComponent>(256);

	private readonly List<NetworkId> _destroyedComponentIds = new List<NetworkId>(32);

	public static bool IsChangingScenes { get; private set; }

	public void Cleanup()
	{
		IsChangingScenes = false;
		_networkComponents.Clear();
		_destroyedComponentIds.Clear();
	}

	public void RegisterNetworkComponent(NetworkComponent networkComponent)
	{
		if (!_networkComponents.Contains(networkComponent) && networkComponent.NetworkId == NetworkId.Invalid)
		{
			NetworkLobbyMember serverMember = Network.LobbyManager.LobbyOwner;
			NetworkId networkId = GenerateNetworkId(networkComponent);
			Network.ComponentManager.GetNetworkComponent(networkId).IsValid();
			networkComponent.Configure(networkId, serverMember?.Index ?? byte.MaxValue, byte.MaxValue, NetworkComponentType.Scene);
			networkComponent.ChangeAuthorityToServerPlayer(Network.LobbyManager.LobbyOwner);
			networkComponent.EnsureRootNode();
			networkComponent.RootNode.Name = new StringName($"{networkComponent.RootNode.Name}_{networkId.Id.ToString()}");
			_networkComponents.Add(networkComponent);
		}
	}

	public void UnregisterNetworkComponent(NetworkComponent networkComponent)
	{
		int indexInList = _networkComponents.IndexOf(networkComponent);
		if (indexInList >= 0)
		{
			_networkComponents.RemoveAt(indexInList);
			_destroyedComponentIds.Remove(networkComponent.NetworkId);
		}
	}

	public ReadOnlyCollection<NetworkComponent> GetNetworkComponents()
	{
		return _networkComponents.AsReadOnly();
	}

	public void BeginSceneChange()
	{
		IsChangingScenes = true;
	}

	public void EndSceneChange()
	{
		IsChangingScenes = false;
	}

	public void RegisterDestroyedComponent(NetworkId networkId)
	{
		if (Network.IsReady && !_destroyedComponentIds.Contains(networkId))
		{
			_destroyedComponentIds.Add(networkId);
		}
	}

	public void SendDestroyedComponentIdsEvents()
	{
		foreach (NetworkId networkId in _destroyedComponentIds)
		{
			Network.EventManager.SendEvent(networkId, 1, NetworkEvent.Empty, NetworkMessageSendOption.Reliable, "NetworkConstants.NETWORK_COMPONENT_DESTROYED_EVENT_ID");
		}
	}

	public List<NetworkId> GetDestroyedComponentIds()
	{
		return _destroyedComponentIds;
	}

	private NetworkId GenerateNetworkId(NetworkComponent networkComponent)
	{
		if (!networkComponent.IsValid() || !networkComponent.RootNode.IsValid())
		{
			return NetworkId.Invalid;
		}
		return NetworkId.CreateSceneNetworkId(NetworkHelper.GetDeterministicSceneStableValue(networkComponent.RootNode));
	}
}
