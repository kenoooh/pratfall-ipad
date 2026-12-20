using System;

namespace Epic.OnlineServices.Achievements;

public sealed class AchievementsInterface : Handle
{
	public const int ACHIEVEMENT_UNLOCKTIME_UNDEFINED = -1;

	public const int ADDNOTIFYACHIEVEMENTSUNLOCKEDV2_API_LATEST = 2;

	public const int ADDNOTIFYACHIEVEMENTSUNLOCKED_API_LATEST = 1;

	public const int COPYACHIEVEMENTDEFINITIONV2BYACHIEVEMENTID_API_LATEST = 2;

	public const int COPYACHIEVEMENTDEFINITIONV2BYINDEX_API_LATEST = 2;

	public const int COPYDEFINITIONBYACHIEVEMENTID_API_LATEST = 1;

	public const int COPYDEFINITIONBYINDEX_API_LATEST = 1;

	public const int COPYDEFINITIONV2BYACHIEVEMENTID_API_LATEST = 2;

	public const int COPYDEFINITIONV2BYINDEX_API_LATEST = 2;

	public const int COPYPLAYERACHIEVEMENTBYACHIEVEMENTID_API_LATEST = 2;

	public const int COPYPLAYERACHIEVEMENTBYINDEX_API_LATEST = 2;

	public const int COPYUNLOCKEDACHIEVEMENTBYACHIEVEMENTID_API_LATEST = 1;

	public const int COPYUNLOCKEDACHIEVEMENTBYINDEX_API_LATEST = 1;

	public const int DEFINITIONV2_API_LATEST = 2;

	public const int DEFINITION_API_LATEST = 1;

	public const int GETACHIEVEMENTDEFINITIONCOUNT_API_LATEST = 1;

	public const int GETPLAYERACHIEVEMENTCOUNT_API_LATEST = 1;

	public const int GETUNLOCKEDACHIEVEMENTCOUNT_API_LATEST = 1;

	public const int PLAYERACHIEVEMENT_API_LATEST = 2;

	public const int PLAYERSTATINFO_API_LATEST = 1;

	public const int QUERYDEFINITIONS_API_LATEST = 3;

	public const int QUERYPLAYERACHIEVEMENTS_API_LATEST = 2;

	public const int STATTHRESHOLDS_API_LATEST = 1;

	public const int STATTHRESHOLD_API_LATEST = 1;

	public const int UNLOCKACHIEVEMENTS_API_LATEST = 1;

	public const int UNLOCKEDACHIEVEMENT_API_LATEST = 1;

	public AchievementsInterface()
	{
	}

	public AchievementsInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyAchievementsUnlocked(ref AddNotifyAchievementsUnlockedOptions options, object clientData, OnAchievementsUnlockedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyAchievementsUnlockedOptionsInternal optionsInternal = default(AddNotifyAchievementsUnlockedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Achievements_AddNotifyAchievementsUnlocked(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAchievementsUnlockedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyAchievementsUnlockedV2(ref AddNotifyAchievementsUnlockedV2Options options, object clientData, OnAchievementsUnlockedCallbackV2 notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyAchievementsUnlockedV2OptionsInternal optionsInternal = default(AddNotifyAchievementsUnlockedV2OptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Achievements_AddNotifyAchievementsUnlockedV2(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAchievementsUnlockedCallbackV2InternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result CopyAchievementDefinitionByAchievementId(ref CopyAchievementDefinitionByAchievementIdOptions options, out Definition? outDefinition)
	{
		CopyAchievementDefinitionByAchievementIdOptionsInternal optionsInternal = default(CopyAchievementDefinitionByAchievementIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outDefinitionPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionByAchievementId(base.InnerHandle, ref optionsInternal, out outDefinitionPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<DefinitionInternal, Definition>(outDefinitionPointer, out outDefinition);
		if (outDefinitionPointer != IntPtr.Zero)
		{
			Bindings.EOS_Achievements_Definition_Release(outDefinitionPointer);
		}
		return result;
	}

	public Result CopyAchievementDefinitionByIndex(ref CopyAchievementDefinitionByIndexOptions options, out Definition? outDefinition)
	{
		CopyAchievementDefinitionByIndexOptionsInternal optionsInternal = default(CopyAchievementDefinitionByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outDefinitionPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionByIndex(base.InnerHandle, ref optionsInternal, out outDefinitionPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<DefinitionInternal, Definition>(outDefinitionPointer, out outDefinition);
		if (outDefinitionPointer != IntPtr.Zero)
		{
			Bindings.EOS_Achievements_Definition_Release(outDefinitionPointer);
		}
		return result;
	}

	public Result CopyAchievementDefinitionV2ByAchievementId(ref CopyAchievementDefinitionV2ByAchievementIdOptions options, out DefinitionV2? outDefinition)
	{
		CopyAchievementDefinitionV2ByAchievementIdOptionsInternal optionsInternal = default(CopyAchievementDefinitionV2ByAchievementIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outDefinitionPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionV2ByAchievementId(base.InnerHandle, ref optionsInternal, out outDefinitionPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<DefinitionV2Internal, DefinitionV2>(outDefinitionPointer, out outDefinition);
		if (outDefinitionPointer != IntPtr.Zero)
		{
			Bindings.EOS_Achievements_DefinitionV2_Release(outDefinitionPointer);
		}
		return result;
	}

	public Result CopyAchievementDefinitionV2ByIndex(ref CopyAchievementDefinitionV2ByIndexOptions options, out DefinitionV2? outDefinition)
	{
		CopyAchievementDefinitionV2ByIndexOptionsInternal optionsInternal = default(CopyAchievementDefinitionV2ByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outDefinitionPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Achievements_CopyAchievementDefinitionV2ByIndex(base.InnerHandle, ref optionsInternal, out outDefinitionPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<DefinitionV2Internal, DefinitionV2>(outDefinitionPointer, out outDefinition);
		if (outDefinitionPointer != IntPtr.Zero)
		{
			Bindings.EOS_Achievements_DefinitionV2_Release(outDefinitionPointer);
		}
		return result;
	}

	public Result CopyPlayerAchievementByAchievementId(ref CopyPlayerAchievementByAchievementIdOptions options, out PlayerAchievement? outAchievement)
	{
		CopyPlayerAchievementByAchievementIdOptionsInternal optionsInternal = default(CopyPlayerAchievementByAchievementIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outAchievementPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Achievements_CopyPlayerAchievementByAchievementId(base.InnerHandle, ref optionsInternal, out outAchievementPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<PlayerAchievementInternal, PlayerAchievement>(outAchievementPointer, out outAchievement);
		if (outAchievementPointer != IntPtr.Zero)
		{
			Bindings.EOS_Achievements_PlayerAchievement_Release(outAchievementPointer);
		}
		return result;
	}

	public Result CopyPlayerAchievementByIndex(ref CopyPlayerAchievementByIndexOptions options, out PlayerAchievement? outAchievement)
	{
		CopyPlayerAchievementByIndexOptionsInternal optionsInternal = default(CopyPlayerAchievementByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outAchievementPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Achievements_CopyPlayerAchievementByIndex(base.InnerHandle, ref optionsInternal, out outAchievementPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<PlayerAchievementInternal, PlayerAchievement>(outAchievementPointer, out outAchievement);
		if (outAchievementPointer != IntPtr.Zero)
		{
			Bindings.EOS_Achievements_PlayerAchievement_Release(outAchievementPointer);
		}
		return result;
	}

	public Result CopyUnlockedAchievementByAchievementId(ref CopyUnlockedAchievementByAchievementIdOptions options, out UnlockedAchievement? outAchievement)
	{
		CopyUnlockedAchievementByAchievementIdOptionsInternal optionsInternal = default(CopyUnlockedAchievementByAchievementIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outAchievementPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Achievements_CopyUnlockedAchievementByAchievementId(base.InnerHandle, ref optionsInternal, out outAchievementPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<UnlockedAchievementInternal, UnlockedAchievement>(outAchievementPointer, out outAchievement);
		if (outAchievementPointer != IntPtr.Zero)
		{
			Bindings.EOS_Achievements_UnlockedAchievement_Release(outAchievementPointer);
		}
		return result;
	}

	public Result CopyUnlockedAchievementByIndex(ref CopyUnlockedAchievementByIndexOptions options, out UnlockedAchievement? outAchievement)
	{
		CopyUnlockedAchievementByIndexOptionsInternal optionsInternal = default(CopyUnlockedAchievementByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outAchievementPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Achievements_CopyUnlockedAchievementByIndex(base.InnerHandle, ref optionsInternal, out outAchievementPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<UnlockedAchievementInternal, UnlockedAchievement>(outAchievementPointer, out outAchievement);
		if (outAchievementPointer != IntPtr.Zero)
		{
			Bindings.EOS_Achievements_UnlockedAchievement_Release(outAchievementPointer);
		}
		return result;
	}

	public uint GetAchievementDefinitionCount(ref GetAchievementDefinitionCountOptions options)
	{
		GetAchievementDefinitionCountOptionsInternal optionsInternal = default(GetAchievementDefinitionCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Achievements_GetAchievementDefinitionCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetPlayerAchievementCount(ref GetPlayerAchievementCountOptions options)
	{
		GetPlayerAchievementCountOptionsInternal optionsInternal = default(GetPlayerAchievementCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Achievements_GetPlayerAchievementCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetUnlockedAchievementCount(ref GetUnlockedAchievementCountOptions options)
	{
		GetUnlockedAchievementCountOptionsInternal optionsInternal = default(GetUnlockedAchievementCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Achievements_GetUnlockedAchievementCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryDefinitions(ref QueryDefinitionsOptions options, object clientData, OnQueryDefinitionsCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryDefinitionsOptionsInternal optionsInternal = default(QueryDefinitionsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Achievements_QueryDefinitions(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryDefinitionsCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryPlayerAchievements(ref QueryPlayerAchievementsOptions options, object clientData, OnQueryPlayerAchievementsCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryPlayerAchievementsOptionsInternal optionsInternal = default(QueryPlayerAchievementsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Achievements_QueryPlayerAchievements(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryPlayerAchievementsCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyAchievementsUnlocked(ulong inId)
	{
		Bindings.EOS_Achievements_RemoveNotifyAchievementsUnlocked(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void UnlockAchievements(ref UnlockAchievementsOptions options, object clientData, OnUnlockAchievementsCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UnlockAchievementsOptionsInternal optionsInternal = default(UnlockAchievementsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Achievements_UnlockAchievements(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUnlockAchievementsCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
