#define INCLUDE_LOGGING
using System.Collections.Generic;
using Godot;

public class NetworkConnectionHandshakeHandler
{
	public delegate void HandshakeRequestCallback(NetworkLobbyMember receiver, NetworkHandshakeResponseType status, HandshakeResponseNetworkMessage message);

	public delegate bool CustomHandshakeHandling(uint requestId, NetworkLobbyMember sender);

	public CustomHandshakeHandling CustomHandshakeHandlingCallback;

	private uint _lastRequestId;

	private double _passedHandshakeTimeoutTime;

	private readonly Dictionary<uint, NetworkConnectionHandshakeRequest> _handshakeRequests = new Dictionary<uint, NetworkConnectionHandshakeRequest>();

	private readonly List<NetworkConnectionHandshakeRequest> _timedOutRequests = new List<NetworkConnectionHandshakeRequest>();

	public bool IsWaitingForHandshake => _handshakeRequests.Count > 0;

	public void Cleanup()
	{
		_passedHandshakeTimeoutTime = 0.0;
		_handshakeRequests.Clear();
	}

	public void RequestHandshake(NetworkLobbyMember receiver, HandshakeRequestCallback onComplete)
	{
		NetworkConnectionHandshakeRequest request = CreateRequest(receiver, onComplete);
		HandshakeRequestNetworkMessage message = new HandshakeRequestNetworkMessage
		{
			RequestId = request.Id,
			VersionNumber = Network.VersionNumber,
			User = Game.Platform.GetUser()
		};
		Network.MessageManager.SendMessageToMember(message, NetworkMessageSendOption.Reliable, receiver);
	}

	public void AnswerHandshake(uint requestId, NetworkLobbyMember sender, NetworkHandshakeResponseType responseType)
	{
		if (Network.LobbyManager.LocalLobbyMember == null)
		{
			return;
		}
		sender.IsHandshakePending = false;
		if (responseType == NetworkHandshakeResponseType.Approved)
		{
			if (!HasValidIndex(sender))
			{
				sender.Index = Network.LobbyManager.CreateMemberIndex(sender);
			}
			if (sender.LastReceivedPacketTime != 0.0)
			{
				sender.LastReceivedPacketTime = Network.UpdateManager.NetworkTime;
			}
		}
		HandshakeResponseNetworkMessage responseMessage = new HandshakeResponseNetworkMessage
		{
			RequestId = requestId,
			ResponseType = responseType,
			SenderIndex = Network.LobbyManager.LocalLobbyMember.Index,
			AssignedIndex = sender.Index,
			NetworkTime = Network.UpdateManager.NetworkTime
		};
		responseMessage.Members.Clear();
		foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
		{
			if (!(member == null))
			{
				NetworkLobbyMemberData data = Network.LobbyManager.GetNetworkLobbyMemberData(member);
				responseMessage.Members.Add(data);
			}
		}
		Network.MessageManager.SendMessageToMember(responseMessage, NetworkMessageSendOption.Reliable, sender);
		if (responseType == NetworkHandshakeResponseType.Approved)
		{
			MemberJoinedNetworkMessage joinedMessage = new MemberJoinedNetworkMessage
			{
				MemberData = Network.LobbyManager.GetNetworkLobbyMemberData(sender)
			};
			Network.MessageManager.SendMessageToMember(joinedMessage);
		}
		else
		{
			sender.Status = NetworkConnectionStatus.NotConnected;
		}
	}

	private static bool HasValidIndex(NetworkLobbyMember member)
	{
		byte index = member.Index;
		if (index != 0 && index != byte.MaxValue)
		{
			return (object)Network.LobbyManager.GetMemberByIndex(index) == member;
		}
		return false;
	}

	public void ProcessHandshakeRequestNetworkMessage(HandshakeRequestNetworkMessage message, NetworkLobbyMember sender)
	{
		Log.Always($"Received handshake request {message.RequestId} from member index: {sender?.Index}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionHandshakeHandler.cs", 127);
		if (sender == null)
		{
			Log.Error("Received handshake request from unknown sender", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionHandshakeHandler.cs", 131);
			return;
		}
		sender.Status = NetworkConnectionStatus.Connected;
		sender.User = message.User;
		NetworkHandshakeResponseType responseType = NetworkHandshakeResponseType.Approved;
		if (message.VersionNumber != Network.VersionNumber)
		{
			responseType = NetworkHandshakeResponseType.RejectedInvalidVersion;
		}
		if (!Network.AcceptNewConnections)
		{
			responseType = NetworkHandshakeResponseType.RejectedJoinNotAllowed;
		}
		if (responseType == NetworkHandshakeResponseType.Approved && CustomHandshakeHandlingCallback != null)
		{
			sender.IsHandshakePending = true;
			if (CustomHandshakeHandlingCallback(message.RequestId, sender))
			{
				return;
			}
		}
		AnswerHandshake(message.RequestId, sender, responseType);
	}

	public void ProcessHandshakeResponseNetworkMessage(HandshakeResponseNetworkMessage message, NetworkLobbyMember sender)
	{
		NetworkConnectionHandshakeRequest request = GetRequest(message.RequestId);
		if (!request.IsValid())
		{
			return;
		}
		foreach (NetworkLobbyMemberData data in message.Members)
		{
			NetworkLobbyMember member = Network.LobbyManager.GetMemberByUserId(data.UserId);
			if (member != null)
			{
				member.Index = data.Index;
				member.User = data.User;
			}
		}
		Network.LobbyManager.UpdateMemberIndexes();
		message.Members.Clear();
		CompleteRequest(request.Id);
		request.InvokeOnComplete(request.Receiver, message.ResponseType, message);
	}

	private NetworkConnectionHandshakeRequest CreateRequest(NetworkLobbyMember receiver, HandshakeRequestCallback onComplete)
	{
		_lastRequestId++;
		NetworkConnectionHandshakeRequest request = new NetworkConnectionHandshakeRequest
		{
			Id = _lastRequestId,
			Receiver = receiver,
			Timestamp = Time.GetTicksMsec(),
			OnComplete = onComplete
		};
		_handshakeRequests.Add(request.Id, request);
		return request;
	}

	private NetworkConnectionHandshakeRequest GetRequest(uint requestId)
	{
		_handshakeRequests.TryGetValue(requestId, out var request);
		return request;
	}

	private void CompleteRequest(uint requestId)
	{
		_handshakeRequests.Remove(requestId);
	}

	public void CheckTimeout(double delta)
	{
		if (!Network.Config.CheckHandshakeTimeout || !IsWaitingForHandshake)
		{
			return;
		}
		_passedHandshakeTimeoutTime += delta;
		if (_passedHandshakeTimeoutTime < 3.0)
		{
			return;
		}
		_passedHandshakeTimeoutTime = 0.0;
		ulong time = Time.GetTicksMsec();
		foreach (KeyValuePair<uint, NetworkConnectionHandshakeRequest> handshakeRequest in _handshakeRequests)
		{
			NetworkConnectionHandshakeRequest request = handshakeRequest.Value;
			if (request.IsValid() && time - request.Timestamp >= Network.Config.HandshakeTimeout)
			{
				_timedOutRequests.Add(request);
			}
		}
		foreach (NetworkConnectionHandshakeRequest request2 in _timedOutRequests)
		{
			if (_handshakeRequests.Remove(request2.Id))
			{
				request2.InvokeOnComplete(request2.Receiver, NetworkHandshakeResponseType.Timeout, default(HandshakeResponseNetworkMessage));
			}
		}
		_timedOutRequests.Clear();
	}
}
