public interface ISerializationCallbackReceiver
{
	void Serialize(ByteBufferWriter writer);

	void Deserialize(ByteBufferReader reader);
}
