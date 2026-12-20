public struct MemberJoinedNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public NetworkLobbyMemberData MemberData;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.MemberJoined;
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
		return $"MemberData: {MemberData}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		MemberData.Serialize(writer);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		MemberData = default(NetworkLobbyMemberData);
		MemberData.Deserialize(reader);
	}
}
