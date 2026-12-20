using System;

namespace Epic.OnlineServices.RTCAdmin;

public sealed class RTCAdminInterface : Handle
{
	public const int COPYUSERTOKENBYINDEX_API_LATEST = 2;

	public const int COPYUSERTOKENBYUSERID_API_LATEST = 2;

	public const int KICK_API_LATEST = 1;

	public const int QUERYJOINROOMTOKEN_API_LATEST = 2;

	public const int SETPARTICIPANTHARDMUTE_API_LATEST = 1;

	public const int USERTOKEN_API_LATEST = 1;

	public RTCAdminInterface()
	{
	}

	public RTCAdminInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyUserTokenByIndex(ref CopyUserTokenByIndexOptions options, out UserToken? outUserToken)
	{
		CopyUserTokenByIndexOptionsInternal optionsInternal = default(CopyUserTokenByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outUserTokenPointer = IntPtr.Zero;
		Result result = Bindings.EOS_RTCAdmin_CopyUserTokenByIndex(base.InnerHandle, ref optionsInternal, out outUserTokenPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<UserTokenInternal, UserToken>(outUserTokenPointer, out outUserToken);
		if (outUserTokenPointer != IntPtr.Zero)
		{
			Bindings.EOS_RTCAdmin_UserToken_Release(outUserTokenPointer);
		}
		return result;
	}

	public Result CopyUserTokenByUserId(ref CopyUserTokenByUserIdOptions options, out UserToken? outUserToken)
	{
		CopyUserTokenByUserIdOptionsInternal optionsInternal = default(CopyUserTokenByUserIdOptionsInternal);
		optionsInternal.Set(ref options);
		nint outUserTokenPointer = IntPtr.Zero;
		Result result = Bindings.EOS_RTCAdmin_CopyUserTokenByUserId(base.InnerHandle, ref optionsInternal, out outUserTokenPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<UserTokenInternal, UserToken>(outUserTokenPointer, out outUserToken);
		if (outUserTokenPointer != IntPtr.Zero)
		{
			Bindings.EOS_RTCAdmin_UserToken_Release(outUserTokenPointer);
		}
		return result;
	}

	public void Kick(ref KickOptions options, object clientData, OnKickCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		KickOptionsInternal optionsInternal = default(KickOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAdmin_Kick(base.InnerHandle, ref optionsInternal, clientDataPointer, OnKickCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryJoinRoomToken(ref QueryJoinRoomTokenOptions options, object clientData, OnQueryJoinRoomTokenCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryJoinRoomTokenOptionsInternal optionsInternal = default(QueryJoinRoomTokenOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAdmin_QueryJoinRoomToken(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryJoinRoomTokenCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void SetParticipantHardMute(ref SetParticipantHardMuteOptions options, object clientData, OnSetParticipantHardMuteCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SetParticipantHardMuteOptionsInternal optionsInternal = default(SetParticipantHardMuteOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAdmin_SetParticipantHardMute(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSetParticipantHardMuteCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
