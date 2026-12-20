namespace Epic.OnlineServices.AntiCheatServer;

public struct SetClientNetworkStateOptions
{
	public nint ClientHandle { get; set; }

	public bool IsNetworkActive { get; set; }
}
