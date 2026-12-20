using System;
using Godot;

public class SaveDataLoadBytesQueueItem : SaveDataQueueItemBase
{
	public Action<SaveDataLoadResult, byte[], byte[]> OnComplete;

	public StringName SavegameName;

	public bool LoadMetaData;

	protected override void Process()
	{
		if (LoadMetaData)
		{
			Game.Platform.LoadMetaData(SavegameName, delegate(SaveDataLoadResult metaResult, byte[] meta)
			{
				Game.Platform.LoadData(SavegameName, delegate(SaveDataLoadResult result, byte[] data)
				{
					OnComplete?.Invoke(result, data, meta);
					Complete();
				});
			});
		}
		else
		{
			Game.Platform.LoadData(SavegameName, delegate(SaveDataLoadResult result, byte[] data)
			{
				OnComplete?.Invoke(result, data, null);
				Complete();
			});
		}
	}
}
