using System;

namespace Epic.OnlineServices.Connect;

public sealed class ConnectInterface : Handle
{
	public const int ADDNOTIFYAUTHEXPIRATION_API_LATEST = 1;

	public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1;

	public const int COPYIDTOKEN_API_LATEST = 1;

	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYACCOUNTID_API_LATEST = 1;

	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYACCOUNTTYPE_API_LATEST = 1;

	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYINDEX_API_LATEST = 1;

	public const int COPYPRODUCTUSERINFO_API_LATEST = 1;

	public const int CREATEDEVICEID_API_LATEST = 1;

	public const int CREATEDEVICEID_DEVICEMODEL_MAX_LENGTH = 64;

	public const int CREATEUSER_API_LATEST = 1;

	public const int CREDENTIALS_API_LATEST = 1;

	public const int DELETEDEVICEID_API_LATEST = 1;

	public const int EXTERNALACCOUNTINFO_API_LATEST = 1;

	public const int EXTERNAL_ACCOUNT_ID_MAX_LENGTH = 256;

	public const int GETEXTERNALACCOUNTMAPPINGS_API_LATEST = 1;

	public const int GETEXTERNALACCOUNTMAPPING_API_LATEST = 1;

	public const int GETPRODUCTUSEREXTERNALACCOUNTCOUNT_API_LATEST = 1;

	public const int GETPRODUCTUSERIDMAPPING_API_LATEST = 1;

	public const int IDTOKEN_API_LATEST = 1;

	public const int LINKACCOUNT_API_LATEST = 1;

	public const int LOGIN_API_LATEST = 2;

	public const int LOGOUT_API_LATEST = 1;

	public const int QUERYEXTERNALACCOUNTMAPPINGS_API_LATEST = 1;

	public const int QUERYEXTERNALACCOUNTMAPPINGS_MAX_ACCOUNT_IDS = 128;

	public const int QUERYPRODUCTUSERIDMAPPINGS_API_LATEST = 2;

	public const int TIME_UNDEFINED = -1;

	public const int TRANSFERDEVICEIDACCOUNT_API_LATEST = 1;

	public const int UNLINKACCOUNT_API_LATEST = 1;

	public const int USERLOGININFO_API_LATEST = 2;

	public const int USERLOGININFO_DISPLAYNAME_MAX_LENGTH = 32;

	public const int VERIFYIDTOKEN_API_LATEST = 1;

	public ConnectInterface()
	{
	}

	public ConnectInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyAuthExpiration(ref AddNotifyAuthExpirationOptions options, object clientData, OnAuthExpirationCallback notification)
	{
		if (notification == null)
		{
			throw new ArgumentNullException("notification");
		}
		AddNotifyAuthExpirationOptionsInternal optionsInternal = default(AddNotifyAuthExpirationOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notification);
		ulong callResult = Bindings.EOS_Connect_AddNotifyAuthExpiration(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAuthExpirationCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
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
		ulong callResult = Bindings.EOS_Connect_AddNotifyLoginStatusChanged(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLoginStatusChangedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
	{
		CopyIdTokenOptionsInternal optionsInternal = default(CopyIdTokenOptionsInternal);
		optionsInternal.Set(ref options);
		nint outIdTokenPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Connect_CopyIdToken(base.InnerHandle, ref optionsInternal, out outIdTokenPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<IdTokenInternal, IdToken>(outIdTokenPointer, out outIdToken);
		if (outIdTokenPointer != IntPtr.Zero)
		{
			Bindings.EOS_Connect_IdToken_Release(outIdTokenPointer);
		}
		return result;
	}

	public Result CopyProductUserExternalAccountByAccountId(ref CopyProductUserExternalAccountByAccountIdOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		CopyProductUserExternalAccountByAccountIdOptionsInternal optionsInternal = default(CopyProductUserExternalAccountByAccountIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outExternalAccountInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByAccountId(base.InnerHandle, ref optionsInternal, out outExternalAccountInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(outExternalAccountInfoPointer, out outExternalAccountInfo);
		if (outExternalAccountInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_Connect_ExternalAccountInfo_Release(outExternalAccountInfoPointer);
		}
		return result;
	}

	public Result CopyProductUserExternalAccountByAccountType(ref CopyProductUserExternalAccountByAccountTypeOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		CopyProductUserExternalAccountByAccountTypeOptionsInternal optionsInternal = default(CopyProductUserExternalAccountByAccountTypeOptionsInternal);
		optionsInternal.Set(ref options);
		nint outExternalAccountInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByAccountType(base.InnerHandle, ref optionsInternal, out outExternalAccountInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(outExternalAccountInfoPointer, out outExternalAccountInfo);
		if (outExternalAccountInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_Connect_ExternalAccountInfo_Release(outExternalAccountInfoPointer);
		}
		return result;
	}

	public Result CopyProductUserExternalAccountByIndex(ref CopyProductUserExternalAccountByIndexOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		CopyProductUserExternalAccountByIndexOptionsInternal optionsInternal = default(CopyProductUserExternalAccountByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outExternalAccountInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Connect_CopyProductUserExternalAccountByIndex(base.InnerHandle, ref optionsInternal, out outExternalAccountInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(outExternalAccountInfoPointer, out outExternalAccountInfo);
		if (outExternalAccountInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_Connect_ExternalAccountInfo_Release(outExternalAccountInfoPointer);
		}
		return result;
	}

	public Result CopyProductUserInfo(ref CopyProductUserInfoOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		CopyProductUserInfoOptionsInternal optionsInternal = default(CopyProductUserInfoOptionsInternal);
		optionsInternal.Set(ref options);
		nint outExternalAccountInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Connect_CopyProductUserInfo(base.InnerHandle, ref optionsInternal, out outExternalAccountInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ExternalAccountInfoInternal, ExternalAccountInfo>(outExternalAccountInfoPointer, out outExternalAccountInfo);
		if (outExternalAccountInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_Connect_ExternalAccountInfo_Release(outExternalAccountInfoPointer);
		}
		return result;
	}

	public void CreateDeviceId(ref CreateDeviceIdOptions options, object clientData, OnCreateDeviceIdCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		CreateDeviceIdOptionsInternal optionsInternal = default(CreateDeviceIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Connect_CreateDeviceId(base.InnerHandle, ref optionsInternal, clientDataPointer, OnCreateDeviceIdCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		CreateUserOptionsInternal optionsInternal = default(CreateUserOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Connect_CreateUser(base.InnerHandle, ref optionsInternal, clientDataPointer, OnCreateUserCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void DeleteDeviceId(ref DeleteDeviceIdOptions options, object clientData, OnDeleteDeviceIdCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		DeleteDeviceIdOptionsInternal optionsInternal = default(DeleteDeviceIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Connect_DeleteDeviceId(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDeleteDeviceIdCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public ProductUserId GetExternalAccountMapping(ref GetExternalAccountMappingsOptions options)
	{
		GetExternalAccountMappingsOptionsInternal optionsInternal = default(GetExternalAccountMappingsOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_Connect_GetExternalAccountMapping(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out ProductUserId callResultReturn);
		return callResultReturn;
	}

	public ProductUserId GetLoggedInUserByIndex(int index)
	{
		Helper.Get(Bindings.EOS_Connect_GetLoggedInUserByIndex(base.InnerHandle, index), out ProductUserId callResultReturn);
		return callResultReturn;
	}

	public int GetLoggedInUsersCount()
	{
		return Bindings.EOS_Connect_GetLoggedInUsersCount(base.InnerHandle);
	}

	public LoginStatus GetLoginStatus(ProductUserId localUserId)
	{
		return Bindings.EOS_Connect_GetLoginStatus(base.InnerHandle, localUserId.InnerHandle);
	}

	public uint GetProductUserExternalAccountCount(ref GetProductUserExternalAccountCountOptions options)
	{
		GetProductUserExternalAccountCountOptionsInternal optionsInternal = default(GetProductUserExternalAccountCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Connect_GetProductUserExternalAccountCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetProductUserIdMapping(ref GetProductUserIdMappingOptions options, out Utf8String outBuffer)
	{
		GetProductUserIdMappingOptionsInternal optionsInternal = default(GetProductUserIdMappingOptionsInternal);
		optionsInternal.Set(ref options);
		int inOutBufferLength = 257;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Connect_GetProductUserIdMapping(base.InnerHandle, ref optionsInternal, outBufferPointer, ref inOutBufferLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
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
		Bindings.EOS_Connect_LinkAccount(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLinkAccountCallbackInternalImplementation.Delegate);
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
		Bindings.EOS_Connect_Login(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLoginCallbackInternalImplementation.Delegate);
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
		Bindings.EOS_Connect_Logout(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLogoutCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryExternalAccountMappings(ref QueryExternalAccountMappingsOptions options, object clientData, OnQueryExternalAccountMappingsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryExternalAccountMappingsOptionsInternal optionsInternal = default(QueryExternalAccountMappingsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Connect_QueryExternalAccountMappings(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryExternalAccountMappingsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryProductUserIdMappings(ref QueryProductUserIdMappingsOptions options, object clientData, OnQueryProductUserIdMappingsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryProductUserIdMappingsOptionsInternal optionsInternal = default(QueryProductUserIdMappingsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Connect_QueryProductUserIdMappings(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryProductUserIdMappingsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyAuthExpiration(ulong inId)
	{
		Bindings.EOS_Connect_RemoveNotifyAuthExpiration(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLoginStatusChanged(ulong inId)
	{
		Bindings.EOS_Connect_RemoveNotifyLoginStatusChanged(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void TransferDeviceIdAccount(ref TransferDeviceIdAccountOptions options, object clientData, OnTransferDeviceIdAccountCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		TransferDeviceIdAccountOptionsInternal optionsInternal = default(TransferDeviceIdAccountOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Connect_TransferDeviceIdAccount(base.InnerHandle, ref optionsInternal, clientDataPointer, OnTransferDeviceIdAccountCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UnlinkAccount(ref UnlinkAccountOptions options, object clientData, OnUnlinkAccountCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UnlinkAccountOptionsInternal optionsInternal = default(UnlinkAccountOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Connect_UnlinkAccount(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUnlinkAccountCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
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
		Bindings.EOS_Connect_VerifyIdToken(base.InnerHandle, ref optionsInternal, clientDataPointer, OnVerifyIdTokenCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
