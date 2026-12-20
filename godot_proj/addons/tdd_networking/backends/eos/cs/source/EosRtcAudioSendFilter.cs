#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Epic.OnlineServices;

public static class EosRtcAudioSendFilter
{
	private struct AddNotifyAudioBeforeSendOptionsNative
	{
		public int ApiVersion;

		public nint LocalUserId;

		public nint RoomName;
	}

	private struct AudioBeforeSendCallbackInfoNative
	{
		public nint ClientData;

		public nint LocalUserId;

		public nint RoomName;

		public nint Buffer;
	}

	private struct AudioBufferNative
	{
		public int ApiVersion;

		public nint Frames;

		public uint FramesCount;

		public uint SampleRate;

		public uint Channels;
	}

	private static ulong _notificationId;

	private static volatile INetworkVoiceSendProcessor _processor;

	public static bool HasProcessor => _processor != null;

	public static bool IsRegistered => _notificationId != 0;

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "EOS_RTCAudio_AddNotifyAudioBeforeSend")]
	private unsafe static extern ulong AddNotifyAudioBeforeSend(nint handle, ref AddNotifyAudioBeforeSendOptionsNative options, nint clientData, delegate* unmanaged[Cdecl]<AudioBeforeSendCallbackInfoNative*, void> callback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "EOS_RTCAudio_RemoveNotifyAudioBeforeSend")]
	private static extern void RemoveNotifyAudioBeforeSend(nint handle, ulong notificationId);

	public static void SetProcessor(INetworkVoiceSendProcessor processor)
	{
		_processor = processor;
	}

	public static void Refresh()
	{
		if (_processor != null)
		{
			Register();
		}
		else
		{
			Unregister();
		}
	}

	public unsafe static bool Register()
	{
		if (_notificationId != 0L)
		{
			return true;
		}
		if (!EosManager.Config.IsRtcEnabled || EosManager.LocalUser == null)
		{
			return false;
		}
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId, logError: false);
		if (roomName == null)
		{
			return false;
		}
		nint roomNamePtr = Marshal.StringToCoTaskMemUTF8(roomName.ToString());
		try
		{
			AddNotifyAudioBeforeSendOptionsNative options = new AddNotifyAudioBeforeSendOptionsNative
			{
				ApiVersion = 1,
				LocalUserId = EosManager.LocalUser.InnerHandle,
				RoomName = roomNamePtr
			};
			_notificationId = AddNotifyAudioBeforeSend(GetAudioInterfaceHandle(), ref options, IntPtr.Zero, (delegate* unmanaged[Cdecl]<AudioBeforeSendCallbackInfoNative*, void>)(&OnAudioBeforeSend));
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			_notificationId = 0uL;
		}
		finally
		{
			Marshal.FreeCoTaskMem(roomNamePtr);
		}
		return _notificationId != 0;
	}

	public static void Unregister()
	{
		if (_notificationId != 0L)
		{
			try
			{
				RemoveNotifyAudioBeforeSend(GetAudioInterfaceHandle(), _notificationId);
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			_notificationId = 0uL;
		}
	}

	private static nint GetAudioInterfaceHandle()
	{
		return EosManager.Platform.GetRTCInterface().GetAudioInterface().InnerHandle;
	}

	[UnmanagedCallersOnly(CallConvs = new Type[] { typeof(CallConvCdecl) })]
	private unsafe static void OnAudioBeforeSend(AudioBeforeSendCallbackInfoNative* data)
	{
		if (data == null || data->Buffer == IntPtr.Zero)
		{
			return;
		}
		AudioBufferNative* buffer = (AudioBufferNative*)data->Buffer;
		if (buffer->Frames == IntPtr.Zero)
		{
			return;
		}
		uint channels = ((buffer->Channels == 0) ? 1u : buffer->Channels);
		int sampleCount = (int)(buffer->FramesCount * channels);
		Span<short> samples = new Span<short>((void*)buffer->Frames, sampleCount);
		INetworkVoiceSendProcessor processor = _processor;
		if (processor == null)
		{
			return;
		}
		try
		{
			processor.Process(samples, buffer->SampleRate, channels);
		}
		catch
		{
			_processor = null;
		}
	}
}
