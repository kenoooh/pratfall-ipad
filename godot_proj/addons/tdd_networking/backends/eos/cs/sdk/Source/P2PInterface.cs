using System;

namespace Epic.OnlineServices.P2P;

public sealed class P2PInterface : Handle
{
	public const int ACCEPTCONNECTION_API_LATEST = 1;

	public const int ADDNOTIFYINCOMINGPACKETQUEUEFULL_API_LATEST = 1;

	public const int ADDNOTIFYPEERCONNECTIONCLOSED_API_LATEST = 1;

	public const int ADDNOTIFYPEERCONNECTIONESTABLISHED_API_LATEST = 1;

	public const int ADDNOTIFYPEERCONNECTIONINTERRUPTED_API_LATEST = 1;

	public const int ADDNOTIFYPEERCONNECTIONREQUEST_API_LATEST = 1;

	public const int CLEARPACKETQUEUE_API_LATEST = 1;

	public const int CLOSECONNECTIONS_API_LATEST = 1;

	public const int CLOSECONNECTION_API_LATEST = 1;

	public const int GETNATTYPE_API_LATEST = 1;

	public const int GETNEXTRECEIVEDPACKETSIZE_API_LATEST = 2;

	public const int GETPACKETQUEUEINFO_API_LATEST = 1;

	public const int GETPORTRANGE_API_LATEST = 1;

	public const int GETRELAYCONTROL_API_LATEST = 1;

	public const int MAX_CONNECTIONS = 32;

	public const int MAX_PACKET_SIZE = 1170;

	public const int MAX_QUEUE_SIZE_UNLIMITED = 0;

	public const int QUERYNATTYPE_API_LATEST = 1;

	public const int RECEIVEPACKET_API_LATEST = 2;

	public const int SENDPACKET_API_LATEST = 3;

	public const int SETPACKETQUEUESIZE_API_LATEST = 1;

	public const int SETPORTRANGE_API_LATEST = 1;

	public const int SETRELAYCONTROL_API_LATEST = 1;

	public const int SOCKETID_API_LATEST = 1;

	public const int SOCKETID_SOCKETNAME_SIZE = 33;

	public Result ReceivePacket(ref ReceivePacketOptions options, ref ProductUserId outPeerId, ref SocketId outSocketId, out byte outChannel, ArraySegment<byte> outData, out uint outBytesWritten)
	{
		bool wasCacheValid = outSocketId.PrepareForUpdate();
		nint outSocketIdAddr = Helper.AddPinnedBuffer(outSocketId.m_AllBytes);
		nint outDataAddress = Helper.AddPinnedBuffer(outData);
		ReceivePacketOptionsInternal optionsInternal = new ReceivePacketOptionsInternal(ref options);
		try
		{
			nint outPeerIdAddress = IntPtr.Zero;
			outChannel = 0;
			outBytesWritten = 0u;
			Result result = Bindings.EOS_P2P_ReceivePacket(base.InnerHandle, ref optionsInternal, out outPeerIdAddress, outSocketIdAddr, out outChannel, outDataAddress, out outBytesWritten);
			if (outPeerId == null)
			{
				Helper.Get(outPeerIdAddress, out outPeerId);
			}
			else if (outPeerId.InnerHandle != outPeerIdAddress)
			{
				outPeerId.InnerHandle = outPeerIdAddress;
			}
			outSocketId.CheckIfChanged(wasCacheValid);
			return result;
		}
		finally
		{
			Helper.Dispose(ref outSocketIdAddr);
			Helper.Dispose(ref outDataAddress);
			optionsInternal.Dispose();
		}
	}

	public P2PInterface()
	{
	}

	public P2PInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result AcceptConnection(ref AcceptConnectionOptions options)
	{
		AcceptConnectionOptionsInternal optionsInternal = default(AcceptConnectionOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_AcceptConnection(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public ulong AddNotifyIncomingPacketQueueFull(ref AddNotifyIncomingPacketQueueFullOptions options, object clientData, OnIncomingPacketQueueFullCallback incomingPacketQueueFullHandler)
	{
		if (incomingPacketQueueFullHandler == null)
		{
			throw new ArgumentNullException("incomingPacketQueueFullHandler");
		}
		AddNotifyIncomingPacketQueueFullOptionsInternal optionsInternal = default(AddNotifyIncomingPacketQueueFullOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, incomingPacketQueueFullHandler);
		ulong callResult = Bindings.EOS_P2P_AddNotifyIncomingPacketQueueFull(base.InnerHandle, ref optionsInternal, clientDataPointer, OnIncomingPacketQueueFullCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyPeerConnectionClosed(ref AddNotifyPeerConnectionClosedOptions options, object clientData, OnRemoteConnectionClosedCallback connectionClosedHandler)
	{
		if (connectionClosedHandler == null)
		{
			throw new ArgumentNullException("connectionClosedHandler");
		}
		AddNotifyPeerConnectionClosedOptionsInternal optionsInternal = default(AddNotifyPeerConnectionClosedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, connectionClosedHandler);
		ulong callResult = Bindings.EOS_P2P_AddNotifyPeerConnectionClosed(base.InnerHandle, ref optionsInternal, clientDataPointer, OnRemoteConnectionClosedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyPeerConnectionEstablished(ref AddNotifyPeerConnectionEstablishedOptions options, object clientData, OnPeerConnectionEstablishedCallback connectionEstablishedHandler)
	{
		if (connectionEstablishedHandler == null)
		{
			throw new ArgumentNullException("connectionEstablishedHandler");
		}
		AddNotifyPeerConnectionEstablishedOptionsInternal optionsInternal = default(AddNotifyPeerConnectionEstablishedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, connectionEstablishedHandler);
		ulong callResult = Bindings.EOS_P2P_AddNotifyPeerConnectionEstablished(base.InnerHandle, ref optionsInternal, clientDataPointer, OnPeerConnectionEstablishedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyPeerConnectionInterrupted(ref AddNotifyPeerConnectionInterruptedOptions options, object clientData, OnPeerConnectionInterruptedCallback connectionInterruptedHandler)
	{
		if (connectionInterruptedHandler == null)
		{
			throw new ArgumentNullException("connectionInterruptedHandler");
		}
		AddNotifyPeerConnectionInterruptedOptionsInternal optionsInternal = default(AddNotifyPeerConnectionInterruptedOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, connectionInterruptedHandler);
		ulong callResult = Bindings.EOS_P2P_AddNotifyPeerConnectionInterrupted(base.InnerHandle, ref optionsInternal, clientDataPointer, OnPeerConnectionInterruptedCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public ulong AddNotifyPeerConnectionRequest(ref AddNotifyPeerConnectionRequestOptions options, object clientData, OnIncomingConnectionRequestCallback connectionRequestHandler)
	{
		if (connectionRequestHandler == null)
		{
			throw new ArgumentNullException("connectionRequestHandler");
		}
		AddNotifyPeerConnectionRequestOptionsInternal optionsInternal = default(AddNotifyPeerConnectionRequestOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, connectionRequestHandler);
		ulong callResult = Bindings.EOS_P2P_AddNotifyPeerConnectionRequest(base.InnerHandle, ref optionsInternal, clientDataPointer, OnIncomingConnectionRequestCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
		Helper.AssignNotificationIdToCallback(clientDataPointer, callResult);
		return callResult;
	}

	public Result ClearPacketQueue(ref ClearPacketQueueOptions options)
	{
		ClearPacketQueueOptionsInternal optionsInternal = default(ClearPacketQueueOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_ClearPacketQueue(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result CloseConnection(ref CloseConnectionOptions options)
	{
		CloseConnectionOptionsInternal optionsInternal = default(CloseConnectionOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_CloseConnection(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result CloseConnections(ref CloseConnectionsOptions options)
	{
		CloseConnectionsOptionsInternal optionsInternal = default(CloseConnectionsOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_CloseConnections(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetNATType(ref GetNATTypeOptions options, out NATType outNATType)
	{
		GetNATTypeOptionsInternal optionsInternal = default(GetNATTypeOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_GetNATType(base.InnerHandle, ref optionsInternal, out outNATType);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetNextReceivedPacketSize(ref GetNextReceivedPacketSizeOptions options, out uint outPacketSizeBytes)
	{
		GetNextReceivedPacketSizeOptionsInternal optionsInternal = default(GetNextReceivedPacketSizeOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_GetNextReceivedPacketSize(base.InnerHandle, ref optionsInternal, out outPacketSizeBytes);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetPacketQueueInfo(ref GetPacketQueueInfoOptions options, out PacketQueueInfo outPacketQueueInfo)
	{
		GetPacketQueueInfoOptionsInternal optionsInternal = default(GetPacketQueueInfoOptionsInternal);
		optionsInternal.Set(ref options);
		PacketQueueInfoInternal outPacketQueueInfoInternal = default(PacketQueueInfoInternal);
		Result result = Bindings.EOS_P2P_GetPacketQueueInfo(base.InnerHandle, ref optionsInternal, out outPacketQueueInfoInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<PacketQueueInfoInternal, PacketQueueInfo>(ref outPacketQueueInfoInternal, out outPacketQueueInfo);
		return result;
	}

	public Result GetPortRange(ref GetPortRangeOptions options, out ushort outPort, out ushort outNumAdditionalPortsToTry)
	{
		GetPortRangeOptionsInternal optionsInternal = default(GetPortRangeOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_GetPortRange(base.InnerHandle, ref optionsInternal, out outPort, out outNumAdditionalPortsToTry);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetRelayControl(ref GetRelayControlOptions options, out RelayControl outRelayControl)
	{
		GetRelayControlOptionsInternal optionsInternal = default(GetRelayControlOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_GetRelayControl(base.InnerHandle, ref optionsInternal, out outRelayControl);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryNATType(ref QueryNATTypeOptions options, object clientData, OnQueryNATTypeCompleteCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryNATTypeOptionsInternal optionsInternal = default(QueryNATTypeOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_P2P_QueryNATType(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryNATTypeCompleteCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void RemoveNotifyIncomingPacketQueueFull(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyIncomingPacketQueueFull(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyPeerConnectionClosed(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyPeerConnectionClosed(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyPeerConnectionEstablished(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyPeerConnectionEstablished(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyPeerConnectionInterrupted(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyPeerConnectionInterrupted(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public void RemoveNotifyPeerConnectionRequest(ulong notificationId)
	{
		Bindings.EOS_P2P_RemoveNotifyPeerConnectionRequest(base.InnerHandle, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	public Result SendPacket(ref SendPacketOptions options)
	{
		SendPacketOptionsInternal optionsInternal = default(SendPacketOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_SendPacket(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetPacketQueueSize(ref SetPacketQueueSizeOptions options)
	{
		SetPacketQueueSizeOptionsInternal optionsInternal = default(SetPacketQueueSizeOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_SetPacketQueueSize(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetPortRange(ref SetPortRangeOptions options)
	{
		SetPortRangeOptionsInternal optionsInternal = default(SetPortRangeOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_SetPortRange(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetRelayControl(ref SetRelayControlOptions options)
	{
		SetRelayControlOptionsInternal optionsInternal = default(SetRelayControlOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_P2P_SetRelayControl(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}
}
