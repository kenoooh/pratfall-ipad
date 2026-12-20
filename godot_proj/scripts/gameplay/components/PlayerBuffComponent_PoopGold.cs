using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerBuffComponent_PoopGold : PlayerBuffComponentBase, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D SpawnTransform;

	[Export(PropertyHint.None, "")]
	public float SpawnInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip PoopGoldSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D PoopParticleOneShot;

	private float _localTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		RegisterNetworkVars(Entity);
	}

	public void OnStart()
	{
		RegisterEvents();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		UnregisterEvents();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 181)
		{
			RigidBody3D root = Entity as RigidBody3D;
			PoopGoldSound.Play(root.GlobalPosition);
			PoopParticleOneShot.Restart();
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (base.IsEnabled && Entity.NetworkComponent.HasAuthority())
		{
			_localTime += (float)delta;
			if (_localTime >= SpawnInterval)
			{
				_localTime -= SpawnInterval;
				SpawnGold();
				RigidBody3D root = Entity as RigidBody3D;
				PoopGoldSound.Play(root.GlobalPosition);
				PoopParticleOneShot.Restart();
				Entity.NetworkComponent.SendEvent(181, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdTriggerEffect");
			}
		}
	}

	private void SpawnGold()
	{
		GoldManager.Instance.SpawnGold(SpawnTransform.GlobalPosition, SpawnTransform.GlobalBasis.Z, 2f, is5G: false, isExplosionSpawn: false, randomNormal: false);
	}

	protected override void OnEffectStart()
	{
		_localTime = 0f;
	}

	protected override void OnEffectEnd()
	{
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
		return ComponentType.PlayerBuffComponent_PoopGold;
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
