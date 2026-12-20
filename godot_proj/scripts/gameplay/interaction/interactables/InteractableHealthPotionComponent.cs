using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableHealthPotionComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public ushort HealthValue = 50;

	[Export(PropertyHint.None, "")]
	public GameplayTag AteTag;

	public Action<IEntity> OnApplyHealthPotion;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				ApplyHealthPotion(component.GetEntity<Player>());
			}
			else
			{
				if (AteTag.IsValid())
				{
					GameEventBus.Instance.SendEvent(AteTag, new GameEvent<IEntity>(component.Entity));
				}
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Ate, new GameEvent<IEntity, IEntity>(component.Entity, Entity));
			}
		});
	}

	public void ApplyHealthPotion(IEntity entity)
	{
		OnApplyHealthPotion?.Invoke(entity);
		int health = entity.PlayerHealthComponent.CurrentTotalHealth;
		entity.HitPointsComponent.Heal(HealthValue);
		int healed = entity.PlayerHealthComponent.CurrentTotalHealth - health;
		if (AteTag.IsValid())
		{
			GameEventBus.Instance.SendEvent(AteTag, new GameEvent<IEntity>(entity));
		}
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Ate, new GameEvent<IEntity, IEntity>(entity, Entity));
		GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Heal, new GameEvent<IEntity, float>(entity, healed));
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (root.NetworkComponent.HasAuthority())
		{
			root.QueueFree();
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
		return ComponentType.InteractableHealthPotionComponent;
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
