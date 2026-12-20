using System;
using System.Runtime.CompilerServices;
using System.Text;

public class ByteBuffer : IPooledObject
{
	public const int MaxStringLength = 32768;

	public static readonly UTF8Encoding Encoding = new UTF8Encoding();

	private const int InitialSize = 64;

	private const float GrowthFactor = 1.5f;

	private const int BufferSizeWarning = 134217728;

	public byte[] Buffer;

	public uint Position { get; private set; }

	public int Length => Buffer.Length;

	public bool IsInPool { get; set; }

	public ByteBuffer()
	{
		InitializeEmptyBuffer(64);
	}

	public ByteBuffer(int size)
	{
		InitializeEmptyBuffer(size);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void InitializeEmptyBuffer(int size)
	{
		Buffer = new byte[size];
	}

	public byte ReadByte()
	{
		if (Position >= Length)
		{
			return 0;
		}
		return Buffer[Position++];
	}

	public ReadOnlyMemory<byte> ReadBytes(int count)
	{
		if (Position + count > Length)
		{
			return default(ReadOnlyMemory<byte>);
		}
		ReadOnlyMemory<byte> result = new ReadOnlyMemory<byte>(Buffer, (int)Position, count);
		Position += (uint)count;
		return result;
	}

	public void WriteByte(byte value)
	{
		WriteCheckForSpace(1);
		Buffer[Position] = value;
		Position++;
	}

	public void WriteByte2(byte value0, byte value1)
	{
		WriteCheckForSpace(2);
		Buffer[Position] = value0;
		Buffer[Position + 1] = value1;
		Position += 2u;
	}

	public void WriteByte4(byte value0, byte value1, byte value2, byte value3)
	{
		WriteCheckForSpace(4);
		Buffer[Position] = value0;
		Buffer[Position + 1] = value1;
		Buffer[Position + 2] = value2;
		Buffer[Position + 3] = value3;
		Position += 4u;
	}

	public void WriteByte8(byte value0, byte value1, byte value2, byte value3, byte value4, byte value5, byte value6, byte value7)
	{
		WriteCheckForSpace(8);
		Buffer[Position] = value0;
		Buffer[Position + 1] = value1;
		Buffer[Position + 2] = value2;
		Buffer[Position + 3] = value3;
		Buffer[Position + 4] = value4;
		Buffer[Position + 5] = value5;
		Buffer[Position + 6] = value6;
		Buffer[Position + 7] = value7;
		Position += 8u;
	}

	public void WriteBytes(ReadOnlySpan<byte> buffer, ushort count)
	{
		WriteCheckForSpace(count);
		if (count == buffer.Length)
		{
			buffer.CopyTo(Buffer.AsSpan((int)Position));
		}
		else
		{
			for (int i = 0; i < count; i++)
			{
				Buffer[Position + i] = buffer[i];
			}
		}
		Position += count;
	}

	public void ReplaceByte(byte value, uint position)
	{
		Buffer[position] = value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void WriteCheckForSpace(ushort count)
	{
		if (Position + count >= Length)
		{
			int newLen = (int)Math.Ceiling((float)Length * 1.5f);
			IncreaseSize(Math.Max(newLen, (int)(Position + count)));
		}
	}

	public void EnsureCapacity(int size)
	{
		if (size > Length)
		{
			IncreaseSize(size);
		}
	}

	public void IncreaseSize(int newLen)
	{
		_ = 134217728;
		Array.Resize(ref Buffer, newLen);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SeekZero()
	{
		Position = 0u;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetPosition(uint position)
	{
		Position = position;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Advance(uint count)
	{
		Position += count;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Replace(byte[] buffer)
	{
		Buffer = buffer;
		Position = 0u;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ArraySegment<byte> ToArraySegment()
	{
		return new ArraySegment<byte>(Buffer, 0, (int)Position);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlySpan<byte> ToSpan()
	{
		return new ReadOnlySpan<byte>(Buffer, 0, (int)Position);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory<byte> ToMemory()
	{
		return new ReadOnlyMemory<byte>(Buffer, 0, (int)Position);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Span<byte> GetWriteSpan(int sizeHint)
	{
		EnsureCapacity((int)Position + sizeHint);
		return Buffer.AsSpan((int)Position, sizeHint);
	}

	public override string ToString()
	{
		return $"Size: {Length} - Position: {Position}";
	}

	public void OnReturn()
	{
		SeekZero();
	}
}
