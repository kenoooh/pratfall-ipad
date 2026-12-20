using System;
using Godot;

public class SaveDataDeleteQueueItem : SaveDataQueueItemBase
{
	public Action<SaveDataDeleteResult> OnComplete;

	public StringName SavegameName;

	protected override void Process()
	{
		SaveDataQueue.StorageWriteOps++;
		Game.Platform.DeleteData(SavegameName, delegate(SaveDataDeleteResult result)
		{
			OnComplete?.Invoke(result);
			Complete();
		});
	}
}
