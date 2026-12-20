using Godot;

public struct NetworkPath : ISerializationCallbackReceiver
{
	public string Path;

	public NetworkId ReferenceNetworkId;

	public T GetNode<T>() where T : Node
	{
		return Network.ComponentManager.GetNodeFromNetworkPath<T>(Path, ReferenceNetworkId);
	}

	public NetworkPath(string path)
	{
		Path = path;
		ReferenceNetworkId = NetworkId.Invalid;
	}

	public NetworkPath(Node node)
	{
		Path = node.GetNetworkPath();
		ReferenceNetworkId = NetworkId.Invalid;
	}

	public NetworkPath(Node node, NetworkId referenceNetworkId)
	{
		Path = node.GetNetworkPath();
		ReferenceNetworkId = referenceNetworkId;
	}

	public NetworkPath(Node node, NetworkComponent referenceNetworkComponent)
	{
		ReferenceNetworkId = (referenceNetworkComponent.IsValid() ? referenceNetworkComponent.NetworkId : NetworkId.Invalid);
		Path = node.GetNetworkPath(ReferenceNetworkId);
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Path);
		writer.Write(ReferenceNetworkId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Path = reader.ReadString();
		ReferenceNetworkId = reader.ReadNetworkId();
	}

	public override string ToString()
	{
		return Path;
	}
}
