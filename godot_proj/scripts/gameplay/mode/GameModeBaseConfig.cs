using Godot;

[GlobalClass]
public abstract partial class GameModeBaseConfig : Resource
{
	[Export(PropertyHint.None, "")]
	public LocalizedString Name;

	[Export(PropertyHint.None, "")]
	public GameModeType ModeType;

	public abstract void OnRunStart();

	public abstract void OnRunEnd(bool success);

	public abstract int GetWorldSeed();

	public abstract BiomeGenerationConfig GetBiomeGenerationConfig();

	public abstract bool GetAllowCrowdControl();

	public abstract bool GetIsSingleBiomeRun();

	public string GetLocalizedName()
	{
		if (Name.IsValid())
		{
			return Name.GetLocalizedValue();
		}
		return ToString();
	}
}
