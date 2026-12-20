using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct NetworkEvent : INetworkEvent, ISerializationCallbackReceiver
{
	public static readonly NetworkEvent Empty;

	public override string ToString()
	{
		return "NetworkEvent";
	}

	public void Serialize(ByteBufferWriter writer)
	{
	}

	public void Deserialize(ByteBufferReader reader)
	{
	}
}
public struct NetworkEvent<T>(T value) : INetworkEvent, ISerializationCallbackReceiver
{
	public T Value = value;

	public override string ToString()
	{
		return $"NetworkEvent1, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WriteGeneric(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadGeneric<T>();
	}
}
public struct NetworkEvent<T1, T2>(T1 value1, T2 value2) : INetworkEvent, ISerializationCallbackReceiver
{
	public T1 Value1 = value1;

	public T2 Value2 = value2;

	public override string ToString()
	{
		return $"NetworkEvent2, Value1: {Value1}, Value2: {Value2}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WriteGeneric(Value1);
		writer.WriteGeneric(Value2);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value1 = reader.ReadGeneric<T1>();
		Value2 = reader.ReadGeneric<T2>();
	}
}
public struct NetworkEvent<T1, T2, T3>(T1 value1, T2 value2, T3 value3) : INetworkEvent, ISerializationCallbackReceiver
{
	public T1 Value1 = value1;

	public T2 Value2 = value2;

	public T3 Value3 = value3;

	public override string ToString()
	{
		return $"NetworkEvent3, Value1: {Value1}, Value2: {Value2}, Value3: {Value3}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WriteGeneric(Value1);
		writer.WriteGeneric(Value2);
		writer.WriteGeneric(Value3);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value1 = reader.ReadGeneric<T1>();
		Value2 = reader.ReadGeneric<T2>();
		Value3 = reader.ReadGeneric<T3>();
	}
}
public struct NetworkEvent<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4) : INetworkEvent, ISerializationCallbackReceiver
{
	public T1 Value1 = value1;

	public T2 Value2 = value2;

	public T3 Value3 = value3;

	public T4 Value4 = value4;

	public override string ToString()
	{
		return $"NetworkEvent4, Value1: {Value1}, Value2: {Value2}, Value3: {Value3}, Value4: {Value4}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WriteGeneric(Value1);
		writer.WriteGeneric(Value2);
		writer.WriteGeneric(Value3);
		writer.WriteGeneric(Value4);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value1 = reader.ReadGeneric<T1>();
		Value2 = reader.ReadGeneric<T2>();
		Value3 = reader.ReadGeneric<T3>();
		Value4 = reader.ReadGeneric<T4>();
	}
}
public struct NetworkEvent<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5) : INetworkEvent, ISerializationCallbackReceiver
{
	public T1 Value1 = value1;

	public T2 Value2 = value2;

	public T3 Value3 = value3;

	public T4 Value4 = value4;

	public T5 Value5 = value5;

	public override string ToString()
	{
		return $"NetworkEvent5, Value1: {Value1}, Value2: {Value2}, Value3: {Value3}, Value4: {Value4}, Value5: {Value5}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WriteGeneric(Value1);
		writer.WriteGeneric(Value2);
		writer.WriteGeneric(Value3);
		writer.WriteGeneric(Value4);
		writer.WriteGeneric(Value5);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value1 = reader.ReadGeneric<T1>();
		Value2 = reader.ReadGeneric<T2>();
		Value3 = reader.ReadGeneric<T3>();
		Value4 = reader.ReadGeneric<T4>();
		Value5 = reader.ReadGeneric<T5>();
	}
}
public struct NetworkEvent<T1, T2, T3, T4, T5, T6>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6) : INetworkEvent, ISerializationCallbackReceiver
{
	public T1 Value1 = value1;

	public T2 Value2 = value2;

	public T3 Value3 = value3;

	public T4 Value4 = value4;

	public T5 Value5 = value5;

	public T6 Value6 = value6;

	public override string ToString()
	{
		return $"NetworkEvent6, Value1: {Value1}, Value2: {Value2}, Value3: {Value3}, Value4: {Value4}, Value5: {Value5}, Value6: {Value6}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WriteGeneric(Value1);
		writer.WriteGeneric(Value2);
		writer.WriteGeneric(Value3);
		writer.WriteGeneric(Value4);
		writer.WriteGeneric(Value5);
		writer.WriteGeneric(Value6);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value1 = reader.ReadGeneric<T1>();
		Value2 = reader.ReadGeneric<T2>();
		Value3 = reader.ReadGeneric<T3>();
		Value4 = reader.ReadGeneric<T4>();
		Value5 = reader.ReadGeneric<T5>();
		Value6 = reader.ReadGeneric<T6>();
	}
}
