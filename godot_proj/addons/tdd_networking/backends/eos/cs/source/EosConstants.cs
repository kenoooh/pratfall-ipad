using Epic.OnlineServices;

public static class EosConstants
{
	public const string LOG_LABEL = "[color=brown]EOS[/color]";

	public static readonly Utf8String Bucket = new Utf8String("default_bucket");

	public static readonly Utf8String RoomCodeKey = new Utf8String("RoomCode");

	public static readonly Utf8String NetworkBackendKey = new Utf8String("NetworkBackend");

	public static readonly Utf8String HostIdKey = new Utf8String("HostId");

	public static readonly Utf8String PlatformKey = new Utf8String("Platform");

	public const int PacketChunkSize = 1000;

	public const int MaxPacketSize = 255000;

	public const int ChunkHeaderSize = 3;

	public static readonly Utf8String DisableEchoCancellationSetting = new Utf8String("DisableEchoCancelation");

	public static readonly Utf8String DisableNoiseSuppressionSetting = new Utf8String("DisableNoiseSupression");

	public static readonly Utf8String DisableAutoGainControlSetting = new Utf8String("DisableAutoGainControl");

	public static readonly Utf8String DisableDtxSetting = new Utf8String("DisableDtx");

	public static readonly Utf8String TrueString = new Utf8String("True");

	public static readonly Utf8String FalseString = new Utf8String("False");
}
