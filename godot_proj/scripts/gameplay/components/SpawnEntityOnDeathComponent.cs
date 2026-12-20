using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class SpawnEntityOnDeathComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene EntityScene;

	[Export(PropertyHint.None, "")]
	public int SpawnAmount = 1;

	[Export(PropertyHint.None, "")]
	public Node3D[] SpawnTransform;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				for (int i = 0; i < SpawnTransform.Length; i++)
				{
					RigidBody3D rigidBody3D = Network.ComponentManager.SpawnNetworkPrefab(EntityScene).RootNode as RigidBody3D;
					if (SpawnTransform[i].GlobalPosition.IsFinite())
					{
						rigidBody3D.GlobalPosition = SpawnTransform[i].GlobalPosition;
					}
					rigidBody3D.GlobalRotation = SpawnTransform[i].GlobalRotation;
				}
				GetEntity<Node3D>().QueueFree();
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
		return ComponentType.SpawnEntityOnDeathComponent;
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
