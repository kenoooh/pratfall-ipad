using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class SpawnGrenadesOnExplosionComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene GrenadeScene;

	[Export(PropertyHint.None, "")]
	public int Amount = 3;

	[Export(PropertyHint.None, "")]
	public float Spread = 0.5f;

	[Export(PropertyHint.None, "")]
	public float Power;

	[Export(PropertyHint.None, "")]
	public AudioClip SplitSound;

	private Vector3 _lastNormal;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		ExplosionComponent explosionComponent = Entity.ExplosionComponent;
		explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, new Action<ExplosionComponent>(OnExplosion));
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, (Action<PhysicsContact>)delegate(PhysicsContact contact)
		{
			_lastNormal = contact.Normal;
		});
	}

	private void OnExplosion(ExplosionComponent obj)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		SplitSound.Play(root.GlobalPosition);
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		for (int i = 0; i < Amount; i++)
		{
			Vector3 dir = Vector3.Zero;
			dir.X = GD.RandRange(-1, 1);
			dir.Y = GD.RandRange(-1, 1);
			dir.Z = GD.RandRange(-1, 1);
			dir = dir.Normalized();
			if (!_lastNormal.IsZeroApprox())
			{
				dir = (_lastNormal + dir * Spread).Normalized();
			}
			SpawnGrenade(dir);
		}
	}

	private void SpawnGrenade(Vector3 direction)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		RigidBody3D obj = Network.ComponentManager.SpawnNetworkPrefab(GrenadeScene).RootNode as RigidBody3D;
		obj.GlobalPosition = root.GlobalPosition + direction * 0.2f;
		obj.ApplyCentralImpulseSafe(direction * Power);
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
		return ComponentType.SpawnGrenadesOnExplosionComponent;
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
