using Godot;

public class NetworkVarQuaternionCompressed : NetworkVar<Quaternion>
{
	public NetworkVarQuaternionCompressed(Quaternion value = default(Quaternion))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.QuaternionCompressed;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		uint compressedValue = NetworkCompression.CompressQuaternion(base.Value);
		writer.Write(compressedValue);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		uint compressedValue = reader.ReadUInt32();
		_stagedValue = NetworkCompression.DecompressQuaternion(compressedValue);
	}
}
