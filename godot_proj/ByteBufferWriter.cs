#define INCLUDE_LOGGING
using System;
using System.Runtime.CompilerServices;
using Godot;

public class ByteBufferWriter
{
	public readonly ByteBuffer Buffer;

	public uint Position => Buffer.Position;

	public int Length => Buffer.Length;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(NetworkId networkId)
	{
		WritePackedUInt32(networkId);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(NetworkPath networkPath)
	{
		networkPath.Serialize(this);
	}

	public ByteBufferWriter(int size)
	{
		Buffer = new ByteBuffer(size);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void WritePackedUInt32(uint value)
	{
		if (value <= 240)
		{
			Write((byte)value);
		}
		else if (value <= 2287)
		{
			Write((byte)((value - 240) / 256 + 241));
			Write((byte)((value - 240) % 256));
		}
		else if (value <= 67823)
		{
			Write((byte)249);
			Write((byte)((value - 2288) / 256));
			Write((byte)((value - 2288) % 256));
		}
		else if (value <= 16777215)
		{
			Write((byte)250);
			Write((byte)(value & 0xFF));
			Write((byte)((value >> 8) & 0xFF));
			Write((byte)((value >> 16) & 0xFF));
		}
		else
		{
			Write((byte)251);
			Write((byte)(value & 0xFF));
			Write((byte)((value >> 8) & 0xFF));
			Write((byte)((value >> 16) & 0xFF));
			Write((byte)((value >> 24) & 0xFF));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void WritePackedUInt64(ulong value)
	{
		if (value <= 240)
		{
			Write((byte)value);
		}
		else if (value <= 2287)
		{
			Write((byte)((value - 240) / 256 + 241));
			Write((byte)((value - 240) % 256));
		}
		else if (value <= 67823)
		{
			Write((byte)249);
			Write((byte)((value - 2288) / 256));
			Write((byte)((value - 2288) % 256));
		}
		else if (value <= 16777215)
		{
			Write((byte)250);
			Write((byte)(value & 0xFF));
			Write((byte)((value >> 8) & 0xFF));
			Write((byte)((value >> 16) & 0xFF));
		}
		else if (value <= uint.MaxValue)
		{
			Write((byte)251);
			Write((byte)(value & 0xFF));
			Write((byte)((value >> 8) & 0xFF));
			Write((byte)((value >> 16) & 0xFF));
			Write((byte)((value >> 24) & 0xFF));
		}
		else if (value <= 1099511627775L)
		{
			Write((byte)252);
			Write((byte)(value & 0xFF));
			Write((byte)((value >> 8) & 0xFF));
			Write((byte)((value >> 16) & 0xFF));
			Write((byte)((value >> 24) & 0xFF));
			Write((byte)((value >> 32) & 0xFF));
		}
		else if (value <= 281474976710655L)
		{
			Write((byte)253);
			Write((byte)(value & 0xFF));
			Write((byte)((value >> 8) & 0xFF));
			Write((byte)((value >> 16) & 0xFF));
			Write((byte)((value >> 24) & 0xFF));
			Write((byte)((value >> 32) & 0xFF));
			Write((byte)((value >> 40) & 0xFF));
		}
		else if (value <= 72057594037927935L)
		{
			Write((byte)254);
			Write((byte)(value & 0xFF));
			Write((byte)((value >> 8) & 0xFF));
			Write((byte)((value >> 16) & 0xFF));
			Write((byte)((value >> 24) & 0xFF));
			Write((byte)((value >> 32) & 0xFF));
			Write((byte)((value >> 40) & 0xFF));
			Write((byte)((value >> 48) & 0xFF));
		}
		else
		{
			Write(byte.MaxValue);
			Write((byte)(value & 0xFF));
			Write((byte)((value >> 8) & 0xFF));
			Write((byte)((value >> 16) & 0xFF));
			Write((byte)((value >> 24) & 0xFF));
			Write((byte)((value >> 32) & 0xFF));
			Write((byte)((value >> 40) & 0xFF));
			Write((byte)((value >> 48) & 0xFF));
			Write((byte)((value >> 56) & 0xFF));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(char value)
	{
		Buffer.WriteByte((byte)value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(byte value)
	{
		Buffer.WriteByte(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(sbyte value)
	{
		Buffer.WriteByte((byte)value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(short value)
	{
		Buffer.WriteByte2((byte)(value & 0xFF), (byte)((value >> 8) & 0xFF));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(ushort value)
	{
		Buffer.WriteByte2((byte)(value & 0xFF), (byte)((value >> 8) & 0xFF));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(int value)
	{
		Buffer.WriteByte4((byte)(value & 0xFF), (byte)((value >> 8) & 0xFF), (byte)((value >> 16) & 0xFF), (byte)((value >> 24) & 0xFF));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(uint value)
	{
		Buffer.WriteByte4((byte)(value & 0xFF), (byte)((value >> 8) & 0xFF), (byte)((value >> 16) & 0xFF), (byte)((value >> 24) & 0xFF));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(long value)
	{
		Buffer.WriteByte8((byte)(value & 0xFF), (byte)((value >> 8) & 0xFF), (byte)((value >> 16) & 0xFF), (byte)((value >> 24) & 0xFF), (byte)((value >> 32) & 0xFF), (byte)((value >> 40) & 0xFF), (byte)((value >> 48) & 0xFF), (byte)((value >> 56) & 0xFF));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(ulong value)
	{
		Buffer.WriteByte8((byte)(value & 0xFF), (byte)((value >> 8) & 0xFF), (byte)((value >> 16) & 0xFF), (byte)((value >> 24) & 0xFF), (byte)((value >> 32) & 0xFF), (byte)((value >> 40) & 0xFF), (byte)((value >> 48) & 0xFF), (byte)((value >> 56) & 0xFF));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(float value)
	{
		Write(BitConverter.SingleToInt32Bits(value));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(double value)
	{
		Write(BitConverter.DoubleToInt64Bits(value));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(decimal value)
	{
		Span<int> bits = stackalloc int[4];
		decimal.GetBits(value, bits);
		Write(bits[0]);
		Write(bits[1]);
		Write(bits[2]);
		Write(bits[3]);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			Write(ushort.MaxValue);
			return;
		}
		int byteCount = ByteBuffer.Encoding.GetByteCount(value);
		if (byteCount >= 32768)
		{
			Log.Error($"Serialize(string) too long:\n{byteCount} bytes (max: {32768})", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\serialization\\ByteBufferWriter.cs", 267);
			Write(ushort.MaxValue);
		}
		else
		{
			Write((ushort)byteCount);
			if (byteCount > 0)
			{
				Span<byte> target = Buffer.GetWriteSpan(byteCount);
				ByteBuffer.Encoding.GetBytes(value.AsSpan(), target);
				Buffer.Advance((uint)byteCount);
			}
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(bool value)
	{
		if (value)
		{
			Buffer.WriteByte(1);
		}
		else
		{
			Buffer.WriteByte(0);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(ReadOnlySpan<byte> buffer)
	{
		int count = buffer.Length;
		if (count <= 65535)
		{
			Buffer.WriteBytes(buffer, (ushort)count);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void WriteBytesAndSize(ReadOnlyMemory<byte> buffer)
	{
		WriteBytesAndSize(buffer.Span);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void WriteBytesAndSize(ReadOnlySpan<byte> buffer)
	{
		int count = buffer.Length;
		if (count == 0)
		{
			Write((ushort)0);
		}
		else if (count <= 65535)
		{
			Write((ushort)count);
			Buffer.WriteBytes(buffer, (ushort)count);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(Vector2 value)
	{
		Write(value.X);
		Write(value.Y);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(Vector2I value)
	{
		Write(value.X);
		Write(value.Y);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(Vector3 value)
	{
		Write(value.X);
		Write(value.Y);
		Write(value.Z);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(Vector3I value)
	{
		Write(value.X);
		Write(value.Y);
		Write(value.Z);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(Vector4 value)
	{
		Write(value.X);
		Write(value.Y);
		Write(value.Z);
		Write(value.W);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(Color value)
	{
		Write(value.R);
		Write(value.G);
		Write(value.B);
		Write(value.A);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write(Quaternion value)
	{
		Write(value.X);
		Write(value.Y);
		Write(value.Z);
		Write(value.W);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void WriteGeneric<T>(T value)
	{
		ByteBufferWriterCache<T>.Write(this, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SeekZero()
	{
		Buffer.SeekZero();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetPosition(uint position)
	{
		Buffer.SetPosition(position);
	}
}
