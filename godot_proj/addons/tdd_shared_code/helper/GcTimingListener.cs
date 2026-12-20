#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Tracing;

public class GcTimingListener : EventListener
{
	public readonly record struct GcTiming(long Index, int Generation, double DurationSeconds);

	private readonly ConcurrentDictionary<long, long> _gcStartTicks = new ConcurrentDictionary<long, long>();

	public bool IncludeGen0 { get; set; } = true;

	public bool IncludeGen1 { get; set; } = true;

	public bool IncludeGen2 { get; set; } = true;

	public event Action<GcTiming> OnGcTiming;

	protected override void OnEventSourceCreated(EventSource eventSource)
	{
		if (eventSource.Name == "Microsoft-Windows-DotNETRuntime" || eventSource.Name == "System.Runtime")
		{
			EnableEvents(eventSource, EventLevel.Informational, (EventKeywords)1L);
		}
	}

	protected override void OnEventWritten(EventWrittenEventArgs e)
	{
		string name = e.EventName ?? string.Empty;
		if (name.Contains("GCStart", StringComparison.Ordinal))
		{
			long gcIndex = GetPayloadInt64(e, "Count") ?? GetPayloadInt64(e, "GCIndex") ?? (-1);
			int gen = (int)(GetPayloadInt64(e, "Depth") ?? (-1));
			if (IsGenIncluded(gen))
			{
				long t0 = Stopwatch.GetTimestamp();
				if (gcIndex >= 0)
				{
					_gcStartTicks[gcIndex] = t0;
				}
				else
				{
					_gcStartTicks[-1L] = t0;
				}
			}
		}
		else
		{
			if (!name.Contains("GCEnd", StringComparison.Ordinal))
			{
				return;
			}
			long gcIndex2 = GetPayloadInt64(e, "Count") ?? GetPayloadInt64(e, "GCIndex") ?? (-1);
			int gen2 = (int)(GetPayloadInt64(e, "Depth") ?? (-1));
			if (IsGenIncluded(gen2))
			{
				long t1 = Stopwatch.GetTimestamp();
				if (gcIndex2 >= 0 && _gcStartTicks.TryRemove(gcIndex2, out var t2))
				{
					Emit(gcIndex2, gen2, t2, t1);
				}
				else if (_gcStartTicks.TryRemove(-1L, out t2))
				{
					Emit(-1L, gen2, t2, t1);
				}
			}
		}
	}

	private void Emit(long gcIndex, int gen, long t0, long t1)
	{
		double durationSeconds = (double)(t1 - t0) / (double)Stopwatch.Frequency;
		OnGcTiming?.Invoke(new GcTiming(gcIndex, gen, durationSeconds));
	}

	private bool IsGenIncluded(int gen)
	{
		return gen switch
		{
			0 => IncludeGen0, 
			1 => IncludeGen1, 
			2 => IncludeGen2, 
			_ => true, 
		};
	}

	private static long? GetPayloadInt64(EventWrittenEventArgs e, string key)
	{
		if (e.PayloadNames == null || e.Payload == null)
		{
			return null;
		}
		for (int i = 0; i < e.PayloadNames.Count; i++)
		{
			if (string.Equals(e.PayloadNames[i], key, StringComparison.Ordinal))
			{
				object v = e.Payload[i];
				if (v == null)
				{
					return null;
				}
				try
				{
					return Convert.ToInt64(v);
				}
				catch (Exception exception)
				{
					CrashReporter.CaptureException(exception);
					return null;
				}
			}
		}
		return null;
	}
}
