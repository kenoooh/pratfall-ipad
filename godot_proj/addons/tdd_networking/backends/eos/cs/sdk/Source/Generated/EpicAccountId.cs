using System;

namespace Epic.OnlineServices;

public sealed class EpicAccountId : Handle
{
	public EpicAccountId()
	{
	}

	public EpicAccountId(nint innerHandle)
		: base(innerHandle)
	{
	}

	public static EpicAccountId FromString(Utf8String accountIdString)
	{
		nint accountIdStringPointer = IntPtr.Zero;
		Helper.Set(accountIdString, ref accountIdStringPointer);
		nint num = Bindings.EOS_EpicAccountId_FromString(accountIdStringPointer);
		Helper.Dispose(ref accountIdStringPointer);
		Helper.Get(num, out EpicAccountId callResultReturn);
		return callResultReturn;
	}

	public static explicit operator EpicAccountId(Utf8String accountIdString)
	{
		return FromString(accountIdString);
	}

	public bool IsValid()
	{
		Helper.Get(Bindings.EOS_EpicAccountId_IsValid(base.InnerHandle), out bool callResultReturn);
		return callResultReturn;
	}

	public Result ToString(out Utf8String outBuffer)
	{
		int inOutBufferLength = 33;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_EpicAccountId_ToString(base.InnerHandle, outBufferPointer, ref inOutBufferLength);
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

	public static explicit operator Utf8String(EpicAccountId accountId)
	{
		Utf8String callResult = null;
		if (accountId != null)
		{
			accountId.ToString(out callResult);
		}
		return callResult;
	}
}
