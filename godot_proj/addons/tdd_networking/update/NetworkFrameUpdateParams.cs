public struct NetworkFrameUpdateParams
{
	public static readonly NetworkFrameUpdateParams DefaultReliable = new NetworkFrameUpdateParams
	{
		SendOption = NetworkMessageSendOption.Reliable,
		TargetPlayer = byte.MaxValue,
		SendFullState = false
	};

	public static readonly NetworkFrameUpdateParams DefaultUnreliable = new NetworkFrameUpdateParams
	{
		SendOption = NetworkMessageSendOption.Unreliable,
		TargetPlayer = byte.MaxValue,
		SendFullState = false
	};

	public NetworkMessageSendOption SendOption;

	public byte TargetPlayer;

	public bool SendFullState;
}
