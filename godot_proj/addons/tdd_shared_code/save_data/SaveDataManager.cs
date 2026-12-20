#define QH_CRASH_REPORTER_ENABLED
#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Godot;

public static class SaveDataManager
{
	private const string SaveDataExtension = ".sav";

	private const string MetaDataExtension = ".meta.sav";

	public static string SaveDataPath { get; private set; } = "user://save_data";

	public static string UserDataPath => "user://user_data";

	public static void CreateDataPath(string overrideSaveDataPath = null)
	{
		if (!string.IsNullOrEmpty(overrideSaveDataPath))
		{
			SaveDataPath = Path.Combine(overrideSaveDataPath, "save_data");
		}
		if (!DirAccess.DirExistsAbsolute(SaveDataPath))
		{
			DirAccess.MakeDirAbsolute(SaveDataPath);
		}
		if (!DirAccess.DirExistsAbsolute(UserDataPath))
		{
			DirAccess.MakeDirAbsolute(UserDataPath);
		}
	}

	public static async Task SaveDataAsync(byte[] data, byte[] meta, StringName name, GamePlatformBase.DataSaved onComplete)
	{
		SaveDataSaveResult result;
		try
		{
			result = await Task.Run(delegate
			{
				if (data != null)
				{
					using Godot.FileAccess fileAccess = Godot.FileAccess.Open(GetDataPath(name), Godot.FileAccess.ModeFlags.Write);
					if (!fileAccess.IsValid())
					{
						return SaveDataSaveResult.OpenFileFailed;
					}
					if (!fileAccess.StoreBuffer(data))
					{
						return SaveDataSaveResult.WriteFileFailed;
					}
				}
				if (meta != null)
				{
					using Godot.FileAccess fileAccess2 = Godot.FileAccess.Open(GetMetaDataPath(name), Godot.FileAccess.ModeFlags.Write);
					if (!fileAccess2.IsValid())
					{
						return SaveDataSaveResult.OpenFileFailed;
					}
					if (!fileAccess2.StoreBuffer(meta))
					{
						return SaveDataSaveResult.WriteFileFailed;
					}
				}
				return SaveDataSaveResult.Success;
			});
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			result = SaveDataSaveResult.GenericError;
		}
		if (ThreadHelper.IsMainThread())
		{
			onComplete?.Invoke(result);
			return;
		}
		Log.Error("SaveDataAsync returned not on main thread", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\save_data\\SaveDataManager.cs", 95);
		MainThreadDispatcher.Instance.Enqueue(delegate
		{
			onComplete?.Invoke(result);
		});
	}

	public static SaveDataSaveResult SaveData(byte[] data, byte[] meta, StringName name)
	{
		try
		{
			if (data != null)
			{
				using Godot.FileAccess file = Godot.FileAccess.Open(GetDataPath(name), Godot.FileAccess.ModeFlags.Write);
				if (!file.IsValid())
				{
					return SaveDataSaveResult.OpenFileFailed;
				}
				if (!file.StoreBuffer(data))
				{
					return SaveDataSaveResult.WriteFileFailed;
				}
			}
			if (meta != null)
			{
				using Godot.FileAccess file2 = Godot.FileAccess.Open(GetMetaDataPath(name), Godot.FileAccess.ModeFlags.Write);
				if (!file2.IsValid())
				{
					return SaveDataSaveResult.OpenFileFailed;
				}
				if (!file2.StoreBuffer(meta))
				{
					return SaveDataSaveResult.WriteFileFailed;
				}
			}
			return SaveDataSaveResult.Success;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return SaveDataSaveResult.GenericError;
		}
	}

	public static async Task LoadDataAsync(StringName name, GamePlatformBase.DataLoaded onComplete)
	{
		await LoadFileAsync(GetDataPath(name), onComplete);
	}

	public static async Task LoadMetaDataAsync(StringName name, GamePlatformBase.DataLoaded onComplete)
	{
		await LoadFileAsync(GetMetaDataPath(name), onComplete);
	}

	private static async Task LoadFileAsync(string filePath, GamePlatformBase.DataLoaded onComplete)
	{
		byte[] data = null;
		SaveDataLoadResult result;
		try
		{
			(result, data) = await Task.Run(delegate
			{
				if (!Godot.FileAccess.FileExists(filePath))
				{
					return ((SaveDataLoadResult Success, byte[]))(Success: SaveDataLoadResult.DataDoesNotExist, null);
				}
				using Godot.FileAccess fileAccess = Godot.FileAccess.Open(filePath, Godot.FileAccess.ModeFlags.Read);
				if (!fileAccess.IsValid())
				{
					return ((SaveDataLoadResult Success, byte[]))(Success: SaveDataLoadResult.OpenFileFailed, null);
				}
				return (Success: SaveDataLoadResult.Success, fileAccess.GetBuffer((long)fileAccess.GetLength()));
			});
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			result = SaveDataLoadResult.GenericError;
		}
		if (ThreadHelper.IsMainThread())
		{
			onComplete?.Invoke(result, data);
			return;
		}
		Log.Error("LoadFileAsync returned not on main thread", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\save_data\\SaveDataManager.cs", 194);
		MainThreadDispatcher.Instance.Enqueue(delegate
		{
			onComplete?.Invoke(result, data);
		});
	}

	public static (SaveDataLoadResult result, byte[] data) LoadData(StringName name)
	{
		return LoadFile(GetDataPath(name));
	}

	public static (SaveDataLoadResult result, byte[] data) LoadMetaData(StringName name)
	{
		return LoadFile(GetMetaDataPath(name));
	}

	private static (SaveDataLoadResult result, byte[] data) LoadFile(string filePath)
	{
		try
		{
			if (!Godot.FileAccess.FileExists(filePath))
			{
				return (result: SaveDataLoadResult.DataDoesNotExist, data: null);
			}
			using Godot.FileAccess file = Godot.FileAccess.Open(filePath, Godot.FileAccess.ModeFlags.Read);
			if (!file.IsValid())
			{
				return (result: SaveDataLoadResult.OpenFileFailed, data: null);
			}
			return (result: SaveDataLoadResult.Success, data: file.GetBuffer((long)file.GetLength()));
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return (result: SaveDataLoadResult.GenericError, data: null);
		}
	}

	public static async Task DeleteDataAsync(StringName name, GamePlatformBase.DataDeleted onComplete)
	{
		SaveDataDeleteResult result;
		try
		{
			result = await Task.Run(delegate
			{
				string dataPath = GetDataPath(name);
				if (Godot.FileAccess.FileExists(dataPath) && DirAccess.RemoveAbsolute(dataPath) != Error.Ok)
				{
					return SaveDataDeleteResult.GenericError;
				}
				string metaDataPath = GetMetaDataPath(name);
				return (Godot.FileAccess.FileExists(metaDataPath) && DirAccess.RemoveAbsolute(metaDataPath) != Error.Ok) ? SaveDataDeleteResult.GenericError : SaveDataDeleteResult.Success;
			});
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			result = SaveDataDeleteResult.GenericError;
		}
		if (ThreadHelper.IsMainThread())
		{
			onComplete?.Invoke(result);
			return;
		}
		Log.Error("DeleteDataAsync returned not on main thread", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\save_data\\SaveDataManager.cs", 283);
		MainThreadDispatcher.Instance.Enqueue(delegate
		{
			onComplete?.Invoke(result);
		});
	}

	public static SaveDataDeleteResult DeleteData(StringName name)
	{
		try
		{
			string filePath = GetDataPath(name);
			if (Godot.FileAccess.FileExists(filePath) && DirAccess.RemoveAbsolute(filePath) != Error.Ok)
			{
				return SaveDataDeleteResult.GenericError;
			}
			string metaFilePath = GetMetaDataPath(name);
			if (Godot.FileAccess.FileExists(metaFilePath) && DirAccess.RemoveAbsolute(metaFilePath) != Error.Ok)
			{
				return SaveDataDeleteResult.GenericError;
			}
			return SaveDataDeleteResult.Success;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return SaveDataDeleteResult.GenericError;
		}
	}

	public static async Task RenameDataAsync(StringName oldName, StringName newName, GamePlatformBase.DataRenamed onComplete)
	{
		SaveDataRenameResult result;
		try
		{
			result = await Task.Run(delegate
			{
				string dataPath = GetDataPath(oldName);
				string metaDataPath = GetMetaDataPath(oldName);
				string dataPath2 = GetDataPath(newName);
				string metaDataPath2 = GetMetaDataPath(newName);
				if (Godot.FileAccess.FileExists(dataPath) && DirAccess.RenameAbsolute(dataPath, dataPath2) != Error.Ok)
				{
					return SaveDataRenameResult.GenericError;
				}
				return (Godot.FileAccess.FileExists(metaDataPath) && DirAccess.RenameAbsolute(metaDataPath, metaDataPath2) != Error.Ok) ? SaveDataRenameResult.GenericError : SaveDataRenameResult.Success;
			});
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			result = SaveDataRenameResult.GenericError;
		}
		if (ThreadHelper.IsMainThread())
		{
			onComplete?.Invoke(result);
			return;
		}
		Log.Error("RenameDataAsync returned not on main thread", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\save_data\\SaveDataManager.cs", 381);
		MainThreadDispatcher.Instance.Enqueue(delegate
		{
			onComplete?.Invoke(result);
		});
	}

	public static SaveDataRenameResult RenameData(StringName oldName, StringName newName)
	{
		try
		{
			string oldFilePath = GetDataPath(oldName);
			string oldMetaFilePath = GetMetaDataPath(oldName);
			string newFilePath = GetDataPath(newName);
			string newMetaFilePath = GetMetaDataPath(newName);
			if (Godot.FileAccess.FileExists(oldFilePath) && DirAccess.RenameAbsolute(oldFilePath, newFilePath) != Error.Ok)
			{
				return SaveDataRenameResult.GenericError;
			}
			if (Godot.FileAccess.FileExists(oldMetaFilePath) && DirAccess.RenameAbsolute(oldMetaFilePath, newMetaFilePath) != Error.Ok)
			{
				return SaveDataRenameResult.GenericError;
			}
			return SaveDataRenameResult.Success;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return SaveDataRenameResult.GenericError;
		}
	}

	public static void GetSavedData(List<StringName> names, GamePlatformBase.DataFound onComplete)
	{
		names.Clear();
		try
		{
			using DirAccess directory = DirAccess.Open(SaveDataPath);
			directory.ListDirBegin();
			try
			{
				string fileName = directory.GetNext();
				while (!string.IsNullOrEmpty(fileName))
				{
					if (!directory.CurrentIsDir() && fileName.EndsWith(".sav") && !fileName.EndsWith(".meta.sav"))
					{
						names.Add(new StringName(Path.GetFileNameWithoutExtension(fileName)));
					}
					fileName = directory.GetNext();
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			directory.ListDirEnd();
			onComplete?.Invoke(SaveDataGetResult.Success, names);
		}
		catch (Exception exception2)
		{
			CrashReporter.CaptureException(exception2);
			onComplete?.Invoke(SaveDataGetResult.GenericError, names);
		}
	}

	public static bool DataExists(StringName name)
	{
		if (!Godot.FileAccess.FileExists(GetDataPath(name)))
		{
			return Godot.FileAccess.FileExists(GetMetaDataPath(name));
		}
		return true;
	}

	private static string GetDataPath(StringName name)
	{
		return $"{SaveDataPath}/{name}.{".sav"}";
	}

	private static string GetMetaDataPath(StringName name)
	{
		return $"{SaveDataPath}/{name}.{".meta.sav"}";
	}
}
