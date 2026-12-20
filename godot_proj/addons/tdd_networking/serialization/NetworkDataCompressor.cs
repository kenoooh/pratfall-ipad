using System;
using K4os.Compression.LZ4;

public static class NetworkDataCompressor
{
	private const LZ4Level DefaultCompressionLevel = LZ4Level.L00_FAST;

	private const int MinCompressSize = 128;

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public static byte[] CompressLz4(ReadOnlySpan<byte> input, out int compressedLength)
	{
		int maxLen = LZ4Codec.MaximumOutputSize(input.Length);
		byte[] buffer = ArrayPool.Rent(maxLen);
		try
		{
			compressedLength = LZ4Codec.Encode(input, buffer.AsSpan(0, maxLen));
			return buffer;
		}
		catch
		{
			ArrayPool.Return(buffer);
			throw;
		}
	}

	public static byte[] DecompressLz4(ReadOnlySpan<byte> input, int originalLength, out int decompressedLength)
	{
		byte[] buffer = ArrayPool.Rent(originalLength);
		try
		{
			decompressedLength = LZ4Codec.Decode(input, buffer.AsSpan(0, originalLength));
			return buffer;
		}
		catch
		{
			ArrayPool.Return(buffer);
			throw;
		}
	}

	public static void ReturnBuffer(byte[] buffer)
	{
		if (buffer != null)
		{
			ArrayPool.Return(buffer);
		}
	}

	public static bool ShouldCompress(int dataSize, int minimumSize = 128)
	{
		return dataSize >= minimumSize;
	}
}
