using System;

namespace Epic.OnlineServices.Sessions;

public sealed class SessionDetails : Handle
{
	public SessionDetails()
	{
	}

	public SessionDetails(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyInfo(ref SessionDetailsCopyInfoOptions options, out SessionDetailsInfo? outSessionInfo)
	{
		SessionDetailsCopyInfoOptionsInternal optionsInternal = default(SessionDetailsCopyInfoOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_SessionDetails_CopyInfo(base.InnerHandle, ref optionsInternal, out outSessionInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<SessionDetailsInfoInternal, SessionDetailsInfo>(outSessionInfoPointer, out outSessionInfo);
		if (outSessionInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_SessionDetails_Info_Release(outSessionInfoPointer);
		}
		return result;
	}

	public Result CopySessionAttributeByIndex(ref SessionDetailsCopySessionAttributeByIndexOptions options, out SessionDetailsAttribute? outSessionAttribute)
	{
		SessionDetailsCopySessionAttributeByIndexOptionsInternal optionsInternal = default(SessionDetailsCopySessionAttributeByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionAttributePointer = IntPtr.Zero;
		Result result = Bindings.EOS_SessionDetails_CopySessionAttributeByIndex(base.InnerHandle, ref optionsInternal, out outSessionAttributePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<SessionDetailsAttributeInternal, SessionDetailsAttribute>(outSessionAttributePointer, out outSessionAttribute);
		if (outSessionAttributePointer != IntPtr.Zero)
		{
			Bindings.EOS_SessionDetails_Attribute_Release(outSessionAttributePointer);
		}
		return result;
	}

	public Result CopySessionAttributeByKey(ref SessionDetailsCopySessionAttributeByKeyOptions options, out SessionDetailsAttribute? outSessionAttribute)
	{
		SessionDetailsCopySessionAttributeByKeyOptionsInternal optionsInternal = default(SessionDetailsCopySessionAttributeByKeyOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionAttributePointer = IntPtr.Zero;
		Result result = Bindings.EOS_SessionDetails_CopySessionAttributeByKey(base.InnerHandle, ref optionsInternal, out outSessionAttributePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<SessionDetailsAttributeInternal, SessionDetailsAttribute>(outSessionAttributePointer, out outSessionAttribute);
		if (outSessionAttributePointer != IntPtr.Zero)
		{
			Bindings.EOS_SessionDetails_Attribute_Release(outSessionAttributePointer);
		}
		return result;
	}

	public uint GetSessionAttributeCount(ref SessionDetailsGetSessionAttributeCountOptions options)
	{
		SessionDetailsGetSessionAttributeCountOptionsInternal optionsInternal = default(SessionDetailsGetSessionAttributeCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_SessionDetails_GetSessionAttributeCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_SessionDetails_Release(base.InnerHandle);
	}
}
