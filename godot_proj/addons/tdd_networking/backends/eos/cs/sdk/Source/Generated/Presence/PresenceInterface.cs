using System;

namespace Epic.OnlineServices.Presence;

public sealed class PresenceInterface : Handle
{
	public const int ADDNOTIFYJOINGAMEACCEPTED_API_LATEST = 2;

	public const int ADDNOTIFYONPRESENCECHANGED_API_LATEST = 1;

	public const int COPYPRESENCE_API_LATEST = 3;

	public const int CREATEPRESENCEMODIFICATION_API_LATEST = 1;

	public const int DATARECORD_API_LATEST = 1;

	public const int DATA_MAX_KEYS = 32;

	public const int DATA_MAX_KEY_LENGTH = 64;

	public const int DATA_MAX_VALUE_LENGTH = 255;

	public const int DELETEDATA_API_LATEST = 1;

	public const int GETJOININFO_API_LATEST = 1;

	public const int HASPRESENCE_API_LATEST = 1;

	public const int INFO_API_LATEST = 3;

	public static readonly Utf8String KEY_PLATFORM_PRESENCE = "EOS_PlatformPresence";

	public const int PRESENCEMODIFICATION_DATARECORDID_API_LATEST = 1;

	public const int PRESENCEMODIFICATION_DELETEDATA_API_LATEST = 1;

	public const int PRESENCEMODIFICATION_JOININFO_MAX_LENGTH = 255;

	public const int PRESENCEMODIFICATION_SETDATA_API_LATEST = 1;

	public const int PRESENCEMODIFICATION_SETJOININFO_API_LATEST = 1;

	public const int PRESENCEMODIFICATION_SETRAWRICHTEXT_API_LATEST = 1;

	public const int PRESENCEMODIFICATION_SETSTATUS_API_LATEST = 1;

	public const int PRESENCEMODIFICATION_SETTEMPLATEDATA_API_LATEST = 1;

	public const int PRESENCEMODIFICATION_SETTEMPLATEID_API_LATEST = 1;

	public const int QUERYPRESENCE_API_LATEST = 1;

	public const int RICH_TEXT_MAX_VALUE_LENGTH = 255;

	public const int SETDATA_API_LATEST = 1;

	public const int SETPRESENCE_API_LATEST = 1;

	public const int SETRAWRICHTEXT_API_LATEST = 1;

	public const int SETSTATUS_API_LATEST = 1;

	public PresenceInterface()
	{
	}

	public PresenceInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyJoinGameAccepted(ref AddNotifyJoinGameAcceptedOptions options, object clientData, OnJoinGameAcceptedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyJoinGameAcceptedOptionsInternal optionsInternal = default(AddNotifyJoinGameAcceptedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Presence_AddNotifyJoinGameAccepted(base.InnerHandle, ref optionsInternal, clientDataPointer, OnJoinGameAcceptedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyOnPresenceChanged(ref AddNotifyOnPresenceChangedOptions options, object clientData, OnPresenceChangedCallback notificationHandler)
	{
		if (notificationHandler == null)
		{
			throw new ArgumentNullException("notificationHandler");
		}
		AddNotifyOnPresenceChangedOptionsInternal optionsInternal = default(AddNotifyOnPresenceChangedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationHandler);
		ulong callResult = Bindings.EOS_Presence_AddNotifyOnPresenceChanged(base.InnerHandle, ref optionsInternal, clientDataPointer, OnPresenceChangedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result CopyPresence(ref CopyPresenceOptions options, out Info? outPresence)
	{
		CopyPresenceOptionsInternal optionsInternal = default(CopyPresenceOptionsInternal);
		optionsInternal.Set(ref options);
		nint outPresencePointer = IntPtr.Zero;
		Result result = Bindings.EOS_Presence_CopyPresence(base.InnerHandle, ref optionsInternal, out outPresencePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<InfoInternal, Info>(outPresencePointer, out outPresence);
		if (outPresencePointer != IntPtr.Zero)
		{
			Bindings.EOS_Presence_Info_Release(outPresencePointer);
		}
		return result;
	}

	public Result CreatePresenceModification(ref CreatePresenceModificationOptions options, out PresenceModification outPresenceModificationHandle)
	{
		CreatePresenceModificationOptionsInternal optionsInternal = default(CreatePresenceModificationOptionsInternal);
		optionsInternal.Set(ref options);
		nint outPresenceModificationHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Presence_CreatePresenceModification(base.InnerHandle, ref optionsInternal, out outPresenceModificationHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outPresenceModificationHandleInnerHandle, out outPresenceModificationHandle);
		return result;
	}

	public Result GetJoinInfo(ref GetJoinInfoOptions options, out Utf8String outBuffer)
	{
		GetJoinInfoOptionsInternal optionsInternal = default(GetJoinInfoOptionsInternal);
		optionsInternal.Set(ref options);
		int inOutBufferLength = 256;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Presence_GetJoinInfo(base.InnerHandle, ref optionsInternal, outBufferPointer, ref inOutBufferLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public bool HasPresence(ref HasPresenceOptions options)
	{
		HasPresenceOptionsInternal optionsInternal = default(HasPresenceOptionsInternal);
		optionsInternal.Set(ref options);
		int num = Bindings.EOS_Presence_HasPresence(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out bool callResultReturn);
		return callResultReturn;
	}

	public void QueryPresence(ref QueryPresenceOptions options, object clientData, OnQueryPresenceCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryPresenceOptionsInternal optionsInternal = default(QueryPresenceOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Presence_QueryPresence(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryPresenceCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyJoinGameAccepted(ulong inId)
	{
		Bindings.EOS_Presence_RemoveNotifyJoinGameAccepted(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyOnPresenceChanged(ulong notificationId)
	{
		Bindings.EOS_Presence_RemoveNotifyOnPresenceChanged(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void SetPresence(ref SetPresenceOptions options, object clientData, SetPresenceCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SetPresenceOptionsInternal optionsInternal = default(SetPresenceOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Presence_SetPresence(base.InnerHandle, ref optionsInternal, clientDataPointer, SetPresenceCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
