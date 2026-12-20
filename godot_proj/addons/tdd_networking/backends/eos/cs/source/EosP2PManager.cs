#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Godot;

public static class EosP2PManager
{
	public static Action<ProductUserId> OnConnectionAccepted;

	public static Action<ProductUserId, ConnectionClosedReason> OnConnectionClosed;

	public static Action<ProductUserId> OnConnectionInterrupted;

	public static Action<ProductUserId> OnConnectionEstablished;

	public static Action<ProductUserId, byte, SocketId, ReadOnlyMemory<byte>> OnPacketReceived;

	private static readonly byte[] ChunkBuffer = new byte[2048];

	private static readonly ArraySegment<byte> Buffer = new ArraySegment<byte>(new byte[8192]);

	private static SocketId _socketId;

	private static ProductUserId _sender;

	private static PlatformInterface _receivePlatform;

	private static P2PInterface _receiveP2PInterface;

	private static readonly Dictionary<string, int> ConnectionIds = new Dictionary<string, int>();

	private static int _nextConnectionId = 0;

	private static readonly HashSet<ProductUserId> OtherUsers = new HashSet<ProductUserId>();

	private static readonly EosChunkReassembler ChunkReassembler = new EosChunkReassembler();

	private static byte _packetCount;

	private static bool _isCheckingNatType;

	public static long SentMessages;

	public static long SentBytes;

	public static long ReceivedPackets;

	public static long ReceivedBytes;

	private static ulong _lastSendFailureLogMsec;

	private static int _sendFailures;

	public static bool IsInitialized { get; private set; }

	public static void Initialize()
	{
		if (!IsInitialized)
		{
			IsInitialized = true;
			_socketId = new SocketId
			{
				SocketName = EosManager.Config.SocketName
			};
			SetRelayServerControl(EosManager.Config.ForceRelay);
			SetupEvents();
		}
	}

	private static void SetupEvents()
	{
		AddNotifyPeerConnectionRequestOptions connectionRequestOptions = new AddNotifyPeerConnectionRequestOptions
		{
			LocalUserId = EosManager.LocalUser,
			SocketId = _socketId
		};
		EosManager.Platform.GetP2PInterface().AddNotifyPeerConnectionRequest(ref connectionRequestOptions, null, delegate(ref OnIncomingConnectionRequestInfo data)
		{
			OtherUsers.Add(data.RemoteUserId);
			AcceptConnection(data.RemoteUserId);
		});
		AddNotifyPeerConnectionClosedOptions connectionClosedOptions = new AddNotifyPeerConnectionClosedOptions
		{
			LocalUserId = EosManager.LocalUser,
			SocketId = _socketId
		};
		EosManager.Platform.GetP2PInterface().AddNotifyPeerConnectionClosed(ref connectionClosedOptions, null, delegate(ref OnRemoteConnectionClosedInfo data)
		{
			Log.Always($"Connection closed - User: {data.RemoteUserId} - Reason: {data.Reason}", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosP2PManager.cs", 102);
			OnConnectionClosed?.Invoke(data.RemoteUserId, data.Reason);
		});
		AddNotifyPeerConnectionEstablishedOptions establishedOptions = new AddNotifyPeerConnectionEstablishedOptions
		{
			LocalUserId = EosManager.LocalUser,
			SocketId = _socketId
		};
		EosManager.Platform.GetP2PInterface().AddNotifyPeerConnectionEstablished(ref establishedOptions, null, delegate(ref OnPeerConnectionEstablishedInfo data)
		{
			Log.Always($"Connection established - User: {data.RemoteUserId} - {data.ConnectionType}, {data.NetworkType}", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosP2PManager.cs", 117);
			OnConnectionEstablished?.Invoke(data.RemoteUserId);
		});
		AddNotifyPeerConnectionInterruptedOptions interruptedOptions = new AddNotifyPeerConnectionInterruptedOptions
		{
			LocalUserId = EosManager.LocalUser,
			SocketId = _socketId
		};
		EosManager.Platform.GetP2PInterface().AddNotifyPeerConnectionInterrupted(ref interruptedOptions, null, delegate(ref OnPeerConnectionInterruptedInfo data)
		{
			Log.Always($"Connection interrupted - User: {data.RemoteUserId}", Log.LogLevel.Warning, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosP2PManager.cs", 131);
			OnConnectionInterrupted?.Invoke(data.RemoteUserId);
		});
	}

	private static void AcceptConnection(ProductUserId remoteUser)
	{
		if (IsInitialized)
		{
			AcceptConnectionOptions acceptOpts = new AcceptConnectionOptions
			{
				LocalUserId = EosManager.LocalUser,
				RemoteUserId = remoteUser,
				SocketId = _socketId
			};
			EosManager.Platform.GetP2PInterface().AcceptConnection(ref acceptOpts);
			Log.Always($"Connection accepted - User: {remoteUser}", Log.LogLevel.Info, "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosP2PManager.cs", 152);
			OnConnectionAccepted?.Invoke(remoteUser);
		}
	}

	public static void ClearPacketQueue(ProductUserId remoteUser)
	{
		if (IsInitialized && !(remoteUser == null))
		{
			ClearPacketQueueOptions clearOpts = new ClearPacketQueueOptions
			{
				LocalUserId = EosManager.LocalUser,
				RemoteUserId = remoteUser,
				SocketId = _socketId
			};
			EosManager.Platform.GetP2PInterface().ClearPacketQueue(ref clearOpts);
		}
	}

	public static void CloseConnection(ProductUserId remoteUser)
	{
		if (IsInitialized && !(remoteUser == null))
		{
			ClearPacketQueueOptions clearOpts = new ClearPacketQueueOptions
			{
				LocalUserId = EosManager.LocalUser,
				RemoteUserId = remoteUser,
				SocketId = _socketId
			};
			EosManager.Platform.GetP2PInterface().ClearPacketQueue(ref clearOpts);
			CloseConnectionOptions closeOpts = new CloseConnectionOptions
			{
				LocalUserId = EosManager.LocalUser,
				RemoteUserId = remoteUser,
				SocketId = _socketId
			};
			EosManager.Platform.GetP2PInterface().CloseConnection(ref closeOpts);
			OtherUsers.Remove(remoteUser);
			ConnectionIds.Remove(remoteUser.ToString());
		}
	}

	public static void Cleanup()
	{
		_packetCount = 0;
		ChunkReassembler.Clear();
		foreach (ProductUserId user in OtherUsers)
		{
			ClearPacketQueueOptions clearOpts = new ClearPacketQueueOptions
			{
				LocalUserId = EosManager.LocalUser,
				RemoteUserId = user,
				SocketId = _socketId
			};
			EosManager.Platform.GetP2PInterface().ClearPacketQueue(ref clearOpts);
		}
		OtherUsers.Clear();
	}

	public static void Receive()
	{
		if (IsInitialized && EosManager.IsLoggedIn)
		{
			ReceivePacket();
		}
	}

	public static bool SendPackage(ProductUserId target, NetworkMessageSendOption reliability, ReadOnlyMemory<byte> payload)
	{
		SentMessages++;
		SentBytes += payload.Length;
		if (payload.Length == 0 || payload.Length >= 255000)
		{
			Log.Error($"Invalid payload size:\n{payload.Length}", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosP2PManager.cs", 242);
			return false;
		}
		if (!MemoryMarshal.TryGetArray(payload, out var segment))
		{
			Log.Error("Failed to get array segment from memory", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosP2PManager.cs", 248);
			return false;
		}
		PacketReliability reliabilityCs = reliability switch
		{
			NetworkMessageSendOption.Reliable => PacketReliability.ReliableOrdered, 
			NetworkMessageSendOption.Unreliable => PacketReliability.UnreliableUnordered, 
			_ => PacketReliability.ReliableOrdered, 
		};
		if (payload.Length <= 1000)
		{
			SendPacketOptions opts = new SendPacketOptions
			{
				LocalUserId = EosManager.LocalUser,
				RemoteUserId = target,
				SocketId = _socketId,
				Channel = 0,
				Data = segment,
				Reliability = reliabilityCs,
				AllowDelayedDelivery = true
			};
			Result result = EosManager.Platform.GetP2PInterface().SendPacket(ref opts);
			if (result != Result.Success)
			{
				LogSendFailure($"single package: {result}");
			}
			return result == Result.Success;
		}
		IncrementPacketCount();
		byte count = 0;
		byte chunkCount = (byte)GetChunkCount(payload.Length, 1000);
		int offset = 0;
		while (offset < payload.Length)
		{
			int size = Math.Min(1000, payload.Length - offset);
			ChunkBuffer[0] = _packetCount;
			ChunkBuffer[1] = count;
			ChunkBuffer[2] = chunkCount;
			payload.Slice(offset, size).Span.CopyTo(ChunkBuffer.AsSpan(3));
			SendPacketOptions opts2 = new SendPacketOptions
			{
				LocalUserId = EosManager.LocalUser,
				RemoteUserId = target,
				SocketId = _socketId,
				Channel = 1,
				Data = new ArraySegment<byte>(ChunkBuffer, 0, size + 3),
				Reliability = PacketReliability.ReliableOrdered,
				AllowDelayedDelivery = true
			};
			Result result2 = EosManager.Platform.GetP2PInterface().SendPacket(ref opts2);
			if (result2 != Result.Success)
			{
				LogSendFailure($"chunk {count} of {chunkCount}: {result2}");
				return false;
			}
			offset += size;
			count++;
		}
		return true;
	}

	private static void LogSendFailure(string what)
	{
		_sendFailures++;
		ulong now = Time.GetTicksMsec();
		if (now - _lastSendFailureLogMsec >= 1000)
		{
			Log.Error($"Failed to send {_sendFailures} package(s) in the last second, last {what}, outgoing queue {GetOutgoingQueueBytes() / 1024} KB", "[color=brown]EOS[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\eos\\cs\\source\\EosP2PManager.cs", 337);
			_sendFailures = 0;
			_lastSendFailureLogMsec = now;
		}
	}

	public static ulong GetOutgoingQueueBytes()
	{
		if (!IsInitialized || EosManager.Platform == null)
		{
			return 0uL;
		}
		GetPacketQueueInfoOptions options = default(GetPacketQueueInfoOptions);
		if (EosManager.Platform.GetP2PInterface().GetPacketQueueInfo(ref options, out var info) != Result.Success)
		{
			return 0uL;
		}
		return info.OutgoingPacketQueueCurrentSizeBytes;
	}

	private static int GetChunkCount(int payloadLength, int chunkSize)
	{
		if (payloadLength <= 0)
		{
			return 0;
		}
		return (payloadLength + chunkSize - 1) / chunkSize;
	}

	private static void IncrementPacketCount()
	{
		if (_packetCount == byte.MaxValue)
		{
			_packetCount = 0;
		}
		else
		{
			_packetCount++;
		}
	}

	private static void ReceivePacket()
	{
		ReceivePacketOptions recvOpts = new ReceivePacketOptions
		{
			LocalUserId = EosManager.LocalUser,
			MaxDataSizeBytes = 1024u
		};
		SocketId socketId = _socketId;
		PlatformInterface platform = EosManager.Platform;
		if ((object)platform != _receivePlatform)
		{
			_receiveP2PInterface = platform.GetP2PInterface();
			_receivePlatform = platform;
		}
		P2PInterface p2pInterface = _receiveP2PInterface;
		byte outChannel;
		uint written;
		while (p2pInterface.ReceivePacket(ref recvOpts, ref _sender, ref socketId, out outChannel, Buffer, out written) == Result.Success)
		{
			ReceivedPackets++;
			ReceivedBytes += written;
			switch (outChannel)
			{
			case 0:
				OnPacketReceived?.Invoke(_sender, outChannel, socketId, Buffer.AsMemory(0, (int)written));
				break;
			case 1:
			{
				int connectionId = GetConnectionId(_sender);
				if (ChunkReassembler.TryAddChunk(connectionId, Buffer.AsSpan(0, (int)written), out var msg))
				{
					using (msg)
					{
						OnPacketReceived?.Invoke(_sender, outChannel, socketId, msg.Data);
					}
				}
				break;
			}
			}
		}
	}

	public static void SetRelayServerControl(bool forceRelay)
	{
		if (EosManager.IsInitialized && EosManager.IsLoggedIn)
		{
			SetRelayControlOptions relayOptions = new SetRelayControlOptions
			{
				RelayControl = ((!forceRelay) ? RelayControl.AllowRelays : RelayControl.ForceRelays)
			};
			EosManager.Platform.GetP2PInterface().SetRelayControl(ref relayOptions);
		}
	}

	public static RelayControl GetRelayServerControl()
	{
		if (!EosManager.IsInitialized || !EosManager.IsLoggedIn)
		{
			return RelayControl.NoRelays;
		}
		GetRelayControlOptions relayOptions = default(GetRelayControlOptions);
		EosManager.Platform.GetP2PInterface().GetRelayControl(ref relayOptions, out var relayControl);
		return relayControl;
	}

	public static void GetNatType(Action<NATType> onComplete)
	{
		if (!IsInitialized || _isCheckingNatType)
		{
			onComplete?.Invoke(NATType.Unknown);
			return;
		}
		_isCheckingNatType = true;
		QueryNATTypeOptions options = default(QueryNATTypeOptions);
		EosManager.Platform.GetP2PInterface().QueryNATType(ref options, null, delegate(ref OnQueryNATTypeCompleteInfo data)
		{
			_isCheckingNatType = false;
			onComplete?.Invoke(data.NATType);
		});
	}

	private static int GetConnectionId(ProductUserId userId)
	{
		string key = userId.ToString();
		if (!ConnectionIds.TryGetValue(key, out var id))
		{
			id = _nextConnectionId++;
			ConnectionIds[key] = id;
		}
		return id;
	}
}
