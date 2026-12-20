public struct ChangeAuthorityNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public NetworkId NetworkId;

	public byte OwnerIndex;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.ChangeAuthority;
	}

	public NetworkTrafficType GetTrafficType()
	{
		return NetworkTrafficType.GameData;
	}

	public bool AllowSendToNotConnectedConnections()
	{
		return false;
	}

	public bool SendDirectlyToClient()
	{
		return false;
	}

	public string GetDebugString()
	{
		return $"Network Id: {NetworkId}, Owner: {OwnerIndex}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetworkId);
		writer.Write(OwnerIndex);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		NetworkId = reader.ReadNetworkId();
		OwnerIndex = reader.ReadByte();
	}
}
