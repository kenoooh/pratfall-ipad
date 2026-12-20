using System;

namespace Epic.OnlineServices.Lobby;

public sealed class LobbyInterface : Handle
{
	public const int ADDNOTIFYJOINLOBBYACCEPTED_API_LATEST = 1;

	public const int ADDNOTIFYLEAVELOBBYREQUESTED_API_LATEST = 1;

	public const int ADDNOTIFYLOBBYINVITEACCEPTED_API_LATEST = 1;

	public const int ADDNOTIFYLOBBYINVITERECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYLOBBYINVITEREJECTED_API_LATEST = 1;

	public const int ADDNOTIFYLOBBYMEMBERSTATUSRECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYLOBBYMEMBERUPDATERECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYLOBBYUPDATERECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYRTCROOMCONNECTIONCHANGED_API_LATEST = 2;

	public const int ADDNOTIFYSENDLOBBYNATIVEINVITEREQUESTED_API_LATEST = 1;

	public const int ATTRIBUTEDATA_API_LATEST = 1;

	public const int ATTRIBUTE_API_LATEST = 1;

	public const int COPYLOBBYDETAILSHANDLEBYINVITEID_API_LATEST = 1;

	public const int COPYLOBBYDETAILSHANDLEBYUIEVENTID_API_LATEST = 1;

	public const int COPYLOBBYDETAILSHANDLE_API_LATEST = 1;

	public const int CREATELOBBYSEARCH_API_LATEST = 1;

	public const int CREATELOBBY_API_LATEST = 10;

	public const int DESTROYLOBBY_API_LATEST = 1;

	public const int GETCONNECTSTRING_API_LATEST = 1;

	public const int GETCONNECTSTRING_BUFFER_SIZE = 256;

	public const int GETINVITECOUNT_API_LATEST = 1;

	public const int GETINVITEIDBYINDEX_API_LATEST = 1;

	public const int GETRTCROOMNAME_API_LATEST = 1;

	public const int HARDMUTEMEMBER_API_LATEST = 1;

	public const int INVITEID_MAX_LENGTH = 64;

	public const int ISRTCROOMCONNECTED_API_LATEST = 1;

	public const int JOINLOBBYBYID_API_LATEST = 3;

	public const int JOINLOBBY_API_LATEST = 5;

	public const int JOINRTCROOM_API_LATEST = 1;

	public const int KICKMEMBER_API_LATEST = 1;

	public const int LEAVELOBBY_API_LATEST = 1;

	public const int LEAVERTCROOM_API_LATEST = 1;

	public const int LOBBYDETAILS_COPYATTRIBUTEBYINDEX_API_LATEST = 1;

	public const int LOBBYDETAILS_COPYATTRIBUTEBYKEY_API_LATEST = 1;

	public const int LOBBYDETAILS_COPYINFO_API_LATEST = 1;

	public const int LOBBYDETAILS_COPYMEMBERATTRIBUTEBYINDEX_API_LATEST = 1;

	public const int LOBBYDETAILS_COPYMEMBERATTRIBUTEBYKEY_API_LATEST = 1;

	public const int LOBBYDETAILS_COPYMEMBERINFO_API_LATEST = 1;

	public const int LOBBYDETAILS_GETATTRIBUTECOUNT_API_LATEST = 1;

	public const int LOBBYDETAILS_GETLOBBYOWNER_API_LATEST = 1;

	public const int LOBBYDETAILS_GETMEMBERATTRIBUTECOUNT_API_LATEST = 1;

	public const int LOBBYDETAILS_GETMEMBERBYINDEX_API_LATEST = 1;

	public const int LOBBYDETAILS_GETMEMBERCOUNT_API_LATEST = 1;

	public const int LOBBYDETAILS_INFO_API_LATEST = 3;

	public const int LOBBYDETAILS_MEMBERINFO_API_LATEST = 1;

	public const int LOBBYMODIFICATION_ADDATTRIBUTE_API_LATEST = 2;

	public const int LOBBYMODIFICATION_ADDMEMBERATTRIBUTE_API_LATEST = 2;

	public const int LOBBYMODIFICATION_MAX_ATTRIBUTES = 64;

	public const int LOBBYMODIFICATION_MAX_ATTRIBUTE_LENGTH = 64;

	public const int LOBBYMODIFICATION_REMOVEATTRIBUTE_API_LATEST = 1;

	public const int LOBBYMODIFICATION_REMOVEMEMBERATTRIBUTE_API_LATEST = 1;

	public const int LOBBYMODIFICATION_SETALLOWEDPLATFORMIDS_API_LATEST = 1;

	public const int LOBBYMODIFICATION_SETBUCKETID_API_LATEST = 1;

	public const int LOBBYMODIFICATION_SETINVITESALLOWED_API_LATEST = 1;

	public const int LOBBYMODIFICATION_SETMAXMEMBERS_API_LATEST = 1;

	public const int LOBBYMODIFICATION_SETPERMISSIONLEVEL_API_LATEST = 1;

	public const int LOBBYSEARCH_COPYSEARCHRESULTBYINDEX_API_LATEST = 1;

	public const int LOBBYSEARCH_FIND_API_LATEST = 1;

	public const int LOBBYSEARCH_GETSEARCHRESULTCOUNT_API_LATEST = 1;

	public const int LOBBYSEARCH_REMOVEPARAMETER_API_LATEST = 1;

	public const int LOBBYSEARCH_SETLOBBYID_API_LATEST = 1;

	public const int LOBBYSEARCH_SETMAXRESULTS_API_LATEST = 1;

	public const int LOBBYSEARCH_SETPARAMETER_API_LATEST = 1;

	public const int LOBBYSEARCH_SETTARGETUSERID_API_LATEST = 1;

	public const int LOCALRTCOPTIONS_API_LATEST = 2;

	public const int MAX_LOBBIES = 16;

	public const int MAX_LOBBYIDOVERRIDE_LENGTH = 60;

	public const int MAX_LOBBY_MEMBERS = 64;

	public const int MAX_SEARCH_RESULTS = 200;

	public const int MIN_LOBBYIDOVERRIDE_LENGTH = 4;

	public const int PARSECONNECTSTRING_API_LATEST = 1;

	public const int PARSECONNECTSTRING_BUFFER_SIZE = 256;

	public const int PROMOTEMEMBER_API_LATEST = 1;

	public const int QUERYINVITES_API_LATEST = 1;

	public const int REJECTINVITE_API_LATEST = 1;

	public static readonly Utf8String SEARCH_BUCKET_ID = "bucket";

	public static readonly Utf8String SEARCH_MINCURRENTMEMBERS = "mincurrentmembers";

	public static readonly Utf8String SEARCH_MINSLOTSAVAILABLE = "minslotsavailable";

	public const int SENDINVITE_API_LATEST = 1;

	public const int UPDATELOBBYMODIFICATION_API_LATEST = 1;

	public const int UPDATELOBBY_API_LATEST = 1;

	public LobbyInterface()
	{
	}

	public LobbyInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyJoinLobbyAccepted(ref AddNotifyJoinLobbyAcceptedOptions options, object clientData, OnJoinLobbyAcceptedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyJoinLobbyAcceptedOptionsInternal optionsInternal = default(AddNotifyJoinLobbyAcceptedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyJoinLobbyAccepted(base.InnerHandle, ref optionsInternal, clientDataPointer, OnJoinLobbyAcceptedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyLeaveLobbyRequested(ref AddNotifyLeaveLobbyRequestedOptions options, object clientData, OnLeaveLobbyRequestedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyLeaveLobbyRequestedOptionsInternal optionsInternal = default(AddNotifyLeaveLobbyRequestedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyLeaveLobbyRequested(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLeaveLobbyRequestedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyLobbyInviteAccepted(ref AddNotifyLobbyInviteAcceptedOptions options, object clientData, OnLobbyInviteAcceptedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyLobbyInviteAcceptedOptionsInternal optionsInternal = default(AddNotifyLobbyInviteAcceptedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyLobbyInviteAccepted(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLobbyInviteAcceptedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyLobbyInviteReceived(ref AddNotifyLobbyInviteReceivedOptions options, object clientData, OnLobbyInviteReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyLobbyInviteReceivedOptionsInternal optionsInternal = default(AddNotifyLobbyInviteReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyLobbyInviteReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLobbyInviteReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyLobbyInviteRejected(ref AddNotifyLobbyInviteRejectedOptions options, object clientData, OnLobbyInviteRejectedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyLobbyInviteRejectedOptionsInternal optionsInternal = default(AddNotifyLobbyInviteRejectedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyLobbyInviteRejected(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLobbyInviteRejectedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyLobbyMemberStatusReceived(ref AddNotifyLobbyMemberStatusReceivedOptions options, object clientData, OnLobbyMemberStatusReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyLobbyMemberStatusReceivedOptionsInternal optionsInternal = default(AddNotifyLobbyMemberStatusReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyLobbyMemberStatusReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLobbyMemberStatusReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyLobbyMemberUpdateReceived(ref AddNotifyLobbyMemberUpdateReceivedOptions options, object clientData, OnLobbyMemberUpdateReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyLobbyMemberUpdateReceivedOptionsInternal optionsInternal = default(AddNotifyLobbyMemberUpdateReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyLobbyMemberUpdateReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLobbyMemberUpdateReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyLobbyUpdateReceived(ref AddNotifyLobbyUpdateReceivedOptions options, object clientData, OnLobbyUpdateReceivedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyLobbyUpdateReceivedOptionsInternal optionsInternal = default(AddNotifyLobbyUpdateReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyLobbyUpdateReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLobbyUpdateReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyRTCRoomConnectionChanged(ref AddNotifyRTCRoomConnectionChangedOptions options, object clientData, OnRTCRoomConnectionChangedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyRTCRoomConnectionChangedOptionsInternal optionsInternal = default(AddNotifyRTCRoomConnectionChangedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifyRTCRoomConnectionChanged(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRTCRoomConnectionChangedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifySendLobbyNativeInviteRequested(ref AddNotifySendLobbyNativeInviteRequestedOptions options, object clientData, OnSendLobbyNativeInviteRequestedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifySendLobbyNativeInviteRequestedOptionsInternal optionsInternal = default(AddNotifySendLobbyNativeInviteRequestedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_Lobby_AddNotifySendLobbyNativeInviteRequested(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSendLobbyNativeInviteRequestedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result CopyLobbyDetailsHandle(ref CopyLobbyDetailsHandleOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		CopyLobbyDetailsHandleOptionsInternal optionsInternal = default(CopyLobbyDetailsHandleOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLobbyDetailsHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandle(base.InnerHandle, ref optionsInternal, out outLobbyDetailsHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outLobbyDetailsHandleInnerHandle, out outLobbyDetailsHandle);
		return result;
	}

	public Result CopyLobbyDetailsHandleByInviteId(ref CopyLobbyDetailsHandleByInviteIdOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		CopyLobbyDetailsHandleByInviteIdOptionsInternal optionsInternal = default(CopyLobbyDetailsHandleByInviteIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLobbyDetailsHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandleByInviteId(base.InnerHandle, ref optionsInternal, out outLobbyDetailsHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outLobbyDetailsHandleInnerHandle, out outLobbyDetailsHandle);
		return result;
	}

	public Result CopyLobbyDetailsHandleByUiEventId(ref CopyLobbyDetailsHandleByUiEventIdOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		CopyLobbyDetailsHandleByUiEventIdOptionsInternal optionsInternal = default(CopyLobbyDetailsHandleByUiEventIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLobbyDetailsHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Lobby_CopyLobbyDetailsHandleByUiEventId(base.InnerHandle, ref optionsInternal, out outLobbyDetailsHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outLobbyDetailsHandleInnerHandle, out outLobbyDetailsHandle);
		return result;
	}

	public void CreateLobby(ref CreateLobbyOptions options, object clientData, OnCreateLobbyCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		CreateLobbyOptionsInternal optionsInternal = default(CreateLobbyOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_CreateLobby(base.InnerHandle, ref optionsInternal, clientDataPointer, OnCreateLobbyCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result CreateLobbySearch(ref CreateLobbySearchOptions options, out LobbySearch outLobbySearchHandle)
	{
		CreateLobbySearchOptionsInternal optionsInternal = default(CreateLobbySearchOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLobbySearchHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Lobby_CreateLobbySearch(base.InnerHandle, ref optionsInternal, out outLobbySearchHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outLobbySearchHandleInnerHandle, out outLobbySearchHandle);
		return result;
	}

	public void DestroyLobby(ref DestroyLobbyOptions options, object clientData, OnDestroyLobbyCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		DestroyLobbyOptionsInternal optionsInternal = default(DestroyLobbyOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_DestroyLobby(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDestroyLobbyCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result GetConnectString(ref GetConnectStringOptions options, out Utf8String outBuffer)
	{
		GetConnectStringOptionsInternal optionsInternal = default(GetConnectStringOptionsInternal);
		optionsInternal.Set(ref options);
		uint inOutBufferLength = 256u;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Lobby_GetConnectString(base.InnerHandle, ref optionsInternal, outBufferPointer, ref inOutBufferLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public uint GetInviteCount(ref GetInviteCountOptions options)
	{
		GetInviteCountOptionsInternal optionsInternal = default(GetInviteCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Lobby_GetInviteCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
	{
		GetInviteIdByIndexOptionsInternal optionsInternal = default(GetInviteIdByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		int inOutBufferLength = 65;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Lobby_GetInviteIdByIndex(base.InnerHandle, ref optionsInternal, outBufferPointer, ref inOutBufferLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public Result GetRTCRoomName(ref GetRTCRoomNameOptions options, out Utf8String outBuffer)
	{
		GetRTCRoomNameOptionsInternal optionsInternal = default(GetRTCRoomNameOptionsInternal);
		optionsInternal.Set(ref options);
		uint inOutBufferLength = 256u;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Lobby_GetRTCRoomName(base.InnerHandle, ref optionsInternal, outBufferPointer, ref inOutBufferLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public void HardMuteMember(ref HardMuteMemberOptions options, object clientData, OnHardMuteMemberCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		HardMuteMemberOptionsInternal optionsInternal = default(HardMuteMemberOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_HardMuteMember(base.InnerHandle, ref optionsInternal, clientDataPointer, OnHardMuteMemberCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result IsRTCRoomConnected(ref IsRTCRoomConnectedOptions options, out bool outIsConnected)
	{
		IsRTCRoomConnectedOptionsInternal optionsInternal = default(IsRTCRoomConnectedOptionsInternal);
		optionsInternal.Set(ref options);
		int outIsConnectedInt = 0;
		Result result = Bindings.EOS_Lobby_IsRTCRoomConnected(base.InnerHandle, ref optionsInternal, out outIsConnectedInt);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outIsConnectedInt, out outIsConnected);
		return result;
	}

	public void JoinLobby(ref JoinLobbyOptions options, object clientData, OnJoinLobbyCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		JoinLobbyOptionsInternal optionsInternal = default(JoinLobbyOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_JoinLobby(base.InnerHandle, ref optionsInternal, clientDataPointer, OnJoinLobbyCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void JoinLobbyById(ref JoinLobbyByIdOptions options, object clientData, OnJoinLobbyByIdCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		JoinLobbyByIdOptionsInternal optionsInternal = default(JoinLobbyByIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_JoinLobbyById(base.InnerHandle, ref optionsInternal, clientDataPointer, OnJoinLobbyByIdCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void JoinRTCRoom(ref JoinRTCRoomOptions options, object clientData, OnJoinRTCRoomCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		JoinRTCRoomOptionsInternal optionsInternal = default(JoinRTCRoomOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_JoinRTCRoom(base.InnerHandle, ref optionsInternal, clientDataPointer, OnJoinRTCRoomCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void KickMember(ref KickMemberOptions options, object clientData, OnKickMemberCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		KickMemberOptionsInternal optionsInternal = default(KickMemberOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_KickMember(base.InnerHandle, ref optionsInternal, clientDataPointer, OnKickMemberCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void LeaveLobby(ref LeaveLobbyOptions options, object clientData, OnLeaveLobbyCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		LeaveLobbyOptionsInternal optionsInternal = default(LeaveLobbyOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_LeaveLobby(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLeaveLobbyCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void LeaveRTCRoom(ref LeaveRTCRoomOptions options, object clientData, OnLeaveRTCRoomCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		LeaveRTCRoomOptionsInternal optionsInternal = default(LeaveRTCRoomOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_LeaveRTCRoom(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLeaveRTCRoomCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result ParseConnectString(ref ParseConnectStringOptions options, out Utf8String outBuffer)
	{
		ParseConnectStringOptionsInternal optionsInternal = default(ParseConnectStringOptionsInternal);
		optionsInternal.Set(ref options);
		uint inOutBufferLength = 256u;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Lobby_ParseConnectString(base.InnerHandle, ref optionsInternal, outBufferPointer, ref inOutBufferLength);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public void PromoteMember(ref PromoteMemberOptions options, object clientData, OnPromoteMemberCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		PromoteMemberOptionsInternal optionsInternal = default(PromoteMemberOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_PromoteMember(base.InnerHandle, ref optionsInternal, clientDataPointer, OnPromoteMemberCallbackInternalImplementation.Delegate);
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
		Bindings.EOS_Lobby_QueryInvites(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryInvitesCallbackInternalImplementation.Delegate);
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
		Bindings.EOS_Lobby_RejectInvite(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRejectInviteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyJoinLobbyAccepted(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyJoinLobbyAccepted(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLeaveLobbyRequested(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLeaveLobbyRequested(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLobbyInviteAccepted(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyInviteAccepted(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLobbyInviteReceived(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyInviteReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLobbyInviteRejected(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyInviteRejected(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLobbyMemberStatusReceived(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyMemberStatusReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLobbyMemberUpdateReceived(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyMemberUpdateReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyLobbyUpdateReceived(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyLobbyUpdateReceived(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifyRTCRoomConnectionChanged(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifyRTCRoomConnectionChanged(base.InnerHandle, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	public void RemoveNotifySendLobbyNativeInviteRequested(ulong inId)
	{
		Bindings.EOS_Lobby_RemoveNotifySendLobbyNativeInviteRequested(base.InnerHandle, inId);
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
		Bindings.EOS_Lobby_SendInvite(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSendInviteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UpdateLobby(ref UpdateLobbyOptions options, object clientData, OnUpdateLobbyCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateLobbyOptionsInternal optionsInternal = default(UpdateLobbyOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Lobby_UpdateLobby(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateLobbyCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result UpdateLobbyModification(ref UpdateLobbyModificationOptions options, out LobbyModification outLobbyModificationHandle)
	{
		UpdateLobbyModificationOptionsInternal optionsInternal = default(UpdateLobbyModificationOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLobbyModificationHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_Lobby_UpdateLobbyModification(base.InnerHandle, ref optionsInternal, out outLobbyModificationHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outLobbyModificationHandleInnerHandle, out outLobbyModificationHandle);
		return result;
	}
}
