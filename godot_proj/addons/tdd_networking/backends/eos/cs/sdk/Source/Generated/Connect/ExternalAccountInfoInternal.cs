using System;

namespace Epic.OnlineServices.Connect;

internal struct ExternalAccountInfoInternal : IGettable<ExternalAccountInfo>
{
	private int m_ApiVersion;

	private nint m_ProductUserId;

	private nint m_DisplayName;

	private nint m_AccountId;

	private ExternalAccountType m_AccountIdType;

	private long m_LastLoginTime;

	public void Get(out ExternalAccountInfo other)
	{
		other = default(ExternalAccountInfo);
		Helper.Get(m_ProductUserId, out ProductUserId ProductUserIdPublic);
		other.ProductUserId = ProductUserIdPublic;
		Helper.Get(m_DisplayName, out Utf8String DisplayNamePublic);
		other.DisplayName = DisplayNamePublic;
		Helper.Get(m_AccountId, out Utf8String AccountIdPublic);
		other.AccountId = AccountIdPublic;
		other.AccountIdType = m_AccountIdType;
		Helper.Get(m_LastLoginTime, out DateTimeOffset? LastLoginTimePublic);
		other.LastLoginTime = LastLoginTimePublic;
	}
}
