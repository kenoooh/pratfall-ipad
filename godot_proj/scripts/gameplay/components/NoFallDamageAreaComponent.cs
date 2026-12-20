using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class NoFallDamageAreaComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public bool CancelFallDamageContinuously = true;

	[Export(PropertyHint.None, "")]
	public AudioClip LandingSound;

	[Export(PropertyHint.None, "")]
	public bool Bounce = true;

	private List<Player> _playersInBody = new List<Player>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		Trigger.BodyEntered += TriggerOnBodyEntered;
		Trigger.BodyExited += TriggerOnBodyExited;
	}

	public void OnExitTree()
	{
		if (Trigger.IsValid())
		{
			Trigger.BodyEntered -= TriggerOnBodyEntered;
			Trigger.BodyExited -= TriggerOnBodyExited;
		}
	}

	public void OnDestroy()
	{
		if (!this.IsValid())
		{
			return;
		}
		foreach (Player player in _playersInBody)
		{
			if (player.IsValid())
			{
				PlayerFallDamageComponent playerFallDamageComponent = player.PlayerFallDamageComponent;
				playerFallDamageComponent.OnBeforeDamage = (Func<IEntity, Vector3, float, float>)Delegate.Remove(playerFallDamageComponent.OnBeforeDamage, new Func<IEntity, Vector3, float, float>(OnBeforeDamage));
			}
		}
		_playersInBody.Clear();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!CancelFallDamageContinuously)
		{
			return;
		}
		foreach (Player item in _playersInBody)
		{
			item.PlayerFallDamageComponent.ClearFallDamage();
		}
	}

	private void TriggerOnBodyEntered(Node3D body)
	{
		if (body is Player player)
		{
			PlayerFallDamageComponent playerFallDamageComponent = player.PlayerFallDamageComponent;
			playerFallDamageComponent.OnBeforeDamage = (Func<IEntity, Vector3, float, float>)Delegate.Combine(playerFallDamageComponent.OnBeforeDamage, new Func<IEntity, Vector3, float, float>(OnBeforeDamage));
			_playersInBody.Add(player);
		}
	}

	private void TriggerOnBodyExited(Node3D body)
	{
		if (body is Player player)
		{
			PlayerFallDamageComponent playerFallDamageComponent = player.PlayerFallDamageComponent;
			playerFallDamageComponent.OnBeforeDamage = (Func<IEntity, Vector3, float, float>)Delegate.Remove(playerFallDamageComponent.OnBeforeDamage, new Func<IEntity, Vector3, float, float>(OnBeforeDamage));
			_playersInBody.Remove(player);
		}
	}

	private float OnBeforeDamage(IEntity entity, Vector3 velocity, float damage)
	{
		if (!this.IsValid())
		{
			return damage;
		}
		if (!Bounce)
		{
			return 0f;
		}
		if (damage == 0f)
		{
			return 0f;
		}
		if (!entity.IsEntityValid())
		{
			return 0f;
		}
		RigidBody3DEntity root = entity as RigidBody3DEntity;
		if (root.IsValid())
		{
			Vector3 impulse = -velocity.Reflect(Vector3.Up) * 0.5f * root.Mass;
			root.ApplyCentralImpulseSafe(impulse);
			LandingSound.Play(root.GlobalPosition);
		}
		return 0f;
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
		return ComponentType.NoFallDamageAreaComponent;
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
