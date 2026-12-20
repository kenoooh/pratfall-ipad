using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableSetUnconsciousComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float Duration = 5f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableHealthPotionComponent interactableHealthPotionComponent = Entity.InteractableHealthPotionComponent;
		interactableHealthPotionComponent.OnApplyHealthPotion = (Action<IEntity>)Delegate.Combine(interactableHealthPotionComponent.OnApplyHealthPotion, (Action<IEntity>)delegate(IEntity entity)
		{
			if (entity.NetworkComponent.HasAuthority() && !entity.PlayerBuffComponent_KnockbackResistance.IsEnabled)
			{
				entity.PlayerUnconsciousComponent.SetUnconsciousFor(Duration);
				entity.PlayerBuffComponent_GrapeJuice.EnableForSeconds(4f);
			}
		});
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
		return ComponentType.InteractableSetUnconsciousComponent;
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
