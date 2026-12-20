using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerCrumbleBootComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public float Radius = 1.5f;

	[Export(PropertyHint.None, "")]
	public float Delay = 3f;

	[Export(PropertyHint.None, "")]
	public AudioClip PreCrumbleClip;

	[Export(PropertyHint.None, "")]
	public AudioClip CrumbleClip;

	private Vector3 _lastPosition;

	private bool _wasGrounded;

	private NetworkVarBool _enabled = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool IsEnabled => _enabled.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_enabled);
		_enabled.OnValueChanged += delegate
		{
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
		if (eventId == 171)
		{
			NetworkEventVector3 e = eventData.GetEvent<NetworkEventVector3>();
			PreCrumbleClip.Play(e.Value);
		}
		if (eventId == 172)
		{
			Crumble(eventData.GetEvent<NetworkEventVector3>().Value);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (Entity.NetworkComponent.HasAuthority() && !Entity.DeathComponent.IsDead() && Enabled)
		{
			if (_wasGrounded != Entity.FirstPersonMovementComponent.IsGrounded)
			{
				_wasGrounded = Entity.FirstPersonMovementComponent.IsGrounded;
				ApplyGround(root.GlobalPosition);
			}
			if (Entity.FirstPersonMovementComponent.IsGrounded && _lastPosition.DistanceSquaredTo(root.GlobalPosition) > Radius * Radius / 4f)
			{
				_lastPosition = root.GlobalPosition;
				ApplyGround(root.GlobalPosition);
			}
		}
	}

	private void ApplyGround(Vector3 pos)
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null || Entity.FirstPersonMovementComponent.CurrentGroundMaterial != Material)
		{
			return;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(171, new NetworkEventVector3(pos), NetworkMessageSendOption.Reliable, "Constants.EventIdCrumbleDestroyStart");
		}
		PreCrumbleClip.Play(pos);
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				Entity.NetworkComponent.SendEvent(172, new NetworkEventVector3(pos), NetworkMessageSendOption.Reliable, "Constants.EventIdCrumbleDestroyEnd");
				Crumble(pos);
			}
		}, Delay);
	}

	private void Crumble(Vector3 pos)
	{
		CrumbleClip.Play(pos);
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, Radius, null, cut: true);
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
		return ComponentType.PlayerCrumbleBootComponent;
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
