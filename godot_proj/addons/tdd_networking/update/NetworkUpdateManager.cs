#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Godot;

public class NetworkUpdateManager
{
	public static Action<bool> OnNetworkFrameBegin;

	private const uint MaxDecompressedFrameSize = 33554432u;

	public static Func<bool> CanRequestMissingSpawns;

	private const ulong MissingSpawnGraceMs = 5000uL;

	private const ulong MissingSpawnForgetMs = 3000uL;

	private const ulong MissingSpawnRequestIntervalMs = 20000uL;

	private readonly Dictionary<uint, (ulong FirstMs, ulong LastMs)> _unknownIds = new Dictionary<uint, (ulong, ulong)>();

	private readonly Dictionary<byte, ulong> _missingSpawnRequestMs = new Dictionary<byte, ulong>();

	private byte _currentFrameSender;

	private uint _networkFrameCount;

	private readonly int _targetFrames;

	private int _passedFrames;

	private double _networkDelta;

	private readonly ByteBufferWriter _writer = new ByteBufferWriter(10240);

	private readonly ByteBufferReader _reader = new ByteBufferReader(0);

	private readonly List<NetworkVarBase> _tempVars = new List<NetworkVarBase>(128);

	private readonly Dictionary<byte, NetworkFrameJitterBuffer> _reliableJitterBuffers = new Dictionary<byte, NetworkFrameJitterBuffer>();

	private readonly Dictionary<byte, NetworkFrameJitterBuffer> _unreliableJitterBuffers = new Dictionary<byte, NetworkFrameJitterBuffer>();

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public double NetworkTime { get; private set; }

	public bool HasReceivedFullState { get; set; }

	public ushort SessionId { get; private set; }

	public bool IsCreatingFrame { get; private set; }

	public bool IsApplyingFrame { get; private set; }

	public int TicksPerUpdate => _targetFrames;

	public double UpdatesPerSecond => (double)Engine.GetPhysicsTicksPerSecond() / (double)_targetFrames;

	public NetworkUpdateManager(int updatesPerSecond = 30)
	{
		_targetFrames = Engine.GetPhysicsTicksPerSecond() / updatesPerSecond;
		if (_targetFrames < 1)
		{
			_targetFrames = 1;
		}
	}

	public void Cleanup()
	{
		_networkFrameCount = 0u;
		NetworkTime = 0.0;
		HasReceivedFullState = false;
		SessionId = 0;
		_unknownIds.Clear();
		_missingSpawnRequestMs.Clear();
		_tempVars.Clear();
		_passedFrames = 0;
		_networkDelta = 0.0;
		IsCreatingFrame = false;
		IsApplyingFrame = false;
		_writer.SeekZero();
		_reader.SeekZero();
		foreach (KeyValuePair<byte, NetworkFrameJitterBuffer> reliableJitterBuffer2 in _reliableJitterBuffers)
		{
			reliableJitterBuffer2.Value.Clear();
		}
		_reliableJitterBuffers.Clear();
		foreach (KeyValuePair<byte, NetworkFrameJitterBuffer> unreliableJitterBuffer2 in _unreliableJitterBuffers)
		{
			unreliableJitterBuffer2.Value.Clear();
		}
		_unreliableJitterBuffers.Clear();
	}

	public void NetworkUpdate(double delta)
	{
		if (Network.ConnectionManager.IsReady)
		{
			Network.VoiceManager.NetworkUpdate(delta);
			NetworkTime += delta;
			_passedFrames++;
			_networkDelta += delta;
			if (_passedFrames >= _targetFrames)
			{
				Network.ConnectionManager.PingAllPlayer(_networkDelta);
				Network.ConnectionManager.CheckTimeouts(_networkDelta);
				UpdateNetworkFrames();
				Network.CacheManager.ApplyData();
			}
		}
	}

	private void UpdateNetworkFrames()
	{
		Network.ComponentManager.SortNetworkComponents();
		IsCreatingFrame = true;
		CreateAndSendNetworkFrame(NetworkFrameUpdateParams.DefaultReliable);
		CreateAndSendNetworkFrame(NetworkFrameUpdateParams.DefaultUnreliable);
		IsCreatingFrame = false;
		IsApplyingFrame = true;
		foreach (KeyValuePair<byte, NetworkFrameJitterBuffer> reliableJitterBuffer in _reliableJitterBuffers)
		{
			reliableJitterBuffer.Value.ApplyFrames();
		}
		foreach (KeyValuePair<byte, NetworkFrameJitterBuffer> unreliableJitterBuffer in _unreliableJitterBuffers)
		{
			unreliableJitterBuffer.Value.ApplyFrames();
		}
		Network.ComponentManager.UpdateReparentingQueue();
		Network.ComponentManager.ResolvePendingNodeReferences();
		IsApplyingFrame = false;
		_networkDelta = 0.0;
		_passedFrames = 0;
	}

	public void CreateAndSendNetworkFrame(NetworkFrameUpdateParams updateParams)
	{
		if (!(Network.LobbyManager.LocalLobbyMember == null))
		{
			_writer.SeekZero();
			NetworkFrameData frameData = new NetworkFrameData
			{
				IsFullFrame = updateParams.SendFullState,
				SendOption = updateParams.SendOption,
				Receiver = updateParams.TargetPlayer
			};
			OnNetworkFrameBegin?.Invoke(frameData.IsFullFrame);
			WriteSpawnData(ref frameData);
			WriteNetworkVars(ref frameData);
			WriteNetworkEvents(ref frameData);
			if (frameData.HasData())
			{
				SendMessage(frameData);
			}
		}
	}

	private void WriteSpawnData(ref NetworkFrameData frameData)
	{
		List<NetworkSpawnData> spawns = ((!frameData.IsFullFrame) ? Network.ComponentManager.GetSpawnData() : (Network.LobbyManager.IsLobbyOwner ? Network.ComponentManager.GetFullSpawnData() : Network.ComponentManager.GetFullSpawnData(Network.LobbyManager.LocalLobbyMember.Index)));
		int spawnsCount = spawns.Count;
		ByteBufferSizeMarker sizeMarker = ByteBufferSizeMarker.Create(_writer);
		_writer.WritePackedUInt32((uint)spawnsCount);
		for (int i = 0; i < spawnsCount; i++)
		{
			spawns[i].Serialize(_writer);
		}
		frameData.SpawnsCount = spawnsCount;
		frameData.SpawnsDataSize = sizeMarker.GetSize();
		if (!frameData.IsFullFrame)
		{
			Network.ComponentManager.ClearSpawnData();
		}
		if (spawnsCount > 0)
		{
			frameData.SendOption = NetworkMessageSendOption.Reliable;
		}
	}

	private void WriteNetworkVars(ref NetworkFrameData frameData)
	{
		List<NetworkComponent> networkComponents = Network.ComponentManager.GetNetworkComponents();
		int componentsCount = networkComponents.Count;
		NetworkId invalidNetworkId = NetworkId.Invalid;
		bool isFullFrame = frameData.IsFullFrame;
		NetworkMessageSendOption sendOption = frameData.SendOption;
		byte localMemberIndex = Network.LobbyManager.LocalLobbyMember.Index;
		for (int i = 0; i < componentsCount; i++)
		{
			NetworkComponent networkComponent = networkComponents[i];
			if (!networkComponent.IsValid() || networkComponent.NetworkId.Id == invalidNetworkId.Id || !networkComponent.HasAuthority(localMemberIndex))
			{
				continue;
			}
			networkComponent.OnBeforeSerialize();
			if (!isFullFrame)
			{
				if (!networkComponent.HasDirtyVars(sendOption))
				{
					continue;
				}
				networkComponent.ClearHasDirtyVars(sendOption);
			}
			List<NetworkVarBase> vars = networkComponent.Vars;
			int varsCount = networkComponent.VarsCount;
			for (int j = 0; j < varsCount; j++)
			{
				NetworkVarBase v = vars[j];
				if (!v.HasDefaultValue && (isFullFrame || (v.IsDirty && v.SendOption == sendOption)))
				{
					_tempVars.Add(v);
				}
			}
		}
		int changedVarsCount = _tempVars.Count;
		ByteBufferSizeMarker sizeMarker = ByteBufferSizeMarker.Create(_writer);
		_writer.WritePackedUInt32((uint)changedVarsCount);
		for (int k = 0; k < changedVarsCount; k++)
		{
			NetworkVarBase sourceVar = _tempVars[k];
			_writer.Write(sourceVar.NetworkId);
			_writer.Write(sourceVar.Index);
			uint position = _writer.Position;
			_writer.Write((ushort)0);
			sourceVar.Serialize(_writer);
			ushort size = (ushort)(_writer.Position - position - 2);
			_writer.Buffer.Buffer[position] = (byte)(size & 0xFF);
			_writer.Buffer.Buffer[position + 1] = (byte)((size >> 8) & 0xFF);
			if (!isFullFrame)
			{
				sourceVar.ClearDirty();
			}
		}
		frameData.VarsCount = changedVarsCount;
		frameData.VarsDataSize = sizeMarker.GetSize();
		_tempVars.Clear();
	}

	private void WriteNetworkEvents(ref NetworkFrameData frameData)
	{
		if (!frameData.IsFullFrame)
		{
			bool num = frameData.SendOption == NetworkMessageSendOption.Reliable;
			(ByteBufferWriter, uint) scheduledEvents = (num ? Network.EventManager.GetScheduledReliableEvents() : Network.EventManager.GetScheduledUnreliableEvents());
			uint eventsCount = scheduledEvents.Item2;
			ByteBufferSizeMarker sizeMarker = ByteBufferSizeMarker.Create(_writer);
			_writer.WritePackedUInt32(eventsCount);
			_writer.Write(scheduledEvents.Item1.Buffer.ToSpan());
			frameData.EventsCount = (int)eventsCount;
			frameData.EventsDataSize = sizeMarker.GetSize();
			if (num)
			{
				Network.EventManager.ClearScheduledReliableEvents();
			}
			else
			{
				Network.EventManager.ClearScheduledUnreliableEvents();
			}
		}
		else
		{
			ByteBufferSizeMarker sizeMarker2 = ByteBufferSizeMarker.Create(_writer);
			_writer.WritePackedUInt32(0u);
			frameData.EventsDataSize = sizeMarker2.GetSize();
		}
	}

	private void SendMessage(NetworkFrameData frameData)
	{
		if (Network.MessageManager != null)
		{
			if (!frameData.IsFullFrame)
			{
				_networkFrameCount++;
			}
			frameData.FrameCount = _networkFrameCount;
			if (NetworkDataCompressor.ShouldCompress((int)_writer.Position))
			{
				byte[] compressedBuffer = NetworkDataCompressor.CompressLz4(_writer.Buffer.ToSpan(), out var compressedSize);
				frameData.DataSize = (ushort)compressedSize;
				FrameCompressedNetworkMessage frameNetworkMessage = new FrameCompressedNetworkMessage
				{
					MessageId = frameData.GetCompressedMessageId(),
					FrameCount = frameData.FrameCount,
					SessionId = SessionId,
					OriginalDataSize = _writer.Position,
					Data = new ReadOnlyMemory<byte>(compressedBuffer, 0, compressedSize)
				};
				Network.MessageManager.SendMessageToMemberIndex(frameNetworkMessage, frameData.SendOption, frameData.Receiver);
				NetworkDataCompressor.ReturnBuffer(compressedBuffer);
			}
			else
			{
				frameData.DataSize = (int)_writer.Position;
				FrameNetworkMessage frameNetworkMessage2 = new FrameNetworkMessage
				{
					MessageId = frameData.GetMessageId(),
					FrameCount = frameData.FrameCount,
					SessionId = SessionId,
					Data = _writer.Buffer.ToMemory()
				};
				Network.MessageManager.SendMessageToMemberIndex(frameNetworkMessage2, frameData.SendOption, frameData.Receiver);
			}
		}
	}

	private void NoteUnknownNetworkId(NetworkId networkId)
	{
		if (CanRequestMissingSpawns == null)
		{
			return;
		}
		ulong now = Time.GetTicksMsec();
		if (Network.ComponentManager.GetBlockedNetworkIds().ContainsKey(networkId.Id))
		{
			return;
		}
		if (_unknownIds.Count > 1024)
		{
			_unknownIds.Clear();
		}
		if (!_unknownIds.TryGetValue(networkId.Id, out (ulong, ulong) entry) || now - entry.Item2 > 3000)
		{
			_unknownIds[networkId.Id] = (now, now);
			return;
		}
		_unknownIds[networkId.Id] = (entry.Item1, now);
		if (now - entry.Item1 < 5000)
		{
			return;
		}
		byte target = (Network.LobbyManager.IsLobbyOwner ? _currentFrameSender : GetLobbyOwnerIndex());
		if (target != byte.MaxValue && (!_missingSpawnRequestMs.TryGetValue(target, out var lastRequest) || now - lastRequest >= 20000) && CanRequestMissingSpawns())
		{
			NetworkLobbyMember member = Network.LobbyManager.GetMemberByIndex(target);
			if (!(member == null) && !member.IsLocal && member.Status == NetworkConnectionStatus.Connected)
			{
				_missingSpawnRequestMs[target] = now;
				_unknownIds.Remove(networkId.Id);
				Log.Always($"Missing spawn: data for unknown {networkId} (sent by member {_currentFrameSender}) for {(double)(now - entry.Item1) / 1000.0:F1} s, requesting a full frame from member {target} ({member.User.Platform})", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\update\\NetworkUpdateManager.cs", 590);
				Network.MessageManager.SendMessageToMember(new RequestFullFrameNetworkMessage
				{
					SenderIndex = Network.LobbyManager.LocalLobbyMember.Index
				}, NetworkMessageSendOption.Reliable, member);
			}
		}
	}

	private static byte GetLobbyOwnerIndex()
	{
		foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
		{
			if (member != null && member.IsServer)
			{
				return member.Index;
			}
		}
		return byte.MaxValue;
	}

	public void ProcessFullFrameRequestMessage(RequestFullFrameNetworkMessage message, NetworkLobbyMember sender)
	{
		NetworkFrameUpdateParams updateParams = new NetworkFrameUpdateParams
		{
			SendOption = NetworkMessageSendOption.Reliable,
			TargetPlayer = message.SenderIndex,
			SendFullState = true
		};
		CreateAndSendNetworkFrame(updateParams);
		if (Network.LobbyManager.IsLobbyOwner)
		{
			Network.SceneComponentManager.SendDestroyedComponentIdsEvents();
		}
	}

	public void ProcessNetworkFrameMessage(FrameCompressedNetworkMessage message, NetworkLobbyMember sender)
	{
		if (!CanProcessMessage(message.MessageId, sender))
		{
			return;
		}
		if (message.OriginalDataSize == 0 || message.OriginalDataSize > 33554432)
		{
			Log.Error($"Dropping compressed frame with invalid original size: {message.OriginalDataSize}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\update\\NetworkUpdateManager.cs", 635);
			return;
		}
		ReadOnlySpan<byte> dataSpan = message.Data.Span;
		byte[] data = NetworkDataCompressor.DecompressLz4(dataSpan, (int)message.OriginalDataSize, out var decompressedSize);
		if (decompressedSize != (int)message.OriginalDataSize)
		{
			Log.Error($"Dropping compressed frame, decompressed {decompressedSize} of {message.OriginalDataSize} bytes", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\update\\NetworkUpdateManager.cs", 645);
			NetworkDataCompressor.ReturnBuffer(data);
		}
		else
		{
			bool isFullFrame = message.MessageId == NetworkMessageId.FullFrameCompressed;
			bool isReliable = message.MessageId == NetworkMessageId.FullFrameCompressed || message.MessageId == NetworkMessageId.ReliableFrameCompressed;
			AddDataToJitterBuffers(isFullFrame, isReliable, message.FrameCount, message.SessionId, sender.Index, data, isCompressed: true, dataSpan.Length);
		}
	}

	public void ProcessNetworkFrameMessage(FrameNetworkMessage message, NetworkLobbyMember sender)
	{
		if (CanProcessMessage(message.MessageId, sender))
		{
			int length = message.Data.Length;
			byte[] data = ArrayPool.Rent(length);
			message.Data.CopyTo(data);
			bool isFullFrame = message.MessageId == NetworkMessageId.FullFrame;
			bool isReliable = message.MessageId == NetworkMessageId.FullFrame || message.MessageId == NetworkMessageId.ReliableFrame;
			AddDataToJitterBuffers(isFullFrame, isReliable, message.FrameCount, message.SessionId, sender.Index, data, isCompressed: false, length);
		}
	}

	private bool CanProcessMessage(NetworkMessageId messageId, NetworkLobbyMember sender)
	{
		if (sender == null)
		{
			return false;
		}
		if (!Network.ConnectionManager.IsReady)
		{
			return false;
		}
		if (!HasReceivedFullState)
		{
			if (messageId == NetworkMessageId.FullFrame || messageId == NetworkMessageId.FullFrameCompressed)
			{
				HasReceivedFullState = true;
				return true;
			}
			return false;
		}
		return true;
	}

	private void AddDataToJitterBuffers(bool isFullFrame, bool isReliable, uint frameCount, ushort sessionId, byte senderId, byte[] data, bool isCompressed, int compressedSize)
	{
		if (isReliable)
		{
			if (!_reliableJitterBuffers.TryGetValue(senderId, out var jitterBuffer))
			{
				jitterBuffer = new NetworkFrameJitterBuffer
				{
					DropOldFrames = false
				};
				_reliableJitterBuffers.Add(senderId, jitterBuffer);
			}
			jitterBuffer.AddFrame(new NetworkFrameJitterBufferItem
			{
				IsFullFrame = isFullFrame,
				Sender = senderId,
				FrameCount = frameCount,
				SessionId = sessionId,
				Data = data,
				DataSize = data.Length,
				IsCompressed = isCompressed,
				CompressedDataSize = compressedSize
			});
		}
		else
		{
			if (!_unreliableJitterBuffers.TryGetValue(senderId, out var jitterBuffer2))
			{
				jitterBuffer2 = new NetworkFrameJitterBuffer
				{
					DropOldFrames = true
				};
				_unreliableJitterBuffers.Add(senderId, jitterBuffer2);
			}
			jitterBuffer2.AddFrame(new NetworkFrameJitterBufferItem
			{
				IsFullFrame = isFullFrame,
				Sender = senderId,
				FrameCount = frameCount,
				SessionId = sessionId,
				Data = data,
				DataSize = data.Length,
				IsCompressed = isCompressed,
				CompressedDataSize = compressedSize
			});
		}
	}

	public void ApplyFrameData(NetworkFrameJitterBufferItem frameItem)
	{
		try
		{
			if (frameItem.SessionId >= SessionId)
			{
				_reader.SeekZero();
				_reader.Replace(frameItem.Data);
				if (frameItem.SessionId > SessionId)
				{
					SessionId = frameItem.SessionId;
				}
				_currentFrameSender = frameItem.Sender;
				ReadSpawnData();
				ReadNetworkVars();
				ReadNetworkEvents();
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		finally
		{
			_tempVars.Clear();
			CleanupFrame(frameItem);
		}
	}

	private void ReadSpawnData()
	{
		uint spawnsCount = _reader.ReadPackedUInt32();
		if (!IsValidEntryCount(spawnsCount))
		{
			return;
		}
		for (int i = 0; i < spawnsCount; i++)
		{
			NetworkSpawnData spawnData = default(NetworkSpawnData);
			spawnData.Deserialize(_reader);
			try
			{
				Network.ComponentManager.InternalSpawnNetworkPrefab(spawnData.PrefabIndex, spawnData.NetworkId, spawnData.OwnerIndex);
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
	}

	private void ReadNetworkVars()
	{
		uint varsCount = _reader.ReadPackedUInt32();
		if (!IsValidEntryCount(varsCount))
		{
			return;
		}
		for (int i = 0; i < varsCount; i++)
		{
			NetworkId networkId = _reader.ReadNetworkId();
			byte index = _reader.ReadByte();
			ushort size = _reader.ReadUInt16();
			NetworkVarBase targetVar = GetNetworkVar(networkId, index);
			if (targetVar != null)
			{
				uint dataStart = _reader.Position;
				targetVar.Deserialize(_reader);
				_tempVars.Add(targetVar);
				uint dataEnd = dataStart + size;
				if (_reader.Position != dataEnd)
				{
					Log.Error($"Network var {networkId}:{index} read {(long)_reader.Position - (long)dataStart} bytes instead of {size}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\update\\NetworkUpdateManager.cs", 879);
					_reader.SetPosition(dataEnd);
				}
			}
			else
			{
				Network.CacheManager.AddNetworkVarDataToCache(networkId, index, _reader.ReadBytes(size));
				NoteUnknownNetworkId(networkId);
			}
		}
		int changedVarsCount = _tempVars.Count;
		for (int j = 0; j < changedVarsCount; j++)
		{
			try
			{
				_tempVars[j].ApplyData();
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
		for (int k = 0; k < changedVarsCount; k++)
		{
			NetworkComponent networkComponent = Network.ComponentManager.GetNetworkComponent(_tempVars[k].NetworkId);
			if (networkComponent.IsValid())
			{
				try
				{
					networkComponent.OnAfterApply();
				}
				catch (Exception exception2)
				{
					CrashReporter.CaptureException(exception2);
				}
			}
		}
		_tempVars.Clear();
	}

	private void ReadNetworkEvents()
	{
		uint eventsCount = _reader.ReadPackedUInt32();
		if (!IsValidEntryCount(eventsCount))
		{
			return;
		}
		for (int i = 0; i < eventsCount; i++)
		{
			NetworkFrameEvent networkEvent = default(NetworkFrameEvent);
			networkEvent.Deserialize(_reader);
			try
			{
				Network.EventManager.InvokeEventLocallyFromNetwork(networkEvent);
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
	}

	public void CleanupFrame(NetworkFrameJitterBufferItem frameItem)
	{
		if (frameItem.IsCompressed)
		{
			NetworkDataCompressor.ReturnBuffer(frameItem.Data);
		}
		else
		{
			ArrayPool.Return(frameItem.Data);
		}
	}

	private bool IsValidEntryCount(uint count)
	{
		long remainingBytes = _reader.Length - _reader.Position;
		if (count <= remainingBytes)
		{
			return true;
		}
		Log.Error($"Dropping malformed frame data, entry count {count} exceeds remaining {remainingBytes} bytes", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\update\\NetworkUpdateManager.cs", 1028);
		return false;
	}

	private NetworkVarBase GetNetworkVar(NetworkId networkId, byte index)
	{
		NetworkVarBase networkVar = null;
		NetworkComponent networkComponent = Network.ComponentManager.GetNetworkComponent(networkId);
		if (networkComponent.IsValid())
		{
			networkVar = networkComponent.GetVar(index);
		}
		return networkVar;
	}

	public Dictionary<byte, NetworkFrameJitterBuffer> GetReliableJitterBuffers()
	{
		return _reliableJitterBuffers;
	}

	public Dictionary<byte, NetworkFrameJitterBuffer> GetUnreliableJitterBuffers()
	{
		return _unreliableJitterBuffers;
	}

	public void ClearJitterBuffer(byte senderId)
	{
		if (_reliableJitterBuffers.TryGetValue(senderId, out var reliableBuffer))
		{
			reliableBuffer.Clear();
		}
		if (_unreliableJitterBuffers.TryGetValue(senderId, out var unreliableBuffer))
		{
			unreliableBuffer.Clear();
		}
	}

	public void SetNetworkTime(double time)
	{
		NetworkTime = time;
	}

	public void IncrementSessionId()
	{
		if (Network.Config.EnableFrameSessionId)
		{
			if (SessionId == ushort.MaxValue)
			{
				SessionId = 0;
			}
			else
			{
				SessionId++;
			}
		}
	}
}
