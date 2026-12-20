using System;

namespace Epic.OnlineServices.RTCData;

public sealed class RTCDataInterface : Handle
{
	public const int ADDNOTIFYDATARECEIVED_API_LATEST = 1;

	public const int ADDNOTIFYPARTICIPANTUPDATED_API_LATEST = 1;

	public const int MAX_PACKET_SIZE = 1170;

	public const int SENDDATA_API_LATEST = 1;

	public const int UPDATERECEIVING_API_LATEST = 1;

	public const int UPDATESENDING_API_LATEST = 1;

	public RTCDataInterface()
	{
	}

	public RTCDataInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyDataReceived(ref AddNotifyDataReceivedOptions options, object clientData, OnDataReceivedCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyDataReceivedOptionsInternal optionsInternal = default(AddNotifyDataReceivedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTCData_AddNotifyDataReceived(base.InnerHandle, ref optionsInternal, clientDataPointer, OnDataReceivedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyParticipantUpdatedOptionsInternal optionsInternal = default(AddNotifyParticipantUpdatedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTCData_AddNotifyParticipantUpdated(base.InnerHandle, ref optionsInternal, clientDataPointer, OnParticipantUpdatedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public void RemoveNotifyDataReceived(ulong notificationId)
	{
		Bindings.EOS_RTCData_RemoveNotifyDataReceived(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyParticipantUpdated(ulong notificationId)
	{
		Bindings.EOS_RTCData_RemoveNotifyParticipantUpdated(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public Result SendData(ref SendDataOptions options)
	{
		SendDataOptionsInternal optionsInternal = default(SendDataOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_RTCData_SendData(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateReceivingOptionsInternal optionsInternal = default(UpdateReceivingOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCData_UpdateReceiving(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateReceivingCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateSendingOptionsInternal optionsInternal = default(UpdateSendingOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCData_UpdateSending(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateSendingCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
