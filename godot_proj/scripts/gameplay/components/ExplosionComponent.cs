using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ExplosionComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float DetonationDelay = 3f;

	[Export(PropertyHint.None, "")]
	public float DetonationRadius = 5f;

	[Export(PropertyHint.None, "")]
	public float DetonationDamage = 500f;

	[Export(PropertyHint.None, "")]
	public bool SetInvisibleOnExplosion;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialConfig;

	[Export(PropertyHint.None, "")]
	public bool AutoExplode;

	[Export(PropertyHint.None, "")]
	public AudioClip TriggerAudio;

	[Export(PropertyHint.None, "")]
	public bool IsRandomExplosion;

	public Action<ExplosionComponent> OnStartDetonation;

	public Action<ExplosionComponent> OnStopDetonation;

	public Action<ExplosionComponent> OnExplosion;

	private JobHandle _detonateJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (AutoExplode)
		{
			StartDetonation();
		}
	}

	public void StartDetonation()
	{
		if (_detonateJob.IsValid())
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		TriggerAudio.Play(root.GlobalPosition);
		OnStartDetonation?.Invoke(this);
		_detonateJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				Detonate();
			}
		}, DetonationDelay);
	}

	public void StopDetonation()
	{
		OnStopDetonation?.Invoke(this);
		Job.Cancel(ref _detonateJob);
	}

	protected virtual void Detonate()
	{
		if (!this.IsValid())
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		if (root is RigidBody3D rigidBody3D)
		{
			rigidBody3D.Freeze = true;
		}
		if (SetInvisibleOnExplosion)
		{
			root.Visible = false;
		}
		OnExplosion?.Invoke(this);
		root.SetPhysicsProcess(enable: false);
		Helper.IterateChildrenRecursively(root, (Node child) => false, delegate(CollisionShape3D child)
		{
			child.Disabled = true;
		});
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (DetonationRadius > 0f)
		{
			ExplosionManager.Instance.SpawnExplosionInNetwork(root.GlobalPosition, DetonationRadius, DetonationDamage, 1f, MaterialConfig, IsRandomExplosion);
		}
		Entity.NetworkComponent.CanChangeOwner = false;
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				root.QueueFree();
			}
		}, 6.0);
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
		return ComponentType.ExplosionComponent;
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
