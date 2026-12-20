using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerAnimationComponent : Node, IComponent, ILifecycleHandler
{
	private static readonly StringName ParameterGlobalEmoteSit = new StringName("parameters/EmoteSit/request");

	private static readonly StringName ParameterGlobalEmoteSitLoop = new StringName("parameters/EmoteSitLoop/blend_amount");

	private static readonly StringName ParameterGlobalEmoteDance = new StringName("parameters/EmoteDance/request");

	private static readonly StringName ParameterGlobalEmoteCry = new StringName("parameters/EmoteCry/request");

	private static readonly StringName Condition_LowerBody_IsWalking = new StringName("parameters/StateMachine_LowerBody/conditions/is_walking");

	private static readonly StringName Condition_LowerBody_Idle = new StringName("parameters/StateMachine_LowerBody/conditions/idle");

	private static readonly StringName Condition_LowerBody_IsFalling = new StringName("parameters/StateMachine_LowerBody/conditions/is_falling");

	private static readonly StringName Condition_LowerBody_IsJumping = new StringName("parameters/StateMachine_LowerBody/conditions/is_jumping");

	private static readonly StringName Condition_LowerBody_IsEmoting = new StringName("parameters/StateMachine_LowerBody/conditions/is_emoting");

	private static readonly StringName Parameter_LowerBody_WalkDir = new StringName("parameters/StateMachine_LowerBody/Walking/walk_dir/blend_position");

	private static readonly StringName Parameter_LowerBody_WalkSpeed = new StringName("parameters/StateMachine_LowerBody/Walking/walk_speed/scale");

	private static readonly StringName Condition_RightArm_Idle = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/conditions/idle");

	private static readonly StringName Condition_RightArm_IsHolding = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/conditions/is_holding");

	private static readonly StringName Condition_RightArm_IsThrowing = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/conditions/is_throwing");

	private static readonly StringName Condition_RightArm_IsHoldingGun = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/conditions/is_holding_gun");

	private static readonly StringName Parameter_RightArm_LookUp = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/HoldItem/look_up/blend_position");

	private static readonly StringName Parameter_RightArm_Gun_LookUp = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_RightArm/HoldGun/look_up/blend_position");

	private static readonly StringName Condition_LeftArm_Idle = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/conditions/idle");

	private static readonly StringName Condition_LeftArm_IsHolding = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/conditions/is_holding");

	private static readonly StringName Condition_LeftArm_IsSwinging = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/conditions/is_swinging");

	private static readonly StringName Parameter_LeftArm_LookUp_Hold = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/HoldPickaxe/look_up/blend_position");

	private static readonly StringName Parameter_LeftArm_LookUp_Swing = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/SwingPickaxe/look_up/blend_position");

	private static readonly StringName Parameter_Arms_Idle = new StringName("parameters/StateMachine_Arms/conditions/idle");

	private static readonly StringName Parameter_Arms_IsCatching = new StringName("parameters/StateMachine_Arms/conditions/is_catching");

	private static readonly StringName Parameter_Arms_IsEmoting = new StringName("parameters/StateMachine_Arms/conditions/is_emoting");

	private static readonly StringName Parameter_Arms_LookUp = new StringName("parameters/StateMachine_Arms/Catching/look_up/blend_position");

	private static readonly StringName Parameter_Arms_SwingScale = new StringName("parameters/StateMachine_Arms/Idle/StateMachine_LeftArm/SwingPickaxe/SwingScale/scale");

	private static readonly StringName Parameter_Arms_Emote_Point = new StringName("parameters/StateMachine_Arms/Emote/EmotePoint/blend_amount");

	private static readonly StringName Parameter_Arms_Emote_Think = new StringName("parameters/StateMachine_Arms/Emote/EmoteThink/blend_amount");

	private static readonly StringName Parameter_Arms_Emote_Yes = new StringName("parameters/StateMachine_Arms/Emote/EmoteYes/blend_amount");

	private static readonly StringName Parameter_Arms_Emote_No = new StringName("parameters/StateMachine_Arms/Emote/EmoteNo/blend_amount");

	private static readonly StringName Parameter_Arms_Emote_Rude = new StringName("parameters/StateMachine_Arms/Emote/EmoteRude/request");

	[Export(PropertyHint.None, "")]
	public AnimationTree AnimationTree;

	[Export(PropertyHint.None, "")]
	public float MaxSpeed = 3f;

	[Export(PropertyHint.None, "")]
	public float MinWalkSpeed = 0.1f;

	[Export(PropertyHint.None, "")]
	public float SittingDelay = 1.3f;

	private AnimationState_LowerBody _lowerBodyState;

	private AnimationState_RightArm _rightArmState;

	private bool _isHoldingPickaxeOrHorn;

	private bool _isSwingingPickaxe;

	private JobHandle _throwJob;

	private AnimationStateEmoteType _lastEmoteType;

	private JobHandle _switchToSittingJob;

	private const float AnimationLodNearDistanceSq = 36f;

	private const float AnimationLodFarDistanceSq = 400f;

	private const int AnimationLodMinRemotePlayers = 4;

	private const int AnimationLodModeOff = 0;

	private const int AnimationLodModeByPlayerCount = 1;

	private const int AnimationLodModeAlways = 2;

	private const int AnimationLodModeSetting = 3;

	private const int AnimationLodPlatformMode = 3;

	private static int _animationLodEnabled = -1;

	private static bool _animationLodByPlayerCount;

	private int _animationLodInterval = 1;

	private int _animationLodTick;

	private double _animationLodDelta;

	private IEntity __internalEntity;

	private AnimationState_LowerBody LowerBodyState
	{
		get
		{
			return _lowerBodyState;
		}
		set
		{
			_lowerBodyState = value;
			AnimationTree.Set(Condition_LowerBody_IsWalking, value == AnimationState_LowerBody.Walk);
			AnimationTree.Set(Condition_LowerBody_Idle, value == AnimationState_LowerBody.Idle);
			AnimationTree.Set(Condition_LowerBody_IsFalling, value == AnimationState_LowerBody.Falling);
			AnimationTree.Set(Condition_LowerBody_IsJumping, value == AnimationState_LowerBody.Jumping);
			AnimationTree.Set(Condition_LowerBody_IsEmoting, value == AnimationState_LowerBody.Emoting);
		}
	}

	private AnimationState_RightArm RightArmState
	{
		get
		{
			return _rightArmState;
		}
		set
		{
			_rightArmState = value;
			AnimationTree.Set(Condition_RightArm_Idle, value == AnimationState_RightArm.Idle);
			AnimationTree.Set(Condition_RightArm_IsHolding, value == AnimationState_RightArm.IsHolding);
			AnimationTree.Set(Condition_RightArm_IsThrowing, value == AnimationState_RightArm.IsThrowing);
			AnimationTree.Set(Condition_RightArm_IsHoldingGun, value == AnimationState_RightArm.IsHoldingGun);
		}
	}

	public AnimationStateEmoteType CurrentEmote => _lastEmoteType;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		AnimationTree.SetActive(active: true);
		AnimationTree.Set(Parameter_Arms_Idle, true);
		SetAnimationLodInterval(1);
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		int interval = GetAnimationLodInterval();
		if (interval != _animationLodInterval)
		{
			SetAnimationLodInterval(interval);
		}
		if (_animationLodInterval == 1)
		{
			return;
		}
		_animationLodDelta += delta;
		if (++_animationLodTick >= _animationLodInterval)
		{
			UpdateAnimationParameters();
			AnimationTree.Advance(_animationLodDelta);
			Skeleton3D skeleton = Entity.RagdollComponent.Skeleton;
			if (skeleton.IsValid())
			{
				skeleton.Advance(_animationLodDelta);
			}
			_animationLodTick = 0;
			_animationLodDelta = 0.0;
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (_animationLodInterval <= 1)
		{
			UpdateAnimationParameters();
		}
	}

	private void UpdateAnimationParameters()
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		Vector3 velocity = root.GlobalBasis.Inverse() * root.LinearVelocity;
		Vector2 walkDir = new Vector2(velocity.X, velocity.Z) / MaxSpeed;
		if (walkDir.Length() < MinWalkSpeed)
		{
			walkDir = Vector2.Zero;
		}
		if ((walkDir.Length() > MinWalkSpeed || !Entity.FirstPersonMovementComponent.IsGrounded || Entity.PlayerUnconsciousComponent.IsUnconscious) && (_lastEmoteType == AnimationStateEmoteType.Dance || _lastEmoteType == AnimationStateEmoteType.Sit))
		{
			PlayEmote(AnimationStateEmoteType.None);
		}
		float speed = velocity.Length();
		AnimationTree.Set(Parameter_LowerBody_WalkSpeed, Mathf.Clamp(speed / MaxSpeed, 0f, 1f));
		AnimationTree.Set(Parameter_LowerBody_WalkDir, walkDir);
		if (!Entity.FirstPersonMovementComponent.IsGrounded)
		{
			LowerBodyState = AnimationState_LowerBody.Falling;
		}
		else
		{
			LowerBodyState = ((!(speed > MinWalkSpeed)) ? AnimationState_LowerBody.Idle : AnimationState_LowerBody.Walk);
		}
		float lookDir = Entity.FirstPersonMovementComponent.CurrentHeadVerticalRotation;
		lookDir = Mathf.Remap(lookDir, -(float)Math.PI / 2f, (float)Math.PI / 2f, -1f, 1f);
		AnimationTree.Set(Parameter_LeftArm_LookUp_Hold, lookDir);
		AnimationTree.Set(Parameter_LeftArm_LookUp_Swing, lookDir);
		AnimationTree.Set(Parameter_RightArm_LookUp, lookDir);
		AnimationTree.Set(Parameter_RightArm_Gun_LookUp, lookDir);
		AnimationTree.Set(Parameter_Arms_LookUp, lookDir);
	}

	public void PlayJump()
	{
		LowerBodyState = AnimationState_LowerBody.Jumping;
	}

	public void PlayThrowItem()
	{
		AnimationTree.Set(Condition_RightArm_IsThrowing, true);
		Job.Cancel(ref _throwJob);
		_throwJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				AnimationTree.Set(Condition_RightArm_IsThrowing, false);
			}
		}, 0.10000000149011612);
	}

	private Vector2 GetSpeedOfPlayer()
	{
		Vector3 playerVelocity = (Entity as RigidBody3D).LinearVelocity;
		playerVelocity.Y = 0f;
		return new Vector2(playerVelocity.X, playerVelocity.Z);
	}

	public void SetHoldingItem(Node3D item)
	{
		InteractableComponent interactable = (item.IsValid() ? (item as IEntity).InteractableComponent : null);
		SetHoldingItem(item.IsValid(), interactable.IsValid() && interactable.IsGun);
	}

	public void SetHoldingItem(bool isHolding, bool isGun)
	{
		if (!isHolding)
		{
			RightArmState = AnimationState_RightArm.Idle;
			return;
		}
		RightArmState = (isGun ? AnimationState_RightArm.IsHoldingGun : AnimationState_RightArm.IsHolding);
		ClearEmote();
	}

	public void SetHoldingPickaxeOrHorn(bool isHolding)
	{
		_isHoldingPickaxeOrHorn = isHolding;
		UpdateLeftArmState();
		if (isHolding)
		{
			ClearEmote();
		}
	}

	public void SetSwingingPickaxe(bool isSwinging)
	{
		_isSwingingPickaxe = isSwinging;
		UpdateLeftArmState();
	}

	private void UpdateLeftArmState()
	{
		AnimationTree.Set(Condition_LeftArm_IsSwinging, _isSwingingPickaxe);
		AnimationTree.Set(Condition_LeftArm_IsHolding, _isHoldingPickaxeOrHorn && !_isSwingingPickaxe);
		AnimationTree.Set(Condition_LeftArm_Idle, !_isHoldingPickaxeOrHorn && !_isSwingingPickaxe);
		float swingScale = 1f;
		bool isHighSpeed = CustomGameManager.GetGameSettings(CustomGameSettings.HighSpeedPickaxe, defaultValue: false);
		if (Entity.PlayerBuffComponent_Pickaxe_HighSpeed.IsEnabled)
		{
			isHighSpeed = true;
		}
		swingScale = (isHighSpeed ? CustomGameManager.HighSpeedPickaxeAnimationSpeedScale : 1f);
		AnimationTree.Set(Parameter_Arms_SwingScale, swingScale);
	}

	public void SetCatching(bool isCatching)
	{
		AnimationTree.Set(Parameter_Arms_IsCatching, isCatching);
		AnimationTree.Set(Parameter_Arms_Idle, !isCatching);
		AnimationTree.Set(Parameter_Arms_IsEmoting, false);
	}

	public void ClearEmote()
	{
		AnimationTree.Set(Parameter_Arms_IsCatching, false);
		AnimationTree.Set(Parameter_Arms_Idle, true);
		AnimationTree.Set(Parameter_Arms_IsEmoting, false);
	}

	public void PlayEmote(AnimationStateEmoteType emote)
	{
		AnimationStateEmoteType oldEmote = _lastEmoteType;
		_lastEmoteType = emote;
		if (emote != AnimationStateEmoteType.Dance)
		{
			AnimationTree.Set(ParameterGlobalEmoteDance, 3);
		}
		else
		{
			AnimationTree.Set(ParameterGlobalEmoteDance, 1);
		}
		if (emote != AnimationStateEmoteType.Cry)
		{
			AnimationTree.Set(ParameterGlobalEmoteCry, 3);
		}
		else
		{
			AnimationTree.Set(ParameterGlobalEmoteCry, 1);
		}
		if (emote != AnimationStateEmoteType.Sit)
		{
			AnimationTree.Set(ParameterGlobalEmoteSit, 3);
			Job.Cancel(ref _switchToSittingJob);
			if (oldEmote == AnimationStateEmoteType.Sit)
			{
				_switchToSittingJob = LerpJob.Create(delegate(LerpJob j, float p)
				{
					if (this.IsValid())
					{
						AnimationTree.Set(ParameterGlobalEmoteSitLoop, 1f - p);
					}
				}, null, 0.20000000298023224);
			}
			else
			{
				AnimationTree.Set(ParameterGlobalEmoteSitLoop, 0);
			}
		}
		else
		{
			Job.Cancel(ref _switchToSittingJob);
			AnimationTree.Set(ParameterGlobalEmoteSitLoop, 0);
			_switchToSittingJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					AnimationTree.Set(ParameterGlobalEmoteSit, 2);
					AnimationTree.Set(ParameterGlobalEmoteSitLoop, 1);
				}
			}, SittingDelay);
			AnimationTree.Set(ParameterGlobalEmoteSit, 1);
		}
		bool isEmoting = emote != AnimationStateEmoteType.None;
		AnimationTree.Set(Parameter_Arms_IsCatching, false);
		AnimationTree.Set(Parameter_Arms_Idle, !isEmoting);
		AnimationTree.Set(Parameter_Arms_IsEmoting, isEmoting);
		if (isEmoting)
		{
			AnimationTree.Set(Parameter_Arms_Emote_Point, (emote == AnimationStateEmoteType.Point) ? 1 : 0);
			AnimationTree.Set(Parameter_Arms_Emote_Think, (emote == AnimationStateEmoteType.Think) ? 1 : 0);
			AnimationTree.Set(Parameter_Arms_Emote_Yes, (emote == AnimationStateEmoteType.Yes) ? 1 : 0);
			AnimationTree.Set(Parameter_Arms_Emote_No, (emote == AnimationStateEmoteType.No) ? 1 : 0);
			AnimationTree.Set(Parameter_Arms_Emote_Rude, (emote == AnimationStateEmoteType.Rude) ? 1 : 2);
		}
	}

	public void PlayInteractOneShot()
	{
	}

	public void PlayDigOneShot()
	{
	}

	public void PlayMeleeLeftOneShot()
	{
	}

	public void PlayMeleeRightOneShot()
	{
	}

	public void PlayPickupOneShot()
	{
	}

	public void SetSitting(bool sitting)
	{
	}

	public void PlayEmoteAnimationOneShot(string emoteAnimation)
	{
	}

	private int GetAnimationLodInterval()
	{
		if (_animationLodEnabled < 0)
		{
			_animationLodEnabled = 3;
		}
		int mode = _animationLodEnabled;
		if (mode == 3)
		{
			mode = 0;
			if (SettingsManager.Current.Video.AnimationLod)
			{
				mode = 1;
			}
		}
		switch (mode)
		{
		case 0:
			return 1;
		case 1:
		{
			PlayerManager manager = PlayerManager.Instance;
			int remotePlayers = (manager.IsValid() ? (manager.GetAllPlayer().Count - 1) : 0);
			bool byPlayerCount = remotePlayers >= 4 || (_animationLodByPlayerCount && remotePlayers >= 3);
			if (byPlayerCount != _animationLodByPlayerCount)
			{
				_animationLodByPlayerCount = byPlayerCount;
			}
			if (!_animationLodByPlayerCount)
			{
				return 1;
			}
			break;
		}
		}
		Player player = GetEntity<Player>();
		if (!player.IsValid() || player.IsLocalPlayer() || Entity.RagdollComponent.IsRagdollEnabled)
		{
			return 1;
		}
		Camera3D camera = GetViewport().GetCamera3D();
		if (!camera.IsValid())
		{
			return 1;
		}
		Vector3 position = player.GlobalPosition;
		float distanceSq = camera.GlobalPosition.DistanceSquaredTo(position);
		if (distanceSq > 400f || !camera.IsPositionInFrustum(position))
		{
			return 4;
		}
		if (!(distanceSq > 36f))
		{
			return 1;
		}
		return 2;
	}

	private void SetAnimationLodInterval(int interval)
	{
		_animationLodInterval = interval;
		_animationLodDelta = 0.0;
		Player player = GetEntity<Player>();
		_animationLodTick = (player.IsValid() ? (player.GetPlayerId() % interval) : 0);
		bool manual = interval > 1;
		AnimationTree.CallbackModeProcess = (AnimationMixer.AnimationCallbackModeProcess)(manual ? 2 : 0);
		Skeleton3D skeleton = Entity.RagdollComponent.Skeleton;
		if (skeleton.IsValid())
		{
			skeleton.ModifierCallbackModeProcess = (Skeleton3D.ModifierCallbackModeProcessEnum)(manual ? 2 : 1);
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
		return ComponentType.PlayerAnimationComponent;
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
