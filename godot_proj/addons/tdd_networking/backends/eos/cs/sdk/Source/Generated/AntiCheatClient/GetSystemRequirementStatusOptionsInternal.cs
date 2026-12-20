using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

internal struct GetSystemRequirementStatusOptionsInternal : ISettable<GetSystemRequirementStatusOptions>, IDisposable
{
	private int m_ApiVersion;

	private AntiCheatCommonClientSystemConfig m_ClientSystemConfig;

	private uint m_OutReasonLength;

	public void Set(ref GetSystemRequirementStatusOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_ClientSystemConfig = other.ClientSystemConfig;
		m_OutReasonLength = other.OutReasonLength;
	}

	public void Dispose()
	{
	}
}
