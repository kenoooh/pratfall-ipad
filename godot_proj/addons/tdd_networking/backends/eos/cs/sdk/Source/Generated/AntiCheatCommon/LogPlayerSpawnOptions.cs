namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogPlayerSpawnOptions
{
	public nint SpawnedPlayerHandle { get; set; }

	public uint TeamId { get; set; }

	public uint CharacterId { get; set; }
}
