using System;

namespace Epic.OnlineServices.UserInfo;

public sealed class UserInfoInterface : Handle
{
	public const int BESTDISPLAYNAME_API_LATEST = 1;

	public const int COPYBESTDISPLAYNAMEWITHPLATFORM_API_LATEST = 1;

	public const int COPYBESTDISPLAYNAME_API_LATEST = 1;

	public const int COPYEXTERNALUSERINFOBYACCOUNTID_API_LATEST = 1;

	public const int COPYEXTERNALUSERINFOBYACCOUNTTYPE_API_LATEST = 1;

	public const int COPYEXTERNALUSERINFOBYINDEX_API_LATEST = 1;

	public const int COPYUSERINFO_API_LATEST = 3;

	public const int EXTERNALUSERINFO_API_LATEST = 2;

	public const int GETEXTERNALUSERINFOCOUNT_API_LATEST = 1;

	public const int GETLOCALPLATFORMTYPE_API_LATEST = 1;

	public const int MAX_DISPLAYNAME_CHARACTERS = 16;

	public const int MAX_DISPLAYNAME_UTF8_LENGTH = 64;

	public const int QUERYUSERINFOBYDISPLAYNAME_API_LATEST = 1;

	public const int QUERYUSERINFOBYEXTERNALACCOUNT_API_LATEST = 1;

	public const int QUERYUSERINFO_API_LATEST = 1;

	public UserInfoInterface()
	{
	}

	public UserInfoInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyBestDisplayName(ref CopyBestDisplayNameOptions options, out BestDisplayName? outBestDisplayName)
	{
		CopyBestDisplayNameOptionsInternal optionsInternal = default(CopyBestDisplayNameOptionsInternal);
		optionsInternal.Set(ref options);
		nint outBestDisplayNamePointer = IntPtr.Zero;
		Result result = Bindings.EOS_UserInfo_CopyBestDisplayName(base.InnerHandle, ref optionsInternal, out outBestDisplayNamePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<BestDisplayNameInternal, BestDisplayName>(outBestDisplayNamePointer, out outBestDisplayName);
		if (outBestDisplayNamePointer != IntPtr.Zero)
		{
			Bindings.EOS_UserInfo_BestDisplayName_Release(outBestDisplayNamePointer);
		}
		return result;
	}

	public Result CopyBestDisplayNameWithPlatform(ref CopyBestDisplayNameWithPlatformOptions options, out BestDisplayName? outBestDisplayName)
	{
		CopyBestDisplayNameWithPlatformOptionsInternal optionsInternal = default(CopyBestDisplayNameWithPlatformOptionsInternal);
		optionsInternal.Set(ref options);
		nint outBestDisplayNamePointer = IntPtr.Zero;
		Result result = Bindings.EOS_UserInfo_CopyBestDisplayNameWithPlatform(base.InnerHandle, ref optionsInternal, out outBestDisplayNamePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<BestDisplayNameInternal, BestDisplayName>(outBestDisplayNamePointer, out outBestDisplayName);
		if (outBestDisplayNamePointer != IntPtr.Zero)
		{
			Bindings.EOS_UserInfo_BestDisplayName_Release(outBestDisplayNamePointer);
		}
		return result;
	}

	public Result CopyExternalUserInfoByAccountId(ref CopyExternalUserInfoByAccountIdOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		CopyExternalUserInfoByAccountIdOptionsInternal optionsInternal = default(CopyExternalUserInfoByAccountIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outExternalUserInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByAccountId(base.InnerHandle, ref optionsInternal, out outExternalUserInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(outExternalUserInfoPointer, out outExternalUserInfo);
		if (outExternalUserInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_UserInfo_ExternalUserInfo_Release(outExternalUserInfoPointer);
		}
		return result;
	}

	public Result CopyExternalUserInfoByAccountType(ref CopyExternalUserInfoByAccountTypeOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		CopyExternalUserInfoByAccountTypeOptionsInternal optionsInternal = default(CopyExternalUserInfoByAccountTypeOptionsInternal);
		optionsInternal.Set(ref options);
		nint outExternalUserInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByAccountType(base.InnerHandle, ref optionsInternal, out outExternalUserInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(outExternalUserInfoPointer, out outExternalUserInfo);
		if (outExternalUserInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_UserInfo_ExternalUserInfo_Release(outExternalUserInfoPointer);
		}
		return result;
	}

	public Result CopyExternalUserInfoByIndex(ref CopyExternalUserInfoByIndexOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		CopyExternalUserInfoByIndexOptionsInternal optionsInternal = default(CopyExternalUserInfoByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outExternalUserInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_UserInfo_CopyExternalUserInfoByIndex(base.InnerHandle, ref optionsInternal, out outExternalUserInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ExternalUserInfoInternal, ExternalUserInfo>(outExternalUserInfoPointer, out outExternalUserInfo);
		if (outExternalUserInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_UserInfo_ExternalUserInfo_Release(outExternalUserInfoPointer);
		}
		return result;
	}

	public Result CopyUserInfo(ref CopyUserInfoOptions options, out UserInfoData? outUserInfo)
	{
		CopyUserInfoOptionsInternal optionsInternal = default(CopyUserInfoOptionsInternal);
		optionsInternal.Set(ref options);
		nint outUserInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_UserInfo_CopyUserInfo(base.InnerHandle, ref optionsInternal, out outUserInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<UserInfoDataInternal, UserInfoData>(outUserInfoPointer, out outUserInfo);
		if (outUserInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_UserInfo_Release(outUserInfoPointer);
		}
		return result;
	}

	public uint GetExternalUserInfoCount(ref GetExternalUserInfoCountOptions options)
	{
		GetExternalUserInfoCountOptionsInternal optionsInternal = default(GetExternalUserInfoCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_UserInfo_GetExternalUserInfoCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetLocalPlatformType(ref GetLocalPlatformTypeOptions options)
	{
		GetLocalPlatformTypeOptionsInternal optionsInternal = default(GetLocalPlatformTypeOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_UserInfo_GetLocalPlatformType(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryUserInfo(ref QueryUserInfoOptions options, object clientData, OnQueryUserInfoCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryUserInfoOptionsInternal optionsInternal = default(QueryUserInfoOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_UserInfo_QueryUserInfo(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryUserInfoCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryUserInfoByDisplayName(ref QueryUserInfoByDisplayNameOptions options, object clientData, OnQueryUserInfoByDisplayNameCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryUserInfoByDisplayNameOptionsInternal optionsInternal = default(QueryUserInfoByDisplayNameOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_UserInfo_QueryUserInfoByDisplayName(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryUserInfoByDisplayNameCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryUserInfoByExternalAccount(ref QueryUserInfoByExternalAccountOptions options, object clientData, OnQueryUserInfoByExternalAccountCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryUserInfoByExternalAccountOptionsInternal optionsInternal = default(QueryUserInfoByExternalAccountOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_UserInfo_QueryUserInfoByExternalAccount(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryUserInfoByExternalAccountCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
