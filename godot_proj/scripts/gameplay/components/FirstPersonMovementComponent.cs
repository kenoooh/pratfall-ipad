#define INCLUDE_LOGGING
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<PlayerAnimationComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class FirstPersonMovementComponent : Node, IComponent, ILifecycleHandler
{
	private const float PhysicsMultiplierScale = 16.666666f;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public RayCast3D FloorCast;

	[Export(PropertyHint.None, "")]
	public Node3D Head;

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public Node3D HeadBone;

	[Export(PropertyHint.None, "")]
	public Node3D HeadRotationBone;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public float BaseSpeed = 100f;

	[Export(PropertyHint.None, "")]
	public float SprintSpeed = 150f;

	[Export(PropertyHint.None, "")]
	public float MaxMoveSpeed = 3f;

	[Export(PropertyHint.None, "")]
	public float MaxSprintSpeed = 4f;

	[Export(PropertyHint.None, "")]
	public float MouseSensitivity = 0.002f;

	[Export(PropertyHint.None, "")]
	public float ControllerLookSensitivity = 2.5f;

	[Export(PropertyHint.None, "")]
	public float GamepadAimSlowdown = 0.7f;

	[Export(PropertyHint.None, "")]
	public float JumpVelocity = 5f;

	[Export(PropertyHint.None, "")]
	public float BodyRotationMinAngle = 10f;

	[Export(PropertyHint.None, "")]
	public float BodyRotationSpeed = 50f;

	[Export(PropertyHint.None, "")]
	public float LinearDampingUnderWater = 30f;

	[Export(PropertyHint.None, "")]
	public float LinearDampingAboveWater = 100f;

	[Export(PropertyHint.None, "")]
	public float CayoteTime = 0.3f;

	[Export(PropertyHint.None, "")]
	public float StandupLerpDuration = 0.5f;

	[Export(PropertyHint.None, "")]
	public Curve MovementCurve;

	[Export(PropertyHint.None, "")]
	public float SlopeFrictionMultiplier = 1.5f;

	[Export(PropertyHint.None, "")]
	public float MovementFriction = 0.2f;

	[Export(PropertyHint.None, "")]
	public float InputDisabledFriction = 0.4f;

	[Export(PropertyHint.None, "")]
	public float AirControlMultiplier = 0.5f;

	[Export(PropertyHint.None, "")]
	public float NoMovementInputDrag = 5f;

	[Export(PropertyHint.None, "")]
	public float PickaxeDrag = 15f;

	public bool IsSprinting;

	public MaterialConfig CurrentGroundMaterial;

	public float AddedSpeed;

	public Action<bool> OnJump;

	public Func<bool> CanDoubleJump;

	private readonly NetworkVarBool _isSitting = new NetworkVarBool();

	private readonly NetworkVarFloat _headVerticalRotation = new NetworkVarFloat();

	private readonly NetworkVarFloat _horizontalRotation = new NetworkVarFloat(180f);

	private readonly NetworkVarBool _hasMovementInput = new NetworkVarBool();

	private readonly NetworkVarVector3 _movementInput = new NetworkVarVector3();

	private readonly NetworkVarByte _groundMaterialId = new NetworkVarByte(0);

	private readonly NetworkVarBool _hasGroundMaterial = new NetworkVarBool();

	private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

	private float _speed;

	private uint _initialCollisionMask;

	private uint _initialCollisionLayer;

	private bool _sprintToggle;

	private bool _isGrounded;

	private ulong _lastOnGroundTime;

	private float _timeSinceLastJump;

	private Vector3 _groundNormal;

	private Vector3 _lastPosition;

	private float _currentGroundFriction = 1f;

	private Vector3 _localHeadOffset;

	private float _timeSinceLastUnconscious;

	private float _movementInputDuration;

	private PhysicsMaterial _physicsMaterial;

	private float _friction;

	private ulong _timeOfLastPlayerDigOut;

	private FreeFlyCamera _freeFlyCamera;

	private IEntity __internalEntity;

	public bool ProcessMovementInput { get; set; } = true;

	public bool ProcessRotationInput { get; set; } = true;

	public bool AutoWalk { get; set; }

	public bool IsGrounded => _isGrounded;

	public Vector3 GroundNormal => _groundNormal;

	public Vector3 CurrentMovementInput => _movementInput.Value;

	public float CurrentHeadVerticalRotation => _headVerticalRotation.Value;

	public float TimeSinceLastJump => _timeSinceLastJump;

	public PhysicsMaterial PhysicsMaterial => _physicsMaterial;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void SetRotation(Vector2 rotation)
	{
		_headVerticalRotation.Value = rotation.X;
		_horizontalRotation.Value = rotation.Y;
	}

	public void ResetRotation(Vector3 globalRotation)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_headVerticalRotation.Value = 0f;
			_horizontalRotation.Value = globalRotation.Y;
		}
	}

	public override void _Ready()
	{
		base._Ready();
		RigidBody3D root = GetEntity<RigidBody3D>();
		_localHeadOffset = Head.GlobalPosition - root.GlobalPosition;
		_initialCollisionLayer = root.CollisionLayer;
		_initialCollisionMask = root.CollisionMask;
		_speed = BaseSpeed;
		Entity.NetworkComponent.RegisterVar(_isSitting);
		Entity.NetworkComponent.RegisterVar(_hasMovementInput);
		Entity.NetworkComponent.RegisterVar(_headVerticalRotation, NetworkMessageSendOption.Unreliable);
		Entity.NetworkComponent.RegisterVar(_horizontalRotation, NetworkMessageSendOption.Unreliable);
		Entity.NetworkComponent.RegisterVar(_movementInput, NetworkMessageSendOption.Unreliable);
		Entity.NetworkComponent.RegisterVar(_groundMaterialId);
		Entity.NetworkComponent.RegisterVar(_hasGroundMaterial);
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		_isSitting.OnValueChanged += delegate(bool value)
		{
			GetEntity<RigidBody3D>().Freeze = value;
			Entity.PlayerAnimationComponent.SetSitting(value);
		};
		_physicsMaterial = (PhysicsMaterial)root.GetPhysicsMaterialOverride().Duplicate();
		root.SetPhysicsMaterialOverride(_physicsMaterial);
		_friction = _physicsMaterial.Friction;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 129)
		{
			Jump();
		}
		if (eventId == 132)
		{
			DigPlayerFree(eventData.GetEvent<NetworkEventVector3>().Value);
		}
		if (eventId == 163 && Entity.NetworkComponent.HasAuthority())
		{
			KnockbackPlayer(eventData.GetEvent<NetworkEventVector3>().Value);
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	[DebugAction("Player")]
	public void AddKnockback(float power = 10f)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Vector3 impulse = default(Vector3);
		impulse.X = (float)GD.RandRange(-1.0, 1.0);
		impulse.Y = (float)GD.RandRange(0.0, 1.0);
		impulse.Z = (float)GD.RandRange(-1.0, 1.0);
		entity.ApplyCentralImpulseSafe(impulse.Normalized() * power);
		entity.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
	}

	public void RotateLookRotation(Basis basis)
	{
		float deltaYaw = Mathf.Atan2(basis.Z.X, basis.Z.Z);
		_horizontalRotation.Value += deltaYaw;
	}

	public void SetVerticalRotation(float verticalRotation)
	{
		_headVerticalRotation.Value = verticalRotation;
	}

	[DebugAction("Player")]
	public void SpawnFreeFlyCamera()
	{
		_freeFlyCamera = Network.ComponentManager.SpawnNetworkPrefab(DebugMappingManager.Instance.FreeFlyCameraPrefab).RootNode as FreeFlyCamera;
		_freeFlyCamera.GlobalPosition = GetEntity<RigidBody3DEntity>().GlobalPosition + Vector3.Up * 1.5f;
		_freeFlyCamera.CurrentRotation = new Vector2(Camera.GlobalRotationDegrees.X, Camera.GlobalRotationDegrees.Y + 180f);
		ProcessMovementInput = false;
		ProcessRotationInput = false;
		FreeFlyCamera freeFlyCamera = _freeFlyCamera;
		freeFlyCamera.OnDestroyed = (Action)Delegate.Combine(freeFlyCamera.OnDestroyed, (Action)delegate
		{
			ProcessMovementInput = true;
			ProcessRotationInput = true;
		});
	}

	public override void _PhysicsProcess(double delta)
	{
		CheckOnFloor();
		if (Entity.NetworkComponent.HasAuthority() && Debugger.IsAttached && !_freeFlyCamera.IsValid() && Input.IsActionJustPressed(InputActions.DebugToggleFreeflycam))
		{
			SpawnFreeFlyCamera();
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub && root.GlobalPosition.Y < 0.1f)
			{
				root.GlobalPosition = new Vector3(root.GlobalPosition.X, 3f, root.GlobalPosition.Z);
			}
			_hasMovementInput.Value = HasMovementInput();
		}
		Vector2 inputDir;
		if (Entity.NetworkComponent.HasAuthority() && IsAllowedToMove() && ProcessRotationInput)
		{
			inputDir = InputHelper.GetMovementInput();
			ProcessLookInput(delta);
			ProcessJoyConMouseLook();
		}
		else
		{
			inputDir = Vector2.Zero;
		}
		if (AutoWalk)
		{
			inputDir.Y = Mathf.Max(inputDir.Y, 0.5f);
		}
		HandleGravityMovement(delta, inputDir);
		if (Entity.NetworkComponent.HasAuthority())
		{
			root.GlobalRotation = new Vector3(root.GlobalRotation.X, _horizontalRotation, root.GlobalRotation.Z);
		}
		HeadRotationBone.Rotation = new Vector3(_headVerticalRotation.Value, 0f, 0f);
		if (ProcessRotationInput)
		{
			if (_timeSinceLastUnconscious < 0.5f)
			{
				_timeSinceLastUnconscious += (float)delta;
			}
			float lerp = Mathf.Clamp(_timeSinceLastUnconscious / StandupLerpDuration, 0f, 1f);
			Basis targetBasis = Basis.FromEuler(new Vector3(_headVerticalRotation.Value, _horizontalRotation, 0f), EulerOrder.Yxz).Orthonormalized();
			Basis currentBasis = Head.GlobalBasis.Orthonormalized().Slerp(targetBasis, lerp);
			if (currentBasis.GetEuler(EulerOrder.Yxz).IsFinite())
			{
				Head.GlobalRotation = currentBasis.GetEuler(EulerOrder.Yxz);
			}
			Vector3 targetPos = root.GlobalPosition + Basis.FromEuler(new Vector3(0f, _horizontalRotation, 0f), EulerOrder.Yxz) * _localHeadOffset;
			Vector3 newHeadPos = Head.GlobalPosition.Lerp(targetPos, lerp);
			if (newHeadPos.IsFinite())
			{
				Head.GlobalPosition = newHeadPos;
			}
		}
		else
		{
			_timeSinceLastUnconscious = 0f;
			Vector3 newPos = Head.GlobalPosition.Lerp(HeadBone.GlobalPosition, (float)delta * 2f);
			if (newPos.IsFinite())
			{
				Head.GlobalPosition = newPos;
			}
			Basis headBoneBasis = HeadBone.GlobalTransform.Basis.Orthonormalized();
			Vector3 headEuler = Head.GlobalBasis.Orthonormalized().GetEuler(EulerOrder.Yxz);
			Vector3 targetEuler = headBoneBasis.GetEuler(EulerOrder.Yxz);
			float speed = (float)delta * 2f;
			float zSlow = 1f;
			Vector3 lerpedEuler = new Vector3(Mathf.LerpAngle(headEuler.X, targetEuler.X, speed), Mathf.LerpAngle(headEuler.Y, targetEuler.Y, speed), Mathf.LerpAngle(headEuler.Z, targetEuler.Z, speed * zSlow));
			if (lerpedEuler.IsFinite())
			{
				Head.GlobalRotation = lerpedEuler;
			}
		}
	}

	private static bool IsAllowedToMove()
	{
		if (!LoadingScreenManager.Instance.IsVisible)
		{
			return !InputManager.IsCursorVisible;
		}
		return false;
	}

	public bool HasMovementInput()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return _hasMovementInput.Value;
		}
		if (AutoWalk)
		{
			return true;
		}
		return InputHelper.GetMovementInput().LengthSquared() > 0.01f;
	}

	public override void _Input(InputEvent inputEvent)
	{
		if (!Game.IsRunningOnMobile && Entity.NetworkComponent.HasAuthority() && IsAllowedToMove() && inputEvent is InputEventMouseMotion mouseMotion && ProcessRotationInput)
		{
			ApplyMouseLook(mouseMotion.ScreenRelative * SettingsManager.Current.Input.MouseSensitivity);
		}
	}

	private void ProcessJoyConMouseLook()
	{
		Vector2 joyConMouse = InputHelper.ConsumeJoyConMouseLook();
		if (joyConMouse != Vector2.Zero)
		{
			ApplyMouseLook(joyConMouse);
		}
	}

	private void ApplyMouseLook(Vector2 screenRelative)
	{
		Vector2 delta = screenRelative * MouseSensitivity;
		if (SettingsManager.Current.Input.InvertXAxis)
		{
			delta.X *= -1f;
		}
		if (SettingsManager.Current.Input.InvertYAxis)
		{
			delta.Y *= -1f;
		}
		ApplyLookDelta(delta);
	}

	public void SetSitting(Node3D snapTransform, bool sitting)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (sitting)
			{
				root.GlobalPosition = snapTransform.GlobalPosition;
				root.GlobalRotation = snapTransform.GlobalRotation;
			}
			else
			{
				root.GlobalRotationDegrees = new Vector3(0f, root.GlobalRotationDegrees.Y, root.GlobalRotationDegrees.Z);
			}
			WaitFrameJob.Create(delegate
			{
				_isSitting.Value = sitting;
			}, 1uL);
		}
	}

	private void ProcessLookInput(double delta)
	{
		Vector2 lookAxis = InputHelper.GetLookInput();
		if (SettingsManager.Current.Input.InvertXAxis)
		{
			lookAxis.X *= -1f;
		}
		if (SettingsManager.Current.Input.InvertYAxis)
		{
			lookAxis.Y *= -1f;
		}
		if (lookAxis.LengthSquared() > 0.0001f)
		{
			ApplyLookDelta(lookAxis * ControllerLookSensitivity * (float)delta * InputHelper.GetLookSensitivity() * GetGamepadAimSlowdown());
		}
	}

	private float GetGamepadAimSlowdown()
	{
		if (!InputManager.IsInputSourceGamepad(InputManager.LastInputSource))
		{
			return 1f;
		}
		if ((!Entity.InteractionComponent.IsValid() || !Entity.InteractionComponent.IsEnabled || !Entity.InteractionComponent.LookAtInteractable.IsValid()) && (!Entity.PlayerCatchComponent.IsValid() || !Entity.PlayerCatchComponent.CatchTarget.IsValid()))
		{
			return 1f;
		}
		return GamepadAimSlowdown;
	}

	public void KnockbackPlayer(Vector3 power)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			GetEntity<Player>().ApplyImpulseSafe(power);
		}
		else
		{
			Entity.NetworkComponent.SendEvent(163, new NetworkEventVector3(power), NetworkMessageSendOption.Reliable, "Constants.EventIdKnockbackPlayer");
		}
	}

	public void ApplyLookDelta(Vector2 delta)
	{
		_horizontalRotation.Value -= delta.X;
		_headVerticalRotation.Value = Mathf.Clamp(_headVerticalRotation.Value + delta.Y, -1.5607964f, 1.5607964f);
	}

	private void CheckForBuriedWhenDead()
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		byte materialId = 0;
		RigidBody3D root = GetEntity<RigidBody3D>();
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(root.GlobalPosition + Vector3.Up * 0.05f, Vector3.Down * 0.1f, out materialId, out var _, out var _);
		Vector3 targetTestPosition = root.GlobalPosition + Vector3.Up * (Entity as Player).PlayerHeight * 0.5f;
		VoxelData voxelData = ProceduralCaveComponent.Instance.VoxelField.SampleField(targetTestPosition.X, targetTestPosition.Y, targetTestPosition.Z);
		if (!_isGrounded && voxelData.density < 0f && !Entity.ChunkPhysicsObjectComponent.IsCurrentlyWaitingForLoad)
		{
			root.LinearVelocity = Vector3.Zero;
			root.AngularVelocity = Vector3.Zero;
			VoxelChunk3DComponent chunk = ProceduralCaveComponent.Instance.VoxelField.GetChunkAtWorldPosition(targetTestPosition);
			if (chunk != null && !chunk.IsDirtyOrWaiting && Time.GetTicksMsec() - _timeOfLastPlayerDigOut > 1000)
			{
				_timeOfLastPlayerDigOut = Time.GetTicksMsec();
				DigPlayerFree(targetTestPosition);
			}
		}
	}

	private void HandleGravityMovement(double delta, Vector2 inputDir)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (_timeSinceLastJump < 10f)
		{
			_timeSinceLastJump += (float)delta;
		}
		if (Entity.NetworkComponent.HasAuthority() && Entity.PlayerUnconsciousComponent.IsValid() && Entity.PlayerUnconsciousComponent.IsUnconscious)
		{
			CheckForBuriedWhenDead();
		}
		if (!ProcessMovementInput)
		{
			_sprintToggle = false;
			_movementInputDuration = 0f;
			if (Entity.NetworkComponent.HasAuthority())
			{
				_movementInput.Value = Vector3.Zero;
				InputHelper.ResetTouchSprint();
			}
			SetFriction(InputDisabledFriction);
			return;
		}
		float materialFriction = 1f;
		float materialMovement = 1f;
		bool foundMaterial = false;
		byte materialId = 0;
		if (!Entity.NetworkComponent.HasAuthority())
		{
			foundMaterial = _hasGroundMaterial.Value;
			materialId = _groundMaterialId.Value;
		}
		else if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			if (_isGrounded)
			{
				foundMaterial = ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(root.GlobalPosition + Vector3.Up * 0.05f, Vector3.Down * 0.1f, out materialId, out var _, out var _);
				_hasGroundMaterial.Value = foundMaterial;
				_groundMaterialId.Value = materialId;
			}
			Vector3 targetTestPosition = root.GlobalPosition + Vector3.Up * (Entity as Player).PlayerHeight * 0.5f;
			VoxelData voxelData = ProceduralCaveComponent.Instance.VoxelField.SampleField(targetTestPosition.X, targetTestPosition.Y, targetTestPosition.Z);
			if (!_isGrounded && voxelData.density < 0f && !Entity.ChunkPhysicsObjectComponent.IsCurrentlyWaitingForLoad)
			{
				root.LinearVelocity = Vector3.Zero;
				root.AngularVelocity = Vector3.Zero;
				VoxelChunk3DComponent chunk = ProceduralCaveComponent.Instance.VoxelField.GetChunkAtWorldPosition(targetTestPosition);
				if (chunk != null && !chunk.IsDirtyOrWaiting && Time.GetTicksMsec() - _timeOfLastPlayerDigOut > 1000)
				{
					_timeOfLastPlayerDigOut = Time.GetTicksMsec();
					DigPlayerFree(targetTestPosition);
				}
			}
		}
		if (_isGrounded)
		{
			if (ProceduralCaveComponent.Instance.IsValid())
			{
				MaterialConfig hitMaterial = null;
				if (foundMaterial)
				{
					hitMaterial = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
				}
				CurrentGroundMaterial = hitMaterial;
				if (foundMaterial)
				{
					materialFriction = hitMaterial.Friction;
					materialMovement = hitMaterial.MovementMultiplier;
				}
			}
			float friction = Mathf.Clamp(_groundNormal.Dot(Vector3.Up) * SlopeFrictionMultiplier, 0f, 1f) * materialFriction;
			if ((bool)_hasMovementInput)
			{
				friction = Mathf.Min(MovementFriction, friction);
			}
			SetFriction(friction);
			if (!_hasMovementInput)
			{
				DampLinearMovement(delta, materialFriction * NoMovementInputDrag);
			}
			if (Entity.PlayerPickaxeComponent.IsSwingingPickaxe)
			{
				DampLinearMovement(delta, materialFriction * PickaxeDrag);
			}
		}
		else
		{
			SetFriction(0f);
		}
		if (!Entity.NetworkComponent.HasAuthority() || !Camera.IsValid())
		{
			return;
		}
		float maxSpeed = MaxMoveSpeed;
		if (HasMovementInput())
		{
			_movementInputDuration += (float)delta;
		}
		else
		{
			_movementInputDuration = 0f;
		}
		if (InputHelper.IsSprintToggleActive())
		{
			_sprintToggle = !_sprintToggle;
		}
		if (Input.IsActionPressed(InputActions.Sprint) || _sprintToggle || InputHelper.IsTouchSprintActive())
		{
			_speed = SprintSpeed;
			maxSpeed = MaxSprintSpeed;
			IsSprinting = true;
		}
		else
		{
			_speed = BaseSpeed;
			IsSprinting = false;
		}
		Vector3 direction = GetMovementDirectionInput(inputDir);
		float strength = inputDir.Length();
		if (InputManager.LastInputSource == InputSource.Mouse || InputManager.LastInputSource == InputSource.Keyboard)
		{
			strength = 1f;
		}
		_movementInput.Value = direction;
		if ((_isGrounded || HasCayoteTime() || (CanDoubleJump != null && CanDoubleJump())) && IsAllowedToMove() && InputHelper.IsJumpActionPressed())
		{
			Jump();
		}
		Vector3 horizontalVel = new Vector3(root.LinearVelocity.X, 0f, root.LinearVelocity.Z);
		Vector3 moveForce = direction * strength * _speed * 16.666666f * materialMovement;
		moveForce *= MovementCurve.Sample(Mathf.Clamp(_movementInputDuration, 0f, 1f));
		if (horizontalVel.Length() < maxSpeed * strength)
		{
			ApplyMovementForce(moveForce);
			return;
		}
		float dot = direction.Dot(horizontalVel.Normalized());
		if (dot < 0f)
		{
			ApplyMovementForce(moveForce);
			return;
		}
		Vector3 lateralDir = direction - horizontalVel.Normalized() * dot;
		ApplyMovementForce(lateralDir * _speed * 16.666666f);
	}

	public void DoOneStep(float dir)
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Vector3 direction = GetMovementDirectionInput(new Vector2(0f, (!(dir < 0f)) ? 1 : (-1)));
		_movementInput.Value = direction;
		Vector3 moveForce = direction * _speed * 16.666666f * 1f * 0.015f;
		entity.ApplyCentralImpulseSafe(moveForce);
	}

	private void DigPlayerFree(Vector3 position)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(132, new NetworkEventVector3(position), NetworkMessageSendOption.Reliable, "Constants.EventIdDigPlayerFree");
		}
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(position, (Entity as Player).PlayerHeight, null, cut: true);
		}
	}

	public Vector3 GetMovementDirectionInput(Vector2 inputDir)
	{
		Vector3 vector = Vector3.Forward.Rotated(Vector3.Up, Camera.GlobalRotation.Y);
		Vector3 cameraRight = Camera.GlobalTransform.Basis.X.Normalized();
		Vector3 direction = vector * inputDir.Y + cameraRight * inputDir.X;
		direction.Y = 0f;
		return direction.Normalized();
	}

	public void Jump()
	{
		if (!CustomGameManager.GetGameSettings(CustomGameSettings.DisableJump, defaultValue: false))
		{
			bool isCayoteJump = HasCayoteTime();
			RigidBody3D root = GetEntity<RigidBody3D>();
			if (Entity.NetworkComponent.HasAuthority())
			{
				_lastOnGroundTime = 0uL;
				root.ApplyImpulseSafe(Vector3.Up * JumpVelocity);
				Vector3 vel = root.LinearVelocity;
				vel.Y = JumpVelocity;
				root.LinearVelocity = vel;
				_timeSinceLastJump = 0f - CayoteTime;
				Entity.NetworkComponent.SendEvent(129, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdJump");
			}
			Entity.PlayerAnimationComponent.PlayJump();
			OnJump?.Invoke(isCayoteJump);
		}
	}

	private void SetFriction(float friction)
	{
		if (friction != _friction && (friction == 0f || !(Mathf.Abs(friction - _friction) < 0.01f)))
		{
			_friction = friction;
			_physicsMaterial.Friction = friction;
		}
	}

	private void DampLinearMovement(double delta, float damp)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		Vector3 velocity = root.LinearVelocity;
		velocity /= 1f + damp * (float)delta;
		velocity.Y = root.LinearVelocity.Y;
		root.LinearVelocity = velocity;
		if (velocity.IsFinite())
		{
			root.LinearVelocity = velocity;
			return;
		}
		Log.Error($"Error dampening linear movement of player\n{delta} {damp} {velocity} {root.LinearVelocity}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\FirstPersonMovementComponent.cs", 871);
	}

	private void ApplyMovementForce(Vector3 force)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!force.IsFinite())
		{
			Log.Error($"Error applying movement force to player\n{force}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\FirstPersonMovementComponent.cs", 881);
		}
		if (_isGrounded)
		{
			float flatness = Mathf.Clamp(_groundNormal.Dot(Vector3.Up), 0f, 1f);
			root.ApplyForceSafe(force * flatness);
		}
		else
		{
			root.ApplyForceSafe(force * AirControlMultiplier);
		}
	}

	public bool HasCayoteTime()
	{
		if (_timeSinceLastJump <= CayoteTime)
		{
			return false;
		}
		return (float)(Time.GetTicksMsec() - _lastOnGroundTime) < CayoteTime * 1000f;
	}

	public void CheckOnFloor()
	{
		_groundNormal = FloorCast.GetCollisionNormal();
		_isGrounded = FloorCast.IsColliding();
		if (_isGrounded)
		{
			_lastOnGroundTime = Time.GetTicksMsec();
		}
	}

	[DebugAction("Player")]
	public void CheatSprintSpeed()
	{
		SprintSpeed = 1000f;
		MaxSprintSpeed = 20f;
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
		return ComponentType.FirstPersonMovementComponent;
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
