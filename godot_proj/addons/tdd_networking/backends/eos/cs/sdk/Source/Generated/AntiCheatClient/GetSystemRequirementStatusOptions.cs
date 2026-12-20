using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

public struct GetSystemRequirementStatusOptions
{
	public AntiCheatCommonClientSystemConfig ClientSystemConfig { get; set; }

	public uint OutReasonLength { get; set; }
}
