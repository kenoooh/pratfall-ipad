using Epic.OnlineServices.Logging;

public class EosConfig
{
	public string ProductId { get; init; }

	public string SandboxId { get; init; }

	public string DeploymentId { get; init; }

	public string ClientId { get; init; }

	public string ClientSecret { get; init; }

	public bool TryNativeLogin { get; init; }

	public int MaxLoginAttempts { get; init; } = 3;

	public LogLevel LogLevel { get; init; }

	public bool IsP2PEnabled { get; init; } = true;

	public bool ForceRelay { get; init; }

	public string SocketName { get; init; } = "TddEosSocket";

	public bool IsLobbyEnabled { get; init; } = true;

	public bool IsRtcEnabled { get; init; } = true;

	public bool RtcUseManualAudioOutput { get; init; } = true;

	public bool RtcJoinAfterReady { get; init; }

	public bool ResetDeviceId { get; init; }

	public string SteamIdentity { get; init; } = "epiconlineservices";
}
