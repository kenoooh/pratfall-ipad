using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractablePickupItemComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent[] Interactables;

	[Export(PropertyHint.None, "")]
	public Node3D[] InteractableVisuals;

	[Export(PropertyHint.None, "")]
	public PackedScene ItemScene;

	[Export(PropertyHint.None, "")]
	public bool DropOnDeath = true;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		for (int i = 0; i < Interactables.Length; i++)
		{
			int index = i;
			InteractableComponent obj = Interactables[i];
			obj.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(obj.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
			{
				IEntity entity = Network.ComponentManager.SpawnNetworkPrefab(ItemScene).RootNode as IEntity;
				component.InteractableHolder.PickupInteractable(entity.InteractableComponent);
			});
			obj.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(obj.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
			{
				Interactables[index].IsInteractable = false;
				InteractableVisuals[index].Visible = false;
			});
		}
		if (!DropOnDeath)
		{
			return;
		}
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				for (int j = 0; j < Interactables.Length; j++)
				{
					if (Interactables[j].IsInteractable)
					{
						Node3D node3D = Network.ComponentManager.SpawnNetworkPrefab(ItemScene).RootNode as Node3D;
						if (InteractableVisuals[j].GlobalPosition.IsFinite())
						{
							node3D.GlobalPosition = InteractableVisuals[j].GlobalPosition;
						}
					}
				}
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
		return ComponentType.InteractablePickupItemComponent;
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
