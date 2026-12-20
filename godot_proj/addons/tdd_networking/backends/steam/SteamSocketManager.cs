#if !IOS && !DISABLE_STEAMWORKS
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Steamworks;
using Steamworks.Data;

public class SteamSocketManager : SocketManager
{
	public Action<Connection, ConnectionInfo> OnConnectionChange;

	private static byte[] _buffer = new byte[2048];

	private readonly Dictionary<ulong, Connection> _connections = new Dictionary<ulong, Connection>();

	public void Shutdown()
	{
		DisconnectAll();
		Close();
		_connections.Clear();
		OnConnectionChange = null;
	}

	public void DisconnectAll(NetworkDisconnectReason reason = NetworkDisconnectReason.Unknown)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		foreach (Connection item in Connected)
		{
			item.Close(linger: false, (int)reason);
		}
		_connections.Clear();
	}

	public void SendData(SteamId userId, ReadOnlyMemory<byte> data, SendType sendType)
	{
		if (SteamClient.IsValid && _connections.TryGetValue(userId.Value, out var connection))
		{
			int length = data.Length;
			EnsureBufferCapacity(length);
			data.Span.CopyTo(_buffer);
			Result result = connection.SendMessage(_buffer, 0, length, sendType, 0);
			if (result != Result.OK)
			{
				Log.Always($"Send data failed with result: {result}.\nMessage size: {length} (Connection: {connection.Id})", Log.LogLevel.Warning, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamSocketManager.cs", 60);
			}
		}
	}

	public override void OnConnectionChanged(Connection connection, ConnectionInfo info)
	{
		base.OnConnectionChanged(connection, info);
		Log.Always($"SteamSocketManager connection changed: {info.State}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamSocketManager.cs", 73);
		if (info.State == ConnectionState.ProblemDetectedLocally)
		{
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ConnectionIssueDetected));
		}
		else
		{
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ConnectionIssueResolved));
		}
		OnConnectionChange?.Invoke(connection, info);
	}

	public override void OnConnecting(Connection connection, ConnectionInfo info)
	{
		base.OnConnecting(connection, info);
		connection.Accept();
	}

	public override void OnConnected(Connection connection, ConnectionInfo info)
	{
		base.OnConnected(connection, info);
		_connections[info.Identity.SteamId.Value] = connection;
	}

	public override void OnDisconnected(Connection connection, ConnectionInfo info)
	{
		base.OnDisconnected(connection, info);
		_connections.Remove(info.Identity.SteamId.Value);
	}

	public override void OnMessage(Connection connection, NetIdentity identity, nint data, int size, long messageNum, long recvTime, int channel)
	{
		base.OnMessage(connection, identity, data, size, messageNum, recvTime, channel);
		EnsureBufferCapacity(size);
		Marshal.Copy(data, _buffer, 0, size);
		Network.MessageManager.ReceivedMessage(GetSender(identity), new ReadOnlyMemory<byte>(_buffer, 0, size));
	}

	private NetworkLobbyMember GetSender(NetIdentity identity)
	{
		return Network.LobbyManager.GetMemberBySteamId(identity.SteamId);
	}

	private static void EnsureBufferCapacity(int size)
	{
		if (size >= _buffer.Length)
		{
			_buffer = new byte[size];
		}
	}
}

#endif
