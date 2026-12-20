using Godot;

public sealed class PcHardwareInfo
{
	public string GpuName;

	public string GpuVendor;

	public RenderingDevice.DeviceType GpuType;

	public string CpuName;

	public int CpuThreads;

	public long RamMb;

	public Vector2I ScreenSize;

	public float RefreshRate;

	public bool IsSteamDeck;

	public HardwarePerformanceClass Class;

	public string Reason;

	public override string ToString()
	{
		return $"GPU {GpuName} ({GpuVendor}, {GpuType}) | CPU {CpuName}, {CpuThreads} threads | RAM {(float)RamMb / 1024f:F1} GB | screen {ScreenSize.X}x{ScreenSize.Y} @ {RefreshRate:F0} Hz" + (IsSteamDeck ? " | Steam Deck" : "");
	}
}
