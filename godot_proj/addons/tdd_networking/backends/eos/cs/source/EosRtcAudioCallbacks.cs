#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Epic.OnlineServices;

public static class EosRtcAudioCallbacks
{
	private struct AddNotifyAudioBeforeSendOptionsNative
	{
		public int ApiVersion;

		public nint LocalUserId;

		public nint RoomName;
	}

	private struct AddNotifyAudioBeforeRenderOptionsNative
	{
		public int ApiVersion;

		public nint LocalUserId;

		public nint RoomName;

		public int UnmixedAudio;
	}

	private struct AudioBeforeSendCallbackInfoNative
	{
		public nint ClientData;

		public nint LocalUserId;

		public nint RoomName;

		public nint Buffer;
	}

	private struct AudioBeforeRenderCallbackInfoNative
	{
		public nint ClientData;

		public nint LocalUserId;

		public nint RoomName;

		public nint Buffer;

		public nint ParticipantId;
	}

	private struct AudioBufferNative
	{
		public int ApiVersion;

		public nint Frames;

		public uint FramesCount;

		public uint SampleRate;

		public uint Channels;
	}

	private sealed class SendRegistration
	{
		public Action<(short[] Frames, uint SampleRate)> Handler;

		public short[] Samples = Array.Empty<short>();
	}

	private sealed class RenderRegistration
	{
		public Action<ProductUserId, uint, short[]> Handler;

		public short[] Samples = Array.Empty<short>();

		public readonly Dictionary<nint, ProductUserId> Participants = new Dictionary<nint, ProductUserId>();
	}

	private static readonly Dictionary<ulong, GCHandle> SendHandles = new Dictionary<ulong, GCHandle>();

	private static readonly Dictionary<ulong, GCHandle> RenderHandles = new Dictionary<ulong, GCHandle>();

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "EOS_RTCAudio_AddNotifyAudioBeforeSend")]
	private unsafe static extern ulong AddNotifyAudioBeforeSend(nint handle, ref AddNotifyAudioBeforeSendOptionsNative options, nint clientData, delegate* unmanaged[Cdecl]<AudioBeforeSendCallbackInfoNative*, void> callback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "EOS_RTCAudio_RemoveNotifyAudioBeforeSend")]
	private static extern void RemoveNotifyAudioBeforeSend(nint handle, ulong notificationId);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "EOS_RTCAudio_AddNotifyAudioBeforeRender")]
	private unsafe static extern ulong AddNotifyAudioBeforeRender(nint handle, ref AddNotifyAudioBeforeRenderOptionsNative options, nint clientData, delegate* unmanaged[Cdecl]<AudioBeforeRenderCallbackInfoNative*, void> callback);

	[DllImport("EOSSDK-Win64-Shipping.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "EOS_RTCAudio_RemoveNotifyAudioBeforeRender")]
	private static extern void RemoveNotifyAudioBeforeRender(nint handle, ulong notificationId);

	public unsafe static ulong RegisterBeforeSend(Utf8String roomName, ProductUserId localUser, Action<(short[] Frames, uint SampleRate)> handler)
	{
		if (roomName == null || localUser == null || handler == null)
		{
			return 0uL;
		}
		GCHandle gcHandle = GCHandle.Alloc(new SendRegistration
		{
			Handler = handler
		});
		nint roomNamePtr = Marshal.StringToCoTaskMemUTF8(roomName.ToString());
		ulong notificationId = 0uL;
		try
		{
			AddNotifyAudioBeforeSendOptionsNative options = new AddNotifyAudioBeforeSendOptionsNative
			{
				ApiVersion = 1,
				LocalUserId = localUser.InnerHandle,
				RoomName = roomNamePtr
			};
			notificationId = AddNotifyAudioBeforeSend(GetAudioInterfaceHandle(), ref options, GCHandle.ToIntPtr(gcHandle), (delegate* unmanaged[Cdecl]<AudioBeforeSendCallbackInfoNative*, void>)(&OnAudioBeforeSend));
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		finally
		{
			Marshal.FreeCoTaskMem(roomNamePtr);
		}
		if (notificationId == 0L)
		{
			gcHandle.Free();
			return 0uL;
		}
		SendHandles[notificationId] = gcHandle;
		return notificationId;
	}

	public static void UnregisterBeforeSend(ulong notificationId)
	{
		if (notificationId != 0L)
		{
			try
			{
				RemoveNotifyAudioBeforeSend(GetAudioInterfaceHandle(), notificationId);
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			if (SendHandles.Remove(notificationId, out var gcHandle))
			{
				gcHandle.Free();
			}
		}
	}

	public unsafe static ulong RegisterBeforeRender(Utf8String roomName, ProductUserId localUser, bool unmixedAudio, Action<ProductUserId, uint, short[]> handler)
	{
		if (roomName == null || localUser == null || handler == null)
		{
			return 0uL;
		}
		GCHandle gcHandle = GCHandle.Alloc(new RenderRegistration
		{
			Handler = handler
		});
		nint roomNamePtr = Marshal.StringToCoTaskMemUTF8(roomName.ToString());
		ulong notificationId = 0uL;
		try
		{
			AddNotifyAudioBeforeRenderOptionsNative options = new AddNotifyAudioBeforeRenderOptionsNative
			{
				ApiVersion = 1,
				LocalUserId = localUser.InnerHandle,
				RoomName = roomNamePtr,
				UnmixedAudio = (unmixedAudio ? 1 : 0)
			};
			notificationId = AddNotifyAudioBeforeRender(GetAudioInterfaceHandle(), ref options, GCHandle.ToIntPtr(gcHandle), (delegate* unmanaged[Cdecl]<AudioBeforeRenderCallbackInfoNative*, void>)(&OnAudioBeforeRender));
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		finally
		{
			Marshal.FreeCoTaskMem(roomNamePtr);
		}
		if (notificationId == 0L)
		{
			gcHandle.Free();
			return 0uL;
		}
		RenderHandles[notificationId] = gcHandle;
		return notificationId;
	}

	public static void UnregisterBeforeRender(ulong notificationId)
	{
		if (notificationId != 0L)
		{
			try
			{
				RemoveNotifyAudioBeforeRender(GetAudioInterfaceHandle(), notificationId);
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			if (RenderHandles.Remove(notificationId, out var gcHandle))
			{
				gcHandle.Free();
			}
		}
	}

	[UnmanagedCallersOnly(CallConvs = new Type[] { typeof(CallConvCdecl) })]
	private unsafe static void OnAudioBeforeSend(AudioBeforeSendCallbackInfoNative* data)
	{
		try
		{
			if (data != null && data->ClientData != IntPtr.Zero && data->Buffer != IntPtr.Zero && GCHandle.FromIntPtr(data->ClientData).Target is SendRegistration registration)
			{
				AudioBufferNative* buffer = (AudioBufferNative*)data->Buffer;
				if (CopySamples(buffer, ref registration.Samples))
				{
					registration.Handler((registration.Samples, buffer->SampleRate));
				}
			}
		}
		catch
		{
		}
	}

	[UnmanagedCallersOnly(CallConvs = new Type[] { typeof(CallConvCdecl) })]
	private unsafe static void OnAudioBeforeRender(AudioBeforeRenderCallbackInfoNative* data)
	{
		try
		{
			if (data == null || data->ClientData == IntPtr.Zero || data->Buffer == IntPtr.Zero || !(GCHandle.FromIntPtr(data->ClientData).Target is RenderRegistration registration))
			{
				return;
			}
			AudioBufferNative* buffer = (AudioBufferNative*)data->Buffer;
			if (CopySamples(buffer, ref registration.Samples))
			{
				if (!registration.Participants.TryGetValue(data->ParticipantId, out var participant))
				{
					participant = new ProductUserId(data->ParticipantId);
					registration.Participants[data->ParticipantId] = participant;
				}
				registration.Handler(participant, buffer->SampleRate, registration.Samples);
			}
		}
		catch
		{
		}
	}

	private unsafe static bool CopySamples(AudioBufferNative* buffer, ref short[] samples)
	{
		if (buffer->Frames == IntPtr.Zero)
		{
			return false;
		}
		uint channels = ((buffer->Channels == 0) ? 1u : buffer->Channels);
		int count = (int)(buffer->FramesCount * channels);
		if (count <= 0)
		{
			return false;
		}
		if (samples.Length != count)
		{
			samples = new short[count];
		}
		new ReadOnlySpan<short>((void*)buffer->Frames, count).CopyTo(samples);
		return true;
	}

	private static nint GetAudioInterfaceHandle()
	{
		return EosManager.Platform.GetRTCInterface().GetAudioInterface().InnerHandle;
	}
}
