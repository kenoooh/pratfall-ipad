public class NetworkVarStruct<T> : NetworkVar<T> where T : struct, ISerializationCallbackReceiver
{
	public NetworkVarStruct(T value = default(T))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Struct;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		base.Value.Serialize(writer);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue.Deserialize(reader);
	}
}
