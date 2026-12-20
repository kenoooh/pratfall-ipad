namespace Epic.OnlineServices.TitleStorage;

public sealed class TitleStorageFileTransferRequest : Handle
{
	public TitleStorageFileTransferRequest()
	{
	}

	public TitleStorageFileTransferRequest(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CancelRequest()
	{
		return Bindings.EOS_TitleStorageFileTransferRequest_CancelRequest(base.InnerHandle);
	}

	public Result GetFileRequestState()
	{
		return Bindings.EOS_TitleStorageFileTransferRequest_GetFileRequestState(base.InnerHandle);
	}

	public Result GetFilename(out Utf8String outStringBuffer)
	{
		int outStringLength = 64;
		nint outStringBufferPointer = Helper.AddAllocation(outStringLength);
		Result result = Bindings.EOS_TitleStorageFileTransferRequest_GetFilename(base.InnerHandle, (uint)outStringLength, outStringBufferPointer, out outStringLength);
		Helper.Get(outStringBufferPointer, out outStringBuffer);
		Helper.Dispose(ref outStringBufferPointer);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_TitleStorageFileTransferRequest_Release(base.InnerHandle);
	}
}
