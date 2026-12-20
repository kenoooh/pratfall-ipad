namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogEventOptions
{
	public nint ClientHandle { get; set; }

	public uint EventId { get; set; }

	public LogEventParamPair[] Params { get; set; }
}
