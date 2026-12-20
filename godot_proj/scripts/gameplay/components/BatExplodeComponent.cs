using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BatExplodeComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float DistanceToExplode = 3f;

	[Export(PropertyHint.None, "")]
	public float GravityScale = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D FuseAudioPlayer;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D FuseParticles;

	private NetworkVarBool _hasTarget = new NetworkVarBool();

	private float _raycastTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_hasTarget);
		_hasTarget.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				Entity.ExplosionComponent.StartDetonation();
				FuseAudioPlayer.Play();
				if (FuseParticles.IsValid())
				{
					FuseParticles.Emitting = true;
				}
			}
			else
			{
				Entity.ExplosionComponent.StopDetonation();
				FuseAudioPlayer.Stop();
				if (FuseParticles.IsValid())
				{
					FuseParticles.Emitting = false;
				}
			}
		};
	}

	public void OnStart()
	{
		ExplosionComponent explosionComponent = Entity.ExplosionComponent;
		explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, (Action<ExplosionComponent>)delegate
		{
			FuseAudioPlayer.Stop();
			if (FuseParticles.IsValid())
			{
				FuseParticles.Emitting = false;
			}
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.DeathComponent.Kill();
			}
		});
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, (Action<Vector3, IEntity>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_hasTarget.Value = true;
			}
		});
	}

	public override void _PhysicsProcess(double delta)
	{
		if (PlayerManager.Instance.AreAllPlayersPaused || !Entity.NetworkComponent.HasAuthority() || (bool)_hasTarget || !Entity.BatFlyingMovementComponent.HasTarget || !Entity.BatFlyingMovementComponent.Target.IsValid())
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		if (_raycastTimer < 0.3f)
		{
			_raycastTimer += (float)delta;
			return;
		}
		_raycastTimer = 0f;
		if (root.IsValid())
		{
			float dist = Entity.BatFlyingMovementComponent.Target.GlobalPosition.DistanceTo(root.GlobalPosition);
			Vector3 from = root.GlobalPosition;
			Vector3 to = Entity.BatFlyingMovementComponent.Target.GlobalPosition;
			if (Entity.BatFlyingMovementComponent.Target is Player player && player.IsValid())
			{
				to = player.GlobalPosition + player.PlayerHeight * Vector3.Up * 0.5f;
			}
			if (!PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, from, to, out var _, out var _, out var _) && dist < DistanceToExplode)
			{
				_hasTarget.Value = true;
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
		return ComponentType.BatExplodeComponent;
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
