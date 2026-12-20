using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableTeleporterComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D TargetPosition;

	[Export(PropertyHint.None, "")]
	public float EffectDelay = 5f;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public Node3D WormHolePosition;

	[Export(PropertyHint.None, "")]
	public float WormHoleAnimationPreloadTime = 0.5f;

	private Vector3 _throwPosition;

	private JobHandle _teleportJob;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate
		{
			Entity.ExplosionComponent.StartDetonation();
			_throwPosition = GetEntity<Node3D>().GlobalPosition;
		});
		InteractableComponent interactable2 = Interactable;
		interactable2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable2.OnPickedUp, (Action<InteractableComponent, InteractableHolderComponent>)delegate
		{
			Entity.ExplosionComponent.StopDetonation();
		});
		ExplosionComponent explosionComponent = Entity.ExplosionComponent;
		explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, (Action<ExplosionComponent>)delegate
		{
			Interactable.IsInteractable = false;
			Node3D root = GetEntity<Node3D>();
			Particles.Reparent(root.GetParent());
			Particles.Emitting = true;
			Player targetPlayer = null;
			if (Entity.NetworkComponent.HasAuthority())
			{
				targetPlayer = GetTargetPlayer(_throwPosition);
				if (!targetPlayer.IsValid())
				{
					targetPlayer = Player.LocalPlayer;
				}
				if (targetPlayer.IsValid())
				{
					targetPlayer.PlayerTeleportEffectComponent.PlayEffect(EffectDelay);
				}
			}
			WaitJob.Create(delegate
			{
				if (root.IsValid() && ExplosionManager.Instance.IsValid())
				{
					ExplosionManager.Instance.PlayWormholeAnimation(WormHolePosition.GlobalPosition);
				}
			}, EffectDelay - WormHoleAnimationPreloadTime);
			Job.Cancel(ref _teleportJob);
			_teleportJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					Particles.Emitting = false;
					if (Entity.NetworkComponent.HasAuthority() && targetPlayer.IsValid())
					{
						targetPlayer.RequestTeleport(TargetPosition.GlobalPosition);
					}
				}
			}, EffectDelay);
		});
		if (LevelManager.Instance.IsValid())
		{
			LevelManager instance = LevelManager.Instance;
			instance.OnPreLevelUnload = (Action)Delegate.Combine(instance.OnPreLevelUnload, new Action(OnPreLevelLoad));
		}
	}

	private void OnPreLevelLoad()
	{
		if (this.IsValid() && _teleportJob.IsValid())
		{
			Job.Cancel(ref _teleportJob);
		}
	}

	public void OnDestroy()
	{
		if (Particles.IsValid())
		{
			Particles.QueueFree();
		}
		if (LevelManager.Instance.IsValid())
		{
			LevelManager instance = LevelManager.Instance;
			instance.OnPreLevelUnload = (Action)Delegate.Remove(instance.OnPreLevelUnload, new Action(OnPreLevelLoad));
		}
	}

	private Player GetTargetPlayer(Vector3 fromPos)
	{
		Player target = null;
		float distance = 0f;
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player != Player.LocalPlayer && player.IsValid())
			{
				float dist = player.GlobalPosition.DistanceTo(fromPos);
				if (dist > distance)
				{
					distance = dist;
					target = player;
				}
			}
		}
		return target;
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
		return ComponentType.InteractableTeleporterComponent;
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
