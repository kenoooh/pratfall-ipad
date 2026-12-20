public interface IPooledObject
{
	bool IsInPool { get; set; }

	void OnReturn();
}
