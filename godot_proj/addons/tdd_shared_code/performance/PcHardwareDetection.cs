using System;
using Godot;
using Godot.Collections;

public static class PcHardwareDetection
{
	private const long MinRamMbForMedium = 7680L;

	private const int MinThreadsForMedium = 4;

	private const int MinThreadsForHigh = 8;

	private static PcHardwareInfo _current;

	public static PcHardwareInfo Current => _current ?? (_current = Detect());

	private static PcHardwareInfo Detect()
	{
		PcHardwareInfo obj = new PcHardwareInfo
		{
			GpuName = RenderingServer.GetVideoAdapterName(),
			GpuVendor = RenderingServer.GetVideoAdapterVendor(),
			GpuType = RenderingServer.GetVideoAdapterType(),
			CpuName = OS.GetProcessorName(),
			CpuThreads = OS.GetProcessorCount(),
			RamMb = GetPhysicalRamMb(),
			ScreenSize = DisplayServer.ScreenGetSize(),
			RefreshRate = DisplayServer.ScreenGetRefreshRate()
		};
		obj.IsSteamDeck = IsSteamDeck(obj);
		Classify(obj);
		return obj;
	}

	private static long GetPhysicalRamMb()
	{
		Dictionary memory = OS.GetMemoryInfo();
		if (!memory.ContainsKey("physical"))
		{
			return 0L;
		}
		return (long)memory["physical"] / 1048576;
	}

	private static bool IsSteamDeck(PcHardwareInfo info)
	{
		if (OS.GetEnvironment("SteamDeck") == "1")
		{
			return true;
		}
		string names = info.CpuName + " " + info.GpuName;
		if (!names.Contains("Custom APU 0405") && !names.Contains("Custom APU 0932") && !names.Contains("Custom GPU 0405"))
		{
			return names.Contains("Custom GPU 0932");
		}
		return true;
	}

	private static void Classify(PcHardwareInfo info)
	{
		if (info.IsSteamDeck)
		{
			Set(info, HardwarePerformanceClass.Low, "Steam Deck");
			return;
		}
		if (info.GpuType != RenderingDevice.DeviceType.DiscreteGpu)
		{
			Set(info, HardwarePerformanceClass.Low, $"{info.GpuType} GPU");
			return;
		}
		if (info.RamMb > 0 && info.RamMb < 7680)
		{
			Set(info, HardwarePerformanceClass.Low, $"{(float)info.RamMb / 1024f:F1} GB RAM");
			return;
		}
		if (info.CpuThreads < 4)
		{
			Set(info, HardwarePerformanceClass.Low, $"{info.CpuThreads} CPU threads");
			return;
		}
		HardwarePerformanceClass gpuClass = ClassifyDiscreteGpu(info.GpuName, out var gpuReason);
		if (gpuClass == HardwarePerformanceClass.High && info.CpuThreads < 8)
		{
			Set(info, HardwarePerformanceClass.Medium, $"{gpuReason}, capped by {info.CpuThreads} CPU threads");
		}
		else
		{
			Set(info, gpuClass, gpuReason);
		}
	}

	private static HardwarePerformanceClass ClassifyDiscreteGpu(string name, out string reason)
	{
		string upper = (name ?? string.Empty).ToUpperInvariant();
		if (TryGetModelNumber(upper, "RTX", out var rtx))
		{
			int tier = rtx / 10 % 10;
			reason = $"RTX {rtx}";
			if (rtx >= 3000 && tier >= 7)
			{
				return HardwarePerformanceClass.High;
			}
			if (tier >= 5)
			{
				return HardwarePerformanceClass.Medium;
			}
			return HardwarePerformanceClass.Low;
		}
		if (TryGetModelNumber(upper, "GTX", out var gtx))
		{
			reason = $"GTX {gtx}";
			if (gtx < 1070 || gtx >= 1100)
			{
				return HardwarePerformanceClass.Low;
			}
			return HardwarePerformanceClass.Medium;
		}
		if (TryGetModelNumber(upper, "RX", out var rx))
		{
			reason = $"RX {rx}";
			if (rx >= 9000)
			{
				return HardwarePerformanceClass.High;
			}
			if (rx >= 6000)
			{
				int tier2 = rx / 100 % 10;
				if (tier2 >= 7)
				{
					return HardwarePerformanceClass.High;
				}
				if (tier2 < 6)
				{
					return HardwarePerformanceClass.Low;
				}
				return HardwarePerformanceClass.Medium;
			}
			if (rx >= 5000)
			{
				if (rx / 100 % 10 < 7)
				{
					return HardwarePerformanceClass.Low;
				}
				return HardwarePerformanceClass.Medium;
			}
			return HardwarePerformanceClass.Low;
		}
		if (upper.Contains("ARC"))
		{
			reason = "Intel Arc";
			if (!upper.Contains("A3"))
			{
				return HardwarePerformanceClass.Medium;
			}
			return HardwarePerformanceClass.Low;
		}
		reason = "unknown dedicated GPU";
		return HardwarePerformanceClass.Medium;
	}

	private static bool TryGetModelNumber(string name, string marker, out int number)
	{
		number = 0;
		int index = name.IndexOf(marker + " ", StringComparison.Ordinal);
		if (index < 0)
		{
			return false;
		}
		int i = index + marker.Length + 1;
		int digits = 0;
		while (i < name.Length && char.IsDigit(name[i]) && digits < 5)
		{
			number = number * 10 + (name[i] - 48);
			i++;
			digits++;
		}
		return digits >= 3;
	}

	private static void Set(PcHardwareInfo info, HardwarePerformanceClass hardwareClass, string reason)
	{
		info.Class = hardwareClass;
		info.Reason = reason;
	}
}
