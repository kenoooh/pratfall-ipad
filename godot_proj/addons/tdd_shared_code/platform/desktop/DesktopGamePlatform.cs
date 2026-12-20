using System;
using System.Collections.Generic;
using Godot;

public class DesktopGamePlatform : GamePlatformBase
{
	public override bool Init()
	{
		SaveDataManager.CreateDataPath();
		return true;
	}

	public override GamePlatformType GetPlatform()
	{
		return GamePlatformType.Desktop;
	}

	public override string GetPlatformName()
	{
		return "Desktop";
	}

	public override void SaveData(byte[] data, byte[] meta, StringName name, DataSaved onComplete)
	{
		SaveDataManager.SaveDataAsync(data, meta, name, onComplete);
	}

	public override void LoadData(StringName name, DataLoaded onComplete)
	{
		SaveDataManager.LoadDataAsync(name, onComplete);
	}

	public override void LoadMetaData(StringName name, DataLoaded onComplete)
	{
		SaveDataManager.LoadMetaDataAsync(name, onComplete);
	}

	public override void DeleteData(StringName name, DataDeleted onComplete)
	{
		SaveDataManager.DeleteDataAsync(name, onComplete);
	}

	public override void RenameData(StringName oldName, StringName newName, DataRenamed onComplete)
	{
		SaveDataManager.RenameDataAsync(oldName, newName, onComplete);
	}

	public override void GetSavedData(List<StringName> names, DataFound onComplete)
	{
		SaveDataManager.GetSavedData(names, onComplete);
	}

	public override string GetUserDataPath()
	{
		return SaveDataManager.UserDataPath;
	}

	public override bool IsSupportingDirectFileAccess()
	{
		return true;
	}

	public override GamePlatformUser GetUser()
	{
		return new GamePlatformUser
		{
			Name = System.Environment.UserName,
			Platform = GamePlatformType.Desktop
		};
	}
}
