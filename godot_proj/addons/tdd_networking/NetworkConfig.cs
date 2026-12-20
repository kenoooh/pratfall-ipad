public class NetworkConfig
{
	public bool CheckConnectionTimeout { get; init; }

	public ulong ConnectionTimeout { get; init; } = 30uL;

	public double ConnectionTimeoutCheckInterval { get; init; } = 5.0;

	public double ConnectionResetTime { get; init; }

	public double InterruptedResetTime { get; init; }

	public bool CheckHandshakeTimeout { get; init; }

	public ulong HandshakeTimeout { get; init; } = 30000uL;

	public ulong NetworkIdBlockTimeInMs { get; init; } = 30000uL;

	public double NetworkIdBlockCheckInterval { get; init; } = 5.0;

	public uint MaxLobbyMembers { get; init; } = 16u;

	public bool EnableFrameSessionId { get; init; }

	public ulong MaxNetVarCacheAgeInMs { get; init; } = 10000uL;

	public bool RemoveOutdatedNetVarsFromCache { get; init; } = true;

	public bool TrackBandwidth { get; init; } = true;

	public bool EnableDirectVoiceConnection { get; init; }
}
