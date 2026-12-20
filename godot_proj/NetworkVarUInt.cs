public class NetworkVarUInt : NetworkVar<uint>
{
	public NetworkVarUInt(uint value = 0u)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.UInt;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.WritePackedUInt32(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadPackedUInt32();
	}
}
