using System.Collections.Generic;

public static class NetworkConstants
{
	public static readonly Comparer<NetworkComponent> NetworkComponentPriorityDescComparer = Comparer<NetworkComponent>.Create((NetworkComponent a, NetworkComponent b) => b.Priority.CompareTo(a.Priority));

	public const double HANDSHAKE_TIMEOUT_CHECK_INTERVAL = 3.0;

	public const byte INVALID_MEMBER_INDEX = byte.MaxValue;

	public const byte SCENE_OBJECT_PREFAB_INDEX = byte.MaxValue;

	public const int DEFAULT_UPDATE_RATE = 30;

	public const int MAX_JITTER_BUFFER_SIZE = 2;

	public const double VOICE_PROCESS_TICK_INTERVAL = 0.02;

	public const double VOICE_PING_CHECK_INTERVAL = 5.0;

	public const byte SERVER_MESSAGE_RECEIVER_ID = 0;

	public const byte SEND_TO_ALL_MESSAGE_RECEIVER_ID = byte.MaxValue;

	public const double PING_INTERVAL = 5.0;

	public const int DEFAULT_BUFFER_SIZE = 10240;

	public const ushort NETWORK_COMPONENT_DESTROYED_EVENT_ID = 1;
}
