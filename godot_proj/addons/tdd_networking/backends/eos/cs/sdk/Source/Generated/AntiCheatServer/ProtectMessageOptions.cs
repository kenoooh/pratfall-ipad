using System;

namespace Epic.OnlineServices.AntiCheatServer;

public struct ProtectMessageOptions
{
	public nint ClientHandle { get; set; }

	public ArraySegment<byte> Data { get; set; }

	public uint OutBufferSizeBytes { get; set; }
}
