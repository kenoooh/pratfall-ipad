#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Runtime.CompilerServices;
using Godot;

public static class ByteBufferReaderCache<T>
{
	public delegate T ReadDelegate(ByteBufferReader reader);

	public static readonly ReadDelegate Read = Create();

	private static ReadDelegate Create()
	{
		if (typeof(T) == typeof(byte))
		{
			return delegate(ByteBufferReader r)
			{
				byte source = r.ReadByte();
				return Unsafe.As<byte, T>(ref source);
			};
		}
		if (typeof(T) == typeof(short))
		{
			return delegate(ByteBufferReader r)
			{
				short source = r.ReadInt16();
				return Unsafe.As<short, T>(ref source);
			};
		}
		if (typeof(T) == typeof(ushort))
		{
			return delegate(ByteBufferReader r)
			{
				ushort source = r.ReadUInt16();
				return Unsafe.As<ushort, T>(ref source);
			};
		}
		if (typeof(T) == typeof(int))
		{
			return delegate(ByteBufferReader r)
			{
				int source = r.ReadInt32();
				return Unsafe.As<int, T>(ref source);
			};
		}
		if (typeof(T) == typeof(uint))
		{
			return delegate(ByteBufferReader r)
			{
				uint source = r.ReadUInt32();
				return Unsafe.As<uint, T>(ref source);
			};
		}
		if (typeof(T) == typeof(long))
		{
			return delegate(ByteBufferReader r)
			{
				long source = r.ReadInt64();
				return Unsafe.As<long, T>(ref source);
			};
		}
		if (typeof(T) == typeof(ulong))
		{
			return delegate(ByteBufferReader r)
			{
				ulong source = r.ReadUInt64();
				return Unsafe.As<ulong, T>(ref source);
			};
		}
		if (typeof(T) == typeof(float))
		{
			return delegate(ByteBufferReader r)
			{
				float source = r.ReadSingle();
				return Unsafe.As<float, T>(ref source);
			};
		}
		if (typeof(T) == typeof(double))
		{
			return delegate(ByteBufferReader r)
			{
				double source = r.ReadDouble();
				return Unsafe.As<double, T>(ref source);
			};
		}
		if (typeof(T) == typeof(bool))
		{
			return delegate(ByteBufferReader r)
			{
				bool source = r.ReadBoolean();
				return Unsafe.As<bool, T>(ref source);
			};
		}
		if (typeof(T) == typeof(string))
		{
			return (ByteBufferReader r) => (T)(object)r.ReadString();
		}
		if (typeof(T) == typeof(Vector2))
		{
			return delegate(ByteBufferReader r)
			{
				Vector2 source = r.ReadVector2();
				return Unsafe.As<Vector2, T>(ref source);
			};
		}
		if (typeof(T) == typeof(Vector3))
		{
			return delegate(ByteBufferReader r)
			{
				Vector3 source = r.ReadVector3();
				return Unsafe.As<Vector3, T>(ref source);
			};
		}
		if (typeof(T) == typeof(Vector2I))
		{
			return delegate(ByteBufferReader r)
			{
				Vector2I source = r.ReadVector2I();
				return Unsafe.As<Vector2I, T>(ref source);
			};
		}
		if (typeof(T) == typeof(Vector3I))
		{
			return delegate(ByteBufferReader r)
			{
				Vector3I source = r.ReadVector3I();
				return Unsafe.As<Vector3I, T>(ref source);
			};
		}
		if (typeof(T) == typeof(Vector4))
		{
			return delegate(ByteBufferReader r)
			{
				Vector4 source = r.ReadVector4();
				return Unsafe.As<Vector4, T>(ref source);
			};
		}
		if (typeof(T) == typeof(decimal))
		{
			return delegate(ByteBufferReader r)
			{
				decimal source = r.ReadDecimal();
				return Unsafe.As<decimal, T>(ref source);
			};
		}
		if (typeof(T) == typeof(sbyte))
		{
			return delegate(ByteBufferReader r)
			{
				sbyte source = r.ReadSByte();
				return Unsafe.As<sbyte, T>(ref source);
			};
		}
		if (typeof(T) == typeof(char))
		{
			return delegate(ByteBufferReader r)
			{
				char source = r.ReadChar();
				return Unsafe.As<char, T>(ref source);
			};
		}
		if (typeof(T) == typeof(Color))
		{
			return delegate(ByteBufferReader r)
			{
				Color source = r.ReadColor();
				return Unsafe.As<Color, T>(ref source);
			};
		}
		if (typeof(T) == typeof(Quaternion))
		{
			return delegate(ByteBufferReader r)
			{
				Quaternion source = r.ReadQuaternion();
				return Unsafe.As<Quaternion, T>(ref source);
			};
		}
		return delegate
		{
			throw new NotSupportedException($"No reader registered for {typeof(T)}");
		};
	}
}
public static class ByteBufferReaderCache
{
	public static void WarmUp()
	{
		try
		{
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<byte>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<sbyte>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<short>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<ushort>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<int>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<uint>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<long>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<ulong>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<float>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<double>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<decimal>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<bool>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<char>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<string>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<Vector2>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<Vector2I>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<Vector3>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<Vector3I>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<Vector4>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<Color>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferReaderCache<Quaternion>).TypeHandle);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}
}
