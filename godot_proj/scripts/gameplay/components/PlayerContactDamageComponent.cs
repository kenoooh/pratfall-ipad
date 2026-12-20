using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerContactDamageComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float DamageInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip DamageSound;

	private float _currentTime;

	private MaterialConfig _lastMaterial;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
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
		if (eventId == 128)
		{
			ShowDamageEffect();
		}
	}

	public void ApplyDamageFrom(MaterialConfig config, bool resetTime = true)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_lastMaterial = config;
			if (resetTime)
			{
				_currentTime = 0f;
			}
			Entity.HitPointsComponent.TakeDamage(config.Damage);
			Entity.NetworkComponent.SendEvent(128, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdContactDamage");
			ShowDamageEffect();
			PlayerHudController.Instance.ShowDamageVignette();
		}
	}

	private void ShowDamageEffect()
	{
		Node3D root = GetEntity<Node3D>();
		DamageSound.Play(root.GlobalPosition);
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || Entity.DeathComponent.IsDead() || Entity.RagdollComponent.IsRagdollEnabled)
		{
			return;
		}
		MaterialConfig material = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (!Entity.FirstPersonMovementComponent.IsGrounded)
		{
			return;
		}
		if (material != _lastMaterial)
		{
			_currentTime = 0f;
			_lastMaterial = material;
		}
		if (material.IsValid() && material.Damage > 0)
		{
			_currentTime += (float)delta;
			if (_currentTime > DamageInterval)
			{
				_currentTime -= DamageInterval;
				ApplyDamageFrom(material, resetTime: false);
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
		return ComponentType.PlayerContactDamageComponent;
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
