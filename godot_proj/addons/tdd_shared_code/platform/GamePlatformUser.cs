#define INCLUDE_LOGGING
public struct GamePlatformUser : ISerializationCallbackReceiver
{
	public string Name;

	public GamePlatformType Platform;

	public ulong SteamId;

	public string Ps5AccountId;

	public string GdkId;

	public string Switch2Id;

	public string GooglePlayId;

	public string GameCenterId;

	public bool IsSamePlatform()
	{
		return IsSamePlatform(Platform, Game.Platform.GetPlatform());
	}

	public static bool IsSamePlatform(GamePlatformType a, GamePlatformType b)
	{
		if (a != b)
		{
			if (IsXboxPlatform(a))
			{
				return IsXboxPlatform(b);
			}
			return false;
		}
		return true;
	}

	public static bool IsXboxPlatform(GamePlatformType type)
	{
		if (type != GamePlatformType.Xbox)
		{
			return type == GamePlatformType.WinGdk;
		}
		return true;
	}

	public bool IsValid()
	{
		return Platform switch
		{
			GamePlatformType.Steam => SteamId != 0, 
			GamePlatformType.PlayStation5 => !string.IsNullOrEmpty(Ps5AccountId), 
			GamePlatformType.Xbox => !string.IsNullOrEmpty(GdkId), 
			GamePlatformType.WinGdk => !string.IsNullOrEmpty(GdkId), 
			GamePlatformType.Switch2 => !string.IsNullOrEmpty(Switch2Id), 
			GamePlatformType.Android => !string.IsNullOrEmpty(GooglePlayId), 
			GamePlatformType.iOS => !string.IsNullOrEmpty(GameCenterId), 
			_ => false, 
		};
	}

	public override string ToString()
	{
		return Platform switch
		{
			GamePlatformType.Steam => $"{Name} (SteamId: {SteamId})", 
			GamePlatformType.PlayStation5 => Name + " (Ps5AccountId: " + Ps5AccountId + ")", 
			GamePlatformType.Xbox => Name + " (GdkId: " + GdkId + ")", 
			GamePlatformType.WinGdk => Name + " (GdkId: " + GdkId + ")", 
			GamePlatformType.Switch2 => Name + " (Switch2Id: " + Switch2Id + ")", 
			GamePlatformType.Android => Name + " (GooglePlayId: " + GooglePlayId + ")", 
			GamePlatformType.iOS => Name + " (GameCenterId: " + GameCenterId + ")", 
			_ => Name, 
		};
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write((int)Platform);
		switch (Platform)
		{
		case GamePlatformType.Steam:
			writer.Write(SteamId);
			break;
		case GamePlatformType.PlayStation5:
			writer.Write(Ps5AccountId);
			break;
		case GamePlatformType.Xbox:
			writer.Write(GdkId);
			break;
		case GamePlatformType.WinGdk:
			writer.Write(GdkId);
			break;
		case GamePlatformType.Switch2:
			writer.Write(Switch2Id);
			break;
		}
		if (Name == null)
		{
			Name = string.Empty;
		}
		writer.Write(Name);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Platform = (GamePlatformType)reader.ReadInt32();
		switch (Platform)
		{
		case GamePlatformType.Steam:
			SteamId = reader.ReadUInt64();
			break;
		case GamePlatformType.PlayStation5:
			Ps5AccountId = reader.ReadString();
			break;
		case GamePlatformType.Xbox:
			GdkId = reader.ReadString();
			break;
		case GamePlatformType.WinGdk:
			GdkId = reader.ReadString();
			break;
		case GamePlatformType.Switch2:
			Switch2Id = reader.ReadString();
			break;
		default:
			Log.Error($"Unknown platform: {(int)Platform}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\platform\\GamePlatformUser.cs", 125);
			break;
		case GamePlatformType.Unknown:
		case GamePlatformType.Desktop:
			break;
		}
		Name = reader.ReadString();
	}
}
