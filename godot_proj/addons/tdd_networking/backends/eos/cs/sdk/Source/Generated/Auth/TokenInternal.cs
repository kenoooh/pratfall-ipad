using System;

namespace Epic.OnlineServices.Auth;

internal struct TokenInternal : IGettable<Token>, ISettable<Token>, IDisposable
{
	private int m_ApiVersion;

	private nint m_App;

	private nint m_ClientId;

	private nint m_AccountId;

	private nint m_AccessToken;

	private double m_ExpiresIn;

	private nint m_ExpiresAt;

	private AuthTokenType m_AuthType;

	private nint m_RefreshToken;

	private double m_RefreshExpiresIn;

	private nint m_RefreshExpiresAt;

	public void Get(out Token other)
	{
		other = default(Token);
		Helper.Get(m_App, out Utf8String AppPublic);
		other.App = AppPublic;
		Helper.Get(m_ClientId, out Utf8String ClientIdPublic);
		other.ClientId = ClientIdPublic;
		Helper.Get(m_AccountId, out EpicAccountId AccountIdPublic);
		other.AccountId = AccountIdPublic;
		Helper.Get(m_AccessToken, out Utf8String AccessTokenPublic);
		other.AccessToken = AccessTokenPublic;
		other.ExpiresIn = m_ExpiresIn;
		Helper.Get(m_ExpiresAt, out Utf8String ExpiresAtPublic);
		other.ExpiresAt = ExpiresAtPublic;
		other.AuthType = m_AuthType;
		Helper.Get(m_RefreshToken, out Utf8String RefreshTokenPublic);
		other.RefreshToken = RefreshTokenPublic;
		other.RefreshExpiresIn = m_RefreshExpiresIn;
		Helper.Get(m_RefreshExpiresAt, out Utf8String RefreshExpiresAtPublic);
		other.RefreshExpiresAt = RefreshExpiresAtPublic;
	}

	public void Set(ref Token other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.App, ref m_App);
		Helper.Set(other.ClientId, ref m_ClientId);
		Helper.Set((Handle)other.AccountId, ref m_AccountId);
		Helper.Set(other.AccessToken, ref m_AccessToken);
		m_ExpiresIn = other.ExpiresIn;
		Helper.Set(other.ExpiresAt, ref m_ExpiresAt);
		m_AuthType = other.AuthType;
		Helper.Set(other.RefreshToken, ref m_RefreshToken);
		m_RefreshExpiresIn = other.RefreshExpiresIn;
		Helper.Set(other.RefreshExpiresAt, ref m_RefreshExpiresAt);
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_App);
		Helper.Dispose(ref m_ClientId);
		Helper.Dispose(ref m_AccountId);
		Helper.Dispose(ref m_AccessToken);
		Helper.Dispose(ref m_ExpiresAt);
		Helper.Dispose(ref m_RefreshToken);
		Helper.Dispose(ref m_RefreshExpiresAt);
	}
}
