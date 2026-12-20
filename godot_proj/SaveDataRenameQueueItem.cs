using System;
using Godot;

public class SaveDataRenameQueueItem : SaveDataQueueItemBase
{
	public Action<SaveDataRenameResult> OnComplete;

	public StringName OldName;

	public StringName NewName;

	protected override void Process()
	{
		SaveDataQueue.StorageWriteOps++;
		Game.Platform.RenameData(OldName, NewName, delegate(SaveDataRenameResult result)
		{
			OnComplete?.Invoke(result);
			Complete();
		});
	}
}
