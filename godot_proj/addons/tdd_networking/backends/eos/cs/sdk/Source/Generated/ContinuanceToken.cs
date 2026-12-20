using System;

namespace Epic.OnlineServices;

public sealed class ContinuanceToken : Handle
{
	public ContinuanceToken()
	{
	}

	public ContinuanceToken(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result ToString(out Utf8String outBuffer)
	{
		int inOutBufferLength = 8192;
		nint outBufferPointer = Helper.AddAllocation(inOutBufferLength);
		Result result = Bindings.EOS_ContinuanceToken_ToString(base.InnerHandle, outBufferPointer, ref inOutBufferLength);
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

	public static explicit operator Utf8String(ContinuanceToken continuanceToken)
	{
		Utf8String callResult = null;
		if (continuanceToken != null)
		{
			continuanceToken.ToString(out callResult);
		}
		return callResult;
	}
}
