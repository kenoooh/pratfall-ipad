using System;

namespace Epic.OnlineServices.Lobby;

public sealed class LobbySearch : Handle
{
	public LobbySearch()
	{
	}

	public LobbySearch(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopySearchResultByIndex(ref LobbySearchCopySearchResultByIndexOptions options, out LobbyDetails outLobbyDetailsHandle)
	{
		LobbySearchCopySearchResultByIndexOptionsInternal optionsInternal = default(LobbySearchCopySearchResultByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLobbyDetailsHandleInnerHandle = IntPtr.Zero;
		Result result = Bindings.EOS_LobbySearch_CopySearchResultByIndex(base.InnerHandle, ref optionsInternal, out outLobbyDetailsHandleInnerHandle);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(outLobbyDetailsHandleInnerHandle, out outLobbyDetailsHandle);
		return result;
	}

	public void Find(ref LobbySearchFindOptions options, object clientData, LobbySearchOnFindCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		LobbySearchFindOptionsInternal optionsInternal = default(LobbySearchFindOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_LobbySearch_Find(base.InnerHandle, ref optionsInternal, clientDataPointer, LobbySearchOnFindCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public uint GetSearchResultCount(ref LobbySearchGetSearchResultCountOptions options)
	{
		LobbySearchGetSearchResultCountOptionsInternal optionsInternal = default(LobbySearchGetSearchResultCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_LobbySearch_GetSearchResultCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_LobbySearch_Release(base.InnerHandle);
	}

	public Result RemoveParameter(ref LobbySearchRemoveParameterOptions options)
	{
		LobbySearchRemoveParameterOptionsInternal optionsInternal = default(LobbySearchRemoveParameterOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_LobbySearch_RemoveParameter(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetLobbyId(ref LobbySearchSetLobbyIdOptions options)
	{
		LobbySearchSetLobbyIdOptionsInternal optionsInternal = default(LobbySearchSetLobbyIdOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_LobbySearch_SetLobbyId(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetMaxResults(ref LobbySearchSetMaxResultsOptions options)
	{
		LobbySearchSetMaxResultsOptionsInternal optionsInternal = default(LobbySearchSetMaxResultsOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_LobbySearch_SetMaxResults(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetParameter(ref LobbySearchSetParameterOptions options)
	{
		LobbySearchSetParameterOptionsInternal optionsInternal = default(LobbySearchSetParameterOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_LobbySearch_SetParameter(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public Result SetTargetUserId(ref LobbySearchSetTargetUserIdOptions options)
	{
		LobbySearchSetTargetUserIdOptionsInternal optionsInternal = default(LobbySearchSetTargetUserIdOptionsInternal);
		optionsInternal.Set(ref options);
		Result result = Bindings.EOS_LobbySearch_SetTargetUserId(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}
}
