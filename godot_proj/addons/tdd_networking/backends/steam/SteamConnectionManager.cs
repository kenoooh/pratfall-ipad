#if !IOS && !DISABLE_STEAMWORKS
using System;
using System.Runtime.InteropServices;
using Steamworks;
using Steamworks.Data;

public class SteamConnectionManager : ConnectionManager
{
	public Action<NetworkLobbyMember, Connection, ConnectionInfo> OnConnectionChange;

	private static byte[] _buffer = new byte[2048];

	public NetworkConnectionStatus ConnectionStatus { get; private set; }

	public NetworkLobbyMember Server { get; set; }

	public void Shutdown()
	{
		Close();
		ConnectionStatus = NetworkConnectionStatus.NotConnected;
		Server = null;
		OnConnectionChange = null;
	}

	public void SendData(ReadOnlyMemory<byte> data, SendType sendType)
	{
		if (SteamClient.IsValid)
		{
			int length = data.Length;
			EnsureBufferCapacity(length);
			data.Span.CopyTo(_buffer);
			Result result = Connection.SendMessage(_buffer, 0, length, sendType, 0);
			if (result != Result.OK)
			{
				Log.Always($"Send data failed with result: {result}.\nMessage size: {length} (Connection: {Connection.Id})", Log.LogLevel.Warning, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamConnectionManager.cs", 43);
			}
		}
	}

	public override void OnConnectionChanged(ConnectionInfo info)
	{
		base.OnConnectionChanged(info);
		Log.Always($"SteamConnectionManager connection changed: {info.State}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamConnectionManager.cs", 56);
		if (info.State == ConnectionState.ProblemDetectedLocally)
		{
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ConnectionIssueDetected));
		}
		else
		{
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.ConnectionIssueResolved));
		}
		OnConnectionChange?.Invoke(Server, Connection, info);
	}

	public override void OnConnecting(ConnectionInfo info)
	{
		base.OnConnecting(info);
		ConnectionStatus = NetworkConnectionStatus.Connecting;
	}

	public override void OnConnected(ConnectionInfo info)
	{
		base.OnConnected(info);
		ConnectionStatus = NetworkConnectionStatus.Connected;
	}

	public override void OnDisconnected(ConnectionInfo info)
	{
		base.OnDisconnected(info);
		ConnectionStatus = NetworkConnectionStatus.NotConnected;
	}

	public override void OnMessage(nint data, int size, long messageNum, long recvTime, int channel)
	{
		base.OnMessage(data, size, messageNum, recvTime, channel);
		EnsureBufferCapacity(size);
		Marshal.Copy(data, _buffer, 0, size);
		Network.MessageManager.ReceivedMessage(Server, new ReadOnlyMemory<byte>(_buffer, 0, size));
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
