public class NetworkVarUShort : NetworkVar<ushort>
{
	public NetworkVarUShort(ushort value = 0)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.UShort;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadUInt16();
	}
}
