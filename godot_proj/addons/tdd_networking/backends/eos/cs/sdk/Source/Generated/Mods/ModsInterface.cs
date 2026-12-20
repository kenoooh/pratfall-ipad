using System;

namespace Epic.OnlineServices.Mods;

public sealed class ModsInterface : Handle
{
	public const int COPYMODINFO_API_LATEST = 1;

	public const int ENUMERATEMODS_API_LATEST = 1;

	public const int INSTALLMOD_API_LATEST = 1;

	public const int MODINFO_API_LATEST = 1;

	public const int MOD_IDENTIFIER_API_LATEST = 1;

	public const int UNINSTALLMOD_API_LATEST = 1;

	public const int UPDATEMOD_API_LATEST = 1;

	public ModsInterface()
	{
	}

	public ModsInterface(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result CopyModInfo(ref CopyModInfoOptions options, out ModInfo? outEnumeratedMods)
	{
		CopyModInfoOptionsInternal optionsInternal = default(CopyModInfoOptionsInternal);
		optionsInternal.Set(ref options);
		nint outEnumeratedModsPointer = IntPtr.Zero;
		Result result = Bindings.EOS_Mods_CopyModInfo(base.InnerHandle, ref optionsInternal, out outEnumeratedModsPointer);
		Helper.Dispose(ref optionsInternal);
		Helper.Get<ModInfoInternal, ModInfo>(outEnumeratedModsPointer, out outEnumeratedMods);
		if (outEnumeratedModsPointer != IntPtr.Zero)
		{
			Bindings.EOS_Mods_ModInfo_Release(outEnumeratedModsPointer);
		}
		return result;
	}

	public void EnumerateMods(ref EnumerateModsOptions options, object clientData, OnEnumerateModsCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		EnumerateModsOptionsInternal optionsInternal = default(EnumerateModsOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Mods_EnumerateMods(base.InnerHandle, ref optionsInternal, clientDataPointer, OnEnumerateModsCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void InstallMod(ref InstallModOptions options, object clientData, OnInstallModCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		InstallModOptionsInternal optionsInternal = default(InstallModOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Mods_InstallMod(base.InnerHandle, ref optionsInternal, clientDataPointer, OnInstallModCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UninstallMod(ref UninstallModOptions options, object clientData, OnUninstallModCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UninstallModOptionsInternal optionsInternal = default(UninstallModOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Mods_UninstallMod(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUninstallModCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}

	public void UpdateMod(ref UpdateModOptions options, object clientData, OnUpdateModCallback completionDelegate)
	{
		if (completionDelegate == null)
		{
			throw new ArgumentNullException("completionDelegate");
		}
		UpdateModOptionsInternal optionsInternal = default(UpdateModOptionsInternal);
		optionsInternal.Set(ref options);
		nint clientDataPointer = IntPtr.Zero;
		Helper.AddCallback(out clientDataPointer, clientData, completionDelegate);
		Bindings.EOS_Mods_UpdateMod(base.InnerHandle, ref optionsInternal, clientDataPointer, OnUpdateModCallbackInternalImplementation.Delegate);
		Helper.Dispose(ref optionsInternal);
	}
}
