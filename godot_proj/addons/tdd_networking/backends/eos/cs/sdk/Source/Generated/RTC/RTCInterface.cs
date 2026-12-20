using System;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.RTCData;

namespace Epic.OnlineServices.RTC;

public sealed class RTCInterface : Handle
{
	public const int ADDNOTIFYDISCONNECTED_API_LATEST = 1;

	public const int ADDNOTIFYPARTICIPANTSTATUSCHANGED_API_LATEST = 1;

	public const int ADDNOTIFYROOMBEFOREJOIN_API_LATEST = 1;

	public const int ADDNOTIFYROOMSTATISTICSUPDATED_API_LATEST = 1;

	public const int BLOCKPARTICIPANT_API_LATEST = 1;

	public const int JOINROOM_API_LATEST = 1;

	public const int LEAVEROOM_API_LATEST = 1;

	public const int OPTION_API_LATEST = 1;

	public const int OPTION_KEY_MAXCHARCOUNT = 256;

	public const int OPTION_VALUE_MAXCHARCOUNT = 256;

	public const int PARTICIPANTMETADATA_API_LATEST = 1;

	public const int PARTICIPANTMETADATA_KEY_MAXCHARCOUNT = 256;

	public const int PARTICIPANTMETADATA_VALUE_MAXCHARCOUNT = 256;

	public const int SETROOMSETTING_API_LATEST = 1;

	public const int SETSETTING_API_LATEST = 1;

	public RTCInterface()
	{
	}

	public RTCInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyDisconnected(ref AddNotifyDisconnectedOptions options, object clientData, OnDisconnectedCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyDisconnectedOptionsInternal optionsInternal = default(AddNotifyDisconnectedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTC_AddNotifyDisconnected(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDisconnectedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyParticipantStatusChanged(ref AddNotifyParticipantStatusChangedOptions options, object clientData, OnParticipantStatusChangedCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyParticipantStatusChangedOptionsInternal optionsInternal = default(AddNotifyParticipantStatusChangedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTC_AddNotifyParticipantStatusChanged(base.InnerHandle, ref optionsInternal, clientDataPointer, OnParticipantStatusChangedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyRoomBeforeJoin(ref AddNotifyRoomBeforeJoinOptions options, object clientData, OnRoomBeforeJoinCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyRoomBeforeJoinOptionsInternal optionsInternal = default(AddNotifyRoomBeforeJoinOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTC_AddNotifyRoomBeforeJoin(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRoomBeforeJoinCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyRoomStatisticsUpdated(ref AddNotifyRoomStatisticsUpdatedOptions options, object clientData, OnRoomStatisticsUpdatedCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyRoomStatisticsUpdatedOptionsInternal optionsInternal = default(AddNotifyRoomStatisticsUpdatedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTC_AddNotifyRoomStatisticsUpdated(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRoomStatisticsUpdatedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public void BlockParticipant(ref BlockParticipantOptions options, object clientData, OnBlockParticipantCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		BlockParticipantOptionsInternal optionsInternal = default(BlockParticipantOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTC_BlockParticipant(base.InnerHandle, ref optionsInternal, clientDataPointer, OnBlockParticipantCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public RTCAudioInterface GetAudioInterface()
	{
		Helper.Get(Bindings.EOS_RTC_GetAudioInterface(base.InnerHandle), out RTCAudioInterface callResultReturn);
		return callResultReturn;
	}

	public RTCDataInterface GetDataInterface()
	{
		Helper.Get(Bindings.EOS_RTC_GetDataInterface(base.InnerHandle), out RTCDataInterface callResultReturn);
		return callResultReturn;
	}

	public void JoinRoom(ref JoinRoomOptions options, object clientData, OnJoinRoomCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		JoinRoomOptionsInternal optionsInternal = default(JoinRoomOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTC_JoinRoom(base.InnerHandle, ref optionsInternal, clientDataPointer, OnJoinRoomCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void LeaveRoom(ref LeaveRoomOptions options, object clientData, OnLeaveRoomCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		LeaveRoomOptionsInternal optionsInternal = default(LeaveRoomOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTC_LeaveRoom(base.InnerHandle, ref optionsInternal, clientDataPointer, OnLeaveRoomCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyDisconnected(ulong notificationId)
	{
		Bindings.EOS_RTC_RemoveNotifyDisconnected(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyParticipantStatusChanged(ulong notificationId)
	{
		Bindings.EOS_RTC_RemoveNotifyParticipantStatusChanged(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyRoomBeforeJoin(ulong notificationId)
	{
		Bindings.EOS_RTC_RemoveNotifyRoomBeforeJoin(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyRoomStatisticsUpdated(ulong notificationId)
	{
		Bindings.EOS_RTC_RemoveNotifyRoomStatisticsUpdated(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public Result SetRoomSetting(ref SetRoomSettingOptions options)
	{
		SetRoomSettingOptionsInternal optionsInternal = default(SetRoomSettingOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_RTC_SetRoomSetting(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetSetting(ref SetSettingOptions options)
	{
		SetSettingOptionsInternal optionsInternal = default(SetSettingOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_RTC_SetSetting(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}
}
