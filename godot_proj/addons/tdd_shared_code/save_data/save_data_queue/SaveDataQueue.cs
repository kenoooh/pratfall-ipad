using System.Collections.Generic;

public static class SaveDataQueue
{
	public static int StorageWriteOps;

	public static long StorageWriteBytes;

	private static readonly Queue<SaveDataQueueItemBase> Queue = new Queue<SaveDataQueueItemBase>();

	private static SaveDataQueueItemBase _currentItem;

	public static void Add(SaveDataQueueItemBase item)
	{
		Queue.Enqueue(item);
		ProcessQueue();
	}

	public static int GetQueueCount()
	{
		return Queue.Count;
	}

	public static void Clear()
	{
		Queue.Clear();
	}

	private static void ProcessQueue()
	{
		if (_currentItem == null && Queue.Count != 0)
		{
			_currentItem = Queue.Dequeue();
			_currentItem.Start(delegate
			{
				_currentItem = null;
				ProcessQueue();
			});
		}
	}
}
