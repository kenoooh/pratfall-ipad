using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerProgressionComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public StatsConfig ChallengeModeStatsConfig;

	[Export(PropertyHint.None, "")]
	public StatsConfig CustomModeStatsConfig;

	[Export(PropertyHint.None, "")]
	public StatsConfig ProgressionModeStatsConfig;

	[Export(PropertyHint.None, "")]
	public StatsConfig[] ProgressionStatsConfig;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public bool IsModeUnlocked(ProgressionMode mode)
	{
		return mode switch
		{
			ProgressionMode.Standard => true, 
			ProgressionMode.Challenge => Entity.StatsRuntimeComponent.IsUnlocked(ChallengeModeStatsConfig), 
			ProgressionMode.Custom => Entity.StatsRuntimeComponent.IsUnlocked(CustomModeStatsConfig), 
			ProgressionMode.Progression => Entity.StatsRuntimeComponent.IsUnlocked(ProgressionModeStatsConfig), 
			_ => false, 
		};
	}

	public bool IsDifficultyUnlocked(DifficultyLevel level)
	{
		switch (level)
		{
		case DifficultyLevel.Easy:
			return true;
		case DifficultyLevel.Peaceful:
			return true;
		case DifficultyLevel.Normal:
			return true;
		default:
		{
			int index = (int)(level - 3);
			return Entity.StatsRuntimeComponent.IsUnlocked(ProgressionStatsConfig[index]);
		}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerProgressionComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
