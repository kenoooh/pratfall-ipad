using System;

namespace Epic.OnlineServices.KWS;

public sealed class KWSInterface : Handle
{
	public const int ADDNOTIFYPERMISSIONSUPDATERECEIVED_API_LATEST = 1;

	public const int COPYPERMISSIONBYINDEX_API_LATEST = 1;

	public const int CREATEUSER_API_LATEST = 1;

	public const int GETPERMISSIONBYKEY_API_LATEST = 1;

	public const int GETPERMISSIONSCOUNT_API_LATEST = 1;

	public const int MAX_PERMISSIONS = 16;

	public const int MAX_PERMISSION_LENGTH = 32;

	public const int PERMISSIONSTATUS_API_LATEST = 1;

	public const int QUERYAGEGATE_API_LATEST = 1;

	public const int QUERYPERMISSIONS_API_LATEST = 1;

	public const int REQUESTPERMISSIONS_API_LATEST = 1;

	public const int UPDATEPARENTEMAIL_API_LATEST = 1;

	public KWSInterface()
	{
	}

	public KWSInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyPermissionsUpdateReceived(ref AddNotifyPermissionsUpdateReceivedOptions options, object clientData, OnPermissionsUpdateReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyPermissionsUpdateReceivedOptionsInternal optionsInternal = default(AddNotifyPermissionsUpdateReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_KWS_AddNotifyPermissionsUpdateReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnPermissionsUpdateReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result CopyPermissionByIndex(ref CopyPermissionByIndexOptions options, out PermissionStatus? outPermission)
	{
		CopyPermissionByIndexOptionsInternal optionsInternal = default(CopyPermissionByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outPermissionPointer = IntPtr.Zero;
		Result result = Bindings.EOS_KWS_CopyPermissionByIndex(base.InnerHandle, ref optionsInternal, out outPermissionPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<PermissionStatusInternal, PermissionStatus>(outPermissionPointer, out outPermission);
		if (outPermissionPointer != IntPtr.Zero)
		{
			Bindings.EOS_KWS_PermissionStatus_Release(outPermissionPointer);
		}
		return result;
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
		Bindings.EOS_KWS_CreateUser(base.InnerHandle, ref optionsInternal, clientDataPointer, OnCreateUserCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result GetPermissionByKey(ref GetPermissionByKeyOptions options, out KWSPermissionStatus outPermission)
	{
		GetPermissionByKeyOptionsInternal optionsInternal = default(GetPermissionByKeyOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_KWS_GetPermissionByKey(base.InnerHandle, ref optionsInternal, out outPermission);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public int GetPermissionsCount(ref GetPermissionsCountOptions options)
	{
		GetPermissionsCountOptionsInternal optionsInternal = default(GetPermissionsCountOptionsInternal);
		optionsInternal.Set(ref options);
		int result = Bindings.EOS_KWS_GetPermissionsCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryAgeGate(ref QueryAgeGateOptions options, object clientData, OnQueryAgeGateCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryAgeGateOptionsInternal optionsInternal = default(QueryAgeGateOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_KWS_QueryAgeGate(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryAgeGateCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryPermissions(ref QueryPermissionsOptions options, object clientData, OnQueryPermissionsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryPermissionsOptionsInternal optionsInternal = default(QueryPermissionsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_KWS_QueryPermissions(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryPermissionsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyPermissionsUpdateReceived(ulong inId)
	{
		Bindings.EOS_KWS_RemoveNotifyPermissionsUpdateReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RequestPermissions(ref RequestPermissionsOptions options, object clientData, OnRequestPermissionsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		RequestPermissionsOptionsInternal optionsInternal = default(RequestPermissionsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_KWS_RequestPermissions(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRequestPermissionsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UpdateParentEmail(ref UpdateParentEmailOptions options, object clientData, OnUpdateParentEmailCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateParentEmailOptionsInternal optionsInternal = default(UpdateParentEmailOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_KWS_UpdateParentEmail(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateParentEmailCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
