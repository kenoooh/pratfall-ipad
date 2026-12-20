using System;
using System.Buffers;

public readonly struct PooledMessage : IDisposable
{
	private readonly byte[] _buffer;

	public readonly Memory<byte> Data;

	internal PooledMessage(byte[] buffer, int length)
	{
		_buffer = buffer;
		Data = buffer.AsMemory(0, length);
	}

	public void Dispose()
	{
		if (_buffer != null)
		{
			ArrayPool<byte>.Shared.Return(_buffer);
		}
	}
}
