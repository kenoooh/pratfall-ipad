public class NetworkVarDouble : NetworkVar<double>
{
	public NetworkVarDouble(double value = 0.0)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Double;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadDouble();
	}
}
