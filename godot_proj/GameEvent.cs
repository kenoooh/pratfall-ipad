using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct GameEvent : IGameEvent
{
	public static readonly GameEvent Empty = new GameEvent();

	public GameEvent()
	{
	}
}
public struct GameEvent<T>(T value) : IGameEvent
{
	public T Value { get; set; } = value;
}
public struct GameEvent<T1, T2>(T1 value1, T2 value2) : IGameEvent
{
	public T1 Value1 { get; set; } = value1;

	public T2 Value2 { get; set; } = value2;
}
public struct GameEvent<T1, T2, T3>(T1 value1, T2 value2, T3 value3) : IGameEvent
{
	public T1 Value1 { get; set; } = value1;

	public T2 Value2 { get; set; } = value2;

	public T3 Value3 { get; set; } = value3;
}
public struct GameEvent<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4) : IGameEvent
{
	public T1 Value1 { get; set; } = value1;

	public T2 Value2 { get; set; } = value2;

	public T3 Value3 { get; set; } = value3;

	public T4 Value4 { get; set; } = value4;
}
public struct GameEvent<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5) : IGameEvent
{
	public T1 Value1 { get; set; } = value1;

	public T2 Value2 { get; set; } = value2;

	public T3 Value3 { get; set; } = value3;

	public T4 Value4 { get; set; } = value4;

	public T5 Value5 { get; set; } = value5;
}
public struct GameEvent<T1, T2, T3, T4, T5, T6>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6) : IGameEvent
{
	public T1 Value1 { get; set; } = value1;

	public T2 Value2 { get; set; } = value2;

	public T3 Value3 { get; set; } = value3;

	public T4 Value4 { get; set; } = value4;

	public T5 Value5 { get; set; } = value5;

	public T6 Value6 { get; set; } = value6;
}
