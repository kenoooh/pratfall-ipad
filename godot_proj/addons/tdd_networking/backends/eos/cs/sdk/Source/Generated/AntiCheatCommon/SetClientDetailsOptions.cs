namespace Epic.OnlineServices.AntiCheatCommon;

public struct SetClientDetailsOptions
{
	public nint ClientHandle { get; set; }

	public AntiCheatCommonClientFlags ClientFlags { get; set; }

	public AntiCheatCommonClientInput ClientInputMethod { get; set; }
}
