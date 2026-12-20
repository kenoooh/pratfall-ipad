using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerMovementSoundComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Ground Hit")]
	[Export(PropertyHint.None, "")]
	public AudioClip GroundHitClip;

	[ExportCategory("Footsteps")]
	[Export(PropertyHint.None, "")]
	public PackedScene FootStepDecalScene;

	[Export(PropertyHint.None, "")]
	public float FootStepDistance = 0.1f;

	[Export(PropertyHint.None, "")]
	public bool EnemyDetectable = true;

	[Export(PropertyHint.None, "")]
	public AudioClip FootStepSoundClip;

	[Export(PropertyHint.None, "")]
	public AudioClip HeavyFootStepSoundClip;

	[Export(PropertyHint.None, "")]
	public float FootStepDuration = 15f;

	[Export(PropertyHint.None, "")]
	public float SprintMultiplier = 0.8f;

	[ExportCategory("Jump")]
	[Export(PropertyHint.None, "")]
	public AudioClip JumpSoundClip;

	[Export(PropertyHint.None, "")]
	public AudioClip LandAfterJumpSoundClip;

	private NodePool<Node3D> _footstepPool;

	private Vector3 _lastFootStepPosition;

	private bool _wasGrounded;

	private bool _flipFootstepDecal;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_footstepPool = new NodePool<Node3D>(FootStepDecalScene, 30);
		FirstPersonMovementComponent firstPersonMovementComponent = Entity.FirstPersonMovementComponent;
		firstPersonMovementComponent.OnJump = (Action<bool>)Delegate.Combine(firstPersonMovementComponent.OnJump, new Action<bool>(OnJump));
	}

	public void OnDestroy()
	{
		if (_footstepPool.IsValid())
		{
			_footstepPool.Destroy();
		}
		FirstPersonMovementComponent firstPersonMovementComponent = Entity.FirstPersonMovementComponent;
		firstPersonMovementComponent.OnJump = (Action<bool>)Delegate.Remove(firstPersonMovementComponent.OnJump, new Action<bool>(OnJump));
	}

	private void OnJump(bool isCayoteTime)
	{
		Node3D root = GetEntity<Node3D>();
		JumpSoundClip.Play(root.GlobalPosition);
	}

	private AudioClip GetGroundHitSound()
	{
		MaterialConfig mat = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (mat != null && mat.PlayerGroundHitClip.IsValid())
		{
			return mat.PlayerGroundHitClip;
		}
		return GroundHitClip;
	}

	private AudioClip GetRandomFootstepSound()
	{
		MaterialConfig mat = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (mat != null && mat.PlayerFootStepSoundClip.IsValid())
		{
			return mat.PlayerFootStepSoundClip;
		}
		return FootStepSoundClip;
	}

	private PackedScene GetGroundFootStepDecalScene()
	{
		MaterialConfig mat = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (mat != null && mat.FootStepDecalScene != null)
		{
			return mat.FootStepDecalScene;
		}
		return FootStepDecalScene;
	}

	private void PlayFootStepSound()
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (!Entity.FirstPersonMovementComponent.IsValid() || !root.Freeze)
		{
			AudioClip sound = FootStepSoundClip;
			if (Entity.PlayerBuffComponent_KnockbackResistance.IsEnabled)
			{
				sound = HeavyFootStepSoundClip;
			}
			sound.Play(root.GlobalPosition);
		}
	}

	private void SpawnFootStepDecal(bool flip)
	{
		if (!LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		Node3D footStep = _footstepPool.Get(worldRoot);
		footStep.GlobalPosition = root.GlobalPosition;
		footStep.LookAtSafe(root.GlobalPosition + root.GlobalBasis.Z, root.FirstPersonMovementComponent.GroundNormal * ((!flip) ? 1 : (-1)));
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				_footstepPool.Return(footStep, removeFromParent: true);
			}
		}, FootStepDuration);
	}

	public override void _Process(double delta)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (!Entity.FirstPersonMovementComponent.IsValid() || (Entity.FirstPersonMovementComponent.IsGrounded && Entity.FirstPersonMovementComponent.HasMovementInput()))
		{
			float lastFootStepDistance = root.GlobalPosition.DistanceSquaredTo(_lastFootStepPosition);
			if (Entity.FirstPersonMovementComponent.IsSprinting)
			{
				lastFootStepDistance *= SprintMultiplier;
			}
			if (lastFootStepDistance >= FootStepDistance * FootStepDistance)
			{
				_lastFootStepPosition = root.GlobalPosition;
				PlayFootStepSound();
				SpawnFootStepDecal(_flipFootstepDecal);
				_flipFootstepDecal = !_flipFootstepDecal;
			}
		}
		if (_wasGrounded != Entity.FirstPersonMovementComponent.IsGrounded)
		{
			_wasGrounded = Entity.FirstPersonMovementComponent.IsGrounded;
			if (_wasGrounded)
			{
				LandAfterJumpSoundClip.Play(root.GlobalPosition);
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
		return ComponentType.PlayerMovementSoundComponent;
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
