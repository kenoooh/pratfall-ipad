using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableBatHornComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Range = 10;

	[Export(PropertyHint.None, "")]
	public float PlayerPushbackForce = 500f;

	[Export(PropertyHint.None, "")]
	public AudioClip HonkClip;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyClip;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D BigShockwaveParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D SmallShockwaveParticles;

	[Export(PropertyHint.None, "")]
	public Node3D NodeFull;

	[Export(PropertyHint.None, "")]
	public Node3D NodeEmpty;

	private NetworkVarBool _wasUsed = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_wasUsed);
		NodeFull.Visible = true;
		NodeEmpty.Visible = false;
		_wasUsed.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				NodeFull.Visible = false;
				NodeEmpty.Visible = true;
			}
			else
			{
				NodeFull.Visible = true;
				NodeEmpty.Visible = false;
			}
		};
	}

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			Node3D entity = GetEntity<Node3D>();
			if (Entity.NetworkComponent.HasAuthority())
			{
				if (!_wasUsed)
				{
					Honk();
					Entity.NetworkComponent.SendEvent(167, new NetworkEventBool(value: true), NetworkMessageSendOption.Reliable, "Constants.EventIdUseAirHorn");
					_wasUsed.Value = true;
					if (NodeInstanceRegistry.Instance.GetInstancesDict().TryGetValue(typeof(BatFlyingMovementComponent), out var value) && value != null && value.Count > 0)
					{
						foreach (Node item in value)
						{
							BatFlyingMovementComponent batFlyingMovementComponent = item as BatFlyingMovementComponent;
							if (batFlyingMovementComponent.GetEntity<Node3D>().GlobalPosition.DistanceSquaredTo(entity.GlobalPosition) <= (float)(Range * Range) && batFlyingMovementComponent.IsValid())
							{
								batFlyingMovementComponent.KnockbackAndKillFrom(entity.GlobalPosition);
							}
						}
					}
					{
						foreach (Player current in PlayerManager.Instance.GetAllPlayer())
						{
							if (current != Player.LocalPlayer && !current.PlayerBuffComponent_KnockbackResistance.IsEnabled && current.GlobalPosition.DistanceSquaredTo(entity.GlobalPosition) <= (float)(Range * Range))
							{
								Vector3 vector = (current.GlobalPosition - Player.LocalPlayer.GlobalPosition).Normalized();
								vector.Y += 0.2f;
								vector = vector.Normalized().Normalized() * PlayerPushbackForce;
								current.FirstPersonMovementComponent.KnockbackPlayer(vector);
							}
						}
						return;
					}
				}
				EmptyClip.Play(entity.GlobalPosition);
				Entity.NetworkComponent.SendEvent(167, new NetworkEventBool(value: false), NetworkMessageSendOption.Reliable, "Constants.EventIdUseAirHorn");
			}
		});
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
		if (eventId == 167)
		{
			if (eventData.GetEvent<NetworkEventBool>().Value)
			{
				Honk();
				return;
			}
			Node3D root = GetEntity<Node3D>();
			EmptyClip.Play(root.GlobalPosition);
		}
	}

	private void Honk()
	{
		Node3D root = GetEntity<Node3D>();
		HonkClip.Play(root.GlobalPosition);
		BigShockwaveParticles.SetEmitting(emitting: true);
		SmallShockwaveParticles.SetEmitting(emitting: true);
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
		return ComponentType.InteractableBatHornComponent;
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
