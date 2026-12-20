using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableFeedFoodToPlayer : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void RegisterInteractableCallbacks()
	{
		InteractableComponent interactable = Interactable;
		interactable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(interactable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			if (Entity.DeathComponent.IsDead())
			{
				return false;
			}
			if (component.Entity == Entity)
			{
				return false;
			}
			return component.CurrentlyHeldInteractable.IsValid() && component.CurrentlyHeldInteractable.Entity.InteractableHealthPotionComponent.IsValid();
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable2.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			InteractableComponent currentlyHeldInteractable = component.CurrentlyHeldInteractable;
			if (currentlyHeldInteractable.IsValid())
			{
				IEntity entity = currentlyHeldInteractable.Entity;
				if (entity.IsEntityValid())
				{
					InteractableHealthPotionComponent interactableHealthPotionComponent = entity.InteractableHealthPotionComponent;
					if (interactableHealthPotionComponent.IsValid())
					{
						interactableHealthPotionComponent.ApplyHealthPotion(Entity);
					}
				}
			}
		});
	}

	public void OnStart()
	{
		RegisterInteractableCallbacks();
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
		return ComponentType.InteractableFeedFoodToPlayer;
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
