using System.Runtime.CompilerServices;

public class NetworkEventManager
{
	private readonly ByteBufferWriter _bufferWriter = new ByteBufferWriter(512);

	private readonly ByteBufferWriter _reliableWriter = new ByteBufferWriter(1024);

	private readonly ByteBufferWriter _unreliableWriter = new ByteBufferWriter(1024);

	private uint _reliableEventCount;

	private uint _unreliableEventCount;

	public event NetworkEventReceived OnNetworkEventReceived;

	public void Cleanup()
	{
		ClearScheduledReliableEvents();
		ClearScheduledUnreliableEvents();
	}

	public void SendEvent<T>(ushort eventId, T networkEvent, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, [CallerArgumentExpression("eventId")] string eventIdName = null) where T : INetworkEvent
	{
		SendEvent(NetworkId.Invalid, eventId, networkEvent, sendOption, eventIdName);
	}

	public void SendEvent<T>(NetworkComponent targetNetworkComponent, ushort eventId, T networkEvent, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, [CallerArgumentExpression("eventId")] string eventIdName = null) where T : INetworkEvent
	{
		if (targetNetworkComponent.IsValid())
		{
			SendEvent(targetNetworkComponent.NetworkId, eventId, networkEvent, sendOption, eventIdName);
		}
	}

	public void SendEvent<T>(NetworkId targetId, ushort eventId, T networkEvent, NetworkMessageSendOption sendOption = NetworkMessageSendOption.Reliable, [CallerArgumentExpression("eventId")] string eventIdName = null) where T : INetworkEvent
	{
		_bufferWriter.SeekZero();
		networkEvent.Serialize(_bufferWriter);
		NetworkFrameEvent eventData = new NetworkFrameEvent
		{
			TargetId = targetId,
			EventId = eventId,
			Data = _bufferWriter.Buffer.ToMemory()
		};
		if (sendOption == NetworkMessageSendOption.Reliable)
		{
			_reliableEventCount++;
			eventData.Serialize(_reliableWriter);
		}
		else
		{
			_unreliableEventCount++;
			eventData.Serialize(_unreliableWriter);
		}
	}

	public void InvokeEventLocallyFromNetwork(NetworkFrameEvent networkEvent)
	{
		if (networkEvent.TargetId == NetworkId.Invalid)
		{
			OnNetworkEventReceived?.Invoke(networkEvent.EventId, networkEvent);
			return;
		}
		NetworkComponent networkComponent = Network.ComponentManager.GetNetworkComponent(networkEvent.TargetId);
		if (networkComponent.IsValid())
		{
			networkComponent.InvokeEventLocallyFromNetwork(networkEvent);
		}
	}

	public (ByteBufferWriter Writer, uint EventCount) GetScheduledReliableEvents()
	{
		return (Writer: _reliableWriter, EventCount: _reliableEventCount);
	}

	public (ByteBufferWriter Writer, uint EventCount) GetScheduledUnreliableEvents()
	{
		return (Writer: _unreliableWriter, EventCount: _unreliableEventCount);
	}

	public void ClearScheduledReliableEvents()
	{
		_reliableEventCount = 0u;
		_reliableWriter.SeekZero();
	}

	public void ClearScheduledUnreliableEvents()
	{
		_unreliableEventCount = 0u;
		_unreliableWriter.SeekZero();
	}
}
