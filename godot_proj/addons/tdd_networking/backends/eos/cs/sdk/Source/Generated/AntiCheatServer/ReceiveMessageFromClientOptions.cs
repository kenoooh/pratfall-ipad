using System;

namespace Epic.OnlineServices.AntiCheatServer;

public struct ReceiveMessageFromClientOptions
{
	public nint ClientHandle { get; set; }

	public ArraySegment<byte> Data { get; set; }
}
