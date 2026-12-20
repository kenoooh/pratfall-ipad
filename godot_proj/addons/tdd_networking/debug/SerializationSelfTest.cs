using System;
using System.Collections.Generic;

public sealed class SerializationSelfTest
{
	private const int PatternLength = 4096;

	private const int Seeds = 3;

	private readonly ByteBufferReader _reader = new ByteBufferReader(16384);

	private readonly ByteBufferWriter _writer = new ByteBufferWriter(16384);

	private readonly byte[] _pattern = new byte[4096];

	private readonly List<string> _failures = new List<string>();

	private int _checked;

	private uint _hash = 2166136261u;

	public static bool IsRequested()
	{
		return SystemArguments.HasFlag("--qh-serialization-test");
	}

	public void Check<T>(string name, bool partialRead = false) where T : struct, ISerializationCallbackReceiver
	{
		for (int seed = 0; seed < 3; seed++)
		{
			try
			{
				CheckStruct<T>(name, seed, partialRead);
			}
			catch (Exception ex)
			{
				_failures.Add($"{name} seed {seed}: {ex.GetType().Name} {ex.Message}");
			}
		}
	}

	public void CheckVar(string name, Func<NetworkVarBase> create)
	{
		for (int seed = 0; seed < 3; seed++)
		{
			try
			{
				CheckVar(name, create, seed);
			}
			catch (Exception ex)
			{
				_failures.Add($"{name} seed {seed}: {ex.GetType().Name} {ex.Message}");
			}
		}
	}

	private void CheckStruct<T>(string name, int seed, bool partialRead) where T : struct, ISerializationCallbackReceiver
	{
		FillPattern(seed);
		T first = default(T);
		_reader.CopyFrom(new ReadOnlySpan<byte>(_pattern));
		first.Deserialize(_reader);
		byte[] firstBytes = Write(ref first);
		T second = default(T);
		_reader.CopyFrom(new ReadOnlySpan<byte>(firstBytes));
		second.Deserialize(_reader);
		int consumed = (int)_reader.Position;
		byte[] secondBytes = Write(ref second);
		Report(name, seed, firstBytes, secondBytes, partialRead ? firstBytes.Length : consumed);
	}

	private void CheckVar(string name, Func<NetworkVarBase> create, int seed)
	{
		FillPattern(seed);
		NetworkVarBase first = create();
		_reader.CopyFrom(new ReadOnlySpan<byte>(_pattern));
		first.Deserialize(_reader);
		first.ApplyData();
		byte[] firstBytes = WriteVar(first);
		NetworkVarBase second = create();
		_reader.CopyFrom(new ReadOnlySpan<byte>(firstBytes));
		second.Deserialize(_reader);
		int consumed = (int)_reader.Position;
		second.ApplyData();
		byte[] secondBytes = WriteVar(second);
		Report(name, seed, firstBytes, secondBytes, consumed);
	}

	public void CheckEquality<T>(string name, NetworkVar<T> variable, T a, T aCopy, T b, string expected = "1,0,1")
	{
		int changes = 0;
		variable.EmitNetworkComponentError = false;
		variable.OnValueChanged += delegate
		{
			changes++;
		};
		variable.Value = a;
		int first = changes;
		variable.Value = aCopy;
		int second = changes - first;
		variable.Value = b;
		int third = changes - first - second;
		_checked++;
		string result = $"{first},{second},{third}";
		Log.Always("[sertest] EQ " + name + " " + result, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\debug\\SerializationSelfTest.cs", 123);
		if (result != expected)
		{
			_failures.Add($"{name}: change detection {result}, expected {expected}");
		}
	}

	public void Expect(string name, bool ok, string detail)
	{
		_checked++;
		Log.Always("[sertest] CHK " + name + " " + detail, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\debug\\SerializationSelfTest.cs", 134);
		if (!ok)
		{
			_failures.Add(name + ": " + detail);
		}
	}

	public bool Finish()
	{
		Log.Always($"[sertest] done: {_checked} checks, {_failures.Count} failed, hash {_hash:x8}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\debug\\SerializationSelfTest.cs", 141);
		for (int i = 0; i < _failures.Count; i++)
		{
			Log.Always("[sertest] FAIL " + _failures[i], Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\debug\\SerializationSelfTest.cs", 142);
		}
		return _failures.Count == 0;
	}

	private byte[] Write<T>(ref T value) where T : struct, ISerializationCallbackReceiver
	{
		_writer.Buffer.SeekZero();
		value.Serialize(_writer);
		return CopyWritten();
	}

	private byte[] WriteVar(NetworkVarBase value)
	{
		_writer.Buffer.SeekZero();
		value.Serialize(_writer);
		return CopyWritten();
	}

	private byte[] CopyWritten()
	{
		int length = (int)_writer.Position;
		byte[] bytes = new byte[length];
		byte[] source = _writer.Buffer.Buffer;
		for (int i = 0; i < length; i++)
		{
			bytes[i] = source[i];
		}
		return bytes;
	}

	private void Report(string name, int seed, byte[] firstBytes, byte[] secondBytes, int consumed)
	{
		_checked++;
		for (int i = 0; i < firstBytes.Length; i++)
		{
			_hash = (_hash ^ firstBytes[i]) * 16777619;
		}
		Log.Always($"[sertest] {name} {seed} {ToHex(firstBytes)}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\debug\\SerializationSelfTest.cs", 174);
		if (!SameBytes(firstBytes, secondBytes))
		{
			_failures.Add($"{name} seed {seed}: second write differs ({firstBytes.Length} vs {secondBytes.Length} bytes)");
		}
		else if (consumed != firstBytes.Length)
		{
			_failures.Add($"{name} seed {seed}: wrote {firstBytes.Length} bytes, reading them consumed {consumed}");
		}
	}

	private void FillPattern(int seed)
	{
		uint state = (uint)((int)(seed * 2654435761u) | 1);
		for (int i = 0; i < _pattern.Length; i++)
		{
			if (seed == 0)
			{
				_pattern[i] = 0;
				continue;
			}
			state ^= state << 13;
			state ^= state >> 17;
			state ^= state << 5;
			_pattern[i] = (byte)((state & 7) + 1);
		}
	}

	private static bool SameBytes(byte[] a, byte[] b)
	{
		if (a.Length != b.Length)
		{
			return false;
		}
		for (int i = 0; i < a.Length; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	private static string ToHex(byte[] bytes)
	{
		char[] chars = new char[bytes.Length * 2];
		for (int i = 0; i < bytes.Length; i++)
		{
			chars[i * 2] = "0123456789abcdef"[bytes[i] >> 4];
			chars[i * 2 + 1] = "0123456789abcdef"[bytes[i] & 0xF];
		}
		if (bytes.Length != 0)
		{
			return new string(chars);
		}
		return "-";
	}
}
