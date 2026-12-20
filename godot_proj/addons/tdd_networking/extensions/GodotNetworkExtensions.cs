using Godot;

public static class GodotNetworkExtensions
{
	public static string GetNetworkPath(this Node node)
	{
		return Network.ComponentManager.GetNetworkPath(node);
	}

	public static string GetNetworkPath(this Node node, NetworkId referenceNetworkId)
	{
		return Network.ComponentManager.GetNetworkPath(node, referenceNetworkId);
	}

	public static string GetNetworkPath(this Node node, NetworkComponent referenceNetworkComponent)
	{
		return Network.ComponentManager.GetNetworkPath(node, referenceNetworkComponent);
	}
}
