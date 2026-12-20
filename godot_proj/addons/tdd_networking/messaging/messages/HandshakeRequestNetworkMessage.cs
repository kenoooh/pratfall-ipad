public struct HandshakeRequestNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public uint RequestId;

	public uint VersionNumber;

	public GamePlatformUser User;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.HandshakeRequest;
	}

	public NetworkTrafficType GetTrafficType()
	{
		return NetworkTrafficType.GameData;
	}

	public bool AllowSendToNotConnectedConnections()
	{
		return true;
	}

	public bool SendDirectlyToClient()
	{
		return false;
	}

	public string GetDebugString()
	{
		return $"RequestId: {RequestId}, VersionNumber: {VersionNumber}, User: {User}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(RequestId);
		writer.Write(VersionNumber);
		User.Serialize(writer);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		RequestId = reader.ReadUInt32();
		VersionNumber = reader.ReadUInt32();
		Log.Always($"Received handshake request with version {VersionNumber}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\messaging\\messages\\HandshakeRequestNetworkMessage.cs", 40);
		if (VersionNumber == Network.VersionNumber)
		{
			User.Deserialize(reader);
		}
	}
}
