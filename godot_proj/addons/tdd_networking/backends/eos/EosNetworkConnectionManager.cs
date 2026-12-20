using System;
using System.Collections.Generic;
using Epic.OnlineServices;

public abstract class EosNetworkConnectionManager : NetworkConnectionManagerBase
{
	public struct CachedPacket
	{
		public string SenderId;

		public ReadOnlyMemory<byte> Data;

		public override string ToString()
		{
			return $"SenderId: {SenderId}, Data: {Data.Length}";
		}
	}

	private const int MaxCachedPackets = 512;

	private readonly List<CachedPacket> _cachedPackets = new List<CachedPacket>(16);

	private bool _loggedCacheFull;

	public int CachedPacketsCount => _cachedPackets.Count;

	public static long UnknownSenderPackets { get; private set; }

	public List<CachedPacket> CachedPackets => _cachedPackets;

	protected override bool SupportsConnectionReset => true;

	public override string GetLocalUserId()
	{
		return EosManager.LocalUserId;
	}

	public override bool IsInitialized()
	{
		return EosManager.IsLocalUserValid;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		_cachedPackets.Clear();
		EosP2PManager.Cleanup();
	}

	protected void OnPacketReceived(ProductUserId senderId, byte channel, ReadOnlyMemory<byte> data)
	{
		NetworkLobbyMember sender = Network.LobbyManager.GetMemberByEosId(senderId);
		if (sender == null)
		{
			UnknownSenderPackets++;
			if (_cachedPackets.Count >= 512)
			{
				if (!_loggedCacheFull)
				{
					_loggedCacheFull = true;
					Log.Always($"Dropping packets from unknown senders, cache is full: {senderId}", Log.LogLevel.Warning, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\EosNetworkConnectionManager.cs", 62);
				}
			}
			else
			{
				_cachedPackets.Add(new CachedPacket
				{
					SenderId = senderId.ToString(),
					Data = data.ToArray()
				});
			}
		}
		else
		{
			sender.ReceivedPackets++;
			Network.MessageManager.ReceivedMessage(sender, data);
		}
	}

	public override void Poll()
	{
		ApplyCachedPackets();
		EosP2PManager.Receive();
	}

	private void ApplyCachedPackets()
	{
		if (_cachedPackets.Count == 0)
		{
			_loggedCacheFull = false;
			return;
		}
		for (int i = 0; i < _cachedPackets.Count; i++)
		{
			CachedPacket packet = _cachedPackets[i];
			NetworkLobbyMember sender = Network.LobbyManager.GetMemberByEosId(packet.SenderId);
			if (!(sender == null))
			{
				_cachedPackets.RemoveAt(i);
				i--;
				sender.ReceivedPackets++;
				Network.MessageManager.ReceivedMessage(sender, packet.Data);
			}
		}
	}

	public override void Connect(NetworkLobbyMember member, Action<bool> onComplete = null)
	{
		if (!(member == null))
		{
			if (member.IsLocal)
			{
				onComplete?.Invoke(obj: false);
				return;
			}
			if (member.Status != NetworkConnectionStatus.NotConnected)
			{
				onComplete?.Invoke(obj: false);
				return;
			}
			member.Status = NetworkConnectionStatus.Connecting;
			Network.HandshakeHandler.RequestHandshake(member, base.ProcessHandshakeResponse);
			onComplete?.Invoke(obj: true);
		}
	}

	protected override void ResetTransportConnection(NetworkLobbyMember member)
	{
		EosP2PManager.CloseConnection(member.EosUserId);
	}

	public override void Disconnect(NetworkLobbyMember member, Action<bool> onComplete = null)
	{
		if (!(member == null))
		{
			if (member.IsLocal)
			{
				onComplete?.Invoke(obj: false);
				return;
			}
			EosP2PManager.CloseConnection(member.EosUserId);
			bool wasConnected = member.Status != NetworkConnectionStatus.NotConnected;
			member.Status = NetworkConnectionStatus.NotConnected;
			onComplete?.Invoke(wasConnected);
		}
	}

	protected override void InternalSendData(NetworkMessageSendParams sendParams)
	{
		if (sendParams.Receiver == null)
		{
			foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
			{
				if (member != null && (member.Status == NetworkConnectionStatus.Connected || sendParams.AllowSendToNotConnectedConnections) && !member.IsLocal)
				{
					EosP2PManager.SendPackage(member.EosUserId, sendParams.SendOption, sendParams.Data);
				}
			}
			return;
		}
		if ((sendParams.Receiver.Status == NetworkConnectionStatus.Connected || sendParams.AllowSendToNotConnectedConnections) && !sendParams.Receiver.IsLocal)
		{
			EosP2PManager.SendPackage(sendParams.Receiver.EosUserId, sendParams.SendOption, sendParams.Data);
		}
	}
}
