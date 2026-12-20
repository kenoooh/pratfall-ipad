using System;

namespace Epic.OnlineServices.Friends;

public sealed class FriendsInterface : Handle
{
	public const int ACCEPTINVITE_API_LATEST = 1;

	public const int ADDNOTIFYBLOCKEDUSERSUPDATE_API_LATEST = 1;

	public const int ADDNOTIFYFRIENDSUPDATE_API_LATEST = 1;

	public const int GETBLOCKEDUSERATINDEX_API_LATEST = 1;

	public const int GETBLOCKEDUSERSCOUNT_API_LATEST = 1;

	public const int GETFRIENDATINDEX_API_LATEST = 1;

	public const int GETFRIENDSCOUNT_API_LATEST = 1;

	public const int GETSTATUS_API_LATEST = 1;

	public const int QUERYFRIENDS_API_LATEST = 1;

	public const int REJECTINVITE_API_LATEST = 1;

	public const int SENDINVITE_API_LATEST = 1;

	public FriendsInterface()
	{
	}

	public FriendsInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public void AcceptInvite(ref AcceptInviteOptions options, object clientData, OnAcceptInviteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AcceptInviteOptionsInternal optionsInternal = default(AcceptInviteOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Friends_AcceptInvite(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAcceptInviteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public ulong AddNotifyBlockedUsersUpdate(ref AddNotifyBlockedUsersUpdateOptions options, object clientData, OnBlockedUsersUpdateCallback blockedUsersUpdateHandler)
	{
		if (blockedUsersUpdateHandler == null)
		{
			throw new ArgumentNullException("blockedUsersUpdateHandler");
		}
		AddNotifyBlockedUsersUpdateOptionsInternal optionsInternal = default(AddNotifyBlockedUsersUpdateOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, blockedUsersUpdateHandler);
		ulong callResult = Bindings.EOS_Friends_AddNotifyBlockedUsersUpdate(base.InnerHandle, ref optionsInternal, clientDataPointer, OnBlockedUsersUpdateCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyFriendsUpdate(ref AddNotifyFriendsUpdateOptions options, object clientData, OnFriendsUpdateCallback friendsUpdateHandler)
	{
		if (friendsUpdateHandler == null)
		{
			throw new ArgumentNullException("friendsUpdateHandler");
		}
		AddNotifyFriendsUpdateOptionsInternal optionsInternal = default(AddNotifyFriendsUpdateOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, friendsUpdateHandler);
		ulong callResult = Bindings.EOS_Friends_AddNotifyFriendsUpdate(base.InnerHandle, ref optionsInternal, clientDataPointer, OnFriendsUpdateCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public EpicAccountId GetBlockedUserAtIndex(ref GetBlockedUserAtIndexOptions options)
	{
		GetBlockedUserAtIndexOptionsInternal optionsInternal = default(GetBlockedUserAtIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_Friends_GetBlockedUserAtIndex(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out EpicAccountId callResultReturn);
		return callResultReturn;
	}

	public int GetBlockedUsersCount(ref GetBlockedUsersCountOptions options)
	{
		GetBlockedUsersCountOptionsInternal optionsInternal = default(GetBlockedUsersCountOptionsInternal);
		optionsInternal.Set(ref options);
		int result = Bindings.EOS_Friends_GetBlockedUsersCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public EpicAccountId GetFriendAtIndex(ref GetFriendAtIndexOptions options)
	{
		GetFriendAtIndexOptionsInternal optionsInternal = default(GetFriendAtIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_Friends_GetFriendAtIndex(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out EpicAccountId callResultReturn);
		return callResultReturn;
	}

	public int GetFriendsCount(ref GetFriendsCountOptions options)
	{
		GetFriendsCountOptionsInternal optionsInternal = default(GetFriendsCountOptionsInternal);
		optionsInternal.Set(ref options);
		int result = Bindings.EOS_Friends_GetFriendsCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public FriendsStatus GetStatus(ref GetStatusOptions options)
	{
		GetStatusOptionsInternal optionsInternal = default(GetStatusOptionsInternal);
		optionsInternal.Set(ref options);
		FriendsStatus result = Bindings.EOS_Friends_GetStatus(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryFriends(ref QueryFriendsOptions options, object clientData, OnQueryFriendsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryFriendsOptionsInternal optionsInternal = default(QueryFriendsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Friends_QueryFriends(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryFriendsCallbackInternalImplementation.Delegate);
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
		Bindings.EOS_Friends_RejectInvite(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRejectInviteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyBlockedUsersUpdate(ulong notificationId)
	{
		Bindings.EOS_Friends_RemoveNotifyBlockedUsersUpdate(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyFriendsUpdate(ulong notificationId)
	{
		Bindings.EOS_Friends_RemoveNotifyFriendsUpdate(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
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
		Bindings.EOS_Friends_SendInvite(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSendInviteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
