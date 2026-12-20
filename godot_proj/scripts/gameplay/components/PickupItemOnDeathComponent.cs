using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PickupItemOnDeathComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene ItemScene;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (Entity.NetworkComponent.HasAuthority() && !HasItemAlready())
			{
				IEntity entity = Network.ComponentManager.SpawnNetworkPrefab(ItemScene).RootNode as IEntity;
				Entity.InteractableHolderComponent.PickupInteractable(entity.InteractableComponent);
			}
		});
	}

	private bool HasItemAlready()
	{
		bool hasItem = false;
		Entity.InventoryComponent.IterateItems(delegate(int i, Node3D item)
		{
			if (item.SceneFilePath == ItemScene.ResourcePath)
			{
				hasItem = true;
			}
		});
		return hasItem;
	}

	public void OnDestroy()
	{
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
		return ComponentType.PickupItemOnDeathComponent;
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
