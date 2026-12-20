using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Flags]
public enum AntiCheatCommonClientSystemConfig
{
	None = 0,
	CryptoProcessor = 1,
	SecureBoot = 2,
	KernelCodeIntegrity = 4,
	Iommu = 8,
	StableOSVersion = 0x10,
	StrictInjectionPolicy = 0x20,
	SecureFirmware = 0x40,
	DmaRemapping = 0x80,
	NoOutdatedOS = 0x100
}
