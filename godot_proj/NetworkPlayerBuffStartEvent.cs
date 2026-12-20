public struct NetworkPlayerBuffStartEvent(NetworkPath path, float duration) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkPath Path = path;

	public float Duration = duration;

	public override string ToString()
	{
		return $"NetworkPlayerBuffStartEvent, Path: {Path}, Duration: {Duration}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Path);
		writer.Write(Duration);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Path = reader.ReadNetworkPath();
		Duration = reader.ReadSingle();
	}
}
