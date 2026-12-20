public struct ByteBufferSizeMarker
{
	private readonly ByteBuffer _buffer;

	private readonly uint _startSize;

	private ByteBufferSizeMarker(ByteBuffer buffer)
	{
		_buffer = buffer;
		_startSize = buffer.Position;
	}

	public static ByteBufferSizeMarker Create(ByteBuffer buffer)
	{
		return new ByteBufferSizeMarker(buffer);
	}

	public static ByteBufferSizeMarker Create(ByteBufferWriter writer)
	{
		return new ByteBufferSizeMarker(writer.Buffer);
	}

	public static ByteBufferSizeMarker Create(ByteBufferReader reader)
	{
		return new ByteBufferSizeMarker(reader.Buffer);
	}

	public uint GetSize()
	{
		return _buffer.Position - _startSize;
	}
}
