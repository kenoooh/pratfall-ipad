using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ZiplineUserComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D Anchor;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D ZiplineAudioPlayer;

	[Export(PropertyHint.None, "")]
	public float Speed = 5f;

	[Export(PropertyHint.None, "")]
	public float PullForce = 300f;

	[Export(PropertyHint.None, "")]
	public float Dampening = 10f;

	[Export(PropertyHint.None, "")]
	public float MaxSpeed = 3f;

	[Export(PropertyHint.None, "")]
	public float MaxDistanceForProgress = 3f;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ZipParticles;

	private NetworkVarBool _isRunning = new NetworkVarBool();

	private ZiplineComponent _zipline;

	private float _progress;

	private Vector3 _anchorOffset;

	private float _length;

	private bool _releasedInteractAction;

	private IEntity __internalEntity;

	public ZiplineComponent CurrentZipline => _zipline;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isRunning);
		RigidBody3D root = GetEntity<RigidBody3D>();
		_anchorOffset = root.GlobalPosition - Anchor.GlobalPosition;
		_isRunning.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				ZiplineAudioPlayer.Play();
			}
			else
			{
				ZiplineAudioPlayer.Stop();
			}
			ZipParticles.Emitting = b;
		};
	}

	public void OnStart()
	{
		RagdollComponent ragdollComponent = Entity.RagdollComponent;
		ragdollComponent.OnRagdollChanged = (Action<bool>)Delegate.Combine(ragdollComponent.OnRagdollChanged, (Action<bool>)delegate(bool b)
		{
			if (b && _zipline != null)
			{
				StopZipline();
			}
		});
	}

	public void StartZipline(ZiplineComponent zipline)
	{
		if (_zipline != null)
		{
			StopZipline();
		}
		_zipline = zipline;
		Entity.FirstPersonMovementComponent.ProcessMovementInput = false;
		Vector3 lookPos = Entity.FirstPersonMovementComponent.Camera.GlobalPosition - Entity.FirstPersonMovementComponent.Camera.GlobalBasis.Z * 1.5f;
		_progress = ClosestProgressOnLine(_zipline.StartPosition.Value, _zipline.EndPosition.Value, lookPos);
		_progress = Mathf.Clamp(_progress, 0f, 1f);
		_length = (_zipline.StartPosition.Value - _zipline.EndPosition.Value).Length();
		_progress *= _length;
		_isRunning.Value = true;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		entity.LinearVelocity = Vector3.Zero;
		entity.GravityScale = 0f;
		Entity.PlayerFallDamageComponent.ResetFallDamage();
		_releasedInteractAction = false;
	}

	public void StopZipline()
	{
		_zipline = null;
		Entity.FirstPersonMovementComponent.ProcessMovementInput = true;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		entity.LinearVelocity = Vector3.Zero;
		entity.GravityScale = 1f;
		_isRunning.Value = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || _zipline == null)
		{
			return;
		}
		if (!InputManager.IsCursorVisible && InputHelper.IsJumpActionPressed())
		{
			StopZipline();
			Entity.FirstPersonMovementComponent.Jump();
			return;
		}
		if (InputHelper.IsInteractActionPressed())
		{
			if (_releasedInteractAction)
			{
				StopZipline();
				return;
			}
		}
		else
		{
			_releasedInteractAction = true;
		}
		float direction = ((!(_zipline.StartPosition.Value.Y <= _zipline.EndPosition.Value.Y)) ? 1 : (-1));
		if (GetProgressPosition(_progress).DistanceTo(Anchor.GlobalPosition) < MaxDistanceForProgress)
		{
			_progress += direction * (float)delta * Speed;
		}
		float ziplineLength = _zipline.StartPosition.Value.DistanceTo(_zipline.EndPosition.Value);
		_progress = Mathf.Clamp(_progress, 0f, ziplineLength);
		if (_progress >= ziplineLength)
		{
			_isRunning.Value = false;
		}
		Vector3 diff = GetProgressPosition(_progress) - Anchor.GlobalPosition;
		float distance = diff.Length();
		Vector3 force = diff.Normalized() * distance * distance * PullForce;
		RigidBody3D root = GetEntity<RigidBody3D>();
		root.ApplyCentralForceSafe(force);
		DampLinearMovement(delta);
		if (root.LinearVelocity.LengthSquared() > MaxSpeed * MaxSpeed)
		{
			root.LinearVelocity = root.LinearVelocity.Normalized() * MaxSpeed;
		}
	}

	private Vector3 GetProgressPosition(float p)
	{
		return _zipline.StartPosition + (_zipline.EndPosition.Value - _zipline.StartPosition.Value).Normalized() * p;
	}

	private void DampLinearMovement(double delta)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		Vector3 velocity = root.LinearVelocity;
		velocity /= 1f + Dampening * (float)delta;
		velocity.Y = root.LinearVelocity.Y;
		root.LinearVelocity = velocity;
	}

	public static float ClosestProgressOnLine(Vector3 A, Vector3 B, Vector3 P)
	{
		Vector3 AB = B - A;
		float lengthSq = AB.LengthSquared();
		if (lengthSq == 0f)
		{
			return 0f;
		}
		return (P - A).Dot(AB) / lengthSq;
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
		return ComponentType.ZiplineUserComponent;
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
