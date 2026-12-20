public struct NetworkMaterialBootStartEvent(byte id, float duration) : INetworkEvent, ISerializationCallbackReceiver
{
	public byte Id = id;

	public float Duration = duration;

	public override string ToString()
	{
		return $"NetworkMaterialBootStartEvent, Id: {Id}, Duration: {Duration}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Id);
		writer.Write(Duration);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Id = reader.ReadByte();
		Duration = reader.ReadSingle();
	}
}
