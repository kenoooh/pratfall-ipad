using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerReviveComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent ReviveInteractable;

	[Export(PropertyHint.None, "")]
	public int ReviveHealth = 1;

	[Export(PropertyHint.None, "")]
	public AudioClip DirectReviveSound;

	[Export(PropertyHint.None, "")]
	public AudioClip IndirectReviveSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ReviveParticles;

	private int _reviveEffectId;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void RegisterInteractableCallbacks()
	{
		InteractableComponent reviveInteractable = ReviveInteractable;
		reviveInteractable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(reviveInteractable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)delegate
		{
			Player entity = GetEntity<Player>();
			if (entity.IsValid() && entity.IsLocalPlayer())
			{
				return false;
			}
			return !CustomGameManager.GetGameSettings(CustomGameSettings.DisableDirectRevive, defaultValue: false) && Entity.DeathComponent.IsDead();
		});
		InteractableComponent reviveInteractable2 = ReviveInteractable;
		reviveInteractable2.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(reviveInteractable2.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent cmp, InteractableComponent interactable)
		{
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Revived_Player_Direct, new GameEvent<IEntity>(cmp.Entity));
			RequestRevive(ReviveInteractable.GlobalPosition, ReviveHealth, freeze: true, directRevive: true);
		});
		InteractableComponent reviveInteractable3 = ReviveInteractable;
		reviveInteractable3.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(reviveInteractable3.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			DirectReviveSound.Play(ReviveInteractable.GlobalPosition);
		});
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(NetworkEventReceived));
		RegisterInteractableCallbacks();
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		if (Entity.NetworkComponent.HasAuthority() && Entity.DeathComponent.IsDead())
		{
			Entity.DeathComponent.Resurrect();
			Entity.HitPointsComponent.HealFull();
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(NetworkEventReceived));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void NetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 111)
		{
			NetworkRequestReviveEvent e = eventData.GetEvent<NetworkRequestReviveEvent>();
			Revive(e.Pos, e.Health, e.Freeze, e.DirectRevive, e.PlayEffects, e.ByStatue);
		}
	}

	public void RequestRevive(Vector3 pos, int health, bool freeze = true, bool directRevive = false, bool playEffects = false, bool byStatue = false)
	{
		Revive(pos, health, freeze, directRevive, playEffects, byStatue);
		Entity.NetworkComponent.SendEvent(111, new NetworkRequestReviveEvent(pos, health, freeze, directRevive, playEffects, byStatue), NetworkMessageSendOption.Reliable, "Constants.EventIdRequestRevive");
	}

	private void Revive(Vector3 pos, int health, bool freeze, bool directRevive = false, bool playEffects = true, bool byStatue = false)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (Entity.NetworkComponent.HasAuthority() && Entity.DeathComponent.IsDead())
		{
			if (byStatue)
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Revived_Player_Statue, new GameEvent<IEntity>(Entity));
			}
			Entity.DeathComponent.Resurrect();
			Entity.HitPointsComponent.Heal((ushort)health);
			if (pos.IsFinite())
			{
				root.GlobalPosition = pos;
			}
			root.LinearVelocity = Vector3.Zero;
		}
		if (!directRevive)
		{
			IndirectReviveSound.Play(root.GlobalPosition);
		}
		if (!playEffects)
		{
			return;
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				ReviveParticles.Restart();
				GpuParticles3D particles = ReviveParticles;
				int effectId = ++_reviveEffectId;
				WaitJob.Create(delegate
				{
					if (particles.IsValid() && effectId == _reviveEffectId)
					{
						particles.Emitting = false;
					}
				}, (float)(particles.Lifetime / Mathf.Max(particles.SpeedScale, 0.01)) + 0.2f);
			}
		}, 0.10000000149011612);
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
		return ComponentType.PlayerReviveComponent;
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
