public struct NetworkGroupUnregisterEvent(string path, int id) : INetworkEvent, ISerializationCallbackReceiver
{
	public string Path = path;

	public int Id = id;

	public override string ToString()
	{
		return $"NetworkGroupUnregisterEvent, Path: {Path}, Id: {Id}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Path);
		writer.Write(Id);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Path = reader.ReadString();
		Id = reader.ReadInt32();
	}
}
