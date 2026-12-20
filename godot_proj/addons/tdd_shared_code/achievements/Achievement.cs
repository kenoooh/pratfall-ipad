using Godot;

[Tool]
[GlobalClass]
public partial class Achievement : Resource
{
	[Export(PropertyHint.None, "")]
	public string SteamAchievementId;

	[Export(PropertyHint.None, "")]
	public int Ps5TrophyId;

	[Export(PropertyHint.None, "")]
	public string GdkAchievementId;

	[Export(PropertyHint.None, "")]
	public string GooglePlayAchievementId;

	[Export(PropertyHint.None, "")]
	public string GameCenterAchievementId;

	public string GetId()
	{
		return SteamAchievementId;
	}

	public override string ToString()
	{
		return "Achievement: " + GetId();
	}
}
