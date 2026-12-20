public interface ITaskQueueItem
{
	void Start(in TaskHandle handle);

	void Cancel();
}
