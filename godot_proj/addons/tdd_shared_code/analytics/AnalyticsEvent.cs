using System;

public struct AnalyticsEvent
{
	public string EventType { get; set; } = null;

	public string UserId { get; set; } = Analytics.UserId;

	public string SessionId { get; set; } = string.Empty;

	public string ProjectName { get; set; } = Game.Config.GameName;

	public string GameVersion { get; set; } = Game.Version.GetVersion();

	public DateTime Timestamp { get; set; } = default(DateTime);

	public object Data { get; set; } = null;

	public AnalyticsEvent()
	{
	}
}
