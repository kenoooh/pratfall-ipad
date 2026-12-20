using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

public sealed class AntiCheatClientInterface : Handle
{
	public const int ADDEXTERNALINTEGRITYCATALOG_API_LATEST = 1;

	public const int ADDNOTIFYCLIENTINTEGRITYVIOLATED_API_LATEST = 1;

	public const int ADDNOTIFYMESSAGETOPEER_API_LATEST = 1;

	public const int ADDNOTIFYMESSAGETOSERVER_API_LATEST = 1;

	public const int ADDNOTIFYPEERACTIONREQUIRED_API_LATEST = 1;

	public const int ADDNOTIFYPEERAUTHSTATUSCHANGED_API_LATEST = 1;

	public const int BEGINSESSION_API_LATEST = 3;

	public const int ENDSESSION_API_LATEST = 1;

	public const int GETMODULEBUILDID_API_LATEST = 1;

	public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1;

	public const int GETSYSTEMREQUIREMENTSTATUS_API_LATEST = 1;

	public const int ONMESSAGETOPEERCALLBACK_MAX_MESSAGE_SIZE = 512;

	public const int ONMESSAGETOSERVERCALLBACK_MAX_MESSAGE_SIZE = 512;

	public static readonly nint PEER_SELF = -1;

	public const int POLLSTATUS_API_LATEST = 1;

	public const int PROTECTMESSAGE_API_LATEST = 1;

	public const int RECEIVEMESSAGEFROMPEER_API_LATEST = 1;

	public const int RECEIVEMESSAGEFROMSERVER_API_LATEST = 1;

	public const int REGISTERPEER_API_LATEST = 3;

	public const int REGISTERPEER_MAX_AUTHENTICATIONTIMEOUT = 120;

	public const int REGISTERPEER_MIN_AUTHENTICATIONTIMEOUT = 40;

	public const int RESERVED01_API_LATEST = 1;

	public const int RESERVED02_API_LATEST = 1;

	public const int UNPROTECTMESSAGE_API_LATEST = 1;

	public const int UNREGISTERPEER_API_LATEST = 1;

	public AntiCheatClientInterface()
	{
	}

	public AntiCheatClientInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result AddExternalIntegrityCatalog(ref AddExternalIntegrityCatalogOptions options)
	{
		AddExternalIntegrityCatalogOptionsInternal optionsInternal = default(AddExternalIntegrityCatalogOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_AddExternalIntegrityCatalog(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public ulong AddNotifyClientIntegrityViolated(ref AddNotifyClientIntegrityViolatedOptions options, object clientData, OnClientIntegrityViolatedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyClientIntegrityViolatedOptionsInternal optionsInternal = default(AddNotifyClientIntegrityViolatedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_AntiCheatClient_AddNotifyClientIntegrityViolated(base.InnerHandle, ref optionsInternal, clientDataPointer, OnClientIntegrityViolatedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyMessageToPeer(ref AddNotifyMessageToPeerOptions options, object clientData, OnMessageToPeerCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyMessageToPeerOptionsInternal optionsInternal = default(AddNotifyMessageToPeerOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_AntiCheatClient_AddNotifyMessageToPeer(base.InnerHandle, ref optionsInternal, clientDataPointer, OnMessageToPeerCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyMessageToServer(ref AddNotifyMessageToServerOptions options, object clientData, OnMessageToServerCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyMessageToServerOptionsInternal optionsInternal = default(AddNotifyMessageToServerOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_AntiCheatClient_AddNotifyMessageToServer(base.InnerHandle, ref optionsInternal, clientDataPointer, OnMessageToServerCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyPeerActionRequired(ref AddNotifyPeerActionRequiredOptions options, object clientData, OnPeerActionRequiredCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyPeerActionRequiredOptionsInternal optionsInternal = default(AddNotifyPeerActionRequiredOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_AntiCheatClient_AddNotifyPeerActionRequired(base.InnerHandle, ref optionsInternal, clientDataPointer, OnPeerActionRequiredCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyPeerAuthStatusChanged(ref AddNotifyPeerAuthStatusChangedOptions options, object clientData, OnPeerAuthStatusChangedCallback notificationFn)
	{
		if (notificationFn == null)
		{
			throw new ArgumentNullException("notificationFn");
		}
		AddNotifyPeerAuthStatusChangedOptionsInternal optionsInternal = default(AddNotifyPeerAuthStatusChangedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, notificationFn);
		ulong callResult = Bindings.EOS_AntiCheatClient_AddNotifyPeerAuthStatusChanged(base.InnerHandle, ref optionsInternal, clientDataPointer, OnPeerAuthStatusChangedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result BeginSession(ref BeginSessionOptions options)
	{
		BeginSessionOptionsInternal optionsInternal = default(BeginSessionOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_BeginSession(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result EndSession(ref EndSessionOptions options)
	{
		EndSessionOptionsInternal optionsInternal = default(EndSessionOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_EndSession(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetModuleBuildId(ref GetModuleBuildIdOptions options, out uint outModuleBuildId)
	{
		GetModuleBuildIdOptionsInternal optionsInternal = default(GetModuleBuildIdOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_GetModuleBuildId(base.InnerHandle, ref optionsInternal, out outModuleBuildId);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
	{
		GetProtectMessageOutputLengthOptionsInternal optionsInternal = default(GetProtectMessageOutputLengthOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_GetProtectMessageOutputLength(base.InnerHandle, ref optionsInternal, out outBufferSizeBytes);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetSystemRequirementStatus(ref GetSystemRequirementStatusOptions options, out AntiCheatClientSystemRequirementStatus outRequirementStatus, out Utf8String outReason)
	{
		GetSystemRequirementStatusOptionsInternal optionsInternal = default(GetSystemRequirementStatusOptionsInternal);
		optionsInternal.Set(ref options);
		nint outReasonPointer = Helper.AddAllocation(options.OutReasonLength);
		Result result = Bindings.EOS_AntiCheatClient_GetSystemRequirementStatus(base.InnerHandle, ref optionsInternal, out outRequirementStatus, outReasonPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outReasonPointer, out outReason);
		Helper.Dispose(ref outReasonPointer);
		return result;
	}

	public Result PollStatus(ref PollStatusOptions options, out AntiCheatClientViolationType outViolationType, out Utf8String outMessage)
	{
		PollStatusOptionsInternal optionsInternal = default(PollStatusOptionsInternal);
		optionsInternal.Set(ref options);
		nint outMessagePointer = Helper.AddAllocation(options.OutMessageLength);
		Result result = Bindings.EOS_AntiCheatClient_PollStatus(base.InnerHandle, ref optionsInternal, out outViolationType, outMessagePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outMessagePointer, out outMessage);
		Helper.Dispose(ref outMessagePointer);
		return result;
	}

	public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		ProtectMessageOptionsInternal optionsInternal = default(ProtectMessageOptionsInternal);
		optionsInternal.Set(ref options);
		nint outBufferPointer = Helper.AddPinnedBuffer(outBuffer);
		Result result = Bindings.EOS_AntiCheatClient_ProtectMessage(base.InnerHandle, ref optionsInternal, outBufferPointer, out outBytesWritten);
		Helper.Dispose(ref optionsInternal);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public Result ReceiveMessageFromPeer(ref ReceiveMessageFromPeerOptions options)
	{
		ReceiveMessageFromPeerOptionsInternal optionsInternal = default(ReceiveMessageFromPeerOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_ReceiveMessageFromPeer(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result ReceiveMessageFromServer(ref ReceiveMessageFromServerOptions options)
	{
		ReceiveMessageFromServerOptionsInternal optionsInternal = default(ReceiveMessageFromServerOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_ReceiveMessageFromServer(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result RegisterPeer(ref RegisterPeerOptions options)
	{
		RegisterPeerOptionsInternal optionsInternal = default(RegisterPeerOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_RegisterPeer(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void RemoveNotifyClientIntegrityViolated(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyClientIntegrityViolated(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyMessageToPeer(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyMessageToPeer(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyMessageToServer(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyMessageToServer(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyPeerActionRequired(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyPeerActionRequired(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyPeerAuthStatusChanged(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyPeerAuthStatusChanged(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public Result Reserved01(ref Reserved01Options options, out int outValue)
	{
		Reserved01OptionsInternal optionsInternal = default(Reserved01OptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_Reserved01(base.InnerHandle, ref optionsInternal, out outValue);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result Reserved02(ref Reserved02Options options)
	{
		Reserved02OptionsInternal optionsInternal = default(Reserved02OptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_Reserved02(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		UnprotectMessageOptionsInternal optionsInternal = default(UnprotectMessageOptionsInternal);
		optionsInternal.Set(ref options);
		nint outBufferPointer = Helper.AddPinnedBuffer(outBuffer);
		Result result = Bindings.EOS_AntiCheatClient_UnprotectMessage(base.InnerHandle, ref optionsInternal, outBufferPointer, out outBytesWritten);
		Helper.Dispose(ref optionsInternal);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public Result UnregisterPeer(ref UnregisterPeerOptions options)
	{
		UnregisterPeerOptionsInternal optionsInternal = default(UnregisterPeerOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_AntiCheatClient_UnregisterPeer(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}
}
