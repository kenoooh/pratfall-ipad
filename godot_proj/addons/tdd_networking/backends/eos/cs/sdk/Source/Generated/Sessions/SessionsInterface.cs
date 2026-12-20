using System;

namespace Epic.OnlineServices.Sessions;

public sealed class SessionsInterface : Handle
{
	public const int ACTIVESESSION_COPYINFO_API_LATEST = 1;

	public const int ACTIVESESSION_GETREGISTEREDPLAYERBYINDEX_API_LATEST = 1;

	public const int ACTIVESESSION_GETREGISTEREDPLAYERCOUNT_API_LATEST = 1;

	public const int ACTIVESESSION_INFO_API_LATEST = 1;

	public const int ADDNOTIFYJOINSESSIONACCEPTED_API_LATEST = 1;

	public const int ADDNOTIFYLEAVESESSIONREQUESTED_API_LATEST = 1;

	public const int ADDNOTIFYSENDSESSIONNATIVEINVITEREQUESTED_API_LATEST = 1;

	public const int ADDNOTIFYSESSIONINVITEACCEPTED_API_LATEST = 1;

	public const int ADDNOTIFYSESSIONINVITERECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYSESSIONINVITEREJECTED_API_LATEST = 1;

	public const int ATTRIBUTEDATA_API_LATEST = 1;

	public const int COPYACTIVESESSIONHANDLE_API_LATEST = 1;

	public const int COPYSESSIONHANDLEBYINVITEID_API_LATEST = 1;

	public const int COPYSESSIONHANDLEBYUIEVENTID_API_LATEST = 1;

	public const int COPYSESSIONHANDLEFORPRESENCE_API_LATEST = 1;

	public const int CREATESESSIONMODIFICATION_API_LATEST = 5;

	public const int CREATESESSIONSEARCH_API_LATEST = 1;

	public const int DESTROYSESSION_API_LATEST = 1;

	public const int DUMPSESSIONSTATE_API_LATEST = 1;

	public const int ENDSESSION_API_LATEST = 1;

	public const int GETINVITECOUNT_API_LATEST = 1;

	public const int GETINVITEIDBYINDEX_API_LATEST = 1;

	public const int INVITEID_MAX_LENGTH = 64;

	public const int ISUSERINSESSION_API_LATEST = 1;

	public const int JOINSESSION_API_LATEST = 2;

	public const int MAXREGISTEREDPLAYERS = 1000;

	public const int MAX_SEARCH_RESULTS = 200;

	public const int QUERYINVITES_API_LATEST = 1;

	public const int REGISTERPLAYERS_API_LATEST = 3;

	public const int REJECTINVITE_API_LATEST = 1;

	public static readonly Utf8String SEARCH_BUCKET_ID = "bucket";

	public static readonly Utf8String SEARCH_EMPTY_SERVERS_ONLY = "emptyonly";

	public static readonly Utf8String SEARCH_MINSLOTSAVAILABLE = "minslotsavailable";

	public static readonly Utf8String SEARCH_NONEMPTY_SERVERS_ONLY = "nonemptyonly";

	public const int SENDINVITE_API_LATEST = 1;

	public const int SESSIONATTRIBUTEDATA_API_LATEST = 1;

	public const int SESSIONATTRIBUTE_API_LATEST = 1;

	public const int SESSIONDETAILS_ATTRIBUTE_API_LATEST = 1;

	public const int SESSIONDETAILS_COPYINFO_API_LATEST = 1;

	public const int SESSIONDETAILS_COPYSESSIONATTRIBUTEBYINDEX_API_LATEST = 1;

	public const int SESSIONDETAILS_COPYSESSIONATTRIBUTEBYKEY_API_LATEST = 1;

	public const int SESSIONDETAILS_GETSESSIONATTRIBUTECOUNT_API_LATEST = 1;

	public const int SESSIONDETAILS_INFO_API_LATEST = 2;

	public const int SESSIONDETAILS_SETTINGS_API_LATEST = 4;

	public const int SESSIONMODIFICATION_ADDATTRIBUTE_API_LATEST = 2;

	public const int SESSIONMODIFICATION_MAX_SESSIONIDOVERRIDE_LENGTH = 64;

	public const int SESSIONMODIFICATION_MAX_SESSION_ATTRIBUTES = 64;

	public const int SESSIONMODIFICATION_MAX_SESSION_ATTRIBUTE_LENGTH = 64;

	public const int SESSIONMODIFICATION_MIN_SESSIONIDOVERRIDE_LENGTH = 16;

	public const int SESSIONMODIFICATION_REMOVEATTRIBUTE_API_LATEST = 1;

	public const int SESSIONMODIFICATION_SETALLOWEDPLATFORMIDS_API_LATEST = 1;

	public const int SESSIONMODIFICATION_SETBUCKETID_API_LATEST = 1;

	public const int SESSIONMODIFICATION_SETHOSTADDRESS_API_LATEST = 1;

	public const int SESSIONMODIFICATION_SETINVITESALLOWED_API_LATEST = 1;

	public const int SESSIONMODIFICATION_SETJOININPROGRESSALLOWED_API_LATEST = 1;

	public const int SESSIONMODIFICATION_SETMAXPLAYERS_API_LATEST = 1;

	public const int SESSIONMODIFICATION_SETPERMISSIONLEVEL_API_LATEST = 1;

	public const int SESSIONSEARCH_COPYSEARCHRESULTBYINDEX_API_LATEST = 1;

	public const int SESSIONSEARCH_FIND_API_LATEST = 2;

	public const int SESSIONSEARCH_GETSEARCHRESULTCOUNT_API_LATEST = 1;

	public const int SESSIONSEARCH_REMOVEPARAMETER_API_LATEST = 1;

	public const int SESSIONSEARCH_SETMAXSEARCHRESULTS_API_LATEST = 1;

	public const int SESSIONSEARCH_SETPARAMETER_API_LATEST = 1;

	public const int SESSIONSEARCH_SETSESSIONID_API_LATEST = 1;

	public const int SESSIONSEARCH_SETTARGETUSERID_API_LATEST = 1;

	public const int STARTSESSION_API_LATEST = 1;

	public const int UNREGISTERPLAYERS_API_LATEST = 2;

	public const int UPDATESESSIONMODIFICATION_API_LATEST = 1;

	public const int UPDATESESSION_API_LATEST = 1;

	public SessionsInterface()
	{
	}

	public SessionsInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyJoinSessionAccepted(ref AddNotifyJoinSessionAcceptedOptions options, object clientData, OnJoinSessionAcceptedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyJoinSessionAcceptedOptionsInternal optionsInternal = default(AddNotifyJoinSessionAcceptedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Sessions_AddNotifyJoinSessionAccepted(base.InnerHandle, ref optionsInternal, clientDataPointer, OnJoinSessionAcceptedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyLeaveSessionRequested(ref AddNotifyLeaveSessionRequestedOptions options, object clientData, OnLeaveSessionRequestedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyLeaveSessionRequestedOptionsInternal optionsInternal = default(AddNotifyLeaveSessionRequestedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Sessions_AddNotifyLeaveSessionRequested(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLeaveSessionRequestedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifySendSessionNativeInviteRequested(ref AddNotifySendSessionNativeInviteRequestedOptions options, object clientData, OnSendSessionNativeInviteRequestedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifySendSessionNativeInviteRequestedOptionsInternal optionsInternal = default(AddNotifySendSessionNativeInviteRequestedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Sessions_AddNotifySendSessionNativeInviteRequested(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSendSessionNativeInviteRequestedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifySessionInviteAccepted(ref AddNotifySessionInviteAcceptedOptions options, object clientData, OnSessionInviteAcceptedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifySessionInviteAcceptedOptionsInternal optionsInternal = default(AddNotifySessionInviteAcceptedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Sessions_AddNotifySessionInviteAccepted(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSessionInviteAcceptedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifySessionInviteReceived(ref AddNotifySessionInviteReceivedOptions options, object clientData, OnSessionInviteReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifySessionInviteReceivedOptionsInternal optionsInternal = default(AddNotifySessionInviteReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Sessions_AddNotifySessionInviteReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSessionInviteReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifySessionInviteRejected(ref AddNotifySessionInviteRejectedOptions options, object clientData, OnSessionInviteRejectedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifySessionInviteRejectedOptionsInternal optionsInternal = default(AddNotifySessionInviteRejectedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Sessions_AddNotifySessionInviteRejected(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSessionInviteRejectedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result CopyActiveSessionHandle(ref CopyActiveSessionHandleOptions options, out ActiveSession outSessionHandle)
	{
		CopyActiveSessionHandleOptionsInternal optionsInternal = default(CopyActiveSessionHandleOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Sessions_CopyActiveSessionHandle(base.InnerHandle, ref optionsInternal, out outSessionHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outSessionHandleInnerHandle, out outSessionHandle);
		return result;
	}

	public Result CopySessionHandleByInviteId(ref CopySessionHandleByInviteIdOptions options, out SessionDetails outSessionHandle)
	{
		CopySessionHandleByInviteIdOptionsInternal optionsInternal = default(CopySessionHandleByInviteIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Sessions_CopySessionHandleByInviteId(base.InnerHandle, ref optionsInternal, out outSessionHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outSessionHandleInnerHandle, out outSessionHandle);
		return result;
	}

	public Result CopySessionHandleByUiEventId(ref CopySessionHandleByUiEventIdOptions options, out SessionDetails outSessionHandle)
	{
		CopySessionHandleByUiEventIdOptionsInternal optionsInternal = default(CopySessionHandleByUiEventIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Sessions_CopySessionHandleByUiEventId(base.InnerHandle, ref optionsInternal, out outSessionHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outSessionHandleInnerHandle, out outSessionHandle);
		return result;
	}

	public Result CopySessionHandleForPresence(ref CopySessionHandleForPresenceOptions options, out SessionDetails outSessionHandle)
	{
		CopySessionHandleForPresenceOptionsInternal optionsInternal = default(CopySessionHandleForPresenceOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Sessions_CopySessionHandleForPresence(base.InnerHandle, ref optionsInternal, out outSessionHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outSessionHandleInnerHandle, out outSessionHandle);
		return result;
	}

	public Result CreateSessionModification(ref CreateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
	{
		CreateSessionModificationOptionsInternal optionsInternal = default(CreateSessionModificationOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionModificationHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Sessions_CreateSessionModification(base.InnerHandle, ref optionsInternal, out outSessionModificationHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outSessionModificationHandleInnerHandle, out outSessionModificationHandle);
		return result;
	}

	public Result CreateSessionSearch(ref CreateSessionSearchOptions options, out SessionSearch outSessionSearchHandle)
	{
		CreateSessionSearchOptionsInternal optionsInternal = default(CreateSessionSearchOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionSearchHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Sessions_CreateSessionSearch(base.InnerHandle, ref optionsInternal, out outSessionSearchHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outSessionSearchHandleInnerHandle, out outSessionSearchHandle);
		return result;
	}

	public void DestroySession(ref DestroySessionOptions options, object clientData, OnDestroySessionCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		DestroySessionOptionsInternal optionsInternal = default(DestroySessionOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_DestroySession(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDestroySessionCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result DumpSessionState(ref DumpSessionStateOptions options)
	{
		DumpSessionStateOptionsInternal optionsInternal = default(DumpSessionStateOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_Sessions_DumpSessionState(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void EndSession(ref EndSessionOptions options, object clientData, OnEndSessionCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		EndSessionOptionsInternal optionsInternal = default(EndSessionOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_EndSession(base.InnerHandle, ref optionsInternal, clientDataPointer, OnEndSessionCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public uint GetInviteCount(ref GetInviteCountOptions options)
	{
		GetInviteCountOptionsInternal optionsInternal = default(GetInviteCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Sessions_GetInviteCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
	{
		GetInviteIdByIndexOptionsInternal optionsInternal = default(GetInviteIdByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		int inOutBufferLength = 65;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Sessions_GetInviteIdByIndex(base.InnerHandle, ref optionsInternal, outBufferPointer, ref inOutBufferLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public Result IsUserInSession(ref IsUserInSessionOptions options)
	{
		IsUserInSessionOptionsInternal optionsInternal = default(IsUserInSessionOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_Sessions_IsUserInSession(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void JoinSession(ref JoinSessionOptions options, object clientData, OnJoinSessionCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		JoinSessionOptionsInternal optionsInternal = default(JoinSessionOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_JoinSession(base.InnerHandle, ref optionsInternal, clientDataPointer, OnJoinSessionCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryInvites(ref QueryInvitesOptions options, object clientData, OnQueryInvitesCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryInvitesOptionsInternal optionsInternal = default(QueryInvitesOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_QueryInvites(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryInvitesCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RegisterPlayers(ref RegisterPlayersOptions options, object clientData, OnRegisterPlayersCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		RegisterPlayersOptionsInternal optionsInternal = default(RegisterPlayersOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_RegisterPlayers(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRegisterPlayersCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		RejectInviteOptionsInternal optionsInternal = default(RejectInviteOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_RejectInvite(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRejectInviteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyJoinSessionAccepted(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifyJoinSessionAccepted(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLeaveSessionRequested(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifyLeaveSessionRequested(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifySendSessionNativeInviteRequested(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifySendSessionNativeInviteRequested(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifySessionInviteAccepted(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifySessionInviteAccepted(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifySessionInviteReceived(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifySessionInviteReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifySessionInviteRejected(ulong inId)
	{
		Bindings.EOS_Sessions_RemoveNotifySessionInviteRejected(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SendInviteOptionsInternal optionsInternal = default(SendInviteOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_SendInvite(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSendInviteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void StartSession(ref StartSessionOptions options, object clientData, OnStartSessionCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		StartSessionOptionsInternal optionsInternal = default(StartSessionOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_StartSession(base.InnerHandle, ref optionsInternal, clientDataPointer, OnStartSessionCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UnregisterPlayers(ref UnregisterPlayersOptions options, object clientData, OnUnregisterPlayersCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UnregisterPlayersOptionsInternal optionsInternal = default(UnregisterPlayersOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_UnregisterPlayers(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUnregisterPlayersCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UpdateSession(ref UpdateSessionOptions options, object clientData, OnUpdateSessionCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateSessionOptionsInternal optionsInternal = default(UpdateSessionOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sessions_UpdateSession(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateSessionCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result UpdateSessionModification(ref UpdateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
	{
		UpdateSessionModificationOptionsInternal optionsInternal = default(UpdateSessionModificationOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionModificationHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Sessions_UpdateSessionModification(base.InnerHandle, ref optionsInternal, out outSessionModificationHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outSessionModificationHandleInnerHandle, out outSessionModificationHandle);
		return result;
	}
}
