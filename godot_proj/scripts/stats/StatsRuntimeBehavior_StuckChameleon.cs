using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_StuckChameleon : StatsRuntimeBehavior_Bool
{
	[Export(PropertyHint.None, "")]
	public byte ChameleonMaterialId;

	protected override bool IsValidEvent(IGameEvent eventData)
	{
		if (eventData is GameEvent<MaterialConfig> e && e.Value.IsValid() && e.Value.MaterialId == ChameleonMaterialId)
		{
			return true;
		}
		return false;
	}
}
