namespace Epic.OnlineServices.Ecom;

public struct CheckoutCallbackInfo : ICallbackInfo
{
	public Result ResultCode { get; set; }

	public object ClientData { get; set; }

	public EpicAccountId LocalUserId { get; set; }

	public Utf8String TransactionId { get; set; }

	public Utf8String CTCToken { get; set; }

	public Utf8String CTCTokenType { get; set; }

	public Utf8String CatalogRegion { get; set; }

	public object GetClientData()
	{
		return ClientData;
	}

	public Result? GetResultCode()
	{
		return ResultCode;
	}
}
