public struct NetworkLobbyMemberData : ISerializationCallbackReceiver
{
	public string UserId;

	public byte Index;

	public GamePlatformUser User;

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(UserId);
		writer.Write(Index);
		User.Serialize(writer);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		UserId = reader.ReadString();
		Index = reader.ReadByte();
		User.Deserialize(reader);
	}

	public override string ToString()
	{
		return $"UserId: {UserId}, Index: {Index}, User: {User}";
	}
}
