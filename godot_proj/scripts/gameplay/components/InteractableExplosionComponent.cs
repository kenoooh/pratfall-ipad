using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableExplosionComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public float Radius = 3f;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialConfig;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ExplodeActivation;

	[Export(PropertyHint.None, "")]
	public float DetonationDamage = 500f;

	[Export(PropertyHint.None, "")]
	public float AutoTriggerDelay = -1f;

	[Export(PropertyHint.None, "")]
	public float AutoTriggerForce = 20f;

	private float _startGravityScale;

	private NetworkVarBool _triggered = new NetworkVarBool();

	private JobHandle _detonateJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_triggered);
		ExplodeActivation = ExplodeActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Entity.NetworkComponent.HasAuthority() && _triggered.Value)
			{
				TriggerExplosion();
			}
		});
		InteractableComponent interactableComponent = InteractableComponent;
		interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactableComponent.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent holderComponent, bool thrown)
		{
			if (Entity.NetworkComponent.HasAuthority() & thrown)
			{
				_triggered.Value = true;
			}
			if (Entity.NetworkComponent.HasAuthority() && AutoTriggerDelay > 0f && !thrown)
			{
				Job.Cancel(ref _detonateJob);
				_detonateJob = WaitJob.Create(delegate
				{
					if (this.IsValid() && !_triggered.Value)
					{
						RigidBody3D entity = GetEntity<RigidBody3D>();
						if (entity.IsValid())
						{
							Vector3 zero = Vector3.Zero;
							zero.X = GD.RandRange(-1, 1);
							zero.Y = GD.RandRange(-1, 1);
							zero.Z = GD.RandRange(-1, 1);
							entity.ApplyCentralImpulseSafe(zero * AutoTriggerForce);
							TriggerExplosion();
						}
					}
				}, AutoTriggerDelay);
			}
		});
		InteractableComponent interactableComponent2 = InteractableComponent;
		interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactableComponent2.OnPickedUp, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_triggered.Value = false;
				Job.Cancel(ref _detonateJob);
			}
		});
	}

	private void TriggerExplosion()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.CanChangeOwner = false;
			_triggered.Value = true;
			Node3D root = GetEntity<Node3D>();
			ExplosionManager.Instance.SpawnExplosionInNetwork(root.GlobalPosition, Radius, DetonationDamage, 1f, MaterialConfig);
		}
	}

	public void OnDestroy()
	{
		ExplodeActivation.CleanupIfNotNull();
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
		return ComponentType.InteractableExplosionComponent;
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
