#define INCLUDE_LOGGING
using System;
using Godot;

public static class SeasonalEvents
{
	private readonly struct EventInfo(string name, int month, int day, int daysBefore, int daysAfter, string legacyForceArg = null)
	{
		public readonly string Name = name;

		public readonly int Month = month;

		public readonly int Day = day;

		public readonly int DaysBefore = daysBefore;

		public readonly int DaysAfter = daysAfter;

		public readonly string LegacyForceArg = legacyForceArg;
	}

	private const string NoEventsArg = "--no-events";

	private const string ForceEventArgPrefix = "--event-";

	private static readonly EventInfo[] Events = new EventInfo[1]
	{
		new EventInfo("halloween", 10, 31, 10, 10, "--halloween")
	};

	private static bool? _disabledCache;

	private static readonly bool?[] ForcedCache = new bool?[Events.Length];

	public static int EventCount => Events.Length;

	public static bool IsActive(SeasonalEvent seasonalEvent)
	{
		if (AreEventsDisabledByCommandLine())
		{
			return false;
		}
		if (IsForcedByCommandLine(seasonalEvent))
		{
			return true;
		}
		EventInfo info = Events[(int)seasonalEvent];
		DateTime today = DateTime.UtcNow.Date;
		for (int year = today.Year - 1; year <= today.Year + 1; year++)
		{
			DateTime eventDay = new DateTime(year, info.Month, info.Day);
			if ((today - eventDay.AddDays(-info.DaysBefore)).TotalDays >= 0.0 && (eventDay.AddDays(info.DaysAfter) - today).TotalDays >= 0.0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool AreEventsDisabledByCommandLine()
	{
		bool valueOrDefault = _disabledCache == true;
		if (!_disabledCache.HasValue)
		{
			valueOrDefault = HasArg("--no-events");
			_disabledCache = valueOrDefault;
		}
		return _disabledCache.Value;
	}

	public static bool IsForcedByCommandLine(SeasonalEvent seasonalEvent)
	{
		return false;
	}

	public static T LoadContent<T>(string path) where T : Resource
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		T val = ResourceLoader.Load<T>(path, null, ResourceLoader.CacheMode.Reuse);
		LogIfLoadFailed(val, path);
		return val;
	}

	private static void LogIfLoadFailed(Resource resource, string path)
	{
		if (!resource.IsValid())
		{
			Log.Error("Failed to load seasonal event content: " + path, null, "C:\\Dev\\pratfall\\Project\\scripts\\seasonal_events\\SeasonalEvents.cs", 123);
		}
	}

	private static bool HasArg(string arg)
	{
		return SystemArguments.HasFlag(arg);
	}
}
