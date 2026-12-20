using Godot;

[GlobalClass]
public partial class GameModeSpeedrunConfig : GameModeBaseConfig
{
	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig[] BiomeGenerationConfigs;

	public override void OnRunStart()
	{
		SpeedrunManager.Instance.StartRun();
	}

	public override void OnRunEnd(bool success)
	{
		if (success)
		{
			GameEventBus.Instance.SendEvent(GameplayTags.Challenge_Win, new GameEvent());
		}
		SpeedrunManager.Instance.EndRun(success);
	}

	public override int GetWorldSeed()
	{
		int week = Helper.GetCalendarWeekAndYear();
		return 666 + week;
	}

	public override BiomeGenerationConfig GetBiomeGenerationConfig()
	{
		int week = Helper.GetCalendarWeekAndYear() - 2;
		return BiomeGenerationConfigs[week % BiomeGenerationConfigs.Length];
	}

	public override bool GetAllowCrowdControl()
	{
		return false;
	}

	public override bool GetIsSingleBiomeRun()
	{
		return true;
	}

	public override string ToString()
	{
		return "Speedrun";
	}
}
