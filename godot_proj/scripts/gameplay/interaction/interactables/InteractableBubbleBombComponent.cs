using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableBubbleBombComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene BubbleScene;

	[Export(PropertyHint.None, "")]
	public AudioClip ExplosionClip;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		ExplosionComponent explosionComponent = Entity.ExplosionComponent;
		explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, new Action<ExplosionComponent>(OnExplosion));
	}

	public void OnDestroy()
	{
		ExplosionComponent explosionComponent = Entity.ExplosionComponent;
		explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent.OnExplosion, new Action<ExplosionComponent>(OnExplosion));
	}

	private void OnExplosion(ExplosionComponent obj)
	{
		Node3D root = GetEntity<Node3D>();
		ExplosionClip.Play(root.GlobalPosition);
		if (Entity.NetworkComponent.HasAuthority())
		{
			Node3D entity = Network.ComponentManager.SpawnNetworkPrefab(BubbleScene).RootNode as Node3D;
			if (entity.IsValid())
			{
				entity.GlobalPosition = root.GlobalPosition;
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
		return ComponentType.InteractableBubbleBombComponent;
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
