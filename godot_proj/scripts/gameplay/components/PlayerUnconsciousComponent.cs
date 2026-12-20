using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerUnconsciousComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	[Export(PropertyHint.None, "")]
	public Node3D CameraHeadNode;

	private float unconsciousSeconds = -1f;

	private NetworkVarBool _isUnconscious = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool IsUnconscious => _isUnconscious.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		Entity.NetworkComponent.RegisterVar(_isUnconscious);
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			unconsciousSeconds = -1f;
			SetUnconscious(unconscious: true);
		});
		DeathComponent deathComponent2 = Entity.DeathComponent;
		deathComponent2.OnResurrect = (Action)Delegate.Combine(deathComponent2.OnResurrect, (Action)delegate
		{
			SetUnconscious(unconscious: false);
			ResetPlayerRotation();
		});
		_isUnconscious.OnValueChanged += delegate(bool b)
		{
			InternalSetUnconscious(b);
		};
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 135)
		{
			SetUnconsciousFor(eventData.GetEvent<NetworkEventFloat>().Value);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (unconsciousSeconds > 0f)
		{
			unconsciousSeconds -= (float)delta;
			if (unconsciousSeconds <= 0f)
			{
				SetUnconscious(unconscious: false);
				unconsciousSeconds = -1f;
			}
		}
	}

	private void ResetPlayerRotation()
	{
		Node3D entity = GetEntity<Node3D>();
		Vector3 rotation = entity.GlobalRotation;
		rotation.X = 0f;
		rotation.Z = 0f;
		entity.GlobalRotation = rotation;
	}

	public void RequestSetUnconsciousFor(float seconds)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			SetUnconsciousFor(seconds);
		}
		else
		{
			Entity.NetworkComponent.SendEvent(135, new NetworkEventFloat(seconds), NetworkMessageSendOption.Reliable, "Constants.EventIdSetUnconscious");
		}
	}

	public void SetUnconsciousFor(float seconds)
	{
		if (!_isUnconscious)
		{
			unconsciousSeconds = seconds;
			SetUnconscious(unconscious: true);
		}
	}

	public void SetUnconscious(bool unconscious)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isUnconscious.Value = unconscious;
		}
	}

	public void InternalSetUnconscious(bool unconscious)
	{
		Entity.RagdollComponent.SetRagdollEnabled(unconscious);
		if (unconscious)
		{
			HitSound.Play(GetEntity<RigidBody3D>().GlobalPosition);
			if (Entity.NetworkComponent.HasAuthority())
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Unconscious, new GameEvent<IEntity, int>(Entity, 1));
				Entity.FirstPersonMovementComponent.ProcessMovementInput = false;
				Entity.FirstPersonMovementComponent.ProcessRotationInput = false;
				Entity.InteractionComponent.IsEnabled = false;
			}
		}
		else
		{
			Entity.InteractionComponent.IsEnabled = true;
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.FirstPersonMovementComponent.ProcessMovementInput = true;
				Entity.FirstPersonMovementComponent.ProcessRotationInput = true;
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
		return ComponentType.PlayerUnconsciousComponent;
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
