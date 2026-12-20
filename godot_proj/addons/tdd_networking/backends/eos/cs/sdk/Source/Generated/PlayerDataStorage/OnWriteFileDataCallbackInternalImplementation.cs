using System;

namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnWriteFileDataCallbackInternalImplementation
{
	private static OnWriteFileDataCallbackInternal s_Delegate;

	public static OnWriteFileDataCallbackInternal Delegate
	{
		get
		{
			if (s_Delegate == null)
			{
				s_Delegate = EntryPoint;
			}
			return s_Delegate;
		}
	}

	[MonoPInvokeCallback(typeof(OnWriteFileDataCallbackInternal))]
	public static WriteResult EntryPoint(ref WriteFileDataCallbackInfoInternal data, nint outDataBuffer, out uint outDataWritten)
	{
		if (Helper.TryGetStructCallback<WriteFileDataCallbackInfoInternal, OnWriteFileDataCallback, WriteFileDataCallbackInfo>(ref data, out var callback, out var callbackInfo))
		{
			ArraySegment<byte> outDataBufferPublic = default(ArraySegment<byte>);
			WriteResult result = callback(ref callbackInfo, out outDataBufferPublic);
			Helper.Get(outDataBufferPublic, out outDataWritten);
			Helper.Copy(outDataBufferPublic, outDataBuffer);
			return result;
		}
		outDataWritten = 0u;
		return (WriteResult)0;
	}
}
