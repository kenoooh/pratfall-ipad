using System;

namespace Epic.OnlineServices;

internal class ExternalAllocationException : AllocationException
{
	public ExternalAllocationException(nint pointer, Type type)
		: base(string.Format("Attempting to allocate '{0}' over externally allocated memory at {1}", type, ((IntPtr)pointer).ToString("X")))
	{
	}
}
