#define INCLUDE_LOGGING
using System;
using System.Runtime.CompilerServices;
using Godot;

public class ByteBufferReader
{
	public readonly ByteBuffer Buffer;

	public uint Position => Buffer.Position;

	public int Length => Buffer.Length;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public NetworkId ReadNetworkId()
	{
		return ReadPackedUInt32();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public NetworkPath ReadNetworkPath()
	{
		NetworkPath networkPath = default(NetworkPath);
		networkPath.Deserialize(this);
		return networkPath;
	}

	public ByteBufferReader(int size)
	{
		Buffer = new ByteBuffer(size);
	}

	public void Replace(byte[] buffer)
	{
		Buffer.Replace(buffer);
	}

	public void CopyFrom(ReadOnlySpan<byte> source)
	{
		Buffer.EnsureCapacity(source.Length);
		source.CopyTo(Buffer.Buffer);
		Buffer.SeekZero();
	}

	public void CopyFrom(ReadOnlyMemory<byte> source)
	{
		Buffer.EnsureCapacity(source.Length);
		source.CopyTo(Buffer.Buffer);
		Buffer.SeekZero();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint ReadPackedUInt32()
	{
		byte a0 = ReadByte();
		if (a0 < 241)
		{
			return a0;
		}
		byte a1 = ReadByte();
		if (a0 >= 241 && a0 <= 248)
		{
			return (uint)(240 + 256 * (a0 - 241) + a1);
		}
		byte a2 = ReadByte();
		if (a0 == 249)
		{
			return (uint)(2288 + 256 * a1 + a2);
		}
		byte a3 = ReadByte();
		if (a0 == 250)
		{
			return (uint)(a1 + (a2 << 8) + (a3 << 16));
		}
		byte a4 = ReadByte();
		if (a0 >= 251)
		{
			return (uint)(a1 + (a2 << 8) + (a3 << 16) + (a4 << 24));
		}
		return 0u;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ulong ReadPackedUInt64()
	{
		byte a0 = ReadByte();
		if (a0 < 241)
		{
			return a0;
		}
		byte a1 = ReadByte();
		if (a0 >= 241 && a0 <= 248)
		{
			return (ulong)(240 + 256 * ((long)a0 - 241L) + a1);
		}
		byte a2 = ReadByte();
		if (a0 == 249)
		{
			return (ulong)(2288 + 256L * (long)a1 + a2);
		}
		byte a3 = ReadByte();
		if (a0 == 250)
		{
			return a1 + ((ulong)a2 << 8) + ((ulong)a3 << 16);
		}
		byte a4 = ReadByte();
		if (a0 == 251)
		{
			return a1 + ((ulong)a2 << 8) + ((ulong)a3 << 16) + ((ulong)a4 << 24);
		}
		byte a5 = ReadByte();
		if (a0 == 252)
		{
			return a1 + ((ulong)a2 << 8) + ((ulong)a3 << 16) + ((ulong)a4 << 24) + ((ulong)a5 << 32);
		}
		byte a6 = ReadByte();
		if (a0 == 253)
		{
			return a1 + ((ulong)a2 << 8) + ((ulong)a3 << 16) + ((ulong)a4 << 24) + ((ulong)a5 << 32) + ((ulong)a6 << 40);
		}
		byte a7 = ReadByte();
		if (a0 == 254)
		{
			return a1 + ((ulong)a2 << 8) + ((ulong)a3 << 16) + ((ulong)a4 << 24) + ((ulong)a5 << 32) + ((ulong)a6 << 40) + ((ulong)a7 << 48);
		}
		byte a8 = ReadByte();
		if (a0 == byte.MaxValue)
		{
			return a1 + ((ulong)a2 << 8) + ((ulong)a3 << 16) + ((ulong)a4 << 24) + ((ulong)a5 << 32) + ((ulong)a6 << 40) + ((ulong)a7 << 48) + ((ulong)a8 << 56);
		}
		return 0uL;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public byte ReadByte()
	{
		return Buffer.ReadByte();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public sbyte ReadSByte()
	{
		return (sbyte)Buffer.ReadByte();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public short ReadInt16()
	{
		return (short)(ushort)((ushort)(0 | Buffer.ReadByte()) | (ushort)(Buffer.ReadByte() << 8));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ushort ReadUInt16()
	{
		return (ushort)((ushort)(0 | Buffer.ReadByte()) | (ushort)(Buffer.ReadByte() << 8));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int ReadInt32()
	{
		return 0 | Buffer.ReadByte() | (Buffer.ReadByte() << 8) | (Buffer.ReadByte() << 16) | (Buffer.ReadByte() << 24);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint ReadUInt32()
	{
		return (uint)(0 | Buffer.ReadByte() | (Buffer.ReadByte() << 8) | (Buffer.ReadByte() << 16) | (Buffer.ReadByte() << 24));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public long ReadInt64()
	{
		long num = 0L;
		ulong other = Buffer.ReadByte();
		long num2 = num | (long)other;
		other = (ulong)Buffer.ReadByte() << 8;
		long num3 = num2 | (long)other;
		other = (ulong)Buffer.ReadByte() << 16;
		long num4 = num3 | (long)other;
		other = (ulong)Buffer.ReadByte() << 24;
		long num5 = num4 | (long)other;
		other = (ulong)Buffer.ReadByte() << 32;
		long num6 = num5 | (long)other;
		other = (ulong)Buffer.ReadByte() << 40;
		long num7 = num6 | (long)other;
		other = (ulong)Buffer.ReadByte() << 48;
		long num8 = num7 | (long)other;
		other = (ulong)Buffer.ReadByte() << 56;
		return num8 | (long)other;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ulong ReadUInt64()
	{
		long num = 0L;
		ulong other = Buffer.ReadByte();
		long num2 = num | (long)other;
		other = (ulong)Buffer.ReadByte() << 8;
		long num3 = num2 | (long)other;
		other = (ulong)Buffer.ReadByte() << 16;
		long num4 = num3 | (long)other;
		other = (ulong)Buffer.ReadByte() << 24;
		long num5 = num4 | (long)other;
		other = (ulong)Buffer.ReadByte() << 32;
		long num6 = num5 | (long)other;
		other = (ulong)Buffer.ReadByte() << 40;
		long num7 = num6 | (long)other;
		other = (ulong)Buffer.ReadByte() << 48;
		long num8 = num7 | (long)other;
		other = (ulong)Buffer.ReadByte() << 56;
		return (ulong)num8 | other;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public decimal ReadDecimal()
	{
		return new decimal(new int[4]
		{
			ReadInt32(),
			ReadInt32(),
			ReadInt32(),
			ReadInt32()
		});
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float ReadSingle()
	{
		return BitConverter.Int32BitsToSingle(ReadInt32());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double ReadDouble()
	{
		return BitConverter.Int64BitsToDouble(ReadInt64());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string ReadString(string defaultValue = null)
	{
		ushort numBytes = ReadUInt16();
		if (numBytes == ushort.MaxValue)
		{
			return defaultValue ?? string.Empty;
		}
		if (numBytes == 0)
		{
			return string.Empty;
		}
		if (numBytes >= 32768)
		{
			Log.Error($"Deserialize(string) invalid length:\n{numBytes}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\serialization\\ByteBufferReader.cs", 301);
			return defaultValue;
		}
		ReadOnlyMemory<byte> buffer = Buffer.ReadBytes(numBytes);
		return ByteBuffer.Encoding.GetString(buffer.Span);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public char ReadChar()
	{
		return (char)Buffer.ReadByte();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool ReadBoolean()
	{
		return Buffer.ReadByte() == 1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory<byte> ReadBytes(int count)
	{
		if (count < 0)
		{
			return null;
		}
		return Buffer.ReadBytes(count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyMemory<byte> ReadBytesAndSize()
	{
		ushort sz = ReadUInt16();
		if (sz == 0)
		{
			return default(ReadOnlyMemory<byte>);
		}
		return ReadBytes(sz);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2 ReadVector2()
	{
		return new Vector2(ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector2I ReadVector2I()
	{
		return new Vector2I(ReadInt32(), ReadInt32());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3I ReadVector3I()
	{
		return new Vector3I(ReadInt32(), ReadInt32(), ReadInt32());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3 ReadVector3()
	{
		return new Vector3(ReadSingle(), ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector4 ReadVector4()
	{
		return new Vector4(ReadSingle(), ReadSingle(), ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Color ReadColor()
	{
		return new Color(ReadSingle(), ReadSingle(), ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Quaternion ReadQuaternion()
	{
		return new Quaternion(ReadSingle(), ReadSingle(), ReadSingle(), ReadSingle());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T ReadGeneric<T>()
	{
		return ByteBufferReaderCache<T>.Read(this);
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
