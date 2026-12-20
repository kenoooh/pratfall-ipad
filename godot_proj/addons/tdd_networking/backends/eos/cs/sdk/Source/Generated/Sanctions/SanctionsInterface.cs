using System;

namespace Epic.OnlineServices.Sanctions;

public sealed class SanctionsInterface : Handle
{
	public const int COPYPLAYERSANCTIONBYINDEX_API_LATEST = 1;

	public const int CREATEPLAYERSANCTIONAPPEAL_API_LATEST = 1;

	public const int GETPLAYERSANCTIONCOUNT_API_LATEST = 1;

	public const int PLAYERSANCTION_API_LATEST = 2;

	public const int QUERYACTIVEPLAYERSANCTIONS_API_LATEST = 2;

	public SanctionsInterface()
	{
	}

	public SanctionsInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyPlayerSanctionByIndex(ref CopyPlayerSanctionByIndexOptions options, out PlayerSanction? outSanction)
	{
		CopyPlayerSanctionByIndexOptionsInternal optionsInternal = default(CopyPlayerSanctionByIndexOptionsInternal);
		optionsInternal.Set(ref options);
		nint outSanctionPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Sanctions_CopyPlayerSanctionByIndex(base.InnerHandle, ref optionsInternal, out outSanctionPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<PlayerSanctionInternal, PlayerSanction>(outSanctionPointer, out outSanction);
		if (outSanctionPointer != IntPtr.Zero)
		{
			Bindings.EOS_Sanctions_PlayerSanction_Release(outSanctionPointer);
		}
		return result;
	}

	public void CreatePlayerSanctionAppeal(ref CreatePlayerSanctionAppealOptions options, object clientData, CreatePlayerSanctionAppealCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		CreatePlayerSanctionAppealOptionsInternal optionsInternal = default(CreatePlayerSanctionAppealOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sanctions_CreatePlayerSanctionAppeal(base.InnerHandle, ref optionsInternal, clientDataPointer, CreatePlayerSanctionAppealCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public uint GetPlayerSanctionCount(ref GetPlayerSanctionCountOptions options)
	{
		GetPlayerSanctionCountOptionsInternal optionsInternal = default(GetPlayerSanctionCountOptionsInternal);
		optionsInternal.Set(ref options);
		uint result = Bindings.EOS_Sanctions_GetPlayerSanctionCount(base.InnerHandle, ref optionsInternal);
		Helper.Dispose(ref optionsInternal);
		return result;
	}

	public void QueryActivePlayerSanctions(ref QueryActivePlayerSanctionsOptions options, object clientData, OnQueryActivePlayerSanctionsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		QueryActivePlayerSanctionsOptionsInternal optionsInternal = default(QueryActivePlayerSanctionsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Sanctions_QueryActivePlayerSanctions(base.InnerHandle, ref optionsInternal, clientDataPointer, OnQueryActivePlayerSanctionsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
