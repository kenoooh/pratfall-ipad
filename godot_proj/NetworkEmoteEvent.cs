public struct NetworkEmoteEvent(NetworkPath netPath, string emote) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkPath NetPath = netPath;

	public string Emote = emote;

	public override string ToString()
	{
		return $"NetworkEmoteEvent, NetPath: {NetPath}, Emote: {Emote}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetPath);
		writer.Write(Emote);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		NetPath = reader.ReadNetworkPath();
		Emote = reader.ReadString();
	}
}
