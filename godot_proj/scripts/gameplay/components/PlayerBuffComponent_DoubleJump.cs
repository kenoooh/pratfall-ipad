using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerBuffComponent_DoubleJump : PlayerBuffComponentBase, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float DoubleJumpMaxTimeSinceJump = 2f;

	[Export(PropertyHint.None, "")]
	public Node3D Shoes;

	[Export(PropertyHint.None, "")]
	public PackedScene JumpParticles;

	[Export(PropertyHint.None, "")]
	public AudioClip DoubleJumpSound;

	private bool _hasDoubleJumped;

	private ulong _timeOfLastGround;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		RegisterNetworkVars(Entity);
	}

	public void OnStart()
	{
		RegisterEvents();
		FirstPersonMovementComponent firstPersonMovementComponent = Entity.FirstPersonMovementComponent;
		firstPersonMovementComponent.OnJump = (Action<bool>)Delegate.Combine(firstPersonMovementComponent.OnJump, new Action<bool>(OnJump));
		FirstPersonMovementComponent firstPersonMovementComponent2 = Entity.FirstPersonMovementComponent;
		firstPersonMovementComponent2.CanDoubleJump = (Func<bool>)Delegate.Combine(firstPersonMovementComponent2.CanDoubleJump, new Func<bool>(CanDoubleJump));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		UnregisterEvents();
		FirstPersonMovementComponent firstPersonMovementComponent = Entity.FirstPersonMovementComponent;
		firstPersonMovementComponent.OnJump = (Action<bool>)Delegate.Remove(firstPersonMovementComponent.OnJump, new Action<bool>(OnJump));
		FirstPersonMovementComponent firstPersonMovementComponent2 = Entity.FirstPersonMovementComponent;
		firstPersonMovementComponent2.CanDoubleJump = (Func<bool>)Delegate.Remove(firstPersonMovementComponent2.CanDoubleJump, new Func<bool>(CanDoubleJump));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 180)
		{
			PlayDoubleJumpEffect();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (base.IsEnabled && Entity.NetworkComponent.HasAuthority() && Entity.FirstPersonMovementComponent.IsGrounded)
		{
			_hasDoubleJumped = false;
			_timeOfLastGround = Time.GetTicksMsec();
		}
	}

	private void OnJump(bool isCayoteTime)
	{
		if (!base.IsEnabled || !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (Entity.FirstPersonMovementComponent.IsGrounded | isCayoteTime)
		{
			_hasDoubleJumped = false;
			return;
		}
		_hasDoubleJumped = true;
		Entity.PlayerFallDamageComponent.ClearFallDamage();
		PlayDoubleJumpEffect();
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(180, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdDoubleJump");
		}
	}

	private void PlayDoubleJumpEffect()
	{
		RigidBody3D root = Entity as RigidBody3D;
		DoubleJumpSound.Play(root.GlobalPosition);
		GpuParticles3D jumpParticles = JumpParticles.Instantiate(PackedScene.GenEditState.Disabled) as GpuParticles3D;
		AddChild(jumpParticles, forceReadableName: false, InternalMode.Disabled);
		jumpParticles.GlobalPosition = GetGlobalPosition();
		jumpParticles.SetEmitting(emitting: true);
		WaitJob.Create(delegate
		{
			if (jumpParticles.IsValid())
			{
				jumpParticles.QueueFree();
			}
		}, jumpParticles.Lifetime + 1.0);
	}

	private bool CanDoubleJump()
	{
		if (!base.IsEnabled)
		{
			return false;
		}
		if (!_hasDoubleJumped)
		{
			if ((float)(Time.GetTicksMsec() - _timeOfLastGround) < DoubleJumpMaxTimeSinceJump * 1000f)
			{
				return true;
			}
			return Entity.FirstPersonMovementComponent.TimeSinceLastJump < DoubleJumpMaxTimeSinceJump;
		}
		return false;
	}

	protected override void OnEffectStart()
	{
		Shoes.SetVisible(visible: true);
	}

	protected override void OnEffectEnd()
	{
		Shoes.SetVisible(visible: false);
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
		return ComponentType.PlayerBuffComponent_DoubleJump;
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
