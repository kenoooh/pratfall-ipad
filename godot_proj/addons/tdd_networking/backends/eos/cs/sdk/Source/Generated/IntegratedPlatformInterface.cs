using System;

namespace Epic.OnlineServices.IntegratedPlatform;

public sealed class IntegratedPlatformInterface : Handle
{
	public const int ADDNOTIFYUSERLOGINSTATUSCHANGED_API_LATEST = 1;

	public const int CLEARUSERPRELOGOUTCALLBACK_API_LATEST = 1;

	public const int CREATEINTEGRATEDPLATFORMOPTIONSCONTAINER_API_LATEST = 1;

	public const int FINALIZEDEFERREDUSERLOGOUT_API_LATEST = 1;

	public const int INTEGRATEDPLATFORMOPTIONSCONTAINER_ADD_API_LATEST = 1;

	public const int OPTIONS_API_LATEST = 1;

	public const int SETUSERLOGINSTATUS_API_LATEST = 1;

	public const int SETUSERPRELOGOUTCALLBACK_API_LATEST = 1;

	public static readonly Utf8String WINDOWS_STEAM_IPT = "STEAM";

	public const int WINDOWS_STEAM_MAX_STEAMAPIINTERFACEVERSIONSARRAY_SIZE = 4096;

	public const int WINDOWS_STEAM_OPTIONS_API_LATEST = 3;

	public IntegratedPlatformInterface()
	{
	}

	public IntegratedPlatformInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyUserLoginStatusChanged(ref AddNotifyUserLoginStatusChangedOptions options, object clientData, OnUserLoginStatusChangedCallback callbackFunction)
	{
		if (callbackFunction == null)
		{
			throw new ArgumentNullException("callbackFunction");
		}
		AddNotifyUserLoginStatusChangedOptionsInternal optionsInternal = default(AddNotifyUserLoginStatusChangedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, callbackFunction);
		ulong callResult = Bindings.EOS_IntegratedPlatform_AddNotifyUserLoginStatusChanged(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUserLoginStatusChangedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public void ClearUserPreLogoutCallback(ref ClearUserPreLogoutCallbackOptions options)
	{
		ClearUserPreLogoutCallbackOptionsInternal optionsInternal = default(ClearUserPreLogoutCallbackOptionsInternal);
		optionsInternal.Set(ref options);
		Bindings.EOS_IntegratedPlatform_ClearUserPreLogoutCallback(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
	}

	public static Result CreateIntegratedPlatformOptionsContainer(ref CreateIntegratedPlatformOptionsContainerOptions options, out IntegratedPlatformOptionsContainer outIntegratedPlatformOptionsContainerHandle)
	{
		CreateIntegratedPlatformOptionsContainerOptionsInternal optionsInternal = default(CreateIntegratedPlatformOptionsContainerOptionsInternal);
		optionsInternal.Set(ref options);
		nint outIntegratedPlatformOptionsContainerHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_IntegratedPlatform_CreateIntegratedPlatformOptionsContainer(ref optionsInternal, out outIntegratedPlatformOptionsContainerHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outIntegratedPlatformOptionsContainerHandleInnerHandle, out outIntegratedPlatformOptionsContainerHandle);
		return result;
	}

	public Result FinalizeDeferredUserLogout(ref FinalizeDeferredUserLogoutOptions options)
	{
		FinalizeDeferredUserLogoutOptionsInternal optionsInternal = default(FinalizeDeferredUserLogoutOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_IntegratedPlatform_FinalizeDeferredUserLogout(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void RemoveNotifyUserLoginStatusChanged(ulong notificationId)
	{
		Bindings.EOS_IntegratedPlatform_RemoveNotifyUserLoginStatusChanged(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public Result SetUserLoginStatus(ref SetUserLoginStatusOptions options)
	{
		SetUserLoginStatusOptionsInternal optionsInternal = default(SetUserLoginStatusOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_IntegratedPlatform_SetUserLoginStatus(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetUserPreLogoutCallback(ref SetUserPreLogoutCallbackOptions options, object clientData, OnUserPreLogoutCallback callbackFunction)
	{
		if (callbackFunction == null)
		{
			throw new ArgumentNullException("callbackFunction");
		}
		SetUserPreLogoutCallbackOptionsInternal optionsInternal = default(SetUserPreLogoutCallbackOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, callbackFunction);
		Result result = Bindings.EOS_IntegratedPlatform_SetUserPreLogoutCallback(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUserPreLogoutCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		return result;
	}
}
