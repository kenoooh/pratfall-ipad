namespace Epic.OnlineServices.IntegratedPlatform;

public sealed class IntegratedPlatformOptionsContainer : Handle
{
	public IntegratedPlatformOptionsContainer()
	{
	}

	public IntegratedPlatformOptionsContainer(nint innerHandle)
		: base(innerHandle)
	{
	}

	public Result Add(ref IntegratedPlatformOptionsContainerAddOptions inOptions)
	{
		IntegratedPlatformOptionsContainerAddOptionsInternal inOptionsInternal = default(IntegratedPlatformOptionsContainerAddOptionsInternal);
		inOptionsInternal.Set(ref inOptions);
		Result result = Bindings.EOS_IntegratedPlatformOptionsContainer_Add(base.InnerHandle, ref inOptionsInternal);
		Helper.Dispose(ref inOptionsInternal);
		return result;
	}

	public void Release()
	{
		Bindings.EOS_IntegratedPlatformOptionsContainer_Release(base.InnerHandle);
	}

	public Result Add(ref WindowsSteamIntegratedPlatformOptionsContainerAddOptions inOptions)
	{
		WindowsSteamIntegratedPlatformOptionsContainerAddOptionsInternal inOptionsInternal = default(WindowsSteamIntegratedPlatformOptionsContainerAddOptionsInternal);
		inOptionsInternal.Set(ref inOptions);
		Result result = WindowsBindings.EOS_IntegratedPlatformOptionsContainer_Add_WindowsSteam(base.InnerHandle, ref inOptionsInternal);
		Helper.Dispose(ref inOptionsInternal);
		return result;
	}
}
