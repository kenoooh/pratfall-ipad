#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Runtime.CompilerServices;
using Godot;

public static class ByteBufferWriterCache<T>
{
	public delegate void WriteDelegate(ByteBufferWriter writer, T value);

	public static readonly WriteDelegate Write = Create();

	private static WriteDelegate Create()
	{
		if (typeof(T) == typeof(byte))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, byte>(ref v));
			};
		}
		if (typeof(T) == typeof(short))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, short>(ref v));
			};
		}
		if (typeof(T) == typeof(ushort))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, ushort>(ref v));
			};
		}
		if (typeof(T) == typeof(int))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, int>(ref v));
			};
		}
		if (typeof(T) == typeof(uint))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, uint>(ref v));
			};
		}
		if (typeof(T) == typeof(long))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, long>(ref v));
			};
		}
		if (typeof(T) == typeof(ulong))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, ulong>(ref v));
			};
		}
		if (typeof(T) == typeof(float))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, float>(ref v));
			};
		}
		if (typeof(T) == typeof(double))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, double>(ref v));
			};
		}
		if (typeof(T) == typeof(bool))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, bool>(ref v));
			};
		}
		if (typeof(T) == typeof(string))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, string>(ref v));
			};
		}
		if (typeof(T) == typeof(Vector2))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, Vector2>(ref v));
			};
		}
		if (typeof(T) == typeof(Vector3))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, Vector3>(ref v));
			};
		}
		if (typeof(T) == typeof(Vector2I))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, Vector2I>(ref v));
			};
		}
		if (typeof(T) == typeof(Vector3I))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, Vector3I>(ref v));
			};
		}
		if (typeof(T) == typeof(Vector4))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, Vector4>(ref v));
			};
		}
		if (typeof(T) == typeof(decimal))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, decimal>(ref v));
			};
		}
		if (typeof(T) == typeof(sbyte))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, sbyte>(ref v));
			};
		}
		if (typeof(T) == typeof(char))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, char>(ref v));
			};
		}
		if (typeof(T) == typeof(Color))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, Color>(ref v));
			};
		}
		if (typeof(T) == typeof(Quaternion))
		{
			return delegate(ByteBufferWriter w, T v)
			{
				w.Write(Unsafe.As<T, Quaternion>(ref v));
			};
		}
		return delegate
		{
			throw new NotSupportedException($"No writer registered for {typeof(T)}");
		};
	}
}
public static class ByteBufferWriterCache
{
	public static void WarmUp()
	{
		try
		{
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<byte>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<sbyte>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<short>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<ushort>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<int>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<uint>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<long>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<ulong>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<float>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<double>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<Half>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<decimal>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<bool>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<char>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<string>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<Vector2>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<Vector2I>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<Vector3>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<Vector3I>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<Vector4>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<Color>).TypeHandle);
			RuntimeHelpers.RunClassConstructor(typeof(ByteBufferWriterCache<Quaternion>).TypeHandle);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}
}
