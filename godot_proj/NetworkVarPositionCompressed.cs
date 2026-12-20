using Godot;

public class NetworkVarPositionCompressed(Vector3 value = default(Vector3)) : NetworkVar<Vector3>(value)
{
	public Vector3 MinBounds { get; set; } = new Vector3(-1000f, -1000f, -1000f);

	public Vector3 MaxBounds { get; set; } = new Vector3(1000f, 1000f, 1000f);

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.PositionCompressed;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		ulong compressed = NetworkCompression.CompressPosition(base.Value, MinBounds, MaxBounds);
		writer.Write(compressed);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		ulong compressed = reader.ReadUInt64();
		_stagedValue = NetworkCompression.DecompressPosition(compressed, MinBounds, MaxBounds);
	}
}
