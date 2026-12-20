public struct AnalyticsConfig
{
	public string ApiKey { get; init; } = null;

	public string AnalyticsUrl { get; init; } = "https://analyticsapi.quadhead.games/v1/event";

	public string HeartbeatUrl { get; init; } = "https://analyticsapi.quadhead.games/v1/heartbeat";

	public int FlushIntervalMs { get; init; } = 30000;

	public bool WriteUnsentEventsToFile { get; init; } = true;

	public int MaxEventsKeptInQueue { get; init; } = 250;

	public bool UseHeartbeat { get; init; } = true;

	public double HeartbeatInterval { get; init; } = 180.0;

	public string SaveDataPath { get; init; } = "user://analytics_data.json";

	public string EventsQueueDataPath { get; init; } = "user://analytics_events.json";

	public AnalyticsConfig()
	{
	}
}
