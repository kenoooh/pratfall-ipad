#define INCLUDE_LOGGING
using Epic.OnlineServices;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

public class NetworkLobbyMember
{
	public readonly ushort LocalId = GetNextLocalId();

	private static ushort _lastMemberId;

#if !IOS && !DISABLE_STEAMWORKS
	public SteamId SteamUserId { get; set; }

	public SteamConnectionManager SteamConnection { get; set; }
#else
	public ulong SteamUserId { get; set; }
#endif

	public ProductUserId EosUserId { get; set; }

	public GamePlatformUser User { get; set; }

	public NetworkBackendType MemberType { get; set; }

	public NetworkConnectionStatus Status { get; set; }

	public byte Index { get; set; }

	public bool IsServer { get; set; }

	public bool IsLocal { get; set; }

	public double LastReceivedPacketTime { get; set; }

	public double Ping { get; set; }

	public long ReceivedPackets { get; set; }

	public double LastConnectionResetTime { get; set; }

	public bool ResyncAfterReset { get; set; }

	public double TransportInterruptedTime { get; set; }

	public double LastKickTime { get; set; }

	public double SendPausedUntil { get; set; }

	public double TransportAcceptedTime { get; set; }

	public bool IsHandshakePending { get; set; }

	private static ushort GetNextLocalId()
	{
		_lastMemberId++;
		return _lastMemberId;
	}

	public bool IsUserEosIdNull()
	{
		return EosUserId == null;
	}

	public string GetLobbyMemberId()
	{
#if !IOS && !DISABLE_STEAMWORKS
		if (Network.LobbyManager is SteamNetworkLobbyManager)
		{
			return SteamUserId.ToString();
		}
#endif
		if (Network.LobbyManager is EosNetworkLobbyManager && EosUserId != null)
		{
			return EosUserId.ToString();
		}
		if (Network.LobbyManager is OfflineNetworkLobbyManager)
		{
			return string.Empty;
		}
		Log.Error($"Lobby member id not found for member:\nIndex: {Index}, Status: {Status}, IsLocal: {IsLocal}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\lobby\\NetworkLobbyMember.cs", 99);
		return null;
	}

	public override bool Equals(object obj)
	{
		if (this == obj)
		{
			return true;
		}
		if (obj == null || obj.GetType() != GetType())
		{
			return false;
		}
		NetworkLobbyMember other = (NetworkLobbyMember)obj;
		if (MemberType != other.MemberType)
		{
			return false;
		}
		if (other.MemberType == NetworkBackendType.Eos)
		{
			if ((object)EosUserId == null && (object)other.EosUserId == null)
			{
				return true;
			}
			if ((object)EosUserId == null || (object)other.EosUserId == null)
			{
				return false;
			}
			return EosUserId.Equals(other.EosUserId);
		}
		if (other.MemberType == NetworkBackendType.Native)
		{
			return (ulong)SteamUserId == (ulong)other.SteamUserId;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return LocalId.GetHashCode();
	}

	public static bool operator ==(NetworkLobbyMember left, NetworkLobbyMember right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(NetworkLobbyMember left, NetworkLobbyMember right)
	{
		return !object.Equals(left, right);
	}

	public override string ToString()
	{
		return GetDebugString();
	}

	public string GetDebugString()
	{
		if (!IsLocal)
		{
			if (Status != NetworkConnectionStatus.Connected)
			{
				return $"LocalId: {LocalId} EosId: {EosUserId}, Status: {Status}, Index: {Index}, IsServer: {IsServer}, User: {User}";
			}
			return $"LocalId: {LocalId} EosId: {EosUserId}, Status: {Status}, Index: {Index}, IsServer: {IsServer}, User: {User}, LastReceivedPacketTime: {LastReceivedPacketTime:F2}, Ping: {Ping:F0} ms";
		}
		return $"LocalId: {LocalId} EosId: {EosUserId}, Status: {Status}, Index: {Index}, IsServer: {IsServer}, User: {User}";
	}
}
