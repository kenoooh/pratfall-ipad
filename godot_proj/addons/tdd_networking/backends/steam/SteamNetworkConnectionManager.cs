#if !IOS && !DISABLE_STEAMWORKS
#define QH_CRASH_REPORTER_ENABLED
#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using Epic.OnlineServices.P2P;
using Steamworks;
using Steamworks.Data;

public class SteamNetworkConnectionManager : NetworkConnectionManagerBase
{
	private readonly List<SteamConnectionManager> _connections = new List<SteamConnectionManager>(8);

	private SteamSocketManager _socketManager;

	private readonly List<JobHandle> _activeJobs = new List<JobHandle>();

	public override string GetLocalUserId()
	{
		return Steam.UserId.Value.ToString();
	}

	public override bool IsInitialized()
	{
		return true;
	}

	public SteamNetworkConnectionManager()
	{
		SetupDebugging();
		StartServer();
	}

	~SteamNetworkConnectionManager()
	{
		Cleanup();
		StopServer();
	}

	public override void Cleanup()
	{
		base.Cleanup();
		if (!SteamClient.IsValid)
		{
			return;
		}
		Flush();
		foreach (SteamConnectionManager connection in _connections)
		{
			try
			{
				connection?.Shutdown();
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
		_connections.Clear();
		foreach (JobHandle activeJob in _activeJobs)
		{
			JobHandle jobRef = activeJob;
			Job.Cancel(ref jobRef);
		}
		_activeJobs.Clear();
	}

	public override void Poll()
	{
		base.Poll();
		if (!SteamClient.IsValid)
		{
			return;
		}
		try
		{
			_socketManager?.Receive();
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		for (int i = _connections.Count - 1; i >= 0; i--)
		{
			try
			{
				SteamConnectionManager connection = _connections[i];
				if (connection != null && connection.Connected)
				{
					connection.Receive();
				}
			}
			catch (Exception exception2)
			{
				CrashReporter.CaptureException(exception2);
			}
		}
	}

	public override void Flush()
	{
		base.Flush();
		if (!SteamClient.IsValid)
		{
			return;
		}
		for (int i = _connections.Count - 1; i >= 0; i--)
		{
			try
			{
				SteamConnectionManager connection = _connections[i];
				if (connection != null && connection.Connected)
				{
					connection.Connection.Flush();
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
	}

	private void StartServer()
	{
		if (!SteamClient.IsValid || _socketManager != null)
		{
			return;
		}
		try
		{
			_socketManager = SteamNetworkingSockets.CreateRelaySocket<SteamSocketManager>();
			base.CanHost = true;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			base.CanHost = false;
			Log.Error("Failed to start socket server", "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkConnectionManager.cs", 147);
		}
	}

	private void StopServer()
	{
		if (SteamClient.IsValid && _socketManager != null)
		{
			_socketManager.Shutdown();
			_socketManager = null;
			base.CanHost = false;
		}
	}

	public override void Connect(NetworkLobbyMember member, Action<bool> onComplete = null)
	{
		if (!SteamClient.IsValid || !(member != null) || (ulong)member.SteamUserId == (ulong)Steam.UserId || (ulong)member.SteamUserId == 0L)
		{
			return;
		}
		if (member.SteamConnection == null)
		{
			SteamId serverId = member.SteamUserId;
			member.SteamConnection = SteamNetworkingSockets.ConnectRelay<SteamConnectionManager>(serverId);
			member.SteamConnection.Server = member;
			SteamConnectionManager steamConnection = member.SteamConnection;
			steamConnection.OnConnectionChange = (Action<NetworkLobbyMember, Connection, ConnectionInfo>)Delegate.Combine(steamConnection.OnConnectionChange, (Action<NetworkLobbyMember, Connection, ConnectionInfo>)delegate(NetworkLobbyMember lobbyMember, Connection connection, ConnectionInfo connectionInfo)
			{
				if (connectionInfo.State == ConnectionState.Connected)
				{
					lobbyMember.Status = NetworkConnectionStatus.Connected;
				}
				else if (connectionInfo.State == ConnectionState.Connecting || connectionInfo.State == ConnectionState.FindingRoute)
				{
					lobbyMember.Status = NetworkConnectionStatus.Connecting;
				}
				else if (connectionInfo.State == ConnectionState.ClosedByPeer || connectionInfo.State == ConnectionState.ProblemDetectedLocally)
				{
					lobbyMember.Status = NetworkConnectionStatus.NotConnected;
				}
			});
			_activeJobs.Add(Job.Create(delegate(JobHandle job, double _)
			{
				if (member.SteamConnection.Connected)
				{
					_activeJobs.Remove(job);
					Job.Complete(ref job);
					_connections.Add(member.SteamConnection);
					onComplete?.Invoke(obj: true);
					if (object.Equals(Network.LobbyManager.LobbyOwner, member))
					{
						Network.HandshakeHandler.RequestHandshake(member, base.ProcessHandshakeResponse);
					}
				}
			}));
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	public override void Disconnect(NetworkLobbyMember member, Action<bool> onComplete = null)
	{
		if (!SteamClient.IsValid || !(member != null) || (ulong)member.SteamUserId == (ulong)Steam.UserId || (ulong)member.SteamUserId == 0L)
		{
			return;
		}
		if (member.SteamConnection != null)
		{
			_connections.Remove(member.SteamConnection);
			try
			{
				member.SteamConnection.Shutdown();
				member.SteamConnection = null;
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			onComplete?.Invoke(obj: true);
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	protected override void InternalSendData(NetworkMessageSendParams sendParams)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		SendType sendType = GetSendType(sendParams.SendOption);
		if (sendParams.Receiver == null)
		{
			foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
			{
				if (member != null && (member.Status == NetworkConnectionStatus.Connected || sendParams.AllowSendToNotConnectedConnections) && !member.IsLocal)
				{
					try
					{
						if (Network.LobbyManager.IsLobbyOwner)
						{
							_socketManager?.SendData(member.SteamUserId, sendParams.Data, sendType);
						}
						else
						{
							member.SteamConnection.SendData(sendParams.Data, sendType);
						}
					}
					catch (Exception exception)
					{
						CrashReporter.CaptureException(exception);
					}
				}
			}
			return;
		}
		if ((sendParams.Receiver.Status != NetworkConnectionStatus.Connected && !sendParams.AllowSendToNotConnectedConnections) || sendParams.Receiver.IsLocal)
		{
			return;
		}
		try
		{
			if (Network.LobbyManager.IsLobbyOwner)
			{
				_socketManager?.SendData(sendParams.Receiver.SteamUserId, sendParams.Data, sendType);
			}
			else
			{
				sendParams.Receiver.SteamConnection.SendData(sendParams.Data, sendType);
			}
		}
		catch (Exception exception2)
		{
			CrashReporter.CaptureException(exception2);
		}
	}

	private static void SetupDebugging()
	{
		if (Network.DebugLevel > 0 && Network.DebugLevel <= 8)
		{
			SteamNetworkingUtils.DebugLevel = (NetDebugOutput)Network.DebugLevel;
			Log.Always($"Set Steam Networking debug level: {SteamNetworkingUtils.DebugLevel}", Log.LogLevel.Info, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkConnectionManager.cs", 340);
			SteamNetworkingUtils.OnDebugOutput += delegate(NetDebugOutput nType, string str)
			{
				Log.Always($"{nType}: {str}", GetLogLevel(nType), "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkConnectionManager.cs", 345);
			};
		}
	}

	private static Log.LogLevel GetLogLevel(NetDebugOutput output)
	{
		switch (output)
		{
		case NetDebugOutput.Bug:
		case NetDebugOutput.Error:
			return Log.LogLevel.Error;
		case NetDebugOutput.Important:
		case NetDebugOutput.Warning:
			return Log.LogLevel.Warning;
		default:
			return Log.LogLevel.Info;
		}
	}

	public override void UpdateNatType(Action<NetworkNatType> onComplete = null)
	{
		if (base.NatType != NetworkNatType.Unknown && base.NatType != NetworkNatType.NotSupported)
		{
			onComplete?.Invoke(base.NatType);
			return;
		}
		EosP2PManager.GetNatType(delegate(NATType natType)
		{
			onComplete?.Invoke(EosNetworkConnectionManager_Cs.ConvertNatType(natType));
		});
	}

	private static SendType GetSendType(NetworkMessageSendOption sendOption)
	{
		if (sendOption != NetworkMessageSendOption.Reliable)
		{
			return SendType.Unreliable;
		}
		return SendType.Reliable;
	}

	public static NetworkConnectionStatus ConvertConnectionStateToStatus(ConnectionState state)
	{
		return state switch
		{
			ConnectionState.Connected => NetworkConnectionStatus.Connected, 
			ConnectionState.Connecting => NetworkConnectionStatus.Connecting, 
			_ => NetworkConnectionStatus.NotConnected, 
		};
	}
}

#endif
