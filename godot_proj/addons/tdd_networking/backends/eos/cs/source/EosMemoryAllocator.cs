using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public static class EosMemoryAllocator
{
	private const nuint MinAlignment = 16u;

	public unsafe static nint AllocateFunction => (nint)(delegate* unmanaged[Cdecl]<nuint, nuint, void*>)(&Allocate);

	public unsafe static nint ReallocateFunction => (nint)(delegate* unmanaged[Cdecl]<void*, nuint, nuint, void*>)(&Reallocate);

	public unsafe static nint ReleaseFunction => (nint)(delegate* unmanaged[Cdecl]<void*, void>)(&Release);

	[UnmanagedCallersOnly(CallConvs = new Type[] { typeof(CallConvCdecl) })]
	private unsafe static void* Allocate(nuint size, nuint alignment)
	{
		try
		{
			return NativeMemory.AlignedAlloc(size, GetAlignment(alignment));
		}
		catch
		{
			return null;
		}
	}

	[UnmanagedCallersOnly(CallConvs = new Type[] { typeof(CallConvCdecl) })]
	private unsafe static void* Reallocate(void* pointer, nuint size, nuint alignment)
	{
		try
		{
			return NativeMemory.AlignedRealloc(pointer, size, GetAlignment(alignment));
		}
		catch
		{
			return null;
		}
	}

	[UnmanagedCallersOnly(CallConvs = new Type[] { typeof(CallConvCdecl) })]
	private unsafe static void Release(void* pointer)
	{
		NativeMemory.AlignedFree(pointer);
	}

	private static nuint GetAlignment(nuint alignment)
	{
		if (alignment < 16)
		{
			return 16u;
		}
		if ((alignment & (alignment - 1)) != 0)
		{
			return 16u;
		}
		return alignment;
	}
}
