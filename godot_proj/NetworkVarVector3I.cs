using Godot;

public class NetworkVarVector3I : NetworkVar<Vector3I>
{
	public NetworkVarVector3I(Vector3I value = default(Vector3I))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Vector3I;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadVector3I();
	}
}
