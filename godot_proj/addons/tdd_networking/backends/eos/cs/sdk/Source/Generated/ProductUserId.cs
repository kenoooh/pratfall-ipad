using System;

namespace Epic.OnlineServices;

public sealed class ProductUserId : Handle
{
	public ProductUserId()
	{
	}

	public ProductUserId(nint innerHandle)
		: base(innerHandle)
	{
	}

	public static ProductUserId FromString(Utf8String productUserIdString)
	{
		nint productUserIdStringPointer = IntPtr.Zero;
		Helper.Set(productUserIdString, ref productUserIdStringPointer);
		nint num = Bindings.EOS_ProductUserId_FromString(productUserIdStringPointer);
		Helper.Dispose(ref productUserIdStringPointer);
		Helper.Get(num, out ProductUserId callResultReturn);
		return callResultReturn;
	}

	public static explicit operator ProductUserId(Utf8String productUserIdString)
	{
		return FromString(productUserIdString);
	}

	public bool IsValid()
	{
		Helper.Get(Bindings.EOS_ProductUserId_IsValid(base.InnerHandle), out bool callResultReturn);
		return callResultReturn;
	}

	public Result ToString(out Utf8String outBuffer)
	{
		int inOutBufferLength = 33;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_ProductUserId_ToString(base.InnerHandle, outBufferPointer, ref inOutBufferLength);
		Helper.Get(outBufferPointer, out outBuffer);
		Helper.Dispose(ref outBufferPointer);
		return result;
	}

	public override string ToString()
	{
		ToString(out var callResult);
		return callResult;
	}

	public override string ToString(string format, IFormatProvider formatProvider)
	{
		if (format != null)
		{
			return string.Format(format, ToString());
		}
		return ToString();
	}

	public static explicit operator Utf8String(ProductUserId accountId)
	{
		Utf8String callResult = null;
		if (accountId != null)
		{
			accountId.ToString(out callResult);
		}
		return callResult;
	}
}
