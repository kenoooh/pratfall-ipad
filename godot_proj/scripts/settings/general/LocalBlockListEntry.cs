using Godot;
using Godot.Collections;

public class LocalBlockListEntry
{
	[Export(PropertyHint.None, "")]
	public GamePlatformType PlatformType { get; set; }

	[Export(PropertyHint.None, "")]
	public string PlayerId { get; set; } = string.Empty;

	[Export(PropertyHint.None, "")]
	public string PlayerName { get; set; } = string.Empty;

	public Dictionary ToDictionary()
	{
		return new Dictionary
		{
			{
				"platformType",
				(int)PlatformType
			},
			{ "playerId", PlayerId },
			{ "playerName", PlayerName }
		};
	}

	public void LoadWithDictionary(Dictionary dict)
	{
		PlatformType = (GamePlatformType)dict["platformType"].As<int>();
		PlayerId = dict["playerId"].AsString();
		PlayerName = dict["playerName"].AsString();
	}
}
