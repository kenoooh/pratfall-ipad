using Godot;
using Godot.Collections;

public static class HardwareInfo
{
	public static string GetSpecsString()
	{
		try
		{
			string cpuName = OS.GetProcessorName();
			int cpuCores = OS.GetProcessorCount();
			string gpuName = RenderingServer.GetVideoAdapterName();
			string gpuVendor = RenderingServer.GetVideoAdapterVendor();
			RenderingDevice.DeviceType gpuType = RenderingServer.GetVideoAdapterType();
			string gpuDriver = string.Empty;
			string[] gpuDriverInfo = OS.GetVideoAdapterDriverInfo();
			if (gpuDriverInfo != null)
			{
				string[] array = gpuDriverInfo;
				foreach (string driverInfo in array)
				{
					if (!string.IsNullOrEmpty(driverInfo))
					{
						gpuDriver = gpuDriver + driverInfo + " ";
					}
				}
			}
			else
			{
				gpuDriver = "Unknown driver";
			}
			Dictionary memoryInfo = OS.GetMemoryInfo();
			string memoryText = "Unknown RAM";
			if (memoryInfo.TryGetValue("physical", out var physicalMemory))
			{
				ulong bytes = physicalMemory.AsUInt64();
				memoryText = $"{BytesToGiB(bytes):0.##} GiB RAM";
			}
			return $"CPU: {cpuName} ({cpuCores} logical cores)\nGPU: {gpuName} ({gpuVendor}, {gpuDriver}, {gpuType})\nRAM: {memoryText}";
		}
		catch
		{
			return "Unknown specs";
		}
	}

	private static double BytesToGiB(ulong bytes)
	{
		return (double)bytes / 1024.0 / 1024.0 / 1024.0;
	}
}
