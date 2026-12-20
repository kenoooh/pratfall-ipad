using System;

namespace Epic.OnlineServices.Leaderboards;

public sealed class LeaderboardsInterface : Handle
{
	public const int COPYLEADERBOARDDEFINITIONBYINDEX_API_LATEST = 1;

	public const int COPYLEADERBOARDDEFINITIONBYLEADERBOARDID_API_LATEST = 1;

	public const int COPYLEADERBOARDRECORDBYINDEX_API_LATEST = 2;

	public const int COPYLEADERBOARDRECORDBYUSERID_API_LATEST = 2;

	public const int COPYLEADERBOARDUSERSCOREBYINDEX_API_LATEST = 1;

	public const int COPYLEADERBOARDUSERSCOREBYUSERID_API_LATEST = 1;

	public const int DEFINITION_API_LATEST = 1;

	public const int GETLEADERBOARDDEFINITIONCOUNT_API_LATEST = 1;

	public const int GETLEADERBOARDRECORDCOUNT_API_LATEST = 1;

	public const int GETLEADERBOARDUSERSCORECOUNT_API_LATEST = 1;

	public const int LEADERBOARDRECORD_API_LATEST = 2;

	public const int LEADERBOARDUSERSCORE_API_LATEST = 1;

	public const int QUERYLEADERBOARDDEFINITIONS_API_LATEST = 2;

	public const int QUERYLEADERBOARDRANKS_API_LATEST = 2;

	public const int QUERYLEADERBOARDUSERSCORES_API_LATEST = 2;

	public const int TIME_UNDEFINED = -1;

	public const int USERSCORESQUERYSTATINFO_API_LATEST = 1;

	public LeaderboardsInterface()
	{
	}

	public LeaderboardsInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyLeaderboardDefinitionByIndex(ref CopyLeaderboardDefinitionByIndexOptions options, out Definition? outLeaderboardDefinition)
	{
		CopyLeaderboardDefinitionByIndexOptionsInternal optionsInternal = default(CopyLeaderboardDefinitionByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLeaderboardDefinitionPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Leaderboards_CopyLeaderboardDefinitionByIndex(base.InnerHandle, ref optionsInternal, out outLeaderboardDefinitionPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<DefinitionInternal, Definition>(outLeaderboardDefinitionPointer, out outLeaderboardDefinition);
		if (outLeaderboardDefinitionPointer != IntPtr.Zero)
		{
			Bindings.EOS_Leaderboards_Definition_Release(outLeaderboardDefinitionPointer);
		}
		return result;
	}

	public Result CopyLeaderboardDefinitionByLeaderboardId(ref CopyLeaderboardDefinitionByLeaderboardIdOptions options, out Definition? outLeaderboardDefinition)
	{
		CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal optionsInternal = default(CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLeaderboardDefinitionPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Leaderboards_CopyLeaderboardDefinitionByLeaderboardId(base.InnerHandle, ref optionsInternal, out outLeaderboardDefinitionPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<DefinitionInternal, Definition>(outLeaderboardDefinitionPointer, out outLeaderboardDefinition);
		if (outLeaderboardDefinitionPointer != IntPtr.Zero)
		{
			Bindings.EOS_Leaderboards_Definition_Release(outLeaderboardDefinitionPointer);
		}
		return result;
	}

	public Result CopyLeaderboardRecordByIndex(ref CopyLeaderboardRecordByIndexOptions options, out LeaderboardRecord? outLeaderboardRecord)
	{
		CopyLeaderboardRecordByIndexOptionsInternal optionsInternal = default(CopyLeaderboardRecordByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLeaderboardRecordPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Leaderboards_CopyLeaderboardRecordByIndex(base.InnerHandle, ref optionsInternal, out outLeaderboardRecordPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<LeaderboardRecordInternal, LeaderboardRecord>(outLeaderboardRecordPointer, out outLeaderboardRecord);
		if (outLeaderboardRecordPointer != IntPtr.Zero)
		{
			Bindings.EOS_Leaderboards_LeaderboardRecord_Release(outLeaderboardRecordPointer);
		}
		return result;
	}

	public Result CopyLeaderboardRecordByUserId(ref CopyLeaderboardRecordByUserIdOptions options, out LeaderboardRecord? outLeaderboardRecord)
	{
		CopyLeaderboardRecordByUserIdOptionsInternal optionsInternal = default(CopyLeaderboardRecordByUserIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLeaderboardRecordPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Leaderboards_CopyLeaderboardRecordByUserId(base.InnerHandle, ref optionsInternal, out outLeaderboardRecordPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<LeaderboardRecordInternal, LeaderboardRecord>(outLeaderboardRecordPointer, out outLeaderboardRecord);
		if (outLeaderboardRecordPointer != IntPtr.Zero)
		{
			Bindings.EOS_Leaderboards_LeaderboardRecord_Release(outLeaderboardRecordPointer);
		}
		return result;
	}

	public Result CopyLeaderboardUserScoreByIndex(ref CopyLeaderboardUserScoreByIndexOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
	{
		CopyLeaderboardUserScoreByIndexOptionsInternal optionsInternal = default(CopyLeaderboardUserScoreByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLeaderboardUserScorePointer = IntPtr.Zero;
		Result result = Bindings.EOS_Leaderboards_CopyLeaderboardUserScoreByIndex(base.InnerHandle, ref optionsInternal, out outLeaderboardUserScorePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<LeaderboardUserScoreInternal, LeaderboardUserScore>(outLeaderboardUserScorePointer, out outLeaderboardUserScore);
		if (outLeaderboardUserScorePointer != IntPtr.Zero)
		{
			Bindings.EOS_Leaderboards_LeaderboardUserScore_Release(outLeaderboardUserScorePointer);
		}
		return result;
	}

	public Result CopyLeaderboardUserScoreByUserId(ref CopyLeaderboardUserScoreByUserIdOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
	{
		CopyLeaderboardUserScoreByUserIdOptionsInternal optionsInternal = default(CopyLeaderboardUserScoreByUserIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLeaderboardUserScorePointer = IntPtr.Zero;
		Result result = Bindings.EOS_Leaderboards_CopyLeaderboardUserScoreByUserId(base.InnerHandle, ref optionsInternal, out outLeaderboardUserScorePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<LeaderboardUserScoreInternal, LeaderboardUserScore>(outLeaderboardUserScorePointer, out outLeaderboardUserScore);
		if (outLeaderboardUserScorePointer != IntPtr.Zero)
		{
			Bindings.EOS_Leaderboards_LeaderboardUserScore_Release(outLeaderboardUserScorePointer);
		}
		return result;
	}

	public uint GetLeaderboardDefinitionCount(ref GetLeaderboardDefinitionCountOptions options)
	{
		GetLeaderboardDefinitionCountOptionsInternal optionsInternal = default(GetLeaderboardDefinitionCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Leaderboards_GetLeaderboardDefinitionCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetLeaderboardRecordCount(ref GetLeaderboardRecordCountOptions options)
	{
		GetLeaderboardRecordCountOptionsInternal optionsInternal = default(GetLeaderboardRecordCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Leaderboards_GetLeaderboardRecordCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetLeaderboardUserScoreCount(ref GetLeaderboardUserScoreCountOptions options)
	{
		GetLeaderboardUserScoreCountOptionsInternal optionsInternal = default(GetLeaderboardUserScoreCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Leaderboards_GetLeaderboardUserScoreCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryLeaderboardDefinitions(ref QueryLeaderboardDefinitionsOptions options, object clientData, OnQueryLeaderboardDefinitionsCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryLeaderboardDefinitionsOptionsInternal optionsInternal = default(QueryLeaderboardDefinitionsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Leaderboards_QueryLeaderboardDefinitions(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryLeaderboardDefinitionsCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryLeaderboardRanks(ref QueryLeaderboardRanksOptions options, object clientData, OnQueryLeaderboardRanksCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryLeaderboardRanksOptionsInternal optionsInternal = default(QueryLeaderboardRanksOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Leaderboards_QueryLeaderboardRanks(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryLeaderboardRanksCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryLeaderboardUserScores(ref QueryLeaderboardUserScoresOptions options, object clientData, OnQueryLeaderboardUserScoresCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryLeaderboardUserScoresOptionsInternal optionsInternal = default(QueryLeaderboardUserScoresOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Leaderboards_QueryLeaderboardUserScores(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryLeaderboardUserScoresCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
