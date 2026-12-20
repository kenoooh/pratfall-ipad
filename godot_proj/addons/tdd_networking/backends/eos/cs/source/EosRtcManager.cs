using System;
using System.Collections.Generic;
using Epic.OnlineServices;
using Epic.OnlineServices.RTCAudio;

public class EosRtcManager
{
	public static EosNetworkVoiceDevice DefaultInputDevice;

	public static readonly List<EosNetworkVoiceDevice> InputDevices = new List<EosNetworkVoiceDevice>(16);

	public static void UpdateInputDevices(Action<List<EosNetworkVoiceDevice>> onComplete = null)
	{
		InputDevices.Clear();
		QueryInputDevicesInformationOptions queryOptions = default(QueryInputDevicesInformationOptions);
		EosManager.Platform.GetRTCInterface().GetAudioInterface().QueryInputDevicesInformation(ref queryOptions, null, delegate(ref OnQueryInputDevicesInformationCallbackInfo data)
		{
			if (data.ResultCode == Result.Success)
			{
				GetInputDevicesCountOptions options = default(GetInputDevicesCountOptions);
				uint inputDevicesCount = EosManager.Platform.GetRTCInterface().GetAudioInterface().GetInputDevicesCount(ref options);
				CopyInputDeviceInformationByIndexOptions options2 = default(CopyInputDeviceInformationByIndexOptions);
				for (uint num = 0u; num < inputDevicesCount; num++)
				{
					options2.DeviceIndex = num;
					if (EosManager.Platform.GetRTCInterface().GetAudioInterface().CopyInputDeviceInformationByIndex(ref options2, out var outInputDeviceInformation) == Result.Success && outInputDeviceInformation.HasValue)
					{
						EosNetworkVoiceDevice eosNetworkVoiceDevice = new EosNetworkVoiceDevice
						{
							DefaultDevice = outInputDeviceInformation.Value.DefaultDevice,
							DeviceName = outInputDeviceInformation.Value.DeviceName,
							DeviceId = outInputDeviceInformation.Value.DeviceId
						};
						if (eosNetworkVoiceDevice.DefaultDevice)
						{
							DefaultInputDevice = eosNetworkVoiceDevice;
						}
						InputDevices.Add(eosNetworkVoiceDevice);
					}
				}
				onComplete?.Invoke(InputDevices);
			}
			else
			{
				onComplete?.Invoke(InputDevices);
			}
		});
	}

	public static void SetInputDevice(EosNetworkVoiceDevice device, bool enableAec = true, Action<bool> onComplete = null)
	{
		SetInputDevice(device.DeviceId, enableAec, onComplete);
	}

	public static void SetInputDevice(Utf8String deviceId, bool enableAec = true, Action<bool> onComplete = null)
	{
		if (!(EosManager.LocalUser == null))
		{
			SetInputDeviceSettingsOptions options = new SetInputDeviceSettingsOptions
			{
				LocalUserId = EosManager.LocalUser,
				PlatformAEC = enableAec,
				RealDeviceId = deviceId
			};
			EosManager.Platform.GetRTCInterface().GetAudioInterface().SetInputDeviceSettings(ref options, null, delegate(ref OnSetInputDeviceSettingsCallbackInfo data)
			{
				onComplete?.Invoke(data.ResultCode == Result.Success);
			});
		}
	}

	public static string GetDeviceIdFromName(string deviceName)
	{
		if (InputDevices == null)
		{
			return null;
		}
		foreach (EosNetworkVoiceDevice device in InputDevices)
		{
			if (device.DeviceName == deviceName)
			{
				return device.DeviceId;
			}
		}
		return null;
	}
}
