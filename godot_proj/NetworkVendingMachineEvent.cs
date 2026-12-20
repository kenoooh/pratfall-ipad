public struct NetworkVendingMachineEvent(NetworkId netId, bool isCosmetic) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkId NetId = netId;

	public bool IsCosmetic = isCosmetic;

	public override string ToString()
	{
		return $"NetworkVendingMachineEvent, NetId: {NetId}, IsCosmetic: {IsCosmetic}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetId);
		writer.Write(IsCosmetic);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		NetId = reader.ReadNetworkId();
		IsCosmetic = reader.ReadBoolean();
	}
}
