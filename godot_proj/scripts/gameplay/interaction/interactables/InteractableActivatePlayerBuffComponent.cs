using System;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableActivatePlayerBuffComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public int Duration = 60;

	[Export(PropertyHint.None, "")]
	public Array<PlayerBuffType> Buffs;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableHealthPotionComponent interactableHealthPotionComponent = Entity.InteractableHealthPotionComponent;
		interactableHealthPotionComponent.OnApplyHealthPotion = (Action<IEntity>)Delegate.Combine(interactableHealthPotionComponent.OnApplyHealthPotion, (Action<IEntity>)delegate(IEntity entity)
		{
			if (entity.NetworkComponent.HasAuthority())
			{
				Helper.IterateChildrenRecursively(entity as Node3D, (Node node) => false, delegate(PlayerBuffComponentBase cmp)
				{
					if (Buffs.Contains(cmp.BuffType))
					{
						cmp.EnableForSeconds(Duration);
					}
				});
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
		return ComponentType.InteractableActivatePlayerBuffComponent;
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
