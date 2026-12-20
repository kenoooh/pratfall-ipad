using System;
using Godot;

public class SaveDataWriteBytesQueueItem : SaveDataQueueItemBase
{
	public Action<SaveDataSaveResult> OnComplete;

	public StringName SavegameName;

	public byte[] Data;

	public byte[] Meta;

	protected override void Process()
	{
		SaveDataQueue.StorageWriteOps++;
		long storageWriteBytes = SaveDataQueue.StorageWriteBytes;
		byte[] data = Data;
		int num = ((data != null) ? data.Length : 0);
		byte[] meta = Meta;
		SaveDataQueue.StorageWriteBytes = storageWriteBytes + (num + ((meta != null) ? meta.Length : 0));
		Game.Platform.SaveData(Data, Meta, SavegameName, delegate(SaveDataSaveResult result)
		{
			OnComplete?.Invoke(result);
			Complete();
		});
	}
}
