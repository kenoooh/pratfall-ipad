using Godot;

[GlobalClass]
public partial class GameModeProgressionConfig : GameModeBaseConfig
{
	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig BiomeGenerationConfig;

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig BiomeDemoGenerationConfig;

	public override void OnRunStart()
	{
	}

	public override void OnRunEnd(bool success)
	{
	}

	public override int GetWorldSeed()
	{
		return GD.RandRange(-10000, 10000);
	}

	public override BiomeGenerationConfig GetBiomeGenerationConfig()
	{
		return BiomeGenerationConfig;
	}

	public override bool GetAllowCrowdControl()
	{
		return true;
	}

	public override bool GetIsSingleBiomeRun()
	{
		return false;
	}

	public override string ToString()
	{
		return "Progression";
	}
}
