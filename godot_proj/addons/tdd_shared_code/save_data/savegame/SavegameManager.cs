#define QH_CRASH_REPORTER_ENABLED
#define INCLUDE_LOGGING
using System;
using Godot;
using MemoryPack;

public static class SavegameManager
{
	public delegate void SaveDataCallback();

	private static MetaSavegame _metaSavegame;

	private static StringName _savegameName;

	private static StringName _savegameBackupName;

	private static bool _isSaving;

	private static bool _mainFileIsValid;

	private static ulong _lastSaveTime;

	public static bool CreateSavegameBackupOnSave { get; set; } = true;

	public static Savegame CurrentSavegame { get; private set; }

	public static bool IsInMemoryOnly { get; set; }

	public static event SaveDataCallback OnGameWillSave;

	public static event SaveDataCallback OnGameDidSave;

	public static void Setup(StringName savegameName, Action<SaveDataLoadResult, Savegame> onGameDidLoad = null)
	{
		_metaSavegame = new MetaSavegame
		{
			GameVersion = Game.Version.GetVersionNumber()
		};
		_savegameName = savegameName;
		_savegameBackupName = new StringName(string.Concat(savegameName, ".bak"));
		if (IsInMemoryOnly)
		{
			CurrentSavegame = new Savegame();
			CurrentSavegame.TriggerValidateSavegame();
			UpdateLastSaveTime();
			onGameDidLoad?.Invoke(SaveDataLoadResult.DataDoesNotExist, CurrentSavegame);
		}
		else
		{
			Load(onGameDidLoad);
		}
	}

	public static void Load(Action<SaveDataLoadResult, Savegame> onGameDidLoad = null)
	{
		LoadData(_savegameName, delegate(SaveDataLoadResult result, Savegame savegame)
		{
			_mainFileIsValid = result == SaveDataLoadResult.Success && savegame != null;
			if (_mainFileIsValid)
			{
				CurrentSavegame = savegame;
				CurrentSavegame.TriggerValidateSavegame();
				UpdateLastSaveTime();
				onGameDidLoad?.Invoke(result, CurrentSavegame);
			}
			else
			{
				LoadData(_savegameBackupName, delegate(SaveDataLoadResult backupResult, Savegame backupSavegame)
				{
					bool num = backupResult == SaveDataLoadResult.Success && backupSavegame != null;
					bool flag = result == SaveDataLoadResult.DataDoesNotExist;
					if (num)
					{
						CurrentSavegame = backupSavegame;
					}
					else
					{
						CurrentSavegame = new Savegame();
					}
					SaveDataLoadResult arg = ((!num) ? (flag ? backupResult : result) : SaveDataLoadResult.Success);
					CurrentSavegame.TriggerValidateSavegame();
					UpdateLastSaveTime();
					onGameDidLoad?.Invoke(arg, CurrentSavegame);
				});
			}
		});
	}

	public static void Save(double waitTime = 1.0, Action<SaveDataSaveResult> onGameDidSave = null)
	{
		if (_isSaving || CurrentSavegame == null || IsInMemoryOnly)
		{
			return;
		}
		_isSaving = true;
		OnGameWillSave?.Invoke();
		WaitJob.Create(delegate
		{
			ulong ticksMsec = Time.GetTicksMsec();
			CurrentSavegame.Playtime += ticksMsec - _lastSaveTime;
			UpdateLastSaveTime();
			byte[] data;
			byte[] meta;
			try
			{
				data = MemoryPackSerializer.Serialize<Savegame>(CurrentSavegame);
				meta = MemoryPackSerializer.Serialize(in _metaSavegame);
				_isSaving = false;
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
				_isSaving = false;
				onGameDidSave?.Invoke(SaveDataSaveResult.SerializationFailed);
				return;
			}
			CreateBackup(delegate
			{
				SaveDataQueue.Add(new SaveDataWriteBytesQueueItem
				{
					SavegameName = _savegameName,
					Data = data,
					Meta = meta,
					OnComplete = delegate(SaveDataSaveResult result)
					{
						_mainFileIsValid = result == SaveDataSaveResult.Success;
						if (result != SaveDataSaveResult.Success)
						{
							Log.Error($"Failed to save game: {result}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\save_data\\savegame\\SavegameManager.cs", 163);
						}
						OnGameDidSave?.Invoke();
						onGameDidSave?.Invoke(result);
					}
				});
			});
		}, waitTime);
	}

	public static void Delete(Action<SaveDataDeleteResult> onGameDidDelete = null)
	{
		if (!IsInMemoryOnly)
		{
			SaveDataQueue.Add(new SaveDataDeleteQueueItem
			{
				SavegameName = _savegameName,
				OnComplete = delegate(SaveDataDeleteResult result)
				{
					onGameDidDelete?.Invoke(result);
				}
			});
		}
	}

	public static Savegame TryDeserialize(byte[] data)
	{
		if (data == null || data.Length == 0)
		{
			return null;
		}
		try
		{
			return MemoryPackSerializer.Deserialize<Savegame>(data);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void LoadData(StringName savegameName, Action<SaveDataLoadResult, Savegame> onGameDidLoad)
	{
		SaveDataQueue.Add(new SaveDataLoadBytesQueueItem
		{
			SavegameName = savegameName,
			LoadMetaData = false,
			OnComplete = delegate(SaveDataLoadResult result, byte[] data, byte[] _)
			{
				Savegame savegame = null;
				try
				{
					if (result == SaveDataLoadResult.Success)
					{
						if (data != null && data.Length != 0)
						{
							savegame = MemoryPackSerializer.Deserialize<Savegame>(data);
						}
						if (savegame == null)
						{
							result = SaveDataLoadResult.DeserializationFailed;
						}
					}
				}
				catch (Exception exception)
				{
					CrashReporter.CaptureException(exception);
					result = SaveDataLoadResult.DeserializationFailed;
				}
				if (result == SaveDataLoadResult.DeserializationFailed)
				{
					Log.Error($"Failed to deserialize savegame '{savegameName}'", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\save_data\\savegame\\SavegameManager.cs", 252);
				}
				onGameDidLoad?.Invoke(result, savegame);
			}
		});
	}

	private static void CreateBackup(Action onComplete)
	{
		if (!CreateSavegameBackupOnSave || !_mainFileIsValid)
		{
			onComplete?.Invoke();
			return;
		}
		SaveDataQueue.Add(new SaveDataBackupQueueItem
		{
			Name = _savegameName,
			BackupName = _savegameBackupName,
			OnComplete = delegate
			{
				onComplete?.Invoke();
			}
		});
	}

	private static void UpdateLastSaveTime()
	{
		_lastSaveTime = Time.GetTicksMsec();
	}
}
