using System;

namespace Epic.OnlineServices.Lobby;

public sealed class LobbyDetails : Handle
{
	public LobbyDetails()
	{
	}

	public LobbyDetails(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyAttributeByIndex(ref LobbyDetailsCopyAttributeByIndexOptions options, out Attribute? outAttribute)
	{
		LobbyDetailsCopyAttributeByIndexOptionsInternal optionsInternal = default(LobbyDetailsCopyAttributeByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outAttributePointer = IntPtr.Zero;
		Result result = Bindings.EOS_LobbyDetails_CopyAttributeByIndex(base.InnerHandle, ref optionsInternal, out outAttributePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<AttributeInternal, Attribute>(outAttributePointer, out outAttribute);
		if (outAttributePointer != IntPtr.Zero)
		{
			Bindings.EOS_Lobby_Attribute_Release(outAttributePointer);
		}
		return result;
	}

	public Result CopyAttributeByKey(ref LobbyDetailsCopyAttributeByKeyOptions options, out Attribute? outAttribute)
	{
		LobbyDetailsCopyAttributeByKeyOptionsInternal optionsInternal = default(LobbyDetailsCopyAttributeByKeyOptionsInternal);
		optionsInternal.Set(ref options);
		nint outAttributePointer = IntPtr.Zero;
		Result result = Bindings.EOS_LobbyDetails_CopyAttributeByKey(base.InnerHandle, ref optionsInternal, out outAttributePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<AttributeInternal, Attribute>(outAttributePointer, out outAttribute);
		if (outAttributePointer != IntPtr.Zero)
		{
			Bindings.EOS_Lobby_Attribute_Release(outAttributePointer);
		}
		return result;
	}

	public Result CopyInfo(ref LobbyDetailsCopyInfoOptions options, out LobbyDetailsInfo? outLobbyDetailsInfo)
	{
		LobbyDetailsCopyInfoOptionsInternal optionsInternal = default(LobbyDetailsCopyInfoOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLobbyDetailsInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_LobbyDetails_CopyInfo(base.InnerHandle, ref optionsInternal, out outLobbyDetailsInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<LobbyDetailsInfoInternal, LobbyDetailsInfo>(outLobbyDetailsInfoPointer, out outLobbyDetailsInfo);
		if (outLobbyDetailsInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_LobbyDetails_Info_Release(outLobbyDetailsInfoPointer);
		}
		return result;
	}

	public Result CopyMemberAttributeByIndex(ref LobbyDetailsCopyMemberAttributeByIndexOptions options, out Attribute? outAttribute)
	{
		LobbyDetailsCopyMemberAttributeByIndexOptionsInternal optionsInternal = default(LobbyDetailsCopyMemberAttributeByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outAttributePointer = IntPtr.Zero;
		Result result = Bindings.EOS_LobbyDetails_CopyMemberAttributeByIndex(base.InnerHandle, ref optionsInternal, out outAttributePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<AttributeInternal, Attribute>(outAttributePointer, out outAttribute);
		if (outAttributePointer != IntPtr.Zero)
		{
			Bindings.EOS_Lobby_Attribute_Release(outAttributePointer);
		}
		return result;
	}

	public Result CopyMemberAttributeByKey(ref LobbyDetailsCopyMemberAttributeByKeyOptions options, out Attribute? outAttribute)
	{
		LobbyDetailsCopyMemberAttributeByKeyOptionsInternal optionsInternal = default(LobbyDetailsCopyMemberAttributeByKeyOptionsInternal);
		optionsInternal.Set(ref options);
		nint outAttributePointer = IntPtr.Zero;
		Result result = Bindings.EOS_LobbyDetails_CopyMemberAttributeByKey(base.InnerHandle, ref optionsInternal, out outAttributePointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<AttributeInternal, Attribute>(outAttributePointer, out outAttribute);
		if (outAttributePointer != IntPtr.Zero)
		{
			Bindings.EOS_Lobby_Attribute_Release(outAttributePointer);
		}
		return result;
	}

	public Result CopyMemberInfo(ref LobbyDetailsCopyMemberInfoOptions options, out LobbyDetailsMemberInfo? outLobbyDetailsMemberInfo)
	{
		LobbyDetailsCopyMemberInfoOptionsInternal optionsInternal = default(LobbyDetailsCopyMemberInfoOptionsInternal);
		optionsInternal.Set(ref options);
		nint outLobbyDetailsMemberInfoPointer = IntPtr.Zero;
		Result result = Bindings.EOS_LobbyDetails_CopyMemberInfo(base.InnerHandle, ref optionsInternal, out outLobbyDetailsMemberInfoPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<LobbyDetailsMemberInfoInternal, LobbyDetailsMemberInfo>(outLobbyDetailsMemberInfoPointer, out outLobbyDetailsMemberInfo);
		if (outLobbyDetailsMemberInfoPointer != IntPtr.Zero)
		{
			Bindings.EOS_LobbyDetails_MemberInfo_Release(outLobbyDetailsMemberInfoPointer);
		}
		return result;
	}

	public uint GetAttributeCount(ref LobbyDetailsGetAttributeCountOptions options)
	{
		LobbyDetailsGetAttributeCountOptionsInternal optionsInternal = default(LobbyDetailsGetAttributeCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_LobbyDetails_GetAttributeCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public ProductUserId GetLobbyOwner(ref LobbyDetailsGetLobbyOwnerOptions options)
	{
		LobbyDetailsGetLobbyOwnerOptionsInternal optionsInternal = default(LobbyDetailsGetLobbyOwnerOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_LobbyDetails_GetLobbyOwner(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out ProductUserId callResultReturn);
		return callResultReturn;
	}

	public uint GetMemberAttributeCount(ref LobbyDetailsGetMemberAttributeCountOptions options)
	{
		LobbyDetailsGetMemberAttributeCountOptionsInternal optionsInternal = default(LobbyDetailsGetMemberAttributeCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_LobbyDetails_GetMemberAttributeCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public ProductUserId GetMemberByIndex(ref LobbyDetailsGetMemberByIndexOptions options)
	{
		LobbyDetailsGetMemberByIndexOptionsInternal optionsInternal = default(LobbyDetailsGetMemberByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint num = Bindings.EOS_LobbyDetails_GetMemberByIndex(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		Helper.Get(num, out ProductUserId callResultReturn);
		return callResultReturn;
	}

	public uint GetMemberCount(ref LobbyDetailsGetMemberCountOptions options)
	{
		LobbyDetailsGetMemberCountOptionsInternal optionsInternal = default(LobbyDetailsGetMemberCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_LobbyDetails_GetMemberCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_LobbyDetails_Release(base.InnerHandle);
	}
}
