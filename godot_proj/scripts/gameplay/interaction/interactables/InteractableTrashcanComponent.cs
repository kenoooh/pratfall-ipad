using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableTrashcanComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public int CoinChance = 50;

	[Export(PropertyHint.None, "")]
	public AudioClip TrashSound;

	[Export(PropertyHint.None, "")]
	public AudioClip CoinSound;

	[Export(PropertyHint.None, "")]
	public float CoinDelay = 1f;

	[Export(PropertyHint.None, "")]
	public PackedScene TrashParticles;

	[Export(PropertyHint.None, "")]
	public PackedScene CoinParticles;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		Trigger.BodyEntered += TriggerOnBodyEntered;
	}

	public void OnExitTree()
	{
		Trigger.BodyEntered -= TriggerOnBodyEntered;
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
		if (eventId == 170)
		{
			HandleTrashed(eventData.GetEvent<NetworkEventBool>().Value);
		}
	}

	private void HandleTrashed(bool spawnCoin)
	{
		Node3D root = GetEntity<Node3D>();
		TrashSound.Play(root.GlobalPosition);
		SpawnParticles(root, TrashParticles);
		if (!spawnCoin)
		{
			return;
		}
		WaitJob.Create(delegate
		{
			if (root.IsValid())
			{
				CoinSound.Play(root.GlobalPosition);
				SpawnParticles(root, CoinParticles);
				if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
				{
					GoldManager.Instance.SaveGoldValue(1);
				}
			}
		}, CoinDelay);
	}

	private void SpawnParticles(Node3D root, PackedScene particleScene)
	{
		GpuParticles3D particles = particleScene.Instantiate(PackedScene.GenEditState.Disabled) as GpuParticles3D;
		root.AddChild(particles, forceReadableName: false, InternalMode.Disabled);
		particles.GlobalPosition = root.GlobalPosition;
		particles.SetEmitting(emitting: true);
		WaitJob.Create(delegate
		{
			if (particles.IsValid())
			{
				particles.QueueFree();
			}
		}, particles.Lifetime);
	}

	private void TriggerOnBodyEntered(Node3D body)
	{
		if (body is RigidBody3DEntity entity && entity.IsValid() && entity.NetworkComponent.IsValid() && entity.NetworkComponent.HasAuthority() && (!entity.InteractableComponent.IsValid() || !entity.InteractableComponent.GetIsCurrentlyBeeingHeld()) && entity.TrashableComponent.IsValid())
		{
			bool spawnCoin = (float)GD.RandRange(0, 10000) / 100f < (float)CoinChance;
			if (!entity.TrashableComponent.HasCoinChance)
			{
				spawnCoin = false;
			}
			Entity.NetworkComponent.SendEvent(170, new NetworkEventBool(spawnCoin), NetworkMessageSendOption.Reliable, "Constants.EventIdTrashcanUsed");
			HandleTrashed(spawnCoin);
			entity.QueueFree();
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
		return ComponentType.InteractableTrashcanComponent;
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
