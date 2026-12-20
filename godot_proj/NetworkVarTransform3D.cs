using Godot;

public class NetworkVarTransform3D : NetworkVar<Transform3D>
{
	public NetworkVarTransform3D(Transform3D value = default(Transform3D))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Transform3D;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value.Origin);
		writer.Write(base.Value.Basis.Row0);
		writer.Write(base.Value.Basis.Row1);
		writer.Write(base.Value.Basis.Row2);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue.Origin = reader.ReadVector3();
		_stagedValue.Basis.Row0 = reader.ReadVector3();
		_stagedValue.Basis.Row1 = reader.ReadVector3();
		_stagedValue.Basis.Row2 = reader.ReadVector3();
	}
}
