public class NetworkVarShort : NetworkVar<short>
{
	public NetworkVarShort(short value = 0)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Short;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadInt16();
	}
}
