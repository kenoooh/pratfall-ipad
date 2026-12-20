public class NetworkVarInt : NetworkVar<int>
{
	public NetworkVarInt(int value = 0)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Int;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadInt32();
	}
}
