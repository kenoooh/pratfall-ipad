using System;
using Godot;

public class SaveDataBackupQueueItem : SaveDataQueueItemBase
{
	public Action<SaveDataRenameResult> OnComplete;

	public StringName Name;

	public StringName BackupName;

	protected override void Process()
	{
		SaveDataQueue.StorageWriteOps++;
		Game.Platform.BackupData(Name, BackupName, delegate(SaveDataRenameResult result)
		{
			OnComplete?.Invoke(result);
			Complete();
		});
	}
}
