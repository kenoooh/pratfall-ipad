#define INCLUDE_LOGGING
using System;

public abstract class NetworkConnectionManagerBase
{
	private double _passedPingTime;

	private double _passedTimeoutTime;

	private double _lastConnectionResetTime = -1.0;

	private int _handshakeResponseTryCount;

	private JobHandle _approveJobHandle;

	private const double ClientResetFactor = 1.5;

	private const double ClientTimeoutFactor = 2.0;

	private const double ResetRetryTime = 10.0;

	private const double KickRetryTime = 5.0;

	private const double HostSendPauseTime = 8.0;

	public bool IsReady { get; private set; }

	public NetworkNatType NatType { get; protected set; } = NetworkNatType.NotSupported;

	public bool CanHost { get; protected set; } = true;

	public int ValidConnectionCount => Network.LobbyManager.LobbyMembers.Count - 1;

	protected virtual bool SupportsConnectionReset => false;

	public abstract bool IsInitialized();

	public abstract string GetLocalUserId();

	public abstract void Connect(NetworkLobbyMember member, Action<bool> onComplete = null);

	public abstract void Disconnect(NetworkLobbyMember member, Action<bool> onComplete = null);

	protected abstract void InternalSendData(NetworkMessageSendParams sendParams);

	public virtual void Poll()
	{
	}

	public virtual void Flush()
	{
	}

	public virtual void UpdateNatType(Action<NetworkNatType> onComplete = null)
	{
		NatType = NetworkNatType.NotSupported;
		onComplete?.Invoke(NetworkNatType.NotSupported);
	}

	protected virtual void ResetTransportConnection(NetworkLobbyMember member)
	{
	}

	public virtual void DisconnectAll()
	{
		if (Network.LobbyManager != null)
		{
			for (int i = Network.LobbyManager.LobbyMembers.Count - 1; i >= 0; i--)
			{
				Disconnect(Network.LobbyManager.LobbyMembers[i]);
			}
		}
	}

	public virtual void Cleanup()
	{
		IsReady = false;
		_passedPingTime = 0.0;
		_passedTimeoutTime = 0.0;
		_lastConnectionResetTime = -1.0;
		_handshakeResponseTryCount = 0;
		Job.Cancel(ref _approveJobHandle);
		DisconnectAll();
	}

	public void SetReady()
	{
		if (!IsReady)
		{
			IsReady = true;
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.Ready));
		}
	}

	public void SendData(NetworkMessageSendParams sendParams)
	{
		NetworkLobbyMember receiver = sendParams.Receiver;
		if (!(receiver != null) || sendParams.AllowSendToNotConnectedConnections || !(receiver.LastReceivedPacketTime < receiver.LastConnectionResetTime) || Network.UpdateManager == null || !(Network.UpdateManager.NetworkTime < receiver.SendPausedUntil))
		{
			InternalSendData(sendParams);
		}
	}

	protected void ProcessHandshakeResponse(NetworkLobbyMember receiver, NetworkHandshakeResponseType status, HandshakeResponseNetworkMessage response)
	{
		bool canApproveHandshakeResponse = CanApproveHandshakeResponse();
		if (status == NetworkHandshakeResponseType.Approved && !canApproveHandshakeResponse && _handshakeResponseTryCount < 3)
		{
			_handshakeResponseTryCount++;
			_approveJobHandle = WaitJob.Create(delegate
			{
				ProcessHandshakeResponse(receiver, status, response);
			}, 1.0);
		}
		else if ((status == NetworkHandshakeResponseType.Approved) & canApproveHandshakeResponse)
		{
			_handshakeResponseTryCount = 0;
			receiver.Status = NetworkConnectionStatus.Connected;
			if (!Network.LobbyManager.IsLobbyOwner)
			{
				receiver.Index = response.SenderIndex;
			}
			if (receiver.IsServer)
			{
				Network.LobbyManager.LocalLobbyMember.Index = response.AssignedIndex;
				Network.LobbyManager.UpdateMemberIndexes();
				Network.UpdateManager.SetNetworkTime(response.NetworkTime);
				Network.ConnectionManager.SetReady();
			}
			NetworkFrameUpdateParams updateParams = new NetworkFrameUpdateParams
			{
				SendOption = NetworkMessageSendOption.Reliable,
				SendFullState = true
			};
			Network.UpdateManager.CreateAndSendNetworkFrame(updateParams);
			SendFullFrameRequest();
		}
		else
		{
			receiver.Status = NetworkConnectionStatus.NotConnected;
			NetworkSignalType signalType = NetworkSignalType.ConnectionFailed;
			if (response.ResponseType == NetworkHandshakeResponseType.RejectedInvalidVersion)
			{
				signalType = NetworkSignalType.ConnectionRejectedInvalidVersion;
			}
			else if (response.ResponseType == NetworkHandshakeResponseType.RejectedJoinNotAllowed)
			{
				signalType = NetworkSignalType.ConnectionRejectedJoinNotAllowed;
			}
			Network.Instance.Shutdown(NetworkShutdownReason.Error);
			Network.SignalBus.Publish(NetworkSignal.Create(signalType));
		}
	}

	private static void SendFullFrameRequest()
	{
		RequestFullFrameNetworkMessage requestFullFrameNetworkMessage = new RequestFullFrameNetworkMessage
		{
			SenderIndex = Network.LobbyManager.LocalLobbyMember.Index
		};
		Network.MessageManager.SendMessageToMember(requestFullFrameNetworkMessage);
	}

	private bool CanApproveHandshakeResponse()
	{
		if (Network.LobbyManager.LocalLobbyMember == null)
		{
			Log.Error("Cannot approve handshake response, local lobby member is null", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionManagerBase.cs", 248);
			return false;
		}
		return true;
	}

	public string GetEosUserId()
	{
		return EosManager.LocalUserId;
	}

	public void PingAllPlayer(double delta)
	{
		if (Network.IsShuttingDown || Network.LobbyManager.LocalLobbyMember == null)
		{
			return;
		}
		_passedPingTime += delta;
		if (_passedPingTime < 5.0)
		{
			return;
		}
		PingNetworkMessage pingMessage = new PingNetworkMessage
		{
			SenderIndex = Network.LobbyManager.LocalLobbyMember.Index,
			Time = Network.UpdateManager.NetworkTime
		};
		if (Network.LobbyManager.IsLobbyOwner)
		{
			foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
			{
				if (!member.IsLocal && member.Status == NetworkConnectionStatus.Connected)
				{
					pingMessage.TargetIndex = member.Index;
					Network.MessageManager.SendMessageToMember(pingMessage, NetworkMessageSendOption.Unreliable, member);
				}
			}
		}
		else
		{
			NetworkLobbyMember targetMember = Network.LobbyManager.LobbyOwner;
			if (targetMember == null)
			{
				return;
			}
			pingMessage.TargetIndex = targetMember.Index;
			Network.MessageManager.SendMessageToMember(pingMessage, NetworkMessageSendOption.Unreliable, targetMember);
		}
		_passedPingTime = 0.0;
	}

	public void ProcessPingMessage(PingNetworkMessage message, NetworkLobbyMember sender)
	{
		if (Network.LobbyManager != null && Network.UpdateManager != null && !(Network.LobbyManager.LocalLobbyMember == null) && !(sender == null))
		{
			if (message.SenderIndex == Network.LobbyManager.LocalLobbyMember.Index)
			{
				sender.Ping = (Network.UpdateManager.NetworkTime - message.Time) * 1000.0;
			}
			else
			{
				Network.MessageManager.SendMessageToMember(message, NetworkMessageSendOption.Unreliable, sender);
			}
		}
	}

	public void CheckTimeouts(double delta)
	{
		bool checkReset = Network.Config.ConnectionResetTime > 0.0 && SupportsConnectionReset;
		if (!Network.Config.CheckConnectionTimeout && !checkReset)
		{
			return;
		}
		_passedTimeoutTime += delta;
		if (_passedTimeoutTime < Network.Config.ConnectionTimeoutCheckInterval)
		{
			return;
		}
		_passedTimeoutTime = 0.0;
		double currentTime = Network.UpdateManager.NetworkTime;
		if (!Network.LobbyManager.IsLobbyOwner)
		{
			NetworkLobbyMember host = Network.LobbyManager.LobbyOwner;
			if (!IsCheckedConnection(host))
			{
				return;
			}
			double hostSilentTime = currentTime - host.LastReceivedPacketTime;
			if (Network.Config.CheckConnectionTimeout && hostSilentTime > (double)Network.Config.ConnectionTimeout * 2.0)
			{
				if (!(currentTime - host.LastKickTime < 5.0))
				{
					host.LastKickTime = currentTime;
					Log.Always($"Leaving the lobby: no message from the host for {hostSilentTime:F1} s (network time {currentTime:F1} s, last message at {host.LastReceivedPacketTime:F1} s)", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionManagerBase.cs", 360);
					WaitFrameJob.Create(delegate
					{
						Network.Instance.Shutdown(NetworkShutdownReason.ServerLeft);
					}, 1uL);
				}
			}
			else
			{
				CheckConnectionReset(host, currentTime, isClient: true);
			}
			return;
		}
		for (int i = Network.LobbyManager.LobbyMembers.Count - 1; i >= 0; i--)
		{
			NetworkLobbyMember member = Network.LobbyManager.LobbyMembers[i];
			if (IsCheckedConnection(member))
			{
				double passedTime = currentTime - member.LastReceivedPacketTime;
				if (Network.Config.CheckConnectionTimeout && passedTime > (double)Network.Config.ConnectionTimeout)
				{
					if (!(currentTime - member.LastKickTime < 5.0))
					{
						member.LastKickTime = currentTime;
						Log.Always($"Kicking member {member.Index} ({member.User.Platform}): no message for {passedTime:F1} s (network time {currentTime:F1} s, last message at {member.LastReceivedPacketTime:F1} s)", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionManagerBase.cs", 385);
						Network.LobbyManager.KickPlayer(member, NetworkMemberKickReason.Timeout);
					}
				}
				else
				{
					CheckConnectionReset(member, currentTime);
				}
			}
		}
	}

	private static bool IsCheckedConnection(NetworkLobbyMember member)
	{
		if (member != null && !member.IsLocal && member.Status == NetworkConnectionStatus.Connected && member.LastReceivedPacketTime != 0.0)
		{
			return !member.IsHandshakePending;
		}
		return false;
	}

	protected static void MarkTransportAccepted(NetworkLobbyMember member)
	{
		if (!(member == null) && Network.UpdateManager != null)
		{
			member.TransportAcceptedTime = Network.UpdateManager.NetworkTime;
		}
	}

	protected static void MarkTransportInterrupted(NetworkLobbyMember member)
	{
		if (!(member == null) && Network.UpdateManager != null)
		{
			member.TransportInterruptedTime = Network.UpdateManager.NetworkTime;
		}
	}

	private void CheckConnectionReset(NetworkLobbyMember member, double currentTime, bool isClient = false)
	{
		double resetTime = Network.Config.ConnectionResetTime;
		if (resetTime <= 0.0 || !SupportsConnectionReset || member.Index == 0)
		{
			return;
		}
		if (isClient)
		{
			resetTime *= 1.5;
		}
		if (!isClient && Network.Config.InterruptedResetTime > 0.0 && member.TransportInterruptedTime >= member.LastReceivedPacketTime)
		{
			resetTime = Math.Min(resetTime, Network.Config.InterruptedResetTime);
		}
		double passedTime = currentTime - member.LastReceivedPacketTime;
		if (member.ResyncAfterReset && member.LastReceivedPacketTime > member.LastConnectionResetTime)
		{
			member.ResyncAfterReset = false;
			Log.Always($"Connection to member {member.Index} ({member.User.Platform}) is back {member.LastReceivedPacketTime - member.LastConnectionResetTime:F1} s after the reset, resync", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionManagerBase.cs", 442);
			if (Network.LobbyManager.IsLobbyOwner)
			{
				foreach (NetworkLobbyMember other in Network.LobbyManager.LobbyMembers)
				{
					if (!(other == null) && !(other == member) && !other.IsLocal && other.Status == NetworkConnectionStatus.Connected)
					{
						Network.MessageManager.SendMessageToMember(new MemberJoinedNetworkMessage
						{
							MemberData = Network.LobbyManager.GetNetworkLobbyMemberData(other)
						}, NetworkMessageSendOption.Reliable, member);
					}
				}
			}
			Network.UpdateManager.ProcessFullFrameRequestMessage(new RequestFullFrameNetworkMessage
			{
				SenderIndex = member.Index
			}, member);
			Network.MessageManager.SendMessageToMember(new RequestFullFrameNetworkMessage
			{
				SenderIndex = Network.LobbyManager.LocalLobbyMember.Index
			}, NetworkMessageSendOption.Reliable, member);
		}
		else if (!(passedTime < resetTime) && (!(member.LastConnectionResetTime > member.LastReceivedPacketTime) || !(currentTime - member.LastConnectionResetTime < 10.0)) && (!(member.TransportAcceptedTime > member.LastConnectionResetTime) || !(currentTime - member.TransportAcceptedTime < 10.0)) && _lastConnectionResetTime != currentTime)
		{
			_lastConnectionResetTime = currentTime;
			Log.Always($"Resetting the connection to member {member.Index} ({member.User.Platform}): no message for {passedTime:F1} s", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionManagerBase.cs", 480);
			member.LastConnectionResetTime = currentTime;
			member.ResyncAfterReset = true;
			if (!isClient)
			{
				member.SendPausedUntil = currentTime + 8.0;
			}
			ResetTransportConnection(member);
		}
	}
}
