using System.Collections.Generic;
using Godot;
using Godot.Collections;
using MemoryPack;
using MemoryPack.Formatters;
using MemoryPack.Internal;

[MemoryPackable(GenerateType.Object)]
public class Savegame : IMemoryPackable<Savegame>, IMemoryPackFormatterRegister
{
	private static Godot.Collections.Dictionary<string, Variant> _data = new Godot.Collections.Dictionary<string, Variant>();

	[MemoryPackOrder(0)]
	public ulong Playtime { get; set; }

	[MemoryPackOrder(1)]
	public bool DebugPerformanceMonitorLimitSamples { get; set; } = true;

	[MemoryPackOrder(2)]
	public int DebugPerformanceMonitorMaxSamples { get; set; } = 600;

	[MemoryPackOrder(3)]
	public List<PerformanceMonitorType> DebugPerformanceMonitorEnabledTypes { get; set; } = new List<PerformanceMonitorType>();

	[MemoryPackOrder(4)]
	public int PlayerColorIndex { get; set; }

	[MemoryPackOrder(5)]
	public int NoseColorIndex { get; set; }

	[MemoryPackOrder(6)]
	public int ShirtColorIndex { get; set; } = 16;

	[MemoryPackOrder(7)]
	public List<string> EquippedCosmeticConfigs { get; set; } = new List<string>();

	[MemoryPackOrder(8)]
	public List<string> UnlockedCreatorCodes { get; set; } = new List<string>();

	[MemoryPackOrder(9)]
	public List<string> NewlyUnlockedStats { get; set; } = new List<string>();

	[MemoryPackOrder(10)]
	public uint RunCount { get; set; }

	[MemoryPackOrder(11)]
	public uint SuccessfulRunCount { get; set; }

	[MemoryPackOrder(12)]
	public uint FailedRunCount => RunCount - SuccessfulRunCount;

	[MemoryPackOrder(13)]
	public int FlareThrowCount { get; set; }

	[MemoryPackOrder(14)]
	public int PlayerCatchCount { get; set; }

	[MemoryPackOrder(15)]
	public int DeathByExplosionCount { get; set; }

	[MemoryPackOrder(16)]
	public int DirectPlayerRevivesCount { get; set; }

	[MemoryPackOrder(17)]
	public int IndirectRevivesCount { get; set; }

	[MemoryPackOrder(18)]
	public int DepthDescendedAmount { get; set; }

	[MemoryPackOrder(19)]
	public int TotalDeaths { get; set; }

	[MemoryPackOrder(20)]
	public int TotalWins { get; set; }

	[MemoryPackOrder(21)]
	public List<string> UnlockedStatConfigs { get; set; } = new List<string>();

	[MemoryPackOrder(22)]
	public System.Collections.Generic.Dictionary<string, float> SavedVoiceGainLevels { get; set; } = new System.Collections.Generic.Dictionary<string, float>();

	[MemoryPackOrder(23)]
	public int CurrentGold { get; set; }

	[MemoryPackOrder(24)]
	public int PantsColorIndex { get; set; } = 10;

	[MemoryPackOrder(25)]
	public int ShoeColorIndex { get; set; } = 33;

	[MemoryPackOrder(26)]
	public List<string> UnlockedVendingMachineCosmetics { get; set; } = new List<string>();

	[MemoryPackOrder(27)]
	public List<List<string>> SavedCharacterEditorPresets { get; set; } = new List<List<string>>();

	[MemoryPackOrder(28)]
	public bool HadFirstVendingMachineRoll { get; set; }

	[MemoryPackOrder(29)]
	public int TotalCollectedGold { get; set; }

	[MemoryPackOrder(30)]
	public int TotalWormsChasedAway { get; set; }

	[MemoryPackOrder(31)]
	public string FlagRegion { get; set; } = "";

	[MemoryPackOrder(32)]
	public List<LocalBlockListEntry> LocalBlockList { get; set; } = new List<LocalBlockListEntry>();

	[MemoryPackOrder(33)]
	public System.Collections.Generic.Dictionary<string, string> CustomGameSettings { get; set; } = new System.Collections.Generic.Dictionary<string, string>();

	public void TriggerValidateSavegame()
	{
		ValidateSavegame();
	}

	private void ValidateSavegame()
	{
		if (EquippedCosmeticConfigs == null)
		{
			EquippedCosmeticConfigs = new List<string>();
		}
		if (UnlockedCreatorCodes == null)
		{
			UnlockedCreatorCodes = new List<string>();
		}
		if (NewlyUnlockedStats == null)
		{
			NewlyUnlockedStats = new List<string>();
		}
		if (UnlockedVendingMachineCosmetics == null)
		{
			UnlockedVendingMachineCosmetics = new List<string>();
		}
		if (UnlockedStatConfigs == null)
		{
			UnlockedStatConfigs = new List<string>();
		}
		if (SavedVoiceGainLevels == null)
		{
			SavedVoiceGainLevels = new System.Collections.Generic.Dictionary<string, float>();
		}
		if (SavedCharacterEditorPresets == null)
		{
			SavedCharacterEditorPresets = new List<List<string>>();
		}
		if (LocalBlockList == null)
		{
			LocalBlockList = new List<LocalBlockListEntry>();
		}
		if (CustomGameSettings == null)
		{
			CustomGameSettings = new System.Collections.Generic.Dictionary<string, string>();
		}
	}

	public void ApplyJson(string json)
	{
		if (!string.IsNullOrEmpty(json))
		{
			_data = Json.ParseString(json).AsGodotDictionary<string, Variant>();
			ReadFromDict(_data);
		}
	}

	public string ToJson()
	{
		WriteToDict(_data);
		return Json.Stringify(_data);
	}

	public void WriteToDict(Godot.Collections.Dictionary<string, Variant> data)
	{
		data["Playtime"] = Variant.From<ulong>(Playtime);
		data["PlayerColorIndex"] = Variant.From<int>(PlayerColorIndex);
		data["NoseColorIndex"] = Variant.From<int>(NoseColorIndex);
		data["ShirtColorIndex"] = Variant.From<int>(ShirtColorIndex);
		data["EquippedCosmeticConfigs"] = Variant.From<Array<string>>(new Array<string>(EquippedCosmeticConfigs));
		data["UnlockedCreatorCodes"] = Variant.From<Array<string>>(new Array<string>(UnlockedCreatorCodes));
		data["NewlyUnlockedStats"] = Variant.From<Array<string>>(new Array<string>(NewlyUnlockedStats));
		data["RunCount"] = Variant.From<uint>(RunCount);
		data["SuccessfulRunCount"] = Variant.From<uint>(SuccessfulRunCount);
		data["FlareThrowCount"] = Variant.From<int>(FlareThrowCount);
		data["PlayerCatchCount"] = Variant.From<int>(PlayerCatchCount);
		data["DeathByExplosionCount"] = Variant.From<int>(DeathByExplosionCount);
		data["DirectPlayerRevivesCount"] = Variant.From<int>(DirectPlayerRevivesCount);
		data["IndirectRevivesCount"] = Variant.From<int>(IndirectRevivesCount);
		data["DepthDescendedAmount"] = Variant.From<int>(DepthDescendedAmount);
		data["TotalDeaths"] = Variant.From<int>(TotalDeaths);
		data["TotalWins"] = Variant.From<int>(TotalWins);
		data["UnlockedStatConfigs"] = Variant.From<Array<string>>(new Array<string>(UnlockedStatConfigs));
		Godot.Collections.Dictionary<string, float> voiceGainDict = new Godot.Collections.Dictionary<string, float>();
		foreach (KeyValuePair<string, float> kvp in SavedVoiceGainLevels)
		{
			voiceGainDict[kvp.Key] = kvp.Value;
		}
		data["SavedVoiceGainLevels"] = Variant.From(in voiceGainDict);
		data["CurrentGold"] = Variant.From<int>(CurrentGold);
		data["PantsColorIndex"] = Variant.From<int>(PantsColorIndex);
		data["ShoeColorIndex"] = Variant.From<int>(ShoeColorIndex);
		data["UnlockedVendingMachineCosmetics"] = Variant.From<Array<string>>(new Array<string>(UnlockedVendingMachineCosmetics));
		Array presetsArray = new Array();
		foreach (List<string> preset in SavedCharacterEditorPresets)
		{
			presetsArray.Add(Variant.From<Array<string>>(new Array<string>(preset)));
		}
		data["SavedCharacterEditorPresets"] = Variant.From(in presetsArray);
		data["HadFirstVendingMachineRoll"] = Variant.From<bool>(HadFirstVendingMachineRoll);
		data["TotalCollectedGold"] = Variant.From<int>(TotalCollectedGold);
		data["TotalWormsChasedAway"] = Variant.From<int>(TotalWormsChasedAway);
		data["FlagRegion"] = Variant.From<string>(FlagRegion);
		Array blockListArray = new Array();
		foreach (LocalBlockListEntry entry in LocalBlockList)
		{
			blockListArray.Add(Variant.From<Dictionary>(entry.ToDictionary()));
		}
		data["LocalBlockList"] = Variant.From(in blockListArray);
		Dictionary customGameSettings = new Dictionary();
		foreach (KeyValuePair<string, string> entry2 in CustomGameSettings)
		{
			customGameSettings[entry2.Key] = entry2.Value;
		}
		data["CustomGameSettings"] = Variant.From(in customGameSettings);
	}

	public void ReadFromDict(Godot.Collections.Dictionary<string, Variant> data)
	{
		if (data.TryGetValue("Playtime", out var playtime))
		{
			Playtime = playtime.As<ulong>();
		}
		if (data.TryGetValue("PlayerColorIndex", out var playerColorIndex))
		{
			PlayerColorIndex = playerColorIndex.As<int>();
		}
		if (data.TryGetValue("NoseColorIndex", out var noseColorIndex))
		{
			NoseColorIndex = noseColorIndex.As<int>();
		}
		if (data.TryGetValue("ShirtColorIndex", out var shirtColorIndex))
		{
			ShirtColorIndex = shirtColorIndex.As<int>();
		}
		if (data.TryGetValue("EquippedCosmeticConfigs", out var equippedCosmeticConfigs))
		{
			EquippedCosmeticConfigs = new List<string>(equippedCosmeticConfigs.As<Array<string>>());
		}
		if (data.TryGetValue("UnlockedCreatorCodes", out var unlockedCreatorCodes))
		{
			UnlockedCreatorCodes = new List<string>(unlockedCreatorCodes.As<Array<string>>());
		}
		if (data.TryGetValue("NewlyUnlockedStats", out var newlyUnlockedStats))
		{
			NewlyUnlockedStats = new List<string>(newlyUnlockedStats.As<Array<string>>());
		}
		if (data.TryGetValue("RunCount", out var runCount))
		{
			RunCount = runCount.As<uint>();
		}
		if (data.TryGetValue("SuccessfulRunCount", out var successfulRunCount))
		{
			SuccessfulRunCount = successfulRunCount.As<uint>();
		}
		if (data.TryGetValue("FlareThrowCount", out var flareThrowCount))
		{
			FlareThrowCount = flareThrowCount.As<int>();
		}
		if (data.TryGetValue("PlayerCatchCount", out var playerCatchCount))
		{
			PlayerCatchCount = playerCatchCount.As<int>();
		}
		if (data.TryGetValue("DeathByExplosionCount", out var deathByExplosionCount))
		{
			DeathByExplosionCount = deathByExplosionCount.As<int>();
		}
		if (data.TryGetValue("DirectPlayerRevivesCount", out var directPlayerRevivesCount))
		{
			DirectPlayerRevivesCount = directPlayerRevivesCount.As<int>();
		}
		if (data.TryGetValue("IndirectRevivesCount", out var indirectRevivesCount))
		{
			IndirectRevivesCount = indirectRevivesCount.As<int>();
		}
		if (data.TryGetValue("DepthDescendedAmount", out var depthDescendedAmount))
		{
			DepthDescendedAmount = depthDescendedAmount.As<int>();
		}
		if (data.TryGetValue("TotalDeaths", out var totalDeaths))
		{
			TotalDeaths = totalDeaths.As<int>();
		}
		if (data.TryGetValue("TotalWins", out var totalWins))
		{
			TotalWins = totalWins.As<int>();
		}
		if (data.TryGetValue("UnlockedStatConfigs", out var unlockedStatConfigs))
		{
			UnlockedStatConfigs = new List<string>(unlockedStatConfigs.As<Array<string>>());
		}
		if (data.TryGetValue("SavedVoiceGainLevels", out var savedVoiceGainLevels))
		{
			Godot.Collections.Dictionary<string, float> dictionary = savedVoiceGainLevels.As<Godot.Collections.Dictionary<string, float>>();
			SavedVoiceGainLevels = new System.Collections.Generic.Dictionary<string, float>();
			foreach (KeyValuePair<string, float> kvp in dictionary)
			{
				SavedVoiceGainLevels[kvp.Key] = kvp.Value;
			}
		}
		if (data.TryGetValue("CurrentGold", out var currentGold))
		{
			CurrentGold = currentGold.As<int>();
		}
		if (data.TryGetValue("PantsColorIndex", out var pantsColorIndex))
		{
			PantsColorIndex = pantsColorIndex.As<int>();
		}
		if (data.TryGetValue("ShoeColorIndex", out var shoeColorIndex))
		{
			ShoeColorIndex = shoeColorIndex.As<int>();
		}
		if (data.TryGetValue("UnlockedVendingMachineCosmetics", out var unlockedVendingMachineCosmetics))
		{
			UnlockedVendingMachineCosmetics = new List<string>(unlockedVendingMachineCosmetics.As<Array<string>>());
		}
		if (data.TryGetValue("SavedCharacterEditorPresets", out var savedCharacterEditorPresets))
		{
			Array array = savedCharacterEditorPresets.As<Array>();
			SavedCharacterEditorPresets = new List<List<string>>();
			foreach (Variant presetVariant in array)
			{
				SavedCharacterEditorPresets.Add(new List<string>(presetVariant.As<Array<string>>()));
			}
		}
		if (data.TryGetValue("HadFirstVendingMachineRoll", out var hadFirstVendingMachineRoll))
		{
			HadFirstVendingMachineRoll = hadFirstVendingMachineRoll.As<bool>();
		}
		if (data.TryGetValue("TotalCollectedGold", out var totalCollectedGold))
		{
			TotalCollectedGold = totalCollectedGold.As<int>();
		}
		if (data.TryGetValue("TotalWormsChasedAway", out var totalWormsChasedAway))
		{
			TotalWormsChasedAway = totalWormsChasedAway.As<int>();
		}
		if (data.TryGetValue("FlagRegion", out var flagRegion))
		{
			FlagRegion = flagRegion.As<string>();
		}
		if (data.TryGetValue("LocalBlockList", out var blockList))
		{
			Array array2 = blockList.As<Array>();
			LocalBlockList = new List<LocalBlockListEntry>();
			foreach (Variant presetVariant2 in array2)
			{
				LocalBlockListEntry entry = new LocalBlockListEntry();
				entry.LoadWithDictionary(presetVariant2.AsGodotDictionary());
				LocalBlockList.Add(entry);
			}
		}
		if (!data.TryGetValue("CustomGameSettings", out var customGameSettings))
		{
			return;
		}
		Dictionary dictionary2 = customGameSettings.As<Dictionary>();
		CustomGameSettings = new System.Collections.Generic.Dictionary<string, string>();
		foreach (KeyValuePair<Variant, Variant> setting in dictionary2)
		{
			CustomGameSettings[setting.Key.As<string>()] = setting.Value.As<string>();
		}
	}

	static Savegame()
	{
		MemoryPackFormatterProvider.Register<Savegame>();
	}

	[Preserve]
	static void IMemoryPackFormatterRegister.RegisterFormatter()
	{
		if (!MemoryPackFormatterProvider.IsRegistered<Savegame>())
		{
			MemoryPackFormatterProvider.Register(new MemoryPackableFormatter<Savegame>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<Savegame[]>())
		{
			MemoryPackFormatterProvider.Register(new ArrayFormatter<Savegame>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<List<PerformanceMonitorType>>())
		{
			MemoryPackFormatterProvider.Register(new ListFormatter<PerformanceMonitorType>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<PerformanceMonitorType>())
		{
			MemoryPackFormatterProvider.Register(new UnmanagedFormatter<PerformanceMonitorType>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
		{
			MemoryPackFormatterProvider.Register(new ListFormatter<string>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<System.Collections.Generic.Dictionary<string, float>>())
		{
			MemoryPackFormatterProvider.Register(new DictionaryFormatter<string, float>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<List<List<string>>>())
		{
			MemoryPackFormatterProvider.Register(new ListFormatter<List<string>>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<List<LocalBlockListEntry>>())
		{
			MemoryPackFormatterProvider.Register(new ListFormatter<LocalBlockListEntry>());
		}
		if (!MemoryPackFormatterProvider.IsRegistered<System.Collections.Generic.Dictionary<string, string>>())
		{
			MemoryPackFormatterProvider.Register(new DictionaryFormatter<string, string>());
		}
	}

	[Preserve]
	static void IMemoryPackable<Savegame>.Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Savegame? value)
	{
		if (value == null)
		{
			writer.WriteNullObjectHeader();
			return;
		}
		writer.WriteUnmanagedWithObjectHeader<ulong, bool, int>(34, value.Playtime, value.DebugPerformanceMonitorLimitSamples, value.DebugPerformanceMonitorMaxSamples);
		writer.WriteValue<List<PerformanceMonitorType>>(value.DebugPerformanceMonitorEnabledTypes);
		writer.WriteUnmanaged<int, int, int>(value.PlayerColorIndex, value.NoseColorIndex, value.ShirtColorIndex);
		writer.WriteValue<List<string>>(value.EquippedCosmeticConfigs);
		writer.WriteValue<List<string>>(value.UnlockedCreatorCodes);
		writer.WriteValue<List<string>>(value.NewlyUnlockedStats);
		writer.WriteUnmanaged<uint, uint, uint, int, int, int, int, int, int, int, int>(value.RunCount, value.SuccessfulRunCount, value.FailedRunCount, value.FlareThrowCount, value.PlayerCatchCount, value.DeathByExplosionCount, value.DirectPlayerRevivesCount, value.IndirectRevivesCount, value.DepthDescendedAmount, value.TotalDeaths, value.TotalWins);
		writer.WriteValue<List<string>>(value.UnlockedStatConfigs);
		writer.WriteValue<System.Collections.Generic.Dictionary<string, float>>(value.SavedVoiceGainLevels);
		writer.WriteUnmanaged<int, int, int>(value.CurrentGold, value.PantsColorIndex, value.ShoeColorIndex);
		writer.WriteValue<List<string>>(value.UnlockedVendingMachineCosmetics);
		writer.WriteValue<List<List<string>>>(value.SavedCharacterEditorPresets);
		writer.WriteUnmanaged<bool, int, int>(value.HadFirstVendingMachineRoll, value.TotalCollectedGold, value.TotalWormsChasedAway);
		writer.WriteString(value.FlagRegion);
		writer.WriteValue<List<LocalBlockListEntry>>(value.LocalBlockList);
		writer.WriteValue<System.Collections.Generic.Dictionary<string, string>>(value.CustomGameSettings);
	}

	[Preserve]
	static void IMemoryPackable<Savegame>.Deserialize(ref MemoryPackReader reader, scoped ref Savegame? value)
	{
		if (!reader.TryReadObjectHeader(out var count))
		{
			value = null;
			return;
		}
		ulong __Playtime;
		bool __DebugPerformanceMonitorLimitSamples;
		int __DebugPerformanceMonitorMaxSamples;
		List<PerformanceMonitorType> __DebugPerformanceMonitorEnabledTypes;
		int __PlayerColorIndex;
		int __NoseColorIndex;
		int __ShirtColorIndex;
		List<string> __EquippedCosmeticConfigs;
		List<string> __UnlockedCreatorCodes;
		List<string> __NewlyUnlockedStats;
		uint __RunCount;
		uint __SuccessfulRunCount;
		int __FlareThrowCount;
		int __PlayerCatchCount;
		int __DeathByExplosionCount;
		int __DirectPlayerRevivesCount;
		int __IndirectRevivesCount;
		int __DepthDescendedAmount;
		int __TotalDeaths;
		int __TotalWins;
		List<string> __UnlockedStatConfigs;
		System.Collections.Generic.Dictionary<string, float> __SavedVoiceGainLevels;
		int __CurrentGold;
		int __PantsColorIndex;
		int __ShoeColorIndex;
		List<string> __UnlockedVendingMachineCosmetics;
		List<List<string>> __SavedCharacterEditorPresets;
		bool __HadFirstVendingMachineRoll;
		int __TotalCollectedGold;
		int __TotalWormsChasedAway;
		List<LocalBlockListEntry> __LocalBlockList;
		System.Collections.Generic.Dictionary<string, string> __CustomGameSettings;
		string __FlagRegion;
		if (count == 34)
		{
			uint __FailedRunCount;
			if (value != null)
			{
				__Playtime = value.Playtime;
				__DebugPerformanceMonitorLimitSamples = value.DebugPerformanceMonitorLimitSamples;
				__DebugPerformanceMonitorMaxSamples = value.DebugPerformanceMonitorMaxSamples;
				__DebugPerformanceMonitorEnabledTypes = value.DebugPerformanceMonitorEnabledTypes;
				__PlayerColorIndex = value.PlayerColorIndex;
				__NoseColorIndex = value.NoseColorIndex;
				__ShirtColorIndex = value.ShirtColorIndex;
				__EquippedCosmeticConfigs = value.EquippedCosmeticConfigs;
				__UnlockedCreatorCodes = value.UnlockedCreatorCodes;
				__NewlyUnlockedStats = value.NewlyUnlockedStats;
				__RunCount = value.RunCount;
				__SuccessfulRunCount = value.SuccessfulRunCount;
				__FailedRunCount = value.FailedRunCount;
				__FlareThrowCount = value.FlareThrowCount;
				__PlayerCatchCount = value.PlayerCatchCount;
				__DeathByExplosionCount = value.DeathByExplosionCount;
				__DirectPlayerRevivesCount = value.DirectPlayerRevivesCount;
				__IndirectRevivesCount = value.IndirectRevivesCount;
				__DepthDescendedAmount = value.DepthDescendedAmount;
				__TotalDeaths = value.TotalDeaths;
				__TotalWins = value.TotalWins;
				__UnlockedStatConfigs = value.UnlockedStatConfigs;
				__SavedVoiceGainLevels = value.SavedVoiceGainLevels;
				__CurrentGold = value.CurrentGold;
				__PantsColorIndex = value.PantsColorIndex;
				__ShoeColorIndex = value.ShoeColorIndex;
				__UnlockedVendingMachineCosmetics = value.UnlockedVendingMachineCosmetics;
				__SavedCharacterEditorPresets = value.SavedCharacterEditorPresets;
				__HadFirstVendingMachineRoll = value.HadFirstVendingMachineRoll;
				__TotalCollectedGold = value.TotalCollectedGold;
				__TotalWormsChasedAway = value.TotalWormsChasedAway;
				__FlagRegion = value.FlagRegion;
				__LocalBlockList = value.LocalBlockList;
				__CustomGameSettings = value.CustomGameSettings;
				reader.ReadUnmanaged<ulong>(out __Playtime);
				reader.ReadUnmanaged<bool>(out __DebugPerformanceMonitorLimitSamples);
				reader.ReadUnmanaged<int>(out __DebugPerformanceMonitorMaxSamples);
				reader.ReadValue(ref __DebugPerformanceMonitorEnabledTypes);
				reader.ReadUnmanaged<int>(out __PlayerColorIndex);
				reader.ReadUnmanaged<int>(out __NoseColorIndex);
				reader.ReadUnmanaged<int>(out __ShirtColorIndex);
				reader.ReadValue(ref __EquippedCosmeticConfigs);
				reader.ReadValue(ref __UnlockedCreatorCodes);
				reader.ReadValue(ref __NewlyUnlockedStats);
				reader.ReadUnmanaged<uint>(out __RunCount);
				reader.ReadUnmanaged<uint>(out __SuccessfulRunCount);
				reader.ReadUnmanaged<uint>(out __FailedRunCount);
				reader.ReadUnmanaged<int>(out __FlareThrowCount);
				reader.ReadUnmanaged<int>(out __PlayerCatchCount);
				reader.ReadUnmanaged<int>(out __DeathByExplosionCount);
				reader.ReadUnmanaged<int>(out __DirectPlayerRevivesCount);
				reader.ReadUnmanaged<int>(out __IndirectRevivesCount);
				reader.ReadUnmanaged<int>(out __DepthDescendedAmount);
				reader.ReadUnmanaged<int>(out __TotalDeaths);
				reader.ReadUnmanaged<int>(out __TotalWins);
				reader.ReadValue(ref __UnlockedStatConfigs);
				reader.ReadValue(ref __SavedVoiceGainLevels);
				reader.ReadUnmanaged<int>(out __CurrentGold);
				reader.ReadUnmanaged<int>(out __PantsColorIndex);
				reader.ReadUnmanaged<int>(out __ShoeColorIndex);
				reader.ReadValue(ref __UnlockedVendingMachineCosmetics);
				reader.ReadValue(ref __SavedCharacterEditorPresets);
				reader.ReadUnmanaged<bool>(out __HadFirstVendingMachineRoll);
				reader.ReadUnmanaged<int>(out __TotalCollectedGold);
				reader.ReadUnmanaged<int>(out __TotalWormsChasedAway);
				__FlagRegion = reader.ReadString();
				reader.ReadValue(ref __LocalBlockList);
				reader.ReadValue(ref __CustomGameSettings);
				goto IL_06c5;
			}
			reader.ReadUnmanaged<ulong, bool, int>(out __Playtime, out __DebugPerformanceMonitorLimitSamples, out __DebugPerformanceMonitorMaxSamples);
			__DebugPerformanceMonitorEnabledTypes = reader.ReadValue<List<PerformanceMonitorType>>();
			reader.ReadUnmanaged<int, int, int>(out __PlayerColorIndex, out __NoseColorIndex, out __ShirtColorIndex);
			__EquippedCosmeticConfigs = reader.ReadValue<List<string>>();
			__UnlockedCreatorCodes = reader.ReadValue<List<string>>();
			__NewlyUnlockedStats = reader.ReadValue<List<string>>();
			reader.ReadUnmanaged<uint, uint, uint, int, int, int, int, int, int, int, int>(out __RunCount, out __SuccessfulRunCount, out __FailedRunCount, out __FlareThrowCount, out __PlayerCatchCount, out __DeathByExplosionCount, out __DirectPlayerRevivesCount, out __IndirectRevivesCount, out __DepthDescendedAmount, out __TotalDeaths, out __TotalWins);
			__UnlockedStatConfigs = reader.ReadValue<List<string>>();
			__SavedVoiceGainLevels = reader.ReadValue<System.Collections.Generic.Dictionary<string, float>>();
			reader.ReadUnmanaged<int, int, int>(out __CurrentGold, out __PantsColorIndex, out __ShoeColorIndex);
			__UnlockedVendingMachineCosmetics = reader.ReadValue<List<string>>();
			__SavedCharacterEditorPresets = reader.ReadValue<List<List<string>>>();
			reader.ReadUnmanaged<bool, int, int>(out __HadFirstVendingMachineRoll, out __TotalCollectedGold, out __TotalWormsChasedAway);
			__FlagRegion = reader.ReadString();
			__LocalBlockList = reader.ReadValue<List<LocalBlockListEntry>>();
			__CustomGameSettings = reader.ReadValue<System.Collections.Generic.Dictionary<string, string>>();
		}
		else
		{
			if (count > 34)
			{
				MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof(Savegame), 34, count);
				return;
			}
			uint __FailedRunCount;
			if (value == null)
			{
				__Playtime = 0uL;
				__DebugPerformanceMonitorLimitSamples = false;
				__DebugPerformanceMonitorMaxSamples = 0;
				__DebugPerformanceMonitorEnabledTypes = null;
				__PlayerColorIndex = 0;
				__NoseColorIndex = 0;
				__ShirtColorIndex = 0;
				__EquippedCosmeticConfigs = null;
				__UnlockedCreatorCodes = null;
				__NewlyUnlockedStats = null;
				__RunCount = 0u;
				__SuccessfulRunCount = 0u;
				__FailedRunCount = 0u;
				__FlareThrowCount = 0;
				__PlayerCatchCount = 0;
				__DeathByExplosionCount = 0;
				__DirectPlayerRevivesCount = 0;
				__IndirectRevivesCount = 0;
				__DepthDescendedAmount = 0;
				__TotalDeaths = 0;
				__TotalWins = 0;
				__UnlockedStatConfigs = null;
				__SavedVoiceGainLevels = null;
				__CurrentGold = 0;
				__PantsColorIndex = 0;
				__ShoeColorIndex = 0;
				__UnlockedVendingMachineCosmetics = null;
				__SavedCharacterEditorPresets = null;
				__HadFirstVendingMachineRoll = false;
				__TotalCollectedGold = 0;
				__TotalWormsChasedAway = 0;
				__FlagRegion = null;
				__LocalBlockList = null;
				__CustomGameSettings = null;
			}
			else
			{
				__Playtime = value.Playtime;
				__DebugPerformanceMonitorLimitSamples = value.DebugPerformanceMonitorLimitSamples;
				__DebugPerformanceMonitorMaxSamples = value.DebugPerformanceMonitorMaxSamples;
				__DebugPerformanceMonitorEnabledTypes = value.DebugPerformanceMonitorEnabledTypes;
				__PlayerColorIndex = value.PlayerColorIndex;
				__NoseColorIndex = value.NoseColorIndex;
				__ShirtColorIndex = value.ShirtColorIndex;
				__EquippedCosmeticConfigs = value.EquippedCosmeticConfigs;
				__UnlockedCreatorCodes = value.UnlockedCreatorCodes;
				__NewlyUnlockedStats = value.NewlyUnlockedStats;
				__RunCount = value.RunCount;
				__SuccessfulRunCount = value.SuccessfulRunCount;
				__FailedRunCount = value.FailedRunCount;
				__FlareThrowCount = value.FlareThrowCount;
				__PlayerCatchCount = value.PlayerCatchCount;
				__DeathByExplosionCount = value.DeathByExplosionCount;
				__DirectPlayerRevivesCount = value.DirectPlayerRevivesCount;
				__IndirectRevivesCount = value.IndirectRevivesCount;
				__DepthDescendedAmount = value.DepthDescendedAmount;
				__TotalDeaths = value.TotalDeaths;
				__TotalWins = value.TotalWins;
				__UnlockedStatConfigs = value.UnlockedStatConfigs;
				__SavedVoiceGainLevels = value.SavedVoiceGainLevels;
				__CurrentGold = value.CurrentGold;
				__PantsColorIndex = value.PantsColorIndex;
				__ShoeColorIndex = value.ShoeColorIndex;
				__UnlockedVendingMachineCosmetics = value.UnlockedVendingMachineCosmetics;
				__SavedCharacterEditorPresets = value.SavedCharacterEditorPresets;
				__HadFirstVendingMachineRoll = value.HadFirstVendingMachineRoll;
				__TotalCollectedGold = value.TotalCollectedGold;
				__TotalWormsChasedAway = value.TotalWormsChasedAway;
				__FlagRegion = value.FlagRegion;
				__LocalBlockList = value.LocalBlockList;
				__CustomGameSettings = value.CustomGameSettings;
			}
			if (count != 0)
			{
				reader.ReadUnmanaged<ulong>(out __Playtime);
				if (count != 1)
				{
					reader.ReadUnmanaged<bool>(out __DebugPerformanceMonitorLimitSamples);
					if (count != 2)
					{
						reader.ReadUnmanaged<int>(out __DebugPerformanceMonitorMaxSamples);
						if (count != 3)
						{
							reader.ReadValue(ref __DebugPerformanceMonitorEnabledTypes);
							if (count != 4)
							{
								reader.ReadUnmanaged<int>(out __PlayerColorIndex);
								if (count != 5)
								{
									reader.ReadUnmanaged<int>(out __NoseColorIndex);
									if (count != 6)
									{
										reader.ReadUnmanaged<int>(out __ShirtColorIndex);
										if (count != 7)
										{
											reader.ReadValue(ref __EquippedCosmeticConfigs);
											if (count != 8)
											{
												reader.ReadValue(ref __UnlockedCreatorCodes);
												if (count != 9)
												{
													reader.ReadValue(ref __NewlyUnlockedStats);
													if (count != 10)
													{
														reader.ReadUnmanaged<uint>(out __RunCount);
														if (count != 11)
														{
															reader.ReadUnmanaged<uint>(out __SuccessfulRunCount);
															if (count != 12)
															{
																reader.ReadUnmanaged<uint>(out __FailedRunCount);
																if (count != 13)
																{
																	reader.ReadUnmanaged<int>(out __FlareThrowCount);
																	if (count != 14)
																	{
																		reader.ReadUnmanaged<int>(out __PlayerCatchCount);
																		if (count != 15)
																		{
																			reader.ReadUnmanaged<int>(out __DeathByExplosionCount);
																			if (count != 16)
																			{
																				reader.ReadUnmanaged<int>(out __DirectPlayerRevivesCount);
																				if (count != 17)
																				{
																					reader.ReadUnmanaged<int>(out __IndirectRevivesCount);
																					if (count != 18)
																					{
																						reader.ReadUnmanaged<int>(out __DepthDescendedAmount);
																						if (count != 19)
																						{
																							reader.ReadUnmanaged<int>(out __TotalDeaths);
																							if (count != 20)
																							{
																								reader.ReadUnmanaged<int>(out __TotalWins);
																								if (count != 21)
																								{
																									reader.ReadValue(ref __UnlockedStatConfigs);
																									if (count != 22)
																									{
																										reader.ReadValue(ref __SavedVoiceGainLevels);
																										if (count != 23)
																										{
																											reader.ReadUnmanaged<int>(out __CurrentGold);
																											if (count != 24)
																											{
																												reader.ReadUnmanaged<int>(out __PantsColorIndex);
																												if (count != 25)
																												{
																													reader.ReadUnmanaged<int>(out __ShoeColorIndex);
																													if (count != 26)
																													{
																														reader.ReadValue(ref __UnlockedVendingMachineCosmetics);
																														if (count != 27)
																														{
																															reader.ReadValue(ref __SavedCharacterEditorPresets);
																															if (count != 28)
																															{
																																reader.ReadUnmanaged<bool>(out __HadFirstVendingMachineRoll);
																																if (count != 29)
																																{
																																	reader.ReadUnmanaged<int>(out __TotalCollectedGold);
																																	if (count != 30)
																																	{
																																		reader.ReadUnmanaged<int>(out __TotalWormsChasedAway);
																																		if (count != 31)
																																		{
																																			__FlagRegion = reader.ReadString();
																																			if (count != 32)
																																			{
																																				reader.ReadValue(ref __LocalBlockList);
																																				if (count != 33)
																																				{
																																					reader.ReadValue(ref __CustomGameSettings);
																																					_ = 34;
																																				}
																																			}
																																		}
																																	}
																																}
																															}
																														}
																													}
																												}
																											}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			if (value != null)
			{
				goto IL_06c5;
			}
		}
		value = new Savegame
		{
			Playtime = __Playtime,
			DebugPerformanceMonitorLimitSamples = __DebugPerformanceMonitorLimitSamples,
			DebugPerformanceMonitorMaxSamples = __DebugPerformanceMonitorMaxSamples,
			DebugPerformanceMonitorEnabledTypes = __DebugPerformanceMonitorEnabledTypes,
			PlayerColorIndex = __PlayerColorIndex,
			NoseColorIndex = __NoseColorIndex,
			ShirtColorIndex = __ShirtColorIndex,
			EquippedCosmeticConfigs = __EquippedCosmeticConfigs,
			UnlockedCreatorCodes = __UnlockedCreatorCodes,
			NewlyUnlockedStats = __NewlyUnlockedStats,
			RunCount = __RunCount,
			SuccessfulRunCount = __SuccessfulRunCount,
			FlareThrowCount = __FlareThrowCount,
			PlayerCatchCount = __PlayerCatchCount,
			DeathByExplosionCount = __DeathByExplosionCount,
			DirectPlayerRevivesCount = __DirectPlayerRevivesCount,
			IndirectRevivesCount = __IndirectRevivesCount,
			DepthDescendedAmount = __DepthDescendedAmount,
			TotalDeaths = __TotalDeaths,
			TotalWins = __TotalWins,
			UnlockedStatConfigs = __UnlockedStatConfigs,
			SavedVoiceGainLevels = __SavedVoiceGainLevels,
			CurrentGold = __CurrentGold,
			PantsColorIndex = __PantsColorIndex,
			ShoeColorIndex = __ShoeColorIndex,
			UnlockedVendingMachineCosmetics = __UnlockedVendingMachineCosmetics,
			SavedCharacterEditorPresets = __SavedCharacterEditorPresets,
			HadFirstVendingMachineRoll = __HadFirstVendingMachineRoll,
			TotalCollectedGold = __TotalCollectedGold,
			TotalWormsChasedAway = __TotalWormsChasedAway,
			FlagRegion = __FlagRegion,
			LocalBlockList = __LocalBlockList,
			CustomGameSettings = __CustomGameSettings
		};
		return;
		IL_06c5:
		value.Playtime = __Playtime;
		value.DebugPerformanceMonitorLimitSamples = __DebugPerformanceMonitorLimitSamples;
		value.DebugPerformanceMonitorMaxSamples = __DebugPerformanceMonitorMaxSamples;
		value.DebugPerformanceMonitorEnabledTypes = __DebugPerformanceMonitorEnabledTypes;
		value.PlayerColorIndex = __PlayerColorIndex;
		value.NoseColorIndex = __NoseColorIndex;
		value.ShirtColorIndex = __ShirtColorIndex;
		value.EquippedCosmeticConfigs = __EquippedCosmeticConfigs;
		value.UnlockedCreatorCodes = __UnlockedCreatorCodes;
		value.NewlyUnlockedStats = __NewlyUnlockedStats;
		value.RunCount = __RunCount;
		value.SuccessfulRunCount = __SuccessfulRunCount;
		value.FlareThrowCount = __FlareThrowCount;
		value.PlayerCatchCount = __PlayerCatchCount;
		value.DeathByExplosionCount = __DeathByExplosionCount;
		value.DirectPlayerRevivesCount = __DirectPlayerRevivesCount;
		value.IndirectRevivesCount = __IndirectRevivesCount;
		value.DepthDescendedAmount = __DepthDescendedAmount;
		value.TotalDeaths = __TotalDeaths;
		value.TotalWins = __TotalWins;
		value.UnlockedStatConfigs = __UnlockedStatConfigs;
		value.SavedVoiceGainLevels = __SavedVoiceGainLevels;
		value.CurrentGold = __CurrentGold;
		value.PantsColorIndex = __PantsColorIndex;
		value.ShoeColorIndex = __ShoeColorIndex;
		value.UnlockedVendingMachineCosmetics = __UnlockedVendingMachineCosmetics;
		value.SavedCharacterEditorPresets = __SavedCharacterEditorPresets;
		value.HadFirstVendingMachineRoll = __HadFirstVendingMachineRoll;
		value.TotalCollectedGold = __TotalCollectedGold;
		value.TotalWormsChasedAway = __TotalWormsChasedAway;
		value.FlagRegion = __FlagRegion;
		value.LocalBlockList = __LocalBlockList;
		value.CustomGameSettings = __CustomGameSettings;
	}
}
