using System;

namespace Epic.OnlineServices.Stats;

public sealed class StatsInterface : Handle
{
	public const int COPYSTATBYINDEX_API_LATEST = 1;

	public const int COPYSTATBYNAME_API_LATEST = 1;

	public const int GETSTATCOUNT_API_LATEST = 1;

	public const int GETSTATSCOUNT_API_LATEST = 1;

	public const int INGESTDATA_API_LATEST = 1;

	public const int INGESTSTAT_API_LATEST = 3;

	public const int MAX_INGEST_STATS = 3000;

	public const int MAX_QUERY_STATS = 1000;

	public const int QUERYSTATS_API_LATEST = 3;

	public const int STAT_API_LATEST = 1;

	public const int TIME_UNDEFINED = -1;

	public StatsInterface()
	{
	}

	public StatsInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyStatByIndex(ref CopyStatByIndexOptions options, out Stat? outStat)
	{
		CopyStatByIndexOptionsInternal optionsInternal = default(CopyStatByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outStatPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Stats_CopyStatByIndex(base.InnerHandle, ref optionsInternal, out outStatPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<StatInternal, Stat>(outStatPointer, out outStat);
		if (outStatPointer != IntPtr.Zero)
		{
			Bindings.EOS_Stats_Stat_Release(outStatPointer);
		}
		return result;
	}

	public Result CopyStatByName(ref CopyStatByNameOptions options, out Stat? outStat)
	{
		CopyStatByNameOptionsInternal optionsInternal = default(CopyStatByNameOptionsInternal);
		optionsInternal.Set(ref options);
		nint outStatPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Stats_CopyStatByName(base.InnerHandle, ref optionsInternal, out outStatPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<StatInternal, Stat>(outStatPointer, out outStat);
		if (outStatPointer != IntPtr.Zero)
		{
			Bindings.EOS_Stats_Stat_Release(outStatPointer);
		}
		return result;
	}

	public uint GetStatsCount(ref GetStatCountOptions options)
	{
		GetStatCountOptionsInternal optionsInternal = default(GetStatCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Stats_GetStatsCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void IngestStat(ref IngestStatOptions options, object clientData, OnIngestStatCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		IngestStatOptionsInternal optionsInternal = default(IngestStatOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Stats_IngestStat(base.InnerHandle, ref optionsInternal, clientDataPointer, OnIngestStatCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryStats(ref QueryStatsOptions options, object clientData, OnQueryStatsCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryStatsOptionsInternal optionsInternal = default(QueryStatsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Stats_QueryStats(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryStatsCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
