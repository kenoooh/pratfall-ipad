using System;

namespace Epic.OnlineServices.Sessions;

public sealed class ActiveSession : Handle
{
	public ActiveSession()
	{
	}

	public ActiveSession(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyInfo(ref ActiveSessionCopyInfoOptions options, out ActiveSessionInfo? outActiveSessionInfo)
	{
		ActiveSessionCopyInfoOptionsInternal optionsInternal = default(ActiveSessionCopyInfoOptionsInternal);
		optionsInternal.Set(ref options);
		nint outActiveSessionInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_ActiveSession_CopyInfo(base.InnerHandle, ref optionsInternal, out outActiveSessionInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ActiveSessionInfoInternal, ActiveSessionInfo>(outActiveSessionInfoPointer, out outActiveSessionInfo);
		if (outActiveSessionInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_ActiveSession_Info_Release(outActiveSessionInfoPointer);
		}
		return result;
	}

	public ProductUserId GetRegisteredPlayerByIndex(ref ActiveSessionGetRegisteredPlayerByIndexOptions options)
	{
		ActiveSessionGetRegisteredPlayerByIndexOptionsInternal optionsInternal = default(ActiveSessionGetRegisteredPlayerByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_ActiveSession_GetRegisteredPlayerByIndex(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out ProductUserId callResultReturn);
		return callResultReturn;
	}

	public uint GetRegisteredPlayerCount(ref ActiveSessionGetRegisteredPlayerCountOptions options)
	{
		ActiveSessionGetRegisteredPlayerCountOptionsInternal optionsInternal = default(ActiveSessionGetRegisteredPlayerCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_ActiveSession_GetRegisteredPlayerCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_ActiveSession_Release(base.InnerHandle);
	}
}
