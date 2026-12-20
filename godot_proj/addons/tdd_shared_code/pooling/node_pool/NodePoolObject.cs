using Godot;

public class NodePoolObject<T> : IPooledObject where T : Node
{
	public T Target;

	public int UsageCount;

	public bool IsInPool { get; set; }

	public void OnReturn()
	{
	}
}
