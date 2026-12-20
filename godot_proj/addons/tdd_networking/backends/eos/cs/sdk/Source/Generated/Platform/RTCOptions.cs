namespace Epic.OnlineServices.Platform;

public struct RTCOptions
{
	public nint PlatformSpecificOptions { get; set; }

	public RTCBackgroundMode BackgroundMode { get; set; }

	public nint Reserved { get; set; }
}
