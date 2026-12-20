using System;

namespace Epic.OnlineServices.Ecom;

public sealed class Transaction : Handle
{
	public Transaction()
	{
	}

	public Transaction(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyEntitlementByIndex(ref TransactionCopyEntitlementByIndexOptions options, out Entitlement? outEntitlement)
	{
		TransactionCopyEntitlementByIndexOptionsInternal optionsInternal = default(TransactionCopyEntitlementByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outEntitlementPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Ecom_Transaction_CopyEntitlementByIndex(base.InnerHandle, ref optionsInternal, out outEntitlementPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<EntitlementInternal, Entitlement>(outEntitlementPointer, out outEntitlement);
		if (outEntitlementPointer != IntPtr.Zero)
		{
			Bindings.EOS_Ecom_Entitlement_Release(outEntitlementPointer);
		}
		return result;
	}

	public uint GetEntitlementsCount(ref TransactionGetEntitlementsCountOptions options)
	{
		TransactionGetEntitlementsCountOptionsInternal optionsInternal = default(TransactionGetEntitlementsCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Ecom_Transaction_GetEntitlementsCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result GetTransactionId(out Utf8String outBuffer)
	{
		int inOutBufferLength = 65;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_Ecom_Transaction_GetTransactionId(base.InnerHandle, outBufferPointer, ref inOutBufferLength);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_Ecom_Transaction_Release(base.InnerHandle);
	}
}
