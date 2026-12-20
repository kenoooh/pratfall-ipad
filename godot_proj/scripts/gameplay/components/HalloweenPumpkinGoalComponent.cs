using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class HalloweenPumpkinGoalComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public CosmeticConfig CosmeticConfig;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void TriggerScoreGoal()
	{
		if (HalloweenManager.Instance.IsValid() && HalloweenManager.Instance.IsEventInProgress)
		{
			HalloweenManager.Instance.UnlockCosmetic(CosmeticConfig);
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.HalloweenPumpkinGoalComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
