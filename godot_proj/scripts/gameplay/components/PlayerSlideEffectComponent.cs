#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerSlideEffectComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Vector2 SlidingDotRange = new Vector2(-1f, 0.75f);

	[Export(PropertyHint.None, "")]
	public float MinSlidingSpeed = 0.3f;

	private AudioStream _defaultSlidingSound;

	private float _slideDuration;

	private MaterialConfig _currentGroundMaterial;

	private SlidingEffect _lastSlidingEffect;

	private SlidingEffect _currentSlidingEffect;

	private Dictionary<MaterialConfig, SlidingEffect> _slidingEffects = new Dictionary<MaterialConfig, SlidingEffect>();

	private readonly NetworkVarBool _isSliding = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isSliding);
		_isSliding.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				_currentSlidingEffect = GetCurrentSlidingEffectDependingOnGround();
			}
			else
			{
				_currentSlidingEffect = null;
			}
		};
	}

	private SlidingEffect GetCurrentSlidingEffectDependingOnGround()
	{
		MaterialConfig groundMaterial = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
		if (groundMaterial.IsValid())
		{
			if (_slidingEffects.TryGetValue(groundMaterial, out var effect))
			{
				return effect;
			}
			if (groundMaterial.SlidingEffectScene.IsValid())
			{
				SlidingEffect instance = (SlidingEffect)groundMaterial.SlidingEffectScene.Instantiate(PackedScene.GenEditState.Disabled);
				_slidingEffects.Add(groundMaterial, instance);
				Node3D root = GetEntity<Node3D>();
				root.AddChild(instance, forceReadableName: false, InternalMode.Disabled);
				if (root.GlobalPosition.IsFinite())
				{
					instance.GlobalPosition = root.GlobalPosition;
				}
				return instance;
			}
		}
		return null;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (IsSliding())
		{
			_slideDuration += (float)delta;
		}
		else
		{
			_slideDuration = 0f;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isSliding.Value = _slideDuration > 0.1f;
		}
		if (_currentSlidingEffect != _lastSlidingEffect)
		{
			if (_lastSlidingEffect.IsValid())
			{
				_lastSlidingEffect.SetEnabled(enabled: false);
			}
			_lastSlidingEffect = _currentSlidingEffect;
			if (_currentSlidingEffect.IsValid())
			{
				_currentSlidingEffect.SetEnabled(_isSliding.Value);
			}
		}
		if (_currentGroundMaterial != Entity.FirstPersonMovementComponent.CurrentGroundMaterial)
		{
			_currentGroundMaterial = Entity.FirstPersonMovementComponent.CurrentGroundMaterial;
			if (!_currentGroundMaterial.IsValid())
			{
				_currentSlidingEffect = null;
			}
			else
			{
				_currentSlidingEffect = GetCurrentSlidingEffectDependingOnGround();
			}
		}
	}

	private bool IsSliding()
	{
		try
		{
			if (!Entity.NetworkComponent.HasAuthority())
			{
				return _isSliding.Value;
			}
			if (InputManager.IsCursorVisible)
			{
				return false;
			}
			if (!Entity.FirstPersonMovementComponent.IsGrounded)
			{
				return false;
			}
			RigidBody3D root = GetEntity<RigidBody3D>();
			if (root.LinearVelocity.LengthSquared() < MinSlidingSpeed * MinSlidingSpeed)
			{
				return false;
			}
			if (Entity.FirstPersonMovementComponent.GroundNormal.Dot(Vector3.Up) > 0.95f)
			{
				return false;
			}
			Vector2 inputDir = InputHelper.GetMovementInput();
			Vector3 movementDirection = Entity.FirstPersonMovementComponent.GetMovementDirectionInput(inputDir);
			float dot = root.LinearVelocity.Normalized().Dot(movementDirection.Normalized());
			if (dot > SlidingDotRange.X && dot < SlidingDotRange.Y)
			{
				return true;
			}
			return false;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return false;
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
		return ComponentType.PlayerSlideEffectComponent;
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
