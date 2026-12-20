public struct ChangeAuthorityResponseNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public NetworkId NetworkId;

	public bool IsApproved;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.ChangeAuthorityResponse;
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
		return $"Network Id: {NetworkId}, Is Approved: {IsApproved}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetworkId);
		writer.Write(IsApproved);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		NetworkId = reader.ReadNetworkId();
		IsApproved = reader.ReadBoolean();
	}
}
