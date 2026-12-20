namespace Epic.OnlineServices.Platform;

public struct InitializeOptions
{
	public nint AllocateMemoryFunction { get; set; }

	public nint ReallocateMemoryFunction { get; set; }

	public nint ReleaseMemoryFunction { get; set; }

	public Utf8String ProductName { get; set; }

	public Utf8String ProductVersion { get; set; }

	public nint Reserved { get; set; }

	public nint SystemInitializeOptions { get; set; }

	public InitializeThreadAffinity? OverrideThreadAffinity { get; set; }
}
