using System;

namespace Epic.OnlineServices.RTCAudio;

public sealed class RTCAudioInterface : Handle
{
	public const int ADDNOTIFYAUDIOBEFORERENDER_API_LATEST = 1;

	public const int ADDNOTIFYAUDIOBEFORESEND_API_LATEST = 1;

	public const int ADDNOTIFYAUDIODEVICESCHANGED_API_LATEST = 1;

	public const int ADDNOTIFYAUDIOINPUTSTATE_API_LATEST = 1;

	public const int ADDNOTIFYAUDIOOUTPUTSTATE_API_LATEST = 1;

	public const int ADDNOTIFYPARTICIPANTUPDATED_API_LATEST = 1;

	public const int AUDIOBUFFER_API_LATEST = 1;

	public const int AUDIOINPUTDEVICEINFO_API_LATEST = 1;

	public const int AUDIOOUTPUTDEVICEINFO_API_LATEST = 1;

	public const int COPYINPUTDEVICEINFORMATIONBYINDEX_API_LATEST = 1;

	public const int COPYOUTPUTDEVICEINFORMATIONBYINDEX_API_LATEST = 1;

	public const int GETAUDIOINPUTDEVICEBYINDEX_API_LATEST = 1;

	public const int GETAUDIOINPUTDEVICESCOUNT_API_LATEST = 1;

	public const int GETAUDIOOUTPUTDEVICEBYINDEX_API_LATEST = 1;

	public const int GETAUDIOOUTPUTDEVICESCOUNT_API_LATEST = 1;

	public const int GETINPUTDEVICESCOUNT_API_LATEST = 1;

	public const int GETOUTPUTDEVICESCOUNT_API_LATEST = 1;

	public const int INPUTDEVICEINFORMATION_API_LATEST = 1;

	public const int OUTPUTDEVICEINFORMATION_API_LATEST = 1;

	public const int QUERYINPUTDEVICESINFORMATION_API_LATEST = 1;

	public const int QUERYOUTPUTDEVICESINFORMATION_API_LATEST = 1;

	public const int REGISTERPLATFORMAUDIOUSER_API_LATEST = 1;

	public const int REGISTERPLATFORMUSER_API_LATEST = 1;

	public const int SENDAUDIO_API_LATEST = 1;

	public const int SETAUDIOINPUTSETTINGS_API_LATEST = 1;

	public const int SETAUDIOOUTPUTSETTINGS_API_LATEST = 1;

	public const int SETINPUTDEVICESETTINGS_API_LATEST = 1;

	public const int SETOUTPUTDEVICESETTINGS_API_LATEST = 1;

	public const int UNREGISTERPLATFORMAUDIOUSER_API_LATEST = 1;

	public const int UNREGISTERPLATFORMUSER_API_LATEST = 1;

	public const int UPDATEPARTICIPANTVOLUME_API_LATEST = 1;

	public const int UPDATERECEIVINGVOLUME_API_LATEST = 1;

	public const int UPDATERECEIVING_API_LATEST = 1;

	public const int UPDATESENDINGVOLUME_API_LATEST = 1;

	public const int UPDATESENDING_API_LATEST = 1;

	public RTCAudioInterface()
	{
	}

	public RTCAudioInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public ulong AddNotifyAudioBeforeRender(ref AddNotifyAudioBeforeRenderOptions options, object clientData, OnAudioBeforeRenderCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyAudioBeforeRenderOptionsInternal optionsInternal = default(AddNotifyAudioBeforeRenderOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTCAudio_AddNotifyAudioBeforeRender(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAudioBeforeRenderCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyAudioBeforeSend(ref AddNotifyAudioBeforeSendOptions options, object clientData, OnAudioBeforeSendCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyAudioBeforeSendOptionsInternal optionsInternal = default(AddNotifyAudioBeforeSendOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTCAudio_AddNotifyAudioBeforeSend(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAudioBeforeSendCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyAudioDevicesChanged(ref AddNotifyAudioDevicesChangedOptions options, object clientData, OnAudioDevicesChangedCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyAudioDevicesChangedOptionsInternal optionsInternal = default(AddNotifyAudioDevicesChangedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTCAudio_AddNotifyAudioDevicesChanged(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAudioDevicesChangedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyAudioInputState(ref AddNotifyAudioInputStateOptions options, object clientData, OnAudioInputStateCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyAudioInputStateOptionsInternal optionsInternal = default(AddNotifyAudioInputStateOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTCAudio_AddNotifyAudioInputState(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAudioInputStateCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyAudioOutputState(ref AddNotifyAudioOutputStateOptions options, object clientData, OnAudioOutputStateCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		AddNotifyAudioOutputStateOptionsInternal optionsInternal = default(AddNotifyAudioOutputStateOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		ulong callResult = Bindings.EOS_RTCAudio_AddNotifyAudioOutputState(base.InnerHandle, ref optionsInternal, clientDataPointer, OnAudioOutputStateCallbackInternalImplementation.Delegate);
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
		ulong callResult = Bindings.EOS_RTCAudio_AddNotifyParticipantUpdated(base.InnerHandle, ref optionsInternal, clientDataPointer, OnParticipantUpdatedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result CopyInputDeviceInformationByIndex(ref CopyInputDeviceInformationByIndexOptions options, out InputDeviceInformation? outInputDeviceInformation)
	{
		CopyInputDeviceInformationByIndexOptionsInternal optionsInternal = default(CopyInputDeviceInformationByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outInputDeviceInformationPointer = IntPtr.Zero;
		Result result = Bindings.EOS_RTCAudio_CopyInputDeviceInformationByIndex(base.InnerHandle, ref optionsInternal, out outInputDeviceInformationPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<InputDeviceInformationInternal, InputDeviceInformation>(outInputDeviceInformationPointer, out outInputDeviceInformation);
		if (outInputDeviceInformationPointer != IntPtr.Zero)
		{
			Bindings.EOS_RTCAudio_InputDeviceInformation_Release(outInputDeviceInformationPointer);
		}
		return result;
	}

	public Result CopyOutputDeviceInformationByIndex(ref CopyOutputDeviceInformationByIndexOptions options, out OutputDeviceInformation? outOutputDeviceInformation)
	{
		CopyOutputDeviceInformationByIndexOptionsInternal optionsInternal = default(CopyOutputDeviceInformationByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outOutputDeviceInformationPointer = IntPtr.Zero;
		Result result = Bindings.EOS_RTCAudio_CopyOutputDeviceInformationByIndex(base.InnerHandle, ref optionsInternal, out outOutputDeviceInformationPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<OutputDeviceInformationInternal, OutputDeviceInformation>(outOutputDeviceInformationPointer, out outOutputDeviceInformation);
		if (outOutputDeviceInformationPointer != IntPtr.Zero)
		{
			Bindings.EOS_RTCAudio_OutputDeviceInformation_Release(outOutputDeviceInformationPointer);
		}
		return result;
	}

	public AudioInputDeviceInfo? GetAudioInputDeviceByIndex(ref GetAudioInputDeviceByIndexOptions options)
	{
		GetAudioInputDeviceByIndexOptionsInternal optionsInternal = default(GetAudioInputDeviceByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_RTCAudio_GetAudioInputDeviceByIndex(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<AudioInputDeviceInfoInternal, AudioInputDeviceInfo>(num, out AudioInputDeviceInfo? callResultReturn);
		return callResultReturn;
	}

	public uint GetAudioInputDevicesCount(ref GetAudioInputDevicesCountOptions options)
	{
		GetAudioInputDevicesCountOptionsInternal optionsInternal = default(GetAudioInputDevicesCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_RTCAudio_GetAudioInputDevicesCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public AudioOutputDeviceInfo? GetAudioOutputDeviceByIndex(ref GetAudioOutputDeviceByIndexOptions options)
	{
		GetAudioOutputDeviceByIndexOptionsInternal optionsInternal = default(GetAudioOutputDeviceByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_RTCAudio_GetAudioOutputDeviceByIndex(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<AudioOutputDeviceInfoInternal, AudioOutputDeviceInfo>(num, out AudioOutputDeviceInfo? callResultReturn);
		return callResultReturn;
	}

	public uint GetAudioOutputDevicesCount(ref GetAudioOutputDevicesCountOptions options)
	{
		GetAudioOutputDevicesCountOptionsInternal optionsInternal = default(GetAudioOutputDevicesCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_RTCAudio_GetAudioOutputDevicesCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetInputDevicesCount(ref GetInputDevicesCountOptions options)
	{
		GetInputDevicesCountOptionsInternal optionsInternal = default(GetInputDevicesCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_RTCAudio_GetInputDevicesCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public uint GetOutputDevicesCount(ref GetOutputDevicesCountOptions options)
	{
		GetOutputDevicesCountOptionsInternal optionsInternal = default(GetOutputDevicesCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_RTCAudio_GetOutputDevicesCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryInputDevicesInformation(ref QueryInputDevicesInformationOptions options, object clientData, OnQueryInputDevicesInformationCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryInputDevicesInformationOptionsInternal optionsInternal = default(QueryInputDevicesInformationOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_QueryInputDevicesInformation(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryInputDevicesInformationCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void QueryOutputDevicesInformation(ref QueryOutputDevicesInformationOptions options, object clientData, OnQueryOutputDevicesInformationCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryOutputDevicesInformationOptionsInternal optionsInternal = default(QueryOutputDevicesInformationOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_QueryOutputDevicesInformation(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryOutputDevicesInformationCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result RegisterPlatformAudioUser(ref RegisterPlatformAudioUserOptions options)
	{
		RegisterPlatformAudioUserOptionsInternal optionsInternal = default(RegisterPlatformAudioUserOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_RTCAudio_RegisterPlatformAudioUser(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void RegisterPlatformUser(ref RegisterPlatformUserOptions options, object clientData, OnRegisterPlatformUserCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		RegisterPlatformUserOptionsInternal optionsInternal = default(RegisterPlatformUserOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_RegisterPlatformUser(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRegisterPlatformUserCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyAudioBeforeRender(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioBeforeRender(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyAudioBeforeSend(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioBeforeSend(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyAudioDevicesChanged(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioDevicesChanged(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyAudioInputState(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioInputState(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyAudioOutputState(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioOutputState(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyParticipantUpdated(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyParticipantUpdated(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public Result SendAudio(ref SendAudioOptions options)
	{
		SendAudioOptionsInternal optionsInternal = default(SendAudioOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_RTCAudio_SendAudio(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetAudioInputSettings(ref SetAudioInputSettingsOptions options)
	{
		SetAudioInputSettingsOptionsInternal optionsInternal = default(SetAudioInputSettingsOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_RTCAudio_SetAudioInputSettings(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetAudioOutputSettings(ref SetAudioOutputSettingsOptions options)
	{
		SetAudioOutputSettingsOptionsInternal optionsInternal = default(SetAudioOutputSettingsOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_RTCAudio_SetAudioOutputSettings(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void SetInputDeviceSettings(ref SetInputDeviceSettingsOptions options, object clientData, OnSetInputDeviceSettingsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SetInputDeviceSettingsOptionsInternal optionsInternal = default(SetInputDeviceSettingsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_SetInputDeviceSettings(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSetInputDeviceSettingsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void SetOutputDeviceSettings(ref SetOutputDeviceSettingsOptions options, object clientData, OnSetOutputDeviceSettingsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SetOutputDeviceSettingsOptionsInternal optionsInternal = default(SetOutputDeviceSettingsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_SetOutputDeviceSettings(base.InnerHandle, ref optionsInternal, clientDataPointer, OnSetOutputDeviceSettingsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public Result UnregisterPlatformAudioUser(ref UnregisterPlatformAudioUserOptions options)
	{
		UnregisterPlatformAudioUserOptionsInternal optionsInternal = default(UnregisterPlatformAudioUserOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_RTCAudio_UnregisterPlatformAudioUser(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void UnregisterPlatformUser(ref UnregisterPlatformUserOptions options, object clientData, OnUnregisterPlatformUserCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UnregisterPlatformUserOptionsInternal optionsInternal = default(UnregisterPlatformUserOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_UnregisterPlatformUser(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUnregisterPlatformUserCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UpdateParticipantVolume(ref UpdateParticipantVolumeOptions options, object clientData, OnUpdateParticipantVolumeCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateParticipantVolumeOptionsInternal optionsInternal = default(UpdateParticipantVolumeOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_UpdateParticipantVolume(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateParticipantVolumeCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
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
		Bindings.EOS_RTCAudio_UpdateReceiving(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateReceivingCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UpdateReceivingVolume(ref UpdateReceivingVolumeOptions options, object clientData, OnUpdateReceivingVolumeCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateReceivingVolumeOptionsInternal optionsInternal = default(UpdateReceivingVolumeOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_UpdateReceivingVolume(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateReceivingVolumeCallbackInternalImplementation.Delegate);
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
		Bindings.EOS_RTCAudio_UpdateSending(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateSendingCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UpdateSendingVolume(ref UpdateSendingVolumeOptions options, object clientData, OnUpdateSendingVolumeCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateSendingVolumeOptionsInternal optionsInternal = default(UpdateSendingVolumeOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_RTCAudio_UpdateSendingVolume(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateSendingVolumeCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
