using Godot;

public class NetworkVarVector2 : NetworkVar<Vector2>
{
	public NetworkVarVector2(Vector2 value = default(Vector2))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Vector2;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadVector2();
	}
}
