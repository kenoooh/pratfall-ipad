using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate nint ReallocateMemoryFunc(nint pointer, nuint sizeInBytes, nuint alignment);
