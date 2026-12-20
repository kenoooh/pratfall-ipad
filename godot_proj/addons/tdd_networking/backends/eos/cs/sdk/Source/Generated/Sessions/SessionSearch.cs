using System;

namespace Epic.OnlineServices.Sessions;

public sealed class SessionSearch : Handle
{
	public SessionSearch()
	{
	}

	public SessionSearch(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopySearchResultByIndex(ref SessionSearchCopySearchResultByIndexOptions options, out SessionDetails outSessionHandle)
	{
		SessionSearchCopySearchResultByIndexOptionsInternal optionsInternal = default(SessionSearchCopySearchResultByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSessionHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_SessionSearch_CopySearchResultByIndex(base.InnerHandle, ref optionsInternal, out outSessionHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outSessionHandleInnerHandle, out outSessionHandle);
		return result;
	}

	public void Find(ref SessionSearchFindOptions options, object clientData, SessionSearchOnFindCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		SessionSearchFindOptionsInternal optionsInternal = default(SessionSearchFindOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_SessionSearch_Find(base.InnerHandle, ref optionsInternal, clientDataPointer, SessionSearchOnFindCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public uint GetSearchResultCount(ref SessionSearchGetSearchResultCountOptions options)
	{
		SessionSearchGetSearchResultCountOptionsInternal optionsInternal = default(SessionSearchGetSearchResultCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_SessionSearch_GetSearchResultCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_SessionSearch_Release(base.InnerHandle);
	}

	public Result RemoveParameter(ref SessionSearchRemoveParameterOptions options)
	{
		SessionSearchRemoveParameterOptionsInternal optionsInternal = default(SessionSearchRemoveParameterOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_SessionSearch_RemoveParameter(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetMaxResults(ref SessionSearchSetMaxResultsOptions options)
	{
		SessionSearchSetMaxResultsOptionsInternal optionsInternal = default(SessionSearchSetMaxResultsOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_SessionSearch_SetMaxResults(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetParameter(ref SessionSearchSetParameterOptions options)
	{
		SessionSearchSetParameterOptionsInternal optionsInternal = default(SessionSearchSetParameterOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_SessionSearch_SetParameter(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetSessionId(ref SessionSearchSetSessionIdOptions options)
	{
		SessionSearchSetSessionIdOptionsInternal optionsInternal = default(SessionSearchSetSessionIdOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_SessionSearch_SetSessionId(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetTargetUserId(ref SessionSearchSetTargetUserIdOptions options)
	{
		SessionSearchSetTargetUserIdOptionsInternal optionsInternal = default(SessionSearchSetTargetUserIdOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_SessionSearch_SetTargetUserId(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}
}
