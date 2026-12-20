using System;

namespace Epic.OnlineServices.CustomInvites;

public sealed class CustomInvitesInterface : Handle
{
	public const int ACCEPTREQUESTTOJOIN_API_LATEST = 1;

	public const int ADDNOTIFYCUSTOMINVITEACCEPTED_API_LATEST = 1;

	public const int ADDNOTIFYCUSTOMINVITERECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYCUSTOMINVITEREJECTED_API_LATEST = 1;

	public const int ADDNOTIFYREQUESTTOJOINACCEPTED_API_LATEST = 1;

	public const int ADDNOTIFYREQUESTTOJOINRECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYREQUESTTOJOINREJECTED_API_LATEST = 1;

	public const int ADDNOTIFYREQUESTTOJOINRESPONSERECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYSENDCUSTOMNATIVEINVITEREQUESTED_API_LATEST = 1;

	public const int DISABLEREQUESTTOJOIN_API_LATEST = 1;

	public const int FINALIZEINVITE_API_LATEST = 1;

	public const int MAX_PAYLOAD_LENGTH = 500;

	public const int REJECTREQUESTTOJOIN_API_LATEST = 1;

	public const int SENDCUSTOMINVITE_API_LATEST = 1;

	public const int SENDREQUESTTOJOIN_API_LATEST = 1;

	public const int SETCUSTOMINVITE_API_LATEST = 1;

	public CustomInvitesInterface()
	{
	}

	public CustomInvitesInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public void AcceptRequestToJoin(ref AcceptRequestToJoinOptions options, object clientData, OnAcceptRequestToJoinCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AcceptRequestToJoinOptionsInternal optionsInternal = default(AcceptRequestToJoinOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_CustomInvites_AcceptRequestToJoin(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAcceptRequestToJoinCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public ulong AddNotifyCustomInviteAccepted(ref AddNotifyCustomInviteAcceptedOptions options, object clientData, OnCustomInviteAcceptedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyCustomInviteAcceptedOptionsInternal optionsInternal = default(AddNotifyCustomInviteAcceptedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_CustomInvites_AddNotifyCustomInviteAccepted(base.InnerHandle, ref optionsInternal, clientDataPointer, OnCustomInviteAcceptedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyCustomInviteReceived(ref AddNotifyCustomInviteReceivedOptions options, object clientData, OnCustomInviteReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyCustomInviteReceivedOptionsInternal optionsInternal = default(AddNotifyCustomInviteReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_CustomInvites_AddNotifyCustomInviteReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnCustomInviteReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyCustomInviteRejected(ref AddNotifyCustomInviteRejectedOptions options, object clientData, OnCustomInviteRejectedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyCustomInviteRejectedOptionsInternal optionsInternal = default(AddNotifyCustomInviteRejectedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_CustomInvites_AddNotifyCustomInviteRejected(base.InnerHandle, ref optionsInternal, clientDataPointer, OnCustomInviteRejectedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyRequestToJoinAccepted(ref AddNotifyRequestToJoinAcceptedOptions options, object clientData, OnRequestToJoinAcceptedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyRequestToJoinAcceptedOptionsInternal optionsInternal = default(AddNotifyRequestToJoinAcceptedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinAccepted(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRequestToJoinAcceptedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyRequestToJoinReceived(ref AddNotifyRequestToJoinReceivedOptions options, object clientData, OnRequestToJoinReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyRequestToJoinReceivedOptionsInternal optionsInternal = default(AddNotifyRequestToJoinReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRequestToJoinReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyRequestToJoinRejected(ref AddNotifyRequestToJoinRejectedOptions options, object clientData, OnRequestToJoinRejectedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyRequestToJoinRejectedOptionsInternal optionsInternal = default(AddNotifyRequestToJoinRejectedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinRejected(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRequestToJoinRejectedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyRequestToJoinResponseReceived(ref AddNotifyRequestToJoinResponseReceivedOptions options, object clientData, OnRequestToJoinResponseReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyRequestToJoinResponseReceivedOptionsInternal optionsInternal = default(AddNotifyRequestToJoinResponseReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_CustomInvites_AddNotifyRequestToJoinResponseReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRequestToJoinResponseReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifySendCustomNativeInviteRequested(ref AddNotifySendCustomNativeInviteRequestedOptions options, object clientData, OnSendCustomNativeInviteRequestedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifySendCustomNativeInviteRequestedOptionsInternal optionsInternal = default(AddNotifySendCustomNativeInviteRequestedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_CustomInvites_AddNotifySendCustomNativeInviteRequested(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSendCustomNativeInviteRequestedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result DisableRequestToJoin(ref DisableRequestToJoinOptions options)
	{
		DisableRequestToJoinOptionsInternal optionsInternal = default(DisableRequestToJoinOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_CustomInvites_DisableRequestToJoin(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result FinalizeInvite(ref FinalizeInviteOptions options)
	{
		FinalizeInviteOptionsInternal optionsInternal = default(FinalizeInviteOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_CustomInvites_FinalizeInvite(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void RejectRequestToJoin(ref RejectRequestToJoinOptions options, object clientData, OnRejectRequestToJoinCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		RejectRequestToJoinOptionsInternal optionsInternal = default(RejectRequestToJoinOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_CustomInvites_RejectRequestToJoin(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRejectRequestToJoinCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyCustomInviteAccepted(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteAccepted(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyCustomInviteReceived(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyCustomInviteRejected(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyCustomInviteRejected(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyRequestToJoinAccepted(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinAccepted(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyRequestToJoinReceived(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyRequestToJoinRejected(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinRejected(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyRequestToJoinResponseReceived(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifyRequestToJoinResponseReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifySendCustomNativeInviteRequested(ulong inId)
	{
		Bindings.EOS_CustomInvites_RemoveNotifySendCustomNativeInviteRequested(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void SendCustomInvite(ref SendCustomInviteOptions options, object clientData, OnSendCustomInviteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SendCustomInviteOptionsInternal optionsInternal = default(SendCustomInviteOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_CustomInvites_SendCustomInvite(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSendCustomInviteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void SendRequestToJoin(ref SendRequestToJoinOptions options, object clientData, OnSendRequestToJoinCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SendRequestToJoinOptionsInternal optionsInternal = default(SendRequestToJoinOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_CustomInvites_SendRequestToJoin(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSendRequestToJoinCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result SetCustomInvite(ref SetCustomInviteOptions options)
	{
		SetCustomInviteOptionsInternal optionsInternal = default(SetCustomInviteOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_CustomInvites_SetCustomInvite(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}
}
