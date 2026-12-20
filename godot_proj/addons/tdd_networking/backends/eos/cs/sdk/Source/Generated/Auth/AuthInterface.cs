using System;

namespace Epic.OnlineServices.Auth;

public sealed class AuthInterface : Handle
{
	public const int ACCOUNTFEATURERESTRICTEDINFO_API_LATEST = 1;

	public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1;

	public const int COPYIDTOKEN_API_LATEST = 1;

	public const int COPYUSERAUTHTOKEN_API_LATEST = 1;

	public const int CREDENTIALS_API_LATEST = 4;

	public const int DELETEPERSISTENTAUTH_API_LATEST = 2;

	public const int IDTOKEN_API_LATEST = 1;

	public const int LINKACCOUNT_API_LATEST = 1;

	public const int LOGIN_API_LATEST = 3;

	public const int LOGOUT_API_LATEST = 1;

	public const int PINGRANTINFO_API_LATEST = 2;

	public const int QUERYIDTOKEN_API_LATEST = 1;

	public const int TOKEN_API_LATEST = 2;

	public const int VERIFYIDTOKEN_API_LATEST = 1;

	public const int VERIFYUSERAUTH_API_LATEST = 1;

	public AuthInterface()
	{
	}

	public AuthInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyLoginStatusChanged(ref AddNotifyLoginStatusChangedOptions options, object clientData, OnLoginStatusChangedCallback notification)
	{
		if (notification == null)
		{
			throw new ArgumentNullException("notification");
		}
		AddNotifyLoginStatusChangedOptionsInternal optionsInternal = default(AddNotifyLoginStatusChangedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notification);
		ulong callResult = Bindings.EOS_Auth_AddNotifyLoginStatusChanged(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLoginStatusChangedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
	{
		CopyIdTokenOptionsInternal optionsInternal = default(CopyIdTokenOptionsInternal);
		optionsInternal.Set(ref options);
		nint outIdTokenPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Auth_CopyIdToken(base.InnerHandle, ref optionsInternal, out outIdTokenPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<IdTokenInternal, IdToken>(outIdTokenPointer, out outIdToken);
		if (outIdTokenPointer != IntPtr.Zero)
		{
			Bindings.EOS_Auth_IdToken_Release(outIdTokenPointer);
		}
		return result;
	}

	public Result CopyUserAuthToken(ref CopyUserAuthTokenOptions options, EpicAccountId localUserId, out Token? outUserAuthToken)
	{
		CopyUserAuthTokenOptionsInternal optionsInternal = default(CopyUserAuthTokenOptionsInternal);
		optionsInternal.Set(ref options);
		nint outUserAuthTokenPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Auth_CopyUserAuthToken(base.InnerHandle, ref optionsInternal, localUserId.InnerHandle, out outUserAuthTokenPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<TokenInternal, Token>(outUserAuthTokenPointer, out outUserAuthToken);
		if (outUserAuthTokenPointer != IntPtr.Zero)
		{
			Bindings.EOS_Auth_Token_Release(outUserAuthTokenPointer);
		}
		return result;
	}

	public void DeletePersistentAuth(ref DeletePersistentAuthOptions options, object clientData, OnDeletePersistentAuthCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		DeletePersistentAuthOptionsInternal optionsInternal = default(DeletePersistentAuthOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Auth_DeletePersistentAuth(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDeletePersistentAuthCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public EpicAccountId GetLoggedInAccountByIndex(int index)
	{
		Helper.Get(Bindings.EOS_Auth_GetLoggedInAccountByIndex(base.InnerHandle, index), out EpicAccountId callResultReturn);
		return callResultReturn;
	}

	public int GetLoggedInAccountsCount()
	{
		return Bindings.EOS_Auth_GetLoggedInAccountsCount(base.InnerHandle);
	}

	public LoginStatus GetLoginStatus(EpicAccountId localUserId)
	{
		return Bindings.EOS_Auth_GetLoginStatus(base.InnerHandle, localUserId.InnerHandle);
	}

	public EpicAccountId GetMergedAccountByIndex(EpicAccountId localUserId, uint index)
	{
		Helper.Get(Bindings.EOS_Auth_GetMergedAccountByIndex(base.InnerHandle, localUserId.InnerHandle, index), out EpicAccountId callResultReturn);
		return callResultReturn;
	}

	public uint GetMergedAccountsCount(EpicAccountId localUserId)
	{
		return Bindings.EOS_Auth_GetMergedAccountsCount(base.InnerHandle, localUserId.InnerHandle);
	}

	public Result GetSelectedAccountId(EpicAccountId localUserId, out EpicAccountId outSelectedAccountId)
	{
		nint outSelectedAccountIdInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Auth_GetSelectedAccountId(base.InnerHandle, localUserId.InnerHandle, out outSelectedAccountIdInnerHandle);
		Helper.Get(outSelectedAccountIdInnerHandle, out outSelectedAccountId);
		return result;
	}

	public void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		LinkAccountOptionsInternal optionsInternal = default(LinkAccountOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Auth_LinkAccount(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLinkAccountCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		LoginOptionsInternal optionsInternal = default(LoginOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Auth_Login(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLoginCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		LogoutOptionsInternal optionsInternal = default(LogoutOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Auth_Logout(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLogoutCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryIdToken(ref QueryIdTokenOptions options, object clientData, OnQueryIdTokenCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryIdTokenOptionsInternal optionsInternal = default(QueryIdTokenOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Auth_QueryIdToken(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryIdTokenCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyLoginStatusChanged(ulong inId)
	{
		Bindings.EOS_Auth_RemoveNotifyLoginStatusChanged(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		VerifyIdTokenOptionsInternal optionsInternal = default(VerifyIdTokenOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Auth_VerifyIdToken(base.InnerHandle, ref optionsInternal, clientDataPointer, OnVerifyIdTokenCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void VerifyUserAuth(ref VerifyUserAuthOptions options, object clientData, OnVerifyUserAuthCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		VerifyUserAuthOptionsInternal optionsInternal = default(VerifyUserAuthOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Auth_VerifyUserAuth(base.InnerHandle, ref optionsInternal, clientDataPointer, OnVerifyUserAuthCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
