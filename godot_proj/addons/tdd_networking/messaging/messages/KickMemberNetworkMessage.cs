public struct KickMemberNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public NetworkMemberKickReason Reason;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.KickMember;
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
		return $"Reason: {Reason}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write((byte)Reason);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Reason = (NetworkMemberKickReason)reader.ReadByte();
	}
}
