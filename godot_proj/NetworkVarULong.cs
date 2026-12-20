public class NetworkVarULong : NetworkVar<ulong>
{
	public NetworkVarULong(ulong value = 0uL)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.ULong;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.WritePackedUInt64(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadPackedUInt64();
	}
}
