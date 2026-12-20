using System;

public class NetworkMessageManager
{
	public Action<byte, ByteBufferReader> OnMessageReceived;

	private readonly ByteBufferWriter _writer = new ByteBufferWriter(10240);

	private readonly ByteBufferReader _reader = new ByteBufferReader(10240);

	private NetworkLobbyMember _lastDroppedNotConnectedSender;

	public void SendMessageToMemberIndex<T>(T message, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, byte memberIndex = byte.MaxValue) where T : struct, INetworkMessage
	{
		if (CanSendMessage())
		{
			if (memberIndex == byte.MaxValue)
			{
				SendMessageToMember(message, sendOption);
				return;
			}
			NetworkLobbyMember member = Network.LobbyManager.GetMemberByIndex(memberIndex);
			SendMessageToMember(message, sendOption, member);
		}
	}

	public void SendMessageToMember<T>(T message, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, NetworkLobbyMember receiver = null) where T : struct, INetworkMessage
	{
		if (CanSendMessage())
		{
			_writer.SeekZero();
			NetworkMessageId messageId = message.GetMessageId();
			NetworkMessageHeader header = new NetworkMessageHeader
			{
				MessageId = messageId,
				ReceiverIndex = GetMessageReceiverIndex(receiver),
				SenderIndex = Network.LobbyManager.LocalLobbyMember.Index,
				SendOption = sendOption
			};
			header.Serialize(_writer);
			message.Serialize(_writer);
			ReadOnlyMemory<byte> data = _writer.Buffer.ToMemory();
			if (!Network.LobbyManager.IsLobbyOwner && !message.SendDirectlyToClient())
			{
				receiver = Network.LobbyManager.LobbyOwner;
			}
			Network.ConnectionManager.SendData(new NetworkMessageSendParams
			{
				Data = data,
				SendOption = sendOption,
				Receiver = receiver,
				AllowSendToNotConnectedConnections = message.AllowSendToNotConnectedConnections()
			});
			TrackOutgoingMessage(message, header, data.Length);
		}
	}

	public void ReceivedMessage(NetworkLobbyMember sender, ReadOnlyMemory<byte> data)
	{
		if (sender == null)
		{
			return;
		}
		sender.LastReceivedPacketTime = Network.UpdateManager.NetworkTime;
		_reader.CopyFrom(data);
		NetworkMessageHeader header = default(NetworkMessageHeader);
		header.Deserialize(_reader);
		if (Network.LobbyManager.IsLobbyOwner)
		{
			if (IsServerOnlyMessage(header.MessageId))
			{
				return;
			}
			if (sender.Status == NetworkConnectionStatus.NotConnected && !IsAllowedWithoutHandshake(header.MessageId))
			{
				if ((object)_lastDroppedNotConnectedSender != sender)
				{
					_lastDroppedNotConnectedSender = sender;
				}
				return;
			}
			if (header.ReceiverIndex == byte.MaxValue)
			{
				foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
				{
					if (!member.IsLocal && member.Status == NetworkConnectionStatus.Connected && !object.Equals(member, sender))
					{
						Network.ConnectionManager.SendData(new NetworkMessageSendParams
						{
							Data = data,
							SendOption = header.SendOption,
							Receiver = member
						});
					}
				}
			}
			else if (header.ReceiverIndex != Network.LobbyManager.LocalLobbyMember.Index && header.ReceiverIndex != 0)
			{
				NetworkLobbyMember receiver = Network.LobbyManager.GetMemberByIndex(header.ReceiverIndex);
				Network.ConnectionManager.SendData(new NetworkMessageSendParams
				{
					Data = data,
					SendOption = header.SendOption,
					Receiver = receiver
				});
				return;
			}
		}
		else if (header.SenderIndex != byte.MaxValue)
		{
			sender = Network.LobbyManager.GetMemberByIndex(header.SenderIndex);
		}
		_ = sender == null;
		NetworkMessageId id = header.MessageId;
		switch (id)
		{
		case NetworkMessageId.FullFrame:
		case NetworkMessageId.ReliableFrame:
		case NetworkMessageId.UnreliableFrame:
		{
			FrameNetworkMessage frameMessage = new FrameNetworkMessage
			{
				MessageId = id
			};
			frameMessage.Deserialize(_reader);
			Network.UpdateManager.ProcessNetworkFrameMessage(frameMessage, sender);
			TrackIncomingMessage(frameMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.FullFrameCompressed:
		case NetworkMessageId.ReliableFrameCompressed:
		case NetworkMessageId.UnreliableFrameCompressed:
		{
			FrameCompressedNetworkMessage frameCompressedMessage = new FrameCompressedNetworkMessage
			{
				MessageId = id
			};
			frameCompressedMessage.Deserialize(_reader);
			Network.UpdateManager.ProcessNetworkFrameMessage(frameCompressedMessage, sender);
			TrackIncomingMessage(frameCompressedMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.HandshakeRequest:
		{
			HandshakeRequestNetworkMessage handshakeRequestMessage = default(HandshakeRequestNetworkMessage);
			handshakeRequestMessage.Deserialize(_reader);
			Network.HandshakeHandler.ProcessHandshakeRequestNetworkMessage(handshakeRequestMessage, sender);
			TrackIncomingMessage(handshakeRequestMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.HandshakeResponse:
		{
			HandshakeResponseNetworkMessage handshakeResponseMessage = default(HandshakeResponseNetworkMessage);
			handshakeResponseMessage.Deserialize(_reader);
			Network.HandshakeHandler.ProcessHandshakeResponseNetworkMessage(handshakeResponseMessage, sender);
			TrackIncomingMessage(handshakeResponseMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.Ping:
		{
			PingNetworkMessage pingMessage = default(PingNetworkMessage);
			pingMessage.Deserialize(_reader);
			Network.ConnectionManager.ProcessPingMessage(pingMessage, sender);
			TrackIncomingMessage(pingMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.MemberJoined:
		{
			MemberJoinedNetworkMessage memberJoinedMessage = default(MemberJoinedNetworkMessage);
			memberJoinedMessage.Deserialize(_reader);
			Network.LobbyManager.ProcessMemberJoinedMessage(memberJoinedMessage);
			TrackIncomingMessage(memberJoinedMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.KickMember:
		{
			KickMemberNetworkMessage kickMemberMessage = default(KickMemberNetworkMessage);
			kickMemberMessage.Deserialize(_reader);
			Network.LobbyManager.ProcessKickMemberMessage(kickMemberMessage);
			TrackIncomingMessage(kickMemberMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.ChangeAuthority:
		{
			ChangeAuthorityNetworkMessage changeAuthorityMessage = default(ChangeAuthorityNetworkMessage);
			changeAuthorityMessage.Deserialize(_reader);
			Network.ComponentManager.ProcessChangeAuthorityMessage(changeAuthorityMessage, sender);
			TrackIncomingMessage(changeAuthorityMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.ChangeAuthorityResponse:
		{
			ChangeAuthorityResponseNetworkMessage changeAuthorityResponseMessage = default(ChangeAuthorityResponseNetworkMessage);
			changeAuthorityResponseMessage.Deserialize(_reader);
			Network.ComponentManager.ProcessChangeAuthorityResponseMessage(changeAuthorityResponseMessage, sender);
			TrackIncomingMessage(changeAuthorityResponseMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.RequestFullFrame:
		{
			RequestFullFrameNetworkMessage requestFullFrameMessage = default(RequestFullFrameNetworkMessage);
			requestFullFrameMessage.Deserialize(_reader);
			Network.UpdateManager.ProcessFullFrameRequestMessage(requestFullFrameMessage, sender);
			TrackIncomingMessage(requestFullFrameMessage, header, data.Length);
			break;
		}
		case NetworkMessageId.VoiceData:
		{
			VoiceDataNetworkMessage voiceDataMessage = default(VoiceDataNetworkMessage);
			voiceDataMessage.Deserialize(_reader);
			Network.VoiceManager.ProcessVoiceDataMessage(voiceDataMessage);
			TrackIncomingMessage(voiceDataMessage, header, data.Length);
			break;
		}
		default:
			OnMessageReceived?.Invoke((byte)id, _reader);
			break;
		case NetworkMessageId.Invalid:
			break;
		}
	}

	public static bool CanSendMessage()
	{
		if (!Network.IsReady || Network.IsShuttingDown || Network.LobbyManager == null || Network.LobbyManager.LocalLobbyMember == null)
		{
			return false;
		}
		return true;
	}

	private static bool IsServerOnlyMessage(NetworkMessageId messageId)
	{
		if (messageId != NetworkMessageId.HandshakeResponse && messageId != NetworkMessageId.MemberJoined)
		{
			return messageId == NetworkMessageId.KickMember;
		}
		return true;
	}

	private static bool IsAllowedWithoutHandshake(NetworkMessageId messageId)
	{
		if (messageId != NetworkMessageId.HandshakeRequest)
		{
			return messageId == NetworkMessageId.Ping;
		}
		return true;
	}

	private static byte GetMessageReceiverIndex(NetworkLobbyMember receiver)
	{
		if (receiver != null)
		{
			return receiver.Index;
		}
		return byte.MaxValue;
	}

	private static void TrackOutgoingMessage<T>(T message, NetworkMessageHeader header, int dataSize) where T : struct, INetworkMessage
	{
	}

	private static void TrackIncomingMessage<T>(T message, NetworkMessageHeader header, int dataSize) where T : struct, INetworkMessage
	{
	}
}
